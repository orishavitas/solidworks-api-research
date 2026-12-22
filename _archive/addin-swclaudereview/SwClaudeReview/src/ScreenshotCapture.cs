using System;
using System.IO;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace SwClaudeReview
{
    public static class ScreenshotCapture
    {
        public static string CaptureViewport(ISldWorks swApp)
        {
            if (swApp == null) return null;

            IModelDoc2 swDoc = swApp.ActiveDoc as IModelDoc2;
            if (swDoc == null) return null;

            string path = Path.Combine(
                Path.GetTempPath(),
                "swclaude_snapshot_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".png");

            int errors = 0;
            int warnings = 0;

            try
            {
                swDoc.GraphicsRedraw2();
                bool ok = swDoc.Extension.SaveAs3(
                    path,
                    (int)swSaveAsVersion_e.swSaveAsCurrentVersion,
                    (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
                    null,
                    null,
                    ref errors,
                    ref warnings);

                return ok && File.Exists(path) ? path : null;
            }
            catch
            {
                return null;
            }
        }
    }
}
