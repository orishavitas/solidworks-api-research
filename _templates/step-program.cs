// step-program.cs - harness for ONE build step. C# 5 (Framework csc.exe), SolidWorks 2021.
// Usage:  step.exe <expectedFullPath> <stepName> [SAVE]
// Exit:   0 ok, 1 step failed, 2 aborted before work, 3 bad usage
// Edit only the STEPS section. Result: <outDir>\<stepName>.result.json (outDir = parent of bin\).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

internal static class Step
{
    static SldWorks swApp;
    static IModelDoc2 doc;              // set only after the path guard passes
    static string stepName = "", outDir = ".";
    static bool toggleSaved, oldDimToggle, saved;
    static bool geometryChanged = false;   // a step sets this when it edits the model
    static readonly List<string> errors = new List<string>();
    static readonly List<string> notes = new List<string>();
    static readonly SortedDictionary<string, double> measurements = new SortedDictionary<string, double>();

    [STAThread]
    static int Main(string[] args)
    {
        if (args.Length < 2 || args.Length > 3 || args[1].IndexOfAny(Path.GetInvalidFileNameChars()) >= 0
            || (args.Length == 3 && !args[2].Equals("SAVE", StringComparison.OrdinalIgnoreCase)))
        {
            Console.Error.WriteLine("usage: step.exe <expectedFullPath> <stepName> [SAVE]");
            return 3;
        }
        stepName = args[1];
        bool save = args.Length == 3;
        string exeDir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\', '/');
        outDir = Path.GetDirectoryName(exeDir) ?? exeDir;
        AppDomain.CurrentDomain.UnhandledException += OnCrash;

        int code = 2;
        try
        {
            if (Guard(args[0]))
            {
                code = 1;
                CloseOpenSketch();
                oldDimToggle = swApp.GetUserPreferenceToggle((int)swUserPreferenceToggle_e.swInputDimValOnCreate);
                toggleSaved = true;
                swApp.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swInputDimValOnCreate, false);
                if (doc.GetSaveFlag()) notes.Add("document had unsaved changes before this step");

                RunStep(stepName);
                if (geometryChanged && !doc.ForceRebuild3(false)) errors.Add("ForceRebuild3 returned false");
                CloseOpenSketch();
                WalkFeatureErrors();
                Screenshot(Path.Combine(outDir, stepName + ".png"));
                if (save) SaveIfClean();
                if (errors.Count == 0) code = 0;
            }
        }
        catch (Exception ex) { errors.Add("exception: " + ex.Message); }
        finally { Cleanup(); }
        WriteResult(code == 0);
        return code;
    }

    // ---------------------------------------------------------------- STEPS
    static void RunStep(string name)
    {
        switch (name)
        {
            // ===== EXAMPLE STEP: measures only, changes no geometry =====
            case "measure":
                MeasureBodies();
                break;

            // case "boss":   // a geometry step:
            //     geometryChanged = true;   // set BEFORE the first change
            //     // rerunnable: if PREFIX_Boss already exists, only measure it; never create twice
            //     ...select, sketch, create feature, name it PREFIX_Boss, null-check...
            //     ...measure; if wrong: delete the feature, retry the other way...
            //     ...if still wrong: errors.Add("boss: expected X mm, got Y mm");
            //     break;

            default:
                errors.Add("unknown step: " + name);
                break;
        }
    }

    // ---------------------------------------------------------------- guard
    static bool Guard(string expected)
    {
        try { swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application"); }
        catch (COMException ex) { errors.Add("SolidWorks is not running or cannot be attached: " + ex.Message); return false; }

        string want = Path.GetFullPath(expected);
        IModelDoc2 open = swApp.GetOpenDocumentByName(want) as IModelDoc2;
        if (open == null) { errors.Add("not open in SolidWorks: " + want); return false; }

        int err = 0;
        swApp.ActivateDoc3(open.GetTitle(), false, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc, ref err);
        IModelDoc2 active = swApp.ActiveDoc as IModelDoc2;
        string got = active == null ? "" : active.GetPathName();
        if (!string.Equals(got, want, StringComparison.OrdinalIgnoreCase))
        {
            errors.Add("guard: active document is '" + got + "', expected '" + want + "' (activate error " + err + ")");
            return false;
        }
        doc = active;
        notes.Add("SolidWorks revision " + swApp.RevisionNumber());
        return true;
    }

    static void CloseOpenSketch()
    {
        if (doc == null || doc.GetActiveSketch2() == null) return;
        doc.SketchManager.AddToDB = false;
        doc.SketchManager.InsertSketch(true);
        notes.Add("closed an open sketch");
    }

    static void Cleanup()
    {
        try { CloseOpenSketch(); }
        catch (Exception ex) { errors.Add("cleanup sketch: " + ex.Message); }
        try
        {
            if (toggleSaved)
                swApp.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swInputDimValOnCreate, oldDimToggle);
            toggleSaved = false;
        }
        catch (Exception ex) { errors.Add("restore dimension toggle: " + ex.Message); }
    }

    static void OnCrash(object sender, UnhandledExceptionEventArgs e)
    {
        errors.Add("unhandled: " + e.ExceptionObject);
        Cleanup();
        WriteResult(false);
        System.Environment.Exit(1);
    }

    // ---------------------------------------------------------------- helpers
    // Every non-suppressed feature and sub-feature. Errors block saving; warnings are noted.
    static void WalkFeatureErrors()
    {
        var seen = new Dictionary<string, bool>();
        int count = 0;
        for (var f = doc.FirstFeature() as IFeature; f != null; f = f.GetNextFeature() as IFeature)
        {
            count += CheckFeature(f, seen);
            for (var s = f.GetFirstSubFeature() as IFeature; s != null; s = s.GetNextSubFeature() as IFeature)
                count += CheckFeature(s, seen);
        }
        measurements["feature_errors"] = count;
    }

    static int CheckFeature(IFeature f, Dictionary<string, bool> seen)
    {
        string name = f.Name;
        if (seen.ContainsKey(name)) return 0;
        seen[name] = true;
        var sup = f.IsSuppressed2((int)swInConfigurationOpts_e.swThisConfiguration, null) as bool[];
        if (sup != null && sup.Length > 0 && sup[0]) return 0;
        bool warning = false;
        int code = f.GetErrorCode2(out warning);
        if (code == (int)swFeatureError_e.swFeatureErrorNone) return 0;
        string msg = name + " (" + f.GetTypeName2() + ") code " + code;
        if (warning) { notes.Add("warning: " + msg); return 0; }
        errors.Add("feature error: " + msg);
        return 1;
    }

    // Visible solid bodies of a PART: exact extents (mm) and volume (mm3).
    static void MeasureBodies()
    {
        var part = doc as IPartDoc;
        if (part == null) { errors.Add("measure: active document is not a part"); return; }
        var bodies = part.GetBodies2((int)swBodyType_e.swSolidBody, true) as object[];
        if (bodies == null || bodies.Length == 0) { errors.Add("measure: no visible solid bodies"); return; }
        measurements["body_count"] = bodies.Length;
        foreach (object o in bodies)
        {
            var b = (IBody2)o;
            string n = b.Name;
            measurements[n + ".xmin_mm"] = Extreme(b, -1, 0, 0, 0);
            measurements[n + ".xmax_mm"] = Extreme(b, 1, 0, 0, 0);
            measurements[n + ".ymin_mm"] = Extreme(b, 0, -1, 0, 1);
            measurements[n + ".ymax_mm"] = Extreme(b, 0, 1, 0, 1);
            measurements[n + ".zmin_mm"] = Extreme(b, 0, 0, -1, 2);
            measurements[n + ".zmax_mm"] = Extreme(b, 0, 0, 1, 2);
            measurements[n + ".volume_mm3"] = VolumeMm3(b);
        }
    }

    static double Extreme(IBody2 body, double dx, double dy, double dz, int axis)
    {
        double x, y, z;
        if (!body.GetExtremePoint(dx, dy, dz, out x, out y, out z))
            throw new InvalidOperationException("GetExtremePoint failed on " + body.Name);
        return (axis == 0 ? x : axis == 1 ? y : z) * 1000.0;
    }

    static double VolumeMm3(IBody2 body)
    {
        var mp = body.GetMassProperties(1.0) as double[];    // [3] = volume in m3
        if (mp == null || mp.Length < 4) throw new InvalidOperationException("no mass properties: " + body.Name);
        return mp[3] * 1e9;
    }

    static void SaveIfClean()
    {
        if (!geometryChanged) { notes.Add("SAVE ignored: step changed nothing"); return; }
        if (errors.Count > 0) { notes.Add("not saved: errors present"); return; }
        int err = 0, warn = 0;
        saved = doc.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref err, ref warn) && err == 0;
        if (!saved) errors.Add("Save3 failed, error " + err);
        if (warn != 0) notes.Add("save warning " + warn);
    }

    // Same export call as the add-in's ScreenshotCapture.cs. Changes the user's view. Failure is a note.
    static void Screenshot(string png)
    {
        try
        {
            if (File.Exists(png)) File.Delete(png);
            doc.ClearSelection2(true);
            doc.ShowNamedView2("*Isometric", (int)swStandardViews_e.swIsometricView);
            doc.ViewZoomtofit2();
            doc.GraphicsRedraw2();
            int err = 0, warn = 0;
            bool ok = doc.Extension.SaveAs3(png, (int)swSaveAsVersion_e.swSaveAsCurrentVersion,
                (int)swSaveAsOptions_e.swSaveAsOptions_Silent, null, null, ref err, ref warn);
            notes.Add(ok && File.Exists(png) ? "screenshot: " + png : "screenshot failed, error " + err);
        }
        catch (Exception ex) { notes.Add("screenshot failed: " + ex.Message); }
    }

    // ---------------------------------------------------------------- result JSON
    static void WriteResult(bool ok)
    {
        var sb = new StringBuilder();
        sb.Append("{\n \"ok\": ").Append(ok && errors.Count == 0 ? "true" : "false");
        sb.Append(",\n \"step\": ").Append(Q(stepName));
        sb.Append(",\n \"errors\": ").Append(Arr(errors));
        sb.Append(",\n \"measurements\": {");
        string sep = "";
        foreach (var kv in measurements)
        {
            sb.Append(sep).Append("\n  ").Append(Q(kv.Key)).Append(": ")
              .Append(kv.Value.ToString("0.######", CultureInfo.InvariantCulture));
            sep = ",";
        }
        sb.Append("\n },\n \"saved\": ").Append(saved ? "true" : "false");
        sb.Append(",\n \"notes\": ").Append(Arr(notes)).Append("\n}\n");
        Console.Write(sb.ToString());
        try
        {
            Directory.CreateDirectory(outDir);
            File.WriteAllText(Path.Combine(outDir, stepName + ".result.json"), sb.ToString(), new UTF8Encoding(false));
        }
        catch (Exception ex) { Console.Error.WriteLine("cannot write result: " + ex.Message); }
    }

    static string Arr(List<string> items)
    {
        var parts = new List<string>();
        foreach (string s in items) parts.Add(Q(s));
        return "[" + string.Join(", ", parts.ToArray()) + "]";
    }

    static string Q(string s)
    {
        var sb = new StringBuilder("\"");
        foreach (char c in s ?? "")
        {
            if (c == '"' || c == '\\') sb.Append('\\').Append(c);
            else if (c < ' ') sb.Append("\\u").Append(((int)c).ToString("x4"));
            else sb.Append(c);
        }
        return sb.Append('"').ToString();
    }
}
