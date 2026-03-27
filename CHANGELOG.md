# Changelog

## 2026-03-27 — Phase 5: Gap-Filling Complete

### New API References
- `geometry/IMathUtility.md` — 3D math: CreatePoint, CreateVector, CreateTransformRotateAxis, ArrayData matrix layout
- `geometry/geometry-interfaces.md` — IBody2, IFace2, IEdge: body/face/edge access, in-process add-in requirement
- `events/event-system-overview.md` — COM connection point model, pre/post naming, return value semantics
- `events/DPartDocEvents.md` — 8 part document events with C# subscription examples
- `events/ISldWorksEvents.md` — 6 application-level events
- `document-management/IConfiguration.md` — Name, IsSuppressed, GetChildren, SuppressionState
- `document-management/IConfigurationMgr.md` — AddConfiguration, DeleteConfiguration, fast property path

### Upgraded API References (stubs → full)
- `document-management/IModelDocExtension.md` — upgraded from 2-method stub to full reference (10 methods, DisplayDimension, SelectByID2, CreateMassProperty)
- `features/IFeatureManager.md` — upgraded from stub to full reference with FeatureExtrusion3 enum tables, end-to-end workflow

### Expanded API References
- `features/ISketch.md` — GetSketchSegments, GetConstraints, ISketch vs ISketchManager table
- `document-management/IDrawingDoc.md` — CreateDrawViewFromModelView3, InsertProjectedView3, ISheet member table
- `assemblies/IComponent2.md` — GetModelDoc2, GetTransform2, SetSuppressed2, tree walk example

### New Cookbook Recipes (15 → 23)
- `features/mass-properties.md` — IMassProperty, all SI units, assembly weight rollup
- `features/configuration-management.md` — ShowConfiguration2, fast property path via CustomPropertyManager[configName]
- `features/sketch-automation.md` — ISketchManager, CreateLine/Circle/Rectangle, SketchAddConstraints, AddDimension2, AddToDB batch mode
- `document-management/document-manager-metadata.md` — ISwDMClassFactory, batch metadata without SOLIDWORKS license
- `drawings/generate-drawing-views.md` — CreateDrawViewFromModelView3, InsertProjectedView3, batch → PDF pipeline
- `assemblies/extract-bom-to-csv.md` — flat GetComponents(false), quantity dedup, custom properties, RFC 4180 CSV
- `add-ins/property-manager-page.md` — 639-line recipe, two-file architecture, Part Stamp tool
- `data-management/pdm-workflow-automation.md` — IEdmVault5, LoginAuto, batch state transition, data card variables

### Meta
- README.md — full project overview with quick-start task table
- `meta/coverage-report.md` — updated to Phase 5 status
- `meta/gaps-and-next-steps.md` — high-priority items marked done

---

## 2026-03-26 — Phase 4: Integration (v1.0-baseline)

Initial knowledge base assembly with 56 documents from Phase 3 specialist outputs.

**Tagged:** `v1.0-baseline`

### Contents at baseline
- 16 API reference documents
- 15 cookbook recipes
- 11 workflow guides
- patterns library, best practices, anti-patterns
- meta documents (coverage report, gaps, source attribution)

---

## 2026-02-19 — Phase 3: Specialists

Three specialist agent passes producing:
- API Reference: 16 class documents
- Cookbook: 15 recipes (C# primary, VBA dual-language for 5)
- Workflows: 11 guides (simple/intermediate/advanced)

---

## 2026-02-19 — Phase 2: NotebookLM Synthesis

7 baseline documents from NotebookLM synthesis of Phase 1 sources:
1. api-overview, api-categories, patterns-idioms, code-recipes, use-cases, frameworks, object-model

---

## 2026-02-17 — Phase 1: Acquisition

Web acquisition from 7/9 targeted sources (~25,000 words):
- CodeStack, CADBooster, GitHub xarial/codestack, SOLIDWORKS developer portal (partial), Getting Started docs, Stack Overflow [solidworks-api], SOLIDWORKS forums

Not acquired: official API Help (requires license), Object Model docs (requires license)
