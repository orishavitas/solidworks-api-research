using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using SolidWorks.Interop.sldworks;

namespace SwClaudeReview
{
    public enum ReviewMode
    {
        DesignReview,
        QcChecklist,
        ConnectionAnalysis,
        SelectionReview,
        FullReport,
        ExportData,
        PropertyAssistant,
        AssignMaterial,
        BatchAssignMaterials,
        SpecSheet,
        AskClaude,
        ResetClaude
    }

    public class ReviewPanel : UserControl
    {
        public Button ReviewBtn;
        public Button QcBtn;
        public Button ConnectionsBtn;
        public Button SelectionBtn;
        public Button FullReportBtn;
        public Button ExportDataBtn;
        public Button PropertyAssistantBtn;
        public Button MaterialBtn;
        public Button BatchMaterialBtn;
        public Button SpecSheetBtn;
        public Button AskClaudeBtn;
        public Button ResetClaudeBtn;
        public TextBox PromptBox;
        public RichTextBox OutputBox;
        private Label _statusLabel;

        private readonly ISldWorks _swApp;
        private ModelSummary _lastSummary;
        private string _lastExportDirectory;
        private string _lastClaudeOutput;

        public ReviewPanel(ISldWorks swApp)
        {
            _swApp = swApp;

            ReviewBtn = CreateButton("Review Active Model");
            QcBtn = CreateButton("QC Checklist");
            ConnectionsBtn = CreateButton("Connection Analysis");
            SelectionBtn = CreateButton("Review Selection");
            FullReportBtn = CreateButton("Full Report");
            ExportDataBtn = CreateButton("Export Data");
            PropertyAssistantBtn = CreateButton("Property Assistant");
            MaterialBtn = CreateButton("Assign Material");
            BatchMaterialBtn = CreateButton("Batch Assign Materials");
            SpecSheetBtn = CreateButton("Generate Spec Sheet");
            AskClaudeBtn = CreateButton("Ask AI");
            ResetClaudeBtn = CreateButton("Reset AI");

            PromptBox = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 24,
                Font = new Font("Segoe UI", 9f)
            };

            _statusLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 8f),
                ForeColor = Color.Gray,
                Text = ""
            };

            OutputBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Consolas", 9f)
            };

            Controls.Add(OutputBox);
            Controls.Add(_statusLabel);
            Controls.Add(AskClaudeBtn);
            Controls.Add(ResetClaudeBtn);
            Controls.Add(PromptBox);
            Controls.Add(MaterialBtn);
            Controls.Add(BatchMaterialBtn);
            Controls.Add(SpecSheetBtn);
            Controls.Add(PropertyAssistantBtn);
            Controls.Add(ExportDataBtn);
            Controls.Add(FullReportBtn);
            Controls.Add(SelectionBtn);
            Controls.Add(ConnectionsBtn);
            Controls.Add(QcBtn);
            Controls.Add(ReviewBtn);

            ReviewBtn.Click += async (sender, e) => await RunReview(ReviewMode.DesignReview);
            QcBtn.Click += async (sender, e) => await RunReview(ReviewMode.QcChecklist);
            ConnectionsBtn.Click += async (sender, e) => await RunReview(ReviewMode.ConnectionAnalysis);
            SelectionBtn.Click += async (sender, e) => await RunReview(ReviewMode.SelectionReview);
            FullReportBtn.Click += async (sender, e) => await RunReview(ReviewMode.FullReport);
            ExportDataBtn.Click += async (sender, e) => await RunReview(ReviewMode.ExportData);
            PropertyAssistantBtn.Click += async (sender, e) => await RunReview(ReviewMode.PropertyAssistant);
            MaterialBtn.Click += async (sender, e) => await RunReview(ReviewMode.AssignMaterial);
            BatchMaterialBtn.Click += async (sender, e) => await RunReview(ReviewMode.BatchAssignMaterials);
            SpecSheetBtn.Click += async (sender, e) => await RunReview(ReviewMode.SpecSheet);
            AskClaudeBtn.Click += async (sender, e) => await RunReview(ReviewMode.AskClaude);
            ResetClaudeBtn.Click += async (sender, e) => await RunReview(ReviewMode.ResetClaude);
        }

        private static Button CreateButton(string text)
        {
            return new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 34
            };
        }

        private async Task RunReview(ReviewMode mode)
        {
            SetButtonsEnabled(false);
            OutputBox.Text = "";

            try
            {
                SetStatus("Extracting model data...");
                ModelSummary summary = ModelExtractor.Extract(_swApp);

                if (summary == null)
                {
                    OutputBox.Text = "No active document open. Open a part or assembly first.";
                    SetStatus("");
                    return;
                }
                _lastSummary = summary;

                string response;
                switch (mode)
                {
                    case ReviewMode.ResetClaude:
                        ClaudeSessionState.Reset(summary);
                        _lastClaudeOutput = "";
                        _lastExportDirectory = "";
                        PromptBox.Text = "";
                        OutputBox.Text = "AI query state reset for this model. Rate counter, recent answer, export pointer, and compact memory are clear.";
                        SetStatus("AI state reset.");
                        break;

                    case ReviewMode.ExportData:
                        SetStatus("Writing CSV and JSON export data...");
                        _lastExportDirectory = ExportDatasetBuilder.SaveToModelFolder(summary, _lastClaudeOutput ?? OutputBox.Text);
                        ClaudeSessionState.Remember(summary, _lastExportDirectory, _lastClaudeOutput ?? OutputBox.Text);
                        OutputBox.Text = "Export data saved:\n" + _lastExportDirectory;
                        SetStatus("Export saved: " + _lastExportDirectory);
                        break;

                    case ReviewMode.PropertyAssistant:
                        await RunPropertyAssistant(summary);
                        break;

                    case ReviewMode.AssignMaterial:
                        await RunMaterialAssignment();
                        break;

                    case ReviewMode.BatchAssignMaterials:
                        await RunBatchMaterialAssignment();
                        break;

                    case ReviewMode.SpecSheet:
                        SetStatus("Writing export data fallback...");
                        _lastExportDirectory = ExportDatasetBuilder.SaveToModelFolder(summary, _lastClaudeOutput ?? OutputBox.Text);
                        ClaudeSessionState.Remember(summary, _lastExportDirectory, _lastClaudeOutput ?? OutputBox.Text);

                        SetStatus("Creating spec sheet draft...");
                        string specSheetPath = SpecSheetService.CreateSpecSheetDraft(_swApp, summary);
                        OutputBox.Text =
                            "Spec sheet draft saved:\n" + specSheetPath +
                            "\n\nBOM/export fallback saved:\n" + _lastExportDirectory;
                        SetStatus("Spec sheet saved: " + specSheetPath);
                        break;

                    case ReviewMode.AskClaude:
                        string question = PromptBox.Text;
                        if (string.IsNullOrWhiteSpace(question))
                        {
                            OutputBox.Text = "Enter a question in the prompt box first.";
                            SetStatus("");
                            return;
                        }

                        SetStatus("Reading current selection...");
                        SelectionSummary askSelection = SelectionExtractor.Extract(_swApp, summary);
                        SetStatus("Collecting preliminary model memory...");
                        ClaudeSessionState.Remember(summary, _lastExportDirectory, _lastClaudeOutput);
                        SetStatus("Asking AI...");
                        response = await ClaudeClient.AskAsync(summary, askSelection, _lastExportDirectory, ClaudeSessionState.LastMemory != null ? ClaudeSessionState.LastMemory.CompactContext : _lastClaudeOutput, question);
                        OutputBox.Text = response;
                        _lastClaudeOutput = response;
                        ClaudeSessionState.Remember(summary, _lastExportDirectory, _lastClaudeOutput);
                        SetStatus("Done. " + LastUsageStatus());
                        break;

                    case ReviewMode.QcChecklist:
                        SetStatus($"Building QC checklist for {summary.DocumentType}...");
                        response = await ClaudeClient.QcChecklistAsync(summary);
                        OutputBox.Text = response;
                        _lastClaudeOutput = response;
                        ClaudeSessionState.Remember(summary, _lastExportDirectory, _lastClaudeOutput);
                        SetStatus("Done. " + LastUsageStatus());
                        break;

                    case ReviewMode.ConnectionAnalysis:
                        if (!IsAssembly(summary))
                        {
                            OutputBox.Text = "Connection Analysis is available for assemblies only. Open an assembly and try again.";
                            SetStatus("");
                            return;
                        }

                        SetStatus("Analyzing assembly connections...");
                        response = await ClaudeClient.ConnectionAnalysisAsync(summary);
                        OutputBox.Text = response;
                        _lastClaudeOutput = response;
                        ClaudeSessionState.Remember(summary, _lastExportDirectory, _lastClaudeOutput);
                        SetStatus("Done. " + LastUsageStatus());
                        break;

                    case ReviewMode.SelectionReview:
                        SetStatus("Reading current selection...");
                        SelectionSummary selection = SelectionExtractor.Extract(_swApp, summary);
                        if (selection == null || selection.SelectionCount == 0 || selection.Items == null || selection.Items.Count == 0)
                        {
                            OutputBox.Text = "No selection found. Select a component, face, edge, feature, body, or dimension and try again.";
                            SetStatus("");
                            return;
                        }

                        SetStatus($"Reviewing {selection.SelectionCount} selected item(s)...");
                        response = await ClaudeClient.SelectionReviewAsync(summary, selection);
                        OutputBox.Text = response;
                        _lastClaudeOutput = response;
                        ClaudeSessionState.Remember(summary, _lastExportDirectory, _lastClaudeOutput);
                        SetStatus("Done. " + LastUsageStatus());
                        break;

                    case ReviewMode.FullReport:
                        SetStatus("Capturing viewport...");
                        string imagePath = ScreenshotCapture.CaptureViewport(_swApp);

                        SetStatus("Sending full report request to AI...");
                        response = await ClaudeClient.FullReportAsync(summary, imagePath);

                        SetStatus("Saving HTML report...");
                        string reportPath = ReportBuilder.SaveHtmlReport(summary, response, imagePath);
                        OutputBox.Text = response + "\n\nHTML report saved:\n" + reportPath;
                        _lastClaudeOutput = response;
                        ClaudeSessionState.Remember(summary, _lastExportDirectory, _lastClaudeOutput);
                        SetStatus("Saved report. " + LastUsageStatus());
                        break;

                    default:
                        SetStatus($"Sending {summary.DocumentType} to AI...");
                        response = await ClaudeClient.ReviewAsync(summary);
                        OutputBox.Text = response;
                        _lastClaudeOutput = response;
                        ClaudeSessionState.Remember(summary, _lastExportDirectory, _lastClaudeOutput);
                        SetStatus("Done. " + LastUsageStatus());
                        break;
                }
            }
            catch (Exception ex)
            {
                OutputBox.Text = "Error: " + ex.Message;
                SetStatus("Failed.");
            }
            finally
            {
                SetButtonsEnabled(true);
            }
        }

        private static bool IsAssembly(ModelSummary summary)
        {
            return summary != null &&
                   string.Equals(summary.DocumentType, "Assembly", StringComparison.OrdinalIgnoreCase);
        }

        private void SetButtonsEnabled(bool enabled)
        {
            ReviewBtn.Enabled = enabled;
            QcBtn.Enabled = enabled;
            ConnectionsBtn.Enabled = enabled;
            SelectionBtn.Enabled = enabled;
            FullReportBtn.Enabled = enabled;
            ExportDataBtn.Enabled = enabled;
            PropertyAssistantBtn.Enabled = enabled;
            MaterialBtn.Enabled = enabled;
            BatchMaterialBtn.Enabled = enabled;
            SpecSheetBtn.Enabled = enabled;
            AskClaudeBtn.Enabled = enabled;
            ResetClaudeBtn.Enabled = enabled;
            PromptBox.Enabled = enabled;
        }

        private void SetStatus(string text)
        {
            if (InvokeRequired)
                Invoke(new Action<string>(SetStatus), text);
            else
                _statusLabel.Text = text;
        }

        private static string LastUsageStatus()
        {
            return ClaudeSessionState.LastUsage != null ? ClaudeSessionState.LastUsage.ToStatusText() : "";
        }

        private async Task RunPropertyAssistant(ModelSummary summary)
        {
            SetStatus("Checking missing properties...");
            var suggestions = new System.Collections.Generic.List<PropertySuggestion>(PropertySuggestionService.BuildSuggestions(summary));
            if (suggestions.Count == 0)
            {
                OutputBox.Text = "No missing standard custom properties found on the active model.";
                SetStatus("");
                return;
            }

            DialogResult result;
            using (var dialog = new PropertyAssistantDialog(suggestions))
            {
                result = dialog.ShowDialog(this);
                suggestions = dialog.Suggestions;
            }

            if (result != DialogResult.OK)
            {
                OutputBox.Text = "Property Assistant canceled. No properties were changed.";
                SetStatus("");
                return;
            }

            await Task.Run(() => { });
            int applied = PropertySuggestionService.ApplySelected(_swApp, suggestions);
            OutputBox.Text = "Applied " + applied + " selected custom propert" + (applied == 1 ? "y." : "ies.");
            SetStatus("Applied " + applied + " property update(s).");
        }

        private async Task RunMaterialAssignment()
        {
            IModelDoc2 activeDocument = _swApp != null ? _swApp.ActiveDoc as IModelDoc2 : null;
            if (activeDocument == null)
            {
                OutputBox.Text = "No active document open. Open a part or a drawing first.";
                SetStatus("");
                return;
            }

            IPartDoc targetPart = activeDocument as IPartDoc;
            IModelDoc2 targetDocument = activeDocument;
            string requestText = PromptBox.Text;

            if (activeDocument is IDrawingDoc)
            {
                var drawing = (IDrawingDoc)activeDocument;
                string drawingText = DrawingMaterialSource.ReadNotes(drawing);
                if (string.IsNullOrWhiteSpace(drawingText))
                {
                    OutputBox.Text = "No drawing-note text was found. Add a callout such as MATERIAL: Aluminum 6061-T6, or enter it in the prompt box.";
                    SetStatus("");
                    return;
                }

                requestText = DrawingMaterialSource.CombineNotes(new[] { PromptBox.Text, drawingText });
                string targetMessage;
                if (!DrawingMaterialSource.TryResolveSingleReferencedPart(drawing, out targetPart, out targetDocument, out targetMessage))
                {
                    OutputBox.Text = targetMessage;
                    SetStatus("");
                    return;
                }
            }

            if (targetPart == null)
            {
                OutputBox.Text = "Material assignment is available for parts, or drawings that reference exactly one part.";
                SetStatus("");
                return;
            }

            SetStatus("Reading installed material databases...");
            var materials = MaterialDatabaseCatalog.Load(_swApp);
            MaterialResolution resolution = MaterialRequestResolver.Resolve(requestText, materials);
            if (resolution.Status != MaterialResolutionStatus.Matched)
            {
                string candidates = resolution.Candidates != null && resolution.Candidates.Count > 0
                    ? "\n\nCandidates:\n- " + string.Join("\n- ", resolution.Candidates)
                    : "";
                OutputBox.Text = resolution.Message + candidates;
                SetStatus("No material was applied.");
                return;
            }

            DialogResult confirmation;
            using (var dialog = new MaterialAssignmentDialog(resolution, targetDocument.GetTitle()))
            {
                confirmation = dialog.ShowDialog(this);
            }

            if (confirmation != DialogResult.OK)
            {
                OutputBox.Text = "Material assignment canceled. No material was changed.";
                SetStatus("");
                return;
            }

            await Task.Run(() => { });
            string result = MaterialAssignmentService.Apply(targetPart, targetDocument, resolution.Match);
            OutputBox.Text = result;
            SetStatus("Material assigned.");
        }

        private Task RunBatchMaterialAssignment()
        {
            SetStatus("Reading installed material databases...");
            var materials = MaterialDatabaseCatalog.Load(_swApp);
            SetStatus("Scanning parts, subassemblies, and drawing notes...");
            var items = BatchMaterialAssignmentService.Discover(_swApp, materials);
            if (items.Count == 0)
            {
                OutputBox.Text = "No eligible part files were found in the active document.";
                SetStatus("");
                return Task.FromResult(0);
            }

            while (true)
            {
                DialogResult dialogResult;
                using (var dialog = new BatchMaterialAssignmentDialog(items, materials))
                {
                    dialogResult = dialog.ShowDialog(this);
                }

                if (dialogResult != DialogResult.OK)
                {
                    BatchMaterialAssignmentService.CloseUnchangedOpenedDocuments(_swApp, items);
                    OutputBox.Text = "Batch material assignment canceled. No materials were changed.";
                    SetStatus("");
                    return Task.FromResult(0);
                }

                BatchValidationResult validation = BatchMaterialAssignmentService.ValidateSelected(items, materials);
                if (!validation.IsValid)
                {
                    MessageBox.Show(this,
                        "No materials were changed. Resolve or uncheck every invalid selected row:\n\n" + string.Join("\n", validation.Errors),
                        "Batch Material Assignment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    continue;
                }

                if (validation.SelectedCount == 0)
                {
                    BatchMaterialAssignmentService.CloseUnchangedOpenedDocuments(_swApp, items);
                    OutputBox.Text = "No material rows were selected. All rows were skipped for this run.";
                    SetStatus("");
                    return Task.FromResult(0);
                }

                DialogResult confirmation = MessageBox.Show(this,
                    "Assign materials to " + validation.SelectedCount + " part configuration(s) and skip " + validation.SkippedCount + " row(s)?",
                    "Confirm Batch Material Assignment", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (confirmation != DialogResult.OK) continue;

                int assigned = 0;
                var errors = new System.Collections.Generic.List<string>();
                foreach (BatchMaterialItem item in items)
                {
                    if (!item.Apply || item.Status == BatchMaterialStatus.Skipped) continue;
                    try
                    {
                        MaterialAssignmentService.Apply(item.Part, item.Model, item.ResolvedMaterial, item.Configuration);
                        item.Applied = true;
                        assigned++;
                    }
                    catch (Exception ex)
                    {
                        errors.Add(item.DisplayName + ": " + ex.Message);
                    }
                }

                BatchMaterialAssignmentService.CloseUnchangedOpenedDocuments(_swApp, items);
                OutputBox.Text = "Assigned materials to " + assigned + " part configuration(s). Skipped " + validation.SkippedCount + " row(s).";
                if (errors.Count > 0)
                {
                    OutputBox.AppendText("\n\nApply errors:\n- " + string.Join("\n- ", errors));
                    SetStatus("Batch completed with " + errors.Count + " apply error(s).");
                }
                else
                {
                    SetStatus("Batch material assignment completed.");
                }
                return Task.FromResult(0);
            }
        }
    }
}
