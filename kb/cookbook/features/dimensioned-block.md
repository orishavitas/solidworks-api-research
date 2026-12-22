---
title: "Dimensioned block: rectangle, two dimensions, extrude"
type: recipe
layer: B
tasks: [dimensioned-block, sketch-rectangle, add-dimension, fully-defined-sketch, extrude]
confidence: medium
sw_checked: 29.5.1.1
verified_sw2021: false
status: unverified
compiles_csharp5: true
---
# Dimensioned block: rectangle, two dimensions, extrude

The normal way to start a prismatic part: a fully defined sketch with named `Length` and `Depth`, then a blind extrude. **Compiles, not yet run in SolidWorks.** The extrude half is the call proven in [centre-rectangle-extrude](../../verified/centre-rectangle-extrude.md); the dimension half is new.

## Signature
`SelectByID2` -> `InsertSketch` -> `CreateCenterRectangle` -> (`Select4` -> `AddDimension2` -> `SetSystemValue3`) x2 -> `GetConstrainedStatus` -> `FeatureExtrusion3`

## Parameters
| Name | Value used | Why |
|---|---|---|
| AddToDB | left off | so SolidWorks adds relations while drawing |
| AddDimension2 X, Y, Z | 10 mm outside the edge | text position only, not the size |
| SetSystemValue3 | confirmed size in meters | the dimension sets the size, not the drawn coordinates |
| FeatureExtrusion3 | see the verified card | only T1, D1 and Dir matter |

## Returns
`AddDimension2` returns the display dimension, or null. `SetSystemValue3` returns 0 on success. `GetConstrainedStatus` returns 3 when fully constrained.

## Example
Paste into the STEPS section of `_templates/step-program.cs`, add `case "block": BuildBlock(); break;`, and edit the constants. The harness turns the dimension popup off and restores it.

```csharp
    // ---------------------------------------------------------------- step: block
    // EDIT: names and confirmed values from dims.json (mm).
    const string BlockName = "PRE_Block", SketchName = "PRE_BlockSketch";
    const double LenX = 50.0, DepZ = 30.0, HgtY = 20.0, Tol = 0.01, VolTol = 1.0;

    static void BuildBlock()
    {
        var part = (IPartDoc)doc;
        if (part.FeatureByName(BlockName) != null) { notes.Add("block exists; measuring only"); CheckBlock(); return; }
        if (part.FeatureByName(SketchName) != null) { errors.Add("orphan sketch " + SketchName + "; not building"); return; }
        var existing = part.GetBodies2((int)swBodyType_e.swSolidBody, false) as object[];
        if (existing != null && existing.Length > 0) { errors.Add("expected an empty part"); return; }
        geometryChanged = true;
        if (CreateBlock()) CheckBlock();
    }

    static bool CreateBlock()
    {
        // 1. Sketch on the datum plane. AddToDB stays off so SolidWorks adds the sketch relations.
        doc.ClearSelection2(true);
        if (!doc.Extension.SelectByID2("Top Plane", "PLANE", 0, 0, 0, false, 0, null, 0)) { errors.Add("cannot select Top Plane"); return false; }
        doc.SketchManager.InsertSketch(true);
        var sk = doc.SketchManager.ActiveSketch as ISketch;
        if (sk == null) { errors.Add("sketch did not open"); return false; }
        var segs = doc.SketchManager.CreateCenterRectangle(0, 0, 0, LenX / 2000.0, DepZ / 2000.0, 0) as object[];
        if (segs == null) { errors.Add("CreateCenterRectangle returned null"); return false; }

        // 2. Two named dimensions, one per direction. Text position is in MODEL space.
        ISketchSegment alongX = PickEdge(segs, true), alongZ = PickEdge(segs, false);
        if (!Dimension(alongX, "Length", LenX, 0, 0, DepZ / 2000.0 + 0.01)) return false;
        if (!Dimension(alongZ, "Depth", DepZ, LenX / 2000.0 + 0.01, 0, 0)) return false;

        // 3. Gate: no extrude until the sketch is fully defined.
        int status = sk.GetConstrainedStatus();
        if (status != (int)swConstrainedStatus_e.swFullyConstrained) { errors.Add("sketch not fully defined, status " + status); return false; }

        // 4. Extrude the active sketch (this also exits it). Only T1, D1 and Dir matter for a plain boss.
        var feat = doc.FeatureManager.FeatureExtrusion3(true, false, false,
            (int)swEndConditions_e.swEndCondBlind, 0, HgtY / 1000.0, 0,
            false, false, false, false, 0, 0, false, false, false, false,
            true, true, true, (int)swStartConditions_e.swStartSketchPlane, 0.0, false) as IFeature;
        if (feat == null) { errors.Add("FeatureExtrusion3 returned null"); return false; }
        feat.Name = BlockName;
        var skFeat = feat.GetFirstSubFeature() as IFeature;
        if (skFeat == null) { errors.Add("no sketch under " + BlockName); return false; }
        skFeat.Name = SketchName;
        return true;
    }

    // Pick a rectangle edge by its geometry, never by its index in the returned array.
    static ISketchSegment PickEdge(object[] segs, bool alongSketchX)
    {
        foreach (object o in segs)
        {
            var s = o as ISketchSegment;
            if (s == null || s.ConstructionGeometry || s.GetType() != (int)swSketchSegments_e.swSketchLINE) continue;
            var line = (ISketchLine)s;
            var a = (ISketchPoint)line.GetStartPoint2();
            var b = (ISketchPoint)line.GetEndPoint2();
            if (Math.Abs(alongSketchX ? a.Y - b.Y : a.X - b.X) < 1e-7) return s;
        }
        return null;
    }

    static bool Dimension(ISketchSegment edge, string name, double mm, double tx, double ty, double tz)
    {
        doc.ClearSelection2(true);
        if (edge == null || !edge.Select4(false, null)) { errors.Add(name + ": edge not found or not selectable"); return false; }
        var dd = doc.AddDimension2(tx, ty, tz) as IDisplayDimension;
        if (dd == null) { errors.Add(name + ": AddDimension2 returned null"); return false; }
        var d = (IDimension)dd.GetDimension2(0);
        d.Name = name;
        int rc = d.SetSystemValue3(mm / 1000.0, (int)swSetValueInConfiguration_e.swSetValue_InThisConfiguration, null);
        if (rc != (int)swSetValueReturnStatus_e.swSetValue_Successful) { errors.Add(name + ": SetSystemValue3 status " + rc); return false; }
        doc.ClearSelection2(true);
        return true;
    }

    static void CheckBlock()
    {
        var bodies = ((IPartDoc)doc).GetBodies2((int)swBodyType_e.swSolidBody, false) as object[];
        if (bodies == null || bodies.Length != 1) { errors.Add("expected exactly 1 solid body"); return; }
        var b = (IBody2)bodies[0];
        Expect("xmin_mm", Extreme(b, -1, 0, 0, 0), -LenX / 2, Tol);
        Expect("xmax_mm", Extreme(b, 1, 0, 0, 0), LenX / 2, Tol);
        Expect("ymin_mm", Extreme(b, 0, -1, 0, 1), 0, Tol);
        Expect("ymax_mm", Extreme(b, 0, 1, 0, 1), HgtY, Tol);
        Expect("zmin_mm", Extreme(b, 0, 0, -1, 2), -DepZ / 2, Tol);
        Expect("zmax_mm", Extreme(b, 0, 0, 1, 2), DepZ / 2, Tol);
        Expect("volume_mm3", VolumeMm3(b), LenX * DepZ * HgtY, VolTol);
    }

    static void Expect(string key, double got, double want, double tol)
    {
        measurements[key] = got;
        if (Math.Abs(got - want) > tol)
            errors.Add(key + ": expected " + want.ToString(CultureInfo.InvariantCulture) + ", got " + got.ToString("0.####", CultureInfo.InvariantCulture));
    }
```

## Pitfalls
- Unknown until run: whether the rectangle's centre picks up a coincident relation to the origin. If not, the status check stops the step before the extrude and reports it. Fix by adding that relation, not by removing the check.
- Do not pick edges by array index; the order is not documented here.

## Verified
Compiled with zero errors as C# 5 against interop 29.5.1.1 (Mono `mcs -langversion:5`, not yet Framework `csc.exe`). Never run. First run: a blank work copy, then change `Length`, rebuild and measure again to prove the dimension drives the part.
