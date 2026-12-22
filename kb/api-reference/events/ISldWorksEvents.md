---
title: "ISldWorksEvents"
type: api-card
layer: B
interface: ISldWorksEvents
tasks: [sldworks-events, events, api-card]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# ISldWorksEvents

**Namespace:** SolidWorks.Interop.sldworks
**C# Delegate Prefix:** `SldWorksEvents_`
**Applies To:** SOLIDWORKS application object (`SldWorks`)
**Category:** Events

## Overview

`DSldWorksEvents` is the COM event dispatch interface for the SOLIDWORKS application object. It provides application-level notifications that fire regardless of which document is active. In C#, these events are exposed on the `SldWorks` coclass under delegate names prefixed with `SldWorksEvents_`.

Application events are the correct place to subscribe to document events: listen for `DocumentLoadNotify2` to know when a new document has opened, then attach document-level handlers to that document.

For usage patterns including subscription lifecycle and threading rules, see [Event System Overview](./event-system-overview.md).

---

## Events

### ActiveDocChangeNotify

**Fires when:** The active document changes — for example, the user clicks a different open document window.

**C# Delegate:** `SldWorksEvents_ActiveDocChangeNotifyEventHandler`

**Signature:**
```csharp
int ActiveDocChangeNotify()
```

**Parameters:** None.

**Return value:** `0` (informational; return value is not used).

**Notes:**
- At the time this fires, `iSwApp.ActiveDoc` already reflects the new active document.
- Fires for all document types (part, assembly, drawing) and also fires with a `null` active doc if the last document is closed.
- Distinct from `ActiveModelDocChangeNotify` — see below.

**C# Example:**
```csharp
_swApp.ActiveDocChangeNotify += OnActiveDocChange;

private int OnActiveDocChange()
{
    IModelDoc2 activeDoc = _iSwApp.ActiveDoc as IModelDoc2;
    string title = activeDoc?.GetTitle() ?? "(none)";
    System.Diagnostics.Debug.WriteLine($"Active doc changed to: {title}");
    return 0;
}
```

---

### DocumentLoadNotify2

**Fires when:** Any document finishes opening — either by the user via File > Open, by another API call, or when SOLIDWORKS auto-opens referenced documents.

**C# Delegate:** `SldWorksEvents_DocumentLoadNotify2EventHandler`

**Signature:**
```csharp
int DocumentLoadNotify2(string docTitle, string docPath)
```

**Parameters:**

| Parameter | Type | Description |
|-----------|------|-------------|
| `docTitle` | `string` | Display title of the document (filename without path, as shown in the title bar) |
| `docPath` | `string` | Full path of the opened document. May be empty for unsaved new documents. |

**Return value:** `0` (informational; return value is not used).

**Notes:**
- The `2` suffix indicates this is the updated version superseding the original `DocumentLoadNotify`.
- At the time this fires, the document is fully loaded and its API object is valid.
- This is the standard point to subscribe to document-level events (e.g., `DPartDocEvents`). Retrieve the document object via `iSwApp.GetOpenDocumentByName(docPath)` or `iSwApp.ActiveDoc`.
- Fires for all document types. Check `IModelDoc2.GetType()` to determine the document type (`swDocPART`, `swDocASSEMBLY`, `swDocDRAWING`).

**C# Example:**
```csharp
_swApp.DocumentLoadNotify2 += OnDocumentLoad;

private int OnDocumentLoad(string docTitle, string docPath)
{
    IModelDoc2 doc = _iSwApp.GetOpenDocumentByName(docPath) as IModelDoc2;
    if (doc == null) return 0;

    int docType = doc.GetType();
    if (docType == (int)swDocumentTypes_e.swDocPART)
    {
        IPartDoc partDoc = (IPartDoc)doc;
        _partEventHandler.Attach(partDoc);
    }

    System.Diagnostics.Debug.WriteLine($"Document loaded: {docTitle} ({docPath})");
    return 0;
}
```

---

### FileOpenNotify2

**Fires when:** A file open operation completes successfully. This is a post-open notification.

**C# Delegate:** `SldWorksEvents_FileOpenNotify2EventHandler`

**Signature:**
```csharp
int FileOpenNotify2(string filename)
```

**Parameters:**

| Parameter | Type | Description |
|-----------|------|-------------|
| `filename` | `string` | Full path of the file that was opened |

**Return value:** `0` (informational; return value is not used).

**Notes:**
- `FileOpenNotify2` fires after the user-initiated open completes; `DocumentLoadNotify2` is broader and also fires for documents opened as references.
- For add-ins that need to react to any document becoming available, prefer `DocumentLoadNotify2`.
- At the time this fires, the document is fully loaded.

**C# Example:**
```csharp
_swApp.FileOpenNotify2 += OnFileOpen;

private int OnFileOpen(string filename)
{
    System.Diagnostics.Debug.WriteLine($"File opened: {filename}");
    return 0;
}
```

---

### BeforeFileOpenNotify1

**Fires when:** A file is about to be opened — before SOLIDWORKS reads the file from disk. Supports cancellation.

**C# Delegate:** `SldWorksEvents_BeforeFileOpenNotify1EventHandler`

**Signature:**
```csharp
int BeforeFileOpenNotify1(string filename)
```

**Parameters:**

| Parameter | Type | Description |
|-----------|------|-------------|
| `filename` | `string` | Full path of the file that is about to be opened |

**Return value:**
- `0` — Allow the file open to proceed.
- `1` (non-zero) — **Cancel** the file open operation.

**Notes:**
- This is a pre-open event; the file has not yet been read at the time this fires.
- Cancellation is respected: returning non-zero prevents the document from opening.
- Useful for enforcing policies (e.g., blocking opens from restricted paths, prompting for checkout in a PDM system).
- At the time this fires, the document object does not yet exist — do not attempt to call `GetOpenDocumentByName`.

**C# Example:**
```csharp
_swApp.BeforeFileOpenNotify1 += OnBeforeFileOpen;

private int OnBeforeFileOpen(string filename)
{
    // Example: block files from a restricted directory
    if (filename.StartsWith(@"C:\Restricted\", StringComparison.OrdinalIgnoreCase))
    {
        System.Windows.Forms.MessageBox.Show($"Opening files from this location is not permitted:\n{filename}");
        return 1; // Cancel the open
    }
    return 0;
}
```

---

### ActiveModelDocChangeNotify

**Fires when:** The active model document changes. This is related to but distinct from `ActiveDocChangeNotify`.

**C# Delegate:** `SldWorksEvents_ActiveModelDocChangeNotifyEventHandler`

**Signature:**
```csharp
int ActiveModelDocChangeNotify()
```

**Parameters:** None.

**Return value:** `0` (informational; return value is not used).

**Notes:**
- `ActiveModelDocChangeNotify` fires when the active model doc pointer changes — including when switching between views of the same document or when a drawing's referenced model changes context.
- `ActiveDocChangeNotify` fires when the top-level active document window changes.
- In most add-in scenarios, `ActiveDocChangeNotify` is the more useful event for tracking which file the user is working on.
- Both events may fire together during a simple document switch.

**C# Example:**
```csharp
_swApp.ActiveModelDocChangeNotify += OnActiveModelDocChange;

private int OnActiveModelDocChange()
{
    IModelDoc2 modelDoc = _iSwApp.ActiveDoc as IModelDoc2;
    System.Diagnostics.Debug.WriteLine($"Active model doc changed: {modelDoc?.GetTitle() ?? "(none)"}");
    return 0;
}
```

---

### DestroyNotify

**Fires when:** SOLIDWORKS is about to shut down. This is the last application-level event before the process exits.

**C# Delegate:** `SldWorksEvents_DestroyNotifyEventHandler`

**Signature:**
```csharp
int DestroyNotify()
```

**Parameters:** None.

**Return value:** `0` (informational; return value is not used).

**Notes:**
- By the time this fires, SOLIDWORKS has already begun its shutdown sequence. Open documents may already be closed.
- Add-ins receive `DisconnectFromSW` before this event fires in normal operation. Use `DisconnectFromSW` for add-in cleanup rather than relying on this event.
- This event is most useful for non-add-in consumers (standalone applications connected via COM) that need to detect when the SOLIDWORKS instance they are connected to is going away.
- Do not attempt to open documents or perform substantive API operations in this handler.

**C# Example:**
```csharp
_swApp.DestroyNotify += OnSwDestroy;

private int OnSwDestroy()
{
    System.Diagnostics.Debug.WriteLine("SOLIDWORKS is closing.");
    // Clean up non-add-in resources (e.g., close log files, flush buffers)
    return 0;
}
```

---

## Complete C# Add-In Example

The following example shows a complete add-in that subscribes to application-level events and dynamically subscribes to part document events as documents are opened.

```csharp
using System;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swpublished;

[System.Runtime.InteropServices.ComVisible(true)]
public class MyEventAddin : ISwAddin
{
    private ISldWorks _iSwApp;
    private SldWorks _swApp;
    private PartEventHandler _currentPartHandler;

    // -------------------------------------------------------
    // ISwAddin lifecycle
    // -------------------------------------------------------

    public bool ConnectToSW(object ThisSW, int cookie)
    {
        _iSwApp = (ISldWorks)ThisSW;
        _swApp  = (SldWorks)ThisSW;

        // Subscribe application-level events
        _swApp.DocumentLoadNotify2       += OnDocumentLoad;
        _swApp.ActiveDocChangeNotify     += OnActiveDocChange;
        _swApp.FileOpenNotify2           += OnFileOpen;
        _swApp.BeforeFileOpenNotify1     += OnBeforeFileOpen;
        _swApp.ActiveModelDocChangeNotify += OnActiveModelDocChange;
        _swApp.DestroyNotify             += OnSwDestroy;

        return true;
    }

    public bool DisconnectFromSW()
    {
        // Unsubscribe application events
        _swApp.DocumentLoadNotify2        -= OnDocumentLoad;
        _swApp.ActiveDocChangeNotify      -= OnActiveDocChange;
        _swApp.FileOpenNotify2            -= OnFileOpen;
        _swApp.BeforeFileOpenNotify1      -= OnBeforeFileOpen;
        _swApp.ActiveModelDocChangeNotify -= OnActiveModelDocChange;
        _swApp.DestroyNotify              -= OnSwDestroy;

        // Detach any active document handler
        _currentPartHandler?.Detach();
        _currentPartHandler = null;

        return true;
    }

    // -------------------------------------------------------
    // Application event handlers
    // -------------------------------------------------------

    private int OnDocumentLoad(string docTitle, string docPath)
    {
        IModelDoc2 doc = _iSwApp.GetOpenDocumentByName(docPath) as IModelDoc2;
        if (doc == null) return 0;

        // If it's a part, attach part-level event handlers
        if (doc.GetType() == (int)swDocumentTypes_e.swDocPART)
        {
            var handler = new PartEventHandler();
            handler.Attach((IPartDoc)doc);
            // In a real add-in, maintain a dictionary keyed on doc path
        }

        return 0;
    }

    private int OnActiveDocChange()
    {
        IModelDoc2 active = _iSwApp.ActiveDoc as IModelDoc2;
        string title = active?.GetTitle() ?? "(none)";
        System.Diagnostics.Debug.WriteLine($"[App] Active doc: {title}");
        return 0;
    }

    private int OnFileOpen(string filename)
    {
        System.Diagnostics.Debug.WriteLine($"[App] File opened: {filename}");
        return 0;
    }

    private int OnBeforeFileOpen(string filename)
    {
        // Return 1 here to cancel the open
        return 0;
    }

    private int OnActiveModelDocChange()
    {
        return 0;
    }

    private int OnSwDestroy()
    {
        System.Diagnostics.Debug.WriteLine("[App] SOLIDWORKS closing.");
        return 0;
    }
}

// -------------------------------------------------------
// Separate class for part document event handling
// -------------------------------------------------------

public class PartEventHandler
{
    private PartDoc _partDoc;

    public void Attach(IPartDoc iPartDoc)
    {
        _partDoc = (PartDoc)iPartDoc;

        _partDoc.FileSaveNotify    += OnFileSave;
        _partDoc.RegenNotify       += OnRegen;
        _partDoc.AddItemNotify     += OnAddItem;
        _partDoc.DestroyNotify2    += OnDocDestroy;
    }

    public void Detach()
    {
        if (_partDoc == null) return;

        _partDoc.FileSaveNotify    -= OnFileSave;
        _partDoc.RegenNotify       -= OnRegen;
        _partDoc.AddItemNotify     -= OnAddItem;
        _partDoc.DestroyNotify2    -= OnDocDestroy;

        _partDoc = null;
    }

    private int OnFileSave(string filename)
    {
        System.Diagnostics.Debug.WriteLine($"[Part] Saving: {filename}");
        return 0; // Return 1 to cancel save
    }

    private int OnRegen()
    {
        System.Diagnostics.Debug.WriteLine("[Part] Rebuilt.");
        return 0;
    }

    private int OnAddItem(int EntityType, string itemName)
    {
        System.Diagnostics.Debug.WriteLine($"[Part] Item added: {itemName}");
        return 0;
    }

    private int OnDocDestroy(int DestroyType)
    {
        Detach();
        return 0;
    }
}
```

---

## VBA Example — Document Save Notification

The following VBA example uses `WithEvents` in a class module to intercept the save event for the active part document.

```vba
' === Module: ThisMacro (standard module) ===
Dim handler As New SaveHandler

Sub main()
    Dim swApp As SldWorks.SldWorks
    Dim swDoc As SldWorks.ModelDoc2

    Set swApp = Application.SldWorks
    Set swDoc = swApp.ActiveDoc

    If swDoc.GetType <> swDocPART Then
        MsgBox "Open a part document first."
        Exit Sub
    End If

    ' Initialize the handler with the active part
    handler.Initialize swDoc
    MsgBox "Save handler attached. Try saving the part."
End Sub
```

```vba
' === Class Module: SaveHandler ===
Dim WithEvents swPart As SldWorks.PartDoc

Public Sub Initialize(partDoc As SldWorks.ModelDoc2)
    Set swPart = partDoc
End Sub

Private Function swPart_FileSaveNotify(ByVal filename As String) As Long
    ' Log the save event
    Debug.Print "Saving part: " & filename

    ' Return 0 to allow, 1 to cancel
    swPart_FileSaveNotify = 0
End Function

Private Function swPart_RegenNotify() As Long
    Debug.Print "Part rebuilt."
    swPart_RegenNotify = 0
End Function
```

**Key VBA rules:**
- `WithEvents` declarations must be in a **class module**, not a standard module.
- The handler variable (`handler` in `ThisMacro`) must remain in scope for events to fire. A local variable in `main()` would be garbage-collected after `main()` returns.
- Event handler names follow the pattern `<variableName>_<eventName>`.

---

## Related

- [Event System Overview](./event-system-overview.md) — Threading, subscription patterns, general concepts
- [DPartDocEvents](./DPartDocEvents.md) — Part document events reference
- [ISwAddin](../add-ins/ISwAddin.md) — Add-in lifecycle interface
- [ISldWorks](../document-management/ISldWorks.md) — Application object reference

## See Also

- SOLIDWORKS API Help — `DSldWorksEvents` Interface
- SOLIDWORKS API Help — `swDocumentTypes_e` Enumeration
- CodeStack — Event-driven add-in examples
