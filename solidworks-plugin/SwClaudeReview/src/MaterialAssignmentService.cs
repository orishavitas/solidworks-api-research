using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace SwClaudeReview
{
    public sealed class MaterialDefinition
    {
        public string Database { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return Name + " (" + Path.GetFileName(Database ?? "") + ")";
        }
    }

    public enum MaterialResolutionStatus
    {
        Matched,
        Ambiguous,
        NotFound,
        EmptyRequest
    }

    public sealed class MaterialResolution
    {
        public MaterialResolutionStatus Status { get; set; }
        public string RequestedText { get; set; }
        public MaterialDefinition Match { get; set; }
        public List<MaterialDefinition> Candidates { get; set; }
        public string Message { get; set; }
    }

    public static class MaterialRequestResolver
    {
        private static readonly Regex MaterialLabel = new Regex(
            @"(?im)\b(?:material|matl|mat)\s*[:=\-]\s*(?<value>[^\r\n;]+)",
            RegexOptions.Compiled);

        public static MaterialResolution Resolve(string requestText, IEnumerable<MaterialDefinition> materials)
        {
            string requested = ExtractMaterialText(requestText);
            var candidates = (materials ?? Enumerable.Empty<MaterialDefinition>())
                .Where(m => m != null && !string.IsNullOrWhiteSpace(m.Name) && !string.IsNullOrWhiteSpace(m.Database))
                .ToList();

            if (string.IsNullOrWhiteSpace(requested))
            {
                return NewResolution(MaterialResolutionStatus.EmptyRequest, requested, null,
                    "Enter a material name, or open a drawing with a MATERIAL: callout.");
            }

            string requestedKey = Normalize(requested);
            if (requestedKey.Length < 3)
            {
                return NewResolution(MaterialResolutionStatus.NotFound, requested, null,
                    "The material request is too short to resolve safely.");
            }

            List<MaterialDefinition> matches = candidates
                .Where(m => IsMaterialMatch(requestedKey, Normalize(m.Name)))
                .GroupBy(m => (m.Database ?? "") + "\u001f" + (m.Name ?? ""), StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .ToList();

            if (matches.Count == 1)
            {
                return NewResolution(MaterialResolutionStatus.Matched, requested, matches, "Exact material match found.");
            }

            if (matches.Count > 1)
            {
                return NewResolution(MaterialResolutionStatus.Ambiguous, requested, matches,
                    "More than one installed material matches this request. Refine the material callout; no material was applied.");
            }

            return NewResolution(MaterialResolutionStatus.NotFound, requested, null,
                "No installed SOLIDWORKS material matched this request. Use the exact name from a configured material database.");
        }

        public static string ExtractMaterialText(string requestText)
        {
            string raw = requestText ?? "";
            Match match = MaterialLabel.Match(raw);
            return match.Success ? match.Groups["value"].Value.Trim() : raw.Trim();
        }

        private static MaterialResolution NewResolution(MaterialResolutionStatus status, string requested, IEnumerable<MaterialDefinition> candidates, string message)
        {
            var list = (candidates ?? Enumerable.Empty<MaterialDefinition>()).ToList();
            return new MaterialResolution
            {
                Status = status,
                RequestedText = requested ?? "",
                Candidates = list,
                Match = status == MaterialResolutionStatus.Matched ? list[0] : null,
                Message = message
            };
        }

        private static bool IsMaterialMatch(string requestedKey, string materialKey)
        {
            if (string.IsNullOrWhiteSpace(requestedKey) || string.IsNullOrWhiteSpace(materialKey)) return false;
            return string.Equals(requestedKey, materialKey, StringComparison.Ordinal) ||
                   materialKey.Contains(requestedKey) ||
                   requestedKey.Contains(materialKey);
        }

        private static string Normalize(string value)
        {
            return new string((value ?? "").ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
        }
    }

    public static class MaterialDatabaseCatalog
    {
        public static List<MaterialDefinition> Load(ISldWorks swApp)
        {
            object rawDatabases = swApp != null ? swApp.GetMaterialDatabases() : null;
            return LoadFromDatabasePaths((rawDatabases as object[] ?? new object[0]).OfType<string>());
        }

        public static List<MaterialDefinition> LoadFromDatabasePaths(IEnumerable<string> databasePaths)
        {
            var definitions = new List<MaterialDefinition>();
            foreach (string database in databasePaths ?? Enumerable.Empty<string>())
            {
                definitions.AddRange(ReadDatabase(database));
            }
            return definitions;
        }

        private static IEnumerable<MaterialDefinition> ReadDatabase(string database)
        {
            if (string.IsNullOrWhiteSpace(database) || !File.Exists(database))
                return Enumerable.Empty<MaterialDefinition>();

            try
            {
                return XDocument.Load(database)
                    .Descendants()
                    .Where(e => string.Equals(e.Name.LocalName, "material", StringComparison.OrdinalIgnoreCase))
                    .Select(e => (string)e.Attribute("name"))
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .Select(name => new MaterialDefinition { Database = database, Name = name.Trim() })
                    .ToList();
            }
            catch
            {
                return Enumerable.Empty<MaterialDefinition>();
            }
        }
    }

    public static class MaterialAssignmentService
    {
        public static string Apply(IPartDoc part, IModelDoc2 model, MaterialDefinition material)
        {
            IConfiguration activeConfiguration = model != null ? model.GetActiveConfiguration() as IConfiguration : null;
            return Apply(part, model, material, activeConfiguration != null ? activeConfiguration.Name : "");
        }

        public static string Apply(IPartDoc part, IModelDoc2 model, MaterialDefinition material, string configurationName)
        {
            if (part == null || model == null)
                throw new InvalidOperationException("A resolved part document is required to assign a material.");
            if (material == null || string.IsNullOrWhiteSpace(material.Database) || string.IsNullOrWhiteSpace(material.Name))
                throw new InvalidOperationException("A material database and exact material name are required.");

            string configName = configurationName ?? "";
            part.SetMaterialPropertyName2(configName, material.Database, material.Name);

            string appliedDatabase;
            string appliedName = part.GetMaterialPropertyName2(configName, out appliedDatabase);
            if (!string.Equals(appliedName, material.Name, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("SOLIDWORKS did not confirm the requested material assignment.");

            UpdateMaterialCustomProperty(model, configName, material.Name);
            model.ForceRebuild3(false);
            return "Assigned '" + appliedName + "' to configuration '" + (string.IsNullOrWhiteSpace(configName) ? "Default" : configName) + "'.";
        }

        private static void UpdateMaterialCustomProperty(IModelDoc2 model, string configurationName, string materialName)
        {
            ICustomPropertyManager manager = model.Extension.CustomPropertyManager[configurationName ?? ""];
            if (manager == null) return;

            object rawNames = manager.GetNames();
            bool exists = rawNames is string[] && ((string[])rawNames)
                .Any(name => string.Equals(name, "Material", StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                manager.Set2("Material", materialName);
            }
            else
            {
                manager.Add3("Material", (int)swCustomInfoType_e.swCustomInfoText, materialName,
                    (int)swCustomPropertyAddOption_e.swCustomPropertyDeleteAndAdd);
            }
        }
    }
}
