# 03_build - write, compile, run and measure one step

One job: make one step's features in the running SolidWorks and prove them by measurement.

## Inputs
- Working (this run): `../02_plan/output/<job>/plan.md` (or the pass rule in `../01_brief/output/<job>/brief.md`)
- Working (this run): `../01_brief/output/<job>/dims.json`
- Reference (every run): `_shared/rules.md`
- Reference (every run): `_shared/sw-environment.md`
- Reference (every run): `_templates/step-program.cs`
- Reference (by task): the card sections the plan names, via `kb/CONTEXT.md`

Do NOT load: whole KB folders, `_shared/method.json` (rules.md summarises it), `_archive/`, other steps' programs unless rerunning them.

## Process
1. Confirm SolidWorks is running with the work copy open. Never start or close SolidWorks.
2. Read the recipe named for this step. No recipe named: go back to 02 (or 01 for a Small job); do not search the API from here.
3. Copy `_templates/step-program.cs` to `output/<job>/<step>.cs`; fill `RunStep` for this step only.
4. Run `powershell -File _tools/build.ps1 stages/03_build/output/<job>/<step>.cs`.
5. Run `stages/03_build/output/<job>/bin/<step>.exe "<work copy full path>" <step> SAVE`; read `<step>.result.json`. The program saves only when its measurement passes and every feature error code is zero, so one run is enough.
6. If the measurement fails, delete the feature this run created and try the other direction or order. Two failures on the same step: stop and report.
7. Rerun a step only if it skips features that already exist. Otherwise a rerun duplicates geometry.

## Outputs
- `<step>.cs`, `<step>.result.json` -> `output/<job>/`
- `check.md` -> `output/<job>/` (first line `pass` or `fail: <why>`)

## Check
The program's result JSON: `ok: true`, measurement inside tolerance, zero feature errors, saved. Written to `check.md` by the agent from the JSON, not judged by eye.
