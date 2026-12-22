# docs - held add-in reference files

One job: hold the add-in's drawing sheet formats and standards until the add-in moves.

`plugin ref docs/` stays here because `solidworks-plugin/SwClaudeReview/src/SpecSheetService.cs` looks for `docs\plugin ref docs\spec sheet 02.26.slddrt` by walking up from the add-in DLL. Move it to `solidworks-plugin/docs/` only together with that code change, a rebuild and the smoke tests.
