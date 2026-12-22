using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SwClaudeReview
{
    public static class ClaudeClient
    {
        private const string ApiUrl = "https://api.anthropic.com/v1/messages";
        private const string Model = "claude-sonnet-4-6";

        public static Task<string> ReviewAsync(ModelSummary summary)
        {
            return SendTextAsync(
                summary,
                "DesignReview",
                @"You are a mechanical design reviewer for hardware products.
Given a SolidWorks model summary in JSON, identify:
1. Missing or empty custom properties that should be filled (Part Number, Description, Material, Revision, Finish)
2. BOM risks: suppressed components, virtual parts, missing file paths
3. Assembly completeness issues
4. Design concerns based on mass, bounding box dimensions, or component names
Be concise. Use bullet points. Flag critical items with [CRITICAL].",
                "Review this SolidWorks model:\n\n" + FormatSummary(summary),
                2048);
        }

        public static Task<string> QcChecklistAsync(ModelSummary summary)
        {
            return SendTextAsync(
                summary,
                "QcChecklist",
                @"You create physical QC inspection checklists for manufactured hardware.
Use the SolidWorks JSON summary to produce a numbered checklist grouped by category.
Include dimensions to measure and tolerances to verify using the bounding box values when present.
Include surfaces, edges, burrs, sharp edges, finish quality, flatness, assembly fit points, mating interfaces, material checks, finish checks, and a weight sanity check.
Use MassKg from the summary and convert to grams for small parts.
For assemblies, include a per-component inspection section.
Flag any component named with prototype, concept, WIP, temp, or a version-like token such as v1 or v02 as requiring extra scrutiny.
Write for a tester holding the real part or assembly.",
                "Create a tester-ready QC checklist for this SolidWorks model:\n\n" + FormatSummary(summary),
                2048);
        }

        public static Task<string> ConnectionAnalysisAsync(ModelSummary summary)
        {
            return SendTextAsync(
                summary,
                "ConnectionAnalysis",
                @"You analyze SolidWorks assembly connections from extracted mate and component data.
Infer connection type for each component pair: weld, screw, snap, press-fit, adhesive, hinge, gear, slot, or unknown.
Use mate types, mate entities, component names, mass, and file names.
Flag MateType = NONE as [UNCONNECTED] - connection method not defined.
Flag IsSuppressed = true as [DISABLED MATE] - verify this is intentional.
Concentric mates with Bolt, Screw, M3, M4, M5, washer, nut, or threaded names imply a threaded fastener.
Bracket, Frame, and Plate names with coincident planar mates may imply likely weld zones.
Thin-wall plastic-like component names with coincident plus concentric mates and no fastener names may imply snap fits.
Output a table: component pair, inferred connection type, confidence, notes.",
                "Analyze the connections in this SolidWorks assembly:\n\n" + FormatSummary(summary),
                2048);
        }

        public static Task<string> SelectionReviewAsync(ModelSummary summary, SelectionSummary selection)
        {
            string body =
                "Model summary:\n\n" + FormatSummary(summary) +
                "\n\nSelected item summary:\n\n" + JsonConvert.SerializeObject(selection, Formatting.Indented);

            return SendTextAsync(
                summary,
                "SelectionReview",
                @"You are a mechanical design reviewer focused only on the user's current SolidWorks selection.
Use the selected item summary as the primary subject and the full model summary only for context.
If the selection is a component, review that component's metadata, mass, suppression/virtual status, and any connection context visible in the model data.
If the selection is a face, edge, body, feature, or dimension, identify manufacturing, tolerance, sharp-edge, fit, finish, and inspection concerns for that selected item.
If selection context is incomplete, say exactly what is missing and what the designer should select next.
Do not review the whole model unless it directly affects the selected item.
Return concise sections: Selection, Risks, Checks, Recommended Fixes.",
                body,
                2048);
        }

        public static Task<string> FullReportAsync(ModelSummary summary, string imagePath)
        {
            var content = new JArray();

            if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
            {
                content.Add(new JObject
                {
                    ["type"] = "image",
                    ["source"] = new JObject
                    {
                        ["type"] = "base64",
                        ["media_type"] = "image/png",
                        ["data"] = Convert.ToBase64String(File.ReadAllBytes(imagePath))
                    }
                });
            }

            content.Add(new JObject
            {
                ["type"] = "text",
                ["text"] = "Create a complete SolidWorks model report. The image, if present, is the current 3D viewport.\n\n"
                           + FormatSummary(summary)
            });

            return SendContentAsync(
                summary,
                "FullReport",
                @"You write complete mechanical review reports from SolidWorks data and a viewport image.
Combine design review, QC checklist, and connection analysis into one structured report.
Use clear section headers.
For parts, include design risks, dimensions/weight checks, properties, material/finish checks, and manufacturability concerns.
For assemblies, include component-level observations and a connection analysis section using any Connections data.
Flag critical safety, missing metadata, missing files, suppressed components, disabled mates, and unconnected components.
Keep the report suitable for saving as HTML and printing to PDF.",
                content,
                3072);
        }

        public static Task<string> AskAsync(
            ModelSummary summary,
            SelectionSummary selection,
            string exportDirectory,
            string recentClaudeOutput,
            string question)
        {
            return SendTextAsync(
                summary,
                "AskClaude",
                @"You are a SolidWorks add-in assistant.
Answer the user's freeform question using the current model summary, current selection summary when present, latest export paths, and recent Claude output.
You may recommend actions, but do not claim that you executed arbitrary commands.
If an action requires changing the model, tell the user which visible plugin button or SOLIDWORKS action to use.
Keep the answer concise and practical.",
                ClaudeConversationContext.BuildUserContext(summary, selection, exportDirectory, recentClaudeOutput, question),
                2048);
        }

        private static Task<string> SendTextAsync(ModelSummary summary, string action, string systemPrompt, string userText, int maxTokens)
        {
            var content = new JArray
            {
                new JObject
                {
                    ["type"] = "text",
                    ["text"] = userText
                }
            };

            return SendContentAsync(summary, action, systemPrompt, content, maxTokens);
        }

        private static async Task<string> SendContentAsync(ModelSummary summary, string action, string systemPrompt, JArray content, int maxTokens)
        {
            System.Net.ServicePointManager.SecurityProtocol =
                System.Net.SecurityProtocolType.Tls12 |
                System.Net.SecurityProtocolType.Tls11;

            if (UsesOllama())
                return await SendOllamaContentAsync(systemPrompt, content);

            var payloadObj = new JObject
            {
                ["model"] = Model,
                ["max_tokens"] = maxTokens,
                ["system"] = systemPrompt,
                ["messages"] = new JArray
                {
                    new JObject
                    {
                        ["role"] = "user",
                        ["content"] = content
                    }
                }
            };

            int estimatedTokens = ClaudeSessionState.EstimateTokens(payloadObj.ToString(Formatting.None), maxTokens);
            await ClaudeSessionState.RateGovernor.WaitForCapacityAsync(estimatedTokens);

            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(120);
                client.DefaultRequestHeaders.Add("x-api-key", GetApiKey());
                client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");

                HttpResponseMessage response = await client.PostAsync(
                    ApiUrl,
                    new StringContent(payloadObj.ToString(Formatting.None), Encoding.UTF8, "application/json"));
                ClaudeSessionState.RateGovernor.Record(DateTime.UtcNow, estimatedTokens);

                string json = await response.Content.ReadAsStringAsync();
                ClaudeUsageRecord usage = ClaudeUsageLedger.FromResponseJson(
                    summary,
                    action,
                    estimatedTokens,
                    maxTokens,
                    (int)response.StatusCode,
                    response.IsSuccessStatusCode,
                    json);
                ClaudeSessionState.RememberUsage(summary, usage);

                if (!response.IsSuccessStatusCode)
                {
                    return $"[API Error {(int)response.StatusCode}]\n{json}";
                }

                JObject result = JObject.Parse(json);
                JToken contentItems = result["content"];
                if (contentItems == null || !contentItems.HasValues || contentItems[0]["text"] == null)
                {
                    return "[API Error] Claude response did not include text content.\n" + json;
                }

                return contentItems[0]["text"].Value<string>();
            }
        }

        private static async Task<string> SendOllamaContentAsync(string systemPrompt, JArray content)
        {
            var textParts = new List<string>();
            var images = new List<string>();

            if (content != null)
            {
                foreach (JToken item in content)
                {
                    string type = item["type"] != null ? item["type"].Value<string>() : "";
                    if (string.Equals(type, "text", StringComparison.OrdinalIgnoreCase))
                    {
                        string text = item["text"] != null ? item["text"].Value<string>() : "";
                        if (!string.IsNullOrWhiteSpace(text))
                            textParts.Add(text);
                    }
                    else if (string.Equals(type, "image", StringComparison.OrdinalIgnoreCase))
                    {
                        string image = item["source"]?["data"]?.Value<string>();
                        if (!string.IsNullOrWhiteSpace(image))
                            images.Add(image);
                    }
                }
            }

            string model = Environment.GetEnvironmentVariable("OLLAMA_MODEL");
            if (string.IsNullOrWhiteSpace(model))
                model = "gemma3:4b";

            string host = Environment.GetEnvironmentVariable("OLLAMA_HOST");
            if (string.IsNullOrWhiteSpace(host))
                host = "http://localhost:11434";

            string payload = OllamaChat.BuildRequestJson(
                model,
                systemPrompt,
                string.Join("\n\n", textParts),
                images);

            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(120);
                HttpResponseMessage response = await client.PostAsync(
                    host.TrimEnd('/') + "/api/chat",
                    new StringContent(payload, Encoding.UTF8, "application/json"));

                string json = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                    return $"[Ollama API Error {(int)response.StatusCode}]\n{json}";

                return OllamaChat.ReadResponseText(json);
            }
        }

        private static string FormatSummary(ModelSummary summary)
        {
            return JsonConvert.SerializeObject(summary, Formatting.Indented);
        }

        private static string GetApiKey()
        {
            string key = Environment.GetEnvironmentVariable("solid-claude-plugin")
                      ?? Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY");
            if (string.IsNullOrEmpty(key))
                throw new InvalidOperationException(
                    "API key environment variable is not set.\n\n" +
                    "Preferred:\n" +
                    "[System.Environment]::SetEnvironmentVariable(\"solid-claude-plugin\", \"sk-ant-...\", \"User\")\n\n" +
                    "Fallback:\n" +
                    "[System.Environment]::SetEnvironmentVariable(\"ANTHROPIC_API_KEY\", \"sk-ant-...\", \"User\")\n\n" +
                    "Then restart SolidWorks.");
            return key;
        }

        private static bool UsesOllama()
        {
            return string.Equals(
                Environment.GetEnvironmentVariable("SW_AI_PROVIDER"),
                "ollama",
                StringComparison.OrdinalIgnoreCase);
        }
    }
}
