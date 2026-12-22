# Batch Material Assignment Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add a reviewed batch action that assigns exact SOLIDWORKS materials to every eligible part/configuration under the active part or assembly.

**Architecture:** A batch service discovers unique part/configuration records, gathers only component-local material text, and resolves it through the existing database catalog. A WinForms review dialog owns user selection, manual material entry, and skip approval; the service validates all selected rows before using the existing physical-material writer.

**Tech Stack:** C# 7.3, .NET Framework 4.7.2, WinForms, installed SOLIDWORKS 29.5.1.1 COM interop, existing console smoke tests.

**Spec:** `docs/superpowers/specs/2026-11-02-batch-material-assignment-design.md`

## Global Constraints

- All SOLIDWORKS COM calls run on the add-in UI thread.
- Cast COM return values explicitly and null-check unloaded/suppressed components.
- Use configured `.sldmat` databases only; no AI material inference or automatic fallback.
- Do not modify assemblies/subassemblies, virtual components, suppressed components, or missing files.
- Selected batch rows must all validate before any part is changed.
- Do not commit or stage the broad pre-existing untracked plugin tree without explicit user authorization.

## Review Focus

- Duplicate components at the same part/configuration must produce one row and one assignment.
- The same part at two referenced configurations must produce separate rows.
- Unknown or ambiguous selected rows must prevent all writes.
- An unresolved unselected row must remain untouched and be reported as skipped.
- A drawing with multiple notes must preserve the material callout for resolution.

---

### Task 1: Batch discovery and source collection

**Files:**
- Create: `solidworks-plugin/SwClaudeReview/src/BatchMaterialAssignmentService.cs`
- Modify: `solidworks-plugin/SwClaudeReview.Tests/Program.cs`
- Modify: `solidworks-plugin/SwClaudeReview/SwClaudeReview.csproj`

**Interfaces:**
- Produces `BatchMaterialItem`, `BatchMaterialStatus`, and `BatchMaterialAssignmentService.BuildUniqueKeys(IEnumerable<BatchMaterialItem>)`.
- Consumes `MaterialRequestResolver.Resolve` and `DrawingMaterialSource.ReadNotes`.

- [x] Write failing smoke tests proving duplicate part/configuration records collapse and different configurations remain distinct.
- [x] Run the smoke project and verify failure because batch types do not exist.
- [x] Implement the item model and pure key de-duplication helper; add COM discovery that walks an active part or `IAssemblyDoc.GetComponents(false)`, opens unloaded saved parts silently, and records component-local property/drawing sources.
- [x] Run the smoke suite and verify the new discovery tests pass.

### Task 2: Validate selected rows before writes

**Files:**
- Modify: `solidworks-plugin/SwClaudeReview/src/BatchMaterialAssignmentService.cs`
- Modify: `solidworks-plugin/SwClaudeReview/src/MaterialAssignmentService.cs`
- Modify: `solidworks-plugin/SwClaudeReview.Tests/Program.cs`

**Interfaces:**
- Produces `BatchValidationResult BatchMaterialAssignmentService.ValidateSelected(IEnumerable<BatchMaterialItem>, IEnumerable<MaterialDefinition>)`.
- Consumes `MaterialAssignmentService.Apply(IPartDoc, IModelDoc2, MaterialDefinition)` only after validation succeeds.

- [x] Write failing smoke tests for manual resolution, approved skip, and all-or-nothing rejection of a selected unknown material.
- [x] Run the smoke project and verify failure because validation does not exist.
- [x] Implement validation and configuration-scoped custom-property synchronization; retain each selected resolved definition for the apply phase.
- [x] Run the smoke suite and verify all validation tests pass.

### Task 3: Batch review dialog and task-pane action

**Files:**
- Create: `solidworks-plugin/SwClaudeReview/src/BatchMaterialAssignmentDialog.cs`
- Modify: `solidworks-plugin/SwClaudeReview/src/ReviewPanel.cs`
- Modify: `solidworks-plugin/SwClaudeReview/SwClaudeReview.csproj`
- Modify: `solidworks-plugin/SwClaudeReview.Tests/Program.cs`

**Interfaces:**
- Produces `BatchMaterialAssignmentDialog` with editable request text and per-row Apply selection.
- Adds `ReviewMode.BatchAssignMaterials` and a `Batch Assign Materials` button.

- [x] Write a failing smoke test for a selected manual entry being re-resolved before apply.
- [x] Run the smoke project and verify the expected failure.
- [x] Implement the dialog and button flow: discover, review, validate all selected rows, display errors without writes, then apply and report assigned/skipped counts.
- [x] Run a temporary-output Release build and full smoke suite.

### Task 4: Record and live-gate the batch workflow

**Files:**
- Modify: `solidworks-plugin/PLAN.md`
- Modify: `solidworks-plugin/TASKS.md`
- Modify: `CODEX_HANDOFF.md`
- Modify: `CLAUDE.md`
- Modify: `TODO.md`
- Modify: `CHANGELOG.md`

- [x] Record source behavior, validation evidence, and the pending live test in both Codex- and Claude-visible status sources.
- [x] Run `python -m graphify update .` after code modifications.
- [ ] After SOLIDWORKS is closed, run the normal Release build and live-test the four acceptance criteria from the spec.
