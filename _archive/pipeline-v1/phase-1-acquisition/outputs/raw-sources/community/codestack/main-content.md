# CodeStack SOLIDWORKS API Resource Overview

CodeStack hosts a comprehensive library for SOLIDWORKS automation development. The site describes itself as a "Collection of tutorials and examples on automating SOLIDWORKS using the SOLIDWORKS API in VBA and VSTA macros, add-ins and stand-alone applications."

## Key Topics Covered

The main navigation reveals these primary resource areas:

- **SOLIDWORKS API & Macros** - Core automation guides
- **PDM Professional (EPDM) API** - Document management integration
- **Document Manager API** - File handling capabilities
- **eDrawings API** - Viewing automation
- **SOLIDWORKS Tools** - Utility resources

## Primary Use Cases

According to the content, the API enables:

1. "Automation software to reduce repetitive tasks (e.g. batch processing, commands grouping)"
2. Specialized software development (rendering, CAM, animation, fabrication)
3. Custom command implementation

## Important Notes

The resource emphasizes that "SOLIDWORKS API included in all packages of SOLIDWORKS (i.e. Standard, Professional and Premium)." Additionally, the API maintains backward compatibility—older macros work with newer versions, though the reverse isn't guaranteed.

The site is maintained by Xarial and includes supplementary content on Visual Basic programming, Angular web development, and hosting topics.

## Getting Started Guide

This CodeStack resource provides a comprehensive introduction to developing applications with the SOLIDWORKS API, which works with COM-compatible languages like C++, C#, VB.NET, and Visual Basic.

### Application Types Comparison

The guide compares five development approaches:

- **VBA Macros**: Easiest for beginners, no deployment hassle, but limited functionality and no code protection
- **Add-ins**: Full SOLIDWORKS API access and good performance, but complicated debugging and require development IDEs
- **VSTA Macros**: Balanced approach with binary code protection, though deployment can be problematic
- **Stand-Alone Applications**: Easy debugging and deployment, requiring only an IDE
- **Scripts**: Simplest option without IDE requirements, though offering limited scope

### .NET Integration Best Practices

For .NET projects, the guide emphasizes using **Primary Interop Assemblies (PIA)** rather than generating interops from COM type libraries. Key recommendations include:

- Leverage strong-named PIA assemblies shipped with SOLIDWORKS installation
- Host interops on NuGet servers instead of referencing installation directories directly
- Set "Embed Interop Types" to False for .NET Framework 4.0+ projects to avoid runtime issues

This approach prevents compatibility problems when multiple add-ins reference different interop versions.

## C# Stand-Alone Application Development

This tutorial explains how to build independent C# applications that interact with SOLIDWORKS through its API.

### Key Setup Steps

The guide recommends starting with a **Console Application template** in Visual Studio, then adding the SOLIDWORKS Interop assembly located at `SOLIDWORKS Installation Folder\api\redist\SolidWorks.Interop.sldworks.dll`.

An important configuration note: "For projects targeting Framework 4.0 I recommend to set the **Embed Interop Types option to false**" to prevent unpredictable behavior from type casting issues.

### Connection Methods

**Method 1 - Quick Connection:**
Using `Activator.CreateInstance` with the program ID "SldWorks.Application" to create or connect to an instance.

**Method 2 - Active Sessions:**
`Marshal.GetActiveObject` connects only to already-running SOLIDWORKS sessions, throwing an exception if none exist.

**Method 3 - Running Object Table (ROT):**
The most advanced approach uses COM's Running Object Table APIs to target specific SOLIDWORKS processes by ID, useful for managing multiple instances.

## Object Model Understanding

### API Object Model Concepts

The article "Understanding API Object Model" from CodeStack blog explains how to navigate the SOLIDWORKS API's complex structure of interfaces and methods.

**Starting Point**: Developers typically begin with the root object (ISldWorks), either through macro properties or application parameters.

**Finding Object Pointers**: The main challenge is understanding "the accessibility map of the methods and interfaces" to locate required objects. The SOLIDWORKS API Help Documentation includes an Accessors section for each interface that shows how to retrieve pointers to that specific interface.

**Two Access Methods**:
1. **Via Methods/Properties**: Use accessors like `IAnnotation::GetNext2` or `IAnnotationView::Annotations`
2. **Via Inheritance**: Some interfaces can be directly cast through parent-child relationships (e.g., `IPartDoc`, `IAssemblyDoc`, and `IDrawingDoc` inherit from `IModelDoc2`)

**Visual Aid**: The article references an interactive diagram showing common interfaces and their relationships, allowing users to zoom, pan, and explore connections.
