# solidworks-api-research - drive SolidWorks 2021 from Claude by code

Claude Code on Ori's PC drives a running SolidWorks 2021 through the COM API with small compiled C# programs, checked by measurement. This repo holds the job pipeline and the API knowledge base it reads.

## Where things live

| Folder | What it holds |
|---|---|
| `stages/` | the SolidWorks job pipeline, in execution order |
| `kb/` | API knowledge base (shelf); route through `kb/CONTEXT.md` |
| `_shared/` | factory: `rules.md` (always load), `method.json`, `sw-environment.md` |
| `_templates/` | starters: step program, clash check, cards, `dims.json` |
| `_tools/` | `build.ps1`, `compile-check.ps1`, `links.py`, `kb_index.py`, `add_frontmatter.py` |
| `_meta/` | todo, migration map |
| `_archive/` | retired: v1 pipeline, SwClaudeReview add-in (code kept as evidence), history. Do not load unless a contract points there |

## Route by what just happened

| If | Go to | Then stop at |
|---|---|---|
| starting a SolidWorks job | [01_brief](stages/01_brief/CONTEXT.md) | Ori confirms dimensions |
| a stage's check passed | next numbered stage | that stage's check |
| one-feature edit, dims confirmed | [03_build](stages/03_build/CONTEXT.md) (skip 02) | step check |
| looking up an API call | [kb/CONTEXT.md](kb/CONTEXT.md) | the one card section you need |
| asked for status | scan `stages/*/output/*/check.md` | report what exists |
| maintaining the KB | [05_promote](stages/05_promote/CONTEXT.md) | `links.py` passes |

## Always

Load `_shared/rules.md` before any SolidWorks step. Nothing moves to the next stage until the last one's check passes.
