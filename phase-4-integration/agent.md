# Agent Guide: Phase 4 - Integration & Quality Assurance

## Mission
Validate, cross-reference, and assemble all Phase 3 outputs into a unified, navigable knowledge base.

## Model
Use Sonnet (complex validation and integration logic)

## Inputs
- `../phase-3-specialists/api-reference/outputs/`
- `../phase-3-specialists/examples/outputs/`
- `../phase-3-specialists/workflows/outputs/`

## Outputs
- `outputs/knowledge-base/` - Final unified documentation
- `validation-report.md` - Issues found and fixes applied
- `coverage-report.md` - Completeness analysis
- `quality-metrics.md` - Quantitative quality assessment

## Workflow

### Stage 1: Validation
1. Run all checks from validation-checklist.md
2. Auto-fix simple issues (broken links, formatting)
3. Flag critical issues in validation-report.md
4. Generate pass/fail report

### Stage 2: Cross-Reference Integration
1. Build relationship graph:
   - API classes ↔ Cookbook recipes that use them
   - Cookbook recipes ↔ Workflows they implement
   - Workflows ↔ API patterns they demonstrate
2. Inject cross-reference sections:
   - Add "Used in these recipes" to API reference pages
   - Add "Implements this workflow" to cookbook recipes
   - Add "See these APIs" to workflow guides
3. Validate all cross-reference links resolve

### Stage 3: Final Assembly
1. Create knowledge-base directory structure
2. Copy all validated outputs into final structure
3. Generate master index.md
4. Generate getting-started.md
5. Create navigation aids (tags.json, search metadata)

### Stage 4: Human Review Gate
1. Present validation-report.md to human
2. Present quality-metrics.md to human
3. Wait for approval or gap-filling instructions

### Stage 5: Git Integration
1. Initialize git in outputs/knowledge-base/
2. Create comprehensive .gitignore
3. Generate README.md for knowledge base
4. Initial commit with all docs
5. Tag as v1.0-baseline

## Knowledge Base Structure
```
outputs/knowledge-base/
├── index.md
├── getting-started.md
├── README.md
├── api-reference/
│   ├── index.md
│   └── [categories from Phase 3]
├── cookbook/
│   ├── index.md
│   └── [categories from Phase 3]
├── workflows/
│   ├── index.md
│   └── [complexity levels from Phase 3]
├── patterns/
│   ├── best-practices.md
│   ├── anti-patterns.md
│   └── design-principles.md
└── meta/
    ├── coverage-report.md
    ├── source-attribution.md
    └── version-notes.md
```

## Rules
- All validation checks must pass or be documented
- Cross-references must be bi-directional
- No broken internal links allowed
- Human approval required before git publish

## Definition of Done
- [ ] validation-checklist.md 100% complete
- [ ] Cross-references added to all specialist outputs
- [ ] Knowledge base assembled in final structure
- [ ] quality-metrics.md generated and approved
- [ ] Git repository initialized with v1.0 tag

## Estimated Duration
1-2 hours agent work + human review time
