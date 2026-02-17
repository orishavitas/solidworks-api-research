# NotebookLM Prompts for SolidWorks API Research

## Instructions
Upload files in batches. Run prompts below. Save outputs to `outputs/baseline-summaries/`.

---

## Batch 1: Official API Documentation

**Upload:** All files from `../phase-1-acquisition/outputs/raw-sources/official/`

### Prompt 1: API Overview
```
Provide a comprehensive overview of the SolidWorks API structure. Include:
1. Main object model hierarchy (root objects, key interfaces)
2. Primary namespaces and their purposes
3. Supported programming languages and environments (C#, VBA, Python, etc.)
4. Version information and compatibility notes
5. Connection and initialization patterns

Format as markdown with clear sections.
```
**Save as:** `outputs/baseline-summaries/01-api-overview.md`

### Prompt 2: API Categories
```
Categorize all API functionality into logical groups. For each category:
1. Category name (e.g., "Part Operations", "Assembly Operations", "Drawing Operations")
2. Main classes and interfaces in this category
3. Purpose of each class (1-2 sentences)
4. Relationships between classes in category

Organize by user intent, not just namespace.
```
**Save as:** `outputs/baseline-summaries/02-api-categories.md`

### Prompt 3: Common Patterns
```
Identify recurring patterns in the SolidWorks API:
1. Initialization and connection patterns
2. Object lifecycle patterns (create, modify, save, close)
3. Event handling patterns
4. Error handling conventions
5. Transaction/undo patterns
6. Selection and traversal patterns

For each pattern, provide a brief code example if available.
```
**Save as:** `outputs/baseline-summaries/03-common-patterns.md`

---

## Batch 2: Code Examples

**Upload:** All files from `../phase-1-acquisition/outputs/raw-sources/examples/`

### Prompt 4: Example Catalog
```
Create a catalog of all code examples found. For each example:
1. Title/description of what it demonstrates
2. Programming language used
3. Complexity level (basic / intermediate / advanced)
4. Key API calls used
5. Prerequisites (assemblies, SolidWorks version)

Group by category (Parts, Assemblies, Drawings, etc.).
```
**Save as:** `outputs/baseline-summaries/04-example-catalog.md`

### Prompt 5: Common Use Cases
```
Identify the most common automation use cases demonstrated in the examples. For each:
1. Use case name (e.g., "Batch export parts to STEP")
2. Frequency (how often this pattern appears)
3. User intent (what the user wants to accomplish)
4. Required API components
5. Typical code structure

Rank by frequency (most common first).
```
**Save as:** `outputs/baseline-summaries/05-use-cases.md`

---

## Batch 3: Community Knowledge

**Upload:** All files from `../phase-1-acquisition/outputs/raw-sources/community/`

### Prompt 6: Pain Points
```
Extract the most common problems developers face with the SolidWorks API:
1. Frequently asked questions
2. Common error scenarios and error messages
3. Workarounds and solutions
4. API limitations mentioned
5. Version compatibility issues

Organize by severity and frequency.
```
**Save as:** `outputs/baseline-summaries/06-pain-points.md`

### Prompt 7: Best Practices
```
Compile best practices and tips shared by experienced developers:
1. Performance optimization techniques
2. Stability and reliability patterns
3. Testing approaches
4. Version compatibility handling
5. Memory management
6. Thread safety considerations

Include specific recommendations with justifications.
```
**Save as:** `outputs/baseline-summaries/07-best-practices.md`

---

## After All Batches Complete

Human creates `outputs/review-notes.md`:
1. Coverage assessment (what's well-documented vs. gaps)
2. Quality notes (clarity, completeness, conflicts)
3. Priority areas for Phase 3 (which APIs/topics need focus)
4. Additional sources needed (if critical gaps found)
