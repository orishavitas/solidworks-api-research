# 01_brief - pin down what to build

One job: collect the preliminary data a CAD engineer would ask for, and turn it into confirmed dimensions with datums and a decided model.

## Inputs
- Working (this run): Ori's request in chat; any drawing PDF or photo he points to
- Working (this run): the work-copy path he names (never the original)
- Reference (every run): `_shared/engineer-method.md`
- Reference (every run): `_templates/brief.md`, `_templates/dims.json`
- Reference (every run): the drawing-reading skill, if a drawing is given

Do NOT load: `kb/`, `_shared/method.json`, other jobs' outputs.

## Process
1. Size the job (Small, Part, Fit) from `_shared/engineer-method.md`.
2. Read everything already given, then ask once for what is missing: sketch, references, interfaces, sizes, process. At most five questions, each with a proposed answer. No work-copy path: stop.
3. Read each dimension as value + datum (which end, centre or surface) + tolerance + view + certainty.
4. Mark anything read from a photo or guessed as `Inferred`.
5. Decide the model (base feature, origin, driving dimensions, feature order) and fill in `brief.md`. Unanswered questions become written assumptions.
6. For a Small job, name the recipe card for each step here; 02_plan is skipped.

## Outputs
- `dims.json` -> `output/<job>/`
- `brief.md` (from `_templates/brief.md`) -> `output/<job>/`

## Check
Ori confirms every value, datum and assumption in `dims.json` and `brief.md`, or edits them. No datum, no build. The model decisions are filled in and no API call has been looked up yet.
