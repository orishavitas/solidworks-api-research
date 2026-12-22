---
title: "Geometry API Reference"
type: api-card
layer: B
tasks: [readme, geometry, api-card]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Geometry API Reference

This section covers the core SOLIDWORKS geometry interfaces used for body, face, and edge interrogation.

## Interfaces

| Interface | Description | File |
|-----------|-------------|------|
| `IBody2` | Solid, sheet, or wire body; top-level geometry container | [geometry-interfaces.md](./geometry-interfaces.md#ibody2) |
| `IFace2` | Topological face bounding a body; provides area, normal, surface access | [geometry-interfaces.md](./geometry-interfaces.md#iface2) |
| `IEdge` | Topological edge between two faces; provides length, curve, vertex access | [geometry-interfaces.md](./geometry-interfaces.md#iedge) |

## Overview

These three interfaces form a hierarchy:

```
IBody2
  └── IFace2 (via GetFaces())
        └── IEdge (via GetEdges())
              └── IVertex (via GetStartVertex() / GetEndVertex())
```

All geometry operations should run in-process (add-in) to avoid 10–100x COM marshaling overhead.

Full documentation: [geometry-interfaces.md](./geometry-interfaces.md)
