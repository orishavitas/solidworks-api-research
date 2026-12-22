# SOLIDWORKS API Tutorials and Learning Resources

## Blue Byte Systems Programming Guide

Blue Byte Systems, founded in 2020 in Vancouver, specializes in **SOLIDWORKS customization and automation solutions**. They provide a beginner's guide covering three primary programming languages for SOLIDWORKS development:

### Featured Programming Languages

- **C#** - Modern object-oriented language for add-in development
- **VBA** - Traditional scripting approach for SOLIDWORKS API
- **VB.NET** - Microsoft's .NET framework implementation

### Related Training & Services

Blue Byte offers comprehensive resources including:
- Courses on mastering the SOLIDWORKS API with VBA
- SOLIDWORKS PDM add-in development training
- Custom add-in development services
- Integration solutions for PDM/PLM systems

**Key Takeaway**: The tutorial targets developers seeking to "automate repetitive tasks and build complex add-ins" within the SOLIDWORKS ecosystem, helping engineering teams improve workflow efficiency through programming automation.

**Website**: https://bluebyte.biz/solidworks/

## Learning Path Recommendations

For beginners learning the SolidWorks API, the best practice is to start from **VBA** since it comes pre-installed with SOLIDWORKS, and you can access the IDE through Tools > Macro > New.

After getting a grasp of the fundamentals of SolidWorks macro language, most developers then look at migrating to more robust languages like **C# or VB.NET**.

## Official SOLIDWORKS API Support Languages

The SOLIDWORKS API can be called from:
- Visual Basic for Applications (VBA)
- VB.NET
- Visual C#
- Visual C++ 6.0
- Visual C++/CLI

## Tutorial Resource Links

### 1. Udemy Course - SOLIDWORKS API Tutorials for Absolute Beginners

A SOLIDWORKS API tutorial course on customization using VBA Macros was last updated in April 2024. This provides structured learning with video content for beginners.

**URL**: https://www.udemy.com/course/solidworks-api-tutorials-for-absolute-beginners/

### 2. CodeStack - Getting Started: Developing Applications with SOLIDWORKS API

Comprehensive introduction to developing applications with the SOLIDWORKS API for COM-compatible languages.

**URL**: https://www.codestack.net/solidworks-api/getting-started/

### 3. CodeStack - Create C# Stand-alone Application for SOLIDWORKS API Automation

Tutorial explaining how to build independent C# applications that interact with SOLIDWORKS through its API.

**URL**: https://www.codestack.net/solidworks-api/getting-started/stand-alone/connect-csharp/

### 4. Blue Byte Tutorial - SOLIDWORKS Programming Language Guide

Comprehensive beginner's guide comparing C#, VBA, and VB.NET for SOLIDWORKS programming.

**URL**: https://bluebyte.biz/solidworks/solidworks-programming-language-a-beginners-guide-to-c-vba-and-vb-net/

## Key Learning Topics

### VBA Macro Development

- IDE Access: Tools > Macro > New in SOLIDWORKS
- Pre-installed with all SOLIDWORKS packages
- Best starting point for beginners
- Foundation for understanding API concepts

### C# Stand-Alone Application Development

Key considerations:
- Template: Console Application in Visual Studio
- Assembly Required: `SOLIDWORKS Installation Folder\api\redist\SolidWorks.Interop.sldworks.dll`
- Configuration: Set "Embed Interop Types" to False for Framework 4.0+ projects

### Connection Methods

**Method 1 - Quick Connection:**
Using `Activator.CreateInstance` with program ID "SldWorks.Application"

**Method 2 - Active Sessions:**
Using `Marshal.GetActiveObject` to connect to running SOLIDWORKS instances

**Method 3 - Running Object Table (ROT):**
Advanced COM approach for targeting specific SOLIDWORKS processes

## Primary Interop Assemblies (PIA) Best Practices

For .NET projects:
- Use **Primary Interop Assemblies (PIA)** rather than generating interops from COM type libraries
- Leverage strong-named PIA assemblies shipped with SOLIDWORKS installation
- Host interops on NuGet servers instead of referencing installation directories
- Set "Embed Interop Types" to False for .NET Framework 4.0+ to avoid runtime issues

This prevents compatibility problems when multiple add-ins reference different interop versions.
