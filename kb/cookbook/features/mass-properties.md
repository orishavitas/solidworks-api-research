---
title: "Calculate Mass Properties"
type: recipe
layer: B
tasks: [mass-properties, features, recipe]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# Calculate Mass Properties

**Difficulty:** Basic
**Category:** features
**APIs Used:** IModelDoc2.Extension.CreateMassProperty, IMassProperty, IModelDocExtension
**Language:** C#

## Use Case
You need to extract mass, volume, surface area, center of mass, and moments of inertia from a SOLIDWORKS part or assembly. Common in BOM generation, weight rollup calculations, and manufacturing cost estimation.

## Prerequisites
- SOLIDWORKS 2018 or later
- An open SOLIDWORKS part (.sldprt) or assembly (.sldasm) with an assigned material
- .NET Framework 4.5+

## Code Example

### C#
```csharp
using System;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

/// <summary>
/// Extracts mass properties from a SOLIDWORKS part or assembly.
/// </summary>
public class MassPropertiesReader
{
    private readonly ISldWorks _swApp;

    public MassPropertiesReader(ISldWorks swApp)
    {
        _swApp = swApp ?? throw new ArgumentNullException(nameof(swApp));
    }

    public MassData GetMassProperties(IModelDoc2 swDoc)
    {
        if (swDoc == null)
            throw new ArgumentNullException(nameof(swDoc));

        // CreateMassProperty returns IMassProperty — the correct way to get mass data
        // Do NOT use IModelDoc2.GetMassProperties (older, less reliable)
        IMassProperty massProp = swDoc.Extension.CreateMassProperty();

        if (massProp == null)
        {
            Console.WriteLine("Failed to create mass property object. Is a material assigned?");
            return null;
        }

        // For assemblies: optionally include/exclude components
        // massProp.UseSystemUnits = true;  // use document units (default)

        bool status = massProp.RecalcSection(swInertiaReferenceFrameType_e.swInertiaReferenceFrame_CenterOfMass);
        if (!status)
        {
            Console.WriteLine("Warning: Mass property recalculation returned false.");
        }

        // All values are in SI units (kg, m, m^2, m^3) regardless of document units
        double massKg    = massProp.Mass;
        double volumeM3  = massProp.Volume;
        double surfaceM2 = massProp.SurfaceArea;

        // Center of mass — array of [x, y, z] in meters
        double[] com = (double[])massProp.CenterOfMass;

        // Principal moments of inertia — array of [Lx, Ly, Lz] in kg·m²
        double[] moments = (double[])massProp.PrincipalMomentsOfInertia;

        return new MassData
        {
            MassKg         = massKg,
            MassLbs        = massKg * 2.20462,
            VolumeM3       = volumeM3,
            VolumeCm3      = volumeM3 * 1e6,
            SurfaceAreaM2  = surfaceM2,
            SurfaceAreaCm2 = surfaceM2 * 1e4,
            CenterOfMassX  = com != null ? com[0] * 1000 : 0,  // convert m → mm
            CenterOfMassY  = com != null ? com[1] * 1000 : 0,
            CenterOfMassZ  = com != null ? com[2] * 1000 : 0,
            Ixx = moments != null ? moments[0] : 0,
            Iyy = moments != null ? moments[1] : 0,
            Izz = moments != null ? moments[2] : 0,
        };
    }

    /// <summary>
    /// Gets mass for all top-level assembly components (for BOM weight rollup).
    /// </summary>
    public void PrintComponentMasses(IModelDoc2 swDoc)
    {
        if ((swDocumentTypes_e)swDoc.GetType() != swDocumentTypes_e.swDocASSEMBLY)
        {
            Console.WriteLine("Not an assembly.");
            return;
        }

        IAssemblyDoc swAsm = (IAssemblyDoc)swDoc;
        object[] comps = (object[])swAsm.GetComponents(true); // top-level only

        if (comps == null)
        {
            Console.WriteLine("No components found.");
            return;
        }

        double totalMassKg = 0;
        Console.WriteLine($"{"Component",-40} {"Mass (kg)",10}");
        Console.WriteLine(new string('-', 52));

        foreach (IComponent2 comp in comps)
        {
            if (comp.IsSuppressed()) continue;

            // Open the component's model to get its mass
            IModelDoc2 compDoc = comp.GetModelDoc2() as IModelDoc2;
            if (compDoc == null) continue;

            IMassProperty mp = compDoc.Extension.CreateMassProperty();
            if (mp == null) continue;

            double mass = mp.Mass;
            totalMassKg += mass;
            Console.WriteLine($"{comp.Name2,-40} {mass,10:F4}");
        }

        Console.WriteLine(new string('-', 52));
        Console.WriteLine($"{"TOTAL",-40} {totalMassKg,10:F4}");
    }
}

public class MassData
{
    public double MassKg         { get; set; }
    public double MassLbs        { get; set; }
    public double VolumeM3       { get; set; }
    public double VolumeCm3      { get; set; }
    public double SurfaceAreaM2  { get; set; }
    public double SurfaceAreaCm2 { get; set; }
    public double CenterOfMassX  { get; set; }  // mm
    public double CenterOfMassY  { get; set; }  // mm
    public double CenterOfMassZ  { get; set; }  // mm
    public double Ixx            { get; set; }  // kg·m²
    public double Iyy            { get; set; }
    public double Izz            { get; set; }

    public override string ToString() =>
        $"Mass: {MassKg:F4} kg ({MassLbs:F4} lbs) | " +
        $"Volume: {VolumeCm3:F2} cm³ | " +
        $"Surface: {SurfaceAreaCm2:F2} cm² | " +
        $"CoM: ({CenterOfMassX:F2}, {CenterOfMassY:F2}, {CenterOfMassZ:F2}) mm";
}

// ========== USAGE EXAMPLE ==========

public class Program
{
    public static void Main()
    {
        var swApp = (ISldWorks)System.Runtime.InteropServices.Marshal
            .GetActiveObject("SldWorks.Application");

        IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;
        if (swDoc == null) { Console.WriteLine("No document open."); return; }

        var reader = new MassPropertiesReader(swApp);
        MassData data = reader.GetMassProperties(swDoc);

        if (data != null)
            Console.WriteLine(data);

        // Assembly weight rollup
        if ((swDocumentTypes_e)swDoc.GetType() == swDocumentTypes_e.swDocASSEMBLY)
            reader.PrintComponentMasses(swDoc);
    }
}
```

### VBA
```vba
Sub GetMassProperties()
    Dim swApp As SldWorks.SldWorks
    Dim swDoc As SldWorks.ModelDoc2
    Dim massProp As SldWorks.MassProperty

    Set swApp = Application.SldWorks
    Set swDoc = swApp.ActiveDoc

    If swDoc Is Nothing Then
        MsgBox "No document open."
        Exit Sub
    End If

    Set massProp = swDoc.Extension.CreateMassProperty()

    If massProp Is Nothing Then
        MsgBox "Cannot create mass property. Assign a material first."
        Exit Sub
    End If

    Dim com As Variant
    com = massProp.CenterOfMass

    Dim msg As String
    msg = "Mass: " & Format(massProp.Mass, "0.0000") & " kg" & vbCrLf
    msg = msg & "Volume: " & Format(massProp.Volume * 1000000, "0.00") & " cm³" & vbCrLf
    msg = msg & "Surface Area: " & Format(massProp.SurfaceArea * 10000, "0.00") & " cm²" & vbCrLf
    If Not IsNull(com) Then
        msg = msg & "Center of Mass: (" & _
            Format(com(0) * 1000, "0.00") & ", " & _
            Format(com(1) * 1000, "0.00") & ", " & _
            Format(com(2) * 1000, "0.00") & ") mm"
    End If

    MsgBox msg
End Sub
```

## How It Works

1. **`swDoc.Extension.CreateMassProperty()`** — Creates an `IMassProperty` object scoped to the document. This is the modern API; prefer over `IModelDoc2.GetMassProperties()`.
2. **`massProp.RecalcSection()`** — Forces a fresh calculation. Pass `swInertiaReferenceFrame_CenterOfMass` for center-of-mass-relative inertia.
3. **`massProp.Mass`** — Returns mass in **kilograms** regardless of document units.
4. **`massProp.CenterOfMass`** — Returns `double[]` of `[x, y, z]` in **meters** in the document coordinate system.
5. **`massProp.PrincipalMomentsOfInertia`** — Returns `double[]` of `[Lx, Ly, Lz]` in **kg·m²**.

## Common Pitfalls

- **Problem:** `CreateMassProperty()` returns null
  - **Fix:** No material is assigned to the part. Assign a material via right-click on "Material" in the FeatureManager tree. For assemblies, all components need materials.

- **Problem:** Mass returns 0
  - **Fix:** Check that the part has solid bodies (`IPartDoc.GetBodies2()`). Sheet metal or surface bodies may need special handling.

- **Problem:** Units are confusing — numbers seem wrong
  - **Fix:** All `IMassProperty` values are always in SI units (kg, m, m², m³), regardless of what the document uses. Convert explicitly: multiply volume by 1e6 for cm³, lengths by 1000 for mm.

- **Problem:** Assembly mass doesn't match sum of parts
  - **Fix:** Excluded/suppressed components are not counted. Check `IComponent2.IsSuppressed()` if reconciling totals.

- **Problem:** `GetMassProperties()` (old API) behavior inconsistent
  - **Fix:** Use `Extension.CreateMassProperty()` instead. The older `GetMassProperties` method has known issues with units and assemblies in newer SW versions.

## Variations

### Variation 1: Mass with selected bodies only (multi-body part)
```csharp
// Select specific bodies before calling CreateMassProperty
// The mass property will scope to the selection
swDoc.Extension.SelectByID2("Boss-Extrude1", "SOLIDBODY", 0, 0, 0, false, 0, null, 0);
IMassProperty mp = swDoc.Extension.CreateMassProperty();
// mp.Mass now reflects only selected body
swDoc.ClearSelection2(true);
```

### Variation 2: Batch mass extraction to CSV
```csharp
using var writer = new StreamWriter("mass_report.csv");
writer.WriteLine("File,Mass_kg,Volume_cm3,Surface_cm2");

foreach (string partPath in partFiles)
{
    int e = 0, w = 0;
    IModelDoc2 doc = swApp.OpenDoc6(partPath,
        (int)swDocumentTypes_e.swDocPART,
        (int)swOpenDocOptions_e.swOpenDocOptions_Silent,
        "", ref e, ref w);

    if (doc == null) continue;

    IMassProperty mp = doc.Extension.CreateMassProperty();
    if (mp != null)
        writer.WriteLine($"{Path.GetFileName(partPath)},{mp.Mass:F4},{mp.Volume * 1e6:F2},{mp.SurfaceArea * 1e4:F2}");

    swApp.CloseDoc(doc.GetTitle());
}
```

## Related Recipes
- [get-components.md](../assemblies/get-components.md) — Iterate assembly components for weight rollup
- [extract-bom-to-csv.md](../assemblies/extract-bom-to-csv.md) — Include mass in BOM export
- [get-set-custom-properties.md](../document-management/get-set-custom-properties.md) — Write calculated mass back to custom property
