# sw-environment.md - the target machine (load when compiling or connecting)

| Item | Value |
|---|---|
| SolidWorks | 2021 SP5.1, interop 29.5.1.1. Source: `_archive/addin-swclaudereview/PLAN.md:74` (`29.5.1.0001`). Confirm with `swApp.RevisionNumber()` (expect `29.5...`) |
| Interop DLLs | `C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\api\redist\` : `SolidWorks.Interop.sldworks.dll`, `.swconst.dll`, `.swpublished.dll` (add-ins) |
| Default compiler | `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` (C# 5 only) |
| Alternative | Roslyn `csc.exe` / MSBuild (VS or Build Tools) |
| Runtime target | .NET Framework 4.x (`net472`/`net48`). Never .NET 5+ |

## Compile

Normal use:

    powershell -ExecutionPolicy Bypass -File _tools\build.ps1 stages\03_build\output\<job>\<step>.cs

This writes `output\<job>\bin\<step>.exe`. To add the clash check, copy `_templates\clash-check.cs` next to the step and pass both: `<step>.cs,clash-check.cs`.

The equivalent command (PowerShell, from the repo root; `bin` must exist):

    $r = "C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\api\redist"
    & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /platform:x64 /target:exe `
      /out:stages\03_build\output\<job>\bin\<step>.exe `
      "/r:$r\SolidWorks.Interop.sldworks.dll" "/r:$r\SolidWorks.Interop.swconst.dll" `
      stages\03_build\output\<job>\<step>.cs

The two DLLs must sit next to the exe (or be in the GAC); `build.ps1` copies them.

## Run

    stages\03_build\output\<job>\bin\<step>.exe "C:\full\path\work\Part.SLDPRT" measure
    stages\03_build\output\<job>\bin\<step>.exe "C:\full\path\work\Part.SLDPRT" <stepName> SAVE

Result: `stages\03_build\output\<job>\<step>.result.json`. Exit code 0 ok, 1 step failed, 2 aborted before work, 3 bad usage.

## How attach works

SolidWorks registers its running instance in Windows' Running Object Table. `Marshal.GetActiveObject("SldWorks.Application")` returns it; the program runs out of process and changes show live in the user's window.

- Fails if SolidWorks is not running: stop, ask the user to open it.
- Run PowerShell at the same elevation as SolidWorks (both normal or both administrator), or attach can fail.
- With two SolidWorks instances open, which one is returned is not controlled: keep one.

## To confirm on this PC

- [ ] `RevisionNumber()` starts with `29.5`
- [ ] Interop DLLs exist at the redist path
- [ ] Framework64 `csc.exe` exists
- [ ] Windows version
- [ ] Roslyn/MSBuild present? (optional)
- [ ] a built harness run as `<exe> <workCopy> measure` attaches, passes the guard, writes JSON and PNG
- [ ] Extents and volume of a known test block match
- [ ] Clash check gives the expected volume for a known overlap and 0 for separate bodies
- [ ] Guard aborts when given a wrong path
