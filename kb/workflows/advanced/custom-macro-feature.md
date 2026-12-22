---
title: "Custom Macro Feature Development"
type: workflow
layer: B
tasks: [custom-macro-feature, macro-feature, advanced, workflow]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Custom Macro Feature Development

**Complexity:** Advanced
**Typical Implementation Time:** 16-24 hours
**Use When:** Creating custom features that appear and behave like native SOLIDWORKS features in the Feature Manager tree

## Overview

A custom macro feature is a VBA or COM-based feature that extends SOLIDWORKS with domain-specific geometry generation. Unlike regular features, macro features:
- Appear in the Feature Manager tree as native features
- Can be rebuilt when parameters change
- Can be suppressed/unsuppressed like native features
- Support edit dialog for parameter modification
- Can be saved and shared with other users

Key use case: Create parametric standard parts (fasteners, brackets, tubes) that act like native SOLIDWORKS features.

## Architecture

```
User Creates Feature (Insert → Macro Feature)
    ↓
Feature Dialog (collect parameters)
    ↓
Macro Feature Callback
    ├─ OnParamChange (parameter modified)
    ├─ OnRegen (rebuild geometry)
    ├─ OnEdit (edit dialog opened)
    └─ OnDelete (feature deleted)
    ↓
Geometry Generation (create bodies/faces)
    ↓
Feature Manager Tree shows custom icon
```

## Step-by-Step Implementation

### Step 1: Create Feature Stub (VBA)

**Goal:** In SOLIDWORKS, create a VBA macro that defines the feature.

This must be done in SOLIDWORKS VBA editor (Tools → Macro → Edit):

```vba
' SwMacroFeature_Main
' Called when feature is created/edited/rebuilt

Function SwMacroFeature_Main(varApp As Object, _
                             varDoc As Object, _
                             varFeat As Object) As Long

    Dim swApp As SldWorks.SldWorks
    Dim swDoc As SldWorks.ModelDoc2
    Dim swFeat As SldWorks.Feature
    Dim swMacroFeat As SldWorks.MacroFeatureData

    Set swApp = varApp
    Set swDoc = varDoc
    Set swFeat = varFeat
    Set swMacroFeat = swFeat.GetDefinition

    ' Check which action is being performed
    Select Case swMacroFeat.GetEditorType()
        Case swMacroFeatureEditorOnlyDelete
            ' Feature is being deleted
            SwMacroFeature_Main = True
            Exit Function

        Case swMacroFeatureEditorNone
            ' Normal rebuild (parameters may have changed)
            SwMacroFeature_Main = SwMacroFeature_Regen(swApp, swDoc, swFeat)
            Exit Function

        Case swMacroFeatureEditorByName
            ' User is editing the feature (dialog)
            SwMacroFeature_Main = True
            Exit Function
    End Select

End Function

Function SwMacroFeature_Regen(swApp As SldWorks.SldWorks, _
                              swDoc As SldWorks.ModelDoc2, _
                              swFeat As SldWorks.Feature) As Long

    Dim swMacroFeat As SldWorks.MacroFeatureData
    Dim swBody As SldWorks.Body2
    Dim length As Double
    Dim diameter As Double
    Dim numHoles As Integer

    Set swMacroFeat = swFeat.GetDefinition

    ' Get parameters from the macro feature
    length = CDbl(swMacroFeat.GetParameter("Length"))
    diameter = CDbl(swMacroFeat.GetParameter("Diameter"))
    numHoles = CInt(swMacroFeat.GetParameter("NumHoles"))

    ' Create geometry based on parameters
    Set swBody = CreateGeometry(swDoc, length, diameter, numHoles)

    If swBody Is Nothing Then
        SwMacroFeature_Regen = False
        Exit Function
    End If

    ' Set the body as the feature's geometry
    swMacroFeat.SetBody swBody

    ' Mark feature as successfully built
    SwMacroFeature_Regen = True

End Function

Function CreateGeometry(swDoc As SldWorks.ModelDoc2, _
                        length As Double, _
                        diameter As Double, _
                        numHoles As Integer) As SldWorks.Body2

    ' This is where you create the actual geometry
    ' For demonstration: create a cylinder with holes

    Dim swModeler As SldWorks.Modeler
    Set swModeler = swDoc.GetModeler

    ' Create cylinder body
    Dim swBox As SldWorks.Body2
    ' ... use modeler to create geometry ...

    Set CreateGeometry = swBox

End Function
```

### Step 2: Define Feature Parameters

**Goal:** Set up the parameters that users can edit.

```vba
' In the feature creation/edit dialog

Function SwMacroFeature_DefineParameters(varApp As Object, _
                                         varDoc As Object, _
                                         varFeat As Object) As Long

    Dim swApp As SldWorks.SldWorks
    Dim swDoc As SldWorks.ModelDoc2
    Dim swFeat As SldWorks.Feature
    Dim swMacroFeat As SldWorks.MacroFeatureData

    Set swApp = varApp
    Set swDoc = varDoc
    Set swFeat = varFeat
    Set swMacroFeat = swFeat.GetDefinition

    ' Define numeric parameters
    swMacroFeat.AddParameter "Length", 100#, True, 0.01, 1000
    swMacroFeat.AddParameter "Diameter", 50#, True, 0.01, 500
    swMacroFeat.AddParameter "NumHoles", 4#, True, 1, 16

    ' Define text parameters
    swMacroFeat.AddParameter "Material", "Steel", True

    ' Add selection parameters (face, edge, etc.)
    swMacroFeat.AddSelectionParameter "FaceSelection", swSelFACES, 1, 1

    SwMacroFeature_DefineParameters = True

End Function
```

### Step 3: Geometry Modeler Usage

**Goal:** Use SOLIDWORKS Modeler to create 3D geometry in the macro.

```vba
Function CreateGeometry(swDoc As SldWorks.ModelDoc2, _
                        length As Double, _
                        diameter As Double, _
                        numHoles As Integer) As SldWorks.Body2

    Dim swModeler As SldWorks.Modeler
    Dim swBody As SldWorks.Body2
    Dim swSheetBody As SldWorks.Body2

    Set swModeler = swDoc.GetModeler

    ' Create cylinder (main body)
    Dim dRadius As Double
    dRadius = diameter / 2#

    ' Create as a sheet (surface)
    ' Note: Modeler requires complex geometry operations
    ' This is simplified; real implementation would create solid body

    ' Create sheet body from surface
    Set swSheetBody = swModeler.CreateSheetFromFaces( _
        Array(swDoc.GetFirstFace()), _
        0)

    ' Offset to create thickness if needed
    If swSheetBody Is Nothing Then
        ' Fall back: return empty body (feature will show error)
        Set CreateGeometry = Nothing
    Else
        Set CreateGeometry = swSheetBody
    End If

End Function
```

### Step 4: C# COM Wrapper (Advanced)

**Goal:** For complex geometry, implement the actual logic in C#.

```csharp
// Create a C# DLL that VBA calls

[ComVisible(true)]
[Guid("B1C2D3E4-F5A6-7890-1234-567890ABCDEF")]
public class MacroFeatureGeometryGenerator
{
    /// <summary>
    /// Generate geometry for macro feature.
    /// Called from VBA macro.
    /// </summary>
    [ComVisible(true)]
    public int GenerateGeometry(
        double length,
        double diameter,
        int numHoles,
        string material,
        ISldWorks swApp,
        IModelDoc2 swDoc,
        IFeature swFeat)
    {
        try
        {
            // Create bodies and features
            IPartDoc partDoc = (IPartDoc)swDoc;

            // Create main cylinder
            CreateCylinderBody(swDoc, diameter, length);

            // Create pattern of holes
            CreateHolePattern(swDoc, numHoles, diameter);

            // Set material property
            SetMaterial(swDoc, material);

            return 1;  // Success
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
            return 0;  // Failure
        }
    }

    private void CreateCylinderBody(IModelDoc2 swDoc, double diameter, double length)
    {
        // Use SOLIDWORKS API to create geometry
        // This involves creating sketches and features
        // Complex operation; see geometry workflow for details
    }

    private void CreateHolePattern(IModelDoc2 swDoc, int numHoles, double diameter)
    {
        // Create sketch with hole points
        // Create pattern feature
    }

    private void SetMaterial(IModelDoc2 swDoc, string material)
    {
        swDoc.SetCustomInfo("Material", material);
    }
}
```

### Step 5: Feature Edit Dialog

**Goal:** Create UI for parameter editing.

```vba
' SwMacroFeature_EditForm
' PropertyManager page for editing macro feature parameters

Function SwMacroFeature_EditForm(varApp As Object, _
                                  varDoc As Object, _
                                  varFeat As Object, _
                                  varOut As Object) As Long

    Dim swApp As SldWorks.SldWorks
    Dim swDoc As SldWorks.ModelDoc2
    Dim swFeat As SldWorks.Feature
    Dim swMacroFeat As SldWorks.MacroFeatureData
    Dim swPropPage As SldWorks.PropertyManagerPage

    Set swApp = varApp
    Set swDoc = varDoc
    Set swFeat = varFeat
    Set swMacroFeat = swFeat.GetDefinition

    ' Create PropertyManager page
    Dim pageHandlers(0) As Object
    pageHandlers(0) = Me

    Set swPropPage = swApp.CreatePropertyManagerPage( _
        "Macro Feature Parameters", _
        1, _
        swPropertyManagerOptions_OkayButton Or swPropertyManagerOptions_CancelButton, _
        pageHandlers)

    ' Add controls
    Dim groupId As Integer
    groupId = 1
    swPropPage.AddGroupBox groupId, "Dimensions", 0

    ' Add input controls
    Dim txtLength As SldWorks.PropertyManagerPageTextbox
    Set txtLength = swPropPage.AddControl(groupId, _
        swControlType_Textbox, _
        "Length:", 0)
    txtLength.SetValue CStr(swMacroFeat.GetParameter("Length"))

    ' ... add more controls ...

    ' Show dialog
    Dim result As Short
    result = swPropPage.Show

    If result = swDialogResult_OK Then
        ' Update parameters from control values
        swMacroFeat.SetParameter "Length", CDbl(txtLength.GetValue)
        ' ... update other parameters ...
    End If

    SwMacroFeature_EditForm = True

End Function
```

### Step 6: Testing & Distribution

**Goal:** Test the macro feature and prepare for distribution.

```vba
' Test the macro feature

Sub TestMacroFeature()

    Dim swApp As SldWorks.SldWorks
    Dim swDoc As SldWorks.ModelDoc2
    Dim swMacroFeatData As SldWorks.MacroFeatureData
    Dim swFeat As SldWorks.Feature

    Set swApp = Application.SldWorks
    Set swDoc = swApp.ActiveDoc

    If swDoc Is Nothing Then
        MsgBox "Please open a part document first."
        Exit Sub
    End If

    ' Create macro feature
    ' Typically done via UI: Insert → Macro Feature
    ' For testing, use API:

    Set swMacroFeatData = swDoc.CreateMacroFeature _
        ("MyMacroFeature", _           ' Feature name
         SwMacroFeature_Main, _        ' Callback function
         SwMacroFeature_DefineParameters, _  ' Parameter function
         SwMacroFeature_EditForm, _    ' Edit dialog function
         Array(), _                    ' Initial parameters
         Array())                      ' Initial selections

    If swMacroFeatData Is Nothing Then
        MsgBox "Failed to create macro feature"
    Else
        MsgBox "Macro feature created successfully"
    End If

End Sub
```

## Distribution

To share the macro feature with other users:

1. **Save as template:** Save document as `.prtdot` (part template) with the macro feature
2. **Distribute macro:** Include the VBA macro code and instructions
3. **Registry entry (optional):** Register the feature for easy insertion

```batch
REM Register macro feature in Windows Registry for easy access
REM (Advanced users only)

REM HKEY_CURRENT_USER\Software\SolidWorks\AddInsTools\MacroFeatures
REM Add entry with feature name and macro path
```

## Error Handling Strategy

| Scenario | Detection | Recovery |
|----------|-----------|----------|
| Parameter validation fails | Parameter outside range | Show error in edit dialog |
| Geometry creation fails | Modeler returns Nothing | Set error status, show message |
| Invalid selection (face, edge) | Selection is null/wrong type | Prompt user to select correct entity |
| Macro code error | VBA throws exception | Display error message, mark feature as failed |

## Performance Considerations

- **Rebuild time:** Macro features rebuild on every parameter change; keep geometry generation efficient
- **Complexity limit:** Avoid complex geometry operations in macro features (performance degrades)
- **Alternative:** For very complex features, create as C# add-in instead

## Testing Checklist

- [ ] Create feature instance in test document
- [ ] Verify parameters appear in Property Manager
- [ ] Edit parameters and confirm rebuild works
- [ ] Suppress/unsuppress feature
- [ ] Delete feature and verify cleanup
- [ ] Save document and verify feature persists
- [ ] Test with various parameter values (edge cases)
- [ ] Verify error handling for invalid inputs

## Common Pitfalls

1. **Not resetting geometry:** Always clear old bodies before creating new ones
2. **Parameter type mismatch:** Ensure parameter types (double, int) are consistent
3. **Selection parameters:** Must validate that user selections are correct type
4. **Memory leaks:** Release all COM objects properly in VBA
5. **Performance:** Don't regenerate entire feature on minor parameter change; optimize incremental updates

## Resources

- **Official Help:** help.solidworks.com (Macro Feature topics)
- **CodeStack:** Extensive macro feature examples with C# integration
- **API Spy:** Record actual API calls from SOLIDWORKS Macro Recorder to understand feature creation

## Variations

**Variation 1: Data-Driven Feature**
```vba
' Generate geometry from external data (CSV, database)
Function CreateFromSpreadsheet(dataFile As String)
    ' Read parameters from CSV
    ' Create feature for each row
End Function
```

**Variation 2: Linked Feature**
```vba
' Feature that updates when source changes
' Requires implementing update logic on each rebuild
```

**Variation 3: Multi-Body Feature**
```vba
' Generate multiple bodies (main + components)
' Use SetBody for each body
```
