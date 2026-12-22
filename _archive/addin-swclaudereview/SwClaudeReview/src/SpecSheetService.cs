using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace SwClaudeReview
{
    public class SpecSheetTemplatePlan
    {
        public string DrawingTemplatePath { get; set; }
        public string SheetFormatPath { get; set; }
    }

    public static class SpecSheetService
    {
        private const string SheetFormatRelativePath = @"docs\plugin ref docs\spec sheet 02.26.slddrt";
        private const string SheetFormatFileName = "spec sheet 02.26.slddrt";

        public static string CreateSpecSheetDraft(ISldWorks swApp, ModelSummary summary)
        {
            if (swApp == null) throw new ArgumentNullException("swApp");
            if (summary == null || string.IsNullOrWhiteSpace(summary.FilePath))
                throw new InvalidOperationException("Save the active model before generating a spec sheet.");

            string sheetFormatPath = ResolveSheetFormatPath();

            string drawingTemplatePath = ResolveDrawingTemplatePath(swApp);
            SpecSheetTemplatePlan templatePlan = BuildTemplatePlan(drawingTemplatePath, sheetFormatPath);

            string timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
            string drawingPath = BuildDraftDrawingPath(summary, timestamp, File.Exists);

            object rawDrawing = swApp.NewDocument(
                templatePlan.DrawingTemplatePath,
                (int)swDwgPaperSizes_e.swDwgPaperA3size,
                0.420,
                0.297);

            IModelDoc2 drawingModel = rawDrawing as IModelDoc2;
            if (drawingModel == null)
                throw new InvalidOperationException(
                    "SOLIDWORKS did not create a drawing document from template: " + templatePlan.DrawingTemplatePath);

            IDrawingDoc drawing = drawingModel as IDrawingDoc;
            if (drawing == null)
                throw new InvalidOperationException("New document is not a drawing.");

            ApplySheetFormat(drawing, templatePlan.SheetFormatPath);
            drawing.Create3rdAngleViews2(summary.FilePath);
            InsertBomIfSupported(drawing, summary);

            int errors = 0;
            int warnings = 0;
            bool saved = drawingModel.Extension.SaveAs3(
                drawingPath,
                (int)swSaveAsVersion_e.swSaveAsCurrentVersion,
                (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
                null,
                null,
                ref errors,
                ref warnings);

            if (!saved)
                throw new InvalidOperationException("Spec sheet drawing save failed. SaveAs errors=" + errors + ", warnings=" + warnings + ".");

            return drawingPath;
        }

        public static SpecSheetTemplatePlan BuildTemplatePlan(string drawingTemplatePath, string sheetFormatPath)
        {
            if (string.IsNullOrWhiteSpace(drawingTemplatePath))
                throw new FileNotFoundException("Drawing document template (.drwdot) not found.");

            if (drawingTemplatePath.EndsWith(".slddrt", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Sheet format (.slddrt) cannot be used as the drawing document template.");

            if (!drawingTemplatePath.EndsWith(".drwdot", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Drawing document template must be a .drwdot file: " + drawingTemplatePath);

            if (string.IsNullOrWhiteSpace(sheetFormatPath) ||
                !sheetFormatPath.EndsWith(".slddrt", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Spec sheet format must be a .slddrt file: " + sheetFormatPath);

            return new SpecSheetTemplatePlan
            {
                DrawingTemplatePath = drawingTemplatePath,
                SheetFormatPath = sheetFormatPath
            };
        }

        public static string ChooseFirstUsableDrawingTemplate(IEnumerable<string> candidates, Func<string, bool> exists)
        {
            if (candidates == null)
                return "";

            Func<string, bool> fileExists = exists ?? File.Exists;
            foreach (string candidate in candidates)
            {
                if (IsUsableDrawingTemplate(candidate, fileExists))
                    return candidate;
            }

            return "";
        }

        public static string ChooseFirstUsableSheetFormat(IEnumerable<string> candidates, Func<string, bool> exists)
        {
            if (candidates == null)
                return "";

            Func<string, bool> fileExists = exists ?? File.Exists;
            foreach (string candidate in candidates)
            {
                if (IsUsableSheetFormat(candidate, fileExists))
                    return candidate;
            }

            return "";
        }

        public static string BuildDraftDrawingPath(ModelSummary summary, string timestamp, Func<string, bool> exists)
        {
            string modelPath = summary != null ? summary.FilePath : "";
            string dir = !string.IsNullOrWhiteSpace(modelPath) ? Path.GetDirectoryName(modelPath) : "";
            if (string.IsNullOrWhiteSpace(dir)) dir = Path.GetTempPath();

            string stem = !string.IsNullOrWhiteSpace(modelPath) ? Path.GetFileNameWithoutExtension(modelPath) : "unsaved_model";
            if (string.IsNullOrWhiteSpace(stem)) stem = "unsaved_model";
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                stem = stem.Replace(c, '_');
            }

            string basePath = Path.Combine(dir, stem + "_spec_sheet_" + timestamp + ".slddrw");
            if (exists == null || !exists(basePath))
                return basePath;

            int i = 1;
            while (true)
            {
                string candidate = Path.Combine(dir, stem + "_spec_sheet_" + timestamp + "_" + i + ".slddrw");
                if (!exists(candidate))
                    return candidate;
                i++;
            }
        }

        private static string ResolveSheetFormatPath()
        {
            List<string> candidates = BuildSheetFormatCandidatePaths();
            string automatic = ChooseFirstUsableSheetFormat(candidates, File.Exists);
            if (!string.IsNullOrWhiteSpace(automatic))
                return automatic;

            string selected = PromptForSheetFormatPath(candidates);
            if (!string.IsNullOrWhiteSpace(selected))
                return selected;

            throw new FileNotFoundException(
                "Spec sheet format not found. Choose the .slddrt file when prompted. Checked: " +
                string.Join("; ", candidates.ToArray()));
        }

        public static List<string> BuildSheetFormatCandidatePaths()
        {
            var candidates = new List<string>();
            AddCandidate(candidates, ReadSavedSheetFormatPath());

            AddCandidate(candidates, Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile),
                @"Dropbox\Product Team\product line_23.10.19\_Docs & Tamplates\solidworks\Drawing templates",
                SheetFormatFileName));

            AddSheetFormatCandidatesFromBase(candidates, AppDomain.CurrentDomain.BaseDirectory);
            AddSheetFormatCandidatesFromBase(candidates, System.Environment.CurrentDirectory);

            try
            {
                string assemblyPath = Assembly.GetExecutingAssembly().Location;
                AddSheetFormatCandidatesFromBase(candidates, Path.GetDirectoryName(assemblyPath));
            }
            catch
            {
            }

            AddCandidate(candidates, Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments),
                @"GitHub\solidworks-api-research",
                SheetFormatRelativePath));

            return candidates;
        }

        private static void AddSheetFormatCandidatesFromBase(List<string> candidates, string basePath)
        {
            if (string.IsNullOrWhiteSpace(basePath))
                return;

            DirectoryInfo dir;
            try
            {
                dir = new DirectoryInfo(basePath);
            }
            catch
            {
                return;
            }

            while (dir != null)
            {
                AddCandidate(candidates, Path.Combine(dir.FullName, SheetFormatRelativePath));
                AddCandidate(candidates, Path.Combine(dir.FullName, "docs", "plugin ref docs", SheetFormatFileName));
                dir = dir.Parent;
            }
        }

        private static string PromptForSheetFormatPath(List<string> checkedPaths)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Select SOLIDWORKS spec sheet format";
                dialog.Filter = "SOLIDWORKS sheet format (*.slddrt)|*.slddrt|All files (*.*)|*.*";
                dialog.CheckFileExists = true;
                dialog.Multiselect = false;
                dialog.FileName = SheetFormatFileName;

                string initial = ChooseInitialSheetFormatDirectory(checkedPaths);
                if (!string.IsNullOrWhiteSpace(initial))
                    dialog.InitialDirectory = initial;

                DialogResult result = dialog.ShowDialog();
                if (result != DialogResult.OK)
                    return "";

                if (!IsUsableSheetFormat(dialog.FileName, File.Exists))
                    throw new InvalidOperationException("Selected spec sheet format must be an existing .slddrt file: " + dialog.FileName);

                SaveSheetFormatPath(dialog.FileName);
                return dialog.FileName;
            }
        }

        private static string ChooseInitialSheetFormatDirectory(IEnumerable<string> checkedPaths)
        {
            if (checkedPaths != null)
            {
                foreach (string path in checkedPaths)
                {
                    try
                    {
                        string dir = Path.GetDirectoryName(path);
                        if (!string.IsNullOrWhiteSpace(dir) && Directory.Exists(dir))
                            return dir;
                    }
                    catch
                    {
                    }
                }
            }

            string documents = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);
            return Directory.Exists(documents) ? documents : "";
        }

        private static string ReadSavedSheetFormatPath()
        {
            try
            {
                string path = GetSheetFormatConfigPath();
                return File.Exists(path) ? File.ReadAllText(path).Trim() : "";
            }
            catch
            {
                return "";
            }
        }

        private static void SaveSheetFormatPath(string sheetFormatPath)
        {
            try
            {
                string path = GetSheetFormatConfigPath();
                string dir = Path.GetDirectoryName(path);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                File.WriteAllText(path, sheetFormatPath);
            }
            catch
            {
            }
        }

        private static string GetSheetFormatConfigPath()
        {
            string appData = System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData);
            if (string.IsNullOrWhiteSpace(appData))
                appData = Path.GetTempPath();
            return Path.Combine(appData, "SwClaudeReview", "sheet_format_path.txt");
        }

        private static string ResolveDrawingTemplatePath(ISldWorks swApp)
        {
            string template = "";
            try
            {
                template = swApp.GetDocumentTemplate(
                    (int)swDocumentTypes_e.swDocDRAWING,
                    "",
                    (int)swDwgPaperSizes_e.swDwgPaperA3size,
                    0.420,
                    0.297);
            }
            catch
            {
                template = "";
            }

            if (IsUsableDrawingTemplate(template))
                return template;

            List<string> fallbackPaths = BuildDrawingTemplateCandidatePaths(template);
            string fallback = ChooseFirstUsableDrawingTemplate(fallbackPaths, File.Exists);
            if (!string.IsNullOrWhiteSpace(fallback))
                return fallback;

            throw new FileNotFoundException(
                "Drawing document template (.drwdot) not found. Checked: " + string.Join("; ", fallbackPaths.ToArray()));
        }

        private static List<string> BuildDrawingTemplateCandidatePaths(string apiTemplatePath)
        {
            var candidates = new List<string>();
            AddCandidate(candidates, apiTemplatePath);

            AddCandidate(candidates, @"C:\ProgramData\SOLIDWORKS\SOLIDWORKS 2021\templates\Drawing.DRWDOT");
            AddTemplateFiles(candidates, @"C:\ProgramData\SOLIDWORKS", true);

            string installTemplateDir = @"C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\data\templates";
            AddCandidate(candidates, Path.Combine(installTemplateDir, "iso.drwdot"));
            AddCandidate(candidates, Path.Combine(installTemplateDir, "ansi.drwdot"));
            AddTemplateFiles(candidates, installTemplateDir, false);

            return candidates;
        }

        private static void AddTemplateFiles(List<string> candidates, string root, bool recursive)
        {
            try
            {
                if (!Directory.Exists(root))
                    return;

                SearchOption option = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
                foreach (string path in Directory.GetFiles(root, "*.drwdot", option))
                {
                    AddCandidate(candidates, path);
                }
            }
            catch
            {
                // Keep template discovery resilient; the final error lists every readable candidate.
            }
        }

        private static void AddCandidate(List<string> candidates, string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return;

            foreach (string existing in candidates)
            {
                if (string.Equals(existing, path, StringComparison.OrdinalIgnoreCase))
                    return;
            }

            candidates.Add(path);
        }

        private static bool IsUsableDrawingTemplate(string path)
        {
            return IsUsableDrawingTemplate(path, File.Exists);
        }

        private static bool IsUsableDrawingTemplate(string path, Func<string, bool> exists)
        {
            return !string.IsNullOrWhiteSpace(path) &&
                   path.EndsWith(".drwdot", StringComparison.OrdinalIgnoreCase) &&
                   exists(path);
        }

        private static bool IsUsableSheetFormat(string path, Func<string, bool> exists)
        {
            return !string.IsNullOrWhiteSpace(path) &&
                   path.EndsWith(".slddrt", StringComparison.OrdinalIgnoreCase) &&
                   exists(path);
        }

        private static void ApplySheetFormat(IDrawingDoc drawing, string sheetFormatPath)
        {
            ISheet sheet = drawing.GetCurrentSheet() as ISheet;
            string sheetName = sheet != null ? sheet.GetName() : "Sheet1";

            bool applied = drawing.SetupSheet5(
                sheetName,
                (int)swDwgPaperSizes_e.swDwgPaperA3size,
                (int)swDwgTemplates_e.swDwgTemplateCustom,
                1.0,
                1.0,
                false,
                sheetFormatPath,
                0.420,
                0.297,
                "",
                true);

            if (!applied && sheet != null)
            {
                sheet.SetTemplateName(sheetFormatPath);
                sheet.SetSheetFormatName(sheetFormatPath);
            }
        }

        private static void InsertBomIfSupported(IDrawingDoc drawing, ModelSummary summary)
        {
            if (summary == null || !string.Equals(summary.DocumentType, "Assembly", StringComparison.OrdinalIgnoreCase))
                return;

            IView view = drawing.GetFirstView() as IView;
            if (view != null)
                view = view.GetNextView() as IView;

            if (view == null)
                return;

            try
            {
                view.InsertBomTable4(
                    true,
                    0.02,
                    0.26,
                    (int)swBOMConfigurationAnchorType_e.swBOMConfigurationAnchor_TopLeft,
                    (int)swBomType_e.swBomType_TopLevelOnly,
                    summary.ActiveConfig ?? "",
                    "",
                    false,
                    (int)swNumberingType_e.swNumberingType_None,
                    false);
            }
            catch
            {
                // components_bom.csv is the canonical fallback when drawing BOM insertion is unavailable.
            }
        }
    }
}
