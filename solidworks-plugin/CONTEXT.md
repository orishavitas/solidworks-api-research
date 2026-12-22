# solidworks-plugin - SwClaudeReview add-in

One job: the in-SolidWorks task pane that reviews models with Claude or a local Ollama model, exports datasets, builds spec sheets and assigns materials.

## Inputs
- Reference: `PLAN.md` (design), `TASKS.md` (work log), `docs/` (specs, setup notes)
- Reference: `../_shared/sw-environment.md` (SolidWorks version, interop path)
- Held asset: `../docs/plugin ref docs/spec sheet 02.26.slddrt`, hard-coded in `SwClaudeReview/src/SpecSheetService.cs` and the test project

Do NOT load: `bin/`, `obj/` (untracked build output), `../_archive/phase-1-plugin-snapshot/`.

## Process
1. Build Release in Visual Studio or MSBuild (.NET Framework 4.7.2, interop 29.5 from the redist folder).
2. Close SolidWorks before rebuilding: it locks `bin\Release\SwClaudeReview.dll`.
3. Register with `SwClaudeReview/scripts/Register-Admin.ps1` (admin) when the DLL path changes.

## Check
`SwClaudeReview.Tests` passes all smoke tests (25 as of 2026-11-02), then a live check in SolidWorks for the feature changed.

## Held move
ICM target name is `addin/`. Renaming changes the registered DLL path and the sheet-format lookup, so it waits until Ori can rebuild, re-register and run the tests in one sitting.
