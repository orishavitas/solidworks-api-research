# 04_review - show the result

One job: give Ori a screenshot and a short summary of what changed.

## Inputs
- Working (this run): `../03_build/output/<job>/check.md`, `../03_build/output/<job>/*.result.json`
- Working (this run): screenshots written by the step programs

Do NOT load: C# sources, KB cards.

## Process
1. If any step's `check.md` is not `pass`, stop and list it.
2. Write `summary.md`: steps, measured values against targets, files saved, anything not verified.

## Outputs
- `summary.md` -> `output/<job>/`

## Check
Ori looks at the screenshots and the summary, then approves or writes corrections into `summary.md`. Corrections send the job back to 01 or 03.
