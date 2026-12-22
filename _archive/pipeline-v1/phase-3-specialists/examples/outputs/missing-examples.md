# Missing Examples - Use Cases Requiring Implementation

**Date:** 2026-03-26
**Status:** Gap Analysis from Baseline Research

---

## Overview

This document lists use cases identified in the baseline research (phase-2-notebooklm outputs) that would benefit from dedicated cookbook recipes but were not included in the initial release due to:
- Complexity requiring framework-specific knowledge (SwEx, xCAD)
- Advanced features with limited community examples
- Specialized use cases with lower adoption rates
- Requirement for external dependencies (ERP systems, PDM)

---

## High Priority (Should be implemented soon)

### 1. Generate Drawing Views from Part/Assembly
**Category:** drawings
**Difficulty:** Advanced
**Why it's needed:** Auto-generating standard views (front, top, isometric) is a common manufacturing workflow
**Source:** baseline-summaries/05-use-cases.md
**Dependencies:** IView, IViewport, DrawingView API
**Estimated effort:** 4-6 hours
**Framework options:** Pure API (complex), SwEx (simpler)

### 2. Extract Bill of Materials (BOM)
**Category:** assemblies
**Difficulty:** Intermediate
**Why it's needed:** Most requested automation - exporting BOM to Excel/CSV
**Source:** baseline-summaries/05-use-cases.md
**Current related recipe:** [get-components.md](assemblies/get-components.md) (provides foundation)
**Gap:** Needs BOM-specific data aggregation (duplicate counting, filtering)
**Estimated effort:** 2-3 hours

### 3. PropertyManager Page (Custom Panel)
**Category:** add-ins
**Difficulty:** Advanced
**Why it's needed:** Essential for professional add-in development
**Source:** baseline-summaries/04-code-recipes.md
**Dependencies:** IPropertyManagerPage2, IPropertyManagerPageHandler
**Framework options:** SwEx (simplifies significantly), Pure API (verbose)
**Estimated effort:** 6-8 hours

### 4. Feature Parameter Modification (General)
**Category:** features
**Difficulty:** Advanced
**Why it's needed:** Parametric design automation - modify sketches, holes, fillets, etc.
**Current related recipe:** [read-extrude-parameters.md](features/read-extrude-parameters.md) (extrude only)
**Missing:** Sketch dimensions, fillet radius, hole patterns, etc.
**Dependencies:** ISketchSegment, ISketch, IHoleFeatureData
**Estimated effort:** 8-10 hours

### 5. Document Manager API (Lightweight Metadata)
**Category:** document-management
**Difficulty:** Intermediate
**Why it's needed:** Extract metadata without loading full SOLIDWORKS (fast, no license needed)
**Source:** baseline-summaries/05-use-cases.md
**Use case:** Large-scale file audits, property extraction from thousands of files
**Dependencies:** SwDMClassFactory, ISwDMDocument
**Estimated effort:** 3-4 hours

### 6. Configuration Management
**Category:** features
**Difficulty:** Intermediate
**Why it's needed:** Create/switch between design variants
**Use case:** Size tables, feature suppression by configuration
**Dependencies:** IConfiguration, IConfigurationMgr
**Estimated effort:** 3-4 hours

---

## Medium Priority

### 7. Macro Features (Custom Features)
**Category:** features
**Difficulty:** Advanced
**Why it's needed:** Allow plugins to add reusable, editable custom features
**Source:** baseline-summaries/04-code-recipes.md
**Framework options:** SwEx (strongly recommended)
**Estimated effort:** 10-12 hours

### 8. Batch Title Block Standardization
**Category:** drawings
**Difficulty:** Intermediate
**Why it's needed:** Update all drawing title blocks to company standard
**Use case:** Mass revision updates, artist changes
**Dependencies:** ISheet.EditableDrawingObject, drawing table APIs
**Current related recipe:** [insert-note-annotation.md](drawings/insert-note-annotation.md) (partial)
**Estimated effort:** 4-6 hours

### 9. PDM Automation
**Category:** data-management (new)
**Difficulty:** Advanced
**Why it's needed:** Integrate with SOLIDWORKS PDM for vault operations
**Use case:** State transitions, data card updates, workflow automation
**Dependencies:** SOLIDWORKS PDM API (separate from main API)
**Framework options:** Pure API only
**Estimated effort:** 8-10 hours
**Note:** Requires PDM installation; separate from core API

### 10. Mass Properties Calculation
**Category:** features / assemblies
**Difficulty:** Basic
**Why it's needed:** Weight calculations, center of mass analysis
**Use case:** Cost estimation, logistics planning
**Dependencies:** IModelDocExt.CreateMassProperty
**Estimated effort:** 2-3 hours

### 11. eDrawings Viewer Embedding
**Category:** drawings / specialized
**Difficulty:** Intermediate
**Why it's needed:** Lightweight viewing without full SOLIDWORKS license
**Use case:** Client-facing portals, cloud applications
**Dependencies:** eDrawings API (COM), WPF/WinForms hosting
**Estimated effort:** 5-6 hours

### 12. Hole Pattern Feature Automation
**Category:** features
**Difficulty:** Intermediate
**Why it's needed:** Parametric hole array creation/modification
**Use case:** Bracket design, enclosure standardization
**Dependencies:** IHoleFeatureData, ISketch constraints
**Estimated effort:** 4-5 hours

---

## Lower Priority (Specialized/Niche)

### 13. Surface Body Conversion
**Category:** features
**Difficulty:** Advanced
**Why it's needed:** Solid → surface workflows, CAM prep
**Use case:** FEA mesh generation, advanced modeling
**Dependencies:** ISurfaceBody, body manipulation APIs
**Estimated effort:** 6-8 hours

### 14. Sketch Automation
**Category:** features
**Difficulty:** Advanced
**Why it's needed:** Programmatically create sketches and constraints
**Use case:** Parametric part generation
**Dependencies:** ISketch, ISketchSegment, IConstraint
**Estimated effort:** 10-12 hours

### 15. Custom Rendering / Visualization
**Category:** specialized
**Difficulty:** Advanced
**Why it's needed:** Custom 3D viewport plugins
**Use case:** Heat mapping, design analysis visualization
**Dependencies:** OpenGL integration, viewport APIs
**Estimated effort:** 12+ hours

### 16. Interoperability / FEA Integration
**Category:** specialized
**Difficulty:** Advanced
**Why it's needed:** Bridge to analysis software (ANSYS, Simulation)
**Use case:** Automated CAE workflows
**Dependencies:** Export format handling, solver APIs
**Estimated effort:** 10+ hours (solver-dependent)

### 17. Weld Bead Insertion
**Category:** features
**Difficulty:** Intermediate
**Why it's needed:** Automated weld symbol/bead generation on drawings
**Use case:** Manufacturing drawings, quality control
**Dependencies:** IWeldFeature, annotation APIs
**Estimated effort:** 4-5 hours

### 18. Design Compliance Checker
**Category:** features / workflows
**Difficulty:** Advanced
**Why it's needed:** Automated design review (wall thickness, draft angles, tolerances)
**Use case:** Quality gates, manufacturing feasibility
**Dependencies:** Face/geometry APIs, analysis algorithms
**Estimated effort:** 8-10 hours

---

## Not Recommended for Cookbook (Framework/Specialized)

These are better served by dedicated framework docs:

### ❌ SwEx Framework Advanced Features
- Macro features with SwEx
- PropertyManager pages with SwEx
- Menu/Toolbar management
- Advanced event handling

**Reason:** SwEx has excellent documentation; cookbook should focus on pure API patterns.

### ❌ xCAD Framework Examples
- xCAD document management
- xCAD component tree
- xCAD body management

**Reason:** Alternative framework; out of scope for pure API cookbook.

### ❌ Python SOLIDWORKS Binding
- pysolidworks library
- Python macro execution

**Reason:** Python bindings are unofficial; pure API examples are more stable.

---

## Implementation Roadmap Suggestion

**Phase 1 (Next Sprint):** High priority, foundational
1. Extract Bill of Materials (2-3 hrs)
2. Document Manager API (3-4 hrs)
3. Configuration Management (3-4 hrs)

**Phase 2:** Advanced features, common workflows
4. PropertyManager Page (6-8 hrs)
5. Generate Drawing Views (4-6 hrs)
6. Batch Title Block Updates (4-6 hrs)

**Phase 3:** Specialized use cases
7. Mass Properties (2-3 hrs)
8. PDM Automation (8-10 hrs)
9. Hole Pattern Automation (4-5 hrs)

**Phase 4:** Advanced/Niche (lower priority)
10. Macro Features (10-12 hrs)
11. Sketch Automation (10-12 hrs)
12. Surface Bodies (6-8 hrs)

---

## Research Gaps Requiring Investigation

1. **Event Handling** — How to properly subscribe to document/assembly events in modern SOLIDWORKS
2. **Configuration Switching** — Performance implications and proper patterns
3. **Body Management** — Differences between solid/surface/sheet bodies API
4. **Sheet Metal Features** — Bend deduction, flat pattern access
5. **Drawing View Regeneration** — Managing view update performance on large drawings

---

## Community Feature Requests

Based on forum activity (phase-1-acquisition):
- **#1 Most Requested:** Batch PDF export (COVERED ✓)
- **#2:** Bill of Materials to Excel (PLANNED)
- **#3:** Custom property management (COVERED ✓)
- **#4:** Feature suppression control (COVERED ✓)
- **#5:** Assembly component export (COVERED ✓)
- **#6:** Drawing automation/notes (COVERED ✓)
- **#7:** Configuration management (PLANNED)
- **#8:** Sketch dimension modification (PLANNED)
- **#9:** Custom add-in UI (PARTIALLY COVERED)
- **#10:** PDM integration (PLANNED)

---

## Estimated Total Effort

- **High Priority:** 9-13 hours
- **Medium Priority:** 42-53 hours
- **Lower Priority:** 60-80 hours
- **Total:** ~120-150 hours for complete cookbook

Current cookbook: ~40 hours of work
Coverage: ~27% of desired examples

---

## Contribution Opportunities

Community contributions welcome for:
- [ ] Extract BOM to CSV/Excel
- [ ] Mass properties calculation
- [ ] Configuration management
- [ ] Hole pattern automation
- [ ] Drawing view generation (requires design)
- [ ] Sketch dimension modification

Submit PRs to: `phase-3-specialists/examples/outputs/`

---

## Last Updated

2026-03-26 - Initial gap analysis
