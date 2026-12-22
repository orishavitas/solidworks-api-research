# Architecture Memory

## SwClaudeReview Local Build Decisions — 2026-05-05

- `solidworks-plugin/SwClaudeReview/` is a .NET Framework 4.7.2 C# class library COM add-in for SOLIDWORKS.
- The original plan requested NuGet packages `SolidWorks.Interop.*` version `30.4.0`, but nuget.org returned `NU1102`; the nearest public version was `30.5.1`.
- The workstation has SOLIDWORKS `29.5.1.0001` installed, with interop assemblies version `29.5.1.1` under `C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\api\redist`.
- The project now references those installed interop DLLs directly, with `<EmbedInteropTypes>false</EmbedInteropTypes>` and copy-local enabled so RegAsm can resolve dependencies from `bin\Release`.
- The workstation did not have the .NET Framework 4.7.2 targeting pack installed globally. The project uses `Microsoft.NETFramework.ReferenceAssemblies.net472` `1.0.3` as a build-only package and sets `TargetFrameworkRootPath` early so classic MSBuild can find those reference assemblies.
- In the installed `29.5.1.1` interop, `CreateTaskpaneView2` is exposed on `ISldWorks`, not `ICommandManager`. Keep `_swApp.CreateTaskpaneView2("", "Claude Review")` for this local build.
- RegAsm registration needs Administrator. Use `scripts/Register-Admin.ps1`, which runs `Register.bat`, then `Register.ps1`, and writes `scripts/register-admin.log`.
- Typed SOLIDWORKS automation verified `LoadAddIn=0; UnloadAddIn=0`, where `swLoadAddinError_e.swSuccess` is `0`.
