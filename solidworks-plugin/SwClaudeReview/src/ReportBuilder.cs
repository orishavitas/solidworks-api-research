using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace SwClaudeReview
{
    public static class ReportBuilder
    {
        public static string SaveHtmlReport(ModelSummary summary, string claudeResponse, string imagePath)
        {
            string html = BuildHtml(summary, claudeResponse, imagePath);
            string dir = ResolveReportDirectory(summary);
            string stem = ResolveReportStem(summary);
            string date = DateTime.Now.ToString("yyyyMMdd-HHmm");
            string reportPath = Path.Combine(dir, $"{stem}_review_{date}.html");

            File.WriteAllText(reportPath, html, Encoding.UTF8);
            return reportPath;
        }

        public static string BuildHtml(ModelSummary summary, string claudeResponse, string imagePath)
        {
            string imageData = !string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath)
                ? Convert.ToBase64String(File.ReadAllBytes(imagePath))
                : null;

            string imgTag = imageData != null
                ? $"<img src='data:image/png;base64,{imageData}' style='max-width:100%;height:auto;border:1px solid #ccc;'/>"
                : "<p><em>No viewport image captured.</em></p>";

            string body = ConvertMarkdownToHtml(claudeResponse ?? "");
            string filePath = summary != null ? summary.FilePath : "";
            string documentType = summary != null ? summary.DocumentType : "";
            string activeConfig = summary != null ? summary.ActiveConfig : "";

            return $@"<!DOCTYPE html>
<html><head><meta charset='utf-8'/>
<title>Claude Review - {Html(filePath)}</title>
<style>
  body {{ font-family: Segoe UI, Arial, sans-serif; max-width: 900px; margin: 40px auto; color: #222; line-height: 1.45; }}
  h1 {{ font-size: 1.35em; color: #333; border-bottom: 2px solid #0078d4; padding-bottom: 6px; }}
  h2 {{ font-size: 1.08em; color: #0078d4; margin-top: 24px; }}
  h3 {{ font-size: 1em; color: #333; margin-top: 18px; }}
  table {{ border-collapse: collapse; width: 100%; margin: 12px 0; page-break-inside: avoid; }}
  td, th {{ border: 1px solid #ddd; padding: 6px 10px; text-align: left; vertical-align: top; }}
  th {{ background: #f0f0f0; }}
  li {{ margin: 4px 0; }}
  .meta {{ color: #666; font-size: 0.9em; margin-bottom: 20px; }}
  img {{ page-break-inside: avoid; margin: 12px 0 18px; }}
  @media print {{ body {{ margin: 20px; max-width: none; }} }}
</style>
</head><body>
<h1>SolidWorks Claude Review</h1>
<div class='meta'>
  <strong>File:</strong> {Html(filePath)}<br/>
  <strong>Type:</strong> {Html(documentType)} &nbsp;|&nbsp;
  <strong>Config:</strong> {Html(activeConfig)}<br/>
  <strong>Generated:</strong> {DateTime.Now:yyyy-MM-dd HH:mm}
</div>
{imgTag}
<hr/>
{body}
</body></html>";
        }

        private static string ResolveReportDirectory(ModelSummary summary)
        {
            string filePath = summary != null ? summary.FilePath : "";
            string dir = !string.IsNullOrWhiteSpace(filePath) ? Path.GetDirectoryName(filePath) : "";
            return !string.IsNullOrWhiteSpace(dir) && Directory.Exists(dir) ? dir : Path.GetTempPath();
        }

        private static string ResolveReportStem(ModelSummary summary)
        {
            string filePath = summary != null ? summary.FilePath : "";
            string stem = !string.IsNullOrWhiteSpace(filePath)
                ? Path.GetFileNameWithoutExtension(filePath)
                : "unsaved_model";

            if (string.IsNullOrWhiteSpace(stem)) stem = "unsaved_model";
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                stem = stem.Replace(c, '_');
            }
            return stem;
        }

        private static string ConvertMarkdownToHtml(string markdown)
        {
            var sb = new StringBuilder();
            bool inList = false;
            bool inOrderedList = false;

            foreach (string rawLine in markdown.Replace("\r\n", "\n").Split('\n'))
            {
                string line = rawLine.TrimEnd();

                if (string.IsNullOrWhiteSpace(line))
                {
                    CloseLists(sb, ref inList, ref inOrderedList);
                    continue;
                }

                if (line.StartsWith("### "))
                {
                    CloseLists(sb, ref inList, ref inOrderedList);
                    sb.AppendLine("<h3>" + Inline(line.Substring(4)) + "</h3>");
                }
                else if (line.StartsWith("## "))
                {
                    CloseLists(sb, ref inList, ref inOrderedList);
                    sb.AppendLine("<h2>" + Inline(line.Substring(3)) + "</h2>");
                }
                else if (line.StartsWith("# "))
                {
                    CloseLists(sb, ref inList, ref inOrderedList);
                    sb.AppendLine("<h2>" + Inline(line.Substring(2)) + "</h2>");
                }
                else if (Regex.IsMatch(line, @"^\d+\.\s+"))
                {
                    if (!inOrderedList)
                    {
                        CloseLists(sb, ref inList, ref inOrderedList);
                        sb.AppendLine("<ol>");
                        inOrderedList = true;
                    }
                    sb.AppendLine("<li>" + Inline(Regex.Replace(line, @"^\d+\.\s+", "")) + "</li>");
                }
                else if (line.StartsWith("- ") || line.StartsWith("* "))
                {
                    if (!inList)
                    {
                        CloseLists(sb, ref inList, ref inOrderedList);
                        sb.AppendLine("<ul>");
                        inList = true;
                    }
                    sb.AppendLine("<li>" + Inline(line.Substring(2)) + "</li>");
                }
                else
                {
                    CloseLists(sb, ref inList, ref inOrderedList);
                    sb.AppendLine("<p>" + Inline(line) + "</p>");
                }
            }

            CloseLists(sb, ref inList, ref inOrderedList);
            return sb.ToString();
        }

        private static void CloseLists(StringBuilder sb, ref bool inList, ref bool inOrderedList)
        {
            if (inList)
            {
                sb.AppendLine("</ul>");
                inList = false;
            }

            if (inOrderedList)
            {
                sb.AppendLine("</ol>");
                inOrderedList = false;
            }
        }

        private static string Inline(string text)
        {
            string html = Html(text);
            html = Regex.Replace(html, @"\*\*(.+?)\*\*", "<strong>$1</strong>");
            html = Regex.Replace(html, @"`(.+?)`", "<code>$1</code>");
            return html;
        }

        private static string Html(string text)
        {
            return WebUtility.HtmlEncode(text ?? "");
        }
    }
}
