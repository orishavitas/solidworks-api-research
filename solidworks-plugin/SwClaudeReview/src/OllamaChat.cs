using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SwClaudeReview
{
    public static class OllamaChat
    {
        public static string BuildRequestJson(
            string model,
            string systemPrompt,
            string userText,
            IEnumerable<string> imageData)
        {
            var userMessage = new JObject
            {
                ["role"] = "user",
                ["content"] = userText ?? ""
            };

            var images = new JArray();
            if (imageData != null)
            {
                foreach (string image in imageData)
                {
                    if (!string.IsNullOrWhiteSpace(image))
                        images.Add(image);
                }
            }

            if (images.HasValues)
                userMessage["images"] = images;

            var payload = new JObject
            {
                ["model"] = model,
                ["stream"] = false,
                ["messages"] = new JArray
                {
                    new JObject
                    {
                        ["role"] = "system",
                        ["content"] = systemPrompt ?? ""
                    },
                    userMessage
                }
            };

            return payload.ToString(Formatting.None);
        }

        public static string ReadResponseText(string responseJson)
        {
            JObject response = JObject.Parse(responseJson);
            string content = response["message"]?["content"]?.Value<string>();
            if (string.IsNullOrWhiteSpace(content))
                throw new InvalidOperationException("Ollama response did not include assistant text.");

            return content;
        }
    }
}
