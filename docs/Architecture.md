# Architecture: SolidWorks API Research System

## System Overview
Sequential pipeline with human-in-loop at Phase 2 (NotebookLM processing).

## Phase 1: Document Acquisition
**Agent:** Haiku
**Inputs:** sources.yaml configuration
**Outputs:** Raw sources organized by type (official/community/examples)
**Duration:** 2-4 hours

## Phase 2: NotebookLM Processing
**Operator:** Human with Sonnet support
**Inputs:** Phase 1 raw sources
**Outputs:** 7+ baseline summaries, gap analysis
**Duration:** 4-8 hours

## Phase 3: Specialist Agents (Parallel)
**Agents:** 3x Haiku running concurrently
- API Reference Agent
- Examples Agent (Cookbook)
- Workflows Agent
**Inputs:** Phase 2 baseline summaries
**Outputs:** Structured documentation by type
**Duration:** 2-4 hours

## Phase 4: Integration & QA
**Agent:** Sonnet
**Inputs:** All Phase 3 outputs
**Outputs:** Unified knowledge base with cross-references, validation reports
**Duration:** 1-2 hours

## Data Flow
```
sources.yaml → Acquisition → raw-sources/
raw-sources/ → NotebookLM → baseline-summaries/
baseline-summaries/ → Specialists → {api-ref, cookbook, workflows}/
{all outputs} → Integration → knowledge-base/
```

## Model Routing
- Haiku: Execution (scraping, doc generation)
- Sonnet: Orchestration (coordination, validation)
- Opus: Not used (planning already complete)
