---
title: "Multi-Session SOLIDWORKS Management"
type: workflow
layer: B
tasks: [multi-session-management, session-management, advanced, workflow]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Multi-Session SOLIDWORKS Management

**Complexity:** Advanced
**Typical Implementation Time:** 12-18 hours
**Use When:** Controlling or coordinating multiple SOLIDWORKS instances simultaneously

## Overview

Managing multiple SOLIDWORKS sessions enables advanced automation: process files in parallel, isolate different configurations, or provide distributed computing. This workflow covers connecting to specific instances via the Running Object Table (ROT), coordinating between sessions, and handling resource conflicts.

Key use case: Parallel batch processing where each session handles different files without blocking others.

## Architecture

```
Master Controller Application
    ├─ Instance 1 (SLDWORKS process #1234)
    ├─ Instance 2 (SLDWORKS process #5678)
    └─ Instance 3 (SLDWORKS process #9012)
         ↓
    Each instance:
      ├─ Open document
      ├─ Process independently
      ├─ Report progress
      └─ Close document
         ↓
    Aggregate results from all instances
```

## Step-by-Step Implementation

### Step 1: Enumerate Running Instances

**Goal:** Find all SOLIDWORKS instances currently running and get their process IDs.

**Key APIs:** Running Object Table (ROT), process enumeration

```csharp
using System.Runtime.InteropServices;
using System.Diagnostics;

public class SolidWorksInstanceManager
{
    [DllImport("ole32.dll")]
    private static extern int GetRunningObjectTable(int reserved, out IRunningObjectTable prot);

    [DllImport("ole32.dll")]
    private static extern int CreateBindCtx(int reserved, out IBindCtx ppbc);

    /// <summary>
    /// Find all running SOLIDWORKS instances with their process IDs.
    /// </summary>
    public static List<SolidWorksInstance> GetAllRunningInstances()
    {
        var instances = new List<SolidWorksInstance>();

        try
        {
            GetRunningObjectTable(0, out IRunningObjectTable rot);
            rot.EnumRunning(out IEnumMoniker enumMoniker);

            IMoniker[] moniker = new IMoniker[1];
            while (enumMoniker.Next(1, moniker, IntPtr.Zero) == 0)
            {
                CreateBindCtx(0, out IBindCtx bindCtx);

                string displayName = "";
                moniker[0].GetDisplayName(bindCtx, null, out displayName);

                if (displayName.Contains("SldWorks.Application"))
                {
                    object obj = null;
                    rot.GetObject(moniker[0], out obj);

                    if (obj is SldWorks swApp)
                    {
                        // Found a SOLIDWORKS instance; get process ID
                        Process process = GetProcessForSwApp(swApp);

                        instances.Add(new SolidWorksInstance
                        {
                            Application = swApp,
                            ProcessId = process?.Id ?? -1,
                            DisplayName = displayName,
                            Visible = swApp.IsVisible()
                        });
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error enumerating instances: {ex.Message}");
        }

        return instances;
    }

    /// <summary>
    /// Get process object associated with a SOLIDWORKS application.
    /// </summary>
    private static Process GetProcessForSwApp(ISldWorks swApp)
    {
        try
        {
            // Use IntPtr from SOLIDWORKS object to match with process
            // This is tricky; alternative: use window title enumeration
            var processes = Process.GetProcessesByName("SLDWORKS");

            foreach (var process in processes)
            {
                // Try to match by checking if this process owns the SOLIDWORKS app
                // Note: Exact matching is difficult; this is approximate
                return process;
            }
        }
        catch { }

        return null;
    }

    /// <summary>
    /// Connect to a specific SOLIDWORKS instance by process ID.
    /// </summary>
    public static SldWorks ConnectToInstanceByProcessId(int processId)
    {
        var instances = GetAllRunningInstances();

        var instance = instances.FirstOrDefault(i => i.ProcessId == processId);
        if (instance != null)
        {
            return instance.Application;
        }

        throw new Exception($"SOLIDWORKS instance with PID {processId} not found");
    }

    /// <summary>
    /// Start a new SOLIDWORKS instance.
    /// </summary>
    public static SldWorks StartNewInstance(bool visible = true)
    {
        try
        {
            Type swType = Type.GetTypeFromProgID("SldWorks.Application");
            SldWorks swApp = (SldWorks)Activator.CreateInstance(swType);

            swApp.Visible = visible;
            System.Threading.Thread.Sleep(3000);  // Wait for startup

            return swApp;
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to start SOLIDWORKS: {ex.Message}");
        }
    }

    /// <summary>
    /// Close a SOLIDWORKS instance.
    /// </summary>
    public static void CloseInstance(SldWorks swApp)
    {
        try
        {
            if (swApp != null)
            {
                // Close all documents first
                IModelDoc2 doc = swApp.ActiveDoc;
                while (doc != null)
                {
                    swApp.CloseDoc(doc.GetTitle());
                    doc = swApp.ActiveDoc;
                }

                // Exit SOLIDWORKS
                swApp.ExitApp();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error closing instance: {ex.Message}");
        }
    }
}

public class SolidWorksInstance
{
    public SldWorks Application { get; set; }
    public int ProcessId { get; set; }
    public string DisplayName { get; set; }
    public bool Visible { get; set; }

    public override string ToString() => $"PID:{ProcessId} {DisplayName}";
}
```

### Step 2: Parallel Document Processing

**Goal:** Process multiple documents in parallel across instances.

**Key APIs:** ROT enumeration, parallel task coordination

```csharp
public class ParallelBatchProcessor
{
    private readonly ILog _logger;
    private int _maxParallelInstances = 3;

    public ParallelBatchProcessor(ILog logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Process a batch of files using multiple SOLIDWORKS instances.
    /// </summary>
    public void ProcessFilesInParallel(List<string> filePaths, ProcessFileDelegate processor)
    {
        var availableInstances = SolidWorksInstanceManager.GetAllRunningInstances();

        if (availableInstances.Count == 0)
        {
            _logger.Warning("No SOLIDWORKS instances running. Starting new instance...");
            var app = SolidWorksInstanceManager.StartNewInstance(visible: false);
            availableInstances.Add(new SolidWorksInstance
            {
                Application = app,
                Visible = false
            });
        }

        _logger.Information($"Using {availableInstances.Count} SOLIDWORKS instances");

        // Create work items
        var workItems = filePaths.Select((path, idx) => new WorkItem
        {
            FileIndex = idx,
            FilePath = path
        }).ToList();

        // Process with limited parallelism
        var options = new ParallelOptions
        {
            MaxDegreeOfParallelism = Math.Min(
                availableInstances.Count,
                _maxParallelInstances)
        };

        var results = new ConcurrentBag<ProcessResult>();

        Parallel.ForEach(workItems, options, (workItem) =>
        {
            try
            {
                // Round-robin: assign to instance based on work item index
                var instance = availableInstances[workItem.FileIndex % availableInstances.Count];

                _logger.Information($"[Instance {instance.ProcessId}] Processing: {Path.GetFileName(workItem.FilePath)}");

                var result = processor(instance.Application, workItem.FilePath);
                results.Add(result);

                _logger.Information($"[Instance {instance.ProcessId}] Completed: {workItem.FilePath}");
            }
            catch (Exception ex)
            {
                _logger.Error($"Error processing {workItem.FilePath}: {ex.Message}");
                results.Add(new ProcessResult
                {
                    FilePath = workItem.FilePath,
                    Status = "FAILED",
                    Error = ex.Message
                });
            }
        });

        // Summary
        var successCount = results.Count(r => r.Status == "SUCCESS");
        _logger.Information($"Batch complete: {successCount}/{results.Count} successful");
    }

    private class WorkItem
    {
        public int FileIndex { get; set; }
        public string FilePath { get; set; }
    }
}

/// <summary>
/// Delegate for processing logic.
/// </summary>
public delegate ProcessResult ProcessFileDelegate(SldWorks swApp, string filePath);

public class ProcessResult
{
    public string FilePath { get; set; }
    public string Status { get; set; }  // SUCCESS, FAILED
    public string Error { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;
}
```

### Step 3: Load Balancing

**Goal:** Distribute work evenly across instances.

```csharp
public class LoadBalancer
{
    private readonly List<InstanceWorkload> _workloads = new();
    private readonly object _lockObj = new();

    /// <summary>
    /// Select the least-busy instance for the next job.
    /// </summary>
    public SolidWorksInstance GetLeastBusyInstance(List<SolidWorksInstance> instances)
    {
        lock (_lockObj)
        {
            SolidWorksInstance bestInstance = null;
            int minWorkload = int.MaxValue;

            foreach (var instance in instances)
            {
                var workload = _workloads.FirstOrDefault(w => w.InstanceId == instance.ProcessId);
                int currentWorkload = workload?.ActiveFileCount ?? 0;

                if (currentWorkload < minWorkload)
                {
                    minWorkload = currentWorkload;
                    bestInstance = instance;
                }
            }

            return bestInstance ?? instances[0];  // Default to first if none found
        }
    }

    /// <summary>
    /// Register that an instance is processing a file.
    /// </summary>
    public void RegisterFileStart(int instanceId)
    {
        lock (_lockObj)
        {
            var workload = _workloads.FirstOrDefault(w => w.InstanceId == instanceId);
            if (workload == null)
            {
                workload = new InstanceWorkload { InstanceId = instanceId };
                _workloads.Add(workload);
            }

            workload.ActiveFileCount++;
            workload.TotalFilesProcessed++;
        }
    }

    /// <summary>
    /// Register that an instance finished processing a file.
    /// </summary>
    public void RegisterFileComplete(int instanceId, TimeSpan duration)
    {
        lock (_lockObj)
        {
            var workload = _workloads.FirstOrDefault(w => w.InstanceId == instanceId);
            if (workload != null)
            {
                workload.ActiveFileCount--;
                workload.TotalTimeSpent += duration;
            }
        }
    }

    /// <summary>
    /// Get workload statistics.
    /// </summary>
    public List<InstanceWorkload> GetWorkloads() => new List<InstanceWorkload>(_workloads);
}

public class InstanceWorkload
{
    public int InstanceId { get; set; }
    public int ActiveFileCount { get; set; }
    public int TotalFilesProcessed { get; set; }
    public TimeSpan TotalTimeSpent { get; set; }

    public double AverageTimePerFile =>
        TotalFilesProcessed > 0 ? TotalTimeSpent.TotalSeconds / TotalFilesProcessed : 0;
}
```

### Step 4: Coordinated Document Locking

**Goal:** Prevent file conflicts when multiple instances try to open the same file.

```csharp
public class DocumentLockManager
{
    private readonly Dictionary<string, DocumentLock> _locks = new();
    private readonly object _lockObj = new();

    /// <summary>
    /// Request exclusive lock on a document.
    /// </summary>
    public bool TryAcquireLock(string filePath, int instanceId, int timeoutSeconds = 30)
    {
        lock (_lockObj)
        {
            if (_locks.TryGetValue(filePath, out var existing))
            {
                if (existing.IsExpired)
                {
                    _locks.Remove(filePath);
                }
                else if (existing.InstanceId != instanceId)
                {
                    return false;  // Another instance has the lock
                }
            }

            // Acquire lock
            _locks[filePath] = new DocumentLock
            {
                FilePath = filePath,
                InstanceId = instanceId,
                LockTime = DateTime.Now,
                TimeoutSeconds = timeoutSeconds
            };

            return true;
        }
    }

    /// <summary>
    /// Release lock on a document.
    /// </summary>
    public void ReleaseLock(string filePath, int instanceId)
    {
        lock (_lockObj)
        {
            if (_locks.TryGetValue(filePath, out var existing) && existing.InstanceId == instanceId)
            {
                _locks.Remove(filePath);
            }
        }
    }

    /// <summary>
    /// Wait for lock with timeout.
    /// </summary>
    public bool WaitForLock(string filePath, int instanceId, int timeoutSeconds = 30)
    {
        var startTime = DateTime.Now;

        while ((DateTime.Now - startTime).TotalSeconds < timeoutSeconds)
        {
            if (TryAcquireLock(filePath, instanceId))
            {
                return true;
            }

            System.Threading.Thread.Sleep(100);
        }

        return false;
    }
}

public class DocumentLock
{
    public string FilePath { get; set; }
    public int InstanceId { get; set; }
    public DateTime LockTime { get; set; }
    public int TimeoutSeconds { get; set; }

    public bool IsExpired =>
        (DateTime.Now - LockTime).TotalSeconds > TimeoutSeconds;
}
```

### Step 5: Orchestrator with Health Monitoring

**Goal:** Monitor instance health and restart failed instances.

```csharp
public class MultiInstanceOrchestrator
{
    private readonly ILog _logger;
    private readonly DocumentLockManager _lockManager;
    private readonly LoadBalancer _loadBalancer;
    private readonly List<SolidWorksInstance> _instances;

    public MultiInstanceOrchestrator(ILog logger, int instanceCount = 3)
    {
        _logger = logger;
        _lockManager = new DocumentLockManager();
        _loadBalancer = new LoadBalancer();
        _instances = new List<SolidWorksInstance>();

        // Start or connect to instances
        for (int i = 0; i < instanceCount; i++)
        {
            try
            {
                var app = SolidWorksInstanceManager.StartNewInstance(visible: false);
                _instances.Add(new SolidWorksInstance
                {
                    Application = app,
                    Visible = false
                });

                _logger.Information($"Started SOLIDWORKS instance {i + 1}/{instanceCount}");
            }
            catch (Exception ex)
            {
                _logger.Error($"Failed to start instance {i + 1}: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Process file with coordinated locking and load balancing.
    /// </summary>
    public ProcessResult ProcessFileCoordinated(string filePath, ProcessFileDelegate processor)
    {
        // Wait for lock
        if (!_lockManager.WaitForLock(filePath, -1, timeoutSeconds: 60))
        {
            return new ProcessResult
            {
                FilePath = filePath,
                Status = "LOCKED",
                Error = "File locked by another instance"
            };
        }

        // Select least-busy instance
        var instance = _loadBalancer.GetLeastBusyInstance(_instances);

        _loadBalancer.RegisterFileStart(instance.ProcessId);

        try
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var result = processor(instance.Application, filePath);
            stopwatch.Stop();

            _loadBalancer.RegisterFileComplete(instance.ProcessId, stopwatch.Elapsed);

            return result;
        }
        finally
        {
            _lockManager.ReleaseLock(filePath, instance.ProcessId);
        }
    }

    /// <summary>
    /// Get health status of all instances.
    /// </summary>
    public InstanceHealthReport GetHealthStatus()
    {
        var report = new InstanceHealthReport { Timestamp = DateTime.Now };

        foreach (var instance in _instances)
        {
            try
            {
                // Test if instance is responsive
                bool isAlive = instance.Application.IsVisible();  // Simple test

                var instanceHealth = new InstanceHealth
                {
                    ProcessId = instance.ProcessId,
                    IsAlive = isAlive,
                    Workload = _loadBalancer.GetWorkloads()
                        .FirstOrDefault(w => w.InstanceId == instance.ProcessId)
                };

                report.Instances.Add(instanceHealth);
            }
            catch
            {
                report.Instances.Add(new InstanceHealth
                {
                    ProcessId = instance.ProcessId,
                    IsAlive = false
                });
            }
        }

        return report;
    }

    /// <summary>
    /// Restart failed instances.
    /// </summary>
    public void RestartFailedInstances()
    {
        var health = GetHealthStatus();

        foreach (var instanceHealth in health.Instances.Where(h => !h.IsAlive))
        {
            _logger.Warning($"Restarting failed instance {instanceHealth.ProcessId}");

            // Remove old instance
            _instances.RemoveAll(i => i.ProcessId == instanceHealth.ProcessId);

            // Start new instance
            try
            {
                var newApp = SolidWorksInstanceManager.StartNewInstance(visible: false);
                _instances.Add(new SolidWorksInstance
                {
                    Application = newApp,
                    Visible = false
                });

                _logger.Information("Instance restarted successfully");
            }
            catch (Exception ex)
            {
                _logger.Error($"Failed to restart instance: {ex.Message}");
            }
        }
    }

    public void Shutdown()
    {
        foreach (var instance in _instances)
        {
            try
            {
                SolidWorksInstanceManager.CloseInstance(instance.Application);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error closing instance: {ex.Message}");
            }
        }

        _instances.Clear();
    }
}

public class InstanceHealthReport
{
    public DateTime Timestamp { get; set; }
    public List<InstanceHealth> Instances { get; set; } = new();
}

public class InstanceHealth
{
    public int ProcessId { get; set; }
    public bool IsAlive { get; set; }
    public InstanceWorkload Workload { get; set; }
}
```

### Step 6: Main Entry Point

**Goal:** Orchestrate the complete multi-instance workflow.

```csharp
class Program
{
    static void Main(string[] args)
    {
        var logger = ConfigureLogging();

        try
        {
            // Create orchestrator with 3 instances
            var orchestrator = new MultiInstanceOrchestrator(logger, instanceCount: 3);

            // Get files to process
            var files = Directory.GetFiles("C:\\sw_files", "*.SLD*").ToList();

            logger.Information($"Processing {files.Count} files with 3 instances");

            // Define processing logic
            ProcessFileDelegate processor = (swApp, filePath) =>
            {
                int errors = 0;
                int warnings = 0;

                IModelDoc2 swDoc = swApp.OpenDoc6(
                    filePath,
                    (int)swDocumentTypes_e.swDocNONE,
                    (int)swOpenDocOptions_e.swOpenDocOptions_Silent,
                    "",
                    ref errors,
                    ref warnings);

                if (swDoc == null)
                {
                    return new ProcessResult
                    {
                        FilePath = filePath,
                        Status = "OPEN_FAILED",
                        Error = $"Error code: {errors}"
                    };
                }

                try
                {
                    // Your processing logic here
                    string partNum = swDoc.GetCustomInfo("PartNumber") ?? "Unknown";

                    return new ProcessResult
                    {
                        FilePath = filePath,
                        Status = "SUCCESS"
                    };
                }
                finally
                {
                    swApp.CloseDoc(swDoc.GetTitle());
                }
            };

            // Process files in parallel with coordination
            var results = new ConcurrentBag<ProcessResult>();

            Parallel.ForEach(files, new ParallelOptions { MaxDegreeOfParallelism = 1 },
                filePath =>
                {
                    var result = orchestrator.ProcessFileCoordinated(filePath, processor);
                    results.Add(result);

                    // Periodically check health
                    if (results.Count % 10 == 0)
                    {
                        orchestrator.RestartFailedInstances();
                    }
                });

            // Report
            var successCount = results.Count(r => r.Status == "SUCCESS");
            logger.Information($"Completed: {successCount}/{results.Count} successful");

            // Print health summary
            var health = orchestrator.GetHealthStatus();
            foreach (var instance in health.Instances)
            {
                logger.Information($"Instance {instance.ProcessId}: " +
                    $"alive={instance.IsAlive}, " +
                    $"processed={instance.Workload?.TotalFilesProcessed ?? 0}");
            }

            orchestrator.Shutdown();
        }
        catch (Exception ex)
        {
            logger.Fatal($"Unhandled exception: {ex.Message}");
        }
    }
}
```

## Error Handling Strategy

| Scenario | Detection | Recovery |
|----------|-----------|----------|
| Instance crashes | Health check fails | Restart instance, reassign work |
| File locked by another instance | TryAcquireLock returns false | Retry with exponential backoff |
| Process deadlock | No progress for timeout period | Kill instance, restart, resume |
| ROT enumeration fails | Exception in GetAllRunningInstances() | Log and fall back to single instance |

## Performance Considerations

- **Instance startup:** ~3-5 seconds per instance
- **File loading:** ~1-10 seconds depending on file size
- **Throughput with 3 instances:** ~3x faster than single instance (typical)
- **Memory usage:** ~300-500 MB per SOLIDWORKS instance
- **Optimal instance count:** CPU cores - 1 (avoid oversubscription)

## Testing Checklist

- [ ] Enumerate running instances and verify process IDs
- [ ] Connect to specific instance by PID
- [ ] Start new instances and verify they load
- [ ] Process files in parallel across instances
- [ ] Verify load balancing distributes work evenly
- [ ] Test file locking prevents concurrent opens
- [ ] Simulate instance crash and verify restart
- [ ] Check memory usage after processing 100+ files
- [ ] Verify all instances shut down cleanly

## Common Pitfalls

1. **Too many instances:** Memory exhaustion; keep to 3-4 max
2. **No locking:** Race conditions on shared files
3. **No health monitoring:** Dead instances block progress
4. **Blocking operations:** Don't use synchronous waits; use timeouts
5. **Resource cleanup:** Always release locks and close documents
