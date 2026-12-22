using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace SwClaudeReview
{
    public static class ReportReaderBuilder
    {
        public static string BuildHtml(ModelSummary summary, string analysisText, IEnumerable<string> fileNames)
        {
            string title = ResolveTitle(summary);
            string summaryText = BuildSummary(summary, analysisText);
            string badges = BuildBadges(summary);
            string fileLinks = BuildFileList(fileNames);
            string findings = Html(analysisText ?? "No analysis text was captured for this export.");

            return @"<!DOCTYPE html>
<html lang=""en"">
<head>
  <meta charset=""UTF-8"" />
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
  <title>COMPULOCKS Report Reader - " + Html(title) + @"</title>
  <style>
    :root {
      --compulocks-primary: #1D1F4A;
      --compulocks-light-navy: #243469;
      --compulocks-green-dark: #009966;
      --compulocks-green-light: #1db274;
      --compulocks-bg-light: #f2f2f2;
      --compulocks-white: #ffffff;
      --font-heading: 'Barlow Condensed', 'Arial Narrow', Arial, sans-serif;
      --font-body: 'Barlow', 'Segoe UI', Arial, sans-serif;
    }
    * { box-sizing: border-box; }
    body { margin: 0; background: var(--compulocks-bg-light); color: var(--compulocks-primary); font-family: var(--font-body); }
    .page-header { background: var(--compulocks-primary); color: white; padding: 28px 40px; display: flex; justify-content: space-between; gap: 20px; }
    .brand { font-family: var(--font-heading); font-size: 30px; letter-spacing: 2px; text-transform: uppercase; }
    .brand span { color: var(--compulocks-green-light); }
    .meta { text-align: right; color: rgba(255,255,255,.72); font-size: 13px; }
    .meta strong { display: block; font-family: var(--font-heading); font-size: 22px; color: white; font-weight: 500; }
    .strip { background: var(--compulocks-light-navy); color: rgba(255,255,255,.82); padding: 14px 40px; display: flex; gap: 34px; flex-wrap: wrap; }
    .stat b { color: var(--compulocks-green-light); font-family: var(--font-heading); font-size: 28px; margin-right: 8px; font-weight: 500; }
    main { max-width: 1160px; margin: 0 auto; padding: 34px 24px 70px; }
    .section-label { font-family: var(--font-heading); color: var(--compulocks-green-dark); letter-spacing: 3px; text-transform: uppercase; font-size: 15px; margin: 30px 0 14px; }
    .report { background: white; border: 1px solid #e0e0e0; border-left: 6px solid var(--compulocks-green-dark); border-radius: 16px; margin-bottom: 16px; overflow: hidden; }
    .report.warn { border-left-color: #f5b945; }
    .report-head { padding: 18px 22px; display: grid; grid-template-columns: 1fr auto; gap: 18px; cursor: pointer; }
    .title { font-weight: 700; font-size: 18px; margin-bottom: 7px; }
    .summary { color: #4f5670; line-height: 1.45; font-size: 14px; }
    .badges { display: flex; gap: 7px; flex-wrap: wrap; justify-content: flex-end; align-content: start; }
    .badge { border-radius: 999px; padding: 4px 10px; background: #e6f7f1; color: #007a50; font-size: 11px; font-weight: 700; text-transform: uppercase; white-space: nowrap; }
    .badge.warn { background: #fef8e7; color: #9a6c00; }
    .report-body { display: block; border-top: 1px solid #eceef4; padding: 16px; background: #fafbfc; }
    details { background: white; border: 1px solid #d8dce5; border-radius: 12px; margin-bottom: 12px; overflow: hidden; }
    summary { padding: 12px 14px; font-weight: 700; cursor: pointer; background: #f2f4f7; }
    pre { margin: 0; padding: 18px; white-space: pre-wrap; line-height: 1.5; font-family: Consolas, 'Courier New', monospace; font-size: 13px; max-height: 420px; overflow: auto; }
    ul { margin: 0; padding: 14px 32px; line-height: 1.65; }
    @media (max-width: 760px) { .page-header { display: block; } .meta { text-align: left; margin-top: 10px; } .report-head { grid-template-columns: 1fr; } .badges { justify-content: flex-start; } }
  </style>
</head>
<body>
  <header class=""page-header"">
    <div class=""brand"">COMPULOCKS <span>.</span> Report Reader</div>
    <div class=""meta""><strong>" + Html(title) + @"</strong>" + Html(DateTime.Now.ToString("yyyy-MM-dd HH:mm")) + @"</div>
  </header>
  <div class=""strip"">
    <div class=""stat""><b>1</b>Reviewed model</div>
    <div class=""stat""><b>" + Count(summary != null ? summary.Components : null) + @"</b>BOM components</div>
    <div class=""stat""><b>" + Count(summary != null ? summary.Connections : null) + @"</b>Connections</div>
    <div class=""stat""><b>" + MissingPropertyCount(summary) + @"</b>Missing properties</div>
  </div>
  <main>
    <div class=""section-label"">Summary</div>
    <article class=""report warn"">
      <div class=""report-head"" onclick=""this.parentElement.classList.toggle('closed')"">
        <div><div class=""title"">" + Html(title) + @"</div><div class=""summary"">" + Html(summaryText) + @"</div></div>
        <div class=""badges"">" + badges + @"</div>
      </div>
      <div class=""report-body"">
        <details open><summary>Analysis Findings</summary><pre>" + findings + @"</pre></details>
        <details><summary>Export Files</summary>" + fileLinks + @"</details>
      </div>
    </article>
  </main>
</body>
</html>";
        }

        private static string BuildSummary(ModelSummary summary, string analysisText)
        {
            string type = summary != null ? summary.DocumentType : "Model";
            string config = summary != null ? summary.ActiveConfig : "";
            string firstFinding = (analysisText ?? "")
                .Replace("\r\n", "\n")
                .Split('\n')
                .Select(l => l.Trim().TrimStart('-', '*').Trim())
                .FirstOrDefault(l => !string.IsNullOrWhiteSpace(l));

            string text = type + " export";
            if (!string.IsNullOrWhiteSpace(config))
                text += " for config " + config;
            if (!string.IsNullOrWhiteSpace(firstFinding))
                text += ". First finding: " + firstFinding;
            return text + ".";
        }

        private static string BuildBadges(ModelSummary summary)
        {
            var badges = new List<string>();
            badges.Add("<span class=\"badge\">" + Html(summary != null ? summary.DocumentType : "Model") + "</span>");
            if (MissingPropertyCount(summary) > 0)
                badges.Add("<span class=\"badge warn\">Missing Props</span>");
            if (summary != null && summary.Components != null && summary.Components.Count > 0)
                badges.Add("<span class=\"badge\">BOM</span>");
            if (summary != null && summary.Connections != null && summary.Connections.Any(c => string.Equals(c.MateType, "NONE", StringComparison.OrdinalIgnoreCase)))
                badges.Add("<span class=\"badge warn\">Unconnected</span>");
            return string.Join("", badges);
        }

        private static string BuildFileList(IEnumerable<string> fileNames)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<ul>");
            foreach (string fileName in fileNames ?? Enumerable.Empty<string>())
            {
                sb.AppendLine("<li><a href=\"" + Html(fileName) + "\">" + Html(fileName) + "</a></li>");
            }
            sb.AppendLine("</ul>");
            return sb.ToString();
        }

        private static int MissingPropertyCount(ModelSummary summary)
        {
            if (summary == null || summary.CustomProperties == null) return 0;
            string[] names = { "Part Number", "Description", "Material", "Revision", "Finish" };
            return names.Count(n => string.IsNullOrWhiteSpace(ExportDatasetBuilder.GetProperty(summary.CustomProperties, n)));
        }

        private static string ResolveTitle(ModelSummary summary)
        {
            string path = summary != null ? summary.FilePath : "";
            string name = !string.IsNullOrWhiteSpace(path) ? Path.GetFileName(path) : "";
            return string.IsNullOrWhiteSpace(name) ? "Unsaved Model" : name;
        }

        private static int Count<T>(ICollection<T> items)
        {
            return items != null ? items.Count : 0;
        }

        private static string Html(string value)
        {
            return WebUtility.HtmlEncode(value ?? "");
        }
    }
}
