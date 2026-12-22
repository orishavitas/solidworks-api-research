---
title: "Document Manager API — Metadata Without SOLIDWORKS"
type: recipe
layer: B
tasks: [document-manager-metadata, manager-metadata, document-management, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Document Manager API — Metadata Without SOLIDWORKS

**Difficulty:** Intermediate
**Category:** document-management
**APIs Used:** ISwDMClassFactory, ISwDMDocument, ISwDMCustomPropertyManager
**Language:** C#

## Use Case

You need to read metadata — custom properties, document type, external references — from hundreds or thousands of SOLIDWORKS files without opening SOLIDWORKS itself. The Document Manager API is a lightweight, COM-free .NET library that reads SOLIDWORKS file format directly. It requires no SOLIDWORKS license and no running SOLIDWORKS instance, making it ideal for:

- Build systems and CI pipelines that validate part metadata
- ERP/PDM integrations that harvest custom properties at ingestion time
- Reporting tools that scan a vault and export a properties spreadsheet
- Dependency graph builders that trace assembly references without loading geometry

The Document Manager is 10–100x faster than opening documents through the full SOLIDWORKS API because it reads only the metadata streams from the binary file, skipping all geometry loading, graphics, and COM activation.

## Prerequisites

- .NET Framework 4.5+ or .NET 6.0+ (Windows only — SOLIDWORKS files are Windows-native)
- NuGet package: `SolidWorks.Interop.swdocumentmgr`
- A Document Manager license key (free — obtain from the SOLIDWORKS Customer Portal at [customerportal.solidworks.com](https://customerportal.solidworks.com))
- Read access to the SOLIDWORKS files you want to process
- No running SOLIDWORKS instance required

> **License key note:** The Document Manager license key is separate from your SOLIDWORKS software license. Log in to the customer portal, navigate to "API Keys" or "Document Manager License", and generate a key tied to your company name. The key is a long alphanumeric string — store it in a config file or environment variable, never hard-code it in source.

## Code Example

### C# — Core Pattern

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using SolidWorks.Interop.swdocumentmgr;

/// <summary>
/// Reads SOLIDWORKS file metadata using the Document Manager API.
/// Does not require SOLIDWORKS to be installed or running.
/// </summary>
public class DocumentManagerReader : IDisposable
{
    private readonly SwDMClassFactory _classFactory;
    private readonly string _licenseKey;

    /// <summary>
    /// Initializes the Document Manager with your license key.
    /// </summary>
    /// <param name="licenseKey">Your Document Manager license key from the customer portal</param>
    public DocumentManagerReader(string licenseKey)
    {
        if (string.IsNullOrWhiteSpace(licenseKey))
            throw new ArgumentException("A valid Document Manager license key is required.", nameof(licenseKey));

        _licenseKey = licenseKey;

        // SwDMClassFactory is the entry point — equivalent to ISldWorks in the full API
        // This is a pure .NET object; no COM registration or SOLIDWORKS install needed
        _classFactory = new SwDMClassFactory();
    }

    /// <summary>
    /// Opens a SOLIDWORKS file and returns its metadata.
    /// </summary>
    /// <param name="filePath">Full path to the .sldprt, .sldasm, or .slddrw file</param>
    /// <returns>A populated DocumentMetadata object, or null if the file could not be opened</returns>
    public DocumentMetadata ReadMetadata(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"File not found: {filePath}");
            return null;
        }

        // Determine document type from extension
        swDMDocumentType_e docType = GetDocumentType(filePath);

        if (docType == swDMDocumentType_e.swDMDocumentUnknown)
        {
            Console.WriteLine($"Unrecognized file extension: {Path.GetExtension(filePath)}");
            return null;
        }

        SwDMDocument dmDoc = null;
        try
        {
            // Open the document — this reads only the metadata streams, not geometry
            // The fourth parameter receives any open errors
            SwDMOpenDocError openError;
            dmDoc = (SwDMDocument)_classFactory.GetDocument(
                filePath,
                docType,
                true,           // read-only: true recommended for metadata extraction
                _licenseKey,
                out openError
            );

            if (openError != SwDMOpenDocError.swDMDocumentOpenErrorNone || dmDoc == null)
            {
                Console.WriteLine($"Could not open '{Path.GetFileName(filePath)}': {openError}");
                return null;
            }

            var metadata = new DocumentMetadata
            {
                FilePath    = filePath,
                FileName    = Path.GetFileName(filePath),
                DocumentType = docType,
                Title        = dmDoc.GetTitle(),
                CustomProperties = ReadCustomProperties(dmDoc)
            };

            return metadata;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading '{filePath}': {ex.Message}");
            return null;
        }
        finally
        {
            // Always close the document to release the file handle
            // Document Manager does not use COM ReleaseComObject — just call CloseDoc
            dmDoc?.CloseDoc();
        }
    }

    /// <summary>
    /// Reads all custom properties from the document scope (non-configuration-specific).
    /// </summary>
    private Dictionary<string, string> ReadCustomProperties(SwDMDocument dmDoc)
    {
        var results = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // Get the custom property manager — empty string = document-level properties
        ISwDMCustomPropertyManager propMgr = dmDoc.GetCustomPropertyManager("");

        if (propMgr == null)
            return results;

        // GetPropertyNames returns an object array; cast to string[]
        object rawNames = propMgr.GetPropertyNames();
        if (rawNames == null)
            return results;

        string[] names = (string[])rawNames;
        foreach (string name in names)
        {
            // Get2: returns the stored value (may contain equations like "$PRPSHEET:{Description}")
            // The second overload Get3 also returns the resolved/evaluated value
            object rawValue = propMgr.Get2(name);
            results[name] = rawValue?.ToString() ?? "";
        }

        return results;
    }

    /// <summary>
    /// Reads external references (child components or referenced files) for assemblies.
    /// Works on parts and drawings too — returns referenced files such as decals or templates.
    /// </summary>
    public List<string> ReadExternalReferences(string filePath)
    {
        var references = new List<string>();

        swDMDocumentType_e docType = GetDocumentType(filePath);
        if (docType == swDMDocumentType_e.swDMDocumentUnknown)
            return references;

        SwDMDocument dmDoc = null;
        try
        {
            SwDMOpenDocError openError;
            dmDoc = (SwDMDocument)_classFactory.GetDocument(
                filePath, docType, true, _licenseKey, out openError);

            if (openError != SwDMOpenDocError.swDMDocumentOpenErrorNone || dmDoc == null)
                return references;

            // GetAllExternalReferences4 returns all referenced file paths
            // Parameters: search folders, error array (out), warning array (out), component count (out)
            object searchFolders = null;   // null = use paths stored in file
            object errors;
            object warnings;
            object componentPaths;

            object rawRefs = dmDoc.GetAllExternalReferences4(
                searchFolders,
                out errors,
                out warnings,
                out componentPaths
            );

            if (rawRefs != null)
            {
                foreach (string refPath in (string[])rawRefs)
                {
                    if (!string.IsNullOrWhiteSpace(refPath))
                        references.Add(refPath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading references for '{filePath}': {ex.Message}");
        }
        finally
        {
            dmDoc?.CloseDoc();
        }

        return references;
    }

    /// <summary>
    /// Maps file extension to the swDMDocumentType_e enum value.
    /// </summary>
    public static swDMDocumentType_e GetDocumentType(string filePath)
    {
        return Path.GetExtension(filePath).ToLowerInvariant() switch
        {
            ".sldprt" => swDMDocumentType_e.swDMDocumentPart,
            ".sldasm" => swDMDocumentType_e.swDMDocumentAssembly,
            ".slddrw" => swDMDocumentType_e.swDMDocumentDrawing,
            _         => swDMDocumentType_e.swDMDocumentUnknown
        };
    }

    public void Dispose()
    {
        // SwDMClassFactory holds no persistent resources that require explicit cleanup
        // Individual documents are closed via CloseDoc() in the methods above
    }
}

/// <summary>
/// Holds metadata extracted from a single SOLIDWORKS document.
/// </summary>
public class DocumentMetadata
{
    public string FilePath    { get; set; }
    public string FileName    { get; set; }
    public swDMDocumentType_e DocumentType { get; set; }
    public string Title       { get; set; }
    public Dictionary<string, string> CustomProperties { get; set; }
        = new Dictionary<string, string>();
}
```

### C# — Batch Processing Pattern

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SolidWorks.Interop.swdocumentmgr;

/// <summary>
/// Processes thousands of SOLIDWORKS files efficiently without opening SOLIDWORKS.
/// </summary>
public class BatchMetadataExtractor
{
    private readonly string _licenseKey;

    public BatchMetadataExtractor(string licenseKey)
    {
        _licenseKey = licenseKey;
    }

    /// <summary>
    /// Scans a directory tree and extracts properties from all SOLIDWORKS files.
    /// The class factory is created once and reused across all documents for efficiency.
    /// </summary>
    public List<DocumentMetadata> ExtractAll(string rootDirectory, bool recursive = true)
    {
        var results = new List<DocumentMetadata>();

        if (!Directory.Exists(rootDirectory))
        {
            Console.WriteLine($"Directory not found: {rootDirectory}");
            return results;
        }

        // Enumerate all SOLIDWORKS files
        var searchOption = recursive
            ? SearchOption.AllDirectories
            : SearchOption.TopDirectoryOnly;

        var extensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { ".sldprt", ".sldasm", ".slddrw" };

        var files = Directory.EnumerateFiles(rootDirectory, "*.*", searchOption)
            .Where(f => extensions.Contains(Path.GetExtension(f)))
            .ToList();

        Console.WriteLine($"Found {files.Count} SOLIDWORKS files. Processing...");

        // Create the factory once — it is inexpensive to hold open
        // Do NOT create a new SwDMClassFactory per file; that adds unnecessary overhead
        var classFactory = new SwDMClassFactory();

        int processed = 0;
        int errors = 0;

        foreach (string filePath in files)
        {
            SwDMDocument dmDoc = null;
            try
            {
                swDMDocumentType_e docType =
                    DocumentManagerReader.GetDocumentType(filePath);

                SwDMOpenDocError openError;
                dmDoc = (SwDMDocument)classFactory.GetDocument(
                    filePath,
                    docType,
                    true,           // always open read-only in batch scenarios
                    _licenseKey,
                    out openError
                );

                if (openError != SwDMOpenDocError.swDMDocumentOpenErrorNone
                    || dmDoc == null)
                {
                    Console.WriteLine($"  SKIP [{openError}] {Path.GetFileName(filePath)}");
                    errors++;
                    continue;
                }

                // Read title and all properties in one pass
                var metadata = new DocumentMetadata
                {
                    FilePath     = filePath,
                    FileName     = Path.GetFileName(filePath),
                    DocumentType = docType,
                    Title        = dmDoc.GetTitle()
                };

                ISwDMCustomPropertyManager propMgr =
                    dmDoc.GetCustomPropertyManager("");

                if (propMgr != null)
                {
                    object rawNames = propMgr.GetPropertyNames();
                    if (rawNames != null)
                    {
                        foreach (string name in (string[])rawNames)
                        {
                            object val = propMgr.Get2(name);
                            metadata.CustomProperties[name] = val?.ToString() ?? "";
                        }
                    }
                }

                results.Add(metadata);
                processed++;

                // Progress report every 100 files
                if (processed % 100 == 0)
                    Console.WriteLine($"  Processed {processed}/{files.Count}...");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ERROR {Path.GetFileName(filePath)}: {ex.Message}");
                errors++;
            }
            finally
            {
                // Critical: close every document immediately after reading
                // The Document Manager holds a read lock on the file until CloseDoc is called
                dmDoc?.CloseDoc();
            }
        }

        Console.WriteLine($"\nDone. Processed: {processed}, Errors: {errors}");
        return results;
    }

    /// <summary>
    /// Exports the harvested metadata to a CSV file.
    /// Collects all unique property names across all documents as columns.
    /// </summary>
    public void ExportToCsv(List<DocumentMetadata> metadata, string csvPath)
    {
        if (metadata == null || metadata.Count == 0)
        {
            Console.WriteLine("No metadata to export.");
            return;
        }

        // Collect the union of all property names to form column headers
        var allPropertyNames = metadata
            .SelectMany(m => m.CustomProperties.Keys)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(n => n)
            .ToList();

        using var writer = new StreamWriter(csvPath, false, Encoding.UTF8);

        // Header row
        var headers = new List<string> { "FilePath", "FileName", "DocumentType", "Title" };
        headers.AddRange(allPropertyNames);
        writer.WriteLine(string.Join(",", headers.Select(EscapeCsv)));

        // Data rows
        foreach (var doc in metadata)
        {
            var row = new List<string>
            {
                doc.FilePath,
                doc.FileName,
                doc.DocumentType.ToString(),
                doc.Title ?? ""
            };

            foreach (string propName in allPropertyNames)
            {
                doc.CustomProperties.TryGetValue(propName, out string val);
                row.Add(val ?? "");
            }

            writer.WriteLine(string.Join(",", row.Select(EscapeCsv)));
        }

        Console.WriteLine($"Exported {metadata.Count} records to: {csvPath}");
    }

    private static string EscapeCsv(string value)
    {
        if (value == null) return "\"\"";
        value = value.Replace("\"", "\"\"");
        return $"\"{value}\"";
    }
}
```

### C# — Usage / Entry Point

```csharp
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        // Store the license key in config or environment — never hard-code in source
        string licenseKey = Environment.GetEnvironmentVariable("SW_DM_LICENSE_KEY")
            ?? throw new InvalidOperationException(
                "Set the SW_DM_LICENSE_KEY environment variable to your Document Manager key.");

        // ---- Example 1: Read a single file ----
        Console.WriteLine("=== Single File ===");
        using var reader = new DocumentManagerReader(licenseKey);

        var metadata = reader.ReadMetadata(@"C:\Vault\Parts\bracket.sldprt");
        if (metadata != null)
        {
            Console.WriteLine($"Title:    {metadata.Title}");
            Console.WriteLine($"Type:     {metadata.DocumentType}");
            Console.WriteLine($"Properties ({metadata.CustomProperties.Count}):");
            foreach (var kvp in metadata.CustomProperties)
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
        }

        // ---- Example 2: Read external references (assembly BOM) ----
        Console.WriteLine("\n=== Assembly References ===");
        var refs = reader.ReadExternalReferences(@"C:\Vault\Assemblies\top-level.sldasm");
        Console.WriteLine($"Found {refs.Count} referenced files:");
        foreach (string refPath in refs)
            Console.WriteLine($"  {refPath}");

        // ---- Example 3: Batch process an entire vault directory ----
        Console.WriteLine("\n=== Batch Extraction ===");
        var extractor = new BatchMetadataExtractor(licenseKey);
        var allMetadata = extractor.ExtractAll(@"C:\Vault", recursive: true);

        // Export results to CSV for import into Excel or ERP
        extractor.ExportToCsv(allMetadata, @"C:\Reports\vault-metadata.csv");
    }
}
```

## How It Works

1. **SwDMClassFactory** — The single entry point to the Document Manager. Create one instance per application and reuse it; it carries no per-document state.

2. **GetDocument()** — Opens the file's binary metadata streams without loading geometry. The `readOnly: true` flag is strongly recommended for batch operations; it prevents the API from acquiring write locks and avoids any risk of accidentally modifying files.

3. **swDMDocumentType_e** — Must match the file's actual type. The API uses this to locate the correct metadata stream within the file. Mismatch causes an open error. Infer the type from the extension (`.sldprt` → `swDMDocumentPart`, `.sldasm` → `swDMDocumentAssembly`, `.slddrw` → `swDMDocumentDrawing`).

4. **ISwDMCustomPropertyManager** — Obtained by calling `dmDoc.GetCustomPropertyManager("")`. An empty string retrieves document-level (non-configuration-specific) properties. Pass a configuration name to read configuration properties.

5. **GetPropertyNames()** — Returns an `object` that must be cast to `string[]`. The Document Manager's COM interop layer boxes arrays this way; always check for null before casting.

6. **Get2()** — Returns the stored property value (which may be an equation string such as `"$PRPSHEET:{Description}"`). For the evaluated/resolved value, use `Get3()` which returns both the raw expression and the resolved result via out parameters.

7. **GetAllExternalReferences4()** — Walks the stored reference list embedded in the file. For assemblies this yields the component file paths. The paths reflect what was saved into the file; they may be absolute paths from a different machine. Pass a `searchFolders` array to help the API resolve relative paths.

8. **CloseDoc()** — Releases the file handle. Always call this in a `finally` block. Unlike the full SOLIDWORKS API, there is no `Marshal.ReleaseComObject` needed — just `CloseDoc()`.

## Common Pitfalls

- **Problem:** `SwDMOpenDocError.swDMDocumentOpenErrorUnknownFileType` even though the file exists
  - **Fix:** Confirm the `swDMDocumentType_e` matches the extension. A `.sldasm` opened as `swDMDocumentPart` will fail. Use the extension-to-enum helper shown above.

- **Problem:** `swDMDocumentOpenErrorInvalidLicense` on the first `GetDocument` call
  - **Fix:** Verify the license key string is correct and not padded with whitespace. The key is tied to your company name — confirm you are using the key for the same company name registered at the customer portal. Keys are version-sensitive; a key generated for 2022 may not work with 2024 files.

- **Problem:** `GetPropertyNames()` returns null even though the file has custom properties
  - **Fix:** The document may have been saved without any document-level properties (only configuration-specific ones). Try calling `GetCustomPropertyManager(configurationName)` with the actual configuration name. Use `dmDoc.GetConfigurationCount()` and `dmDoc.GetConfigurationNames()` to enumerate configurations.

- **Problem:** Files opened in Document Manager are locked and cannot be opened in SOLIDWORKS
  - **Fix:** Always call `CloseDoc()` after reading. File handles are not released until `CloseDoc()` is called. If a process crashes without calling `CloseDoc()`, the handle is released when the process exits.

- **Problem:** `GetAllExternalReferences4()` returns paths that do not exist on this machine
  - **Fix:** The stored paths are from the machine where the file was last saved. Supply a `searchFolders` array pointing to your local vault root. The API will attempt to remap paths using those folders.

- **Problem:** `SwDMClassFactory` constructor throws a `COMException`
  - **Fix:** The `SolidWorks.Interop.swdocumentmgr` NuGet package ships a pure .NET assembly (`swdocumentmgr.dll`). Unlike the full SOLIDWORKS COM API, no `regsvr32` or SOLIDWORKS installation is required. If the exception occurs, check that the NuGet package is correctly restored and that no conflicting version is in the GAC.

- **Problem:** Performance is slower than expected when processing large vaults
  - **Fix:** Create `SwDMClassFactory` once and reuse it. Create a new `SwDMDocument` per file but ensure `CloseDoc()` is called promptly — keeping many documents open simultaneously increases memory pressure. For files larger than ~50 MB, most of that size is geometry and will not be read by the Document Manager, so file size alone should not affect performance.

## Variations

### Variation 1: Read Configuration-Specific Properties

```csharp
public Dictionary<string, Dictionary<string, string>> ReadAllConfigurationProperties(
    SwDMDocument dmDoc)
{
    var result = new Dictionary<string, Dictionary<string, string>>();

    int configCount = dmDoc.GetConfigurationCount();
    object rawConfigNames = dmDoc.GetConfigurationNames();
    if (rawConfigNames == null) return result;

    foreach (string configName in (string[])rawConfigNames)
    {
        var props = new Dictionary<string, string>();
        ISwDMCustomPropertyManager propMgr =
            dmDoc.GetCustomPropertyManager(configName);

        if (propMgr != null)
        {
            object rawNames = propMgr.GetPropertyNames();
            if (rawNames != null)
            {
                foreach (string name in (string[])rawNames)
                {
                    object val = propMgr.Get2(name);
                    props[name] = val?.ToString() ?? "";
                }
            }
        }

        result[configName] = props;
    }

    return result;
}
```

### Variation 2: Dependency Graph for an Assembly Tree

```csharp
/// <summary>
/// Recursively builds a flat list of all files referenced by an assembly,
/// following the reference chain without opening SOLIDWORKS.
/// </summary>
public HashSet<string> BuildDependencyGraph(string assemblyPath, string licenseKey)
{
    var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    var factory = new SwDMClassFactory();

    void Traverse(string path)
    {
        if (!visited.Add(path)) return;  // already processed
        if (!File.Exists(path)) return;

        swDMDocumentType_e docType = DocumentManagerReader.GetDocumentType(path);
        if (docType == swDMDocumentType_e.swDMDocumentUnknown) return;

        SwDMDocument dmDoc = null;
        try
        {
            SwDMOpenDocError err;
            dmDoc = (SwDMDocument)factory.GetDocument(
                path, docType, true, licenseKey, out err);

            if (err != SwDMOpenDocError.swDMDocumentOpenErrorNone) return;

            object rawRefs = dmDoc.GetAllExternalReferences4(
                null, out _, out _, out _);

            if (rawRefs == null) return;
            foreach (string refPath in (string[])rawRefs)
                Traverse(refPath);
        }
        finally
        {
            dmDoc?.CloseDoc();
        }
    }

    Traverse(assemblyPath);
    return visited;
}
```

### Variation 3: Quick Validation Without Reading All Properties

```csharp
/// <summary>
/// Checks whether a set of required properties are present and non-empty.
/// Returns early as soon as all required properties are confirmed.
/// </summary>
public bool HasRequiredProperties(
    SwDMDocument dmDoc,
    IEnumerable<string> requiredNames)
{
    ISwDMCustomPropertyManager propMgr = dmDoc.GetCustomPropertyManager("");
    if (propMgr == null) return false;

    object rawNames = propMgr.GetPropertyNames();
    if (rawNames == null) return false;

    var presentNames = new HashSet<string>(
        (string[])rawNames, StringComparer.OrdinalIgnoreCase);

    foreach (string required in requiredNames)
    {
        if (!presentNames.Contains(required)) return false;

        object val = propMgr.Get2(required);
        if (string.IsNullOrWhiteSpace(val?.ToString())) return false;
    }

    return true;
}
```

## Key Interfaces Reference

| Interface | Key Members | Notes |
|-----------|-------------|-------|
| `SwDMClassFactory` | `GetDocument(path, type, readOnly, key, out error)` | Entry point; create once per application |
| `ISwDMDocument` | `GetTitle()`, `GetCustomPropertyManager(config)`, `GetAllExternalReferences4(...)`, `GetConfigurationCount()`, `GetConfigurationNames()`, `CloseDoc()` | One instance per open file |
| `ISwDMCustomPropertyManager` | `GetPropertyNames()`, `Get2(name)`, `Get3(name, out val, out resolvedVal)` | Scoped to document or a named configuration |
| `swDMDocumentType_e` | `swDMDocumentPart`, `swDMDocumentAssembly`, `swDMDocumentDrawing`, `swDMDocumentUnknown` | Must match file extension |
| `SwDMOpenDocError` | `swDMDocumentOpenErrorNone`, `swDMDocumentOpenErrorInvalidLicense`, `swDMDocumentOpenErrorUnknownFileType`, etc. | Always check after `GetDocument` |

## Capabilities and Limitations

| Capability | Supported |
|------------|-----------|
| Custom properties (document level) | Yes |
| Custom properties (configuration level) | Yes |
| Document title | Yes |
| External references / component paths | Yes |
| Configuration names and count | Yes |
| Geometry, surfaces, bodies | No |
| Feature tree | No |
| Mass properties | No |
| Saving / writing properties back | Limited (requires opening read-write) |
| Running on a machine without SOLIDWORKS | Yes |
| Running on Linux / macOS | No (Windows-only binary format) |

## Related Recipes

- [get-set-custom-properties.md](../document-management/get-set-custom-properties.md) — Reading and writing properties through the full SOLIDWORKS API (requires SOLIDWORKS running)
- [open-save-document.md](../document-management/open-save-document.md) — Opening documents via the full API when geometry access is needed
- [batch-export-step.md](../document-management/batch-export-step.md) — Batch export using the full API (slower, requires SOLIDWORKS)
- [project-setup-dotnet.md](../connection-setup/project-setup-dotnet.md) — Setting up a .NET project for SOLIDWORKS API development
