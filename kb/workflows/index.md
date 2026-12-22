---
title: "Workflows — Navigation"
type: workflow
layer: B
tasks: [index, workflows, workflow]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Workflows — Navigation

**11 workflow guides** across 3 complexity levels
**Last Updated:** 2026-03-26

Workflow guides go beyond individual recipes. They cover architecture decisions, step-by-step implementation sequences, error handling strategies, and testing checklists for complete, production-ready automation solutions.

---

## Decision Guide: Which Workflow Do You Need?

Answer these questions to find your starting point:

**Is this a one-time task or recurring automation?**
- One-time → Start with a VBA macro (see [Getting Started](../getting-started.md))
- Recurring → Continue below

**Does it process multiple files?**
- Yes → [Batch File Processor](./simple/batch-file-processor.md) (simplest) or [Drawing-to-PDF Exporter](./simple/drawing-pdf-exporter.md) (for PDFs)
- No → Jump to feature-specific workflows

**Does it need a UI inside SOLIDWORKS?**
- Yes → [Add-in Development Workflow](./intermediate/addin-development-workflow.md)
- No → Standalone application (see [Standalone App Architecture](./intermediate/standalone-app-architecture.md))

**Does it need to react to user actions in real time?**
- Yes → [Event-Driven Automation](./intermediate/event-driven-automation.md)
- No → Standalone batch processing

**Does it need to sync with an external system?**
- Yes → [ERP Integration Pattern](./intermediate/erp-integration-pattern.md)

**Does it involve complex geometry calculations?**
- Yes → [High-Performance Geometry](./advanced/high-performance-geometry.md) (requires add-in)

**Does it need to run multiple SOLIDWORKS instances in parallel?**
- Yes → [Multi-Session Management](./advanced/multi-session-management.md)

---

## Simple Workflows (2-3 hours each)

Start here if you are new to SOLIDWORKS automation.

### [Batch File Processor](./simple/batch-file-processor.md)

**Use when:** You need to apply the same operation to many SOLIDWORKS files
**Implementation time:** 2-3 hours
**Approach:** Standalone C# console app

Architecture:
```
File List → Connect to SOLIDWORKS → For each file: Open → Process → Close → Log → Summary
```

Covers: file list building, ROT connection, open/process/close loop, error recovery, progress reporting, summary stats.

Related recipes: [connect-csharp-standalone](../cookbook/connection-setup/connect-csharp-standalone.md), [open-save-document](../cookbook/document-management/open-save-document.md)

---

### [Drawing-to-PDF Batch Exporter](./simple/drawing-pdf-exporter.md)

**Use when:** You need to batch convert SOLIDWORKS drawings to PDF
**Implementation time:** 2-3 hours
**Approach:** Standalone C# console app

Architecture:
```
Drawing Folder → Connect to SOLIDWORKS → For each .SLDDRW: Open → SaveAs PDF → Close → Log
```

Covers: folder scanning for drawings, multi-sheet PDF handling, output path management, error recovery.

Related recipes: [batch-export-pdf](../cookbook/document-management/batch-export-pdf.md)

---

### [Property Reader-Writer](./simple/property-reader-writer.md)

**Use when:** You need to read, write, or validate custom properties across many files
**Implementation time:** 1-2 hours
**Approach:** Standalone C# console app

Architecture:
```
Source (files/spreadsheet) → Connect to SOLIDWORKS → For each file: Open → Read/Write properties → Save → Log changes
```

Covers: property reading/writing patterns, validation logic, bulk update with audit trail.

Related recipes: [get-set-custom-properties](../cookbook/document-management/get-set-custom-properties.md)

---

## Intermediate Workflows (6-15 hours each)

Requires understanding of basic patterns. Read at least one Simple workflow first.

### [Add-in Development Workflow](./intermediate/addin-development-workflow.md)

**Use when:** Building custom tools with UI integration inside SOLIDWORKS
**Implementation time:** 10-15 hours
**Approach:** COM DLL add-in (in-process)

Architecture:
```
Class Library → ISwAddin → ConnectToSW → [UI setup] → [Event handlers] → Business logic
```

Covers: project setup, COM registration, ConnectToSW/DisconnectFromSW lifecycle, CommandManager buttons, PropertyManager pages, event wiring, deployment.

Related recipes: [basic-addin-skeleton](../cookbook/add-ins/basic-addin-skeleton.md)
Related API: [ISwAddin](../api-reference/add-ins/ISwAddin.md), [ICommandManager](../api-reference/add-ins/ICommandManager.md), [IPropertyManagerPage2](../api-reference/add-ins/IPropertyManagerPage2.md)

---

### [Assembly Analysis Workflow](./intermediate/assembly-analysis-workflow.md)

**Use when:** Analyzing assembly structure, extracting BOMs, or performing component-level operations
**Implementation time:** 6-10 hours
**Approach:** Standalone C# app (lightweight loading)

Architecture:
```
Assembly file → Open lightweight → Traverse component tree → Analyze/collect data → Output report
```

Covers: lightweight vs. resolved loading, recursive tree traversal, BOM data aggregation, component filtering.

Related recipes: [get-components](../cookbook/assemblies/get-components.md), [navigate-assembly-tree](../cookbook/assemblies/navigate-assembly-tree.md)
Related API: [IAssemblyDoc](../api-reference/document-management/IAssemblyDoc.md), [IComponent2](../api-reference/assemblies/IComponent2.md)

---

### [ERP Integration Pattern](./intermediate/erp-integration-pattern.md)

**Use when:** Syncing SOLIDWORKS custom properties with ERP, PLM, or database systems
**Implementation time:** 8-12 hours
**Approach:** Standalone C# service or scheduled task

Architecture:
```
ERP/Database → Read pending updates → Open SOLIDWORKS files → Write properties → Confirm sync → Log
```

Covers: two-way sync patterns, conflict detection, transaction-safe property updates, audit logging, retry logic.

Related recipes: [get-set-custom-properties](../cookbook/document-management/get-set-custom-properties.md), [batch-export-step](../cookbook/document-management/batch-export-step.md)

---

### [Event-Driven Automation](./intermediate/event-driven-automation.md)

**Use when:** Reacting automatically to user actions (document open, save, rebuild, close)
**Implementation time:** 6-8 hours
**Approach:** Add-in (required — events need in-process access)

Architecture:
```
Add-in loads → Subscribe to application events → On event: validate/log/update → Detach on close
```

Covers: application-level events, document-level events, event handler lifecycle, avoiding blocking in handlers.

Related API: [ISwAddin](../api-reference/add-ins/ISwAddin.md)

---

### [Standalone App Architecture](./intermediate/standalone-app-architecture.md)

**Use when:** Building a full standalone application for long-term use and distribution
**Implementation time:** 8-12 hours
**Approach:** C# WinForms or WPF application

Architecture:
```
Application shell → Connection layer → Document service → Business logic → UI → Logging
```

Covers: layered architecture, dependency injection, connection management, background processing, configuration, deployment packaging.

Related recipes: [connect-csharp-standalone](../cookbook/connection-setup/connect-csharp-standalone.md), [project-setup-dotnet](../cookbook/connection-setup/project-setup-dotnet.md)

---

## Advanced Workflows (12-30 hours each)

These require solid C# experience and familiarity with SOLIDWORKS architecture. Read the relevant intermediate workflows first.

### [Custom Macro Feature](./advanced/custom-macro-feature.md)

**Use when:** Creating parametric custom features that appear natively in the Feature Manager tree
**Implementation time:** 16-24 hours
**Approach:** COM add-in with ISwFeatureMgr

Architecture:
```
Add-in → Register macro feature → User inserts feature → OnRegen callback → Generate geometry → Feature appears in tree
```

Covers: ISwFeatureMgr registration, rebuild callbacks (OnParamChange, OnRegen, OnEdit, OnDelete), parameter persistence, body generation.

Note: Strongly recommend using SwEx framework for this; pure API implementation is very complex.

---

### [High-Performance Geometry Operations](./advanced/high-performance-geometry.md)

**Use when:** Performing geometry analysis (face indexing, distance calculations, heat mapping, topology queries) at scale
**Implementation time:** 20-30 hours
**Approach:** Add-in (required — out-of-process geometry is 100x slower)

Architecture:
```
Add-in (in-process) → Access body/face/edge collections → Analysis engine → Results visualization
```

Covers: body/face/edge iteration, geometric analysis algorithms, performance optimization techniques, result display via custom rendering.

Related API: [IModelDocExtension](../api-reference/document-management/IModelDocExtension.md)

---

### [Multi-Session Management](./advanced/multi-session-management.md)

**Use when:** Coordinating multiple SOLIDWORKS instances for parallel processing
**Implementation time:** 12-18 hours
**Approach:** Master controller C# application + multiple SOLIDWORKS instances

Architecture:
```
Master controller → ROT enumeration → Assign files to instances → Parallel processing → Aggregate results
```

Covers: ROT enumeration to find all instances, instance identification, workload distribution, result aggregation, resource conflict prevention.

---

## Workflow Selection Summary

| Your Goal | Recommended Workflow | Time |
|---|---|---|
| Process many files with the same operation | [Batch File Processor](./simple/batch-file-processor.md) | 2-3 hrs |
| Export all drawings to PDF | [Drawing-to-PDF Exporter](./simple/drawing-pdf-exporter.md) | 2-3 hrs |
| Manage properties across files | [Property Reader-Writer](./simple/property-reader-writer.md) | 1-2 hrs |
| Build a SOLIDWORKS toolbar button | [Add-in Development](./intermediate/addin-development-workflow.md) | 10-15 hrs |
| Extract assembly BOM | [Assembly Analysis](./intermediate/assembly-analysis-workflow.md) | 6-10 hrs |
| Sync with ERP/PLM | [ERP Integration](./intermediate/erp-integration-pattern.md) | 8-12 hrs |
| React to save/open events | [Event-Driven Automation](./intermediate/event-driven-automation.md) | 6-8 hrs |
| Build a production desktop app | [Standalone App Architecture](./intermediate/standalone-app-architecture.md) | 8-12 hrs |
| Add a custom parametric feature | [Custom Macro Feature](./advanced/custom-macro-feature.md) | 16-24 hrs |
| Analyze geometry at scale | [High-Performance Geometry](./advanced/high-performance-geometry.md) | 20-30 hrs |
| Parallel processing across instances | [Multi-Session Management](./advanced/multi-session-management.md) | 12-18 hrs |

---

## Related Resources

- [Cookbook](../cookbook/index.md) — individual code recipes for specific tasks
- [Patterns Library](../patterns/patterns-library.md) — reusable code blocks used across workflows
- [Best Practices](../patterns/best-practices.md) — project structure, error handling, performance
- [Anti-Patterns](../patterns/anti-patterns.md) — the 18 most common mistakes
