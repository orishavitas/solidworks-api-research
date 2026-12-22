# Gaps and Next Steps

What is missing from the current knowledge base, prioritized by impact and effort.

**Last Updated:** 2026-03-26
**Covers:** API reference gaps, missing cookbook recipes, workflow coverage gaps, Phase 5 priorities

---

## API Reference Gaps

### Critical — Stub Classes (Require Official API Reference)

These classes are documented at category level only. Production use requires consulting official SOLIDWORKS API Help.

#### IModelDocExtension
- **Gap:** 300+ members; only category descriptions available
- **Why critical:** Required for face indexing, heat mapping, geometric analysis, mass properties
- **How to fill:** Extract from official SOLIDWORKS API Help (Help → API Help → IModelDocExtension)
- **Effort:** 4-6 hours to document core 50 members

#### IFeatureManager
- **Gap:** No method detail from baseline sources
- **Why critical:** Required for programmatic feature creation, tree manipulation
- **How to fill:** CodeStack has IFeatureManager examples; official API Help has full signature list
- **Effort:** 2-3 hours for core operations

---

### Medium — Incomplete Classes

These classes have their primary operations documented but are missing significant capability areas.

| Class | Missing Elements | Impact |
|---|---|---|
| ISketch | Constraint manipulation, dimension access, segment creation | Medium — parametric automation blocked |
| IDrawingDoc | View generation, multi-sheet operations, table access | Medium — drawing automation limited |
| IPropertyManagerPage2 | Full control catalog, event handler patterns | Medium — add-in UI limited |
| ICommandManager | Command callback details, icon handling (bitmap format) | Low — menus work, icons complex |
| EModelView | Display control, markup handling, print options | Low — basic viewing documented |
| IPartDoc | Advanced body manipulation, sheet metal, surface bodies | Low — basic access documented |

---

### Missing API Classes (Not Yet Documented)

These classes appear in the sources but were not in scope for Phase 3:

| Class | Category | Why Needed |
|---|---|---|
| IConfiguration | Document | Configuration management — suppression by config, design variants |
| IConfigurationMgr | Document | Creating and switching configurations |
| ISwDMDocument | Document Manager | Lightweight metadata without full SOLIDWORKS |
| ISwDMClassFactory | Document Manager | Entry point for Document Manager API |
| DPartDocEvents | Events | Part document event handlers |
| DAssemblyDocEvents | Events | Assembly document event handlers |
| DDrawingDocEvents | Events | Drawing document event handlers |
| ISldWorksEvents | Events | Application-level event handlers |
| IView | Drawings | Drawing view creation and manipulation |
| INote | Drawings | Annotation text (partial coverage in insert-note recipe) |
| IMathUtility | Math | 3D point/vector/transform mathematics |
| IBody2 | Geometry | Body access for geometry operations |
| IFace2 | Geometry | Face iteration and classification |
| IEdge | Geometry | Edge iteration and geometry |

---

## Missing Cookbook Recipes

From the [Phase 3 missing-examples analysis](../../_archive/pipeline-v1/phase-3-specialists/examples/outputs/missing-examples.md):

### High Priority (2-6 hours each)

| Recipe | Category | Difficulty | Status |
|---|---|---|---|
| Extract Bill of Materials to CSV | assemblies | Intermediate | ✅ Done |
| Document Manager API (metadata without SOLIDWORKS) | document-management | Intermediate | ✅ Done |
| Configuration Management | features | Intermediate | ✅ Done |
| Mass Properties | features | Basic | ✅ Done |
| Generate Drawing Views | drawings | Advanced | ✅ Done |
| PropertyManager Page (full example) | add-ins | Advanced | ✅ Done |

### Medium Priority (4-10 hours each)

| Recipe | Category | Difficulty | Effort |
|---|---|---|---|
| Mass Properties Calculation | features/assemblies | Basic | 2-3 hrs |
| Batch Title Block Standardization | drawings | Intermediate | 4-6 hrs |
| Hole Pattern Feature Automation | features | Intermediate | 4-5 hrs |
| eDrawings Viewer Embedding | drawings | Intermediate | 5-6 hrs |
| PDM Automation (state transitions, data cards) | data-management | Advanced | 8-10 hrs |

### Lower Priority (6-12+ hours each)

| Recipe | Category | Difficulty | Effort |
|---|---|---|---|
| Sketch Automation (create/constrain) | features | Advanced | 10-12 hrs |
| Surface Body Conversion | features | Advanced | 6-8 hrs |
| Macro Features (via SwEx) | features | Advanced | 10-12 hrs |
| Custom Rendering / Heat Maps | specialized | Advanced | 12+ hrs |
| FEA Integration | specialized | Advanced | 10+ hrs |
| Weld Bead Insertion | features | Intermediate | 4-5 hrs |
| Design Compliance Checker | features/workflows | Advanced | 8-10 hrs |

**Estimated total effort to fill all gaps:** ~120-150 hours
**Current cookbook coverage:** ~27% of desired use cases

---

## Workflow Coverage Gaps

### Missing Workflow Guides

| Workflow | Priority | Effort |
|---|---|---|
| Configuration-Driven Design Automation | High | 6-8 hrs |
| PDM Workflow Automation | Medium | 10-12 hrs |
| Drawing Automation Pipeline | High | 8-10 hrs |
| Data Extraction and Reporting | High | 4-6 hrs |
| Quality Gate Automation (validation on save) | Medium | 6-8 hrs |

### Existing Workflows Missing Content

| Workflow | What's Missing |
|---|---|
| Assembly Analysis | BOM aggregation with quantity counting |
| Event-Driven Automation | Complete DAssemblyDocEvents example |
| Custom Macro Feature | SwEx framework integration (currently pure API only) |
| High-Performance Geometry | Visualization/display of results |

---

## Research Gaps Requiring Investigation

These topics were identified in sources but need additional research before documentation:

1. **Event handling across SOLIDWORKS versions** — API changed between 2018-2022; needs version mapping
2. **Configuration switching performance** — best patterns for switching during batch operations
3. **Body management differences** — solid vs. surface vs. sheet bodies API differences
4. **Sheet metal feature API** — bend deduction, flat pattern access, K-factor manipulation
5. **Drawing view regeneration** — managing view update performance on large drawings
6. **Sketch constraint API** — ISketch dimension and constraint access; SOLIDWORKS version differences

---

## Phase 5 Recommendations

### Priority 1 — Complete the Foundation (High ROI)

1. **IModelDocExtension documentation** — fill 300+ member stub; most requested by advanced users
2. **BOM extraction recipe** — #2 most requested community use case; get-components provides foundation
3. **Configuration management recipe** — #7 most requested; common design variant use case
4. **Document Manager API recipe** — enables large-scale file audits without full SOLIDWORKS license
5. **Drawing view generation recipe** — completes drawing automation coverage

### Priority 2 — Event System Documentation

6. Document all event interfaces (DPartDocEvents, DAssemblyDocEvents, ISldWorksEvents)
7. Add event-driven patterns to patterns library
8. Complete event-driven automation workflow with full examples

### Priority 3 — Official API Validation

9. Cross-reference all method signatures against official SOLIDWORKS API Help
10. Fix any parameter type discrepancies found
11. Update confidence levels for verified methods
12. Document version-specific behaviors found during validation

### Priority 4 — Framework Alternatives

13. Add xCAD.NET examples alongside pure API recipes (same use cases, cleaner code)
14. Add SwEx examples for add-in development (macro features, property pages)
15. Note where SolidDNA is appropriate

### Priority 5 — Advanced Use Cases

16. PDM Professional API basics
17. High-performance geometry workflow with full visualization example
18. Custom macro feature with SwEx (currently too complex for pure API)

---

## Confidence Improvement Plan

| Area | Current | Target | How |
|---|---|---|---|
| IModelDocExtension | Low | High | Extract from official API Help |
| IFeatureManager | Low | Medium | CodeStack research + official docs |
| Event system | None | High | Official docs + CodeStack examples |
| ISketch constraints | Medium | High | Official docs research |
| Method parameter types | 60% | 90% | Official API Help cross-reference |
| IDrawingDoc advanced | Medium | High | Official docs + drawing recipes |

---

## Community Requests vs. Coverage Status

Based on Phase 1 forum analysis (ranked by frequency):

| Rank | Request | Status | Location |
|---|---|---|---|
| 1 | Batch PDF export | Covered | [batch-export-pdf](../cookbook/document-management/batch-export-pdf.md) |
| 2 | Bill of Materials to Excel/CSV | Planned | See Priority 1 |
| 3 | Custom property management | Covered | [get-set-custom-properties](../cookbook/document-management/get-set-custom-properties.md) |
| 4 | Feature suppression | Covered | [suppress-unsuppress-feature](../cookbook/features/suppress-unsuppress-feature.md) |
| 5 | Assembly component export | Covered | [batch-export-components](../cookbook/assemblies/batch-export-components.md) |
| 6 | Drawing annotation | Covered | [insert-note-annotation](../cookbook/drawings/insert-note-annotation.md) |
| 7 | Configuration management | Planned | See Priority 1 |
| 8 | Sketch dimension modification | Planned (complex) | See research gaps |
| 9 | Custom add-in UI | Partial | [basic-addin-skeleton](../cookbook/add-ins/basic-addin-skeleton.md) |
| 10 | PDM integration | Planned | See Priority 5 |

**Current coverage: 6/10 fully covered, 2/10 partially covered, 2/10 planned**
