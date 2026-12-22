---
title: "Centre rectangle on a datum plane, blind extrude"
type: recipe
layer: B
tasks: [centre-rectangle, sketch-rectangle, extrude, boss, block]
confidence: high
sw_checked: 29.5.1.1
verified_sw2021: true
status: verified
compiles_csharp5: true
sw_version: "29.5.1"
date: 2026-12-22
job: "first-live-test"
measured_result: "50 x 20 x 30 mm intended and measured, volume 30000 mm3, 0 feature errors"
code_path: "stages/03_build/output/first-live-test/block.cs"
---
# Centre rectangle on a datum plane, blind extrude

Five calls: select plane, open sketch, rectangle, extrude, name. **The sketch gets no dimensions here**, so use this only for throwaway or test geometry. For a real part use [dimensioned-block](../cookbook/features/dimensioned-block.md).

## Signature
`Extension.SelectByID2` -> `SketchManager.InsertSketch(true)` -> `SketchManager.CreateCenterRectangle` -> `FeatureManager.FeatureExtrusion3` -> `IFeature.Name`

## Parameters
| Name | Value used | Why |
|---|---|---|
| CreateCenterRectangle X2, Y2 | half length, half depth, in meters | the corner, measured from the centre |
| Sd | true | one direction |
| Flip | false | only matters for cuts |
| Dir | false | `true` reverses the extrusion |
| T1, D1 | blind, height in meters | the only size here |
| Merge, UseFeatScope, UseAutoSelect | true, true, true | normal single-body boss |
| T0, StartOffset, FlipStartOffset | sketch plane, 0.0, false | StartOffset is a `double` |
| all others | 0 or false | draft, second direction and surface offsets are off |

## Returns
`FeatureExtrusion3` returns the feature, or null if it failed. It takes the active sketch, so no separate exit call is needed.

## Example
```csharp
doc.ClearSelection2(true);
if (!doc.Extension.SelectByID2("Top Plane", "PLANE", 0, 0, 0, false, 0, null, 0)) { /* stop */ }
doc.SketchManager.InsertSketch(true);
doc.SketchManager.AddToDB = true;
object segs = doc.SketchManager.CreateCenterRectangle(0, 0, 0, LenX / 2000.0, DepZ / 2000.0, 0);
doc.SketchManager.AddToDB = false;
var feat = doc.FeatureManager.FeatureExtrusion3(true, false, false,
    (int)swEndConditions_e.swEndCondBlind, 0, HgtY / 1000.0, 0,
    false, false, false, false, 0, 0, false, false, false, false,
    true, true, true, (int)swStartConditions_e.swStartSketchPlane, 0.0, false) as IFeature;
// null-check segs and feat, then name them
feat.Name = "PRE_Block";
((IFeature)feat.GetFirstSubFeature()).Name = "PRE_BlockSketch";
```

## Pitfalls
- Top Plane sketch: sketch x = model X, sketch y = model -Z. Extrudes to +Y by default.
- Look the sketch up again after the extrude; references go stale.

## Verified
- SolidWorks: 29.5.1, date: 2026-12-22, job: first-live-test
- Intended vs measured: X -25..25, Y 0..20, Z -15..15 mm, all equal; volume 30000 mm3; 1 body
- Feature errors: 0. Saved: yes. Confirmed again by a separate measure-only run.
- Not verified: reversing with `Dir`, other planes, parts that already have bodies.
