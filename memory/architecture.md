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

## SwClaudeReview AI Usage and Local Model Decisions - 2026-05-07

- Claude usage is not yet measured exactly in the plugin. `ClaudeClient` serializes the Anthropic request JSON, estimates tokens as `ceil(serializedPayload.Length / 4.0) + max_tokens`, waits on a `ClaudeTrafficGovernor(10000)`, then records the estimate after the HTTP call.
- Output caps are 2048 tokens for Review, QC Checklist, Connection Analysis, Selection Review, and Ask Claude; Full Report uses 3072 tokens and may include a base64 screenshot, which makes the local estimate very large.
- Add actual usage logging before optimizing. Anthropic responses should be parsed for `usage.input_tokens`, `usage.output_tokens`, `usage.cache_creation_input_tokens`, and `usage.cache_read_input_tokens`; write one JSONL row per call under `SwClaudeReviewExports\<model>\ai_usage.jsonl`.
- Prompt caching can help repeated questions against the same open model, but only if stable prefix blocks are separated from volatile user questions, recent Claude output, screenshots, and timestamps. Verify cache behavior from usage fields rather than assuming it worked.
- Local Gemma 4 should be added through a provider abstraction, not by replacing Claude-specific code inline. Baseline local target for the 32 GB RAM / 8 GB VRAM laptop is Gemma 4 E4B IT via llama.cpp/Ollama-compatible local endpoint; keep Claude as fallback for full reports and critical mechanical review.
