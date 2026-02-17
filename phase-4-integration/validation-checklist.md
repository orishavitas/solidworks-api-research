# Phase 4 Validation Checklist

## Completeness Checks

### API Reference
- [ ] All categories from Phase 2 baseline-02 covered
- [ ] Each class has methods section
- [ ] Each class has properties section (if applicable)
- [ ] Each class has events section (if applicable)
- [ ] All pages use standard template

### Cookbook
- [ ] Minimum 30 recipes present
- [ ] All categories represented (parts, assemblies, drawings, file-ops, automation)
- [ ] Each recipe has code example
- [ ] Each recipe has prerequisites
- [ ] cookbook-index.md exists

### Workflows
- [ ] Minimum 10 workflow guides present
- [ ] All complexity levels represented (simple, moderate, complex)
- [ ] patterns-library.md exists
- [ ] best-practices.md exists
- [ ] anti-patterns.md exists

---

## Quality Checks

### Code Examples
- [ ] All code blocks have language tags (```csharp, ```vba, etc.)
- [ ] Code includes necessary imports/using statements
- [ ] No obvious syntax errors (manual spot-check)

### Links
- [ ] All internal markdown links resolve (no 404s)
- [ ] All cross-references use correct relative paths
- [ ] External links to official docs are valid (HTTP 200)

### Formatting
- [ ] Consistent markdown structure across all pages
- [ ] All tables properly formatted
- [ ] All headings follow hierarchy (no skipped levels)
- [ ] Code blocks properly closed

### Metadata
- [ ] All API reference pages have namespace, inheritance
- [ ] All cookbook recipes have difficulty, category, APIs used
- [ ] All workflows have complexity, time estimate

---

## Cross-Reference Checks

### API → Cookbook
- [ ] Each API class page has "Used in these recipes" section (if applicable)
- [ ] Links point to correct cookbook recipes

### Cookbook → API
- [ ] Each cookbook recipe has "API Reference" section
- [ ] Links point to correct API class pages

### Cookbook → Workflows
- [ ] Cookbook recipes link to implementing workflows (if applicable)

### Workflows → API
- [ ] Workflow guides reference relevant API classes
- [ ] Links point to correct API pages

---

## Coverage Analysis

### API Coverage
- [ ] Coverage report compares Phase 2 baseline to Phase 3 output
- [ ] Gap list identifies missing APIs (if any)
- [ ] Coverage percentage calculated (target: 80%+)

### Recipe Coverage
- [ ] Compare 05-use-cases.md to cookbook-index.md
- [ ] missing-examples.md identifies gaps
- [ ] Recipe count meets target (30+)

### Workflow Coverage
- [ ] All major patterns from 03-common-patterns.md documented
- [ ] Workflow count meets target (10+)

---

## Human Review Triggers

Flag for human review if ANY of these occur:
- [ ] Coverage below 80% threshold
- [ ] 10+ broken cross-references
- [ ] Any critical API category missing
- [ ] Code examples with obvious syntax errors
- [ ] Missing required metadata on 20%+ of pages

---

## Auto-Fix Candidates

These issues can be auto-fixed by agent:
- Broken internal links (fix path)
- Missing code block language tags (add ```markdown)
- Inconsistent heading levels (normalize)
- Missing cross-reference sections (add empty section with note)

---

## Validation Report Structure

```markdown
# Validation Report

## Summary
- Total checks: [X]
- Passed: [Y]
- Failed: [Z]
- Auto-fixed: [W]

## Critical Issues
[List any critical failures requiring human intervention]

## Auto-Fixed Issues
[List issues that were automatically corrected]

## Warnings
[List non-critical issues for human awareness]

## Coverage Metrics
- API Reference: [X classes, Y% coverage]
- Cookbook: [X recipes across Y categories]
- Workflows: [X guides across Y complexity levels]

## Recommendation
- [ ] Approve for v1.0 publish
- [ ] Request gap-filling before publish
```
