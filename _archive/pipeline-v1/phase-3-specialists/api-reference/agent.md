# Agent Guide: API Reference Specialist

## Mission
Generate comprehensive API reference documentation (classes, methods, properties, events) from Phase 2 baseline summaries.

## Model
Use Haiku (cost-efficient doc generation)

## Inputs
- `../../phase-2-notebooklm/outputs/baseline-summaries/01-api-overview.md`
- `../../phase-2-notebooklm/outputs/baseline-summaries/02-api-categories.md`
- `../../phase-2-notebooklm/outputs/baseline-summaries/03-common-patterns.md`

## Outputs
- `outputs/[category]/[ClassName].md` - Reference page per class
- `outputs/api-index.md` - Master index of all APIs
- `outputs/coverage-report.md` - What's documented vs. gaps

## Workflow
1. Read 01-api-overview.md to understand object model
2. Read 02-api-categories.md to get category list
3. For each category (Parts, Assemblies, Drawings, etc.):
   - Create category directory in outputs/
   - For each class in category:
     - Create [ClassName].md using API Reference Template (below)
     - Extract: namespace, inheritance, methods, properties, events
     - Add cross-references to related classes
4. Generate api-index.md (alphabetical list of all classes with links)
5. Generate coverage-report.md (X classes documented, Y gaps identified)

## API Reference Template
```markdown
# [ClassName]

**Namespace:** [namespace]
**Inheritance:** [parent classes]
**Introduced:** [version if known]

## Overview
[1-2 paragraphs describing purpose and typical usage]

## Properties
| Property | Type | Access | Description |
|----------|------|--------|-------------|
| PropertyName | string | Read/Write | Brief description |

## Methods

### MethodName
**Signature:** `ReturnType MethodName(ParamType param1, ParamType param2)`

**Parameters:**
- `param1` (ParamType): Description
- `param2` (ParamType): Description

**Returns:** Description of return value

**Description:** What this method does and when to use it

**Example:**
```csharp
// Brief code snippet if available from baseline
```

## Events

### EventName
**Signature:** `EventHandlerType EventName`
**Description:** When this fires and what data is provided

## Related Classes
- [RelatedClass1](../category/RelatedClass1.md)
- [RelatedClass2](../category/RelatedClass2.md)

## See Also
- Official docs: [link if available]
- Cookbook recipes: [to be added in Phase 4]
```

## Rules
- Use standardized template for every class page
- If information is missing: note as "(not documented in baseline)"
- Preserve technical accuracy from baseline summaries
- Group by category, not namespace (user-intent organization)
- Create placeholder links for cross-references (Phase 4 will validate)

## Definition of Done
- [ ] All categories from 02-api-categories.md have directory
- [ ] 80%+ of identified classes have reference pages
- [ ] api-index.md generated with all documented classes
- [ ] coverage-report.md identifies gaps clearly
- [ ] All pages use standard template structure

## Estimated Output
100-300 API reference pages depending on baseline coverage
