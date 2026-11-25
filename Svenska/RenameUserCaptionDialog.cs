using System;
using System.Drawing;
using System.Windows.Forms;

namespace Svenska
{
    /// <summary>Edits the variable suffix after the immutable "User N - " prefix (LesMots).</summary>
    public class RenameUserCaptionDialog : Form
    {
        public const int MaxSuffixLength = 24;
        private readonly TextBox _textBox;

        public string EnteredSuffix { get; private set; }

        public RenameUserCaptionDialog (int userOneBased, string initialSuffix)
        {
            EnteredSuffix = "";
            Text = "User label";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;

            string prefix = "User " + userOneBased.ToString() + " - ";
            Label prefixLabel = new Label();
            prefixLabel.AutoSize = true;
            prefixLabel.Location = new Point(12, 16);
            prefixLabel.Text = prefix;
            Controls.Add(prefixLabel);

            int textBoxLeft = prefixLabel.Right + 4;
            int textBoxWidth = Math.Max(
                80,
                TextRenderer.MeasureText(new string('W', MaxSuffixLength), Font).Width + 12);
            _textBox = new TextBox();
            _textBox.Location = new Point(textBoxLeft, 13);
            _textBox.Width = textBoxWidth;
            _textBox.MaxLength = MaxSuffixLength;
            _textBox.Text = initialSuffix ?? "";
            Controls.Add(_textBox);

            int clientW = Math.Max(textBoxLeft + textBoxWidth + 24, 300);
            ClientSize = new Size(clientW, 100);

            Button buttonOk = new Button();
            buttonOk.Text = "OK";
            buttonOk.DialogResult = DialogResult.None;
            buttonOk.Location = new Point(clientW - 168, 66);
            buttonOk.Width = 75;
            buttonOk.Click += buttonOk_Click;
            Controls.Add(buttonOk);

            Button buttonCancel = new Button();
            buttonCancel.Text = "Cancel";
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(clientW - 87, 66);
            buttonCancel.Width = 75;
            Controls.Add(buttonCancel);

            AcceptButton = buttonOk;
            CancelButton = buttonCancel;
        }

        private void buttonOk_Click (object sender, EventArgs e)
        {
            EnteredSuffix = (_textBox.Text ?? "").Trim();
            if (EnteredSuffix.Length > MaxSuffixLength)
                EnteredSuffix = EnteredSuffix.Substring(0, MaxSuffixLength);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
