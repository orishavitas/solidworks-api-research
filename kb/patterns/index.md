---
title: "Patterns — Navigation"
type: pattern
layer: B
tasks: [index, patterns, pattern]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Patterns — Navigation

Three documents cover patterns, practices, and pitfalls for SOLIDWORKS API development.

---

## Documents

### [Patterns Library](./patterns-library.md)

Quick-reference code snippets for the 10 most common SOLIDWORKS API patterns.

Sections:
- **Connection Patterns** — ROT (recommended), Activator.CreateInstance, Marshal.GetActiveObject; when to use each
- **Iteration Patterns** — Feature tree traversal, component tree traversal, face/edge enumeration, configuration names
- **Document Handling Patterns** — Type checking, safe open, save with error checking
- **Property Management Patterns** — Read, write, read all properties
- **Error Handling Patterns** — Return value checking, feature data access (AccessSelections), COM exception handling, graceful degradation
- **Interop Configuration Patterns** — NuGet PIAs vs. COM type libraries, "Embed Interop Types" = False
- **Batch Processing Patterns** — Progress reporting, early exit on critical errors
- **Event Handling Patterns** — Document event attachment, handler cleanup
- **Performance Patterns** — Suppress redraws, lightweight loading, in-process vs. out-of-process decision
- **Logging Patterns** — Structured logging with Serilog, return value logging during development

Use this as a copy-paste reference when writing new code.

---

### [Best Practices](./best-practices.md)

Consolidated best practices organized by topic. Covers what to do and why.

Topics covered:
- Project Setup & Configuration (NuGet PIAs, .NET targeting, project structure)
- Connection & Initialization (connection pattern selection, null handling, type validation)
- Code Organization (separating API from business logic, wrapper interfaces, dependency injection)
- Error Handling (return value checking, Remarks section, graceful degradation)
- Document Operations (safe open/close, type mismatch handling, title vs. path)
- Feature & Geometry Operations (AccessSelections protocol, suppression checking, in-process vs. out-of-process)
- Properties & Metadata (existence check, batch operations, validation before save)
- Assembly Operations (lightweight vs. resolved, component iteration, suppress/unsuppress safely)
- Performance Optimization (suppress redraws, silent mode, minimize I/O, Document Manager API)
- Event Handling (detach handlers on close, avoid blocking in handlers, return values)
- Deployment & Distribution (add-in checklist, standalone app checklist)
- Testing Strategies (validate in VBA first, unit test isolation, multi-version testing)
- Versioning & Compatibility (use latest method versions, document minimum requirements)
- Debugging Tips (logging, macro recorder, common error messages)

---

### [Anti-Patterns](./anti-patterns.md)

18 documented anti-patterns — what goes wrong, why, and how to fix it.

Sections:
- **.NET Interop Configuration** (3 anti-patterns)
  - "Embed Interop Types" = True
  - Referencing COM type libraries from installation directory
  - Multiple COM type conflicts
- **Connection & Session Management** (3 anti-patterns)
  - Marshal.GetActiveObject without try-catch
  - Activator.CreateInstance for existing instances
  - Not handling null ActiveDoc
- **Document Operations** (3 anti-patterns)
  - Not checking OpenDoc6 return value
  - Not casting to specific document type
  - Not closing documents after processing
- **Feature & Property Operations** (3 anti-patterns)
  - Not calling AccessSelections before reading feature data
  - Assuming property exists without checking
  - Not validating property values before save
- **Performance & Scale** (3 anti-patterns)
  - Out-of-process geometry operations
  - Screen redraws during bulk operations
  - Loading large assemblies fully resolved
- **Documentation & Debugging** (2 anti-patterns)
  - Ignoring the Remarks section
  - Not logging API return values
- **Testing & Deployment** (3 anti-patterns)
  - Testing only with specific files
  - Not testing on clean machine
  - Hardcoding SOLIDWORKS installation path
- **Error Handling** (2 anti-patterns)
  - Empty catch blocks
  - Blocking save on validation errors

**Top 8 anti-patterns by impact:**

| Anti-Pattern | Impact |
|---|---|
| Embed Interop Types = True | Runtime crashes, type cast failures |
| Marshal.GetActiveObject without try-catch | Unhandled exceptions in automation |
| Not checking OpenDoc6 return | Null reference errors silently |
| Not calling AccessSelections | Wrong feature parameter values |
| Not closing documents | Memory leaks in batch processing |
| Geometry operations out-of-process | 100x slower than add-in |
| Not reading Remarks section | Silent failures from missed preconditions |
| Ignoring return codes | Blind to all failures |

---

## How to Use These Documents

**Starting a new project:** Read [Best Practices](./best-practices.md) — Project Setup section first.

**Writing connection code:** Copy from [Patterns Library](./patterns-library.md) — Connection Patterns section.

**Debugging a problem:** Check [Anti-Patterns](./anti-patterns.md) — find the section matching your symptom.

**Code review:** Scan [Anti-Patterns](./anti-patterns.md) summary table to verify none are present.

**Writing batch processing:** Copy from [Patterns Library](./patterns-library.md) — Batch Processing and Performance Patterns sections.
