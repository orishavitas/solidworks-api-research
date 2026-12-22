# KB card schema

Templates: `_templates/card.md`, `_templates/verified-card.md`. `_tools/add_frontmatter.py` adds frontmatter to cards that have none.

## Frontmatter

| Field | Allowed values | Notes |
|---|---|---|
| title | string | first H1 |
| type | api-card, recipe, workflow, pattern, guide | by folder |
| layer | B | A is `_shared/rules.md` |
| interface | interface name | api-reference cards only |
| tasks | list of 2-5 kebab-case slugs | used for routing |
| confidence | high, medium, low, unknown | source-based, not proof |
| sw_checked | none, or interop version (e.g. 29.5.1.1) | signatures checked against the DLL |
| verified_sw2021 | true, false | true only after a measured run in SolidWorks 2021 |
| status | stub, unverified, verified | |
| compiles_csharp5 | true, false, unknown | from `compile-report.md` |

Verified cards add: `sw_version`, `date` (YYYY-MM-DD), `job`, `measured_result`, `code_path`.

Rules: `status: verified` requires `verified_sw2021: true` and a filled Verified section. A compile pass alone does not set either.

## Required section headings

`## Signature`, `## Parameters`, `## Returns`, `## Example`, `## Pitfalls`, `## Verified`

Existing cards are migrated gradually: frontmatter now, headings when a card is next used or verified.
