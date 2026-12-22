# SOLIDWORKS ECO Material Workflow Design

## Intent

Extend the in-process `SwClaudeReview` SOLIDWORKS add-in into a local-first ECO material workflow. It must use drawing/BOM text and a supplier-managed material registry to propose and, only after review, apply materials to every relevant part configuration in an assembly. It must then create an auditable, normalized ECO import dataset for the existing calculator and future customs/HTML reporting.

## Goals

- Inventory all assembly instances, including nested subassemblies, and retain instance quantity plus referenced configuration.
- Match drawing/BOM content to components using part number first, then safe fallback identifiers.
- Load supplier-certified material, finish, recycled-content, and recyclability claims from a local material registry.
- Let users approve, edit, or skip every unresolved or uncertain material assignment before any CAD write.
- Assign SOLIDWORKS material by exact configured material-database name and referenced configuration.
- Produce a local, versioned ECO import table with one leaf BOM line per component/configuration grouping.
- Calculate CAD-led mass totals and expose measured mass as an optional audit input.
- Detect incomplete claims, quantity/mass inconsistencies, and out-of-tolerance mass reconciliation before export.

## Non-goals for the first release

- Do not write to the original Google Drive workbook or use Google Sheets/OAuth.
- Do not certify a material from free text alone, infer a supplier certificate, or determine legal EU customs classification.
- Do not automatically replace CAD mass with measured mass or automatically correct a discrepancy.
- Do not save changed SOLIDWORKS documents automatically.
- Do not claim physical mass or compliance qualification from CAD calculations.

## Product boundary and mass policy

The ECO record covers the product from A to Z: CAD parts, purchased hardware, coatings/finishes, adhesives, packaging, and manual non-CAD lines. CAD is the initial source of mass.

Every line records `mass_each_g`, `quantity`, and `mass_line_g = mass_each_g * quantity`. It may also contain `measured_mass_g`, `variance_g`, and `variance_pct`; measured values are audit evidence only in this release. A configurable tolerance flags discrepancies for review and never adjusts a result by itself.

The ECO aggregate uses `mass_line_g` as its denominator. Recycled and recyclable contributions use percentages:

- `recycled_min_g = mass_line_g * recycled_min_pct / 100`
- `recycled_max_g = mass_line_g * recycled_max_pct / 100`
- `recyclable_g = mass_line_g * recyclability_pct / 100`

Blank claims remain unknown. They are not converted to zero.

## Material registry

The add-in reads a plugin-controlled local registry seeded from the downloaded ECO workbook's Material library. The source workbook is reference-only and remains unmodified.

The registry has stable material and claim IDs and stores:

- supplier, material name, material form, finish, finish supplier
- exact SOLIDWORKS database and material-name mapping
- recycled minimum/maximum percentage and recyclability percentage
- certificate/standard ID, evidence file or URI, applicability, expiry, and validation status
- notes and lifecycle status

All seeded rows start `Unverified` unless an evidence record proves the claim. The task pane has an explicit refresh action; registry parsing is cached by source-file fingerprint for normal batch performance.

## SOLIDWORKS integration

The existing C# .NET Framework 4.7.2 COM add-in remains the production integration. A macro may be added only as a read-only API diagnostic and acceptance-test bridge.

The inventory uses the active configuration root component and recursive child traversal to preserve occurrence paths. It groups write work by saved part path plus referenced configuration but never loses instance quantity. Component state distinguishes resolved, lightweight, suppressed, virtual, missing, and unloaded entries. Lightweight components must not be treated as suppressed merely because `IsSuppressed()` reports true.

The fast preview does not silently open all parts or drawings. It uses available/cached data and marks unloaded requirements. After the user selects rows, the apply phase resolves only selected part/configuration keys, snapshots prior material and custom-property values, applies the exact mapping, verifies returned material name and database, then rebuilds once per changed document. Saving is a separate explicit user action.

## UX

The primary task-pane action is `Import Drawing & Build ECO Record`. Its stages are:

1. choose drawing/BOM text and registry;
2. inventory and match;
3. review a table with component/configuration, source evidence, proposed material/finish, claim status, quantity, and mass;
4. approve/edit/skip rows;
5. run dry-run checks;
6. apply selected CAD materials only when requested;
7. export the ECO import dataset and verification report.

Current single-material and batch-material commands stay available as secondary actions.

## ECO export contract

The add-in writes a versioned, local import artifact rather than modifying the original workbook. It contains:

- run/product metadata: SKU, revision, root CAD path, configuration, timestamp, mass basis, overall mass status;
- leaf BOM lines: stable line ID, occurrence path, part path, part number, configuration, quantity, per-unit and extended mass, CAD material, registry material, finish, claim IDs, source and resolution status;
- claim/evidence records: supplier, certified material/form, recycled range, recyclability percentage, certificate ID, evidence location, expiry, applicability, and validation state;
- calculation/check records: totals, coverage, reconciliation, tolerance, and unresolved warnings.

The local ECO calculator integration will consume this normalized source through a dedicated import table in a controlled local workbook copy. Formula-bearing legacy calculator sheets remain untouched.

## Verification and review

The add-in must verify every selected material assignment round trip and report individual failure without hiding partial results. It runs numerical checks for positive finite quantity/mass, line mass arithmetic, total weight share, bounded percentage claims, claim coverage, and independent assembly-versus-line-mass reconciliation. It reports exclusions and their reasons.

For each changed material, record baseline/post-change mass and flag implausible deltas. Use assembly-context mass when possible and record units, configuration, component state, and mass source. The user reviews warnings and decides any correction.

## Agent responsibilities

For the initial build, use existing implementation and independent-review agents. Do not add a permanent agent role before the first validated product run. If this repeats successfully, add a narrow `SOLIDWORKS ECO workflow executor` role that produces task-packet evidence, with an independent verifier that validates exports and acceptance evidence. Neither may invent material claims, approve customs/compliance, or claim physical qualification.

## Acceptance criteria

- A representative nested assembly produces a complete occurrence inventory with separate configuration and state statuses.
- A user can seed/refresh the registry without modifying the source workbook.
- A material assignment only occurs after an explicit row approval and verifies exact database/name afterward.
- An ECO export preserves per-unit mass, quantity, extended mass, claim provenance, and unknown values.
- Numerical checks expose—not conceal—missing claims, excluded components, invalid percentages, and reconciliation variance.
- The original Drive workbook is never written.
