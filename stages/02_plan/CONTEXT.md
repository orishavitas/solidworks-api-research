# 02_plan - split the job into measurable steps

One job: order the build into steps, each with a numeric pass rule.

## Inputs
- Working (this run): `../01_brief/output/<job>/brief.md`, `../01_brief/output/<job>/dims.json`
- Reference (every run): `_shared/rules.md` (Build loop section)
- Reference (every run): `_shared/engineer-method.md` (sections 3 and 4)
- Reference (every run): `kb/_index.md` (to name the cards each step needs)

Do NOT load: full KB cards, `_archive/`, C# templates.

## Process
1. If either input is missing, stop and say which.
2. One step per feature or tight feature group. Name steps by design area (`shell`, `camera`, `openings`).
3. For each step: features, the recipe card it uses (`verified`, `unproven`, or `lookup: <Interface.Method>`), the measurement that proves it (value and tolerance), and what it must not disturb.
4. Put fillets that depend on edited sketches last.
5. Put each unproven or lookup step early and on its own, so a wrong call fails small.

## Outputs
- `plan.md` -> `output/<job>/`

## Check
Every step has a recipe entry and a measurement with a number and tolerance. A step without both is split or rewritten.
