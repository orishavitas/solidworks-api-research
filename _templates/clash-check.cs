// clash-check.cs - Boolean clash check. C# 5. Compile together with the step program:
//   build.ps1 -Source step.cs,clash-check.cs -Job <job>
// Works on temporary body copies; the model is not changed. Pass = 0 mm3.
using System;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

internal static class ClashCheck
{
    // Returns overlap volume in mm3. NaN means the check FAILED (never treat as a pass).
    // ta / tb: component.Transform2 for bodies taken from assembly components, null within one part.
    public static double OverlapMm3(IBody2 a, IBody2 b, MathTransform ta, MathTransform tb, out string error)
    {
        error = null;
        var ca = a.Copy() as IBody2;
        var cb = b.Copy() as IBody2;
        if (ca == null || cb == null) { error = "body copy failed"; return double.NaN; }
        if (ta != null && !ca.ApplyTransform(ta)) { error = "transform A failed"; return double.NaN; }
        if (tb != null && !cb.ApplyTransform(tb)) { error = "transform B failed"; return double.NaN; }

        int code = 0;
        var result = ca.Operations2((int)swBodyOperationType_e.SWBODYINTERSECT, cb, out code) as object[];
        if (code == (int)swBodyOperationError_e.swBodyOperationNoIntersect) return 0.0;
        if (code != (int)swBodyOperationError_e.swBodyOperationNoError)
        {
            error = "Operations2 error " + code;
            return double.NaN;
        }

        double sum = 0.0;
        if (result != null)
            foreach (object o in result)
            {
                var mp = ((IBody2)o).GetMassProperties(1.0) as double[];
                if (mp == null || mp.Length < 4) { error = "no mass properties on overlap"; return double.NaN; }
                sum += mp[3] * 1e9;
            }
        return sum;
    }

    // Solid bodies of an assembly component (empty if lightweight or suppressed: check before trusting 0).
    public static object[] ComponentBodies(IComponent2 comp)
    {
        object info;
        var bodies = comp.GetBodies3((int)swBodyType_e.swSolidBody, out info) as object[];
        return bodies ?? new object[0];
    }
}
