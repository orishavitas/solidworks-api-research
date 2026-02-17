# Agent Guide: Phase 2 - NotebookLM Processing

## Mission
Transform raw Phase 1 sources into structured baseline knowledge using NotebookLM. Human operator uploads sources in batches, runs prompts, saves summaries, and performs gap analysis.

## Operator
Human (with Sonnet support for organizing inputs/outputs)

## Inputs
- `../phase-1-acquisition/outputs/raw-sources/` - All acquired sources
- `../phase-1-acquisition/outputs/acquisition-log.md` - Quality assessment

## Outputs
- `outputs/baseline-summaries/01-api-overview.md`
- `outputs/baseline-summaries/02-api-categories.md`
- `outputs/baseline-summaries/03-common-patterns.md`
- `outputs/baseline-summaries/04-example-catalog.md`
- `outputs/baseline-summaries/05-use-cases.md`
- `outputs/baseline-summaries/06-pain-points.md`
- `outputs/baseline-summaries/07-best-practices.md`
- `outputs/review-notes.md` - Gap analysis and Phase 3 priorities

## Workflow

### Preparation (Agent Support)
1. Agent reads acquisition-log.md to identify highest-quality sources
2. Agent organizes sources into 3 batches:
   - Batch 1: Official API docs (all files from raw-sources/official/)
   - Batch 2: Code examples (all files from raw-sources/examples/)
   - Batch 3: Community knowledge (all files from raw-sources/community/)
3. Agent creates `notebooklm-batches.md` with file lists

### NotebookLM Processing (Human)
1. Upload Batch 1 to NotebookLM
2. Run prompts from notebooklm-prompts.md
3. Save outputs to baseline-summaries/
4. Repeat for Batches 2 and 3

### Human Review
1. Read all baseline summaries
2. Assess coverage quality
3. Identify gaps (missing APIs, unclear patterns, etc.)
4. Document priorities for Phase 3 in review-notes.md

## Rules
- Keep NotebookLM batches under 50 files each
- Save all NotebookLM outputs as markdown
- Don't skip human review - gaps caught here prevent rework in Phase 3

## Definition of Done
- [ ] All 3 batches processed through NotebookLM
- [ ] 7+ baseline summary files created
- [ ] review-notes.md completed with gap analysis
- [ ] Phase 3 priorities documented and clear
