using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace SwClaudeReview
{
    public class ModelMemorySnapshot
    {
        public string ModelName { get; set; }
        public string FilePath { get; set; }
        public string DocumentType { get; set; }
        public string ActiveConfig { get; set; }
        public int ComponentCount { get; set; }
        public int ConnectionCount { get; set; }
        public List<string> MissingProperties { get; set; }
        public string LatestExportDirectory { get; set; }
        public string CompactContext { get; set; }
        public DateTime UpdatedAtUtc { get; set; }
    }

    public static class ModelMemoryLoop
    {
        public static ModelMemorySnapshot BuildPreliminary(ModelSummary summary, string exportDirectory, string recentClaudeOutput)
        {
            var missing = MissingProperties(summary).ToList();
            var snapshot = new ModelMemorySnapshot
            {
                ModelName = ResolveModelName(summary),
                FilePath = summary != null ? summary.FilePath : "",
                DocumentType = summary != null ? summary.DocumentType : "",
                ActiveConfig = summary != null ? summary.ActiveConfig : "",
                ComponentCount = summary != null && summary.Components != null ? summary.Components.Count : 0,
                ConnectionCount = summary != null && summary.Connections != null ? summary.Connections.Count : 0,
                MissingProperties = missing,
                LatestExportDirectory = exportDirectory ?? "",
                UpdatedAtUtc = DateTime.UtcNow
            };

            snapshot.CompactContext =
                snapshot.ModelName +
                " | " + snapshot.DocumentType +
                " | config=" + snapshot.ActiveConfig +
                " | components=" + snapshot.ComponentCount +
                " | connections=" + snapshot.ConnectionCount +
                " | missing=" + (missing.Count > 0 ? string.Join(";", missing) : "none") +
                " | export=" + (exportDirectory ?? "") +
                " | recent=" + Compact(recentClaudeOutput, 700);

            return snapshot;
        }

        public static string Save(ModelSummary summary, ModelMemorySnapshot snapshot)
        {
            string dir = BuildMemoryDirectory(summary);
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, "model_memory.json");
            File.WriteAllText(path, JsonConvert.SerializeObject(snapshot, Formatting.Indented));
            return path;
        }

        public static string BuildMemoryDirectory(ModelSummary summary)
        {
            string modelDir = ResolveModelDirectory(summary);
            string modelName = ResolveModelName(summary);
            return Path.Combine(modelDir, "SwClaudeReviewExports", modelName);
        }

        public static void Reset(ModelSummary summary)
        {
            if (summary == null) return;
            string path = Path.Combine(BuildMemoryDirectory(summary), "model_memory.json");
            if (File.Exists(path))
                File.WriteAllText(path, "{}");
        }

        private static IEnumerable<string> MissingProperties(ModelSummary summary)
        {
            string[] standard = { "Part Number", "Description", "Material", "Revision", "Finish" };
            foreach (string prop in standard)
            {
                if (string.IsNullOrWhiteSpace(ExportDatasetBuilder.GetProperty(summary != null ? summary.CustomProperties : null, prop)))
                    yield return prop;
            }
        }

        private static string ResolveModelDirectory(ModelSummary summary)
        {
            string filePath = summary != null ? summary.FilePath : "";
            string dir = !string.IsNullOrWhiteSpace(filePath) ? Path.GetDirectoryName(filePath) : "";
            return !string.IsNullOrWhiteSpace(dir) && Directory.Exists(dir) ? dir : Path.GetTempPath();
        }

        private static string ResolveModelName(ModelSummary summary)
        {
            string filePath = summary != null ? summary.FilePath : "";
            string stem = !string.IsNullOrWhiteSpace(filePath) ? Path.GetFileNameWithoutExtension(filePath) : "";
            if (string.IsNullOrWhiteSpace(stem)) stem = "unsaved_model";
            foreach (char c in Path.GetInvalidFileNameChars())
                stem = stem.Replace(c, '_');
            return stem;
        }

        private static string Compact(string value, int maxChars)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            string compact = value.Replace("\r\n", " ").Replace("\n", " ").Trim();
            return compact.Length <= maxChars ? compact : compact.Substring(0, maxChars) + "...";
        }
    }
}
