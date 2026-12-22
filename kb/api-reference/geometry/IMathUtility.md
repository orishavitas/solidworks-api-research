---
title: "IMathUtility"
type: api-card
layer: B
interface: IMathUtility
tasks: [math-utility, geometry, api-card]
confidence: medium
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# IMathUtility

**Namespace:** SolidWorks.Interop.sldworks
**Category:** Geometry / Math
**Confidence:** MEDIUM — core members confirmed from community examples; validate against official API Help

## Overview

`IMathUtility` provides 3D mathematical operations for SOLIDWORKS API work: creating points and vectors, composing transforms, converting between coordinate systems, and performing vector arithmetic. Essential for any code that computes positions, directions, or transforms in 3D space.

Accessed via `ISldWorks.GetMathUtility()` — one instance per session is sufficient.

## Access Pattern

```csharp
ISldWorks swApp = /* get app */;
IMathUtility mathUtil = (IMathUtility)swApp.GetMathUtility();
```

## Key Methods

| Method | Return Type | Description |
|--------|-------------|-------------|
| `CreatePoint(double[] data)` | IMathPoint | Creates a 3D point from `[x, y, z]` array (meters) |
| `CreateVector(double[] data)` | IMathVector | Creates a 3D vector from `[x, y, z]` array |
| `CreateTransform(object data)` | IMathTransform | Creates a transform from 16-element double array |
| `CreateTransformRotateAxis(IMathPoint origin, IMathVector axis, double angle)` | IMathTransform | Creates rotation transform around an axis through a point |

### IMathPoint Methods
| Method | Return Type | Description |
|--------|-------------|-------------|
| `ArrayData` | double[] | Returns `[x, y, z]` in meters |
| `AddVector(IMathVector vec)` | IMathPoint | Translates point by vector; returns new point |
| `MultiplyTransform(IMathTransform xform)` | IMathPoint | Applies transform to point; returns new point |

### IMathVector Methods
| Method | Return Type | Description |
|--------|-------------|-------------|
| `ArrayData` | double[] | Returns `[x, y, z]` direction components |
| `GetLength()` | double | Vector magnitude |
| `Normalise()` | IMathVector | Returns unit vector (length = 1) |
| `Scale(double factor)` | IMathVector | Returns scaled vector |
| `AddVector(IMathVector vec)` | IMathVector | Vector addition |
| `Cross(IMathVector vec)` | IMathVector | Cross product |
| `Dot(IMathVector vec)` | double | Dot product |
| `MultiplyTransform(IMathTransform xform)` | IMathVector | Transforms direction vector |

### IMathTransform Methods
| Method | Return Type | Description |
|--------|-------------|-------------|
| `ArrayData` | double[] | 16-element matrix: `[R00..R22, Tx, Ty, Tz, scale, 0, 0, 0]` |
| `Multiply(IMathTransform xform)` | IMathTransform | Composes two transforms |
| `Inverse()` | IMathTransform | Returns inverse transform |
| `GetXAxis()` | IMathVector | Local X axis direction in world space |
| `GetYAxis()` | IMathVector | Local Y axis direction in world space |
| `GetZAxis()` | IMathVector | Local Z axis direction in world space |
| `GetOrigin()` | IMathPoint | Transform origin point |

## Code Examples

### Create Points and Vectors
```csharp
IMathUtility mathUtil = (IMathUtility)swApp.GetMathUtility();

// Create a point at (50mm, 25mm, 0)
IMathPoint pt = (IMathPoint)mathUtil.CreatePoint(new double[] { 0.05, 0.025, 0 });
double[] coords = (double[])pt.ArrayData;
Console.WriteLine($"Point: ({coords[0]*1000:F2}, {coords[1]*1000:F2}, {coords[2]*1000:F2}) mm");

// Create a unit vector pointing in +Z direction
IMathVector zAxis = (IMathVector)mathUtil.CreateVector(new double[] { 0, 0, 1 });
Console.WriteLine($"Vector length: {zAxis.GetLength()}");  // 1.0

// Translate point by vector (move 10mm in Z)
IMathVector offset = (IMathVector)mathUtil.CreateVector(new double[] { 0, 0, 0.010 });
IMathPoint pt2 = (IMathPoint)pt.AddVector(offset);
```

### Extract Component Position from Transform
```csharp
// Get a component's position in assembly world space
IComponent2 comp = /* from GetComponents */;
IMathTransform xform = (IMathTransform)comp.GetTransform2();

if (xform != null)
{
    IMathPoint origin = (IMathPoint)xform.GetOrigin();
    double[] pos = (double[])origin.ArrayData;
    Console.WriteLine($"Component origin: ({pos[0]*1000:F2}, {pos[1]*1000:F2}, {pos[2]*1000:F2}) mm");

    IMathVector xDir = (IMathVector)xform.GetXAxis();
    IMathVector yDir = (IMathVector)xform.GetYAxis();
    IMathVector zDir = (IMathVector)xform.GetZAxis();
    Console.WriteLine($"X axis: ({((double[])xDir.ArrayData)[0]:F3}, ...)");
}
```

### Rotation Transform Around Axis
```csharp
IMathUtility mu = (IMathUtility)swApp.GetMathUtility();

// Rotate 45 degrees around Z axis at origin
IMathPoint origin = (IMathPoint)mu.CreatePoint(new double[] { 0, 0, 0 });
IMathVector zAxis  = (IMathVector)mu.CreateVector(new double[] { 0, 0, 1 });
double angle45Rad  = Math.PI / 4;

IMathTransform rotXform = (IMathTransform)mu.CreateTransformRotateAxis(origin, zAxis, angle45Rad);

// Apply to a point
IMathPoint pt = (IMathPoint)mu.CreatePoint(new double[] { 0.1, 0, 0 });  // 100mm on X
IMathPoint rotated = (IMathPoint)pt.MultiplyTransform(rotXform);
double[] r = (double[])rotated.ArrayData;
Console.WriteLine($"Rotated: ({r[0]*1000:F2}, {r[1]*1000:F2}) mm");  // ~70.7, ~70.7
```

### Compute Distance Between Two Component Origins
```csharp
IMathUtility mu = (IMathUtility)swApp.GetMathUtility();

IMathPoint GetOrigin(IComponent2 c)
{
    var xf = (IMathTransform)c.GetTransform2();
    return xf != null ? (IMathPoint)xf.GetOrigin() : null;
}

IMathPoint p1 = GetOrigin(comp1);
IMathPoint p2 = GetOrigin(comp2);
if (p1 == null || p2 == null) return;

double[] a = (double[])p1.ArrayData;
double[] b = (double[])p2.ArrayData;
double dist = Math.Sqrt(
    Math.Pow(b[0]-a[0], 2) +
    Math.Pow(b[1]-a[1], 2) +
    Math.Pow(b[2]-a[2], 2));
Console.WriteLine($"Distance: {dist*1000:F2} mm");
```

## Transform ArrayData Layout

`IMathTransform.ArrayData` returns `double[16]`:

```
Index:  0  1  2    <- rotation row 0 (X axis of local frame in world)
        3  4  5    <- rotation row 1 (Y axis)
        6  7  8    <- rotation row 2 (Z axis)
        9  10 11   <- translation (Tx, Ty, Tz) in meters
        12         <- scale (usually 1.0)
        13 14 15   <- unused (0, 0, 0)
```

## Common Pitfalls

- **Problem:** Vector operations produce unexpected results
  - **Fix:** All coordinates and lengths are in **meters**. A 100mm offset is `0.1`, not `100`.

- **Problem:** `CreateTransformRotateAxis` rotates around wrong center
  - **Fix:** The `origin` parameter is the pivot point of rotation. Pass the component's origin or face centroid — not `(0,0,0)` unless you want to rotate around the assembly origin.

- **Problem:** `Normalise()` returns null or zero-length vector
  - **Fix:** Cannot normalize a zero-length vector. Always check `GetLength() > 1e-10` before normalizing.

- **Problem:** Composing transforms gives wrong result
  - **Fix:** Transform composition is not commutative. `A.Multiply(B)` ≠ `B.Multiply(A)`. Apply transforms right-to-left (innermost first).

## Related Classes

- [IComponent2](../assemblies/IComponent2.md) — `GetTransform2()` returns IMathTransform
- [IFace2](./geometry-interfaces.md) — `GetNormal()` returns double[] that can be wrapped in IMathVector

## See Also

- SOLIDWORKS API Help — MathUtility Object, MathPoint Object, MathVector Object, MathTransform Object
- Workflow: [high-performance-geometry](../../workflows/advanced/high-performance-geometry.md)
