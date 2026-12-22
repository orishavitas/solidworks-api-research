using System.Drawing;
using System.Windows.Forms;

namespace SwClaudeReview
{
    public sealed class MaterialAssignmentDialog : Form
    {
        public MaterialAssignmentDialog(MaterialResolution resolution, string targetName)
        {
            Text = "Confirm Material Assignment";
            StartPosition = FormStartPosition.CenterParent;
            Width = 560;
            Height = 250;
            MinimizeBox = false;
            MaximizeBox = false;

            var summary = new Label
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                Font = new Font("Segoe UI", 9f),
                Text = "Target: " + targetName + "\r\n\r\n" +
                       "Requested text: " + resolution.RequestedText + "\r\n\r\n" +
                       "SOLIDWORKS material: " + resolution.Match.Name + "\r\n" +
                       "Database: " + resolution.Match.Database + "\r\n\r\n" +
                       "Applying also synchronizes the document's Material custom property."
            };

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 48,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(8)
            };
            buttons.Controls.Add(new Button { Text = "Assign Material", DialogResult = DialogResult.OK, Width = 110, Height = 28 });
            buttons.Controls.Add(new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 80, Height = 28 });

            Controls.Add(summary);
            Controls.Add(buttons);
            AcceptButton = (Button)buttons.Controls[0];
            CancelButton = (Button)buttons.Controls[1];
        }
    }
}
