using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;

namespace SwClaudeReview
{
    public class ExportFile
    {
        public string FileName { get; set; }
        public string Content { get; set; }
    }

    public static class ExportDatasetBuilder
    {
        private static readonly string[] StandardProperties =
        {
            "Part Number",
            "Description",
            "Material",
            "Revision",
            "Finish"
        };

        public static string SaveToModelFolder(ModelSummary summary, string analysisText, string timestamp = null)
        {
            string stamp = string.IsNullOrWhiteSpace(timestamp) ? DateTime.Now.ToString("yyyyMMdd-HHmmss") : timestamp;
            string exportDir = BuildExportDirectory(summary, stamp);
            Directory.CreateDirectory(exportDir);

            foreach (ExportFile file in BuildFiles(summary, analysisText))
            {
                File.WriteAllText(Path.Combine(exportDir, file.FileName), file.Content, Encoding.UTF8);
            }

            return exportDir;
        }

        public static string BuildExportDirectory(ModelSummary summary, string timestamp)
        {
            string dir = ResolveExportRoot(summary);
            string projectName = ResolveProjectName(summary);
            string stamp = string.IsNullOrWhiteSpace(timestamp) ? DateTime.Now.ToString("yyyyMMdd-HHmmss") : timestamp;
            return Path.Combine(dir, "SwClaudeReviewExports", projectName, stamp);
        }

        public static IEnumerable<ExportFile> BuildFiles(ModelSummary summary, string analysisText)
        {
            var files = new List<ExportFile>
            {
                new ExportFile { FileName = "model_summary.csv", Content = BuildModelSummaryCsv(summary) },
                new ExportFile { FileName = "custom_properties.csv", Content = BuildCustomPropertiesCsv(summary) },
                new ExportFile { FileName = "components_bom.csv", Content = BuildComponentsBomCsv(summary) },
                new ExportFile { FileName = "connections.csv", Content = BuildConnectionsCsv(summary) },
                new ExportFile { FileName = "analysis_findings.csv", Content = BuildAnalysisFindingsCsv(analysisText) },
                new ExportFile { FileName = "model_summary.json", Content = JsonConvert.SerializeObject(summary, Formatting.Indented) }
            };

            files.Add(new ExportFile
            {
                FileName = "report_reader.html",
                Content = ReportReaderBuilder.BuildHtml(summary, analysisText, files.Select(f => f.FileName))
            });

            return files;
        }

        private static string BuildModelSummaryCsv(ModelSummary summary)
        {
            var rows = new List<string[]>
            {
                new[] { "field", "value" },
                new[] { "document_type", Safe(summary != null ? summary.DocumentType : "") },
                new[] { "file_path", Safe(summary != null ? summary.FilePath : "") },
                new[] { "active_config", Safe(summary != null ? summary.ActiveConfig : "") },
                new[] { "configurations", summary != null && summary.AllConfigs != null ? string.Join(";", summary.AllConfigs) : "" }
            };

            if (summary != null && summary.Mass != null)
            {
                rows.Add(new[] { "mass_kg", Number(summary.Mass.MassKg) });
                rows.Add(new[] { "volume_m3", Number(summary.Mass.VolumeM3) });
                rows.Add(new[] { "surface_area_m2", Number(summary.Mass.SurfaceAreaM2) });
            }

            if (summary != null && summary.BoundingBox != null)
            {
                rows.Add(new[] { "bounding_width_mm", Number(summary.BoundingBox.WidthMm) });
                rows.Add(new[] { "bounding_height_mm", Number(summary.BoundingBox.HeightMm) });
                rows.Add(new[] { "bounding_depth_mm", Number(summary.BoundingBox.DepthMm) });
            }

            return Csv(rows);
        }

        private static string BuildCustomPropertiesCsv(ModelSummary summary)
        {
            var rows = new List<string[]>
            {
                new[] { "scope", "owner", "property", "value", "is_missing_standard_property" }
            };

            AddPropertyRows(rows, "model", summary != null ? Path.GetFileName(summary.FilePath) : "", summary != null ? summary.CustomProperties : null);

            if (summary != null && summary.Components != null)
            {
                foreach (ComponentSummary component in summary.Components)
                {
                    AddPropertyRows(rows, "component", component.Name, component.CustomProperties);
                }
            }

            return Csv(rows);
        }

        private static string BuildComponentsBomCsv(ModelSummary summary)
        {
            var rows = new List<string[]>
            {
                new[]
                {
                    "component_name",
                    "path",
                    "config",
                    "quantity",
                    "material_property",
                    "finish_property",
                    "mass_kg",
                    "suppression",
                    "virtual_status",
                    "missing_field_flags"
                }
            };

            if (summary == null || summary.Components == null)
                return Csv(rows);

            var groups = summary.Components.GroupBy(c => new
            {
                Path = Safe(c.FilePath),
                Config = Safe(c.Config),
                PartNumber = GetProperty(c.CustomProperties, "Part Number")
            });

            foreach (var group in groups)
            {
                ComponentSummary first = group.First();
                string material = GetProperty(first.CustomProperties, "Material");
                string finish = GetProperty(first.CustomProperties, "Finish");
                string mass = first.Mass != null ? Number(first.Mass.MassKg) : "";

                rows.Add(new[]
                {
                    Safe(first.Name),
                    Safe(first.FilePath),
                    Safe(first.Config),
                    group.Count().ToString(CultureInfo.InvariantCulture),
                    material,
                    finish,
                    mass,
                    first.IsSuppressed ? "Suppressed" : "Resolved",
                    first.IsVirtual ? "Virtual" : "External",
                    MissingFlags(first.CustomProperties)
                });
            }

            return Csv(rows);
        }

        private static string BuildConnectionsCsv(ModelSummary summary)
        {
            var rows = new List<string[]>
            {
                new[] { "component_a", "component_b", "mate_type", "mate_entities", "is_suppressed" }
            };

            if (summary == null || summary.Connections == null)
                return Csv(rows);

            foreach (ConnectionSummary connection in summary.Connections)
            {
                rows.Add(new[]
                {
                    Safe(connection.ComponentA),
                    Safe(connection.ComponentB),
                    Safe(connection.MateType),
                    connection.MateEntities != null ? string.Join("; ", connection.MateEntities) : "",
                    connection.IsSuppressed ? "true" : "false"
                });
            }

            return Csv(rows);
        }

        private static string BuildAnalysisFindingsCsv(string analysisText)
        {
            var rows = new List<string[]> { new[] { "line_number", "finding" } };
            string[] lines = (analysisText ?? "").Replace("\r\n", "\n").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (!string.IsNullOrWhiteSpace(line))
                    rows.Add(new[] { (i + 1).ToString(CultureInfo.InvariantCulture), line });
            }

            return Csv(rows);
        }

        private static void AddPropertyRows(List<string[]> rows, string scope, string owner, Dictionary<string, string> props)
        {
            Dictionary<string, string> safeProps = props ?? new Dictionary<string, string>();
            foreach (KeyValuePair<string, string> prop in safeProps.OrderBy(p => p.Key))
            {
                rows.Add(new[]
                {
                    scope,
                    Safe(owner),
                    prop.Key,
                    Safe(prop.Value),
                    IsStandard(prop.Key) && string.IsNullOrWhiteSpace(prop.Value) ? "true" : "false"
                });
            }

            foreach (string standard in StandardProperties)
            {
                if (!ContainsProperty(safeProps, standard))
                {
                    rows.Add(new[] { scope, Safe(owner), standard, "", "true" });
                }
            }
        }

        private static string MissingFlags(Dictionary<string, string> props)
        {
            List<string> missing = StandardProperties
                .Where(p => string.IsNullOrWhiteSpace(GetProperty(props, p)))
                .ToList();

            return missing.Count == 0 ? "" : "Missing: " + string.Join("; ", missing);
        }

        internal static string GetProperty(Dictionary<string, string> props, string name)
        {
            if (props == null) return "";
            foreach (KeyValuePair<string, string> prop in props)
            {
                if (string.Equals(prop.Key, name, StringComparison.OrdinalIgnoreCase))
                    return prop.Value ?? "";
            }
            return "";
        }

        private static bool ContainsProperty(Dictionary<string, string> props, string name)
        {
            return props != null && props.Keys.Any(k => string.Equals(k, name, StringComparison.OrdinalIgnoreCase));
        }

        private static bool IsStandard(string name)
        {
            return StandardProperties.Any(p => string.Equals(p, name, StringComparison.OrdinalIgnoreCase));
        }

        private static string ResolveExportRoot(ModelSummary summary)
        {
            string filePath = summary != null ? summary.FilePath : "";
            string dir = !string.IsNullOrWhiteSpace(filePath) ? Path.GetDirectoryName(filePath) : "";
            return !string.IsNullOrWhiteSpace(dir) && Directory.Exists(dir) ? dir : Path.GetTempPath();
        }

        private static string ResolveProjectName(ModelSummary summary)
        {
            string filePath = summary != null ? summary.FilePath : "";
            string stem = !string.IsNullOrWhiteSpace(filePath) ? Path.GetFileNameWithoutExtension(filePath) : "";
            if (string.IsNullOrWhiteSpace(stem))
                stem = "unsaved_model";

            foreach (char c in Path.GetInvalidFileNameChars())
            {
                stem = stem.Replace(c, '_');
            }

            return stem;
        }

        private static string Csv(IEnumerable<string[]> rows)
        {
            var sb = new StringBuilder();
            foreach (string[] row in rows)
            {
                sb.AppendLine(string.Join(",", row.Select(EscapeCsv)));
            }
            return sb.ToString();
        }

        private static string EscapeCsv(string value)
        {
            string safe = value ?? "";
            if (safe.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0)
                return "\"" + safe.Replace("\"", "\"\"") + "\"";
            return safe;
        }

        private static string Safe(string value)
        {
            return value ?? "";
        }

        private static string Number(double value)
        {
            return value.ToString("0.########", CultureInfo.InvariantCulture);
        }
    }
}
