using System.Drawing;
using System.Windows.Forms;

namespace SwClaudeReview
{
    public class ReviewPanel : UserControl
    {
        public Button ReviewBtn;
        public RichTextBox OutputBox;

        public ReviewPanel()
        {
            ReviewBtn = new Button
            {
                Text = "Review Active Model",
                Dock = DockStyle.Top,
                Height = 34
            };

            OutputBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Consolas", 9f)
            };

            Controls.Add(OutputBox);
            Controls.Add(ReviewBtn);
        }
    }
}
