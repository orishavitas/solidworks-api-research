using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SwClaudeReview
{
    public class PropertyAssistantDialog : Form
    {
        private readonly DataGridView _grid;

        public List<PropertySuggestion> Suggestions { get; private set; }

        public PropertyAssistantDialog(IEnumerable<PropertySuggestion> suggestions)
        {
            Suggestions = (suggestions ?? Enumerable.Empty<PropertySuggestion>()).ToList();

            Text = "Property Assistant";
            StartPosition = FormStartPosition.CenterParent;
            Width = 760;
            Height = 420;
            MinimizeBox = false;
            MaximizeBox = false;

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9f)
            };

            _grid.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Apply", DataPropertyName = "Apply", Width = 54 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Property", DataPropertyName = "PropertyName", ReadOnly = true, Width = 120 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Current", DataPropertyName = "CurrentValue", ReadOnly = true, Width = 130 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Suggested", DataPropertyName = "SuggestedValue", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Reason", DataPropertyName = "Reason", ReadOnly = true, Width = 180 });
            _grid.DataSource = Suggestions;

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(8)
            };

            var applyButton = new Button { Text = "Apply Selected", DialogResult = DialogResult.OK, Width = 110, Height = 28 };
            var cancelButton = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 80, Height = 28 };
            buttonPanel.Controls.Add(applyButton);
            buttonPanel.Controls.Add(cancelButton);

            Controls.Add(_grid);
            Controls.Add(buttonPanel);
            AcceptButton = applyButton;
            CancelButton = cancelButton;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _grid.EndEdit();
            base.OnFormClosing(e);
        }
    }
}
