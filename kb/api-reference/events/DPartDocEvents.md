---
title: "DPartDocEvents"
type: api-card
layer: B
interface: DPartDocEvents
tasks: [part-doc-events, doc-events, events, api-card]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# DPartDocEvents

**Namespace:** SolidWorks.Interop.sldworks
**C# Delegate Prefix:** `PartDocEvents_`
**Applies To:** Part documents (`.sldprt`)
**Category:** Events

## Overview

`DPartDocEvents` is the COM event dispatch interface for part documents. In C#, its events are exposed on the `PartDoc` coclass under delegate names prefixed with `PartDocEvents_`. Subscribe by casting your `IPartDoc` reference to `PartDoc` and using `+=`.

For usage patterns including subscription lifecycle and threading rules, see [Event System Overview](./event-system-overview.md).

---

## Events

### AddItemNotify

**Fires when:** A feature, body, or other item is added to the part.

**C# Delegate:** `PartDocEvents_AddItemNotifyEventHandler`

**Signature:**
```csharp
int AddItemNotify(int EntityType, string itemName)
```

**Parameters:**

| Parameter | Type | Description |
|-----------|------|-------------|
| `EntityType` | `int` | Type of the added item. Use `swNotifyEntityType_e` enum values to interpret (e.g., `swNotifyEntityType_e.swNotifyFeature = 1`) |
| `itemName` | `string` | Name of the added item as it appears in the FeatureManager tree |

**Return value:** `0` (return value is not used by SOLIDWORKS; always return 0).

**Notes:**
- Fires after the item has been added; this is a post-notification.
- For features created programmatically, this fires once the feature is committed to the model.
- `EntityType` values correspond to `swNotifyEntityType_e`. Common values: `1` = feature, `2` = body.

**C# Example:**
```csharp
private PartDoc _partDoc;

public void Subscribe(IPartDoc iPartDoc)
{
    _partDoc = (PartDoc)iPartDoc;
    _partDoc.AddItemNotify += OnAddItem;
}

private int OnAddItem(int EntityType, string itemName)
{
    // EntityType 1 = feature
    if (EntityType == 1)
    {
        System.Diagnostics.Debug.WriteLine($"Feature added: {itemName}");
    }
    return 0;
}
```

---

### DeleteItemNotify

**Fires when:** An item is about to be deleted from the part (pre-delete notification).

**C# Delegate:** `PartDocEvents_DeleteItemNotifyEventHandler`

**Signature:**
```csharp
int DeleteItemNotify(int EntityType, string itemName)
```

**Parameters:**

| Parameter | Type | Description |
|-----------|------|-------------|
| `EntityType` | `int` | Type of the item being deleted (same `swNotifyEntityType_e` enum as AddItemNotify) |
| `itemName` | `string` | Name of the item being deleted |

**Return value:** `0` to allow deletion. Returning non-zero does **not** cancel the deletion — this event is pre-notification only and cannot veto the operation.

**Notes:**
- Fires before the deletion is committed; the item still exists at the time the handler runs.
- Useful for capturing data about an item before it is lost (e.g., logging, external sync).

**C# Example:**
```csharp
_partDoc.DeleteItemNotify += OnDeleteItem;

private int OnDeleteItem(int EntityType, string itemName)
{
    System.Diagnostics.Debug.WriteLine($"Deleting item: {itemName} (type {EntityType})");
    return 0;
}
```

---

### RenameItemNotify

**Fires when:** An item in the part is renamed.

**C# Delegate:** `PartDocEvents_RenameItemNotifyEventHandler`

**Signature:**
```csharp
int RenameItemNotify(int EntityType, string itemName)
```

**Parameters:**

| Parameter | Type | Description |
|-----------|------|-------------|
| `EntityType` | `int` | Type of the renamed item |
| `itemName` | `string` | The **new** name of the item after rename |

**Return value:** `0` (informational; return value is not used).

**Notes:**
- `itemName` reflects the new name, not the old one. To track old→new, capture the item name in `DeleteItemNotify` / `AddItemNotify` if needed, or use a pre-rename hook if available for your SOLIDWORKS version.
- Fires after the rename operation is complete.

**C# Example:**
```csharp
_partDoc.RenameItemNotify += OnRenameItem;

private int OnRenameItem(int EntityType, string itemName)
{
    System.Diagnostics.Debug.WriteLine($"Item renamed to: {itemName}");
    return 0;
}
```

---

### RegenNotify

**Fires when:** The part model is rebuilt (regenerated). This includes manual Ctrl+B rebuilds, automatic rebuilds triggered by changes, and programmatic `IModelDoc2.ForceRebuild3` calls.

**C# Delegate:** `PartDocEvents_RegenNotifyEventHandler`

**Signature:**
```csharp
int RegenNotify()
```

**Parameters:** None.

**Return value:** `0` (informational; return value is not used).

**Notes:**
- This is a post-rebuild notification — the rebuild has already completed when the handler fires.
- Use this event to refresh cached data that depends on model geometry (mass properties, bounding boxes, feature states).
- Can fire frequently during interactive editing sessions; keep the handler lightweight.

**C# Example:**
```csharp
_partDoc.RegenNotify += OnRegen;

private int OnRegen()
{
    // Invalidate cached mass properties, update UI, etc.
    System.Diagnostics.Debug.WriteLine("Model rebuilt.");
    return 0;
}
```

---

### FileSaveNotify

**Fires when:** The part is about to be saved (pre-save notification). Supports cancellation.

**C# Delegate:** `PartDocEvents_FileSaveNotifyEventHandler`

**Signature:**
```csharp
int FileSaveNotify(string filename)
```

**Parameters:**

| Parameter | Type | Description |
|-----------|------|-------------|
| `filename` | `string` | Full path of the file being saved |

**Return value:**
- `0` — Allow the save to proceed.
- `1` (non-zero) — **Cancel** the save operation. SOLIDWORKS will not write the file.

**Notes:**
- This is a pre-save event; the file has not yet been written when the handler runs.
- Cancellation (`return 1`) is respected by SOLIDWORKS — useful for validation gates (e.g., enforcing required custom properties before save).
- For Save As operations, use `FileSaveAsNotify2` instead.
- If multiple add-ins subscribe and any returns non-zero, the save is cancelled.

**C# Example:**
```csharp
_partDoc.FileSaveNotify += OnFileSave;

private int OnFileSave(string filename)
{
    // Validate before allowing save
    IModelDoc2 model = _iSwApp.GetActiveDoc() as IModelDoc2;
    if (model == null) return 0;

    ICustomPropertyManager pm = model.Extension.CustomPropertyManager[""];
    string val = "", resolved = "";
    pm.Get4("PartNumber", false, out val, out resolved);

    if (string.IsNullOrEmpty(resolved))
    {
        System.Windows.Forms.MessageBox.Show("PartNumber is required before saving.");
        return 1; // Cancel save
    }

    return 0; // Allow save
}
```

---

### FileSaveAsNotify2

**Fires when:** The part is about to be saved under a new filename via Save As (pre-save notification).

**C# Delegate:** `PartDocEvents_FileSaveAsNotify2EventHandler`

**Signature:**
```csharp
int FileSaveAsNotify2(string filename)
```

**Parameters:**

| Parameter | Type | Description |
|-----------|------|-------------|
| `filename` | `string` | Full path of the new filename being saved to |

**Return value:**
- `0` — Allow the Save As to proceed.
- `1` (non-zero) — **Cancel** the Save As operation.

**Notes:**
- The `2` suffix indicates this is the updated version of the original `FileSaveAsNotify`.
- `filename` is the target path, not the original path.
- The original document path remains unchanged at the time this fires.

**C# Example:**
```csharp
_partDoc.FileSaveAsNotify2 += OnFileSaveAs;

private int OnFileSaveAs(string filename)
{
    System.Diagnostics.Debug.WriteLine($"Save As to: {filename}");
    // Optionally validate target path or log the rename
    return 0;
}
```

---

### FileReloadNotify

**Fires when:** The document has been reloaded from disk (e.g., after an external change and the user accepts the reload prompt).

**C# Delegate:** `PartDocEvents_FileReloadNotifyEventHandler`

**Signature:**
```csharp
int FileReloadNotify()
```

**Parameters:** None.

**Return value:** `0` (informational; return value is not used).

**Notes:**
- Fires after the file content has been refreshed from disk.
- Any object references obtained before the reload (e.g., `IFeature`, `IBody2`) may be stale and should be re-obtained.
- Use this event to invalidate caches and refresh add-in state that depends on model contents.

**C# Example:**
```csharp
_partDoc.FileReloadNotify += OnFileReload;

private int OnFileReload()
{
    // Invalidate all cached references to features, bodies, etc.
    _cachedFeatures.Clear();
    System.Diagnostics.Debug.WriteLine("Document reloaded from disk.");
    return 0;
}
```

---

### DestroyNotify2

**Fires when:** The document is about to be closed (destroyed). This is the last event fired for a document.

**C# Delegate:** `PartDocEvents_DestroyNotify2EventHandler`

**Signature:**
```csharp
int DestroyNotify2(int DestroyType)
```

**Parameters:**

| Parameter | Type | Description |
|-----------|------|-------------|
| `DestroyType` | `int` | Reason the document is being destroyed. Use `swDestroyNotifyType_e` enum values |

**`swDestroyNotifyType_e` values:**

| Value | Name | Meaning |
|-------|------|---------|
| `0` | `swDestroyNotifyType_e.swDestroyNotifyDestroy` | Document is being permanently closed |
| `1` | `swDestroyNotifyType_e.swDestroyNotifyHidden` | Document is being hidden (not destroyed) |

**Return value:** `0` (informational; return value is not used).

**Notes:**
- This is the correct place to unsubscribe document-level events. Failing to unsubscribe here results in a dangling event connection that can cause crashes after the document is closed.
- The `IPartDoc` / `PartDoc` object is still technically valid at the time this fires, but should not be used after the handler returns.
- Always check `DestroyType` — if the type is `swDestroyNotifyHidden`, the document may be reopened later and you should not fully tear down state.

**C# Example:**
```csharp
_partDoc.DestroyNotify2 += OnDocDestroy;

private int OnDocDestroy(int DestroyType)
{
    // Unsubscribe all document events to prevent dangling connections
    _partDoc.AddItemNotify -= OnAddItem;
    _partDoc.DeleteItemNotify -= OnDeleteItem;
    _partDoc.RenameItemNotify -= OnRenameItem;
    _partDoc.RegenNotify -= OnRegen;
    _partDoc.FileSaveNotify -= OnFileSave;
    _partDoc.FileSaveAsNotify2 -= OnFileSaveAs;
    _partDoc.FileReloadNotify -= OnFileReload;
    _partDoc.DestroyNotify2 -= OnDocDestroy;

    _partDoc = null;
    System.Diagnostics.Debug.WriteLine($"Document destroyed (type {DestroyType}).");
    return 0;
}
```

---

## Subscribing to All Part Events — Complete Example

```csharp
using SolidWorks.Interop.sldworks;

public class PartEventHandler
{
    private PartDoc _partDoc;

    public void Attach(IPartDoc iPartDoc)
    {
        _partDoc = (PartDoc)iPartDoc;

        _partDoc.AddItemNotify      += OnAddItem;
        _partDoc.DeleteItemNotify   += OnDeleteItem;
        _partDoc.RenameItemNotify   += OnRenameItem;
        _partDoc.RegenNotify        += OnRegen;
        _partDoc.FileSaveNotify     += OnFileSave;
        _partDoc.FileSaveAsNotify2  += OnFileSaveAs;
        _partDoc.FileReloadNotify   += OnFileReload;
        _partDoc.DestroyNotify2     += OnDocDestroy;
    }

    private void Detach()
    {
        if (_partDoc == null) return;

        _partDoc.AddItemNotify      -= OnAddItem;
        _partDoc.DeleteItemNotify   -= OnDeleteItem;
        _partDoc.RenameItemNotify   -= OnRenameItem;
        _partDoc.RegenNotify        -= OnRegen;
        _partDoc.FileSaveNotify     -= OnFileSave;
        _partDoc.FileSaveAsNotify2  -= OnFileSaveAs;
        _partDoc.FileReloadNotify   -= OnFileReload;
        _partDoc.DestroyNotify2     -= OnDocDestroy;

        _partDoc = null;
    }

    private int OnAddItem(int EntityType, string itemName)
    {
        System.Diagnostics.Debug.WriteLine($"[AddItem] type={EntityType} name={itemName}");
        return 0;
    }

    private int OnDeleteItem(int EntityType, string itemName)
    {
        System.Diagnostics.Debug.WriteLine($"[DeleteItem] type={EntityType} name={itemName}");
        return 0;
    }

    private int OnRenameItem(int EntityType, string itemName)
    {
        System.Diagnostics.Debug.WriteLine($"[RenameItem] type={EntityType} newName={itemName}");
        return 0;
    }

    private int OnRegen()
    {
        System.Diagnostics.Debug.WriteLine("[Regen] Model rebuilt.");
        return 0;
    }

    private int OnFileSave(string filename)
    {
        System.Diagnostics.Debug.WriteLine($"[FileSave] Saving: {filename}");
        return 0; // Return 1 to cancel
    }

    private int OnFileSaveAs(string filename)
    {
        System.Diagnostics.Debug.WriteLine($"[FileSaveAs] Saving as: {filename}");
        return 0;
    }

    private int OnFileReload()
    {
        System.Diagnostics.Debug.WriteLine("[FileReload] Document reloaded from disk.");
        return 0;
    }

    private int OnDocDestroy(int DestroyType)
    {
        System.Diagnostics.Debug.WriteLine($"[Destroy] type={DestroyType}");
        Detach();
        return 0;
    }
}
```

---

## Related

- [Event System Overview](./event-system-overview.md) — Threading, subscription patterns, VBA usage
- [ISldWorksEvents](./ISldWorksEvents.md) — Application-level events
- [IPartDoc](../document-management/IPartDoc.md) — Part document interface

## See Also

- SOLIDWORKS API Help — `DPartDocEvents` Interface
- SOLIDWORKS API Help — `swNotifyEntityType_e` Enumeration
- SOLIDWORKS API Help — `swDestroyNotifyType_e` Enumeration
