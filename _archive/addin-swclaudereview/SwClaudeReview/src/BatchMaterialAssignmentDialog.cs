using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SwClaudeReview
{
    public sealed class BatchMaterialAssignmentDialog : Form
    {
        private readonly DataGridView _grid;
        private readonly List<BatchMaterialItem> _items;
        private readonly IEnumerable<MaterialDefinition> _materials;

        public BatchMaterialAssignmentDialog(IEnumerable<BatchMaterialItem> items, IEnumerable<MaterialDefinition> materials)
        {
            _items = new List<BatchMaterialItem>(items ?? new BatchMaterialItem[0]);
            _materials = materials ?? new MaterialDefinition[0];

            Text = "Batch Assign Materials";
            StartPosition = FormStartPosition.CenterParent;
            Width = 1180;
            Height = 560;
            MinimizeBox = false;

            var guidance = new Label
            {
                Dock = DockStyle.Top,
                Height = 44,
                Padding = new Padding(10),
                Font = new Font("Segoe UI", 9f),
                Text = "Selected rows will be assigned after validation. Uncheck a row to approve a skip for this run. Edit Requested Material, then choose Resolve Entries before applying."
            };

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9f)
            };
            _grid.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Apply", DataPropertyName = "Apply", Width = 48 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Part", DataPropertyName = "DisplayName", ReadOnly = true, Width = 150 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Configuration", DataPropertyName = "Configuration", ReadOnly = true, Width = 130 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Source", DataPropertyName = "Source", ReadOnly = true, Width = 150 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Requested Material", DataPropertyName = "RequestedText", Width = 210 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Resolved Material", DataPropertyName = "ResolvedName", ReadOnly = true, Width = 180 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Status", DataPropertyName = "StatusMessage", ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 48,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(8)
            };
            var apply = new Button { Text = "Apply Selected", DialogResult = DialogResult.OK, Width = 112, Height = 28 };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 80, Height = 28 };
            var resolve = new Button { Text = "Resolve Entries", Width = 110, Height = 28 };
            resolve.Click += ResolveEntries;
            buttons.Controls.Add(apply);
            buttons.Controls.Add(cancel);
            buttons.Controls.Add(resolve);

            Controls.Add(_grid);
            Controls.Add(guidance);
            Controls.Add(buttons);
            AcceptButton = apply;
            CancelButton = cancel;
            BindItems();
        }

        private void ResolveEntries(object sender, EventArgs e)
        {
            _grid.EndEdit();
            BatchMaterialAssignmentService.RefreshResolutions(_items, _materials);
            BindItems();
        }

        private void BindItems()
        {
            _grid.DataSource = null;
            _grid.DataSource = _items;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _grid.EndEdit();
            base.OnFormClosing(e);
        }
    }
}
