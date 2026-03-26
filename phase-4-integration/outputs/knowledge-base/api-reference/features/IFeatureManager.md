# IFeatureManager

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** Feature manager object (COM)
**Category:** Features

## Overview

`IFeatureManager` provides programmatic access to the Feature Manager design tree and feature manipulation operations. It is typically accessed through an active document or extension object. The Feature Manager is the hierarchical tree view of features in a part or assembly, and this interface allows creation, deletion, and modification of features. (not documented in baseline — requires official API reference for complete method signatures)

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| (not documented in baseline — requires official API reference) | | Query SOLIDWORKS API Help for method list |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| (not documented in baseline — requires official API reference) | | | Query SOLIDWORKS API Help for property list |

## Access Pattern

```csharp
// Access Feature Manager through document extension (typical pattern)
ISldWorks swApp = GetSolidWorksInstance();
IModelDoc2 swDoc = swApp.ActiveDoc;
IModelDocExtension docExt = (IModelDocExtension)swDoc;

// IFeatureManager methods would be available through docExt or document...
```

## Important Notes

- The Feature Manager tree is typically accessed through the sequential pattern (FirstFeature → GetNextFeature) on IModelDoc2
- The IFeatureManager interface provides more structured access than sequential iteration
- Feature creation and manipulation through Feature Manager requires careful handling of dependencies
- (not documented in baseline — requires official API reference for specific method signatures)
- Feature operations are critical for programmatic model generation

## Related Classes

- [IModelDoc2](../document-management/IModelDoc2.md) — Document containing Feature Manager
- [IFeature](./IFeature.md) — Individual feature objects
- [IModelDocExtension](../document-management/IModelDocExtension.md) — Extended document interface

## See Also

- SOLIDWORKS API Help — FeatureManager Object
- Phase 2 Baseline — Features & Sketches category
- Pattern reference — Feature Manager Tree Iteration
