using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace SwClaudeReview
{
    public class PropertySuggestion
    {
        public bool Apply { get; set; }
        public string PropertyName { get; set; }
        public string CurrentValue { get; set; }
        public string SuggestedValue { get; set; }
        public string Reason { get; set; }
    }

    public static class PropertySuggestionService
    {
        public static readonly string[] StandardProperties =
        {
            "Part Number",
            "Description",
            "Material",
            "Revision",
            "Finish"
        };

        public static IEnumerable<PropertySuggestion> BuildSuggestions(ModelSummary summary)
        {
            foreach (string propertyName in StandardProperties)
            {
                string current = ExportDatasetBuilder.GetProperty(summary != null ? summary.CustomProperties : null, propertyName);
                if (!string.IsNullOrWhiteSpace(current))
                    continue;

                yield return new PropertySuggestion
                {
                    Apply = true,
                    PropertyName = propertyName,
                    CurrentValue = current,
                    SuggestedValue = SuggestValue(summary, propertyName),
                    Reason = "Missing standard custom property."
                };
            }
        }

        public static int ApplySelected(ISldWorks swApp, IEnumerable<PropertySuggestion> suggestions)
        {
            IModelDoc2 swDoc = swApp != null ? swApp.ActiveDoc as IModelDoc2 : null;
            if (swDoc == null)
                throw new InvalidOperationException("No active document open.");

            ICustomPropertyManager propMgr = swDoc.Extension.CustomPropertyManager[""];
            if (propMgr == null)
                throw new InvalidOperationException("Could not access document custom properties.");

            int count = 0;
            foreach (PropertySuggestion suggestion in suggestions ?? Enumerable.Empty<PropertySuggestion>())
            {
                if (!suggestion.Apply || string.IsNullOrWhiteSpace(suggestion.PropertyName))
                    continue;

                string value = suggestion.SuggestedValue ?? "";
                if (PropertyExists(propMgr, suggestion.PropertyName))
                {
                    propMgr.Set2(suggestion.PropertyName, value);
                }
                else
                {
                    propMgr.Add3(
                        suggestion.PropertyName,
                        (int)swCustomInfoType_e.swCustomInfoText,
                        value,
                        (int)swCustomPropertyAddOption_e.swCustomPropertyDeleteAndAdd);
                }
                count++;
            }

            return count;
        }

        private static bool PropertyExists(ICustomPropertyManager propMgr, string propertyName)
        {
            object rawNames = propMgr.GetNames();
            if (rawNames == null) return false;
            foreach (string name in (string[])rawNames)
            {
                if (string.Equals(name, propertyName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private static string SuggestValue(ModelSummary summary, string propertyName)
        {
            string stem = ResolveStem(summary);
            if (string.Equals(propertyName, "Part Number", StringComparison.OrdinalIgnoreCase))
                return stem.ToUpperInvariant().Replace(" ", "-");

            if (string.Equals(propertyName, "Description", StringComparison.OrdinalIgnoreCase))
                return ToTitle(stem.Replace("-", " ").Replace("_", " "));

            if (string.Equals(propertyName, "Revision", StringComparison.OrdinalIgnoreCase))
                return "A";

            if (string.Equals(propertyName, "Material", StringComparison.OrdinalIgnoreCase))
                return InferMaterial(summary);

            if (string.Equals(propertyName, "Finish", StringComparison.OrdinalIgnoreCase))
                return "UNSPECIFIED - confirm";

            return "";
        }

        private static string InferMaterial(ModelSummary summary)
        {
            if (summary != null && summary.Components != null)
            {
                string material = summary.Components
                    .Select(c => ExportDatasetBuilder.GetProperty(c.CustomProperties, "Material"))
                    .FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
                if (!string.IsNullOrWhiteSpace(material))
                    return material;
            }
            return "UNSPECIFIED - confirm";
        }

        private static string ResolveStem(ModelSummary summary)
        {
            string filePath = summary != null ? summary.FilePath : "";
            string stem = !string.IsNullOrWhiteSpace(filePath) ? Path.GetFileNameWithoutExtension(filePath) : "";
            return string.IsNullOrWhiteSpace(stem) ? "NEW-PART" : stem;
        }

        private static string ToTitle(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(value.ToLowerInvariant());
        }
    }
}
