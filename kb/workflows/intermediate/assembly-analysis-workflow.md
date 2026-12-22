---
title: "Assembly Analysis Workflow"
type: workflow
layer: B
tasks: [assembly-analysis-workflow, analysis-workflow, intermediate, workflow]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Assembly Analysis Workflow

**Complexity:** Moderate
**Typical Implementation Time:** 6-8 hours
**Use When:** Analyzing large assemblies programmatically (BOM extraction, weight rollup, component counting, configuration analysis)

## Overview

This workflow covers programmatic analysis of SOLIDWORKS assemblies: walking the component tree, extracting properties, calculating mass/volume properties, and generating reports. Key challenge: large assemblies can be slow to traverse; this workflow includes performance optimization patterns.

Typical use cases: auto-generate BOMs, sum component weights, validate configurations, export assembly metadata to ERP.

## Architecture

```
Assembly File
    ↓
Open (lightweight or resolved)
    ↓
Traverse Component Tree
    ├─ Get component properties
    ├─ Get mass properties (weight)
    ├─ Check suppression state
    └─ Recurse into sub-assemblies
    ↓
Aggregate Results
    ├─ BOM (parts list)
    ├─ Weight rollup
    └─ Configuration analysis
    ↓
Export Report (CSV, Excel, JSON)
```

## Step-by-Step Implementation

### Step 1: Open Assembly (Lightweight vs. Resolved)

**Goal:** Load assembly with appropriate detail level.

**Key APIs:** `OpenDoc6()`, lightweight mode flag

```csharp
private static IAssemblyDoc OpenAssembly(ISldWorks swApp, string filePath, bool lightweight = true)
{
    int errors = 0;
    int warnings = 0;

    int options = (int)swOpenDocOptions_e.swOpenDocOptions_Silent;

    // Lightweight mode: components not fully resolved
    if (lightweight)
    {
        options |= (int)swOpenDocOptions_e.swOpenDocOptions_LoadLightweight;
    }

    IModelDoc2 swDoc = swApp.OpenDoc6(
        filePath,
        (int)swDocumentTypes_e.swDocASSEMBLY,
        options,
        "",
        ref errors,
        ref warnings);

    if (swDoc == null)
    {
        Console.WriteLine($"Failed to open assembly: error {errors}");
        return null;
    }

    return (IAssemblyDoc)swDoc;
}
```

### Step 2: Traverse Component Tree Recursively

**Goal:** Walk the assembly hierarchy, visiting all components.

**Key APIs:** `GetComponents()`, recursion for sub-assemblies

```csharp
public class ComponentTreeWalker
{
    private List<ComponentInfo> _allComponents = new();
    private ISldWorks _swApp;

    public ComponentTreeWalker(ISldWorks swApp)
    {
        _swApp = swApp;
    }

    /// <summary>
    /// Traverse entire assembly tree and collect component info.
    /// </summary>
    public List<ComponentInfo> WalkAssembly(IAssemblyDoc asmDoc)
    {
        _allComponents.Clear();

        var topLevelComponents = (object[])asmDoc.GetComponents(false);  // false = top level only
        if (topLevelComponents != null)
        {
            foreach (IComponent2 comp in topLevelComponents)
            {
                WalkComponent(comp, depth: 0, parentPath: "");
            }
        }

        return _allComponents;
    }

    private void WalkComponent(IComponent2 comp, int depth, string parentPath)
    {
        string componentPath = string.IsNullOrEmpty(parentPath)
            ? comp.Name2
            : $"{parentPath}/{comp.Name2}";

        // Collect component info
        var info = new ComponentInfo
        {
            Name = comp.Name2,
            ReferencedFile = comp.GetPathName(),
            Quantity = 1,  // Single instance (configurations may differ)
            Suppressed = comp.IsSuppressed() > 0,
            ConfigurationName = comp.ReferencedConfiguration,
            Depth = depth,
            FullPath = componentPath
        };

        _allComponents.Add(info);

        // If this component is a sub-assembly, recurse
        if (comp.GetSuppressed() == 0 && IsSubAssembly(comp))  // Not suppressed and is assembly
        {
            try
            {
                IAssemblyDoc subAsm = OpenSubAssembly(comp);
                if (subAsm != null)
                {
                    var subComponents = (object[])subAsm.GetComponents(false);
                    if (subComponents != null)
                    {
                        foreach (IComponent2 subComp in subComponents)
                        {
                            WalkComponent(subComp, depth + 1, componentPath);
                        }
                    }

                    _swApp.CloseDoc(subAsm.GetTitle());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error walking sub-assembly {comp.Name2}: {ex.Message}");
            }
        }
    }

    private bool IsSubAssembly(IComponent2 comp)
    {
        string filePath = comp.GetPathName();
        if (string.IsNullOrEmpty(filePath)) return false;

        return filePath.EndsWith(".SLDASM", StringComparison.OrdinalIgnoreCase);
    }

    private IAssemblyDoc OpenSubAssembly(IComponent2 comp)
    {
        string filePath = comp.GetPathName();
        if (string.IsNullOrEmpty(filePath)) return null;

        int errors = 0;
        int warnings = 0;
        int options = (int)swOpenDocOptions_e.swOpenDocOptions_Silent |
                     (int)swOpenDocOptions_e.swOpenDocOptions_LoadLightweight;

        IModelDoc2 swDoc = _swApp.OpenDoc6(
            filePath,
            (int)swDocumentTypes_e.swDocASSEMBLY,
            options,
            "",
            ref errors,
            ref warnings);

        return swDoc as IAssemblyDoc;
    }
}

public class ComponentInfo
{
    public string Name { get; set; }
    public string ReferencedFile { get; set; }
    public int Quantity { get; set; }
    public bool Suppressed { get; set; }
    public string ConfigurationName { get; set; }
    public int Depth { get; set; }
    public string FullPath { get; set; }
}
```

### Step 3: Extract Mass Properties

**Goal:** Get weight and volume for components (requires resolving geometry).

**Key APIs:** `GetMassProperties()`, but only after components are loaded

```csharp
public class MassPropertyAnalyzer
{
    private ISldWorks _swApp;

    public MassPropertyAnalyzer(ISldWorks swApp)
    {
        _swApp = swApp;
    }

    /// <summary>
    /// Get weight of a component.
    /// Warning: Requires opening the referenced document and resolving geometry.
    /// </summary>
    public double GetComponentWeight(IComponent2 comp)
    {
        try
        {
            // Get the referenced document (the part or sub-assembly)
            IModelDoc2 refDoc = comp.GetModelDoc();

            if (refDoc == null)
            {
                // Doc not loaded; open it
                string refPath = comp.GetPathName();
                refDoc = OpenDocument(refPath);
                if (refDoc == null) return 0;
            }

            // Get mass properties
            double weight = GetDocumentWeight(refDoc);

            return weight;
        }
        catch
        {
            return 0;  // Return 0 if unable to calculate
        }
    }

    private double GetDocumentWeight(IModelDoc2 swDoc)
    {
        try
        {
            IModelDoc2 doc = swDoc;

            if (doc.GetType() == (int)swDocumentTypes_e.swDocPART)
            {
                IPartDoc part = (IPartDoc)doc;
                var massProps = part.GetMassProperties(0);

                if (massProps != null && massProps.Length > 0)
                {
                    // Mass is typically in kg; convert if needed
                    double mass = (double)massProps[1];  // Index 1 is mass
                    return mass;
                }
            }
            else if (doc.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY)
            {
                IAssemblyDoc asm = (IAssemblyDoc)doc;
                var massProps = asm.GetMassProperties(0);

                if (massProps != null && massProps.Length > 0)
                {
                    double mass = (double)massProps[1];
                    return mass;
                }
            }

            return 0;
        }
        catch
        {
            return 0;
        }
    }

    private IModelDoc2 OpenDocument(string filePath)
    {
        int errors = 0;
        int warnings = 0;

        return _swApp.OpenDoc6(
            filePath,
            (int)swDocumentTypes_e.swDocNONE,
            (int)swOpenDocOptions_e.swOpenDocOptions_Silent,
            "",
            ref errors,
            ref warnings);
    }
}
```

### Step 4: Generate Bill of Materials (BOM)

**Goal:** Extract unique parts list from assembly.

**Key APIs:** Component tree walking, deduplication

```csharp
public class BOMGenerator
{
    /// <summary>
    /// Extract BOM from assembly (unique parts with quantities).
    /// </summary>
    public List<BOMItem> GenerateBOM(IAssemblyDoc asmDoc)
    {
        var walker = new ComponentTreeWalker(_swApp);
        var allComponents = walker.WalkAssembly(asmDoc);

        // Group by referenced file path (same part = same file)
        var bomDict = new Dictionary<string, BOMItem>();

        foreach (var comp in allComponents)
        {
            if (comp.Suppressed) continue;  // Skip suppressed

            if (bomDict.TryGetValue(comp.ReferencedFile, out var bomItem))
            {
                bomItem.Quantity++;
            }
            else
            {
                bomDict[comp.ReferencedFile] = new BOMItem
                {
                    PartNumber = Path.GetFileNameWithoutExtension(comp.ReferencedFile),
                    PartName = comp.Name,
                    FilePath = comp.ReferencedFile,
                    Quantity = 1
                };
            }
        }

        return bomDict.Values.ToList();
    }
}

public class BOMItem
{
    public string PartNumber { get; set; }
    public string PartName { get; set; }
    public string FilePath { get; set; }
    public int Quantity { get; set; }
}
```

### Step 5: Analyze Configurations

**Goal:** Extract information about assembly configurations.

**Key APIs:** `GetConfigurationNames()`, component visibility in configurations

```csharp
public class ConfigurationAnalyzer
{
    private ISldWorks _swApp;

    public ConfigurationAnalyzer(ISldWorks swApp)
    {
        _swApp = swApp;
    }

    /// <summary>
    /// List all configurations and component visibility.
    /// </summary>
    public List<ConfigurationInfo> AnalyzeConfigurations(IAssemblyDoc asmDoc)
    {
        var configs = new List<ConfigurationInfo>();

        object[] configNames = (object[])asmDoc.GetConfigurationNames();

        if (configNames != null)
        {
            foreach (string configName in configNames)
            {
                var config = new ConfigurationInfo { Name = configName };

                // Activate configuration
                asmDoc.ShowConfiguration(configName);

                // Get active components in this config
                object[] comps = (object[])asmDoc.GetComponents(false);
                if (comps != null)
                {
                    config.ComponentCount = comps.Length;
                    config.SuppressedCount = comps.Cast<IComponent2>()
                        .Count(c => c.IsSuppressed() > 0);
                }

                configs.Add(config);
            }
        }

        return configs;
    }
}

public class ConfigurationInfo
{
    public string Name { get; set; }
    public int ComponentCount { get; set; }
    public int SuppressedCount { get; set; }
}
```

### Step 6: Generate Reports

**Goal:** Export analysis results to CSV or Excel.

**Key APIs:** File I/O, CsvHelper (optional)

```csharp
public class ReportGenerator
{
    /// <summary>
    /// Export BOM to CSV.
    /// </summary>
    public static void ExportBOMToCsv(List<BOMItem> bom, string outputPath)
    {
        using (var writer = new StreamWriter(outputPath))
        {
            writer.WriteLine("PartNumber,PartName,Quantity");
            foreach (var item in bom)
            {
                writer.WriteLine($"\"{item.PartNumber}\",\"{item.PartName}\",{item.Quantity}");
            }
        }

        Console.WriteLine($"BOM exported to {outputPath}");
    }

    /// <summary>
    /// Export component list to CSV with hierarchy.
    /// </summary>
    public static void ExportComponentsToCsv(List<ComponentInfo> components, string outputPath)
    {
        using (var writer = new StreamWriter(outputPath))
        {
            writer.WriteLine("Depth,ComponentName,ReferencedFile,Suppressed,FullPath");

            foreach (var comp in components.OrderBy(c => c.Depth).ThenBy(c => c.Name))
            {
                string indent = new string(' ', comp.Depth * 2);
                writer.WriteLine(
                    $"{comp.Depth},\"{indent}{comp.Name}\",\"{comp.ReferencedFile}\",{comp.Suppressed},\"{comp.FullPath}\"");
            }
        }

        Console.WriteLine($"Components exported to {outputPath}");
    }

    /// <summary>
    /// Generate summary report.
    /// </summary>
    public static void PrintSummary(IAssemblyDoc asmDoc, List<ComponentInfo> components, List<BOMItem> bom)
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine("Assembly Analysis Report");
        Console.WriteLine(new string('=', 60));
        Console.WriteLine($"Assembly: {asmDoc.GetTitle()}");
        Console.WriteLine($"Total Components: {components.Count}");
        Console.WriteLine($"Unique Parts: {bom.Count}");
        Console.WriteLine($"Total Weight: {CalculateTotalWeight(components)} kg");
        Console.WriteLine($"Max Depth: {components.Max(c => c.Depth)}");
        Console.WriteLine($"Suppressed: {components.Count(c => c.Suppressed)}");
    }

    private static double CalculateTotalWeight(List<ComponentInfo> components)
    {
        // Placeholder; would require opening each part
        return 0;
    }
}
```

### Step 7: Full Workflow

**Goal:** Orchestrate the complete analysis.

```csharp
private static void AnalyzeAssembly(ISldWorks swApp, string assemblyPath)
{
    Console.WriteLine($"Analyzing: {assemblyPath}\n");

    // Open assembly
    IAssemblyDoc asmDoc = OpenAssembly(swApp, assemblyPath, lightweight: true);
    if (asmDoc == null) return;

    try
    {
        // Walk tree
        var walker = new ComponentTreeWalker(swApp);
        var components = walker.WalkAssembly(asmDoc);
        Console.WriteLine($"Found {components.Count} components");

        // Generate BOM
        var bomGen = new BOMGenerator();
        var bom = bomGen.GenerateBOM(asmDoc);
        Console.WriteLine($"BOM has {bom.Count} unique parts");

        // Analyze configurations
        var configAnalyzer = new ConfigurationAnalyzer(swApp);
        var configs = configAnalyzer.AnalyzeConfigurations(asmDoc);
        Console.WriteLine($"Found {configs.Count} configurations");

        // Export reports
        string outputFolder = Path.GetDirectoryName(assemblyPath);
        ReportGenerator.ExportBOMToCsv(bom, Path.Combine(outputFolder, "bom.csv"));
        ReportGenerator.ExportComponentsToCsv(components, Path.Combine(outputFolder, "components.csv"));

        // Summary
        ReportGenerator.PrintSummary(asmDoc, components, bom);
    }
    finally
    {
        swApp.CloseDoc(asmDoc.GetTitle());
    }
}
```

## Error Handling Strategy

| Scenario | Detection | Recovery |
|----------|-----------|----------|
| Sub-assembly file missing | OpenDocument returns null | Log warning, skip sub-assembly |
| Component reference broken | GetPathName() empty or invalid | Skip, log as unresolved |
| Mass properties unavailable | GetMassProperties() returns null | Return 0 for weight |
| Configuration not found | ShowConfiguration fails | Continue to next config |
| Large assembly timeout | Operation exceeds timeout | Use lightweight mode, process in chunks |

## Performance Considerations

- **Lightweight mode:** Opening assemblies in lightweight mode is much faster (no geometry loading)
- **Avoid recursive opening:** Only open sub-assemblies when necessary
- **Batch operations:** Process multiple assemblies in a loop, not nested
- **Typical speed:** ~5-20 seconds for lightweight tree walk on 500-component assembly
- **Mass properties:** Extremely slow for large assemblies (requires geometry); consider skipping

## Testing Checklist

- [ ] Walk simple assembly (5-10 components) and verify all found
- [ ] Walk nested assembly and verify depth tracking
- [ ] Generate BOM and verify quantities are correct
- [ ] Test with suppressed components (verify excluded)
- [ ] Test configuration switching and verify component counts
- [ ] Export CSV reports and verify format
- [ ] Test with missing reference file (verify graceful handling)
- [ ] Performance test on 500+ component assembly

## Common Variations

**Variation 1: Filter Components by Type**
```csharp
var partComponents = components.Where(c => c.ReferencedFile.EndsWith(".SLDPRT")).ToList();
var assemblyComponents = components.Where(c => c.ReferencedFile.EndsWith(".SLDASM")).ToList();
```

**Variation 2: Calculate Assembly Weight (slow)**
```csharp
var massAnalyzer = new MassPropertyAnalyzer(swApp);
double totalWeight = components
    .Where(c => !c.Suppressed)
    .Sum(c => massAnalyzer.GetComponentWeight(/*comp*/));
```

**Variation 3: Export to Excel**
```csharp
// Use EPPlus or ClosedXML for Excel export
using (var package = new ExcelPackage())
{
    var ws = package.Workbook.Worksheets.Add("BOM");
    ws.Cells[1, 1].Value = "Part Number";
    // ... populate rows ...
}
```
