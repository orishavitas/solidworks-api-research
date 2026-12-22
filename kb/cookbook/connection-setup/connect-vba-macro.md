---
title: "VBA Macro Entry Point and Connection Pattern"
type: recipe
layer: B
tasks: [connect-vba-macro, vba-macro, connection-setup, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# VBA Macro Entry Point and Connection Pattern

**Difficulty:** Basic
**Category:** connection-setup
**APIs Used:** ISldWorks, IModelDoc2, Application
**Language:** VBA

## Use Case
You're writing a SOLIDWORKS macro in VBA and need to establish the standard connection pattern to the SOLIDWORKS application and active document. This is the foundation for any VBA macro that manipulates SOLIDWORKS models.

## Prerequisites
- SOLIDWORKS 2020 or later
- VBA enabled and macro editor accessible (Tools → Macro → Edit Macro)
- An active SOLIDWORKS document (part, assembly, or drawing)
- Basic VBA syntax understanding

## Code Example

### VBA
```vba
' SOLIDWORKS Macro Entry Point Template
' This is the standard pattern for all VBA macros in SOLIDWORKS

Option Explicit

Dim swApp As SldWorks.SldWorks
Dim swDoc As SldWorks.ModelDoc2
Dim boolstatus As Boolean

Sub main()
    ' Initialize application and document references
    Set swApp = Application.SldWorks
    Set swDoc = swApp.ActiveDoc

    ' Check if a document is actually open
    If swDoc Is Nothing Then
        MsgBox "Please open a SOLIDWORKS file first", vbExclamation, "No Document Open"
        Exit Sub
    End If

    ' Log some basic information
    Debug.Print "Active Document: " & swDoc.GetTitle()
    Debug.Print "Document Type: " & swDoc.GetType()
    Debug.Print "Full Path: " & swDoc.GetPathName()

    ' Call your main macro logic here
    PerformYourAutomation

    ' Save the document if modified
    If swDoc.IsModified() Then
        boolstatus = swDoc.Save3(swSaveAsOptions_Silent, 0, 0)
        If boolstatus Then
            MsgBox "Document saved successfully", vbInformation, "Success"
        Else
            MsgBox "Failed to save document", vbExclamation, "Error"
        End If
    End If

    ' Clean up
    Set swDoc = Nothing
    Set swApp = Nothing

End Sub

' ========== Your Automation Code Below ==========

Sub PerformYourAutomation()
    ' Example: Get basic model information
    Dim docTitle As String
    Dim docPath As String
    Dim docType As swDocumentTypes_e

    docTitle = swDoc.GetTitle()
    docPath = swDoc.GetPathName()
    docType = swDoc.GetType()

    Debug.Print "Macro executed on: " & docTitle

    ' Add your automation logic here
    ' Examples:
    ' - Modify features
    ' - Extract properties
    ' - Create annotations
    ' - Export files

End Sub

' ========== Utility Functions ==========

' Get document type as readable string
Function GetDocTypeString(docType As swDocumentTypes_e) As String
    Select Case docType
        Case swDocPART
            GetDocTypeString = "Part"
        Case swDocASSEMBLY
            GetDocTypeString = "Assembly"
        Case swDocDRAWING
            GetDocTypeString = "Drawing"
        Case Else
            GetDocTypeString = "Unknown"
    End Select
End Function

' Check if document is modified
Function IsDocumentModified() As Boolean
    If Not swDoc Is Nothing Then
        IsDocumentModified = swDoc.IsModified()
    End If
End Function

' Safe document save with error handling
Sub SaveDocument()
    If swDoc Is Nothing Then
        MsgBox "No document open", vbExclamation
        Exit Sub
    End If

    Dim errors As Long
    Dim warnings As Long
    Dim boolstatus As Boolean

    boolstatus = swDoc.Save3(swSaveAsOptions_Silent, errors, warnings)

    If boolstatus Then
        Debug.Print "Document saved. Warnings: " & warnings
    Else
        Debug.Print "Save failed with " & errors & " errors and " & warnings & " warnings"
    End If
End Sub
```

## How It Works

1. **Application.SldWorks** — The standard VBA way to get the SOLIDWORKS application object (replaces COM GetActiveObject)
2. **swApp.ActiveDoc** — Retrieves the currently active document (part, assembly, or drawing)
3. **swDoc Is Nothing** — Checks if a document is open before proceeding (essential safety check)
4. **GetTitle(), GetPathName()** — Extract basic document metadata
5. **Save3()** — Saves the document with error tracking
6. **Set ... = Nothing** — Releases COM references for cleanup

## Common Pitfalls

- **Problem:** "Object required" error on `Set swDoc = swApp.ActiveDoc`
  - **Fix:** Ensure SOLIDWORKS is running and a document is open. The macro fails when no document is active.

- **Problem:** Macro runs but changes aren't saved
  - **Fix:** You must explicitly call `swDoc.Save3()`. Opening a document doesn't automatically enable modification tracking.

- **Problem:** "Permission denied" error
  - **Fix:** The file may be read-only or locked. Check file permissions and that no other user has the file checked out in PDM.

- **Problem:** Changes appear in SOLIDWORKS but macro reports no modifications
  - **Fix:** Some operations (like feature parameter changes) may require a rebuild before `IsModified()` returns true. Call `swDoc.EditRebuild3()` to force rebuild.

- **Problem:** Macro crashes when switching between documents
  - **Fix:** Don't cache document references across user actions. Reassign `swDoc = swApp.ActiveDoc` each time you need the current document.

## Variations

### Variation 1: Work with specific document types
```vba
Sub WorkWithAssemblyOnly()
    Set swDoc = swApp.ActiveDoc

    If swDoc.GetType() = swDocASSEMBLY Then
        Dim swAsm As SldWorks.AssemblyDoc
        Set swAsm = swDoc
        ' Now use assembly-specific methods
    Else
        MsgBox "Please open an assembly", vbExclamation
    End If
End Sub
```

### Variation 2: Macro that handles multiple documents
```vba
Sub ProcessMultipleDocuments()
    ' Get list of open documents
    Dim i As Integer
    Dim docCount As Long

    ' SOLIDWORKS doesn't expose a direct document list,
    ' but you can open files with OpenDoc6 in a loop
    ' See: open-save-document.md recipe
End Sub
```

### Variation 3: Silent execution (no message boxes)
```vba
' Set swApp.Visible = False to hide SOLIDWORKS UI during execution
' Useful for automated batch processing
Sub SilentMacro()
    Dim wasVisible As Boolean
    wasVisible = swApp.Visible

    swApp.Visible = False

    ' Your automation here...

    swApp.Visible = wasVisible
End Sub
```

## Related Recipes
- [connect-csharp-standalone.md](../connection-setup/connect-csharp-standalone.md) — C# equivalent for standalone applications
- [open-save-document.md](../document-management/open-save-document.md) — Opening documents programmatically
- [get-set-custom-properties.md](../document-management/get-set-custom-properties.md) — Working with document properties
