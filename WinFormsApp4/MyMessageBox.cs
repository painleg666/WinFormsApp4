using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp4
{
    public partial class MyMessageBox : Form
    {
        public MyMessageBox(string message)
        {
            

            this.Text = ""; // без заголовка
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new Size(350, 150);
            this.BackColor = Color.White;

            // ⚠️ Иконка Warning
            PictureBox iconBox = new PictureBox();
            iconBox.Size = new Size(48, 48);
            iconBox.Location = new Point(20, (this.ClientSize.Height - iconBox.Height) / 2 - 20);
            iconBox.Image = SystemIcons.Warning.ToBitmap();
            this.Controls.Add(iconBox);

            // 📝 Текст по центру
            Label lblMessage = new Label();
            lblMessage.Text = message;
            lblMessage.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblMessage.Location = new Point(80, 30);
            lblMessage.Size = new Size(240, 60);
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblMessage);

            // ✅ Кнопка "Понял" по центру снизу
            Button btnOk = new Button();
            btnOk.Text = "Я Понял";
            btnOk.Size = new Size(100, 30);
            btnOk.Location = new Point((this.ClientSize.Width - btnOk.Width) / 2, this.ClientSize.Height - 40);
            btnOk.DialogResult = DialogResult.OK;
            this.Controls.Add(btnOk);

            this.AcceptButton = btnOk;
        }

        public static void Show(string message)
        {
            using (var msg = new MyMessageBox(message))
            {
                msg.ShowDialog();
            }
        }
    }
}
