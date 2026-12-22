---
title: "Geometry Interfaces: IBody2, IFace2, IEdge"
type: api-card
layer: B
tasks: [geometry-interfaces, geometry, api-card]
confidence: medium
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Geometry Interfaces: IBody2, IFace2, IEdge

**Namespace:** SolidWorks.Interop.sldworks
**Inheritance:** Geometry base objects (COM)
**Category:** Geometry
**Confidence:** MEDIUM — confirm parameter types against official API Help before production use

## Overview

SOLIDWORKS represents solid geometry through a three-level hierarchy: bodies contain faces, and faces contain edges. The three core interfaces are `IBody2` (a solid, sheet, or wire body), `IFace2` (a topological face bounding a body), and `IEdge` (a topological edge shared by two faces). Understanding this hierarchy is fundamental to any geometry interrogation, mass properties analysis, or automated manufacturing inspection.

All geometry queries should run in-process (add-in). Out-of-process access incurs 10–100x overhead due to COM marshaling of large coordinate arrays across process boundaries.

---

## IBody2

`IBody2` is the top-level geometry container. A part document typically holds one or more solid bodies, sheet bodies, or wire bodies.

### Access

```csharp
// From IPartDoc — bodyType: swSolidBody=0, swSheetBody=1, swWireBody=2
object[] bodies = (object[])partDoc.GetBodies2((int)swBodyType_e.swSolidBody, visibleOnly: true);
IBody2 swBody = (IBody2)bodies[0];
```

### Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| `GetFaceCount()` | int | Returns number of faces on the body |
| `GetFaces()` | object[] | Returns all IFace2 objects on the body |
| `GetEdgeCount()` | int | Returns total number of edges on the body |
| `GetEdges()` | object[] | Returns all IEdge objects on the body |
| `GetMassProperties(int nCalcType)` | double[] | Returns mass properties array (see below) |
| `IsSheetBody()` | bool | Returns true if this is a sheet (surface) body |

#### GetMassProperties Return Array

Index positions in the returned `double[]`:

| Index | Value |
|-------|-------|
| 0 | Mass (kg) |
| 1 | Volume (m³) |
| 2 | Surface area (m²) |
| 3–5 | Center of mass: Cx, Cy, Cz (m) |
| 6–8 | Moments of inertia: Ixx, Iyy, Izz (kg·m²) |
| 9–11 | Products of inertia: Ixy, Ixz, Iyz (kg·m²) |
| 12–14 | Principal moments: Px, Py, Pz (kg·m²) |

### Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| `Name` | string | Read/Write | Body name as shown in the Feature Manager |
| `Visible` | bool | Read/Write | Whether the body is visible in the viewport |

### Code Example — Iterate Bodies and Print Face Count

```csharp
ISldWorks swApp = GetSolidWorksInstance();
IPartDoc swPart = (IPartDoc)swApp.ActiveDoc;

object[] bodies = (object[])swPart.GetBodies2((int)swBodyType_e.swSolidBody, true);

if (bodies == null)
{
    Console.WriteLine("No solid bodies found.");
    return;
}

foreach (object bodyObj in bodies)
{
    IBody2 swBody = (IBody2)bodyObj;
    int faceCount = swBody.GetFaceCount();
    Console.WriteLine($"Body: {swBody.Name} | Faces: {faceCount} | Sheet: {swBody.IsSheetBody()}");
}
```

---

## IFace2

`IFace2` represents a single topological face — a bounded region of a surface. Every solid body face has an underlying parametric surface (plane, cylinder, cone, sphere, NURBS, etc.) accessible via `GetSurface()`.

### Access

```csharp
// From IBody2
object[] faces = (object[])swBody.GetFaces();
IFace2 swFace = (IFace2)faces[0];

// From ISelectionMgr (user selection)
ISelectionMgr selMgr = (ISelectionMgr)swDoc.SelectionManager;
IFace2 selectedFace = (IFace2)selMgr.GetSelectedObject6(1, -1);
```

### Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| `GetArea()` | double | Face area in m² |
| `GetNormal()` | double[] | Unit normal vector `[nx, ny, nz]` at face centroid |
| `GetEdges()` | object[] | Returns all IEdge objects bounding this face |
| `IsPlanar()` | bool | Returns true if the underlying surface is a plane |
| `GetSurface()` | ISurface | Returns the underlying parametric surface object |

### Key Properties

| Property | Type | Access | Description |
|----------|------|--------|-------------|
| `MaterialPropertyValues` | double[] | Read/Write | Visual appearance: `[R, G, B, ambient, diffuse, specular, shininess, transparency, emission]` (R/G/B in 0–1 range) |

### Code Example — Find All Planar Faces

```csharp
IBody2 swBody = GetTargetBody(); // obtain IBody2 by preferred method

object[] faces = (object[])swBody.GetFaces();

if (faces == null) return;

int planarCount = 0;
foreach (object faceObj in faces)
{
    IFace2 swFace = (IFace2)faceObj;

    if (swFace.IsPlanar())
    {
        double areaMm2 = swFace.GetArea() * 1e6; // convert m² to mm²
        double[] normal = (double[])swFace.GetNormal();
        Console.WriteLine($"Planar face | Area: {areaMm2:F2} mm² | Normal: ({normal[0]:F3}, {normal[1]:F3}, {normal[2]:F3})");
        planarCount++;
    }
}

Console.WriteLine($"Total planar faces: {planarCount} of {faces.Length}");
```

---

## IEdge

`IEdge` represents a topological edge — the intersection boundary between two adjacent faces. Each edge references an underlying `ICurve` (line, arc, spline, etc.) and is bounded by start and end vertices.

### Access

```csharp
// From IFace2
object[] faceEdges = (object[])swFace.GetEdges();
IEdge swEdge = (IEdge)faceEdges[0];

// From IBody2 (all edges on body)
object[] bodyEdges = (object[])swBody.GetEdges();
```

### Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| `GetLength()` | double | Edge length in meters |
| `GetCurve()` | ICurve | Returns the underlying parametric curve |
| `GetStartVertex()` | IVertex | Returns the start vertex of the edge |
| `GetEndVertex()` | IVertex | Returns the end vertex of the edge |
| `GetTessellation(double[] params)` | object | Returns tessellated point array for display/export |

#### ICurve.GetCurveParams2() — Curve Type Values

After calling `swEdge.GetCurve()`, use `GetCurveParams2()` to determine curve geometry:

| Return Value | Curve Type |
|-------------|------------|
| 0 | Line |
| 1 | Arc (circle or arc) |
| 2 | Ellipse |
| 3 | Intersection curve |
| 4 | B-spline / NURBS |

### Code Example — Measure Total Edge Length of a Body

```csharp
IBody2 swBody = GetTargetBody(); // obtain IBody2 by preferred method

object[] edges = (object[])swBody.GetEdges();

if (edges == null)
{
    Console.WriteLine("No edges found.");
    return;
}

double totalLengthMm = 0.0;
foreach (object edgeObj in edges)
{
    IEdge swEdge = (IEdge)edgeObj;
    totalLengthMm += swEdge.GetLength() * 1000.0; // convert m to mm
}

Console.WriteLine($"Total edge count: {edges.Length}");
Console.WriteLine($"Total edge length: {totalLengthMm:F2} mm");
```

---

## Why In-Process Matters

All geometry operations (GetFaces, GetEdges, GetNormal, GetArea, GetMassProperties) involve large double arrays marshaled between the SOLIDWORKS process and the calling code. When running out-of-process (standalone executable via COM automation), every array transfer crosses a process boundary through COM marshaling — adding roughly 10–100x latency per call compared to an in-process add-in.

For any loop that touches hundreds or thousands of faces/edges, out-of-process access will produce unacceptable runtimes. Geometry interrogation code belongs in an add-in.

---

## Important Notes

- `GetFaces()` and `GetEdges()` return `object[]` that must be individually cast to `IFace2` and `IEdge` respectively — null-check before iteration
- `GetArea()` and `GetLength()` return SI units (m², m) — multiply by `1e6` or `1000` to convert to mm² or mm for display
- `GetNormal()` returns the outward-facing normal; direction depends on model geometry and face orientation
- `GetMassProperties()` requires an assigned material to return meaningful mass values; volume and surface area are always available regardless of material
- `IsPlanar()` is a fast topology query — prefer it over `GetSurface()` type checking when only planarity is needed
- `ICurve` obtained from `GetCurve()` is a transient object — do not store references across regenerations

---

## Related Classes

- [IModelDoc2](../document-management/IModelDoc2.md) — Parent document; cast to IPartDoc to access bodies
- [IFeature](../features/IFeature.md) — Feature Manager entry that may own a body
- ISurface — Underlying parametric surface for IFace2
- ICurve — Underlying parametric curve for IEdge
- IVertex — Endpoint of an IEdge

## See Also

- SOLIDWORKS API Help — IBody2 Interface, IFace2 Interface, IEdge Interface
- Phase 2 Baseline — Geometry & Topology category
- Pattern reference — Body/Face/Edge Traversal
