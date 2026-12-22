using System;

namespace SwClaudeReview
{
    public static class ClaudeSessionState
    {
        public static ClaudeTrafficGovernor RateGovernor { get; private set; } = new ClaudeTrafficGovernor(10000);
        public static ModelMemorySnapshot LastMemory { get; private set; }
        public static string LastMemoryPath { get; private set; }
        public static ClaudeUsageRecord LastUsage { get; private set; }
        public static string LastUsagePath { get; private set; }

        public static void Remember(ModelSummary summary, string exportDirectory, string recentClaudeOutput)
        {
            LastMemory = ModelMemoryLoop.BuildPreliminary(summary, exportDirectory, recentClaudeOutput);
            try
            {
                LastMemoryPath = ModelMemoryLoop.Save(summary, LastMemory);
            }
            catch
            {
                LastMemoryPath = "";
            }
        }

        public static void Reset(ModelSummary summary = null)
        {
            RateGovernor.Reset();
            LastMemory = null;
            LastMemoryPath = "";
            LastUsage = null;
            LastUsagePath = "";
            try
            {
                ModelMemoryLoop.Reset(summary);
            }
            catch
            {
                // Reset must remain safe even for unsaved or locked model folders.
            }
        }

        public static int EstimateTokens(string serializedPayload, int maxTokens)
        {
            int inputTokens = string.IsNullOrEmpty(serializedPayload) ? 0 : (int)Math.Ceiling(serializedPayload.Length / 4.0);
            return Math.Max(1, inputTokens + Math.Max(0, maxTokens));
        }

        public static void RememberUsage(ModelSummary summary, ClaudeUsageRecord record)
        {
            LastUsage = record;
            try
            {
                LastUsagePath = ClaudeUsageLedger.Append(summary, record);
            }
            catch
            {
                LastUsagePath = "";
            }
        }
    }
}
