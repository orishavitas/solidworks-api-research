---
title: "ICustomPropertyManager"
type: api-card
layer: B
interface: ICustomPropertyManager
tasks: [custom-property-manager, property-manager, custom-properties, api-card]
confidence: high
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# ICustomPropertyManager

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** COM interface (accessed through documents)
**Category:** Custom Properties

## Overview

`ICustomPropertyManager` provides programmatic access to custom document properties and metadata. Custom properties are user-defined fields (distinct from standard SOLIDWORKS properties) used to store project-specific metadata like part numbers, revision levels, customer information, or any domain-specific data. This interface is essential for metadata automation, title block updates, ERP/PLM integration, and BOM generation.

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| Add | bool | Adds a new custom property to the document |
| Delete | bool | Deletes a custom property |
| Get | (varies) | Retrieves the value of a custom property |
| Set | bool | Sets the value of a custom property |
| GetNames | string[] | Returns all custom property names in the document |
| GetCount | int | Returns the number of custom properties |

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| (not documented in baseline — requires official API reference) | | | Query SOLIDWORKS API Help for property details |

## Code Example

```csharp
// Read and write custom properties
ISldWorks swApp = GetSolidWorksInstance();
IModelDoc2 swDoc = swApp.ActiveDoc;

// Get custom property manager (empty string = document properties)
ICustomPropertyManager custPropMgr = swDoc.GetCustomPropertyManager("");

// Get all property names
string[] propNames = (string[])custPropMgr.GetNames();

// Read properties
foreach (string propName in propNames)
{
    string propValue = custPropMgr.Get(propName);
    Console.WriteLine($"{propName}: {propValue}");
}

// Write a custom property
custPropMgr.Set("PartNumber", "ABC-12345");
custPropMgr.Set("Revision", "Rev A");
custPropMgr.Set("Material", "Aluminum");

// Save document to persist changes
swDoc.Save();
```

## Important Notes

- Access through `IModelDoc2.GetCustomPropertyManager()` — pass empty string "" for document properties
- Custom properties are distinct from SOLIDWORKS built-in properties (Title, Subject, Author, etc.)
- Properties are key-value pairs stored in document metadata
- Changes persist only after document save
- Custom properties are critical for metadata-driven workflows (ERP integration, BOM automation)
- (not documented in baseline — requires official API reference for property types and constraints)
- Batch updating properties across many files is a common automation use case

## Related Classes

- [IModelDoc2](../document-management/IModelDoc2.md) — Document containing custom properties

## See Also

- SOLIDWORKS API Help — CustomPropertyManager Object
- Phase 2 Baseline — Custom Properties category
- Use cases — Title block automation, BOM generation, ERP/PLM integration
