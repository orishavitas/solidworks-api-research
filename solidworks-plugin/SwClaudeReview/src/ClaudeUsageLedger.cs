using System;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SwClaudeReview
{
    public class ClaudeUsageRecord
    {
        public DateTime CreatedAtUtc { get; set; }
        public string Action { get; set; }
        public string ModelName { get; set; }
        public string ModelPath { get; set; }
        public int EstimatedTokens { get; set; }
        public int MaxTokens { get; set; }
        public int StatusCode { get; set; }
        public bool Success { get; set; }
        public int InputTokens { get; set; }
        public int OutputTokens { get; set; }
        public int CacheCreationInputTokens { get; set; }
        public int CacheReadInputTokens { get; set; }

        public int ActualTokens
        {
            get { return InputTokens + OutputTokens + CacheCreationInputTokens + CacheReadInputTokens; }
        }

        public string ToStatusText()
        {
            if (InputTokens == 0 && OutputTokens == 0 && CacheCreationInputTokens == 0 && CacheReadInputTokens == 0)
                return "usage est=" + EstimatedTokens;

            return "usage in=" + InputTokens +
                   " out=" + OutputTokens +
                   " cache_create=" + CacheCreationInputTokens +
                   " cache_read=" + CacheReadInputTokens +
                   " est=" + EstimatedTokens;
        }

        public string ToJsonLine()
        {
            var obj = new JObject
            {
                ["created_at_utc"] = CreatedAtUtc.ToString("o"),
                ["action"] = Action ?? "",
                ["model_name"] = ModelName ?? "",
                ["model_path"] = ModelPath ?? "",
                ["estimated_tokens"] = EstimatedTokens,
                ["max_tokens"] = MaxTokens,
                ["status_code"] = StatusCode,
                ["success"] = Success,
                ["input_tokens"] = InputTokens,
                ["output_tokens"] = OutputTokens,
                ["cache_creation_input_tokens"] = CacheCreationInputTokens,
                ["cache_read_input_tokens"] = CacheReadInputTokens,
                ["actual_tokens"] = ActualTokens
            };
            return obj.ToString(Formatting.None);
        }
    }

    public static class ClaudeUsageLedger
    {
        public static ClaudeUsageRecord FromResponseJson(
            ModelSummary summary,
            string action,
            int estimatedTokens,
            int maxTokens,
            int statusCode,
            bool success,
            string responseJson)
        {
            var record = new ClaudeUsageRecord
            {
                CreatedAtUtc = DateTime.UtcNow,
                Action = action ?? "",
                ModelName = ResolveModelName(summary),
                ModelPath = summary != null ? summary.FilePath ?? "" : "",
                EstimatedTokens = estimatedTokens,
                MaxTokens = maxTokens,
                StatusCode = statusCode,
                Success = success
            };

            if (string.IsNullOrWhiteSpace(responseJson))
                return record;

            try
            {
                JObject result = JObject.Parse(responseJson);
                JToken usage = result["usage"];
                if (usage == null)
                    return record;

                record.InputTokens = ReadInt(usage, "input_tokens");
                record.OutputTokens = ReadInt(usage, "output_tokens");
                record.CacheCreationInputTokens = ReadInt(usage, "cache_creation_input_tokens");
                record.CacheReadInputTokens = ReadInt(usage, "cache_read_input_tokens");
            }
            catch
            {
                // Usage logging must never break the user-facing Claude response path.
            }

            return record;
        }

        public static string Append(ModelSummary summary, ClaudeUsageRecord record)
        {
            if (record == null)
                return "";

            string dir = ModelMemoryLoop.BuildMemoryDirectory(summary);
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, "ai_usage.jsonl");
            File.AppendAllText(path, record.ToJsonLine() + Environment.NewLine);
            return path;
        }

        private static int ReadInt(JToken usage, string name)
        {
            JToken token = usage[name];
            return token != null && token.Type != JTokenType.Null ? token.Value<int>() : 0;
        }

        private static string ResolveModelName(ModelSummary summary)
        {
            string filePath = summary != null ? summary.FilePath : "";
            string stem = !string.IsNullOrWhiteSpace(filePath) ? Path.GetFileNameWithoutExtension(filePath) : "";
            return string.IsNullOrWhiteSpace(stem) ? "unsaved_model" : stem;
        }
    }
}
