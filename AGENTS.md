# solidworks-api-research - drive SolidWorks 2021 from Claude by code

Claude Code on Ori's PC drives a running SolidWorks 2021 through the COM API with small compiled C# programs, checked by measurement. This repo holds the job pipeline, the API knowledge base it reads, and the SwClaudeReview add-in.

## Where things live

| Folder | What it holds |
|---|---|
| `stages/` | the SolidWorks job pipeline, in execution order |
| `kb/` | API knowledge base (shelf); route through `kb/CONTEXT.md` |
| `_shared/` | factory: `rules.md` (always load), `method.json`, `sw-environment.md` |
| `_templates/` | starters: step program, clash check, cards, `dims.json` |
| `_tools/` | `build.ps1`, `compile-check.ps1`, `links.py`, `kb_index.py`, `add_frontmatter.py` |
| `solidworks-plugin/` | SwClaudeReview add-in (own `CONTEXT.md`) |
| `docs/plugin ref docs/` | add-in sheet formats; held in place, see `docs/CONTEXT.md` |
| `_meta/` | todo, migration map |
| `_archive/` | finished v1 pipeline, old snapshot, history. Do not load |

## Route by what just happened

| If | Go to | Then stop at |
|---|---|---|
| starting a SolidWorks job | [01_brief](stages/01_brief/CONTEXT.md) | Ori confirms dimensions |
| a stage's check passed | next numbered stage | that stage's check |
| one-feature edit, dims confirmed | [03_build](stages/03_build/CONTEXT.md) (skip 02) | step check |
| looking up an API call | [kb/CONTEXT.md](kb/CONTEXT.md) | the one card section you need |
| working on the add-in | [solidworks-plugin/CONTEXT.md](solidworks-plugin/CONTEXT.md) | its smoke tests |
| asked for status | scan `stages/*/output/*/check.md` | report what exists |
| maintaining the KB | [05_promote](stages/05_promote/CONTEXT.md) | `links.py` passes |

## Always

Load `_shared/rules.md` before any SolidWorks step. Nothing moves to the next stage until the last one's check passes.
