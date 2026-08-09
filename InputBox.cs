using System;
using System.Windows.Forms;

namespace tareaentrega
{
    public static class InputBox
    {
        public static string Show(string prompt, string title)
        {
            using (Form form = new Form())
            {
                form.Text = title;
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.ClientSize = new System.Drawing.Size(400, 120);

                Label label = new Label() { Left = 10, Top = 10, Width = 380, Text = prompt };
                TextBox textBox = new TextBox() { Left = 10, Top = 35, Width = 380 };
                Button ok = new Button() { Text = "OK", Left = 220, Width = 80, Top = 70, DialogResult = DialogResult.OK };
                Button cancel = new Button() { Text = "Cancelar", Left = 310, Width = 80, Top = 70, DialogResult = DialogResult.Cancel };

                form.Controls.Add(label);
                form.Controls.Add(textBox);
                form.Controls.Add(ok);
                form.Controls.Add(cancel);

                form.AcceptButton = ok;
                form.CancelButton = cancel;

                var result = form.ShowDialog();
                return result == DialogResult.OK ? textBox.Text : string.Empty;
            }
        }
    }
}
