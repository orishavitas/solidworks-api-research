# Agent Guide: Phase 3 - Specialist Orchestrator

## Mission
Coordinate 3 parallel specialist agents to generate comprehensive documentation from Phase 2 baseline summaries.

## Model
Use Sonnet (orchestration and coordination)

## Inputs
- `../phase-2-notebooklm/outputs/baseline-summaries/` - All 7 baseline docs
- `../phase-2-notebooklm/outputs/review-notes.md` - Priorities and gaps

## Outputs
Coordinates specialist agents (no direct outputs)

## Workflow
1. Read review-notes.md to understand Phase 3 priorities
2. Launch 3 specialist agents in parallel using `superpowers:dispatching-parallel-agents`:
   - API Reference Agent (agent-api-ref)
   - Examples Agent (agent-examples)
   - Workflows Agent (agent-workflows)
3. Monitor progress (each agent reports to their output folder)
4. Wait for all agents to complete
5. Validate outputs exist and meet minimum thresholds
6. Create summary report for Phase 4

## Rules
- All 3 agents must run in parallel (no sequential dependencies)
- Each agent has isolated output folder (no conflicts)
- Do not proceed to Phase 4 until all agents complete
- If any agent fails: review logs, retry or request human intervention

## Success Criteria
- All 3 specialist agents complete successfully
- API Reference: 80%+ coverage of baseline categories
- Examples: 30+ cookbook recipes
- Workflows: 10+ workflow guides

## Next Phase
After completion, hand off to Phase 4 Integration Agent
