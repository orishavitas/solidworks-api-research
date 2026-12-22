# engineer-method.md - work like a CAD engineer, not an API search

Load in 01_brief and 02_plan. The API is the last thing decided, not the first.

Order of work: **understand -> collect references -> decide the model -> pick recipes -> build -> measure.** Do not open an API card, the interop DLL or an editor before the model is decided.

## 1. Size the job, then ask

| Size | Example | Ask |
|---|---|---|
| Small | one or two features, all plain | only what is missing: sizes, plane or face, position, work copy |
| Part | a new part, or several related features | every group below that is not already answered |
| Fit | must fit a device, another part or an assembly | every group, and the mating reference is required |

Do not run a Part interview for a Small job. "Rectangle, dimensions, extrude" is Small.

## 2. Preliminary data

| Group | What to ask for | If missing |
|---|---|---|
| Purpose | what it does, what it holds, where the load goes | ask |
| References | hand sketch or photo of one, drawing PDF, existing part or STEP, product page, sample photo with a ruler in it | ask for a sketch first: one rough sketch replaces many questions |
| Interfaces | what it mates with, hole patterns, clearances, which face is the datum | **stop** for a Fit job |
| Sizes | driving dimensions, each with a datum; tolerance where it matters | **stop**: no datum, no build |
| Process | sheet metal, CNC, moulded, extrusion, printed; material and thickness | assume, and say so |
| Change | which sizes are likely to change later | assume all overall sizes |
| Limits | what must not be touched; the work-copy path | **stop** without a work copy |

How to ask:
- Read what was already given first. Never ask for something that is in the request, the open model or an attached file.
- One message, at most five questions, the ones that change the model most first.
- Give each question a proposed answer, so "yes to all" is a valid reply.
- Say what a reference is for: "a photo of the back with a ruler, to place the camera opening".
- Anything not answered becomes a written assumption in `brief.md`, never a silent guess. The **stop** rows cannot be assumed.

## 3. Decide the model

Write these in `brief.md` (Small) or `plan.md` before any code:
1. **Base feature and why:** the profile that carries the most design information, on which plane.
2. **Origin and symmetry:** where the origin sits; use mid-planes when the part is symmetric.
3. **Driving dimensions:** the few named dimensions a person will edit later (`Length`, `Depth`, `Wall`).
4. **Feature order:** base, major features, holes, then fillets and chamfers last.
5. **References:** datum planes before model faces; faces only when re-found by plane parameters.
6. **Pass rule:** the measurement and tolerance that prove each step.

Sketches that drive the part are fully defined: relations plus named dimensions, checked with `ISketch.GetConstrainedStatus()`. Only imported or free-form outlines may stay undimensioned, and the report says so.

## 4. Pick recipes, then look things up

For each step name the recipe it uses:
1. A card in `kb/verified/` that does this task: use it as written, change only names and values.
2. No verified card: the closest card in `kb/_index.md`, marked **unproven** in the plan.
3. No card: write `lookup: <Interface.Method>` in the plan. Name the one method first, then check that one signature.

Never list methods by a partial name ("everything with Extrusion or Sketch") to find out what to do. That means the plan is missing: go back to section 3.

A new call goes through once in a small step, gets measured, and is promoted in 05_promote so it is never looked up again.
