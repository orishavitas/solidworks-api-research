# IModelDocExtension

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** Document extension (accessed through IModelDoc2)
**Category:** Document Management

## Overview

`IModelDocExtension` provides 300+ additional members beyond `IModelDoc2`. It extends document functionality with advanced operations including geometric analysis, face indexing, distance heat mapping, and complex feature manipulations. This interface is accessed through `IModelDoc2` but provides specialized capabilities that are not part of the core document interface.

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| (not documented in baseline — requires official API reference) | | Query SOLIDWORKS API Help for complete method list |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| (not documented in baseline — requires official API reference) | | | Query SOLIDWORKS API Help for complete property list |

## Access Pattern

```csharp
// IModelDocExtension is typically accessed through IModelDoc2
IModelDoc2 swDoc = swApp.ActiveDoc;
IModelDocExtension docExt = (IModelDocExtension)swDoc;

// Advanced operations available through docExt...
```

## Important Notes

- `IModelDocExtension` provides advanced geometric operations not available through `IModelDoc2`
- Common use cases include distance heat mapping, geometric face indexing, and advanced feature analysis
- The 300+ member count reflects this interface being a comprehensive collection of specialized operations
- Many extension methods are relevant to in-process add-in development where performance is critical
- (not documented in baseline — requires official API reference for specific method signatures and behaviors)

## Related Classes

- [IModelDoc2](./IModelDoc2.md) — Core document interface
- [IFeature](../features/IFeature.md) — Feature objects
- [IPartDoc](./IPartDoc.md) — Part document specialization
- [IAssemblyDoc](./IAssemblyDoc.md) — Assembly document specialization

## See Also

- SOLIDWORKS API Help — ModelDocExtension Object
- Phase 2 Baseline — Overview section mentions 300+ members
- Use cases — Advanced geometric analysis, in-process feature manipulation
