---
title: ".NET Project Setup for SOLIDWORKS API Development"
type: recipe
layer: B
tasks: [project-setup-dotnet, setup-dotnet, connection-setup, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# .NET Project Setup for SOLIDWORKS API Development

**Difficulty:** Basic
**Category:** connection-setup
**APIs Used:** COM Interop, SolidWorks.Interop assemblies
**Language:** C#

## Use Case
You're starting a new C# .NET project for SOLIDWORKS automation and need to properly configure references, PIA (Primary Interop Assemblies), and project settings. This ensures your code compiles, intellisense works, and the application runs correctly against various SOLIDWORKS versions.

## Prerequisites
- Visual Studio 2019 or later (Community, Professional, or Enterprise)
- .NET Framework 4.5+ OR .NET 5.0+ (depending on project type)
- SOLIDWORKS 2020 or later installed
- Administrator access to register type libraries if needed
- NuGet installed in Visual Studio

## Code Example

### Project File Configuration (C#)

#### Option 1: Using NuGet Package (Recommended)

Add to your `.csproj` file or use Package Manager Console:

```xml
<ItemGroup>
    <!-- Official SOLIDWORKS PIA packages on NuGet -->
    <PackageReference Include="SolidWorks.Interop.sldworks" Version="2023.*" />
    <PackageReference Include="SolidWorks.Interop.swconst" Version="2023.*" />
    <PackageReference Include="SolidWorks.Interop.swpublished" Version="2023.*" />
</ItemGroup>
```

Or via Package Manager Console:
```powershell
Install-Package SolidWorks.Interop.sldworks
Install-Package SolidWorks.Interop.swconst
Install-Package SolidWorks.Interop.swpublished
```

#### Option 2: Manual COM Reference (Legacy)

1. **Add COM References in Visual Studio:**
   - Right-click Project → Add Reference → COM tab
   - Search for: "SldWorks [year] Type Library"
   - Add: SldWorks, SwConst
   - OK

2. **Enable Embed Interop Types (Optional but recommended):**
   - After adding references, right-click each reference in Solution Explorer
   - Properties → Embed Interop Types → True
   - This avoids runtime binding issues across machines

### C# Console Project Setup

```csharp
// Program.cs - Full project setup example

using System;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

class Program
{
    static void Main(string[] args)
    {
        // Verify references are working
        try
        {
            Console.WriteLine("SOLIDWORKS API Project Setup Verification");
            Console.WriteLine("==========================================\n");

            // Check for available constants
            swDocumentTypes_e docType = swDocumentTypes_e.swDocPART;
            Console.WriteLine($"✓ swDocumentTypes_e available: {docType}");

            // Verify interface types
            Type swAppType = typeof(SldWorks);
            Console.WriteLine($"✓ SldWorks interface available: {swAppType.Name}");

            Type modelDocType = typeof(IModelDoc2);
            Console.WriteLine($"✓ IModelDoc2 interface available: {modelDocType.Name}");

            Console.WriteLine("\n✓ All references configured correctly!");
            Console.WriteLine("You can now use the SOLIDWORKS API in your project.");

            // Try to connect
            Console.WriteLine("\nAttempting connection to SOLIDWORKS...");
            try
            {
                SldWorks swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
                Console.WriteLine($"✓ Connected to SOLIDWORKS {swApp.RevisionNumber}");
                Marshal.ReleaseComObject(swApp);
            }
            catch
            {
                Console.WriteLine("✗ SOLIDWORKS not running (this is expected if SOLIDWORKS isn't currently open)");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Error: {ex.Message}");
            Console.WriteLine("Make sure NuGet packages are installed correctly.");
        }
    }
}
```

### Class Library Project (.NET Standard / .NET Framework)

For creating a reusable library:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net6.0-windows</TargetFramework>
    <!-- Or for .NET Framework: <TargetFramework>net472</TargetFramework> -->
    <UseWindowsForms>true</UseWindowsForms>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <!-- SOLIDWORKS Interop -->
    <PackageReference Include="SolidWorks.Interop.sldworks" Version="2023.*" />
    <PackageReference Include="SolidWorks.Interop.swconst" Version="2023.*" />
    <PackageReference Include="SolidWorks.Interop.swpublished" Version="2023.*" />
  </ItemGroup>

</Project>
```

### Recommended Project Structure

```
MyProject/
├── MyProject.csproj
├── Program.cs
├── SolidWorksHelper.cs          # Wrapper class for SOLIDWORKS operations
├── Models/
│   ├── Document.cs
│   ├── Component.cs
│   └── Feature.cs
├── Services/
│   ├── ConnectionService.cs
│   ├── DocumentService.cs
│   └── ExportService.cs
└── Properties/
    └── AssemblyInfo.cs
```

### Helper Wrapper Class Example

```csharp
using System;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

/// <summary>
/// Provides a managed wrapper around SOLIDWORKS COM objects
/// </summary>
public class SolidWorksHelper : IDisposable
{
    private SldWorks _swApp;
    private IModelDoc2 _swDoc;

    public SolidWorksHelper()
    {
        ConnectToSolidWorks();
    }

    public SldWorks Application => _swApp;
    public IModelDoc2 Document => _swDoc;

    private void ConnectToSolidWorks()
    {
        try
        {
            _swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
            _swDoc = _swApp.ActiveDoc as IModelDoc2;
        }
        catch (COMException ex)
        {
            throw new InvalidOperationException("Failed to connect to SOLIDWORKS", ex);
        }
    }

    public void Dispose()
    {
        try
        {
            if (_swDoc != null)
                Marshal.ReleaseComObject(_swDoc);
            if (_swApp != null)
                Marshal.ReleaseComObject(_swApp);
        }
        catch
        {
            // Suppress errors during cleanup
        }
    }
}
```

## How It Works

1. **NuGet Package Installation** — Downloads and configures the SOLIDWORKS interop assemblies with the correct versions
2. **Type Library Registration** — SOLIDWORKS installer registers COM type libraries; NuGet finds them automatically
3. **Embed Interop Types** — When enabled, embeds interop metadata directly in your assembly, avoiding runtime lookup failures
4. **Using Statements** — Import `SolidWorks.Interop.sldworks` and `SolidWorks.Interop.swconst` for intellisense support
5. **COM Marshalling** — The CLR bridges .NET code to COM objects; `Marshal.GetActiveObject()` and `Marshal.ReleaseComObject()` manage this

## Common Pitfalls

- **Problem:** "Could not locate the assembly" or "Interop type cannot be embedded"
  - **Fix:** Install NuGet packages instead of adding manual COM references. Use `Install-Package SolidWorks.Interop.sldworks` in Package Manager Console.

- **Problem:** "The type initializer for 'SolidWorks.Interop.sldworks.swConst' threw an exception"
  - **Fix:** SOLIDWORKS is not installed or type libraries aren't properly registered. Run the SOLIDWORKS installer in repair mode.

- **Problem:** Different SOLIDWORKS versions on dev vs. production machines
  - **Fix:** Use version ranges in NuGet: `Version="2020.*"` instead of pinning to exact version. This allows flexible compatibility.

- **Problem:** "COMException: Server unavailable" at runtime
  - **Fix:** SOLIDWORKS isn't running or has crashed. Check Task Manager; ensure SOLIDWORKS is fully loaded before connecting.

- **Problem:** IntelliSense doesn't work or shows red squiggles
  - **Fix:** Rebuild the solution (Ctrl+Shift+B). Close and reopen Visual Studio if that doesn't work. Verify NuGet packages are restored.

- **Problem:** Project compiles but fails at runtime on another machine
  - **Fix:** Enable "Embed Interop Types" on all SOLIDWORKS references. Right-click reference → Properties → Embed Interop Types → True.

## Variations

### Variation 1: Multi-version SOLIDWORKS Support

```csharp
public static class SolidWorksVersionHelper
{
    public static string GetInstalledVersion()
    {
        // Read from registry to determine installed version
        // This allows your code to adapt to different SOLIDWORKS installations
        const string regPath = @"HKEY_LOCAL_MACHINE\SOFTWARE\SolidWorks\SOLIDWORKS {year}\InstallDir";
        // Implementation: check registry for year values
        return "2024"; // Example
    }
}
```

### Variation 2: Async Initialization for UI Applications

```csharp
public class SolidWorksHelper
{
    public static async System.Threading.Tasks.Task<SolidWorksHelper> CreateAsync()
    {
        return await System.Threading.Tasks.Task.Run(() => new SolidWorksHelper());
    }
}
```

### Variation 3: Unit Testing Configuration

```xml
<ItemGroup>
    <PackageReference Include="xunit" Version="2.4.*" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.4.*" />
    <PackageReference Include="Moq" Version="4.16.*" />
</ItemGroup>
```

Mock SOLIDWORKS objects for testing without requiring SOLIDWORKS to be installed.

## Related Recipes
- [connect-csharp-standalone.md](../connection-setup/connect-csharp-standalone.md) — Using the configured project to connect
- [connect-vba-macro.md](../connection-setup/connect-vba-macro.md) — Alternative: VBA macros (no setup needed)
- [basic-addin-skeleton.md](../add-ins/basic-addin-skeleton.md) — Class library for add-in development
