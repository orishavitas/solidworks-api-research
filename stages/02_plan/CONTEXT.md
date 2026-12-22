# 02_plan - split the job into measurable steps

One job: order the build into steps, each with a numeric pass rule.

## Inputs
- Working (this run): `../01_brief/output/<job>/brief.md`, `../01_brief/output/<job>/dims.json`
- Reference (every run): `_shared/rules.md` (Build loop section)
- Reference (every run): `kb/_index.md` (to name the cards each step needs)

Do NOT load: full KB cards, `_archive/`, C# templates.

## Process
1. If either input is missing, stop and say which.
2. One step per feature or tight feature group. Name steps by design area (`shell`, `camera`, `openings`).
3. For each step: features, the KB card(s) it needs, the measurement that proves it (value and tolerance), and what it must not disturb.
4. Put fillets that depend on edited sketches last.

## Outputs
- `plan.md` -> `output/<job>/`

## Check
Every step has a measurement with a number and tolerance. A step without one is split or rewritten.
