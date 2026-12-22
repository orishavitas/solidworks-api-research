# rules.md - Layer A core rules (always loaded)

Job: keep every SolidWorks step safe, measured and reported honestly. Target: SolidWorks 2021 SP5.1 (interop 29.5.1.1), C# over COM, driving the user's running session. Details: `_shared/method.json`, `_shared/sw-environment.md`.

## Hard rules

1. **Attach only.** `Marshal.GetActiveObject("SldWorks.Application")`. If that fails, stop and tell the user. Never launch or close SolidWorks (no `Activator.CreateInstance`, `ExitApp`).
2. **Never close a user's document** (`CloseDoc`, `CloseAllDocuments`, `QuitDoc`). It discards unsaved work.
3. **Guard by FULL path before every step.** Activate, then compare `GetPathName()` with the expected full path (case-insensitive, exact). A file-name or ends-with match is not enough: work copies share names.
4. **Work on copies.** Never write to an original. Confirm the target is a work copy before the first step.
5. **Change only what was asked.** No tidy-ups, renames or fixes on the side. Report them instead.
6. **Save only at zero rebuild errors** and only after the step's measurement passed.
7. **Report what was not verified.** "Compiled", "ran", "measured" and "seen by the user" are different claims.
8. Removing a feature that this job created, in a work copy, is part of the build loop. Deleting anything else needs the user's OK.
9. One program drives SolidWorks at a time.

## Build loop (every feature)

1. **Guard:** right file (full path), no open sketch.
2. **Sketch** geometry from dimensions, each with a datum (end or centre, which surface). Show the reading first; no datum, no build. Driving sketches get relations and named dimensions, and `GetConstrainedStatus()` must read fully constrained before the feature is made.
3. **Create** the feature, scoped to one body when needed. Name it `<PREFIX>_<What>` (one prefix per file).
4. **Measure** the result against the intended value (0.01-0.02 mm).
5. **If wrong,** delete the feature, try the other direction or order, measure again. Do not patch.
6. **Rebuild** and read the error code of every feature.
7. **Save** only at zero errors.
8. **Clash check and screenshot** for human review after each visible change.

Program shape: one small program per job, `<step>.exe <expectedFullPath> <stepName> [SAVE]`, so any step reruns alone. Start from `_templates/step-program.cs`; build with `_tools/build.ps1`. The program, not the model, decides pass/fail: read `<step>.result.json`.

## Measurement

| Trust | For |
|---|---|
| `Body2.GetExtremePoint(dx,dy,dz)` | exact extents |
| `Edge.GetCurveParams3` start/end | edge endpoints |
| `Surface.PlaneParams` / `CylinderParams` | planes, cylinders |
| `Curve.CircleParams` | circles |
| `Face2.GetArea` | areas |
| `Body2.GetMassProperties` | volume added or removed |

**Do not trust** for measuring: `Body2.GetBodyBox`, `Face2.GetBox` on curved faces, `PartDoc.GetPartBox`. They are loose. Do not pick faces by box either; select by exact plane parameters.

## Clash check

Copy both bodies (`Body2.Copy`), intersect the copies (`Operations2`, `SWBODYINTERSECT`), sum the volumes. Pass = 0 mm3. In assemblies, first move each copy by its component's `Transform2`. A failed Boolean is **not** a pass: report it. Code: `_templates/clash-check.cs`.

## SolidWorks 2021 facts

- All API lengths are **meters** (mm / 1000); angles are radians; volumes m3.
- **Cast** every COM return explicitly: `(IModelDoc2)swApp.ActiveDoc`.
- **Null-check** `ActiveDoc`, `GetModelDoc2()` (null when lightweight or suppressed), `GetBodies2`, selections and created features. A failed feature call usually returns null, not an exception.
- Component placement is the property `Transform2`. There is no `GetTransform2()`.
- Use the highest method version that **exists in 29.5** (e.g. `FeatureCut4`, `OpenDoc6`, `ActivateDoc3`). Check the parameter count against the DLL; newer online help may show methods 2021 lacks.
- Reference interops normally (`/r:`), never embedded (`/link:`).
- Selection marks tell a feature call what each selection is for. In the calls used here: **1** = loft section sketches, selected in order; **2** = bodies to combine; **8** = target body for feature scope. Preselect before creating the feature; setting scope afterwards does not stick. Marks are per method: look up others.
- Feature objects, faces and edges go stale after a feature change. Look them up again.

## Compiler facts

- Framework `csc.exe` (v4.0.30319) accepts **C# 5 only**: no `$""`, `?.`, `nameof`, `=>` members, `out var`, auto-property initializers. Lambdas are fine.
- Alternative: MSBuild/Roslyn targeting `net472` or `net48`.
- **Never .NET 5+** (including `net6.0-windows`): `Marshal.GetActiveObject` is missing.
- Build `/platform:x64`.

## Pitfalls

| Symptom | Fix |
|---|---|
| Script / late-bound code cannot call the API | Compiled C# with interop DLLs |
| `SetCoords` fails on constrained sketch points | Delete and redraw |
| Feature scope set after creation does not stick | Preselect the body with mark 8 |
| Exception leaves a sketch open; later steps fail | Close open sketches at start and in a crash handler |
| `RPC_E_DISCONNECTED` on a face | Face went stale after a feature; look it up again |
| Fillet error 13 after editing an earlier sketch | Delete the fillet, recreate it at the end of the tree |
| Find-by-box picks the wrong face | Select by exact plane parameters |
| Leftover sketch named like a new one | Delete orphan sketches (no children) created by this job |
| User switches windows while a step runs | Activate and guard by path before every step |
| Old export recipes close documents by title, including ones the user had open | Track what your program opened; otherwise never close |
| Geometry lands in the wrong place | Sketch coordinates are **sketch space**, not world: transform each model point with `Sketch.ModelToSketchTransform` |
| `AddDimension2` hangs on a value dialog | Turn `swInputDimValOnCreate` off, restore it afterwards |
| Extrusion goes the wrong way | In `FeatureExtrusion3`, `Dir` reverses it. `Flip` only flips the side a cut removes (2026-12-22) |
| Connect helper silently starts a second SolidWorks | Do not use connect fallbacks that create an instance |

## API lookup order

Only after the model is decided and the step has a recipe entry (`_shared/engineer-method.md`). Look up one named method at a time; never list methods by partial name to find an approach.

1. A verified card for the task (`kb/verified/`). If it covers the step, stop here.
2. `kb/_index.md` to find the right card.
3. Only the needed section of that KB card. Unverified cards may not compile: check signatures.
4. Interop DLL (ground truth for names and parameters) or official API help.
5. Record the finding in `kb/` so the next job does not repeat the search.

## Report format

State: file (full path), step, what changed, measured vs intended, rebuild errors, clash result, saved yes/no, screenshot path, and **not verified**.
