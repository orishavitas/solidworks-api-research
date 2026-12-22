# 01_brief - pin down what to build

One job: turn Ori's request (and any drawing or photo) into confirmed dimensions with datums.

## Inputs
- Working (this run): Ori's request in chat; any drawing PDF or photo he points to
- Working (this run): the work-copy path he names (never the original)
- Reference (every run): `_templates/dims.json`
- Reference (every run): the drawing-reading skill, if a drawing is given

Do NOT load: `kb/`, `_shared/method.json`, other jobs' outputs.

## Process
1. If no work-copy path is given, stop and ask for one.
2. Read each dimension as value + datum (which end, centre or surface) + tolerance + view + certainty.
3. Mark anything read from a photo or guessed as `Inferred`.
4. Write the change in one paragraph: what changes, what must not change.

## Outputs
- `dims.json` -> `output/<job>/`
- `brief.md` (work-copy path, change, out-of-scope, pass rule if one step) -> `output/<job>/`

## Check
Ori reads `dims.json` and confirms every value and datum, or edits the file. No datum, no build.
