---
title: "Connect to SOLIDWORKS from C# Standalone Application"
type: recipe
layer: B
tasks: [connect-csharp-standalone, csharp-standalone, connection-setup, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Connect to SOLIDWORKS from C# Standalone Application

**Difficulty:** Basic
**Category:** connection-setup
**APIs Used:** ISldWorks, Marshal.GetActiveObject
**Language:** C#

## Use Case
You need to connect to a running SOLIDWORKS instance from a standalone C# console or Windows Forms application. This establishes the connection to access the active document and perform automation tasks without writing a macro within SOLIDWORKS.

## Prerequisites
- SOLIDWORKS 2020 or later installed and running
- .NET Framework 4.5+ or .NET 5.0+
- SolidWorks.Interop.sldworks and SolidWorks.Interop.swconst references added to project
- PIA (Primary Interop Assemblies) for SOLIDWORKS installed
- An active SOLIDWORKS document (or handle documents being null)

## Code Example

### C#
```csharp
using System;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

class SolidWorksConnection
{
    /// <summary>
    /// Connects to a running SOLIDWORKS instance via COM automation.
    /// </summary>
    public static void ConnectToSolidWorks()
    {
        try
        {
            // Get the running SOLIDWORKS instance using COM marshalling
            // This assumes SOLIDWORKS is already running; if not, an exception is thrown
            SldWorks swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");

            // Verify connection
            if (swApp == null)
            {
                Console.WriteLine("Failed to connect to SOLIDWORKS.");
                return;
            }

            Console.WriteLine($"Connected to SOLIDWORKS {swApp.RevisionNumber}");

            // Get the active document
            IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;

            if (swDoc == null)
            {
                Console.WriteLine("No active document. Please open a file in SOLIDWORKS.");
                return;
            }

            // Display document information
            Console.WriteLine($"Active Document: {swDoc.GetTitle()}");
            Console.WriteLine($"Document Type: {swDoc.GetType()}");

            // Example: Perform some automation
            Console.WriteLine($"Full path: {swDoc.GetPathName()}");

            // Clean up COM references
            Marshal.ReleaseComObject(swDoc);
            Marshal.ReleaseComObject(swApp);
            swDoc = null;
            swApp = null;
        }
        catch (COMException ex)
        {
            Console.WriteLine($"Error: Could not connect to SOLIDWORKS. Make sure SOLIDWORKS is running.");
            Console.WriteLine($"Details: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    /// <summary>
    /// Alternative: Creates a new SOLIDWORKS instance if one doesn't exist.
    /// </summary>
    public static SldWorks CreateSolidWorksInstance()
    {
        try
        {
            // Try to get running instance first
            return (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
        }
        catch (COMException)
        {
            // If not running, create a new instance
            Type swType = Type.GetTypeFromProgID("SldWorks.Application");
            return (SldWorks)Activator.CreateInstance(swType);
        }
    }

    /// <summary>
    /// Safe disconnection with proper COM cleanup.
    /// </summary>
    public static void DisconnectFromSolidWorks(SldWorks swApp, IModelDoc2 swDoc)
    {
        try
        {
            // Release COM objects in reverse order of acquisition
            if (swDoc != null)
            {
                Marshal.ReleaseComObject(swDoc);
            }

            if (swApp != null)
            {
                Marshal.ReleaseComObject(swApp);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning during cleanup: {ex.Message}");
        }
    }
}
```

## How It Works

1. **Marshal.GetActiveObject()** — Retrieves the running SOLIDWORKS COM object by its ProgID ("SldWorks.Application")
2. **Type casting** — Casts the returned object to `SldWorks` (the main application interface)
3. **ActiveDoc property** — Gets the currently open document from the application object
4. **Document validation** — Checks if a document is actually open before proceeding
5. **COM cleanup** — Releases COM objects to avoid memory leaks and locking issues

## Common Pitfalls

- **Problem:** "System.Runtime.InteropServices.COMException: Invalid class string"
  - **Fix:** SOLIDWORKS is not running. Launch SOLIDWORKS before running the application.

- **Problem:** ActiveDoc is null
  - **Fix:** No document is open in SOLIDWORKS. Open a part, assembly, or drawing before connecting.

- **Problem:** "The object invoked has disconnected from its clients"
  - **Fix:** SOLIDWORKS was closed while the automation was running. Add exception handling around every SOLIDWORKS API call.

- **Problem:** File is locked and cannot be edited
  - **Fix:** Ensure you call `Marshal.ReleaseComObject()` on all COM references before exiting. This releases the lock on files.

## Variations

### Variation 1: Connect with timeout and retry logic
```csharp
public static SldWorks ConnectWithRetry(int maxRetries = 3, int delayMs = 500)
{
    for (int i = 0; i < maxRetries; i++)
    {
        try
        {
            return (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
        }
        catch (COMException)
        {
            if (i < maxRetries - 1)
            {
                System.Threading.Thread.Sleep(delayMs);
            }
            else
            {
                throw;
            }
        }
    }
    return null;
}
```

### Variation 2: Using using statement for automatic cleanup (if wrapping in a class)
Wrap the SldWorks reference in an `IDisposable` class to leverage using statements for guaranteed cleanup.

### Variation 3: Handle multiple SOLIDWORKS instances
The basic approach connects to the first running instance. To target a specific instance, use the Document Manager API or enumerate running processes.

## Related Recipes
- [connect-vba-macro.md](../connection-setup/connect-vba-macro.md) — VBA macro entry point pattern
- [project-setup-dotnet.md](../connection-setup/project-setup-dotnet.md) — .NET project setup and PIA configuration
- [open-save-document.md](../document-management/open-save-document.md) — Opening and saving documents after connection
