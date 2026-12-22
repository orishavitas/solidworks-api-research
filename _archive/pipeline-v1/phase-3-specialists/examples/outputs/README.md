# SOLIDWORKS API Cookbook - Practical Examples

**Status:** Complete ✓
**Generated:** 2026-03-26
**Total Recipes:** 15 core recipes + index & gap analysis

---

## Overview

This directory contains a comprehensive, practical cookbook of SOLIDWORKS API examples organized by category and difficulty level. All recipes include working C# (and VBA where applicable) code examples, explanations of how the code works, common pitfalls, and variations.

**Goal:** Provide engineers and developers with copy-paste-ready code patterns to automate SOLIDWORKS workflows without needing to decipher complex documentation or GitHub examples.

---

## What's Included

### Core Recipe Files (15)

**Connection & Setup (3 recipes)**
- `connection-setup/connect-csharp-standalone.md` — Get running SOLIDWORKS instance from C#
- `connection-setup/connect-vba-macro.md` — VBA macro entry point pattern
- `connection-setup/project-setup-dotnet.md` — .NET project configuration with NuGet

**Document Management (4 recipes)**
- `document-management/open-save-document.md` — Open parts/assemblies/drawings and save with error handling
- `document-management/batch-export-step.md` — Convert folder of files to STEP format
- `document-management/batch-export-pdf.md` — Batch export drawings to PDF
- `document-management/get-set-custom-properties.md` — Read/write metadata on documents

**Features (3 recipes)**
- `features/iterate-feature-tree.md` — Walk through all features in a model
- `features/read-extrude-parameters.md` — Get/set extrude feature depth and properties
- `features/suppress-unsuppress-feature.md` — Hide/show features programmatically

**Assemblies (3 recipes)**
- `assemblies/get-components.md` — Get all components and analyze BOMs
- `assemblies/navigate-assembly-tree.md` — Walk nested sub-assembly hierarchy
- `assemblies/batch-export-components.md` — Extract individual components from assembly

**Drawings (1 recipe)**
- `drawings/insert-note-annotation.md` — Add text notes to drawing sheets

**Add-ins (1 recipe)**
- `add-ins/basic-addin-skeleton.md` — Minimal ISwAddin implementation for loading with SOLIDWORKS

### Supporting Documents

- **`cookbook-index.md`** — Master index with quick reference table, API patterns, learning paths
- **`missing-examples.md`** — Gap analysis of use cases not yet covered, with implementation roadmap

---

## Quick Start

### New to SOLIDWORKS API?

1. Read: [cookbook-index.md](cookbook-index.md) — Introduction and overview
2. Start with: [Connection & Setup](connection-setup/) recipes
3. Practice with: [Document Management](document-management/) recipes
4. Explore: Category that matches your use case

### Looking for Specific Functionality?

Use the **Quick Reference Table** in [cookbook-index.md](cookbook-index.md) to find recipes by:
- Category (connection, documents, features, assemblies, drawings, add-ins)
- Difficulty (Basic, Intermediate, Advanced)
- Language (C#, VBA, or both)
- API used

### Copy-Paste Ready Code

Every recipe includes:
```csharp
// Full working C# example (C# 8+, idiomatic)
using SolidWorks.Interop.sldworks;

public class MyFeature {
    // Complete, compilable code
    // With inline comments
    // And error handling
}
```

---

## Organization

```
outputs/
├── README.md                          (this file)
├── cookbook-index.md                  (master index & quick reference)
├── missing-examples.md                (gap analysis & roadmap)
│
├── connection-setup/
│   ├── connect-csharp-standalone.md
│   ├── connect-vba-macro.md
│   └── project-setup-dotnet.md
│
├── document-management/
│   ├── open-save-document.md
│   ├── batch-export-step.md
│   ├── batch-export-pdf.md
│   └── get-set-custom-properties.md
│
├── features/
│   ├── iterate-feature-tree.md
│   ├── read-extrude-parameters.md
│   └── suppress-unsuppress-feature.md
│
├── assemblies/
│   ├── get-components.md
│   ├── navigate-assembly-tree.md
│   └── batch-export-components.md
│
├── drawings/
│   └── insert-note-annotation.md
│
└── add-ins/
    └── basic-addin-skeleton.md
```

---

## Recipe Template

Each recipe follows this structure:

```markdown
# [Task Name]

**Difficulty:** Basic | Intermediate | Advanced
**Category:** [category]
**APIs Used:** [ISldWorks, IModelDoc2, etc.]
**Language:** C# / VBA / Both

## Use Case
[2-3 sentences: when and why you'd need this]

## Prerequisites
[Environment and setup requirements]

## Code Example
### C#
[Complete, working code with comments]

### VBA (if applicable)
[VBA equivalent]

## How It Works
[Step-by-step explanation]

## Common Pitfalls
- **Problem:** ... → **Fix:** ...

## Variations
[Related use cases and adaptations]

## Related Recipes
[Links to connected recipes]
```

---

## Code Quality Standards

All recipes follow these practices:

✓ **Idiomatic C# 8+** with null coalescing, pattern matching
✓ **Proper error handling** — Try-catch, null checks, return codes
✓ **Resource cleanup** — `Marshal.ReleaseComObject()` for COM references
✓ **SOLIDWORKS patterns** — `AccessSelections()` before reading feature data, rebuild after changes
✓ **Inline documentation** — Every non-obvious line explained
✓ **Real-world examples** — Usage patterns beyond toy examples

---

## Common API Patterns

### Connection
```csharp
// C# Standalone
var swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
IModelDoc2 swDoc = swApp.ActiveDoc;

// VBA Macro
Set swApp = Application.SldWorks
Set swDoc = swApp.ActiveDoc
```

### Opening Documents
```csharp
int errors = 0, warnings = 0;
IModelDoc2 doc = swApp.OpenDoc6(path, type, options, "", ref errors, ref warnings);
if (doc == null) return; // Handle error
```

### Iterating Features
```csharp
IFeature swFeat = swDoc.FirstFeature();
while (swFeat != null) {
    Console.WriteLine(swFeat.Name);
    swFeat = swFeat.GetNextFeature();
}
```

### Saving Documents
```csharp
int errors = 0, warnings = 0;
bool success = swDoc.Save3(swSaveAsOptions_Silent, ref errors, ref warnings);
```

---

## Common Use Cases Covered

| Use Case | Recipe |
|----------|--------|
| Batch convert drawings to PDF | [batch-export-pdf.md](document-management/batch-export-pdf.md) |
| Extract assembly BOMs | [get-components.md](assemblies/get-components.md) |
| Export files to STEP | [batch-export-step.md](document-management/batch-export-step.md) |
| Modify part parameters | [read-extrude-parameters.md](features/read-extrude-parameters.md) |
| Add manufacturing notes | [insert-note-annotation.md](drawings/insert-note-annotation.md) |
| Analyze assembly structure | [navigate-assembly-tree.md](assemblies/navigate-assembly-tree.md) |
| Manage revisions/metadata | [get-set-custom-properties.md](document-management/get-set-custom-properties.md) |
| Create custom add-in | [basic-addin-skeleton.md](add-ins/basic-addin-skeleton.md) |

---

## Getting Started

### For C# Developers

1. Add NuGet references:
   ```bash
   Install-Package SolidWorks.Interop.sldworks
   Install-Package SolidWorks.Interop.swconst
   ```

2. Follow [project-setup-dotnet.md](connection-setup/project-setup-dotnet.md)

3. Start with [connect-csharp-standalone.md](connection-setup/connect-csharp-standalone.md)

### For VBA Macro Users

1. Open SOLIDWORKS
2. Tools → Macro → Edit Macro
3. Follow [connect-vba-macro.md](connection-setup/connect-vba-macro.md) template
4. Copy code from any recipe's VBA section

### For Add-in Development

1. Create Class Library in Visual Studio
2. Add SOLIDWORKS NuGet references
3. Follow [basic-addin-skeleton.md](add-ins/basic-addin-skeleton.md)
4. Register with RegAsm.exe

---

## Recipe Completion Status

| Category | # | Basic | Intermediate | Advanced |
|----------|---|-------|--------------|----------|
| Connection Setup | 3 | 3 | - | - |
| Document Management | 4 | 2 | 2 | - |
| Features | 3 | 2 | 1 | - |
| Assemblies | 3 | 1 | 2 | - |
| Drawings | 1 | - | 1 | - |
| Add-ins | 1 | - | 1 | - |
| **Total** | **15** | **8** | **7** | **-** |

---

## Missing Use Cases

See [missing-examples.md](missing-examples.md) for:
- **18 identified use cases** not yet covered
- **Priority breakdown** (High, Medium, Low)
- **Effort estimates** for each
- **Implementation roadmap**

Top missing recipes (in priority order):
1. Extract BOM to CSV/Excel
2. PropertyManager Pages (custom UI)
3. Feature parameter modification (general)
4. Document Manager API (lightweight metadata)
5. Configuration management

---

## Framework Recommendations

### Pure SOLIDWORKS API
- ✓ Best for: Simple scripts, learning, straightforward workflows
- ✓ Recipes: All 15 core recipes use pure API
- ✓ Advantage: No dependencies beyond SOLIDWORKS

### SwEx Framework
- ✓ Best for: Professional add-ins, PropertyManager pages, macro features
- ✓ Simplifies: Menu/toolbar management, macro feature registration, property pages
- ✗ Requires: Installation, learning curve
- **Link:** https://github.com/xarial/xcad

### xCAD Framework
- ✓ Best for: Complete application development with SOLIDWORKS
- ✓ Advantage: Abstracts complexity, modern patterns
- ✗ Requires: Significant learning investment
- **Link:** https://github.com/xarial/xcad

**Recommendation for beginners:** Start with pure API (this cookbook). Move to SwEx if building professional add-ins.

---

## Troubleshooting

### "Could not load COM object"
→ Check SOLIDWORKS is installed and running. See [connect-csharp-standalone.md](connection-setup/connect-csharp-standalone.md)

### "Could not add reference to Interop assembly"
→ Install NuGet package instead. See [project-setup-dotnet.md](connection-setup/project-setup-dotnet.md)

### "Object reference not set to null"
→ Check null returns before using API objects. Every recipe handles this.

### "File is locked and cannot be saved"
→ Ensure `Marshal.ReleaseComObject()` is called. See resource cleanup patterns.

### "Feature parameters return empty values"
→ Must call `AccessSelections()` before reading. See [read-extrude-parameters.md](features/read-extrude-parameters.md)

---

## Contributing

To add new recipes:

1. **Use template** from any existing recipe
2. **Include C# example** (required); VBA optional
3. **Document pitfalls** from real usage
4. **Add variations** for related tasks
5. **Update index** in cookbook-index.md
6. **Follow naming:** `kebab-case.md`

---

## Version History

**1.0** (2026-03-26)
- 15 core recipes across 6 categories
- Complete index with quick reference
- Gap analysis and roadmap for future recipes
- All C# code in modern idioms (8.0+)
- VBA examples for shared recipes

---

## Sources

Created from analysis of:
- **phase-2-notebooklm/outputs/baseline-summaries/** — API patterns and use cases
- **phase-1-acquisition/outputs/raw-sources/examples/github/** — Top open-source examples
- **CodeStack, xarial, CAD-Booster** — Community best practices

---

## License & Attribution

These recipes synthesize public SOLIDWORKS API patterns. Code examples are yours to use freely in personal and commercial projects.

---

## Next Steps

1. **Read** [cookbook-index.md](cookbook-index.md)
2. **Choose** a recipe matching your use case
3. **Copy** the code example
4. **Adapt** for your specific workflow
5. **Refer** back to "Common Pitfalls" when debugging

---

**Questions?** Check [cookbook-index.md](cookbook-index.md) for API reference, or review [missing-examples.md](missing-examples.md) for planned recipes.
