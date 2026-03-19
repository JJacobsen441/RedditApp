using System;

namespace RedditApp.Helpers
{
    public class InputDialog : Form
    {
        private TextBox textBox;
        private Button okButton;
        private Button cancelButton;

        public string InputText => textBox.Text;

        public InputDialog(string prompt)
        {
            this.Text = "Input";
            this.Width = 300;
            this.Height = 200;

            Label label = new Label() { Left = 10, Top = 10, Text = prompt, Width = 260 };

            textBox = new TextBox() { 
                Left = 10, 
                Top = 30, 
                Width = 260, 
                Height = 50, 
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                AcceptsReturn = true,    // ✅ Enter adds a new line
                AcceptsTab = true
            };

            okButton = new Button() { Text = "OK", Left = 110, Width = 75, Top = 110, DialogResult = DialogResult.OK };
            cancelButton = new Button() { Text = "Cancel", Left = 195, Width = 75, Top = 110, DialogResult = DialogResult.Cancel };

            this.Controls.Add(label);
            this.Controls.Add(textBox);
            this.Controls.Add(okButton);
            this.Controls.Add(cancelButton);

            this.AcceptButton = okButton;
            this.CancelButton = cancelButton;
        }
    }
}