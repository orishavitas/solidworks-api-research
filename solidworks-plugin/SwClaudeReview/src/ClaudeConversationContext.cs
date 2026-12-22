using Newtonsoft.Json;

namespace SwClaudeReview
{
    public static class ClaudeConversationContext
    {
        public static string BuildUserContext(
            ModelSummary summary,
            SelectionSummary selection,
            string exportDirectory,
            string recentClaudeOutput,
            string question)
        {
            return
                "User question:\n" + (question ?? "") +
                "\n\nCurrent model summary:\n" + JsonConvert.SerializeObject(summary, Formatting.Indented) +
                "\n\nCurrent selection summary:\n" + JsonConvert.SerializeObject(selection, Formatting.Indented) +
                "\n\nLatest export directory:\n" + (exportDirectory ?? "") +
                "\n\nRecent Claude output:\n" + (recentClaudeOutput ?? "");
        }
    }
}
