---
title: "PropertyManager Page — Full Example"
type: recipe
layer: B
tasks: [property-manager-page, manager-page, add-ins, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# PropertyManager Page — Full Example

**Difficulty:** Advanced
**Category:** add-ins
**APIs Used:** IPropertyManagerPage2, IPropertyManagerPageHandler, IPropertyManagerPageGroup, IPropertyManagerPageTextbox, IPropertyManagerPageNumberbox, IPropertyManagerPageCheckbox, IPropertyManagerPageListbox, IPropertyManagerPageButton, ICommandManager, IModelDoc2, ICustomPropertyManager
**Language:** C# only

## Use Case

You need to present a native SOLIDWORKS-style panel (the left-side PropertyManager pane) for user input — the same UI paradigm used by SOLIDWORKS's own features like Extrude or Fillet. This recipe builds a **"Part Stamp"** tool that collects a part number, material, and a revision flag from the user, then writes those values back to the document's custom properties on OK.

This recipe extends [basic-addin-skeleton.md](./basic-addin-skeleton.md). You must already have a working add-in that reaches `ConnectToSW` before adding a PropertyManager Page to it.

## Prerequisites

- A working add-in project (see `basic-addin-skeleton.md`)
- SOLIDWORKS 2020 or later
- NuGet references: `SolidWorks.Interop.sldworks`, `SolidWorks.Interop.swconst`, `SolidWorks.Interop.swpublished`
- A part document open when the command is invoked

## Architecture Overview

A PropertyManager Page involves three distinct objects that must stay alive for the lifetime of the page:

| Object | Role |
|--------|------|
| `IPropertyManagerPage2` | The page itself — holds the layout and title |
| `IPropertyManagerPageHandler` | A **separate** callback class that receives all user events |
| Control objects (textbox, listbox, etc.) | Retrieved after creation; used to read/write values |

The handler class must be a standalone COM-visible object. Implementing `IPropertyManagerPageHandler` on the add-in class itself will cause SOLIDWORKS to silently ignore callbacks.

## Code Example

### C# — Full Implementation

**File structure:**
```
MyAddIn/
  MyAddIn.cs                  ← add-in class (extends the skeleton)
  PartStampPage.cs            ← PropertyManager Page + handler
```

---

**PartStampPage.cs**
```csharp
using System;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swpublished;

namespace MyCompany.SolidWorksAddIn
{
    // ─── Control ID Constants ─────────────────────────────────────────────────
    // Every control on a page needs a unique integer ID.
    // Centralise them here to avoid silent collisions.
    internal static class PartStampControlIds
    {
        public const int GROUP_MAIN       = 1;
        public const int CTRL_PART_NUMBER = 2;
        public const int CTRL_MATERIAL    = 3;
        public const int CTRL_REVISION_B  = 4;
        public const int CTRL_APPLY_BTN   = 5;   // optional extra button
    }

    // ─── PropertyManager Page + Handler ───────────────────────────────────────
    /// <summary>
    /// Manages the "Part Stamp" PropertyManager Page lifecycle.
    /// Create one instance, call Show() to open the page, and let
    /// OnOK / OnCancel drive the result.
    /// </summary>
    public class PartStampPage
    {
        // ── State ──────────────────────────────────────────────────────────────
        private readonly ISldWorks                _swApp;
        private IPropertyManagerPage2             _page;
        private PartStampPageHandler              _handler;

        // Control references — populated in BuildPage(), read in OnOK
        private IPropertyManagerPageTextbox       _ctrlPartNumber;
        private IPropertyManagerPageListbox       _ctrlMaterial;
        private IPropertyManagerPageCheckbox      _ctrlRevisionB;

        // ── Construction ──────────────────────────────────────────────────────
        public PartStampPage(ISldWorks swApp)
        {
            _swApp   = swApp ?? throw new ArgumentNullException(nameof(swApp));
            _handler = new PartStampPageHandler(this);
            BuildPage();
        }

        // ── Public API ────────────────────────────────────────────────────────

        /// <summary>Opens the page in the SOLIDWORKS PropertyManager pane.</summary>
        public void Show()
        {
            // Show2(int options) — pass 0 for default behaviour.
            // The page stays open until the user clicks OK or Cancel,
            // or until code calls page.Close().
            _page.Show2(0);
        }

        /// <summary>Programmatically close the page (e.g., from a toolbar button).</summary>
        /// <param name="ok">True = treat as OK, False = treat as Cancel.</param>
        public void Close(bool ok)
        {
            _page.Close(ok);
        }

        // ── Page Construction ─────────────────────────────────────────────────

        private void BuildPage()
        {
            // swPropertyManagerPageOptions_e flags:
            //   swPropertyManagerOptions_OkayButton    = 1
            //   swPropertyManagerOptions_CancelButton  = 2
            //   swPropertyManagerOptions_LockedPage    = 0 (not locked)
            int pageOptions =
                (int)swPropertyManagerPageOptions_e.swPropertyManagerOptions_OkayButton |
                (int)swPropertyManagerPageOptions_e.swPropertyManagerOptions_CancelButton;

            int errors = 0;

            // IPropertyManagerPage2 is created via ICommandManager, not ISldWorks.
            // The handler must already exist before this call.
            ICommandManager cmdMgr = _swApp.GetCommandManager(0);

            _page = (IPropertyManagerPage2)cmdMgr.CreatePropertyManagerPage(
                title:   "Part Stamp",
                options: pageOptions,
                handler: _handler,
                Errors:  ref errors);

            if (_page == null || errors != 0)
                throw new InvalidOperationException(
                    $"Failed to create PropertyManager Page. Error code: {errors}");

            Marshal.ReleaseComObject(cmdMgr);

            AddControls();
        }

        private void AddControls()
        {
            // ── Group box ─────────────────────────────────────────────────────
            // Groups visually cluster related controls under a collapsible header.
            IPropertyManagerPageGroup grpMain = _page.AddGroupBox(
                Id:      PartStampControlIds.GROUP_MAIN,
                Caption: "Stamp Details",
                Options: (int)swAddGroupBoxOptions_e.swGroupBoxOptions_Visible |
                         (int)swAddGroupBoxOptions_e.swGroupBoxOptions_Expanded);

            // ── Part Number textbox ───────────────────────────────────────────
            // AddControl2 is the universal factory for all control types.
            // It returns object; cast to the concrete control interface.
            _ctrlPartNumber = (IPropertyManagerPageTextbox)grpMain.AddControl2(
                Id:          PartStampControlIds.CTRL_PART_NUMBER,
                ControlType: (int)swPropertyManagerPageControlType_e.swControlType_Textbox,
                Caption:     "Part Number",
                LeftAlign:   (int)swPropertyManagerPageControlLeftAlign_e.swControlAlign_Indent,
                Options:     (int)swAddControlOptions_e.swControlOptions_Visible |
                             (int)swAddControlOptions_e.swControlOptions_Enabled,
                Tip:         "Enter the part number (e.g. PN-12345)");

            _ctrlPartNumber.Text = string.Empty;   // default value

            // ── Material dropdown (listbox) ───────────────────────────────────
            _ctrlMaterial = (IPropertyManagerPageListbox)grpMain.AddControl2(
                Id:          PartStampControlIds.CTRL_MATERIAL,
                ControlType: (int)swPropertyManagerPageControlType_e.swControlType_Listbox,
                Caption:     "Material",
                LeftAlign:   (int)swPropertyManagerPageControlLeftAlign_e.swControlAlign_Indent,
                Options:     (int)swAddControlOptions_e.swControlOptions_Visible |
                             (int)swAddControlOptions_e.swControlOptions_Enabled,
                Tip:         "Select the primary material");

            // Populate list items; CurrentSelection is 0-based index.
            _ctrlMaterial.AddItems(new string[] { "Steel", "Aluminum", "Plastic" });
            _ctrlMaterial.CurrentSelection = 0;   // default: Steel

            // ── Revision B checkbox ───────────────────────────────────────────
            _ctrlRevisionB = (IPropertyManagerPageCheckbox)grpMain.AddControl2(
                Id:          PartStampControlIds.CTRL_REVISION_B,
                ControlType: (int)swPropertyManagerPageControlType_e.swControlType_Checkbox,
                Caption:     "Mark as Revision B",
                LeftAlign:   (int)swPropertyManagerPageControlLeftAlign_e.swControlAlign_Indent,
                Options:     (int)swAddControlOptions_e.swControlOptions_Visible |
                             (int)swAddControlOptions_e.swControlOptions_Enabled,
                Tip:         "Check to flag this part as Revision B");

            _ctrlRevisionB.Checked = false;        // default: unchecked
        }

        // ── Event Callbacks (called by PartStampPageHandler) ──────────────────

        internal void OnTextboxChanged(int id, string text)
        {
            if (id == PartStampControlIds.CTRL_PART_NUMBER)
            {
                // Live validation example: warn if empty
                _page.SetCursor((int)swPropertyManagerPageCursors_e.swPropertyManagerPageCursors_Advance);
            }
        }

        internal void OnListboxSelectionChanged(int id, int selection)
        {
            // React to material change if needed (e.g., update a preview)
        }

        internal void OnCheckboxChanged(int id, bool state)
        {
            // React to revision B toggle if needed
        }

        internal void OnButtonPressed(int id)
        {
            // Handle any extra buttons you add beyond OK/Cancel
        }

        /// <summary>
        /// Called by the handler when the user clicks OK.
        /// Values are still readable here — page has not yet closed.
        /// </summary>
        internal void OnOK()
        {
            try
            {
                string partNumber  = _ctrlPartNumber.Text;
                string material    = GetSelectedMaterial();
                bool   isRevisionB = _ctrlRevisionB.Checked;

                WriteCustomProperties(partNumber, material, isRevisionB);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Part Stamp failed to save: {ex.Message}", "Part Stamp");
            }
        }

        internal void OnCancel()
        {
            // Nothing to undo — no preview geometry was added.
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private string GetSelectedMaterial()
        {
            string[] items = { "Steel", "Aluminum", "Plastic" };
            int idx = _ctrlMaterial.CurrentSelection;
            return (idx >= 0 && idx < items.Length) ? items[idx] : string.Empty;
        }

        private void WriteCustomProperties(string partNumber, string material, bool revisionB)
        {
            IModelDoc2 swDoc = _swApp.ActiveDoc;
            if (swDoc == null)
                throw new InvalidOperationException("No active document.");

            // Custom properties live on ICustomPropertyManager.
            // Pass "" for the configuration name to target the root/file-level properties.
            ICustomPropertyManager propMgr = swDoc.Extension.CustomPropertyManager[""];

            SetOrAdd(propMgr, "PartNumber", partNumber);
            SetOrAdd(propMgr, "Material",   material);
            SetOrAdd(propMgr, "RevisionB",  revisionB ? "Yes" : "No");

            swDoc.SetSaveFlag();   // mark document as modified so SOLIDWORKS prompts to save
        }

        private static void SetOrAdd(ICustomPropertyManager mgr, string name, string value)
        {
            // Delete + re-add is the safest cross-version approach.
            // ICustomPropertyManager.Set2 is available in SW2014+.
            mgr.Delete2(name);
            mgr.Add3(
                FieldName: name,
                FieldType: (int)swCustomInfoType_e.swCustomInfoText,
                FieldValue: value,
                OverwriteExisting: (int)swCustomPropertyAddOption_e.swCustomPropertyReplaceValue);
        }
    }

    // ─── Handler Class ────────────────────────────────────────────────────────
    /// <summary>
    /// COM-visible handler that receives all PropertyManager Page events.
    /// Must be a SEPARATE class from the add-in; SOLIDWORKS will not fire
    /// callbacks if the handler is the add-in object itself.
    /// </summary>
    [ComVisible(true)]
    public class PartStampPageHandler : IPropertyManagerPageHandler
    {
        private readonly PartStampPage _page;

        public PartStampPageHandler(PartStampPage page)
        {
            _page = page;
        }

        // ── IPropertyManagerPageHandler members ──────────────────────────────

        public void AfterActivation() { }

        public void AfterClose()
        {
            // Page object is still valid here but controls are gone.
            // Do NOT call _page.Close() from here — you are already inside Close.
        }

        public int OnActiveXControlCreated(int Id, bool Status) => 0;

        public void OnButtonPress(int Id)
        {
            _page.OnButtonPressed(Id);
        }

        public void OnCheckboxCheck(int Id, bool Checked)
        {
            _page.OnCheckboxChanged(Id, Checked);
        }

        public void OnClose(int Reason)
        {
            // swPropertyManagerPageCloseReasons_e:
            //   swPropertyManagerPageClose_Okay   = 1
            //   swPropertyManagerPageClose_Cancel = 0
            bool isOk = (Reason == (int)swPropertyManagerPageCloseReasons_e.swPropertyManagerPageClose_Okay);

            if (isOk)
                _page.OnOK();
            else
                _page.OnCancel();
        }

        public void OnComboboxEditChanged(int Id, string Text) { }

        public void OnComboboxSelectionChanged(int Id, int NewSelection) { }

        public void OnGainedFocus(int Id) { }

        public void OnGroupCheck(int Id, bool Checked) { }

        public void OnGroupExpand(int Id, bool Expanded) { }

        public bool OnHelp() => false;

        public bool OnKeystroke(int Wparam, int Message, int Lparam, int Id) => false;

        public void OnListboxSelectionChanged(int Id, int NewSelection)
        {
            _page.OnListboxSelectionChanged(Id, NewSelection);
        }

        public bool OnNextPage() => false;

        public void OnNumberboxChanged(int Id, double Value) { }

        public void OnNumberboxTrackingCompleted(int Id, double Value) { }

        public bool OnOK() => true;   // return true to allow the page to close

        public bool OnPreviousPage() => false;

        public void OnRedo() { }

        public void OnSelectionboxCalloutCreated(int Id) { }

        public void OnSelectionboxCalloutDestroyed(int Id) { }

        public void OnSelectionboxFocusChanged(int Id) { }

        public void OnSelectionboxListChanged(int Id, int Count) { }

        public void OnSliderPositionChanged(int Id, double Value) { }

        public void OnSliderTrackingCompleted(int Id, double Value) { }

        public bool OnTabClicked(int Id) => false;

        public void OnTextboxChanged(int Id, string Text)
        {
            _page.OnTextboxChanged(Id, Text);
        }

        public void OnUndo() { }

        public void OnWhatsNew() { }

        public void OnLostFocus(int Id) { }

        public void OnListboxRMBUp(int Id, int PosX, int PosY) { }
    }
}
```

---

**MyAddIn.cs — Wiring the Page into the Add-in**
```csharp
using System;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace MyCompany.SolidWorksAddIn
{
    [ComVisible(true)]
    [Guid("YOUR-UNIQUE-GUID-HERE")]
    public class MyAddIn : ISwAddin
    {
        private ISldWorks      _swApp;
        private int            _addinCookie;
        private ICommandManager _cmdMgr;

        // Keep a reference alive for the entire session.
        // If you let this go out of scope the page is GC'd while open.
        private PartStampPage  _partStampPage;

        public bool ConnectToSW(object ThisSW, int Cookie)
        {
            _swApp       = (ISldWorks)ThisSW;
            _addinCookie = Cookie;
            _cmdMgr      = _swApp.GetCommandManager(Cookie);

            AddCommands();
            return true;
        }

        public bool DisconnectFromSW()
        {
            // Close the page if still open to avoid orphaned UI
            _partStampPage?.Close(false);
            _partStampPage = null;

            if (_cmdMgr != null)
            {
                Marshal.ReleaseComObject(_cmdMgr);
                _cmdMgr = null;
            }

            _swApp = null;
            return true;
        }

        private void AddCommands()
        {
            // Wire a command group button to OnOpenPartStamp.
            // See basic-addin-skeleton.md for full CommandGroup setup.
            // Simplified: add a menu item named "Part Stamp" under Tools menu.
            int cmdGroupId = 1;
            ICommandGroup cmdGroup = _cmdMgr.CreateCommandGroup2(
                UserID:      cmdGroupId,
                Title:       "Part Stamp",
                ToolTip:     "Stamp custom properties onto the active part",
                Hint:        "Opens the Part Stamp property panel",
                Position:    -1,
                IgnorePreviousVersion: true,
                Errors:      out int _);

            // Add a single command; the callback delegate name is the method name.
            cmdGroup.AddCommandItem2(
                Name:           "Open Part Stamp",
                Position:       -1,
                HintString:     "Open the Part Stamp panel",
                ToolTip:        "Part Stamp",
                ImageListIndex: 0,
                CallbackFunction: "OnOpenPartStamp",
                EnableMethod:   "IsPartStampEnabled",
                UserID:         100,
                MenuTBOption:   (int)swCommandItemType_e.swMenuItem |
                                (int)swCommandItemType_e.swToolbarItem);

            cmdGroup.Activate();
        }

        // Called when SOLIDWORKS evaluates whether the button should be enabled.
        public int IsPartStampEnabled()
        {
            // Enable only when a part is open
            IModelDoc2 doc = _swApp?.ActiveDoc;
            bool enabled = doc != null &&
                           doc.GetType() == (int)swDocumentTypes_e.swDocPART;
            return enabled ? 1 : 0;
        }

        // Callback fired when the user clicks the "Part Stamp" button.
        public void OnOpenPartStamp()
        {
            try
            {
                IModelDoc2 doc = _swApp.ActiveDoc;
                if (doc == null)
                {
                    System.Windows.Forms.MessageBox.Show(
                        "Open a part document first.", "Part Stamp");
                    return;
                }

                // Create a fresh page each time it is opened.
                // Do not reuse a closed page — recreate it instead.
                _partStampPage = new PartStampPage(_swApp);
                _partStampPage.Show();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Could not open Part Stamp: {ex.Message}", "Part Stamp");
            }
        }
    }
}
```

## How It Works

1. **`BuildPage()`** calls `ICommandManager.CreatePropertyManagerPage` with a handler instance and option flags. This allocates the page but does not display it.
2. **`AddControls()`** uses `IPropertyManagerPageGroup.AddControl2` to add controls inside a group box. Each call returns a typed control interface (`IPropertyManagerPageTextbox`, etc.) used later to read or set values.
3. **`_page.Show2(0)`** opens the page in the left pane. SOLIDWORKS owns the lifetime from here — do not dispose or release the page object while it is open.
4. The user interacts with controls. SOLIDWORKS calls the handler's `OnTextboxChanged`, `OnCheckboxCheck`, etc. in real time.
5. When the user clicks **OK**, SOLIDWORKS calls `OnClose(Reason=1)`. The handler routes this to `PartStampPage.OnOK()` where values are still readable via the control interfaces.
6. **`WriteCustomProperties()`** accesses `ICustomPropertyManager` via `swDoc.Extension.CustomPropertyManager[""]` and stamps three file-level custom properties.
7. After `OnClose` returns, SOLIDWORKS closes the panel. `AfterClose()` fires — by this point control values are no longer reliably accessible.

## Control Type Reference

| Control type constant | C# interface | Notes |
|---|---|---|
| `swControlType_Textbox` | `IPropertyManagerPageTextbox` | Multi-line supported via options |
| `swControlType_Numberbox` | `IPropertyManagerPageNumberbox` | Supports units, min/max, step |
| `swControlType_Checkbox` | `IPropertyManagerPageCheckbox` | Binary true/false |
| `swControlType_Listbox` | `IPropertyManagerPageListbox` | Use `AddItems(string[])` to populate |
| `swControlType_Combobox` | `IPropertyManagerPageCombobox` | Editable listbox variant |
| `swControlType_Button` | `IPropertyManagerPageButton` | Extra action buttons |
| `swControlType_Selectionbox` | `IPropertyManagerPageSelectionbox` | Pick geometry from viewport |
| `swControlType_Slider` | `IPropertyManagerPageSlider` | Numeric range picker |

## Key Gotchas

- **Control IDs must be unique within the page.** Duplicate IDs cause callbacks to fire on the wrong control or not at all. Use integer constants (like `PartStampControlIds`) defined once per page.

- **Handler must be a separate COM-visible class.** If you pass `this` (the add-in object) as the handler, SOLIDWORKS will not fire any callbacks. The handler must be a distinct `[ComVisible(true)]` class that implements `IPropertyManagerPageHandler`.

- **Do not dispose the page while it is open.** Calling `Marshal.ReleaseComObject(_page)` while the page is showing will crash SOLIDWORKS. Keep the reference alive in a field until after `AfterClose()` fires.

- **`OnOK` fires before the page closes.** Read all control values inside `OnClose` (or the method it delegates to). By the time `AfterClose()` fires, control interfaces may return stale or empty values.

- **Do not reuse a closed page.** Once closed, a `IPropertyManagerPage2` cannot be re-shown. Construct a new `PartStampPage` instance each time the command is invoked.

- **`ICommandManager` reference for page creation.** `CreatePropertyManagerPage` lives on `ICommandManager`, not `ISldWorks`. You can create a short-lived `ICommandManager` just for page creation (release it immediately after), or reuse the one from `ConnectToSW`.

- **`swDoc.SetSaveFlag()`** marks the document dirty after writing custom properties so the user is prompted to save. Without this, the changes appear in the file but SOLIDWORKS may not prompt to save on exit.

- **Empty listbox selection.** If no item has been selected, `CurrentSelection` returns `-1`. Always bounds-check before indexing into your items array.

## Common Pitfalls

- **Problem:** Callbacks never fire
  - **Fix:** Confirm the handler class has `[ComVisible(true)]` and is a separate class, not the add-in class itself.

- **Problem:** Page opens and immediately closes
  - **Fix:** Check that `OnOK()` on the handler returns `true`. Returning `false` signals SOLIDWORKS to reject the close and re-open, leading to a loop.

- **Problem:** Custom properties not written
  - **Fix:** Confirm `swDoc.Extension.CustomPropertyManager[""]` (empty string = file-level). Using a configuration name that does not exist silently returns a null manager.

- **Problem:** `NullReferenceException` on `_ctrlPartNumber.Text` inside `OnOK`
  - **Fix:** The control reference is only valid after `BuildPage()` completes. Ensure `PartStampPage` is fully constructed before `Show()` is called.

- **Problem:** Add-in crashes when page is open and document is closed
  - **Fix:** Subscribe to `ISldWorksEvents.DestroyNotify2` on the document and call `_partStampPage.Close(false)` before the document is destroyed.

## Variations

### Variation 1: Number Box with Units

```csharp
IPropertyManagerPageNumberbox ctrlThickness =
    (IPropertyManagerPageNumberbox)grpMain.AddControl2(
        Id:          6,
        ControlType: (int)swPropertyManagerPageControlType_e.swControlType_Numberbox,
        Caption:     "Wall Thickness",
        LeftAlign:   (int)swPropertyManagerPageControlLeftAlign_e.swControlAlign_Indent,
        Options:     (int)swAddControlOptions_e.swControlOptions_Visible |
                     (int)swAddControlOptions_e.swControlOptions_Enabled,
        Tip:         "Enter wall thickness in mm");

ctrlThickness.SetRange2(
    Units:    (int)swNumberboxUnitType_e.swNumberBox_Length,
    Minimum:  0.001,      // 1 µm
    Maximum:  1000.0,     // 1 m
    Inclusive: true,
    Increment: 0.5,
    FastIncrement: 5.0,
    SlowIncrement: 0.1);

ctrlThickness.Value = 3.0;   // default 3 mm (value is always in metres internally)
```

### Variation 2: Selection Box (pick geometry)

```csharp
IPropertyManagerPageSelectionbox ctrlFace =
    (IPropertyManagerPageSelectionbox)grpMain.AddControl2(
        Id:          7,
        ControlType: (int)swPropertyManagerPageControlType_e.swControlType_Selectionbox,
        Caption:     "Target Face",
        LeftAlign:   (int)swPropertyManagerPageControlLeftAlign_e.swControlAlign_Indent,
        Options:     (int)swAddControlOptions_e.swControlOptions_Visible |
                     (int)swAddControlOptions_e.swControlOptions_Enabled,
        Tip:         "Select a planar face");

// Restrict to planar faces only
int[] filterFace = { (int)swSelectType_e.swSelFACES };
ctrlFace.SetSelectionFilters(filterFace);
ctrlFace.SingleEntityOnly = true;
```

### Variation 3: Programmatic Close from Another Event

```csharp
// Close the page with OK result from a custom Apply button
internal void OnButtonPressed(int id)
{
    if (id == PartStampControlIds.CTRL_APPLY_BTN)
    {
        // Apply without closing — read values, write properties, leave page open
        OnOK();
        // Do NOT call _page.Close() here if you want to leave the page open
    }
}
```

## Related Recipes

- [basic-addin-skeleton.md](./basic-addin-skeleton.md) — Required foundation: ISwAddin, ConnectToSW, command registration
- [connect-csharp-standalone.md](../connection-setup/connect-csharp-standalone.md) — Standalone (non-add-in) alternative for simple scripts
