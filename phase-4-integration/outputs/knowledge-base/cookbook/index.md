# Cookbook — Recipe Index

**15 recipes** across 6 categories | C# and VBA examples
**Last Updated:** 2026-03-26

---

## Quick Task Lookup

| How do I... | Recipe | Difficulty |
|---|---|---|
| Connect to SOLIDWORKS from C# | [connect-csharp-standalone](./connection-setup/connect-csharp-standalone.md) | Basic |
| Write a VBA macro | [connect-vba-macro](./connection-setup/connect-vba-macro.md) | Basic |
| Set up a new .NET project | [project-setup-dotnet](./connection-setup/project-setup-dotnet.md) | Basic |
| Open a SOLIDWORKS file | [open-save-document](./document-management/open-save-document.md) | Basic |
| Save a document | [open-save-document](./document-management/open-save-document.md) | Basic |
| Read a custom property | [get-set-custom-properties](./document-management/get-set-custom-properties.md) | Basic |
| Write a custom property | [get-set-custom-properties](./document-management/get-set-custom-properties.md) | Basic |
| Export a file to STEP format | [batch-export-step](./document-management/batch-export-step.md) | Intermediate |
| Export drawings to PDF | [batch-export-pdf](./document-management/batch-export-pdf.md) | Intermediate |
| List all features in a part | [iterate-feature-tree](./features/iterate-feature-tree.md) | Basic |
| Check feature type | [iterate-feature-tree](./features/iterate-feature-tree.md) | Basic |
| Hide a feature | [suppress-unsuppress-feature](./features/suppress-unsuppress-feature.md) | Basic |
| Read extrude depth | [read-extrude-parameters](./features/read-extrude-parameters.md) | Intermediate |
| List assembly components | [get-components](./assemblies/get-components.md) | Basic |
| Walk the full assembly tree | [navigate-assembly-tree](./assemblies/navigate-assembly-tree.md) | Intermediate |
| Export each component to STEP | [batch-export-components](./assemblies/batch-export-components.md) | Intermediate |
| Add a text note to a drawing | [insert-note-annotation](./drawings/insert-note-annotation.md) | Intermediate |
| Create a SOLIDWORKS add-in | [basic-addin-skeleton](./add-ins/basic-addin-skeleton.md) | Intermediate |

---

## Recipes by Category

### Connection & Setup (3 recipes)

All three are **Basic** difficulty and should be done before any other recipe.

| Recipe | Language | What it covers |
|---|---|---|
| [Connect to SOLIDWORKS from C# Standalone](./connection-setup/connect-csharp-standalone.md) | C# | `Marshal.GetActiveObject`, ROT pattern, COMException handling |
| [VBA Macro Entry Point](./connection-setup/connect-vba-macro.md) | VBA | Standard macro template, `Application.SldWorks`, document access |
| [.NET Project Setup](./connection-setup/project-setup-dotnet.md) | C# | NuGet PIAs, "Embed Interop Types" = False, project targeting |

---

### Document Management (4 recipes)

| Recipe | Difficulty | Language | APIs Used |
|---|---|---|---|
| [Open and Save Documents](./document-management/open-save-document.md) | Basic | C# / VBA | `OpenDoc6`, `Save3`, `SaveAs4`, `CloseDoc` |
| [Read and Write Custom Properties](./document-management/get-set-custom-properties.md) | Basic | C# / VBA | `ICustomPropertyManager.Get4`, `Set2`, `GetPropertyNames2` |
| [Batch Export to STEP](./document-management/batch-export-step.md) | Intermediate | C# | `SaveAs4`, file iteration, error handling |
| [Batch Export Drawings to PDF](./document-management/batch-export-pdf.md) | Intermediate | C# | `IDrawingDoc`, `SaveAs4`, sheet management |

---

### Features (3 recipes)

| Recipe | Difficulty | Language | APIs Used |
|---|---|---|---|
| [Iterate Feature Tree](./features/iterate-feature-tree.md) | Basic | C# / VBA | `FirstFeature`, `GetNextFeature`, `GetTypeName2` |
| [Suppress/Unsuppress Features](./features/suppress-unsuppress-feature.md) | Basic | C# / VBA | `SetSuppressed`, `IsSuppressed` |
| [Read Extrude Parameters](./features/read-extrude-parameters.md) | Intermediate | C# | `IExtrudeFeatureData2`, `AccessSelections`, `GetDepth` |

**Note on feature data access:** Reading feature parameters requires the `AccessSelections` / `ReleaseSelectionAccess` sequence. See [anti-patterns](../patterns/anti-patterns.md) for the failure mode.

---

### Assemblies (3 recipes)

| Recipe | Difficulty | Language | APIs Used |
|---|---|---|---|
| [Get All Assembly Components](./assemblies/get-components.md) | Basic | C# / VBA | `IAssemblyDoc.GetComponents`, `IComponent2.Name2` |
| [Navigate Assembly Tree](./assemblies/navigate-assembly-tree.md) | Intermediate | C# | `GetComponents`, `GetChildren`, recursive traversal |
| [Batch Export Components](./assemblies/batch-export-components.md) | Intermediate | C# | `GetComponents`, `SaveAs4`, per-component export |

---

### Drawings (1 recipe)

| Recipe | Difficulty | Language | APIs Used |
|---|---|---|---|
| [Insert Note Annotation](./drawings/insert-note-annotation.md) | Intermediate | C# | `IDrawingDoc.InsertNote`, `INote` positioning |

---

### Add-ins (1 recipe)

| Recipe | Difficulty | Language | APIs Used |
|---|---|---|---|
| [Basic Add-in Skeleton](./add-ins/basic-addin-skeleton.md) | Intermediate | C# | `ISwAddin`, `ICommandManager`, COM registration |

---

## Recipes by Difficulty

### Basic (8 recipes) — Start here

Suitable for beginners or simple one-off tasks:

1. [Connect to SOLIDWORKS from C# Standalone](./connection-setup/connect-csharp-standalone.md)
2. [VBA Macro Entry Point](./connection-setup/connect-vba-macro.md)
3. [.NET Project Setup](./connection-setup/project-setup-dotnet.md)
4. [Open and Save Documents](./document-management/open-save-document.md)
5. [Read and Write Custom Properties](./document-management/get-set-custom-properties.md)
6. [Iterate Feature Tree](./features/iterate-feature-tree.md)
7. [Suppress/Unsuppress Features](./features/suppress-unsuppress-feature.md)
8. [Get All Assembly Components](./assemblies/get-components.md)

### Intermediate (7 recipes) — Build on basics

Requires understanding of basic connection and document patterns:

1. [Batch Export to STEP](./document-management/batch-export-step.md)
2. [Batch Export Drawings to PDF](./document-management/batch-export-pdf.md)
3. [Read Extrude Parameters](./features/read-extrude-parameters.md)
4. [Navigate Assembly Tree](./assemblies/navigate-assembly-tree.md)
5. [Batch Export Components](./assemblies/batch-export-components.md)
6. [Insert Note Annotation](./drawings/insert-note-annotation.md)
7. [Basic Add-in Skeleton](./add-ins/basic-addin-skeleton.md)

---

## Recipes by Language

### C# only (7 recipes)
- [connect-csharp-standalone](./connection-setup/connect-csharp-standalone.md)
- [project-setup-dotnet](./connection-setup/project-setup-dotnet.md)
- [batch-export-step](./document-management/batch-export-step.md)
- [batch-export-pdf](./document-management/batch-export-pdf.md)
- [read-extrude-parameters](./features/read-extrude-parameters.md)
- [navigate-assembly-tree](./assemblies/navigate-assembly-tree.md)
- [batch-export-components](./assemblies/batch-export-components.md)
- [insert-note-annotation](./drawings/insert-note-annotation.md)
- [basic-addin-skeleton](./add-ins/basic-addin-skeleton.md)

### VBA only (1 recipe)
- [connect-vba-macro](./connection-setup/connect-vba-macro.md)

### Both C# and VBA (5 recipes — examples in both languages)
- [open-save-document](./document-management/open-save-document.md)
- [get-set-custom-properties](./document-management/get-set-custom-properties.md)
- [iterate-feature-tree](./features/iterate-feature-tree.md)
- [suppress-unsuppress-feature](./features/suppress-unsuppress-feature.md)
- [get-components](./assemblies/get-components.md)

---

## Common Patterns Used Across Recipes

### Connection
```csharp
SldWorks swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
```

### Document open
```csharp
IModelDoc2 swDoc = swApp.OpenDoc6(path, docType, options, "", ref errors, ref warnings);
if (swDoc == null) return;  // always check
```

### Document close (always in finally)
```csharp
finally { swApp.CloseDoc(swDoc.GetTitle()); }
```

### Feature iteration
```csharp
IFeature feat = swDoc.FirstFeature();
while (feat != null) { /* process */ feat = feat.GetNextFeature(); }
```

### Component iteration
```csharp
object[] comps = (object[])asmDoc.GetComponents(false);
foreach (IComponent2 comp in comps) { /* process */ }
```

---

## Related Resources

- [API Reference](../api-reference/index.md) — class-level documentation with method signatures
- [Patterns Library](../patterns/patterns-library.md) — reusable code blocks for common patterns
- [Anti-Patterns](../patterns/anti-patterns.md) — what not to do and why
- [Workflow Guides](../workflows/index.md) — full workflow architecture for production use
- [Missing Examples](../meta/gaps-and-next-steps.md) — planned additions to the cookbook
