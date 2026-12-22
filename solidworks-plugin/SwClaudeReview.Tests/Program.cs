using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SwClaudeReview;

namespace SwClaudeReview.Tests
{
    internal static class Program
    {
        private static int Main()
        {
            var tests = new[]
            {
                new SmokeTest("export datasets include CSV/JSON and BOM flags", ExportDatasetContainsCsvJsonAndMissingBomFlags),
                new SmokeTest("export bundle is scoped to reviewed model and includes reader", ExportBundleIsScopedToReviewedModelAndIncludesReader),
                new SmokeTest("property suggestions cover missing standard properties", PropertySuggestionsCoverMissingStandardProperties),
                new SmokeTest("spec sheet draft path does not overwrite", SpecSheetDraftPathDoesNotOverwrite),
                new SmokeTest("spec sheet plan separates drawing template from sheet format", SpecSheetPlanSeparatesDrawingTemplateFromSheetFormat),
                new SmokeTest("spec sheet template resolver skips formats and missing files", SpecSheetTemplateResolverSkipsFormatsAndMissingFiles),
                new SmokeTest("spec sheet format resolver finds repo sheet and skips bad candidates", SpecSheetFormatResolverFindsRepoSheetAndSkipsBadCandidates),
                new SmokeTest("spec sheet format resolver includes product-line template folder", SpecSheetFormatResolverIncludesProductLineTemplateFolder),
                new SmokeTest("conversation context includes model, selection, exports, and question", ConversationContextIncludesModelSelectionExportsAndQuestion),
                new SmokeTest("rate limiter delays only when minute budget would be exceeded", RateLimiterDelaysOnlyWhenMinuteBudgetWouldBeExceeded),
                new SmokeTest("model memory loop builds compact per-model memory", ModelMemoryLoopBuildsCompactPerModelMemory),
                new SmokeTest("Claude reset clears traffic and memory state", ClaudeResetClearsTrafficAndMemoryState),
                new SmokeTest("Claude usage ledger parses usage and writes JSONL shape", ClaudeUsageLedgerParsesAndWritesJsonl),
                new SmokeTest("Ollama request carries system text and screenshot", OllamaRequestCarriesSystemTextAndScreenshot),
                new SmokeTest("Ollama response reader returns assistant text", OllamaResponseReaderReturnsAssistantText),
                new SmokeTest("material resolver matches labeled text using normalized aliases", MaterialResolverMatchesLabeledTextUsingNormalizedAliases),
                new SmokeTest("material resolver refuses an ambiguous material request", MaterialResolverRefusesAmbiguousRequest),
                new SmokeTest("drawing text reader keeps material callouts", DrawingTextReaderKeepsMaterialCallouts),
                new SmokeTest("material catalog reads material names from database XML", MaterialCatalogReadsMaterialNamesFromDatabaseXml),
                new SmokeTest("batch material discovery deduplicates a part per configuration", BatchMaterialDiscoveryDeduplicatesPartPerConfiguration),
                new SmokeTest("batch validation resolves a manual material entry", BatchValidationResolvesManualMaterialEntry),
                new SmokeTest("batch validation accepts an approved skip", BatchValidationAcceptsApprovedSkip),
                new SmokeTest("batch validation rejects all selected rows when one is unknown", BatchValidationRejectsSelectedUnknown),
                new SmokeTest("batch review refresh resolves a manual material entry", BatchReviewRefreshResolvesManualMaterialEntry),
                new SmokeTest("batch review refresh preserves an approved skip", BatchReviewRefreshPreservesApprovedSkip)
            };

            int failures = 0;
            for (int i = 0; i < tests.Length; i++)
            {
                SmokeTest test = tests[i];
                try
                {
                    test.Run();
                    Console.WriteLine("[PASS] " + (i + 1) + "/" + tests.Length + " " + test.Name);
                }
                catch (Exception ex)
                {
                    failures++;
                    Console.Error.WriteLine("[FAIL] " + (i + 1) + "/" + tests.Length + " " + test.Name + ": " + ex.Message);
                }
            }

            if (failures > 0)
            {
                Console.Error.WriteLine("SwClaudeReview smoke tests failed: " + failures + " failure(s).");
                return 1;
            }

            Console.WriteLine("SwClaudeReview smoke tests passed: " + tests.Length + " test(s).");
            return 0;
        }

        private sealed class SmokeTest
        {
            public SmokeTest(string name, Action run)
            {
                Name = name;
                Run = run;
            }

            public string Name { get; private set; }
            public Action Run { get; private set; }
        }

        private static void ExportDatasetContainsCsvJsonAndMissingBomFlags()
        {
            ModelSummary summary = BuildAssemblySummary();
            List<ExportFile> files = ExportDatasetBuilder.BuildFiles(summary, "Missing material on Widget-1").ToList();

            AssertContainsFile(files, "model_summary.csv");
            AssertContainsFile(files, "custom_properties.csv");
            AssertContainsFile(files, "components_bom.csv");
            AssertContainsFile(files, "connections.csv");
            AssertContainsFile(files, "analysis_findings.csv");
            AssertContainsFile(files, "model_summary.json");

            string bom = files.Single(f => f.FileName == "components_bom.csv").Content;
            AssertContains(bom, "Widget-1");
            AssertContains(bom, ",2,");
            AssertContains(bom, "Missing: Material");
        }

        private static void ExportBundleIsScopedToReviewedModelAndIncludesReader()
        {
            ModelSummary summary = BuildAssemblySummary();
            string dir = ExportDatasetBuilder.BuildExportDirectory(summary, "20260507-101500");
            List<ExportFile> files = ExportDatasetBuilder.BuildFiles(summary, "Missing material on Widget-1").ToList();

            AssertContains(dir, @"SwClaudeReviewExports\widget asm\20260507-101500");
            AssertContainsFile(files, "report_reader.html");

            string reader = files.Single(f => f.FileName == "report_reader.html").Content;
            AssertContains(reader, "COMPULOCKS");
            AssertContains(reader, "widget asm.SLDASM");
            AssertContains(reader, "components_bom.csv");
            AssertContains(reader, "Missing material on Widget-1");
        }

        private static void PropertySuggestionsCoverMissingStandardProperties()
        {
            ModelSummary summary = BuildAssemblySummary();
            List<PropertySuggestion> suggestions = PropertySuggestionService.BuildSuggestions(summary).ToList();

            AssertEqual(3, suggestions.Count, "expected three missing standard model properties");
            AssertContains(string.Join("|", suggestions.Select(s => s.PropertyName)), "Material");
            AssertContains(string.Join("|", suggestions.Select(s => s.PropertyName)), "Revision");
            AssertContains(string.Join("|", suggestions.Select(s => s.PropertyName)), "Finish");
            AssertContains(suggestions.Single(s => s.PropertyName == "Revision").SuggestedValue, "A");
        }

        private static void SpecSheetDraftPathDoesNotOverwrite()
        {
            ModelSummary summary = BuildAssemblySummary();
            string path = SpecSheetService.BuildDraftDrawingPath(summary, "20260507-090000", p => p.EndsWith("_spec_sheet_20260507-090000.slddrw", StringComparison.OrdinalIgnoreCase));

            AssertContains(path, "_spec_sheet_20260507-090000_1.slddrw");
        }

        private static void SpecSheetPlanSeparatesDrawingTemplateFromSheetFormat()
        {
            SpecSheetTemplatePlan plan = SpecSheetService.BuildTemplatePlan(
                @"C:\templates\Drawing.DRWDOT",
                @"C:\formats\spec sheet 02.26.slddrt");

            AssertContains(plan.DrawingTemplatePath, ".DRWDOT");
            AssertContains(plan.SheetFormatPath, ".slddrt");
            if (plan.DrawingTemplatePath.EndsWith(".slddrt", StringComparison.OrdinalIgnoreCase))
                throw new Exception("sheet format must not be used as the drawing document template");
        }

        private static void SpecSheetTemplateResolverSkipsFormatsAndMissingFiles()
        {
            string chosen = SpecSheetService.ChooseFirstUsableDrawingTemplate(
                new[]
                {
                    @"C:\formats\spec sheet 02.26.slddrt",
                    @"C:\templates\missing.drwdot",
                    @"C:\templates\Drawing.DRWDOT"
                },
                path => path.EndsWith("Drawing.DRWDOT", StringComparison.OrdinalIgnoreCase));

            AssertContains(chosen, "Drawing.DRWDOT");
        }

        private static void SpecSheetFormatResolverFindsRepoSheetAndSkipsBadCandidates()
        {
            string chosen = SpecSheetService.ChooseFirstUsableSheetFormat(
                new[]
                {
                    @"C:\templates\Drawing.DRWDOT",
                    @"C:\formats\missing.slddrt",
                    @"C:\repo\docs\plugin ref docs\spec sheet 02.26.slddrt"
                },
                path => path.EndsWith("spec sheet 02.26.slddrt", StringComparison.OrdinalIgnoreCase));

            AssertContains(chosen, "spec sheet 02.26.slddrt");
        }

        private static void SpecSheetFormatResolverIncludesProductLineTemplateFolder()
        {
            List<string> candidates = SpecSheetService.BuildSheetFormatCandidatePaths();
            AssertContains(
                string.Join("|", candidates),
                @"Dropbox\Product Team\product line_23.10.19\_Docs & Tamplates\solidworks\Drawing templates\spec sheet 02.26.slddrt");
        }

        private static void ConversationContextIncludesModelSelectionExportsAndQuestion()
        {
            ModelSummary summary = BuildAssemblySummary();
            var selection = new SelectionSummary
            {
                SelectionCount = 1,
                Items = new List<SelectionItemSummary>
                {
                    new SelectionItemSummary { SelectionType = "Face", Name = "Face<1>", Notes = new List<string> { "Planar face" } }
                }
            };

            string context = ClaudeConversationContext.BuildUserContext(
                summary,
                selection,
                @"C:\models\SwClaudeReviewExports\20260507-090000",
                "Prior review text",
                "Can this bracket be made cheaper?");

            AssertContains(context, "Can this bracket be made cheaper?");
            AssertContains(context, "SwClaudeReviewExports");
            AssertContains(context, "Face<1>");
            AssertContains(context, "Prior review text");
        }

        private static void RateLimiterDelaysOnlyWhenMinuteBudgetWouldBeExceeded()
        {
            var governor = new ClaudeTrafficGovernor(10000);
            DateTime start = new DateTime(2026, 5, 7, 10, 30, 0, DateTimeKind.Utc);

            AssertEqual(0, governor.GetRequiredDelayMilliseconds(start, 3000), "first request should not delay");
            governor.Record(start, 3000);
            AssertEqual(0, governor.GetRequiredDelayMilliseconds(start.AddSeconds(5), 4000), "second request should not delay");
            governor.Record(start.AddSeconds(5), 4000);

            int delay = governor.GetRequiredDelayMilliseconds(start.AddSeconds(10), 4000);
            if (delay < 45000 || delay > 51000)
                throw new Exception("expected delay near 50 seconds before exceeding 10k/min, got " + delay + "ms");
        }

        private static void ModelMemoryLoopBuildsCompactPerModelMemory()
        {
            ModelSummary summary = BuildAssemblySummary();
            ModelMemorySnapshot snapshot = ModelMemoryLoop.BuildPreliminary(summary, "C:\\exports\\widget asm\\20260507", "Prior review");

            AssertContains(snapshot.ModelName, "widget asm");
            AssertContains(snapshot.CompactContext, "Assembly");
            AssertContains(snapshot.CompactContext, "components=2");
            AssertContains(snapshot.CompactContext, "missing=Material");
            AssertContains(snapshot.CompactContext, "Prior review");
        }

        private static void ClaudeResetClearsTrafficAndMemoryState()
        {
            ClaudeSessionState.Remember(BuildAssemblySummary(), "C:\\exports\\widget asm", "Prior answer");
            ClaudeSessionState.RateGovernor.Record(DateTime.UtcNow, 9000);

            ClaudeSessionState.Reset();

            AssertEqual(0, ClaudeSessionState.RateGovernor.GetTrackedTokenCount(DateTime.UtcNow), "reset should clear tracked token count");
            if (ClaudeSessionState.LastMemory != null)
                throw new Exception("reset should clear memory snapshot");
        }

        private static void ClaudeUsageLedgerParsesAndWritesJsonl()
        {
            string json = @"{
              ""content"": [{ ""type"": ""text"", ""text"": ""ok"" }],
              ""usage"": {
                ""input_tokens"": 120,
                ""output_tokens"": 34,
                ""cache_creation_input_tokens"": 56,
                ""cache_read_input_tokens"": 78
              }
            }";

            ClaudeUsageRecord record = ClaudeUsageLedger.FromResponseJson(
                BuildAssemblySummary(),
                "AskClaude",
                999,
                2048,
                200,
                true,
                json);

            AssertEqual(999, record.EstimatedTokens, "estimated tokens should be preserved");
            AssertEqual(120, record.InputTokens, "input tokens should be parsed");
            AssertEqual(34, record.OutputTokens, "output tokens should be parsed");
            AssertEqual(56, record.CacheCreationInputTokens, "cache creation tokens should be parsed");
            AssertEqual(78, record.CacheReadInputTokens, "cache read tokens should be parsed");
            AssertContains(record.ToStatusText(), "in=120");
            AssertContains(record.ToJsonLine(), "\"estimated_tokens\":999");
        }

        private static void OllamaRequestCarriesSystemTextAndScreenshot()
        {
            string json = OllamaChat.BuildRequestJson(
                "gemma3:4b",
                "Review mechanical designs concisely.",
                "Review this bracket.",
                new[] { "aW1hZ2UtYnl0ZXM=" });

            AssertContains(json, "\"model\":\"gemma3:4b\"");
            AssertContains(json, "\"stream\":false");
            AssertContains(json, "\"role\":\"system\"");
            AssertContains(json, "Review mechanical designs concisely.");
            AssertContains(json, "Review this bracket.");
            AssertContains(json, "\"images\":[\"aW1hZ2UtYnl0ZXM=\"]");
        }

        private static void OllamaResponseReaderReturnsAssistantText()
        {
            string result = OllamaChat.ReadResponseText("{\"message\":{\"role\":\"assistant\",\"content\":\"Local review complete.\"}}");

            AssertEqual("Local review complete.", result, "Ollama assistant response should be returned");
        }

        private static void MaterialResolverMatchesLabeledTextUsingNormalizedAliases()
        {
            var materials = new[]
            {
                new MaterialDefinition { Database = "Custom Materials.sldmat", Name = "ABS PC" },
                new MaterialDefinition { Database = "SOLIDWORKS Materials.sldmat", Name = "Aluminum 6061-T6" }
            };

            MaterialResolution resolution = MaterialRequestResolver.Resolve("MATERIAL: ABS-PC; FINISH: BLACK", materials);

            AssertEqual(MaterialResolutionStatus.Matched.ToString(), resolution.Status.ToString(), "labeled material should resolve");
            AssertEqual("ABS PC", resolution.Match.Name, "normalized material match should preserve the database name");
        }

        private static void MaterialResolverRefusesAmbiguousRequest()
        {
            var materials = new[]
            {
                new MaterialDefinition { Database = "SOLIDWORKS Materials.sldmat", Name = "Aluminum 6061-T6" },
                new MaterialDefinition { Database = "SOLIDWORKS Materials.sldmat", Name = "Aluminum 6063-T5" }
            };

            MaterialResolution resolution = MaterialRequestResolver.Resolve("Material: aluminum", materials);

            AssertEqual(MaterialResolutionStatus.Ambiguous.ToString(), resolution.Status.ToString(), "ambiguous material must not be auto-selected");
            AssertEqual(2, resolution.Candidates.Count, "both aluminum candidates should be offered for review");
        }

        private static void DrawingTextReaderKeepsMaterialCallouts()
        {
            string text = DrawingMaterialSource.CombineNotes(new[]
            {
                "TITLE: BRACKET",
                "MATERIAL: Aluminum 6061-T6",
                "FINISH: CLEAR ANODIZE"
            });

            AssertContains(text, "MATERIAL: Aluminum 6061-T6");
            AssertContains(text, "FINISH: CLEAR ANODIZE");
        }

        private static void MaterialCatalogReadsMaterialNamesFromDatabaseXml()
        {
            string database = Path.Combine(Path.GetTempPath(), "swclaude-material-catalog-test.sldmat");
            File.WriteAllText(database,
                "<materials><classification name='Metal'><material name='Aluminum 6061-T6'/></classification></materials>");
            try
            {
                List<MaterialDefinition> materials = MaterialDatabaseCatalog.LoadFromDatabasePaths(new[] { database });
                AssertEqual(1, materials.Count, "catalog should read one material definition");
                AssertEqual("Aluminum 6061-T6", materials[0].Name, "catalog should preserve the material name");
                AssertEqual(database, materials[0].Database, "catalog should preserve the source database path");
            }
            finally
            {
                if (File.Exists(database)) File.Delete(database);
            }
        }

        private static void BatchMaterialDiscoveryDeduplicatesPartPerConfiguration()
        {
            var items = new[]
            {
                new BatchMaterialItem { PartPath = @"C:\models\bracket.SLDPRT", Configuration = "Default" },
                new BatchMaterialItem { PartPath = @"C:\models\BRACKET.sldprt", Configuration = "Default" },
                new BatchMaterialItem { PartPath = @"C:\models\bracket.SLDPRT", Configuration = "Machined" }
            };

            List<string> keys = BatchMaterialAssignmentService.BuildUniqueKeys(items);

            AssertEqual(2, keys.Count, "the same part/configuration should appear once while another configuration remains independent");
            AssertContains(string.Join("|", keys), "bracket.sldprt|default");
            AssertContains(string.Join("|", keys), "bracket.sldprt|machined");
        }

        private static void BatchValidationResolvesManualMaterialEntry()
        {
            var item = new BatchMaterialItem { Apply = true, RequestedText = "MATERIAL: ABS-PC", Status = BatchMaterialStatus.NeedsInput };
            BatchValidationResult result = BatchMaterialAssignmentService.ValidateSelected(new[] { item }, BatchTestMaterials());

            if (!result.IsValid) throw new Exception("manual material entry should validate: " + string.Join("|", result.Errors));
            AssertEqual("ABS PC", item.ResolvedMaterial.Name, "manual entry should resolve before apply");
        }

        private static void BatchValidationAcceptsApprovedSkip()
        {
            var item = new BatchMaterialItem { Apply = false, RequestedText = "MATERIAL: Madeupium", Status = BatchMaterialStatus.NeedsInput };
            BatchValidationResult result = BatchMaterialAssignmentService.ValidateSelected(new[] { item }, BatchTestMaterials());

            if (!result.IsValid) throw new Exception("an unchecked unknown row is an approved skip");
            AssertEqual(1, result.SkippedCount, "unchecked item should be counted as skipped");
        }

        private static void BatchValidationRejectsSelectedUnknown()
        {
            var valid = new BatchMaterialItem { Apply = true, RequestedText = "MATERIAL: ABS-PC", Status = BatchMaterialStatus.NeedsInput };
            var unknown = new BatchMaterialItem { Apply = true, RequestedText = "MATERIAL: Madeupium", Status = BatchMaterialStatus.NeedsInput };
            BatchValidationResult result = BatchMaterialAssignmentService.ValidateSelected(new[] { valid, unknown }, BatchTestMaterials());

            if (result.IsValid) throw new Exception("a selected unknown material must block every batch write");
            AssertEqual(1, result.Errors.Count, "selected unknown should produce one validation error");
            if (valid.Applied || unknown.Applied) throw new Exception("validation must not apply any row");
        }

        private static List<MaterialDefinition> BatchTestMaterials()
        {
            return new List<MaterialDefinition>
            {
                new MaterialDefinition { Database = "Custom Materials.sldmat", Name = "ABS PC" },
                new MaterialDefinition { Database = "SOLIDWORKS Materials.sldmat", Name = "Aluminum 6061-T6" }
            };
        }

        private static void BatchReviewRefreshResolvesManualMaterialEntry()
        {
            var item = new BatchMaterialItem
            {
                Apply = false,
                RequestedText = "MATERIAL: ABS-PC",
                Status = BatchMaterialStatus.NeedsInput
            };

            BatchMaterialAssignmentService.RefreshResolutions(new[] { item }, BatchTestMaterials());

            AssertEqual(BatchMaterialStatus.Matched.ToString(), item.Status.ToString(), "manual review entry should resolve before it can be applied");
            AssertEqual("ABS PC", item.ResolvedMaterial.Name, "review refresh should use the configured database match");
            if (!item.Apply) throw new Exception("a resolved manual entry should be selected for batch apply");
        }

        private static void BatchReviewRefreshPreservesApprovedSkip()
        {
            var item = new BatchMaterialItem
            {
                Apply = false,
                RequestedText = "MATERIAL: ABS-PC",
                Status = BatchMaterialStatus.Matched
            };

            BatchMaterialAssignmentService.RefreshResolutions(new[] { item }, BatchTestMaterials());

            if (item.Apply) throw new Exception("resolving rows must not reselect an item the user explicitly skipped");
        }

        private static ModelSummary BuildAssemblySummary()
        {
            return new ModelSummary
            {
                DocumentType = "Assembly",
                FilePath = @"C:\models\widget asm.SLDASM",
                ActiveConfig = "Default",
                AllConfigs = new List<string> { "Default" },
                CustomProperties = new Dictionary<string, string>
                {
                    { "Part Number", "ASM-100" },
                    { "Description", "Widget assembly" },
                    { "Material", "" },
                    { "Revision", "" },
                    { "Finish", "" }
                },
                Mass = new MassSummary { MassKg = 1.25, VolumeM3 = 0.001, SurfaceAreaM2 = 0.25 },
                Components = new List<ComponentSummary>
                {
                    new ComponentSummary
                    {
                        Name = "Widget-1",
                        FilePath = @"C:\models\widget.SLDPRT",
                        Config = "Default",
                        CustomProperties = new Dictionary<string, string>
                        {
                            { "Part Number", "W-001" },
                            { "Description", "Widget body" },
                            { "Material", "" },
                            { "Finish", "Anodized" }
                        },
                        Mass = new MassSummary { MassKg = 0.5 }
                    },
                    new ComponentSummary
                    {
                        Name = "Widget-2",
                        FilePath = @"C:\models\widget.SLDPRT",
                        Config = "Default",
                        CustomProperties = new Dictionary<string, string>
                        {
                            { "Part Number", "W-001" },
                            { "Description", "Widget body" },
                            { "Material", "" },
                            { "Finish", "Anodized" }
                        },
                        Mass = new MassSummary { MassKg = 0.5 }
                    }
                },
                Connections = new List<ConnectionSummary>
                {
                    new ConnectionSummary { ComponentA = "Widget-1", ComponentB = "Widget-2", MateType = "NONE", MateEntities = new List<string>() }
                }
            };
        }

        private static void AssertContainsFile(IEnumerable<ExportFile> files, string fileName)
        {
            if (!files.Any(f => f.FileName == fileName))
                throw new Exception("Missing export file: " + fileName);
        }

        private static void AssertContains(string actual, string expected)
        {
            if (actual == null || actual.IndexOf(expected, StringComparison.OrdinalIgnoreCase) < 0)
                throw new Exception("Expected to find '" + expected + "' in: " + actual);
        }

        private static void AssertEqual(int expected, int actual, string message)
        {
            if (expected != actual)
                throw new Exception(message + ". Expected " + expected + ", got " + actual + ".");
        }

        private static void AssertEqual(string expected, string actual, string message)
        {
            if (!string.Equals(expected, actual, StringComparison.Ordinal))
                throw new Exception(message + ". Expected '" + expected + "', got '" + actual + "'.");
        }
    }
}
