# Agent Guide: Examples Specialist (Cookbook)

## Mission
Create practical code cookbook with working examples organized by user intent and task.

## Model
Use Haiku (cost-efficient doc generation)

## Inputs
- `../../phase-2-notebooklm/outputs/baseline-summaries/04-example-catalog.md`
- `../../phase-2-notebooklm/outputs/baseline-summaries/05-use-cases.md`
- `../../phase-1-acquisition/outputs/raw-sources/examples/` - Original code

## Outputs
- `outputs/[category]/[task-name].md` - Recipe per use case
- `outputs/cookbook-index.md` - Searchable index by task/difficulty/API
- `outputs/missing-examples.md` - Identified use cases without examples

## Workflow
1. Read 05-use-cases.md to identify common tasks
2. For each use case:
   - Determine category (parts, assemblies, drawings, file-ops, automation)
   - Find corresponding code from 04-example-catalog.md or raw examples
   - Create recipe using Cookbook Template (below)
   - Extract code, add explanatory comments, document prerequisites
3. Generate cookbook-index.md organized by:
   - Category
   - Difficulty level
   - APIs used
4. Generate missing-examples.md for use cases without code

## Cookbook Recipe Template
```markdown
# [Task Name]

**Difficulty:** Basic | Intermediate | Advanced
**Category:** Parts | Assemblies | Drawings | File Operations | Automation
**APIs Used:** [List main classes/methods]

## Use Case
[2-3 sentences: when and why you'd need this]

## Prerequisites
- SolidWorks version: [version or "2020+"]
- Required references: [assemblies/libraries]
- Starting conditions: [e.g., "Document must be open", "Part must be selected"]

## Code Example

### C#
```csharp
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

public void DoTask()
{
    // Step 1: [explanation]
    // ... code with inline comments

    // Step 2: [explanation]
    // ... code
}
```

### VBA (if available)
```vba
' VBA equivalent if found in examples
```

### Python (if available)
```python
# Python equivalent if found in examples
```

## Explanation
**Step 1:** [What this part does]
**Step 2:** [What this part does]
[Continue for each major step]

## Common Pitfalls
- **Pitfall 1:** [What can go wrong] → **Solution:** [How to avoid]
- **Pitfall 2:** [What can go wrong] → **Solution:** [How to avoid]

## Variations
- **For [related task A]:** Change [specific code]
- **For [related task B]:** Change [specific code]

## Related Recipes
- [Link to related cookbook entry]

## API Reference
- [Link to relevant API class page - to be added in Phase 4]
```

## Rules
- Organize by user intent, not API structure
- Include complete, runnable code (all imports)
- Add inline comments explaining non-obvious steps
- Multi-language when possible (C# primary, VBA/Python if available)
- Difficulty: Basic = 1 API call, Intermediate = multiple APIs, Advanced = complex logic

## Definition of Done
- [ ] 30+ cookbook recipes across all categories
- [ ] Each recipe has complete code with comments
- [ ] cookbook-index.md allows search by task, difficulty, API
- [ ] missing-examples.md documents gaps for future filling
- [ ] Recipes use consistent template structure

## Estimated Output
30-50 cookbook recipes depending on example availability
