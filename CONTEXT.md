# SolidWorks job pipeline - one screen

A job turns a plain-language change (plus a drawing or photo, if any) into measured, error-free SolidWorks features on a work copy. Each job gets a slug; every stage writes to `stages/NN_*/output/<job>/`.

| Stage | One job | Writes | Check |
|---|---|---|---|
| 01_brief | pin down what to build | `dims.json`, `brief.md` | Ori confirms every value and datum |
| 02_plan | split the job into measurable steps | `plan.md` | every step has a numeric pass rule |
| 03_build | write, compile, run and measure one step at a time | step `.cs`, `*.result.json`, `check.md` | the program's own measurement passes; zero rebuild errors |
| 04_review | show the result | screenshots, `summary.md` | Ori approves |
| 05_promote | feed what worked back into `kb/` | verified cards, `_shared/rules.md` pitfalls | `links.py` passes, `_index.md` regenerated |

Skip 02 for a single-feature edit (one step, pass rule stated in the brief). This breaks the "every stage runs" default on purpose: planning a one-step job costs more than it saves.

Factory (every run): `_shared/rules.md`, `_shared/sw-environment.md`, `kb/`. Product (this run): `stages/*/output/<job>/`.
