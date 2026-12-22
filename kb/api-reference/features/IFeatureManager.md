---
title: "IFeatureManager"
type: api-card
layer: B
interface: IFeatureManager
tasks: [feature-manager, features, api-card]
confidence: medium
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# IFeatureManager

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** FeatureManager object (COM)
**Category:** Features

## Overview

`IFeatureManager` is the primary interface for programmatically creating and managing features in the SOLIDWORKS Feature Manager design tree. It exposes methods for creating solid features (extrusions, cuts, revolves, patterns), managing sketches, and reordering the feature tree. It is accessed through the `FeatureManager` property on `IModelDoc2`.

Unlike `IFeature`, which represents an individual existing feature, `IFeatureManager` is the factory and controller: it creates new features, inserts sketches, and restructures the tree. Feature creation methods consume the currently active sketch and return the newly created `IFeature` object (or `null` on failure).

> **Confidence:** MEDIUM — Method signatures below are inferred from community sources and observed API patterns. Validate parameter types against the official SOLIDWORKS API Help (`IFeatureManager` object page) before use in production code.

---

## Access Pattern

```csharp
ISldWorks swApp = GetSolidWorksInstance();
IModelDoc2 swDoc = (IModelDoc2)swApp.ActiveDoc;
IFeatureManager featMgr = swDoc.FeatureManager;
```

`FeatureManager` is a direct property on `IModelDoc2` — no cast or extension object is required.

---

## Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| `FeatureManager` *(on IModelDoc2)* | IFeatureManager | Read | Entry point — returns the Feature Manager for the document |
| `SketchManager` | ISketchManager | Read | Returns the sketch manager for creating and editing sketch geometry |

---

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| `FeatureExtrusion3(...)` | IFeature | Creates a boss/base extrusion from the active sketch |
| `FeatureCut3(...)` | IFeature | Creates a cut extrusion from the active sketch |
| `FeatureRevolve2(...)` | IFeature | Creates a revolve feature around a selected axis |
| `InsertNewPart()` | bool | Creates a new body/part context in a multi-body part |
| `InsertSketch2(bool bStartEdit)` | ISketch | Inserts a new sketch on the selected plane or face |
| `InsertSetFeatureName(string featureName)` | void | Renames the most recently created feature |
| `MoveToFolder(IFeature, IFeature, bool)` | void | Moves a feature to a folder position in the tree |
| `InsertSortedFolders()` | void | Sorts feature folder order in the tree |
| `ReorderFeature(IFeature, IFeature, int)` | void | Reorders a feature relative to a reference feature |
| `FeatureLinearPattern3(...)` | IFeature | Creates a linear pattern of a feature |

---

## Method Details

### FeatureExtrusion3

Creates a boss/base extrusion feature from the currently active sketch. Returns the created `IFeature`, or `null` if creation fails (e.g., no active sketch, invalid geometry).

**Signature:**
```csharp
IFeature FeatureExtrusion3(
    bool   Sd,                  // True = single direction; False = two directions
    bool   Flip,                // Flip side to cut (cuts only); does not reverse a boss
    bool   Dir,                 // True = reverse the extrusion direction; False = default
    int    T1,                  // End condition type (direction 1) — swEndConditions_e
    int    T2,                  // End condition type (direction 2) — swEndConditions_e
    double d1,                  // Depth (direction 1) in meters
    double d2,                  // Depth (direction 2) in meters
    bool   Dchk1,               // Apply draft (direction 1)
    bool   Dchk2,               // Apply draft (direction 2)
    bool   Ddir1,               // Draft direction outward (direction 1)
    bool   Ddir2,               // Draft direction outward (direction 2)
    double Dang1,               // Draft angle (direction 1) in radians
    double Dang2,               // Draft angle (direction 2) in radians
    bool   OffsetReverse1,      // Reverse offset (direction 1)
    bool   OffsetReverse2,      // Reverse offset (direction 2)
    bool   TranslateSurface1,   // Translate surface (direction 1)
    bool   TranslateSurface2,   // Translate surface (direction 2)
    bool   Merge,               // Merge result with existing bodies
    bool   UseFeatScope,        // Use feature scope
    bool   UseAutoSelect,       // Auto-select bodies in scope
    int    T0,                  // Start condition — swStartConditions_e
    double StartOffset,         // Start offset distance in meters (used with an offset start condition)
    bool   FlipStartOffset      // Flip direction of start offset
);
```

**End condition enum values (`swEndConditions_e`):**

| Value | Constant | Meaning |
|-------|----------|---------|
| 0 | `swEndCondBlind` | Blind (fixed depth) |
| 1 | `swEndCondThroughAll` | Through All |
| 2 | `swEndCondThroughAllBoth` | Through All (both directions) |
| 3 | `swEndCondUpToVertex` | Up To Vertex |
| 4 | `swEndCondUpToSurface` | Up To Surface |
| 6 | `swEndCondOffsetFromSurface` | Offset From Surface |

---

### FeatureCut3

Creates a cut extrusion feature from the active sketch. Parameters follow the same pattern as `FeatureExtrusion3` but with a reduced set (no merge/scope parameters, as cuts subtract material).

**Signature:**
```csharp
IFeature FeatureCut3(
    bool   Sd,
    bool   Flip,
    bool   Dir,
    int    T1,
    int    T2,
    double d1,
    double d2,
    bool   Dchk1,
    bool   Dchk2,
    bool   Ddir1,
    bool   Ddir2,
    double Dang1,
    double Dang2,
    bool   OffsetReverse1,
    bool   OffsetReverse2,
    bool   TranslateSurface1,
    bool   TranslateSurface2,
    bool   NormalCut,           // Normal cut (sheet metal)
    bool   UseFeatScope,
    bool   UseAutoSelect,
    int    AssemblyFeatureScope,
    bool   AutoSelectComponents,
    bool   PropagateFeatureToParts
);
```

---

### FeatureRevolve2

Creates a revolve feature around a selected centerline or axis. The sketch must be active and a centerline or axis must be selected before calling this method.

**Signature:**
```csharp
IFeature FeatureRevolve2(
    double angle,           // Revolve angle (direction 1) in radians
    double angle2,          // Revolve angle (direction 2) in radians
    int    revType,         // Revolve type — swRevolveSurfTypes_e (0=one-dir, 1=mid-plane, 2=two-dir)
    bool   isSolidRev,      // True = solid revolve; False = surface revolve
    bool   isThinRev,       // True = thin feature revolve
    bool   isMergeSolids,   // Merge with existing solids
    bool   flipDir,         // Flip direction of revolve
    bool   isThinBody,      // Thin body
    double thickness1,      // Thin feature thickness (direction 1) in meters
    double thickness2,      // Thin feature thickness (direction 2) in meters
    bool   isAutoSelect,    // Auto-select bodies
    bool   featureScope,    // Use feature scope
    bool   bAutoSolve       // Auto-solve after creation
);
```

---

### InsertNewPart

Creates a new part body context within the current part document (multi-body workflow). Returns `true` on success.

**Signature:**
```csharp
bool InsertNewPart();
```

---

### InsertSketch2

Inserts a new sketch on the currently selected plane or planar face and optionally begins editing it. Returns the `ISketch` object for the new sketch.

**Signature:**
```csharp
ISketch InsertSketch2(bool bStartEdit);
// bStartEdit: True = immediately enter sketch edit mode
```

> Note: A plane or face must be selected before calling this method. Use `IModelDoc2.SelectByID2` to select a plane (e.g., "Front Plane") prior to insertion.

---

### InsertSetFeatureName

Renames the most recently created feature. Must be called immediately after the feature creation method, before any other operations.

**Signature:**
```csharp
void InsertSetFeatureName(string featureName);
// featureName: The new name string to apply to the last-created feature
```

---

### MoveToFolder

Moves a feature to a position in the feature tree relative to another feature, optionally placing it before that feature.

**Signature:**
```csharp
void MoveToFolder(
    IFeature fromFeature,   // Feature to move
    IFeature toFeature,     // Target reference feature (folder destination)
    bool     bBefore        // True = place before toFeature; False = place after
);
```

---

### InsertSortedFolders

Sorts all feature folders in the Feature Manager tree into alphabetical order. No parameters.

**Signature:**
```csharp
void InsertSortedFolders();
```

---

### ReorderFeature

Reorders a feature in the tree relative to a reference feature at a specified position.

**Signature:**
```csharp
void ReorderFeature(
    IFeature swFeature,          // Feature to reorder
    IFeature referenceFeature,   // Feature to reorder relative to
    int      position            // 0 = before referenceFeature; 1 = after referenceFeature
);
```

---

### FeatureLinearPattern3

Creates a linear (rectangular) pattern of a feature along one or two directions.

**Signature:**
```csharp
IFeature FeatureLinearPattern3(
    int    D1TotalInstances,    // Total instances in direction 1
    double D1Spacing,           // Spacing between instances (direction 1) in meters
    int    D2TotalInstances,    // Total instances in direction 2
    double D2Spacing,           // Spacing between instances (direction 2) in meters
    bool   PatternBodyFeatures, // Pattern body features
    bool   GeometryPattern,     // Geometry pattern (skip feature solve)
    bool   CreateSeedCut,       // Create seed cut
    bool   VarySketch,          // Vary sketch geometry with instances
    int    D1InstancesSpacingType, // Direction 1 spacing type
    int    D2InstancesSpacingType  // Direction 2 spacing type
);
```

> A direction reference (edge or axis) must be pre-selected before calling this method.

---

## Critical Workflow: Creating a Feature Programmatically

Feature creation in the SOLIDWORKS API follows a strict sequence. The Feature Manager methods do not accept geometry parameters directly — they consume the active sketch state at the time of the call.

**Steps:**

1. Select a plane or face for the sketch
2. Insert and activate a sketch (`InsertSketch2`)
3. Add geometry to the sketch via `SketchManager`
4. Close the sketch (`ISketchManager.InsertSketch`)
5. Call the feature creation method (e.g., `FeatureExtrusion3`)
6. The sketch is consumed and a feature is returned
7. Optionally rename the feature with `InsertSetFeatureName`

```csharp
// Full workflow: select plane → sketch → extrude
ISldWorks swApp = GetSolidWorksInstance();
IModelDoc2 swDoc = (IModelDoc2)swApp.ActiveDoc;
IFeatureManager featMgr = swDoc.FeatureManager;
ISketchManager sketchMgr = featMgr.SketchManager;

// 1. Select the Top Plane for the sketch
swDoc.Extension.SelectByID2("Top Plane", "PLANE", 0, 0, 0, false, 0, null, 0);

// 2. Insert a new sketch and enter edit mode
sketchMgr.InsertSketch(true);

// 3. Draw a rectangle (center at origin, 0.1m x 0.05m)
double halfW = 0.05; // 50mm half-width
double halfH = 0.025; // 25mm half-height
sketchMgr.CreateCenterRectangle(0, 0, 0, halfW, halfH, 0);

// 4. Exit sketch edit mode (closes and finalizes the sketch)
sketchMgr.InsertSketch(true);

// 5. Extrude: blind, 0.02m (20mm) depth, no draft, merge with body
// swEndCondBlind = 0
IFeature extrudeFeature = featMgr.FeatureExtrusion3(
    true,   // Sd: single direction
    false,  // Flip: do not flip
    false,  // Dir: normal direction
    0,      // T1: Blind (swEndCondBlind)
    0,      // T2: unused (single direction)
    0.02,   // d1: 20mm depth
    0.0,    // d2: unused
    false, false,       // no draft
    false, false,
    0.0, 0.0,           // draft angles
    false, false,       // offset reverse
    false, false,       // translate surface
    true,               // Merge: merge with existing bodies
    false,              // UseFeatScope
    true,               // UseAutoSelect
    0,                  // T0: default start condition
    false,              // StartOffset
    false               // FlipStartOffset
);

if (extrudeFeature == null)
{
    Console.WriteLine("ERROR: Extrusion failed — check that sketch was active and closed.");
}
else
{
    // 6. Rename the feature
    featMgr.InsertSetFeatureName("Base Extrusion");
    Console.WriteLine($"Created feature: {extrudeFeature.GetName()}");
}

// Rebuild the model to apply changes
swDoc.EditRebuild3();
```

---

## Important Notes

- **Active sketch required:** All feature creation methods (`FeatureExtrusion3`, `FeatureCut3`, `FeatureRevolve2`) require a completed, closed sketch to be the active/last-edited sketch. If no valid sketch is present, the method returns `null`. Selecting the wrong entity before calling will also produce `null`.

- **Use the highest-numbered version:** SOLIDWORKS API versioning appends a number to method names when the signature changes (e.g., `FeatureExtrusion`, `FeatureExtrusion2`, `FeatureExtrusion3`). Always use the highest-numbered variant available for your target API version. Lower-numbered variants are deprecated and may not support all end conditions.

- **Depths are in meters:** All dimensional parameters (`d1`, `d2`, `thickness1`, etc.) use SI units (meters), not millimeters. Convert before passing: `0.025` = 25mm.

- **Angles are in radians:** All angular parameters (`Dang1`, `Dang2`, `angle`, `angle2`) use radians. Convert from degrees: `Math.PI / 180.0 * degrees`.

- **Rebuild after creation:** Call `IModelDoc2.EditRebuild3()` after creating features to ensure the model is up to date and downstream features are re-evaluated.

- **InsertSetFeatureName timing:** This method must be called immediately after the feature creation call. Calling it after any intervening operation may rename the wrong feature.

- **FeatureLinearPattern3 requires pre-selection:** A direction reference (linear edge or axis) must be selected via `SelectByID2` before calling this method.

---

## Related Classes

- [IModelDoc2](../document-management/IModelDoc2.md) — Document that exposes the `FeatureManager` property
- [IFeature](./IFeature.md) — Individual feature objects returned by creation methods
- ISketchManager — Creates sketch geometry; accessed via `FeatureManager.SketchManager`
- [IExtrudeFeatureData2](./IExtrudeFeatureData2.md) — Data object for reading/editing extrusion parameters after creation

## See Also

- SOLIDWORKS API Help — FeatureManager Object
- Phase 2 Baseline — Features & Sketches category
- Pattern reference — Programmatic Feature Creation
