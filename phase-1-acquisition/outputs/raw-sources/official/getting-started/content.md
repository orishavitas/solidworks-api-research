# SOLIDWORKS API Getting Started Guide from CodeStack

## Application Development Methods

CodeStack presents five primary approaches for SOLIDWORKS API development:

1. **VBA Macros** - Beginner-friendly with easy deployment but lacks code protection
2. **Add-ins** - Offers full API scope and strong reliability, though debugging is complex
3. **VSTA Macros** - Provides binary code protection with moderate difficulty
4. **Stand-Alone Applications** - Simple to deploy, requiring only a development IDE
5. **Scripts** - Most accessible for beginners but without code protection

## .NET Project References

For .NET developers, two methods exist for enabling SOLIDWORKS COM communication:

**COM Type Libraries**: Direct reference to `.tlb` files through Visual Studio's COM tab. These generate unsigned interops, which can cause conflicts in multi-add-in environments.

**Primary Interop Assemblies (PIA)**: Pre-compiled interops shipped with SOLIDWORKS, offering "strong named" assemblies for enhanced reliability across versions.

## Recommended Best Practices

The guide emphasizes using "Primary Interop Assemblies (PIA) shipped with installation and avoid using the COM type libraries." Rather than referencing interops from installation directories, developers should leverage NuGet packaging or maintain local third-party folders to ensure cross-machine compatibility and support CI/CD workflows.

---

## Creating C# Stand-Alone Applications for SOLIDWORKS API

### Project Setup

To begin, create a new C# console application in Visual Studio. The tutorial recommends starting with "Console Application project template as it contains the minimum pregenerated code."

Next, add a reference to the SOLIDWORKS Interop library located at:
- **SOLIDWORKS Installation Folder**\api\redist\SolidWorks.Interop.sldworks.dll (Framework 4.0+)
- **SOLIDWORKS Installation Folder**\api\redist\CLR2\SolidWorks.Interop.sldworks.dll (Framework 2.0-3.5)

For Framework 4.0+ projects, disable the "Embed Interop Types" option to prevent unpredictable behavior from type casting issues.

### Connection Methods

**Method 1: Activator.CreateInstance**
Uses the program identifier to create a new SOLIDWORKS instance or connect to an existing one. This is the quickest approach but has limitations regarding instance management.

**Method 2: Marshal.GetActiveObject**
Connects exclusively to an already-running SOLIDWORKS session, ensuring no new instances are created. It throws an exception if no active session exists.

**Method 3: Running Object Table (ROT)**
The most robust approach for managing multiple SOLIDWORKS sessions. It retrieves specific running instances by process ID and supports asynchronous startup operations with timeout controls.

---

Source: https://www.codestack.net/solidworks-api/getting-started/stand-alone/connect-csharp/
Fetched: 2026-03-23
