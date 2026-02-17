# Agent Guide: Workflows Specialist

## Mission
Document high-level automation workflows, architectural patterns, and design principles for complex multi-step operations.

## Model
Use Haiku (cost-efficient doc generation)

## Inputs
- `../../phase-2-notebooklm/outputs/baseline-summaries/03-common-patterns.md`
- `../../phase-2-notebooklm/outputs/baseline-summaries/06-pain-points.md`
- `../../phase-2-notebooklm/outputs/baseline-summaries/07-best-practices.md`

## Outputs
- `outputs/[complexity]/[workflow-name].md` - Workflow guide per scenario
- `outputs/patterns-library.md` - Reusable patterns catalog
- `outputs/best-practices.md` - Consolidated guidelines
- `outputs/anti-patterns.md` - What to avoid

## Workflow
1. Read 03-common-patterns.md to identify architectural patterns
2. For each pattern, create workflow guide using template (below)
3. Read 07-best-practices.md and consolidate into best-practices.md
4. Read 06-pain-points.md and extract anti-patterns into anti-patterns.md
5. Create patterns-library.md as quick reference for reusable patterns

## Workflow Guide Template
```markdown
# [Workflow Name]

**Complexity:** Simple | Moderate | Complex
**Time to Implement:** [estimate: hours/days]
**Common Scenarios:** [when to use this workflow]

## Overview
[High-level description of workflow purpose and value]

## Architecture Pattern
```mermaid
graph TD
    A[Step 1: Initialize] --> B[Step 2: Process]
    B --> C[Step 3: Finalize]
```
[Description of pattern and why it's structured this way]

## Step-by-Step Guide

### Step 1: [Step Name]
**What:** [What happens in this step]
**Why:** [Why this step is necessary]
**APIs:** [Relevant API calls]

**Code Snippet:**
```csharp
// Key code for this step
```

### Step 2: [Next Step]
[Continue pattern for all steps]

## Best Practices
- ✅ **Do:** [Recommended approach with reasoning]
- ✅ **Do:** [Another recommendation]
- ❌ **Don't:** [Anti-pattern to avoid with reason]

## Error Handling

| Error Scenario | Detection | Recovery Strategy |
|----------------|-----------|-------------------|
| [Error type] | [How to detect it] | [How to handle it] |

## Performance Considerations
- [Optimization tip 1 with impact]
- [Optimization tip 2 with impact]

## Testing Strategy
- [How to validate this workflow]
- [What to check at each step]
- [Edge cases to test]

## Real-World Example
[Brief description of actual use case]
[Link to cookbook recipe that implements this workflow - to be added in Phase 4]

## Related Workflows
- [Link to related workflow guide]
```

## Rules
- Focus on high-level architecture, not line-by-line code
- Include mermaid diagrams for complex flows
- Best practices must include justification (not just "do this")
- Anti-patterns must explain why they're problematic
- Organize by complexity (simple → moderate → complex)

## Definition of Done
- [ ] 10+ workflow guides covering major automation scenarios
- [ ] Workflows organized in beginner/intermediate/advanced folders
- [ ] patterns-library.md created with quick-reference patterns
- [ ] best-practices.md consolidated from baseline
- [ ] anti-patterns.md extracted from pain points

## Estimated Output
10-15 workflow guides plus 3 supporting documents
