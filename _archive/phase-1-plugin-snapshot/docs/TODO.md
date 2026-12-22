# TODO — SOLIDWORKS API Research

## Completed Maintenance

- [x] **Consolidate AI-agent reference** — Rebuilt `solidworks-api-research.md` on 2026-05-05 from all 72 files in `phase-4-integration/outputs/knowledge-base/`, preserving source method names/signatures/code snippets and flagging version notes, method variants, and missing task-pane/bounding-box/tolerance coverage.

---

Status key: `[ ]` open · `[~]` in progress · `[x]` done

---

## Active Implementation

- [~] **SwClaudeReview Phase 1 scaffold + task pane** — File scaffold, Release build, RegAsm registration, SOLIDWORKS add-in registry entry, and typed SOLIDWORKS load/unload verification are complete. The project now builds against the installed SOLIDWORKS `29.5.1.1` interop DLLs because NuGet does not provide the originally requested `30.4.0` packages. Remaining Phase 1 gate item: visually confirm in SOLIDWORKS that the `Claude Review` task pane renders the `Review Active Model` button and output box; SOLIDWORKS was left running with `LoadAddIn=0` for inspection.

---

## High Priority — Blocks Production Use

- [ ] **ISelectionMgr** — Selection management interface. Essential for add-ins that respond to user selections. `AddSelectionListItem`, `GetSelectedObject6`, `DeSelect` — currently completely undocumented.

- [ ] **ISwDMApplication / ISwDMDocument full reference** — Document Manager API cookbook exists (`cookbook/document-management/document-manager-metadata.md`) but no API reference class document. Important for batch metadata tools that don't require SOLIDWORKS license.

- [ ] **Validate MEDIUM-confidence method signatures** — IModelDocExtension, IFeatureManager have ~70% verified signatures. Before production use, compare against official SOLIDWORKS API Help. Create a validation checklist per class.

---

## Medium Priority — Common Use Cases

- [ ] **IConfiguration advanced operations** — `IConfiguration.GetChildren()` for derived configs, `swConfigOption_e` full enum, configuration-specific property access patterns. Current doc covers basics only.

- [ ] **DAssemblyDocEvents** — Assembly-level events (ComponentStateChangeNotify, AddItemNotify). Currently only DPartDocEvents and ISldWorksEvents are documented.

- [ ] **IView / IViewport** — Drawing view interface. `IDrawingDoc` documents how to create views, but IView itself (scale, orientation, out-of-date status, projected view parent) has no dedicated reference.

- [ ] **IAnnotation / IDimension** — Dimension and annotation access. Referenced from cookbook but no API reference document.

- [ ] **ISketch constraint manipulation** — `SketchAddConstraints` in ISketchManager is listed but not fully documented. Adding coincident, parallel, perpendicular, horizontal relations programmatically.

- [ ] **Sketch dimension modification** — Reading and writing dimension values in existing sketches. Highly requested community use case (listed in meta/gaps-and-next-steps.md).

---

## Low Priority — Specialized / Niche

- [ ] **PDM Professional API full reference** — `IEdmVault5`, `IEdmFile5`, `IEdmFolder5`. Cookbook recipe exists (`data-management/pdm-workflow-automation.md`) but no class-level reference. Separate API from SOLIDWORKS API proper.

- [ ] **Sheet metal feature APIs** — `IBendTableAnnotation`, `IFlatPatternFeatureData`. Specialized use case; requires sheet metal add-in.

- [ ] **IBody2 advanced operations** — Trim, offset, combine, Boolean operations. Geometry interfaces doc covers basic access; manipulation operations not documented.

- [ ] **Surface body APIs** — Surface modeling interfaces. Separate from solid body manipulation.

- [ ] **FEA integration** — Export to ANSYS, Nastran formats via API. Niche but requested.

- [ ] **Multi-session management expansion** — `multi-session-management.md` workflow guide exists but PDM+batch automation coordination could be deeper.

---

## Maintenance

- [ ] **Re-verify IFeatureManager FeatureExtrusion3 parameter order** — Parameter 16 (startCondition) and param 17 (endCondition) order is inferred from community examples, not official docs. Confirm before production.

- [ ] **Update source-attribution.md** — Phase 5 added content from community examples but attribution wasn't updated after the Phase 4 baseline.

- [ ] **Add VBA examples to Phase 5 recipes** — Phase 5 cookbook recipes (BOM, mass properties, sketch automation, etc.) are C#-only. The Phase 3 baseline had 5 dual-language recipes; consistency would be nice.
