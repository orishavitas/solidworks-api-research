# Batch Material Assignment Design

## Intent

Extend SwClaudeReview so a user can assign materials across an active part, assembly, and nested subassemblies in one reviewed batch. The batch must discover each unique part/configuration, open unloaded parts when necessary, and never silently invent, overwrite, or skip a material.

## Source precedence

For each part/configuration, the batch collects a material request in this order:

1. The configuration-specific `Material` custom property, then the document-level property.
2. Notes from a same-stem `.slddrw` drawing, opened silently only when it is not already open.
3. No request, which is an unresolved row for user action.

The batch resolves text only against the material databases configured in SOLIDWORKS. It does not use AI or a global prompt to infer a material for every component.

## Review and apply contract

The batch dialog shows one row per unique part/configuration with its file, configuration, source text, proposed exact material, and status. A matching row starts selected. An unresolved row starts unselected; leaving it unselected explicitly approves a skip for this run. The user may type an exact material request, select the row, and re-resolve it before applying.

Before any model changes, the batch validates every selected row. If any selected row is unknown or ambiguous, no rows are applied. After confirmation, the add-in calls `IPartDoc.SetMaterialPropertyName2` for each selected part configuration, reads the assignment back, rebuilds the part, and writes the `Material` custom property at the matching configuration scope.

## Boundaries

- Assemblies and subassemblies are traversal containers, not material targets.
- Components are deduplicated by normalized part path and referenced configuration.
- Suppressed, virtual, missing, or non-part components are reported as skipped, never opened or changed.
- The batch does not close a document that the user already had open.
- A standalone VBA macro is out of scope for this pass; the richer review/skip workflow belongs in the task-pane plugin.

## Live acceptance criteria

1. A saved assembly with nested subassembly finds each unique resolved part/configuration once.
2. A loaded or silently opened part with a resolvable custom property or drawing note receives the expected material.
3. An unknown material remains unchanged until the user manually types a resolvable value or leaves it unselected.
4. A mix of valid and invalid selected rows changes no parts until all selected rows validate.
