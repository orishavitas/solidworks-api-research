---
title: "Extract Bill of Materials to CSV"
type: recipe
layer: B
tasks: [extract-bom-to-csv, bom-to-csv, assemblies, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Extract Bill of Materials to CSV

**Difficulty:** Intermediate
**Category:** assemblies
**APIs Used:** IAssemblyDoc.GetComponents, IComponent2, IModelDocExtension.CustomPropertyManager, ICustomPropertyManager.Get4, System.IO.StreamWriter
**Language:** C# / VBA

## Use Case
You need to produce a flat Bill of Materials (BOM) from a SOLIDWORKS assembly and write it to a CSV file for use in ERP systems, purchasing workflows, or spreadsheet analysis. The recipe collects part number, description, quantity, material, and mass for every active component, reads custom properties via `ICustomPropertyManager`, and handles both flat-list mode (sub-assemblies counted as items) and exploded mode (sub-assemblies recursively replaced by their children).

## Prerequisites
- SOLIDWORKS 2020 or later
- An open SOLIDWORKS assembly (.sldasm) document
- .NET Framework 4.7.2+ (for C# example)
- Write permissions to the output CSV path
- Custom properties (`PartNo`, `Description`, `Material`) defined on component documents (missing properties are written as empty strings, not errors)

## Code Example

### C#
```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

/// <summary>
/// Represents a single row in the Bill of Materials.
/// </summary>
public class BomRow
{
    public string PartNumber  { get; set; } = "";
    public string Description { get; set; } = "";
    public int    Quantity    { get; set; } = 1;
    public string Material    { get; set; } = "";
    public double MassKg      { get; set; } = 0.0;
    public string FilePath    { get; set; } = "";
}

/// <summary>
/// Extracts a Bill of Materials from a SOLIDWORKS assembly and writes it to CSV.
/// </summary>
public class BomExtractor
{
    // -----------------------------------------------------------------------
    // Public entry point
    // -----------------------------------------------------------------------

    /// <summary>
    /// Builds a flat BOM from the active assembly and writes it to <paramref name="csvPath"/>.
    /// </summary>
    /// <param name="swDoc">An open assembly document.</param>
    /// <param name="csvPath">Full path of the CSV file to create or overwrite.</param>
    /// <param name="flattenSubAssemblies">
    ///   When <c>true</c> sub-assembly children are included and sub-assemblies themselves
    ///   are omitted (exploded BOM).  When <c>false</c> sub-assemblies appear as line items
    ///   and their children are not listed (top-level BOM).
    /// </param>
    /// <returns>Number of unique BOM rows written.</returns>
    public int ExtractBomToCsv(IModelDoc2 swDoc, string csvPath, bool flattenSubAssemblies = true)
    {
        if (swDoc == null)
        {
            Console.WriteLine("Error: document is null.");
            return 0;
        }

        if (swDoc.GetType() != (int)swDocumentTypes_e.swDocASSEMBLY)
        {
            Console.WriteLine("Error: active document is not an assembly.");
            return 0;
        }

        // Collect raw component instances
        List<IComponent2> instances = GetComponentInstances(swDoc, flattenSubAssemblies);

        if (instances.Count == 0)
        {
            Console.WriteLine("No active components found.");
            return 0;
        }

        // Aggregate by file path to produce quantity
        List<BomRow> bomRows = AggregateToBomRows(instances);

        // Write CSV
        WriteCsv(bomRows, csvPath);

        Console.WriteLine($"BOM written: {bomRows.Count} rows → {csvPath}");
        return bomRows.Count;
    }

    // -----------------------------------------------------------------------
    // Step 1 — Collect component instances
    // -----------------------------------------------------------------------

    /// <summary>
    /// Returns all component instances that should appear in the BOM.
    /// Suppressed components are always excluded.
    /// </summary>
    private List<IComponent2> GetComponentInstances(IModelDoc2 swDoc, bool flattenSubAssemblies)
    {
        var result = new List<IComponent2>();

        IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;

        // GetComponents(false) returns ALL components at every nesting level —
        // both parts and sub-assemblies — as a single flat array.
        object[] rawComps = (object[])swAsm.GetComponents(false);

        if (rawComps == null)
        {
            Console.WriteLine("Warning: GetComponents returned null (empty assembly?).");
            return result;
        }

        foreach (object obj in rawComps)
        {
            IComponent2 comp = obj as IComponent2;
            if (comp == null) continue;

            // Skip suppressed components — they are not part of the active design.
            if (comp.IsSuppressed()) continue;

            bool isSubAssembly = IsSubAssembly(comp);

            if (flattenSubAssemblies)
            {
                // Exploded BOM: include only leaf parts (not sub-assembly nodes)
                if (!isSubAssembly)
                    result.Add(comp);
            }
            else
            {
                // Top-level-style BOM using GetComponents(false) flattened data:
                // Only include direct children of the root assembly.
                // A component whose Name2 contains no "/" is a direct child.
                if (!comp.Name2.Contains("/"))
                    result.Add(comp);
            }
        }

        return result;
    }

    /// <summary>
    /// Returns true if the component references a sub-assembly file (.sldasm).
    /// </summary>
    private bool IsSubAssembly(IComponent2 comp)
    {
        string path = comp.GetPathName();
        if (string.IsNullOrEmpty(path)) return false;
        return path.EndsWith(".sldasm", StringComparison.OrdinalIgnoreCase);
    }

    // -----------------------------------------------------------------------
    // Step 2 — Aggregate instances into BOM rows (deduplicate + count)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Groups component instances by file path and builds one <see cref="BomRow"/> per
    /// unique part, reading properties from the first instance of each part.
    /// </summary>
    private List<BomRow> AggregateToBomRows(List<IComponent2> instances)
    {
        // Key: normalised file path (lower-case).
        // We read properties from the first instance; quantity is the instance count.
        var accumulator = new Dictionary<string, BomRow>(StringComparer.OrdinalIgnoreCase);

        foreach (IComponent2 comp in instances)
        {
            string path = comp.GetPathName();

            // Virtual / in-context components may have no path; use component name as key.
            string key = string.IsNullOrEmpty(path) ? comp.Name2 : path.ToLowerInvariant();

            if (accumulator.TryGetValue(key, out BomRow existing))
            {
                existing.Quantity++;
            }
            else
            {
                BomRow row = BuildBomRow(comp, path);
                accumulator[key] = row;
            }
        }

        // Sort by part number for readability; fall back to file path.
        return accumulator.Values
            .OrderBy(r => string.IsNullOrEmpty(r.PartNumber) ? r.FilePath : r.PartNumber)
            .ToList();
    }

    // -----------------------------------------------------------------------
    // Step 3 — Build one BOM row from a component instance
    // -----------------------------------------------------------------------

    /// <summary>
    /// Reads custom properties and mass from a component and returns a populated
    /// <see cref="BomRow"/>.  Missing properties are written as empty strings.
    /// </summary>
    private BomRow BuildBomRow(IComponent2 comp, string filePath)
    {
        var row = new BomRow
        {
            FilePath = filePath
        };

        // ------------------------------------------------------------------
        // Read custom properties via IModelDocExtension.CustomPropertyManager
        // ------------------------------------------------------------------
        // GetModelDoc2() opens the component document (already open if the assembly
        // is resolved).  It returns null for suppressed or lightweight components
        // whose docs have not been loaded.
        IModelDoc2 compDoc = comp.GetModelDoc2() as IModelDoc2;

        if (compDoc != null)
        {
            // IModelDocExtension gives access to the CustomPropertyManager for a
            // given configuration.  Pass "" for the file-level (non-config) properties.
            IModelDocExtension ext = compDoc.Extension;
            ICustomPropertyManager propMgr = ext.get_CustomPropertyManager("");

            row.PartNumber  = ReadProperty(propMgr, "PartNo");
            row.Description = ReadProperty(propMgr, "Description");
            row.Material    = ReadProperty(propMgr, "Material");

            // If PartNo is not set, fall back to the file name without extension
            if (string.IsNullOrEmpty(row.PartNumber))
                row.PartNumber = Path.GetFileNameWithoutExtension(filePath);

            // ------------------------------------------------------------------
            // Read mass via IMassProperty on the component's model document
            // ------------------------------------------------------------------
            row.MassKg = GetMassKg(compDoc);
        }
        else
        {
            // Document not loaded (lightweight or suppressed path reached here
            // despite earlier filter — graceful fallback).
            row.PartNumber = Path.GetFileNameWithoutExtension(filePath);
            Console.WriteLine($"Warning: could not open component document for '{comp.Name2}'. " +
                              "Properties and mass will be empty.");
        }

        return row;
    }

    /// <summary>
    /// Reads a single custom property value using <c>ICustomPropertyManager.Get4</c>.
    /// Returns an empty string if the property does not exist.
    /// </summary>
    /// <param name="propMgr">The property manager for a document or configuration.</param>
    /// <param name="propName">Property name (case-insensitive in SOLIDWORKS).</param>
    private string ReadProperty(ICustomPropertyManager propMgr, string propName)
    {
        if (propMgr == null) return "";

        // Get4 signature:
        //   bool Get4(string FieldName, bool UseCached,
        //             out string ValOut,       // resolved value (equations evaluated)
        //             out string ResolvedValOut,
        //             out bool WasResolved)
        //
        // Pass UseCached = false to force a fresh read.
        // ValOut contains the raw (un-evaluated) text; ResolvedValOut has evaluated values.
        string valOut          = "";
        string resolvedValOut  = "";
        bool   wasResolved     = false;

        bool found = propMgr.Get4(propName, false, out valOut, out resolvedValOut, out wasResolved);

        if (!found || string.IsNullOrEmpty(resolvedValOut))
            return "";

        return resolvedValOut.Trim();
    }

    /// <summary>
    /// Returns the mass of a model document in kilograms using <c>IModelDoc2.Extension.CreateMassProperty</c>.
    /// Returns 0.0 if the mass cannot be computed (e.g., a drawing or empty part).
    /// </summary>
    private double GetMassKg(IModelDoc2 compDoc)
    {
        try
        {
            // IMassProperty is the preferred interface for accurate mass calculations.
            // It respects material assignments set in the model.
            IMassProperty massProp = compDoc.Extension.CreateMassProperty() as IMassProperty;

            if (massProp == null) return 0.0;

            // UseSystemUnits = true returns SI values (kg, m, etc.)
            massProp.UseSystemUnits = true;

            return massProp.Mass;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: could not get mass for '{compDoc.GetTitle()}': {ex.Message}");
            return 0.0;
        }
    }

    // -----------------------------------------------------------------------
    // Step 4 — Write CSV
    // -----------------------------------------------------------------------

    /// <summary>
    /// Writes BOM rows to a CSV file using <c>System.IO.StreamWriter</c>.
    /// Field values containing commas, double-quotes, or newlines are wrapped in
    /// double-quotes and any embedded double-quotes are escaped as two double-quotes
    /// (RFC 4180 compliant).
    /// </summary>
    private void WriteCsv(List<BomRow> rows, string csvPath)
    {
        // Ensure the output directory exists
        string dir = Path.GetDirectoryName(csvPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        // StreamWriter with UTF-8 BOM so Excel opens it without encoding issues
        using (var writer = new StreamWriter(csvPath, append: false,
                   encoding: new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: true)))
        {
            // Header row
            writer.WriteLine(BuildCsvLine(
                "Part Number", "Description", "Quantity", "Material", "Mass (kg)", "File Path"));

            // Data rows
            foreach (BomRow row in rows)
            {
                writer.WriteLine(BuildCsvLine(
                    row.PartNumber,
                    row.Description,
                    row.Quantity.ToString(),
                    row.Material,
                    row.MassKg.ToString("F4"),
                    row.FilePath));
            }
        }
    }

    /// <summary>
    /// Combines fields into a single CSV line, escaping each field per RFC 4180.
    /// </summary>
    private string BuildCsvLine(params string[] fields)
    {
        return string.Join(",", fields.Select(EscapeCsvField));
    }

    /// <summary>
    /// Wraps a field in double-quotes if it contains a comma, double-quote, or newline,
    /// and escapes any embedded double-quotes by doubling them.
    /// </summary>
    private string EscapeCsvField(string value)
    {
        if (value == null) value = "";

        bool needsQuoting = value.Contains(',')
                         || value.Contains('"')
                         || value.Contains('\n')
                         || value.Contains('\r');

        if (!needsQuoting) return value;

        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}

// ========== USAGE EXAMPLE ==========

public class Program
{
    public static void Main()
    {
        try
        {
            var swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
            IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;

            if (swDoc == null || swDoc.GetType() != (int)swDocumentTypes_e.swDocASSEMBLY)
            {
                Console.WriteLine("Please open an assembly document.");
                return;
            }

            string outputPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "BOM_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv");

            var extractor = new BomExtractor();

            // Flat/exploded BOM — sub-assembly parts listed individually
            int rowsWritten = extractor.ExtractBomToCsv(swDoc, outputPath, flattenSubAssemblies: true);

            Console.WriteLine($"Done. {rowsWritten} BOM rows written to:\n  {outputPath}");

            Marshal.ReleaseComObject(swDoc);
            Marshal.ReleaseComObject(swApp);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
        }
    }
}
```

### VBA
```vba
Option Explicit

' ============================================================
' Extract BOM to CSV — SOLIDWORKS VBA Macro
' ============================================================
' Reads PartNo, Description, Material, and mass from each
' component, deduplicates by file path, and writes a CSV.
'
' Usage: Open an assembly, then run Sub main().
' ============================================================

Dim swApp As SldWorks.SldWorks
Dim swDoc As SldWorks.ModelDoc2
Dim swAsm As SldWorks.AssemblyDoc

' Controls whether sub-assembly children are listed (True)
' or sub-assemblies appear as their own line items (False).
Const FLATTEN_SUBASSEMBLIES As Boolean = True

Sub main()
    Set swApp = Application.SldWorks
    Set swDoc = swApp.ActiveDoc

    If swDoc Is Nothing Then
        MsgBox "Please open an assembly.", vbExclamation
        Exit Sub
    End If

    If swDoc.GetType() <> swDocumentTypes_e.swDocASSEMBLY Then
        MsgBox "Active document is not an assembly.", vbExclamation
        Exit Sub
    End If

    Set swAsm = swDoc

    Dim outputPath As String
    outputPath = Environ("USERPROFILE") & "\Desktop\BOM_" & Format(Now, "yyyymmdd_hhmm") & ".csv"

    Dim rowsWritten As Integer
    rowsWritten = ExtractBomToCsv(outputPath, FLATTEN_SUBASSEMBLIES)

    MsgBox "Done. " & rowsWritten & " BOM rows written to:" & vbCrLf & outputPath, vbInformation
End Sub

' ---------------------------------------------------------------
' Main extraction routine
' ---------------------------------------------------------------
Function ExtractBomToCsv(csvPath As String, flattenSubAssemblies As Boolean) As Integer

    ' GetComponents(False) retrieves ALL components at all nesting levels.
    Dim rawComps() As Object
    rawComps = swAsm.GetComponents(False)

    If Not IsArray(rawComps) Then
        MsgBox "No components found in assembly.", vbExclamation
        ExtractBomToCsv = 0
        Exit Function
    End If

    ' --- First pass: collect qualifying instances -----------------------
    Dim i As Integer
    Dim qualifiedComps() As SldWorks.Component2
    Dim qualifiedCount As Integer
    ReDim qualifiedComps(UBound(rawComps))

    For i = 0 To UBound(rawComps)
        Dim comp As SldWorks.Component2
        Set comp = rawComps(i)

        ' Skip suppressed components
        If comp.IsSuppressed() Then GoTo NextComp

        Dim isSubAsm As Boolean
        isSubAsm = (LCase(Right(comp.GetPathName(), 7)) = ".sldasm")

        If flattenSubAssemblies Then
            ' Exploded BOM: include only leaf parts
            If Not isSubAsm Then
                Set qualifiedComps(qualifiedCount) = comp
                qualifiedCount = qualifiedCount + 1
            End If
        Else
            ' Top-level BOM: include direct children only (Name2 has no "/")
            If InStr(comp.Name2, "/") = 0 Then
                Set qualifiedComps(qualifiedCount) = comp
                qualifiedCount = qualifiedCount + 1
            End If
        End If

NextComp:
    Next i

    If qualifiedCount = 0 Then
        MsgBox "No qualifying components found.", vbExclamation
        ExtractBomToCsv = 0
        Exit Function
    End If

    ' --- Second pass: aggregate (deduplicate + count) -------------------
    ' Use parallel arrays as VBA lacks Dictionary in all environments.
    ' For large assemblies use Scripting.Dictionary (requires reference).
    Dim keys()   As String  ' normalised file paths
    Dim pnArr()  As String
    Dim descArr()  As String
    Dim matArr() As String
    Dim massArr() As Double
    Dim qtyArr()  As Integer
    Dim pathArr() As String
    Dim uniqueCount As Integer

    ReDim keys(qualifiedCount - 1)
    ReDim pnArr(qualifiedCount - 1)
    ReDim descArr(qualifiedCount - 1)
    ReDim matArr(qualifiedCount - 1)
    ReDim massArr(qualifiedCount - 1)
    ReDim qtyArr(qualifiedCount - 1)
    ReDim pathArr(qualifiedCount - 1)

    For i = 0 To qualifiedCount - 1
        Dim c As SldWorks.Component2
        Set c = qualifiedComps(i)

        Dim compPath As String
        compPath = c.GetPathName()

        Dim normKey As String
        normKey = LCase(compPath)
        If normKey = "" Then normKey = LCase(c.Name2)

        ' Check if key already exists
        Dim found As Boolean
        found = False
        Dim j As Integer
        For j = 0 To uniqueCount - 1
            If keys(j) = normKey Then
                qtyArr(j) = qtyArr(j) + 1
                found = True
                Exit For
            End If
        Next j

        If Not found Then
            keys(uniqueCount)    = normKey
            pathArr(uniqueCount) = compPath

            ' Read properties from component document
            Dim compDoc As SldWorks.ModelDoc2
            Set compDoc = c.GetModelDoc2()

            If Not compDoc Is Nothing Then
                pnArr(uniqueCount)   = ReadProperty(compDoc, "PartNo")
                descArr(uniqueCount) = ReadProperty(compDoc, "Description")
                matArr(uniqueCount)  = ReadProperty(compDoc, "Material")
                massArr(uniqueCount) = GetMassKg(compDoc)
            End If

            ' Fall back to file name if PartNo is absent
            If pnArr(uniqueCount) = "" Then
                Dim fname As String
                fname = Right(compPath, Len(compPath) - InStrRev(compPath, "\"))
                pnArr(uniqueCount) = Left(fname, InStrRev(fname, ".") - 1)
            End If

            qtyArr(uniqueCount) = 1
            uniqueCount = uniqueCount + 1
        End If
    Next i

    ' --- Third pass: write CSV ------------------------------------------
    Dim fileNum As Integer
    fileNum = FreeFile()

    Open csvPath For Output As #fileNum
        ' Header with UTF-8 BOM written separately by the OS; VBA file I/O
        ' does not support BOM injection, so open in Excel with Import Wizard
        ' if accented characters appear garbled.
        Print #fileNum, BuildCsvLine("Part Number", "Description", "Quantity", "Material", "Mass (kg)", "File Path")

        For i = 0 To uniqueCount - 1
            Print #fileNum, BuildCsvLine( _
                pnArr(i), _
                descArr(i), _
                CStr(qtyArr(i)), _
                matArr(i), _
                Format(massArr(i), "0.0000"), _
                pathArr(i))
        Next i
    Close #fileNum

    ExtractBomToCsv = uniqueCount
End Function

' ---------------------------------------------------------------
' Read a custom property value using ICustomPropertyManager.Get4
' Returns "" when the property does not exist.
' ---------------------------------------------------------------
Function ReadProperty(compDoc As SldWorks.ModelDoc2, propName As String) As String
    On Error GoTo PropError

    Dim ext As SldWorks.ModelDocExtension
    Set ext = compDoc.Extension

    ' Pass "" as configuration name to read file-level properties
    Dim propMgr As SldWorks.CustomPropertyManager
    Set propMgr = ext.CustomPropertyManager("")

    If propMgr Is Nothing Then
        ReadProperty = ""
        Exit Function
    End If

    Dim valOut As String
    Dim resolvedValOut As String
    Dim wasResolved As Boolean

    ' Get4: propName, UseCached=False, valOut, resolvedValOut, wasResolved
    Dim retVal As Boolean
    retVal = propMgr.Get4(propName, False, valOut, resolvedValOut, wasResolved)

    If retVal And resolvedValOut <> "" Then
        ReadProperty = Trim(resolvedValOut)
    ElseIf retVal And valOut <> "" Then
        ReadProperty = Trim(valOut)
    Else
        ReadProperty = ""
    End If
    Exit Function

PropError:
    ReadProperty = ""
End Function

' ---------------------------------------------------------------
' Returns mass in kilograms from IModelDoc2.
' Returns 0 on failure.
' ---------------------------------------------------------------
Function GetMassKg(compDoc As SldWorks.ModelDoc2) As Double
    On Error GoTo MassError

    Dim massProp As SldWorks.MassProperty
    Set massProp = compDoc.Extension.CreateMassProperty()

    If massProp Is Nothing Then
        GetMassKg = 0
        Exit Function
    End If

    massProp.UseSystemUnits = True
    GetMassKg = massProp.Mass
    Exit Function

MassError:
    GetMassKg = 0
End Function

' ---------------------------------------------------------------
' Combines fields into one RFC 4180 CSV line
' ---------------------------------------------------------------
Function BuildCsvLine(ParamArray fields() As Variant) As String
    Dim parts() As String
    ReDim parts(UBound(fields))

    Dim i As Integer
    For i = 0 To UBound(fields)
        parts(i) = EscapeCsvField(CStr(fields(i)))
    Next i

    BuildCsvLine = Join(parts, ",")
End Function

' ---------------------------------------------------------------
' Wraps a field in double-quotes if it contains , " or newline
' ---------------------------------------------------------------
Function EscapeCsvField(value As String) As String
    If InStr(value, ",") > 0 Or InStr(value, Chr(34)) > 0 _
            Or InStr(value, Chr(10)) > 0 Or InStr(value, Chr(13)) > 0 Then
        ' Escape embedded double-quotes by doubling them
        EscapeCsvField = Chr(34) & Replace(value, Chr(34), Chr(34) & Chr(34)) & Chr(34)
    Else
        EscapeCsvField = value
    End If
End Function
```

## How It Works

1. **`IAssemblyDoc.GetComponents(false)`** — Passing `false` returns every component at every nesting level in one flat array, including both parts (`.sldprt`) and sub-assemblies (`.sldasm`). This is the correct overload when you need the complete tree without writing recursive traversal code yourself.

2. **Flatten vs. top-level mode** — Because `GetComponents(false)` already returns all nested parts, the "flatten" mode simply filters out sub-assembly nodes (path ends in `.sldasm`). The "top-level" mode instead keeps only components whose `Name2` contains no `"/"` separator (SOLIDWORKS uses `ParentName/ChildName` notation for nested instances).

3. **`IComponent2.IsSuppressed()`** — Always called before reading any property. Suppressed components have no geometry in the BOM and their documents may be unloaded; skipping them prevents null-reference errors downstream.

4. **`IComponent2.Name2`** — The instance name as it appears in the FeatureManager tree (e.g., `"Bracket-1"`). Distinct from the file name; two instances of the same file have the same path but different `Name2` values.

5. **`IComponent2.GetPathName()`** — Returns the absolute file-system path of the referenced document. Used as the deduplication key when aggregating quantity counts.

6. **`IModelDocExtension.CustomPropertyManager`** — Accessed via `compDoc.Extension.get_CustomPropertyManager(configName)`. Pass `""` for file-level properties (not configuration-specific). Returns an `ICustomPropertyManager` interface.

7. **`ICustomPropertyManager.Get4(name, useCached, out valOut, out resolvedValOut, out wasResolved)`** — The preferred overload; `resolvedValOut` contains equations evaluated to their final values (e.g., `"$PRPSHEET:Material"` is resolved to `"Stainless Steel"`). Always use `Get4` over older `Get`, `Get2`, `Get3`.

8. **`IMassProperty.Mass`** — Created via `IModelDocExtension.CreateMassProperty()`. Setting `UseSystemUnits = true` guarantees the value is in kilograms regardless of the document's unit system.

9. **CSV escaping** — RFC 4180: fields containing commas, double-quotes, or newlines are wrapped in double-quotes; any embedded double-quote character is represented as two consecutive double-quotes (`""`).

## Common Pitfalls

- **Problem:** `GetModelDoc2()` returns null for some components.
  - **Fix:** These are lightweight (not fully loaded) components. Either open the assembly in resolved mode (`swOpenDocOptions_e.swOpenDocOptions_LoadLightweight` not set), or call `comp.ResolveAllLightWeightComponents(false)` before iterating. The recipe handles null gracefully by falling back to the file name.

- **Problem:** `Get4` returns `false` for every property.
  - **Fix:** Confirm the property name matches exactly (SOLIDWORKS property names are case-insensitive but must match spelling). Use SOLIDWORKS → File → Properties to verify the stored name. Common alternatives: `"Part Number"` (with space), `"DESCRIPTION"`, `"PN"`.

- **Problem:** Mass is 0.0 for all parts.
  - **Fix:** Verify the part has a material assigned (right-click part → Material). Parts with no assigned material return 0 from `IMassProperty.Mass`. Alternatively, retrieve mass via `IComponent2.GetMass()` which uses density from the appearance material as a fallback.

- **Problem:** Sub-assemblies appear as duplicate rows in the flat BOM.
  - **Fix:** In `flattenSubAssemblies = true` mode the filter `!isSubAssembly` must match `.sldasm` extensions correctly. Check that `GetPathName()` is not empty before testing extension — virtual components have empty paths and must be keyed by `Name2` instead.

- **Problem:** CSV opens with garbled characters in Excel.
  - **Fix:** The C# version writes a UTF-8 BOM (`UTF8Encoding(true)`) which Excel recognises. The VBA version cannot inject a BOM via `Print #`; use Excel's Text Import Wizard and select UTF-8 encoding, or save as ANSI if your part names contain only ASCII characters.

- **Problem:** Component count differs from SOLIDWORKS's own BOM table.
  - **Fix:** SOLIDWORKS BOM tables can be configured to show "indented" or "parts only" and to exclude items set as "BOM excluded" via `IComponent2.ExcludeFromBOM`. Add a check for `comp.ExcludeFromBOM == true` and skip those components to match SOLIDWORKS's native BOM output.

## Variations

### Variation 1: Include Configuration-Specific Properties
```csharp
// Read properties from the referenced configuration instead of file level
string configName = comp.ReferencedConfiguration;
ICustomPropertyManager configPropMgr = ext.get_CustomPropertyManager(configName);
string configDescription = ReadProperty(configPropMgr, "Description");
```

### Variation 2: Respect the "Exclude from BOM" Flag
```csharp
// IComponent2.ExcludeFromBOM returns true when the user has ticked
// "Exclude from bill of materials" in component properties.
if (comp.ExcludeFromBOM) continue;
```

### Variation 3: Add Level / Parent Column for Indented BOM
```csharp
// Name2 uses "/" to separate hierarchy levels, e.g. "Gearbox-1/Shaft-2"
int level = comp.Name2.Split('/').Length - 1;
string parentName = level > 0
    ? comp.Name2.Substring(0, comp.Name2.LastIndexOf('/'))
    : "(root)";
```

### Variation 4: Write Tab-Separated Values for Excel Paste
```csharp
// Replace the comma separator in BuildCsvLine with a tab
// and use .tsv extension; Excel opens TSV files directly without
// the import wizard.
private string BuildTsvLine(params string[] fields)
    => string.Join("\t", fields);  // Tab-separated; no quoting needed for simple values
```

## Related Recipes
- [get-components.md](../assemblies/get-components.md) — Retrieving and inspecting component instances
- [navigate-assembly-tree.md](../assemblies/navigate-assembly-tree.md) — Walking the full component hierarchy
- [batch-export-components.md](../assemblies/batch-export-components.md) — Exporting individual component files
