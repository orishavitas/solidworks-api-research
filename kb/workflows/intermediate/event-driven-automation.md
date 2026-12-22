---
title: "Event-Driven Automation"
type: workflow
layer: B
tasks: [event-driven-automation, driven-automation, intermediate, workflow]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Event-Driven Automation

**Complexity:** Moderate
**Typical Implementation Time:** 8-12 hours
**Use When:** You need SOLIDWORKS to automatically trigger actions when events occur (save, open, feature added, component loaded, etc.)

## Overview

Event-driven automation uses SOLIDWORKS event notifications to react to user actions without requiring an add-in UI or external polling. When an event fires (document saved, part opened, assembly updated), your event handler executes custom logic. This is ideal for validation on save, automatic metadata updates, compliance checks, or triggering downstream processes.

Key characteristic: Code runs only when triggered by events, consuming minimal resources until an event occurs.

## Architecture

```
User Action (Save, Open, etc.)
    ↓
SOLIDWORKS Event System
    ↓
Event Handler (your code)
    ├─ Validate / Process
    ├─ Optional: Update document
    └─ Optional: Trigger external action
    ↓
Continue or Block (return true/false)
```

## Common Events

| Event | When Triggered | Use Case |
|-------|----------------|----------|
| `OnDocumentOpen` | File opens | Initialize metadata, validate compatibility |
| `OnDocumentSave` | File saved (Ctrl+S or API) | Validate properties before saving |
| `OnDocumentLoad` | Assembly component loads | Track component modifications |
| `OnModifyNotify` | Any feature/body modified | Track changes, trigger validation |
| `OnRebuild` | Document rebuilt (F5) | Post-rebuild validation/updates |
| `OnSelectionChange` | Selection changes | Update UI or highlight specific features |
| `OnComponentStateChange` | Component suppressed/released | Handle configuration changes |

## Step-by-Step Implementation

### Step 1: Create Add-in Framework

**Goal:** Set up the basic add-in structure that will host your event handlers.

**Key APIs:** `ISwAddin`, COM registration

```csharp
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using System.Runtime.InteropServices;

[ComVisible(true)]
[Guid("12345678-1234-1234-1234-123456789012")]  // Generate unique GUID
public class EventDrivenAddin : ISwAddin
{
    private ISldWorks _swApp;
    private DocumentEventManager _eventManager;

    public bool ConnectToSW(object ThisSW, int cookie)
    {
        _swApp = (ISldWorks)ThisSW;
        _eventManager = new DocumentEventManager(_swApp);

        // Register for document-level events
        SetupApplicationLevelEvents();

        return true;
    }

    public void DisconnectFromSW()
    {
        // Cleanup
        _eventManager?.Disconnect();
    }

    private void SetupApplicationLevelEvents()
    {
        // Register for "Open Document" event at application level
        _swApp.SetAddinCallbackInfo(0, this, (int)cookie);
    }
}
```

### Step 2: Document Event Manager

**Goal:** Manage events for each open document.

**Key APIs:** `ModelDocEventManager`, `DModelDoc_EventHandler`

```csharp
public class DocumentEventManager
{
    private readonly ISldWorks _swApp;
    private readonly Dictionary<string, DocumentEvents> _activeDocuments = new();
    private ILog _logger;

    public DocumentEventManager(ISldWorks swApp)
    {
        _swApp = swApp;
        _logger = LoggerService.GetLogger();
    }

    /// <summary>
    /// Called when a new document is opened. Register event handlers.
    /// </summary>
    public void AttachToDocument(IModelDoc2 swDoc)
    {
        if (swDoc == null) return;

        string docKey = swDoc.GetPathName();
        if (_activeDocuments.ContainsKey(docKey)) return;

        var docEvents = new DocumentEvents(swDoc, _logger);
        _activeDocuments[docKey] = docEvents;

        _logger.Information($"Attached to document: {swDoc.GetTitle()}");
    }

    /// <summary>
    /// Called when a document closes. Detach handlers.
    /// </summary>
    public void DetachFromDocument(IModelDoc2 swDoc)
    {
        if (swDoc == null) return;

        string docKey = swDoc.GetPathName();
        if (_activeDocuments.TryGetValue(docKey, out var events))
        {
            events.Detach();
            _activeDocuments.Remove(docKey);
            _logger.Information($"Detached from document: {swDoc.GetTitle()}");
        }
    }

    public void Disconnect()
    {
        foreach (var events in _activeDocuments.Values)
        {
            events.Detach();
        }
        _activeDocuments.Clear();
    }
}

/// <summary>
/// Wraps event handlers for a single document.
/// </summary>
public class DocumentEvents
{
    private readonly IModelDoc2 _swDoc;
    private readonly ILog _logger;

    // COM event interface references
    private PartDoc_EventHandler _partEvents;
    private AssemblyDoc_EventHandler _asmEvents;
    private DrawingDoc_EventHandler _drawingEvents;

    public DocumentEvents(IModelDoc2 swDoc, ILog logger)
    {
        _swDoc = swDoc;
        _logger = logger;

        AttachEventHandlers();
    }

    private void AttachEventHandlers()
    {
        try
        {
            switch ((swDocumentTypes_e)_swDoc.GetType())
            {
                case swDocumentTypes_e.swDocPART:
                    var partDoc = (IPartDoc)_swDoc;
                    _partEvents = new PartDoc_EventHandler(partDoc, _logger);
                    break;

                case swDocumentTypes_e.swDocASSEMBLY:
                    var asmDoc = (IAssemblyDoc)_swDoc;
                    _asmEvents = new AssemblyDoc_EventHandler(asmDoc, _logger);
                    break;

                case swDocumentTypes_e.swDocDRAWING:
                    var dwgDoc = (IDrawingDoc)_swDoc;
                    _drawingEvents = new DrawingDoc_EventHandler(dwgDoc, _logger);
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to attach event handlers: {ex.Message}");
        }
    }

    public void Detach()
    {
        _partEvents?.Detach();
        _asmEvents?.Detach();
        _drawingEvents?.Detach();
    }
}
```

### Step 3: Event Handler for Parts

**Goal:** Implement OnSave and OnOpen events for part documents.

**Key APIs:** `DPartDocEvents_EventHandler`, event methods

```csharp
public class PartDoc_EventHandler
{
    private readonly IPartDoc _partDoc;
    private readonly ILog _logger;

    // COM event sink
    private DPartDocEvents_EventHandler _eventSink;

    public PartDoc_EventHandler(IPartDoc partDoc, ILog logger)
    {
        _partDoc = partDoc;
        _logger = logger;

        AttachHandlers();
    }

    private void AttachHandlers()
    {
        try
        {
            // Cast to event interface
            _eventSink = new PartDocEventSink(this);

            // Register for specific events
            ((DPartDocEvents_EventHandler)_partDoc).OnSave += OnSave;
            ((DPartDocEvents_EventHandler)_partDoc).OnOpen += OnOpen;
            ((DPartDocEvents_EventHandler)_partDoc).OnModifyNotify += OnModifyNotify;

            _logger.Information("Part document event handlers attached");
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to attach part event handlers: {ex.Message}");
        }
    }

    /// <summary>
    /// Fires when the document is saved.
    /// Return: true to continue, false to prevent save.
    /// </summary>
    private int OnSave()
    {
        try
        {
            _logger.Information($"OnSave: {_partDoc.GetTitle()}");

            // Example: Validate required properties before save
            if (!ValidateRequiredProperties(_partDoc as IModelDoc2))
            {
                _logger.Warning("Save blocked: missing required properties");
                return 0;  // Block save
            }

            // Example: Auto-update revision
            UpdateRevisionProperty(_partDoc as IModelDoc2);

            _logger.Information("Save validation passed");
            return 1;  // Allow save
        }
        catch (Exception ex)
        {
            _logger.Error($"OnSave error: {ex.Message}");
            return 1;  // Allow save even on error (don't block user)
        }
    }

    /// <summary>
    /// Fires when the document is opened.
    /// </summary>
    private int OnOpen()
    {
        try
        {
            _logger.Information($"OnOpen: {_partDoc.GetTitle()}");

            // Example: Initialize metadata if missing
            InitializeMetadata(_partDoc as IModelDoc2);

            return 1;
        }
        catch (Exception ex)
        {
            _logger.Error($"OnOpen error: {ex.Message}");
            return 1;
        }
    }

    /// <summary>
    /// Fires when any feature, body, or sketch is modified.
    /// </summary>
    private int OnModifyNotify()
    {
        try
        {
            _logger.Debug($"OnModifyNotify: {_partDoc.GetTitle()}");
            // Optional: Trigger validation, updates, etc.
            return 1;
        }
        catch (Exception ex)
        {
            _logger.Error($"OnModifyNotify error: {ex.Message}");
            return 1;
        }
    }

    private bool ValidateRequiredProperties(IModelDoc2 swDoc)
    {
        var requiredProps = new[] { "PartNumber", "Description", "Material" };

        foreach (string propName in requiredProps)
        {
            object value = swDoc.GetCustomInfo(propName);
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                _logger.Warning($"Missing required property: {propName}");
                return false;
            }
        }

        return true;
    }

    private void UpdateRevisionProperty(IModelDoc2 swDoc)
    {
        object revObj = swDoc.GetCustomInfo("Revision");
        string revision = revObj?.ToString() ?? "0";

        if (int.TryParse(revision, out int rev))
        {
            swDoc.SetCustomInfo("Revision", (rev + 1).ToString());
            swDoc.SetCustomInfo("LastModified", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            _logger.Information($"Updated Revision to {rev + 1}");
        }
    }

    private void InitializeMetadata(IModelDoc2 swDoc)
    {
        if (string.IsNullOrEmpty(swDoc.GetCustomInfo("PartNumber")?.ToString()))
        {
            swDoc.SetCustomInfo("PartNumber", Path.GetFileNameWithoutExtension(swDoc.GetPathName()));
        }

        if (string.IsNullOrEmpty(swDoc.GetCustomInfo("CreatedDate")?.ToString()))
        {
            swDoc.SetCustomInfo("CreatedDate", DateTime.Now.ToString("yyyy-MM-dd"));
        }
    }

    public void Detach()
    {
        try
        {
            ((DPartDocEvents_EventHandler)_partDoc).OnSave -= OnSave;
            ((DPartDocEvents_EventHandler)_partDoc).OnOpen -= OnOpen;
            ((DPartDocEvents_EventHandler)_partDoc).OnModifyNotify -= OnModifyNotify;
        }
        catch { }
    }
}
```

### Step 4: Assembly-Level Event Handler

**Goal:** Handle component load, suppression, and configuration events.

**Key APIs:** `DAssemblyDocEvents_EventHandler`

```csharp
public class AssemblyDoc_EventHandler
{
    private readonly IAssemblyDoc _asmDoc;
    private readonly ILog _logger;

    public AssemblyDoc_EventHandler(IAssemblyDoc asmDoc, ILog logger)
    {
        _asmDoc = asmDoc;
        _logger = logger;

        AttachHandlers();
    }

    private void AttachHandlers()
    {
        try
        {
            ((DAssemblyDocEvents_EventHandler)_asmDoc).OnComponentStateChange += OnComponentStateChange;
            ((DAssemblyDocEvents_EventHandler)_asmDoc).OnComponentLoad += OnComponentLoad;

            _logger.Information("Assembly document event handlers attached");
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to attach assembly event handlers: {ex.Message}");
        }
    }

    /// <summary>
    /// Fires when a component is loaded/unloaded/suppressed/released.
    /// </summary>
    private int OnComponentStateChange(IComponent2 component, int newState, int oldState)
    {
        try
        {
            var state = (swComponentSuppressionState_e)newState;
            _logger.Information($"Component {component.Name2} state changed to {state}");

            // Example: Validate assembly after configuration change
            if (state == swComponentSuppressionState_e.swComponentSuppressed)
            {
                _logger.Information($"  Suppressed: {component.Name2}");
            }

            return 1;
        }
        catch (Exception ex)
        {
            _logger.Error($"OnComponentStateChange error: {ex.Message}");
            return 1;
        }
    }

    /// <summary>
    /// Fires when a component is loaded from the vault/disk.
    /// </summary>
    private int OnComponentLoad(IComponent2 component)
    {
        try
        {
            _logger.Debug($"Component loaded: {component.Name2}");
            return 1;
        }
        catch (Exception ex)
        {
            _logger.Error($"OnComponentLoad error: {ex.Message}");
            return 1;
        }
    }

    public void Detach()
    {
        try
        {
            ((DAssemblyDocEvents_EventHandler)_asmDoc).OnComponentStateChange -= OnComponentStateChange;
            ((DAssemblyDocEvents_EventHandler)_asmDoc).OnComponentLoad -= OnComponentLoad;
        }
        catch { }
    }
}
```

### Step 5: Application-Level Event Wrapper

**Goal:** Hook into document open events at the application level to attach handlers.

**Key APIs:** `DPartDocEvents_OnOpenPreNotify`

```csharp
public class ApplicationEventManager
{
    private readonly ISldWorks _swApp;
    private readonly DocumentEventManager _docEventManager;
    private readonly ILog _logger;

    public ApplicationEventManager(ISldWorks swApp, DocumentEventManager docEventManager)
    {
        _swApp = swApp;
        _docEventManager = docEventManager;
        _logger = LoggerService.GetLogger();
    }

    /// <summary>
    /// Register for document open notifications at app level.
    /// This is typically called from addin ConnectToSW.
    /// </summary>
    public void RegisterOpenDocumentHandler()
    {
        // In a real add-in, you'd use the callback mechanism
        // For now, this is a conceptual placeholder
        _logger.Information("Application event handler registered");
    }

    /// <summary>
    /// Called whenever a document opens.
    /// Attach event handlers to the new document.
    /// </summary>
    public void OnDocumentOpened(IModelDoc2 swDoc)
    {
        _docEventManager.AttachToDocument(swDoc);
    }

    /// <summary>
    /// Called whenever a document closes.
    /// Detach event handlers.
    /// </summary>
    public void OnDocumentClosed(IModelDoc2 swDoc)
    {
        _docEventManager.DetachFromDocument(swDoc);
    }
}
```

## Error Handling Strategy

| Scenario | Detection | Recovery |
|----------|-----------|----------|
| Event handler throws exception | Try-catch in handler | Log error, return 1 (allow operation to continue) |
| Property write fails in OnSave | SetCustomInfo returns error | Log and allow save anyway (don't block user) |
| Document already closed | Reference is null | Check for null, return gracefully |
| ROT enumeration fails | Exception thrown | Continue, log warning, no events registered |

## Performance Considerations

- **Event frequency:** OnModifyNotify can fire hundreds of times during a rebuild; use throttling if needed
- **Blocking saves:** Keep OnSave handlers fast; long-running validation should show progress dialog
- **Memory cleanup:** Always detach handlers when document closes to prevent memory leaks
- **Thread safety:** SOLIDWORKS API calls must occur on the main thread; use `Invoke()` if needed

## Testing Checklist

- [ ] Save document and verify OnSave event fires
- [ ] Open document and verify OnOpen event fires
- [ ] Suppress component and verify OnComponentStateChange fires
- [ ] Modify feature and verify OnModifyNotify fires
- [ ] Close document and verify handlers are detached (no memory leak)
- [ ] Test OnSave validation with missing property (confirm block works)
- [ ] Verify auto-update of revision property after save
- [ ] Check log file for all event firings

## Common Patterns

**Pattern 1: Blocking Save on Validation Failure**
```csharp
private int OnSave()
{
    if (!ValidateCompliance())
    {
        MessageBox.Show("Save blocked: compliance check failed");
        return 0;  // Block save
    }
    return 1;  // Allow save
}
```

**Pattern 2: Throttling OnModifyNotify**
```csharp
private DateTime _lastModifyTime = DateTime.MinValue;

private int OnModifyNotify()
{
    if ((DateTime.Now - _lastModifyTime).TotalSeconds < 2)
        return 1;  // Ignore if fired within 2 seconds

    _lastModifyTime = DateTime.Now;
    // Process expensive operation
    return 1;
}
```

**Pattern 3: Triggering External Process on Save**
```csharp
private int OnSave()
{
    // After save completes, trigger downstream action
    string filePath = _partDoc.GetPathName();
    Task.Run(() =>
    {
        System.Diagnostics.Process.Start("sync_to_erp.exe", filePath);
    });
    return 1;
}
```
