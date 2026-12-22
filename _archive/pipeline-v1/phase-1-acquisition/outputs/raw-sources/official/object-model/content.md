# SOLIDWORKS API Object Model Documentation

## Overview

The SOLIDWORKS API Object Model is the core concept for API development. The object model is a hierarchy of programming objects that mirrors the application's structure.

## ISldWorks - Top-Level Application Object

The ISldWorks object is the application object; it is the top-level object in the SOLIDWORKS API object hierarchy. All of the other SOLIDWORKS objects are located below the ISldWorks object in the object hierarchy and can be accessed directly or indirectly.

### Functionality and Purpose

This interface provides a general set of functions that allow application-level operations such as:
- Create, open, close, and quit documents
- Arrange icons and windows
- Change the active document
- Create attribute definitions

### Accessing the ISldWorks Interface

The top-level SldWorks interface is accessed automatically when a new macro is created. The auto-generated "Set swApp = Application.SldWorks" line makes this initial connection and gives the macro access to:
- Opening, closing, creating, and saving documents
- Turning toolbars on and off
- Loading and unloading add-ins

## Core Interfaces and Relationships

### IModelDoc2 Interface

The IModelDoc2 interface is exposed by the ISldWorks interface. This interface (also referred to as the ModelDoc2 object) gives the macro access to things like:
- Rebuilding a document
- Adding configurations
- Managing document properties

### Document Type Hierarchies

Three specialized interfaces inherit from IModelDoc2:
- **IPartDoc** - For part documents
- **IAssemblyDoc** - For assembly documents
- **IDrawingDoc** - For drawing documents

These can be directly cast through parent-child relationships within the hierarchy.

## Object Model Navigation

### Two Access Methods

1. **Via Methods/Properties**: Use accessors like `IAnnotation::GetNext2` or `IAnnotationView::Annotations`
2. **Via Inheritance**: Some interfaces can be directly cast through parent-child relationships (e.g., `IPartDoc`, `IAssemblyDoc`, and `IDrawingDoc` inherit from `IModelDoc2`)

### Finding Object Pointers

The main challenge is understanding "the accessibility map of the methods and interfaces" to locate required objects. The SOLIDWORKS API Help Documentation includes an Accessors section for each interface that shows how to retrieve pointers to that specific interface.

### Visual Hierarchy

An interactive diagram showing common interfaces and their relationships allows users to zoom, pan, and explore connections between different objects in the API hierarchy.

## Core Concepts for API Development

### Properties vs. Methods

- **Properties** represent values an object possesses—retrievable via "get" and often modifiable via "set"
- **Methods** perform actions on objects, enabling changes and operations

### API Size and Complexity

The SOLIDWORKS 2025 API contains **458 interfaces**, making comprehensive knowledge impractical. However, mastering foundational patterns allows developers to navigate and utilize the remaining interfaces effectively.

## Documentation Best Practices

### Key Documentation Sections

The SOLIDWORKS API Help pages contain several important sections:

1. **Remarks** - Clarifies quirks and edge cases
2. **Accessors** - Lists showing how to reach specific objects within the hierarchy
3. **Parameters** - Detailed parameter descriptions
4. **Return Values** - Expected return types and values

**Recommendation**: Focus on the Remarks section as it clarifies quirks and edge cases. The Accessors list proves invaluable for discovering how to reach specific objects within the hierarchy.

## Related Official Resources

**Object Model Overview Pages** (Available for multiple SOLIDWORKS versions):
- 2024: https://help.solidworks.com/2024/english/api/sldworksapiprogguide/GettingStarted/SolidWorks_API_Object_Model_Overview.htm
- 2023: Available in official help
- 2022: Available in official help
- 2021: Available in official help
- 2020: Available in official help
- 2016: Available in official help
- 2015: Available in official help

**ISldWorks Interface Documentation** (Available for multiple versions):
- 2024: Official help
- 2023: Official help
- 2022: Official help
- 2016: Official help
