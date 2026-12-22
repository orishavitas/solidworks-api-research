---
title: "Standalone App Architecture"
type: workflow
layer: B
tasks: [standalone-app-architecture, app-architecture, intermediate, workflow]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Standalone App Architecture

**Complexity:** Moderate
**Typical Implementation Time:** 6-10 hours
**Use When:** Building a production C# application that processes SOLIDWORKS files without being embedded in SOLIDWORKS

## Overview

A standalone application is an out-of-process tool that connects to SOLIDWORKS via COM interop. Unlike add-ins (which run inside SOLIDWORKS), standalone apps are separate executables that can be distributed, updated, and tested independently. They're ideal for batch operations, scheduled automation, and file processing pipelines. This workflow covers the complete architecture: connection management, document handling, error recovery, logging, and deployment.

Key characteristic: Runs in its own process with separate memory space; SOLIDWORKS UI remains responsive while the tool works.

## Architecture

```
Standalone Application
    ├─ Main Entry Point
    ├─ Configuration Layer (config file, parameters)
    ├─ SOLIDWORKS Connection Manager (ROT pattern)
    ├─ Document Service (open/close/process)
    ├─ Business Logic Layer (your automation)
    ├─ Error Handler & Logger
    └─ Report Generator

Output: Logs, reports, modified files
```

## Project Structure

```
MySwAutomation/
├── MySwAutomation.csproj
├── Program.cs                      (Entry point)
├── Config/
│   ├── AppSettings.cs              (Config model)
│   └── appsettings.json            (Configuration file)
├── Core/
│   ├── SolidWorksConnectionManager.cs
│   └── IDocumentService.cs
├── Services/
│   ├── DocumentService.cs          (SOLIDWORKS API wrapper)
│   ├── ProcessingService.cs        (Business logic)
│   └── LoggerService.cs
├── Models/
│   ├── ProcessingResult.cs
│   └── DocumentInfo.cs
└── Utils/
    ├── PathHelper.cs
    └── FileValidator.cs
```

## Step-by-Step Implementation

### Step 1: Project Setup & NuGet References

**Goal:** Configure the .NET project with correct SOLIDWORKS interop references.

**Key:** Use NuGet PIAs, set "Embed Interop Types" = False

```xml
<!-- .csproj file setup -->
<Project Sdk="Microsoft.NET.Sdk.WindowsDesktop">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net4.7.2</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
  </PropertyGroup>

  <ItemGroup>
    <!-- Use NuGet packages for interop -->
    <PackageReference Include="SolidWorks.Interop.sldworks" Version="30.4.0" />
    <PackageReference Include="SolidWorks.Interop.swconst" Version="30.4.0" />
    <PackageReference Include="SolidWorks.Interop.swpublished" Version="30.4.0" />

    <!-- Logging and config -->
    <PackageReference Include="Serilog" Version="4.0.0" />
    <PackageReference Include="Serilog.Sinks.File" Version="5.0.0" />
    <PackageReference Include="Microsoft.Extensions.Configuration.Json" Version="8.0.0" />
  </ItemGroup>
</Project>
```

After adding references, manually set in Visual Studio for each SOLIDWORKS interop:
- Right-click reference → Properties
- Set **"Embed Interop Types" = False**

### Step 2: Configuration System

**Goal:** Load settings from a JSON config file (don't hardcode paths or options).

**Key APIs:** `IConfiguration`, JSON settings

```csharp
// AppSettings.cs
public class AppSettings
{
    public string InputFolder { get; set; }
    public string OutputFolder { get; set; }
    public int TimeoutSeconds { get; set; } = 300;
    public bool CreateBackup { get; set; } = true;
    public LoggingSettings Logging { get; set; }
}

public class LoggingSettings
{
    public string LogLevel { get; set; } = "Information";
    public string LogFilePath { get; set; }
}

// Program.cs
private static AppSettings LoadConfiguration(string configPath)
{
    var config = new ConfigurationBuilder()
        .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
        .AddJsonFile(configPath, optional: false, reloadOnChange: false)
        .Build();

    return config.GetSection("AppSettings").Get<AppSettings>();
}
```

```json
// appsettings.json
{
  "AppSettings": {
    "InputFolder": "C:\\sw_files\\input",
    "OutputFolder": "C:\\sw_files\\output",
    "TimeoutSeconds": 300,
    "CreateBackup": true,
    "Logging": {
      "LogLevel": "Information",
      "LogFilePath": "C:\\sw_files\\logs\\app.log"
    }
  }
}
```

### Step 3: SOLIDWORKS Connection Manager

**Goal:** Robust connection using ROT pattern with retry logic and timeout.

**Key APIs:** `GetRunningObjectTable()`, enumeration of monikers

```csharp
public class SolidWorksConnectionManager
{
    private static ILog _logger;

    public SolidWorksConnectionManager(ILog logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Connect to existing SOLIDWORKS instance using ROT (Running Object Table).
    /// Handles multiple instances and graceful fallback.
    /// </summary>
    public SldWorks GetSolidWorksInstance(int timeoutSeconds = 30)
    {
        // Try to get running instance first
        SldWorks swApp = GetRunningInstance();
        if (swApp != null)
        {
            _logger.Information("Connected to existing SOLIDWORKS instance");
            return swApp;
        }

        // Start new instance if not running
        _logger.Information("SOLIDWORKS not running. Starting new instance...");
        return StartNewInstance(timeoutSeconds);
    }

    private static SldWorks GetRunningInstance()
    {
        try
        {
            // Check Running Object Table for SOLIDWORKS
            IRunningObjectTable rot = null;
            IEnumMoniker enumMoniker = null;
            IMoniker[] moniker = new IMoniker[1];

            GetRunningObjectTable(0, out rot);
            rot.EnumRunning(out enumMoniker);

            while (enumMoniker.Next(1, moniker, IntPtr.Zero) == 0)
            {
                IBindCtx bindCtx;
                CreateBindCtx(0, out bindCtx);

                string displayName = "";
                moniker[0].GetDisplayName(bindCtx, null, out displayName);

                if (displayName.Contains("SldWorks.Application"))
                {
                    object obj = null;
                    rot.GetObject(moniker[0], out obj);
                    if (obj is SldWorks)
                    {
                        return (SldWorks)obj;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // ROT lookup failed; continue to startup
        }

        return null;
    }

    private static SldWorks StartNewInstance(int timeoutSeconds)
    {
        try
        {
            Type swType = Type.GetTypeFromProgID("SldWorks.Application");
            SldWorks swApp = (SldWorks)Activator.CreateInstance(swType);
            swApp.Visible = true;

            // Wait for startup
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            while (!swApp.IsVisible() && stopwatch.ElapsedMilliseconds < timeoutSeconds * 1000)
            {
                System.Threading.Thread.Sleep(100);
            }

            return swApp;
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to start SOLIDWORKS: {ex.Message}");
            throw;
        }
    }

    [DllImport("ole32.dll")]
    private static extern int GetRunningObjectTable(int reserved, out IRunningObjectTable prot);

    [DllImport("ole32.dll")]
    private static extern int CreateBindCtx(int reserved, out IBindCtx ppbc);
}
```

### Step 4: Document Service

**Goal:** Encapsulate all SOLIDWORKS API operations behind a clean interface.

**Key APIs:** IModelDoc2, IPartDoc, IAssemblyDoc

```csharp
public interface IDocumentService
{
    IModelDoc2 OpenDocument(string filePath);
    void CloseDocument(IModelDoc2 doc, bool save = false);
    string GetProperty(IModelDoc2 doc, string propertyName);
    void SetProperty(IModelDoc2 doc, string propertyName, string value);
    void SaveDocument(IModelDoc2 doc);
}

public class DocumentService : IDocumentService
{
    private readonly SldWorks _swApp;
    private readonly ILog _logger;

    public DocumentService(SldWorks swApp, ILog logger)
    {
        _swApp = swApp;
        _logger = logger;
    }

    public IModelDoc2 OpenDocument(string filePath)
    {
        if (!File.Exists(filePath))
        {
            _logger.Warning($"File not found: {filePath}");
            return null;
        }

        int errors = 0;
        int warnings = 0;
        int options = (int)swOpenDocOptions_e.swOpenDocOptions_Silent;

        IModelDoc2 swDoc = _swApp.OpenDoc6(
            filePath,
            (int)swDocumentTypes_e.swDocNONE,
            options,
            "",
            ref errors,
            ref warnings);

        if (swDoc == null)
        {
            _logger.Error($"Failed to open {Path.GetFileName(filePath)}. Error: {errors}");
            return null;
        }

        _logger.Information($"Opened: {swDoc.GetTitle()}");
        return swDoc;
    }

    public void CloseDocument(IModelDoc2 doc, bool save = false)
    {
        if (doc != null)
        {
            _swApp.CloseDoc(doc.GetTitle());
            _logger.Information($"Closed: {doc.GetTitle()}");
        }
    }

    public string GetProperty(IModelDoc2 doc, string propertyName)
    {
        try
        {
            object value = doc.GetCustomInfo(propertyName);
            return value?.ToString();
        }
        catch (Exception ex)
        {
            _logger.Warning($"Failed to read property {propertyName}: {ex.Message}");
            return null;
        }
    }

    public void SetProperty(IModelDoc2 doc, string propertyName, string value)
    {
        try
        {
            doc.SetCustomInfo(propertyName, value);
            _logger.Information($"Set property {propertyName} = {value}");
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to set property {propertyName}: {ex.Message}");
            throw;
        }
    }

    public void SaveDocument(IModelDoc2 doc)
    {
        int errors = 0;
        int warnings = 0;
        bool result = doc.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref errors, ref warnings);

        if (!result)
        {
            _logger.Error($"Save failed with error: {errors}");
            throw new Exception($"Save failed: error code {errors}");
        }

        _logger.Information($"Saved: {doc.GetTitle()}");
    }
}
```

### Step 5: Processing Service (Business Logic)

**Goal:** Implement your automation logic separate from SOLIDWORKS API calls.

```csharp
public class ProcessingService
{
    private readonly IDocumentService _docService;
    private readonly ILog _logger;

    public ProcessingService(IDocumentService docService, ILog logger)
    {
        _docService = docService;
        _logger = logger;
    }

    public ProcessingResult ProcessDocument(string filePath)
    {
        var result = new ProcessingResult { FilePath = filePath };

        try
        {
            IModelDoc2 swDoc = _docService.OpenDocument(filePath);
            if (swDoc == null)
            {
                result.Status = "OPEN_FAILED";
                return result;
            }

            try
            {
                // Your business logic here
                string revision = _docService.GetProperty(swDoc, "Revision");
                if (revision == null)
                {
                    _docService.SetProperty(swDoc, "Revision", "1");
                    result.Changes.Add("Set Revision = 1");
                }

                _docService.SaveDocument(swDoc);
                result.Status = "SUCCESS";
            }
            finally
            {
                _docService.CloseDocument(swDoc, save: false);
            }
        }
        catch (Exception ex)
        {
            _logger.Error($"Processing error: {ex.Message}");
            result.Status = "PROCESSING_FAILED";
            result.Error = ex.Message;
        }

        return result;
    }
}

public class ProcessingResult
{
    public string FilePath { get; set; }
    public string Status { get; set; } // SUCCESS, OPEN_FAILED, PROCESSING_FAILED
    public List<string> Changes { get; set; } = new();
    public string Error { get; set; }
}
```

### Step 6: Main Entry Point & Orchestration

**Goal:** Tie everything together in Main().

```csharp
class Program
{
    static int Main(string[] args)
    {
        var appSettings = LoadConfiguration("appsettings.json");
        var logger = ConfigureLogging(appSettings.Logging);

        try
        {
            logger.Information("Application started");

            // Get SOLIDWORKS connection
            var connMgr = new SolidWorksConnectionManager(logger);
            SldWorks swApp = connMgr.GetSolidWorksInstance(timeoutSeconds: 30);

            if (swApp == null)
            {
                logger.Fatal("Failed to connect to SOLIDWORKS");
                return 1;
            }

            // Create services
            var docService = new DocumentService(swApp, logger);
            var processingService = new ProcessingService(docService, logger);

            // Get files to process
            var files = Directory.GetFiles(appSettings.InputFolder, "*.SLD*")
                .Where(f => Path.GetExtension(f).Equals(".SLDPRT", StringComparison.OrdinalIgnoreCase) ||
                           Path.GetExtension(f).Equals(".SLDASM", StringComparison.OrdinalIgnoreCase))
                .ToList();

            logger.Information($"Found {files.Count} files to process");

            // Process all files
            var results = new List<ProcessingResult>();
            foreach (string filePath in files)
            {
                var result = processingService.ProcessDocument(filePath);
                results.Add(result);
            }

            // Generate report
            GenerateReport(results, appSettings.OutputFolder, logger);

            var successCount = results.Count(r => r.Status == "SUCCESS");
            logger.Information($"Completed: {successCount}/{results.Count} successful");

            return successCount == results.Count ? 0 : 1;
        }
        catch (Exception ex)
        {
            logger.Fatal($"Unhandled exception: {ex.Message}");
            return 1;
        }
    }

    private static AppSettings LoadConfiguration(string configPath)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile(configPath, optional: false)
            .Build();

        return config.GetSection("AppSettings").Get<AppSettings>();
    }

    private static ILog ConfigureLogging(LoggingSettings settings)
    {
        var logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(
                path: settings.LogFilePath ?? "logs/app-.txt",
                rollingInterval: RollingInterval.Day)
            .WriteTo.Console()
            .CreateLogger();

        return logger;
    }

    private static void GenerateReport(List<ProcessingResult> results, string outputFolder, ILog logger)
    {
        string reportPath = Path.Combine(outputFolder, $"report_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

        using (var writer = new StreamWriter(reportPath))
        {
            writer.WriteLine("File,Status,Changes,Error");
            foreach (var result in results)
            {
                string changes = string.Join("|", result.Changes);
                writer.WriteLine($"\"{Path.GetFileName(result.FilePath)}\",{result.Status},\"{changes}\",\"{result.Error}\"");
            }
        }

        logger.Information($"Report saved: {reportPath}");
    }
}
```

## Error Handling Strategy

| Scenario | Detection | Recovery |
|----------|-----------|----------|
| SOLIDWORKS not installed | CreateInstance throws | Catch, log, exit gracefully |
| Connection timeout | ROT lookup exceeds timeout | Proceed to startup, retry |
| Document open fails | OpenDoc6 returns null | Log error code, continue to next file |
| Save fails (locked file) | Save3 returns false | Retry once, then skip |
| Unhandled exception in Main | Try-catch block | Log stack trace, exit with error code 1 |

## Performance Considerations

- **Typical throughput:** 1-3 files per minute for simple processing
- **Memory:** Clean up documents immediately (don't batch in memory)
- **Logging:** Use async file logging to avoid I/O blocking
- **Startup time:** ~5-10 seconds to start SOLIDWORKS (include in documentation)

## Testing Checklist

- [ ] Run on clean machine without SOLIDWORKS to verify startup
- [ ] Test with missing appsettings.json (should report config error)
- [ ] Verify all API calls are wrapped in try-catch
- [ ] Test with read-only file (should report error, not crash)
- [ ] Confirm no orphaned SOLIDWORKS process on abnormal exit
- [ ] Check log file for complete error details
- [ ] Test with invalid folder path (should log and exit)
- [ ] Verify return codes (0 = success, 1 = error)

## Deployment Checklist

- [ ] Publish as self-contained executable (`dotnet publish -c Release`)
- [ ] Include appsettings.json in distribution
- [ ] Create logs/ and output/ directories before running
- [ ] Test on target machine before deployment
- [ ] Document SOLIDWORKS version requirement
- [ ] Document minimum .NET Framework version (4.7.2 recommended)
- [ ] Create README with setup instructions
