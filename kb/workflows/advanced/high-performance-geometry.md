---
title: "High-Performance Geometry Operations"
type: workflow
layer: B
tasks: [high-performance-geometry, performance-geometry, advanced, workflow]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# High-Performance Geometry Operations

**Complexity:** Advanced
**Typical Implementation Time:** 20-30 hours
**Use When:** Performing complex geometric calculations, face indexing, heat mapping, or large-scale geometry analysis

## Overview

High-performance geometry operations require in-process execution (add-in), direct access to geometry data structures, and optimization techniques. Key scenarios: distance analysis, face classification, topology queries, and advanced mesh operations.

This workflow covers the geometry data model, access patterns, and optimization strategies to handle large or complex geometries without performance degradation.

## Architecture

```
SOLIDWORKS Document (in-process add-in)
    ↓
Geometry Access
    ├─ Body collection
    ├─ Face iteration
    ├─ Edge/Vertex enumeration
    └─ Surface topology
    ↓
Analysis Engine
    ├─ Distance calculations (Brep trees)
    ├─ Face classification (convexity, planarity)
    ├─ Topology queries
    └─ Mesh generation
    ↓
Results
    ├─ Heat map visualization
    ├─ Face metrics CSV
    └─ Geometry report
```

## Step-by-Step Implementation

### Step 1: Access Geometry from Active Document

**Goal:** Get geometry data from the active part/assembly.

**Key APIs:** `GetBodies2()`, `IBody2`, `IFace2`

```csharp
public class GeometryAccessor
{
    private ISldWorks _swApp;
    private ILog _logger;

    public GeometryAccessor(ISldWorks swApp, ILog logger)
    {
        _swApp = swApp;
        _logger = logger;
    }

    /// <summary>
    /// Get all solid bodies from active document.
    /// </summary>
    public List<IBody2> GetAllBodies()
    {
        var bodies = new List<IBody2>();

        IModelDoc2 swDoc = _swApp.ActiveDoc;
        if (swDoc == null) return bodies;

        try
        {
            switch ((swDocumentTypes_e)swDoc.GetType())
            {
                case swDocumentTypes_e.swDocPART:
                    var partDoc = (IPartDoc)swDoc;
                    object[] bodyArray = (object[])partDoc.GetBodies2(
                        (int)swBodyType_e.swSolidBody, true);

                    if (bodyArray != null)
                    {
                        foreach (IBody2 body in bodyArray)
                        {
                            bodies.Add(body);
                        }
                    }
                    break;

                case swDocumentTypes_e.swDocASSEMBLY:
                    var asmDoc = (IAssemblyDoc)swDoc;
                    object[] comps = (object[])asmDoc.GetComponents(false);

                    if (comps != null)
                    {
                        foreach (IComponent2 comp in comps)
                        {
                            IPartDoc compDoc = (IPartDoc)comp.GetModelDoc();
                            if (compDoc != null)
                            {
                                object[] compBodies = (object[])compDoc.GetBodies2(
                                    (int)swBodyType_e.swSolidBody, true);

                                if (compBodies != null)
                                {
                                    foreach (IBody2 body in compBodies)
                                    {
                                        bodies.Add(body);
                                    }
                                }
                            }
                        }
                    }
                    break;
            }

            _logger.Information($"Found {bodies.Count} bodies");
        }
        catch (Exception ex)
        {
            _logger.Error($"Error accessing geometry: {ex.Message}");
        }

        return bodies;
    }

    /// <summary>
    /// Get all faces from a body.
    /// </summary>
    public List<IFace2> GetFaces(IBody2 body)
    {
        var faces = new List<IFace2>();

        if (body == null) return faces;

        try
        {
            IFace2 face = body.GetFirstFace();
            while (face != null)
            {
                faces.Add(face);
                face = face.GetNextFace();
            }
        }
        catch (Exception ex)
        {
            _logger.Error($"Error iterating faces: {ex.Message}");
        }

        return faces;
    }

    /// <summary>
    /// Get edges from a face.
    /// </summary>
    public List<IEdge> GetEdges(IFace2 face)
    {
        var edges = new List<IEdge>();

        if (face == null) return edges;

        try
        {
            IEdge edge = face.GetFirstEdge();
            while (edge != null)
            {
                edges.Add(edge);
                edge = edge.GetNextEdge();
            }
        }
        catch (Exception ex)
        {
            _logger.Error($"Error iterating edges: {ex.Message}");
        }

        return edges;
    }
}
```

### Step 2: Face Classification

**Goal:** Analyze face properties: area, planarity, curvature, surface type.

**Key APIs:** `IFace2.GetSurfaceParams()`, `IFace2.GetArea()`

```csharp
public class FaceAnalyzer
{
    private ILog _logger;

    public FaceAnalyzer(ILog logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Analyze properties of a single face.
    /// </summary>
    public FaceProperties AnalyzeFace(IFace2 face)
    {
        var props = new FaceProperties();

        try
        {
            props.FaceId = face.GetFaceId();
            props.Area = face.GetArea();

            // Get surface type
            int surfaceType = face.GetSurfaceType();
            props.SurfaceType = (swSurfaceType_e)surfaceType;

            // Get surface parameters (curvature, etc.)
            double[] surfParams = (double[])face.GetSurfaceParams();
            if (surfParams != null && surfParams.Length > 0)
            {
                props.IsPlanar = surfParams[0] == 0;  // First param indicates planarity
            }

            // Get face center (centroid)
            double[] centroid = (double[])face.GetCentroid();
            if (centroid != null && centroid.Length >= 3)
            {
                props.CentroidX = centroid[0];
                props.CentroidY = centroid[1];
                props.CentroidZ = centroid[2];
            }

            // Get normal vector
            double[] normal = (double[])face.GetNormal();
            if (normal != null && normal.Length >= 3)
            {
                props.NormalX = normal[0];
                props.NormalY = normal[1];
                props.NormalZ = normal[2];
            }

            // Count edges (complexity metric)
            IEdge edge = face.GetFirstEdge();
            int edgeCount = 0;
            while (edge != null)
            {
                edgeCount++;
                edge = edge.GetNextEdge();
            }
            props.EdgeCount = edgeCount;

            _logger.Debug($"Analyzed face {props.FaceId}: area={props.Area:F2}, edges={edgeCount}");
        }
        catch (Exception ex)
        {
            _logger.Error($"Error analyzing face: {ex.Message}");
        }

        return props;
    }

    /// <summary>
    /// Classify face by surface type.
    /// </summary>
    public string ClassifyFace(IFace2 face)
    {
        int type = face.GetSurfaceType();

        return (swSurfaceType_e)type switch
        {
            swSurfaceType_e.swSurfacePlane => "Plane",
            swSurfaceType_e.swSurfaceCylinder => "Cylinder",
            swSurfaceType_e.swSurfaceSphere => "Sphere",
            swSurfaceType_e.swSurfaceCone => "Cone",
            swSurfaceType_e.swSurfaceTorus => "Torus",
            swSurfaceType_e.swSurfaceRevolved => "Revolved",
            swSurfaceType_e.swSurfaceExtruded => "Extruded",
            _ => "Other"
        };
    }
}

public class FaceProperties
{
    public int FaceId { get; set; }
    public double Area { get; set; }
    public swSurfaceType_e SurfaceType { get; set; }
    public bool IsPlanar { get; set; }
    public double CentroidX { get; set; }
    public double CentroidY { get; set; }
    public double CentroidZ { get; set; }
    public double NormalX { get; set; }
    public double NormalY { get; set; }
    public double NormalZ { get; set; }
    public int EdgeCount { get; set; }
}
```

### Step 3: Distance & Proximity Analysis

**Goal:** Calculate distances between geometry elements (faces, edges, vertices).

**Key APIs:** `IDistance`, body BREP intersection

```csharp
public class DistanceAnalyzer
{
    private ISldWorks _swApp;
    private ILog _logger;

    public DistanceAnalyzer(ISldWorks swApp, ILog logger)
    {
        _swApp = swApp;
        _logger = logger;
    }

    /// <summary>
    /// Calculate minimum distance between two bodies.
    /// </summary>
    public double GetMinimumDistance(IBody2 body1, IBody2 body2, out DistanceInfo info)
    {
        info = new DistanceInfo();

        try
        {
            // Use SOLIDWORKS distance calculation
            // This is in-process, fast
            double minDist = 1e10;
            bool found = false;

            // Iterate faces of body1 vs faces of body2
            IFace2 face1 = body1.GetFirstFace();
            while (face1 != null)
            {
                IFace2 face2 = body2.GetFirstFace();
                while (face2 != null)
                {
                    // Calculate face-to-face distance (simplified)
                    double[] cent1 = (double[])face1.GetCentroid();
                    double[] cent2 = (double[])face2.GetCentroid();

                    if (cent1 != null && cent2 != null)
                    {
                        double dist = Math.Sqrt(
                            Math.Pow(cent1[0] - cent2[0], 2) +
                            Math.Pow(cent1[1] - cent2[1], 2) +
                            Math.Pow(cent1[2] - cent2[2], 2));

                        if (dist < minDist)
                        {
                            minDist = dist;
                            info.Face1Id = face1.GetFaceId();
                            info.Face2Id = face2.GetFaceId();
                            found = true;
                        }
                    }

                    face2 = face2.GetNextFace();
                }

                face1 = face1.GetNextFace();
            }

            if (found)
            {
                _logger.Debug($"Min distance: {minDist:F4}mm");
            }

            return minDist;
        }
        catch (Exception ex)
        {
            _logger.Error($"Distance calculation error: {ex.Message}");
            return 0;
        }
    }

    /// <summary>
    /// Generate heat map: color faces by distance to a reference point.
    /// </summary>
    public List<FaceHeatMapPoint> GenerateDistanceHeatMap(IBody2 body, double refX, double refY, double refZ)
    {
        var heatMap = new List<FaceHeatMapPoint>();

        try
        {
            IFace2 face = body.GetFirstFace();
            while (face != null)
            {
                double[] centroid = (double[])face.GetCentroid();
                if (centroid != null && centroid.Length >= 3)
                {
                    double dist = Math.Sqrt(
                        Math.Pow(centroid[0] - refX, 2) +
                        Math.Pow(centroid[1] - refY, 2) +
                        Math.Pow(centroid[2] - refZ, 2));

                    heatMap.Add(new FaceHeatMapPoint
                    {
                        FaceId = face.GetFaceId(),
                        Distance = dist,
                        CentroidX = centroid[0],
                        CentroidY = centroid[1],
                        CentroidZ = centroid[2]
                    });
                }

                face = face.GetNextFace();
            }

            _logger.Information($"Generated heat map with {heatMap.Count} points");
        }
        catch (Exception ex)
        {
            _logger.Error($"Heat map generation error: {ex.Message}");
        }

        return heatMap;
    }
}

public class DistanceInfo
{
    public int Face1Id { get; set; }
    public int Face2Id { get; set; }
    public double Distance { get; set; }
}

public class FaceHeatMapPoint
{
    public int FaceId { get; set; }
    public double Distance { get; set; }
    public double CentroidX { get; set; }
    public double CentroidY { get; set; }
    public double CentroidZ { get; set; }

    public string ToHexColor()
    {
        // Map distance to color gradient (red = close, blue = far)
        // Distance 0-100mm: red → blue
        double normalized = Math.Min(Distance / 100.0, 1.0);
        int red = (int)(255 * (1 - normalized));
        int blue = (int)(255 * normalized);
        return $"#{red:X2}00{blue:X2}";
    }
}
```

### Step 4: Mesh Generation & Analysis

**Goal:** Create and analyze surface meshes for detailed geometry examination.

**Key APIs:** `GetMesh()`, mesh vertex/triangle enumeration

```csharp
public class MeshAnalyzer
{
    private ILog _logger;

    public MeshAnalyzer(ILog logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Get mesh from a face and analyze triangle count.
    /// </summary>
    public MeshStats AnalyzeFaceMesh(IFace2 face)
    {
        var stats = new MeshStats();

        try
        {
            // Get face surface mesh
            IMesh mesh = face.GetMesh(
                (int)swMeshType_e.swMeshTriangleRegular);

            if (mesh == null)
            {
                _logger.Warning($"No mesh for face {face.GetFaceId()}");
                return stats;
            }

            // Get vertex and triangle arrays
            double[] vertices = (double[])mesh.Getvertices();
            int[] triangles = (int[])mesh.Gettriangles(1);  // 1 = use 1-based indexing

            stats.VertexCount = vertices.Length / 3;  // 3 coords per vertex
            stats.TriangleCount = triangles.Length / 3;  // 3 indices per triangle
            stats.Area = face.GetArea();

            _logger.Debug($"Face {face.GetFaceId()}: {stats.VertexCount} vertices, {stats.TriangleCount} triangles");
        }
        catch (Exception ex)
        {
            _logger.Error($"Mesh analysis error: {ex.Message}");
        }

        return stats;
    }

    /// <summary>
    /// Calculate mesh statistics for quality assessment.
    /// </summary>
    public MeshQuality AssessMeshQuality(IMesh mesh)
    {
        var quality = new MeshQuality();

        try
        {
            double[] vertices = (double[])mesh.Getvertices();
            int[] triangles = (int[])mesh.Gettriangles(1);

            quality.VertexCount = vertices.Length / 3;
            quality.TriangleCount = triangles.Length / 3;

            // Calculate triangle area statistics
            var triangleAreas = new List<double>();

            for (int i = 0; i < triangles.Length; i += 3)
            {
                int v1 = (triangles[i] - 1) * 3;
                int v2 = (triangles[i + 1] - 1) * 3;
                int v3 = (triangles[i + 2] - 1) * 3;

                // Get 3 vertices
                var p1 = new double[] { vertices[v1], vertices[v1 + 1], vertices[v1 + 2] };
                var p2 = new double[] { vertices[v2], vertices[v2 + 1], vertices[v2 + 2] };
                var p3 = new double[] { vertices[v3], vertices[v3 + 1], vertices[v3 + 2] };

                // Calculate area using cross product
                double area = CalculateTriangleArea(p1, p2, p3);
                triangleAreas.Add(area);
            }

            if (triangleAreas.Count > 0)
            {
                quality.MinTriangleArea = triangleAreas.Min();
                quality.MaxTriangleArea = triangleAreas.Max();
                quality.AvgTriangleArea = triangleAreas.Average();
            }

            _logger.Information($"Mesh quality: {quality.TriangleCount} triangles, avg area {quality.AvgTriangleArea:F4}");
        }
        catch (Exception ex)
        {
            _logger.Error($"Quality assessment error: {ex.Message}");
        }

        return quality;
    }

    private double CalculateTriangleArea(double[] p1, double[] p2, double[] p3)
    {
        // Vector AB = p2 - p1
        double[] ab = new[] { p2[0] - p1[0], p2[1] - p1[1], p2[2] - p1[2] };
        // Vector AC = p3 - p1
        double[] ac = new[] { p3[0] - p1[0], p3[1] - p1[1], p3[2] - p1[2] };

        // Cross product AB × AC
        double[] cross = new[]
        {
            ab[1] * ac[2] - ab[2] * ac[1],
            ab[2] * ac[0] - ab[0] * ac[2],
            ab[0] * ac[1] - ab[1] * ac[0]
        };

        // Magnitude of cross product
        double magnitude = Math.Sqrt(cross[0] * cross[0] + cross[1] * cross[1] + cross[2] * cross[2]);

        // Area = 0.5 * |AB × AC|
        return magnitude / 2.0;
    }
}

public class MeshStats
{
    public int VertexCount { get; set; }
    public int TriangleCount { get; set; }
    public double Area { get; set; }
}

public class MeshQuality
{
    public int VertexCount { get; set; }
    public int TriangleCount { get; set; }
    public double MinTriangleArea { get; set; }
    public double MaxTriangleArea { get; set; }
    public double AvgTriangleArea { get; set; }
}
```

### Step 5: Optimization Strategies

**Goal:** Implement patterns for fast geometry processing.

```csharp
public class GeometryOptimizations
{
    private ILog _logger;

    public GeometryOptimizations(ILog logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Process geometry with early exit optimization.
    /// Stop iteration once condition is met.
    /// </summary>
    public bool FindFaceMatchingCondition(IBody2 body, Func<IFace2, bool> predicate)
    {
        IFace2 face = body.GetFirstFace();
        while (face != null)
        {
            if (predicate(face))
            {
                _logger.Information("Condition matched");
                return true;
            }

            face = face.GetNextFace();
        }

        return false;
    }

    /// <summary>
    /// Batch process faces with caching.
    /// Store intermediate results to avoid recalculation.
    /// </summary>
    public Dictionary<int, FaceProperties> GetAllFaceProperties(IBody2 body)
    {
        var cache = new Dictionary<int, FaceProperties>();
        var analyzer = new FaceAnalyzer(_logger);

        IFace2 face = body.GetFirstFace();
        while (face != null)
        {
            int faceId = face.GetFaceId();

            // Check cache first
            if (!cache.ContainsKey(faceId))
            {
                var props = analyzer.AnalyzeFace(face);
                cache[faceId] = props;
            }

            face = face.GetNextFace();
        }

        return cache;
    }

    /// <summary>
    /// Parallel processing of faces (for multi-core systems).
    /// WARNING: SOLIDWORKS API is NOT thread-safe; synchronize carefully.
    /// </summary>
    public List<FaceProperties> ParallelFaceAnalysis(IBody2 body)
    {
        var properties = new List<FaceProperties>();
        var faces = new List<IFace2>();

        // First, collect all faces (single-threaded)
        IFace2 face = body.GetFirstFace();
        while (face != null)
        {
            faces.Add(face);
            face = face.GetNextFace();
        }

        // Then analyze in parallel
        var analyzer = new FaceAnalyzer(_logger);
        object lockObj = new object();

        Parallel.ForEach(faces, faceObj =>
        {
            // CAUTION: API calls must be locked
            FaceProperties props = analyzer.AnalyzeFace(faceObj);
            lock (lockObj)
            {
                properties.Add(props);
            }
        });

        _logger.Information($"Analyzed {properties.Count} faces in parallel");
        return properties;
    }
}
```

### Step 6: Reporting & Visualization

**Goal:** Export geometry analysis results.

```csharp
public class GeometryReporter
{
    /// <summary>
    /// Export face properties to CSV.
    /// </summary>
    public static void ExportFacePropertiesToCSV(List<FaceProperties> properties, string filePath)
    {
        using (var writer = new StreamWriter(filePath))
        {
            writer.WriteLine("FaceId,SurfaceType,Area,IsPlanar,CentroidX,CentroidY,CentroidZ,Edges");

            foreach (var face in properties)
            {
                writer.WriteLine($"{face.FaceId}," +
                    $"{face.SurfaceType}," +
                    $"{face.Area:F4}," +
                    $"{face.IsPlanar}," +
                    $"{face.CentroidX:F4}," +
                    $"{face.CentroidY:F4}," +
                    $"{face.CentroidZ:F4}," +
                    $"{face.EdgeCount}");
            }
        }
    }

    /// <summary>
    /// Export heat map as SVG or JSON for visualization.
    /// </summary>
    public static void ExportHeatMapAsJSON(List<FaceHeatMapPoint> heatMap, string filePath)
    {
        var json = JsonConvert.SerializeObject(new { points = heatMap }, Formatting.Indented);
        File.WriteAllText(filePath, json);
    }
}
```

## Error Handling Strategy

| Scenario | Detection | Recovery |
|----------|-----------|----------|
| Body geometry invalid | Iteration returns null | Log and skip body |
| Mesh generation fails | GetMesh() returns null | Use lower resolution mesh, skip if fails |
| Large geometry timeout | Operation exceeds threshold | Process bodies sequentially, not all at once |
| Memory exhaustion | OutOfMemoryException | Reduce mesh resolution, process in chunks |

## Performance Considerations

- **Face iteration:** ~0.01ms per face for simple classification
- **Distance calculations:** ~1ms for face pairs; cache results for repeated queries
- **Mesh generation:** ~10-100ms depending on resolution; use coarse mesh for speed
- **Parallel processing:** RISKY with SOLIDWORKS API; only use for non-API calculations
- **Batch size:** Process 100-500 faces at a time before releasing references

## Testing Checklist

- [ ] Access geometry from simple part (1-5 faces)
- [ ] Iterate complex assembly (100+ faces) without memory leak
- [ ] Classify face types accurately
- [ ] Distance calculations match expected values
- [ ] Heat map colors correlate with distances
- [ ] Mesh quality metrics are reasonable
- [ ] Performance on 1000+ face model (should complete in <10 seconds)
- [ ] Export reports are properly formatted

## Common Pitfalls

1. **Holding geometry references across events:** Release geometry when switching documents
2. **Nested parallel loops:** Don't parallelize face iteration while already in parallel context
3. **Float precision:** Use appropriate tolerance for distance comparisons
4. **Memory leaks:** Always release mesh/face references in finally blocks
5. **Coordinate system:** Verify units (mm vs. inches) when doing calculations
