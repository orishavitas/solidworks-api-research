using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace SwClaudeReview
{
    public enum BatchMaterialStatus
    {
        Matched,
        NeedsInput,
        Skipped
    }

    public sealed class BatchMaterialItem
    {
        public bool Apply { get; set; }
        public string PartPath { get; set; }
        public string Configuration { get; set; }
        public string Source { get; set; }
        public string RequestedText { get; set; }
        public BatchMaterialStatus Status { get; set; }
        public string StatusMessage { get; set; }
        public MaterialDefinition ResolvedMaterial { get; set; }
        public IPartDoc Part { get; set; }
        public IModelDoc2 Model { get; set; }
        public bool OpenedByBatch { get; set; }
        public bool Applied { get; set; }

        public string DisplayName
        {
            get { return string.IsNullOrWhiteSpace(PartPath) ? "Unsaved part" : Path.GetFileName(PartPath); }
        }

        public string ResolvedName
        {
            get { return ResolvedMaterial != null ? ResolvedMaterial.Name : ""; }
        }
    }

    public sealed class BatchValidationResult
    {
        public bool IsValid { get; set; }
        public int SelectedCount { get; set; }
        public int SkippedCount { get; set; }
        public List<string> Errors { get; set; }
    }

    public static class BatchMaterialAssignmentService
    {
        public static List<string> BuildUniqueKeys(IEnumerable<BatchMaterialItem> items)
        {
            return (items ?? Enumerable.Empty<BatchMaterialItem>())
                .Where(item => item != null)
                .Select(BuildKey)
                .Where(key => !string.IsNullOrWhiteSpace(key))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public static List<BatchMaterialItem> Discover(ISldWorks swApp, IEnumerable<MaterialDefinition> materials)
        {
            IModelDoc2 active = swApp != null ? swApp.ActiveDoc as IModelDoc2 : null;
            if (active == null) throw new InvalidOperationException("Open a part or assembly before assigning materials in batch.");

            var items = new List<BatchMaterialItem>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (active is IPartDoc)
            {
                AddPart(items, seen, swApp, active as IPartDoc, active, ActiveConfigurationName(active), false, materials);
                return items;
            }

            IAssemblyDoc assembly = active as IAssemblyDoc;
            if (assembly == null) throw new InvalidOperationException("Batch material assignment supports parts and assemblies only.");

            foreach (object rawComponent in assembly.GetComponents(false) as object[] ?? new object[0])
            {
                IComponent2 component = rawComponent as IComponent2;
                if (component == null) continue;
                AddComponent(items, seen, swApp, component, materials);
            }
            return items;
        }

        public static BatchValidationResult ValidateSelected(IEnumerable<BatchMaterialItem> items, IEnumerable<MaterialDefinition> materials)
        {
            var result = new BatchValidationResult { IsValid = true, Errors = new List<string>() };
            foreach (BatchMaterialItem item in items ?? Enumerable.Empty<BatchMaterialItem>())
            {
                if (item == null || item.Status == BatchMaterialStatus.Skipped || !item.Apply)
                {
                    result.SkippedCount++;
                    continue;
                }

                result.SelectedCount++;
                MaterialResolution resolution = MaterialRequestResolver.Resolve(item.RequestedText, materials);
                if (resolution.Status != MaterialResolutionStatus.Matched)
                {
                    result.IsValid = false;
                    result.Errors.Add(item.DisplayName + ": " + resolution.Message);
                    continue;
                }

                item.ResolvedMaterial = resolution.Match;
                item.Status = BatchMaterialStatus.Matched;
                item.StatusMessage = resolution.Message;
            }
            return result;
        }

        public static void RefreshResolutions(IEnumerable<BatchMaterialItem> items, IEnumerable<MaterialDefinition> materials)
        {
            foreach (BatchMaterialItem item in items ?? Enumerable.Empty<BatchMaterialItem>())
            {
                if (item == null || item.Status == BatchMaterialStatus.Skipped) continue;
                bool wasNeedsInput = item.Status == BatchMaterialStatus.NeedsInput;
                bool wasSelected = item.Apply;
                SetResolution(item, materials);
                if (!wasNeedsInput) item.Apply = wasSelected;
            }
        }

        public static void CloseUnchangedOpenedDocuments(ISldWorks swApp, IEnumerable<BatchMaterialItem> items)
        {
            if (swApp == null) return;
            foreach (BatchMaterialItem item in items ?? Enumerable.Empty<BatchMaterialItem>())
            {
                if (item == null || !item.OpenedByBatch || item.Applied || item.Model == null) continue;
                try { swApp.CloseDoc(item.Model.GetTitle()); }
                catch { }
            }
        }

        private static void AddComponent(List<BatchMaterialItem> items, HashSet<string> seen, ISldWorks swApp, IComponent2 component, IEnumerable<MaterialDefinition> materials)
        {
            string path = SafeString(component.GetPathName);
            string config = SafeString(() => component.ReferencedConfiguration);
            if (component.IsSuppressed())
            {
                items.Add(Skipped(path, config, "Suppressed component."));
                return;
            }
            if (component.IsVirtual || string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                items.Add(Skipped(path, config, "Virtual or missing part file."));
                return;
            }

            IModelDoc2 model = component.GetModelDoc2() as IModelDoc2;
            bool openedByBatch = false;
            if (model == null)
            {
                model = swApp.GetOpenDocumentByName(path) as IModelDoc2;
                if (model == null)
                {
                    int errors = 0, warnings = 0;
                    model = swApp.OpenDoc6(path, (int)swDocumentTypes_e.swDocPART,
                        (int)swOpenDocOptions_e.swOpenDocOptions_Silent, config, ref errors, ref warnings) as IModelDoc2;
                    openedByBatch = model != null;
                }
            }

            IPartDoc part = model as IPartDoc;
            if (part == null)
            {
                items.Add(Skipped(path, config, "Component could not be opened as a part."));
                return;
            }
            AddPart(items, seen, swApp, part, model, config, openedByBatch, materials);
        }

        private static void AddPart(List<BatchMaterialItem> items, HashSet<string> seen, ISldWorks swApp, IPartDoc part, IModelDoc2 model, string configuration, bool openedByBatch, IEnumerable<MaterialDefinition> materials)
        {
            string path = model.GetPathName() ?? "";
            string config = string.IsNullOrWhiteSpace(configuration) ? ActiveConfigurationName(model) : configuration;
            string key = BuildKey(new BatchMaterialItem { PartPath = path, Configuration = config });
            if (!seen.Add(key)) return;

            string request = ReadProperty(model, config, "Material");
            string source = string.IsNullOrWhiteSpace(request) ? "" : "Material custom property";
            if (string.IsNullOrWhiteSpace(request))
            {
                request = ReadDrawingRequest(swApp, path);
                source = string.IsNullOrWhiteSpace(request) ? "" : "Matching drawing notes";
            }

            var item = new BatchMaterialItem
            {
                PartPath = path,
                Configuration = config,
                Source = source,
                RequestedText = request ?? "",
                Part = part,
                Model = model,
                OpenedByBatch = openedByBatch
            };
            SetResolution(item, materials);
            items.Add(item);
        }

        internal static void SetResolution(BatchMaterialItem item, IEnumerable<MaterialDefinition> materials)
        {
            MaterialResolution resolution = MaterialRequestResolver.Resolve(item.RequestedText, materials);
            item.ResolvedMaterial = resolution.Match;
            item.Status = resolution.Status == MaterialResolutionStatus.Matched ? BatchMaterialStatus.Matched : BatchMaterialStatus.NeedsInput;
            item.StatusMessage = resolution.Message;
            item.Apply = item.Status == BatchMaterialStatus.Matched;
        }

        private static BatchMaterialItem Skipped(string path, string config, string message)
        {
            return new BatchMaterialItem
            {
                PartPath = path ?? "",
                Configuration = config ?? "",
                Status = BatchMaterialStatus.Skipped,
                StatusMessage = message,
                Apply = false
            };
        }

        private static string BuildKey(BatchMaterialItem item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.PartPath)) return "";
            return (item.PartPath.Trim() + "|" + (item.Configuration ?? "").Trim()).ToLowerInvariant();
        }

        private static string ActiveConfigurationName(IModelDoc2 model)
        {
            IConfiguration config = model != null ? model.GetActiveConfiguration() as IConfiguration : null;
            return config != null ? config.Name : "";
        }

        private static string ReadProperty(IModelDoc2 model, string configuration, string propertyName)
        {
            string value = ReadProperty(model, configuration, propertyName, false);
            return !string.IsNullOrWhiteSpace(value) ? value : ReadProperty(model, "", propertyName, false);
        }

        private static string ReadProperty(IModelDoc2 model, string configuration, string propertyName, bool unused)
        {
            ICustomPropertyManager manager = model != null ? model.Extension.CustomPropertyManager[configuration ?? ""] : null;
            object rawNames = manager != null ? manager.GetNames() : null;
            foreach (string name in rawNames as string[] ?? new string[0])
            {
                if (!string.Equals(name, propertyName, StringComparison.OrdinalIgnoreCase)) continue;
                string value, resolved;
                manager.Get4(name, false, out value, out resolved);
                return resolved ?? value ?? "";
            }
            return "";
        }

        private static string ReadDrawingRequest(ISldWorks swApp, string partPath)
        {
            if (swApp == null || string.IsNullOrWhiteSpace(partPath)) return "";
            string drawingPath = Path.ChangeExtension(partPath, ".slddrw");
            if (!File.Exists(drawingPath)) return "";

            IModelDoc2 drawing = swApp.GetOpenDocumentByName(drawingPath) as IModelDoc2;
            bool openedByBatch = false;
            if (drawing == null)
            {
                int errors = 0, warnings = 0;
                drawing = swApp.OpenDoc6(drawingPath, (int)swDocumentTypes_e.swDocDRAWING,
                    (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref errors, ref warnings) as IModelDoc2;
                openedByBatch = drawing != null;
            }

            string notes = drawing is IDrawingDoc ? DrawingMaterialSource.ReadNotes((IDrawingDoc)drawing) : "";
            if (openedByBatch && drawing != null)
            {
                try { swApp.CloseDoc(drawing.GetTitle()); }
                catch { }
            }
            return notes;
        }

        private static string SafeString(Func<string> getter)
        {
            try { return getter() ?? ""; }
            catch { return ""; }
        }
    }
}
