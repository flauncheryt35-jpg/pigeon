
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;

namespace Pigeon
{
    internal class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new MainForm());
        }
    }

    public class MainForm : Form
    {
        private const string Password = "3214qwfel";
        private int attempts = 0;

        private TextBox passwordBox;
        private Label status;

        public MainForm()
        {
            Text = "Pigeon";
            Size = new Size(850, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(0, 25, 160);

            Label title = new Label
            {
                Text = "ВАС ЗАМЕТИЛИ!!!",
                ForeColor = Color.White,
                Font = new Font("Arial", 32, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(190, 30)
            };

            Label eye = new Label
            {
                Text = "●",
                ForeColor = Color.Black,
                Font = new Font("Arial", 150),
                AutoSize = true,
                Location = new Point(340, 110)
            };

            passwordBox = new TextBox
            {
                Location = new Point(275, 330),
                Size = new Size(280, 40),
                Font = new Font("Arial", 18),
                ForeColor = Color.Black,
                BackColor = Color.White,
                UseSystemPasswordChar = true
            };

            Button login = new Button
            {
                Text = "ВВЕСТИ",
                Location = new Point(350, 390),
                Size = new Size(130, 40)
            };

            status = new Label
            {
                Text = "Введите пароль",
                ForeColor = Color.White,
                Font = new Font("Arial", 14),
                AutoSize = true,
                Location = new Point(300, 450)
            };

            Label telegram = new Label
            {
                Text = "НАПИШИТЕ НАМ В TELEGRAM",
                ForeColor = Color.White,
                Font = new Font("Arial", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(245, 520)
            };

            LinkLabel tg = new LinkLabel
            {
                Text = "@noudeath",
                LinkColor = Color.Cyan,
                Font = new Font("Arial", 20, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(355, 560)
            };

            tg.Click += (s, e) =>
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://t.me/noudeath",
                    UseShellExecute = true
                });
            };

            login.Click += CheckPassword;

            passwordBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                    CheckPassword(s, e);
            };

            Controls.Add(title);
            Controls.Add(eye);
            Controls.Add(passwordBox);
            Controls.Add(login);
            Controls.Add(status);
            Controls.Add(telegram);
            Controls.Add(tg);

            Shown += (s, e) => passwordBox.Focus();
        }

        private void CheckPassword(object sender, EventArgs e)
        {
            if (attempts >= 5) return;

            if (passwordBox.Text == Password)
            {
                status.Text = "ДОСТУП РАЗРЕШЁН";
                status.ForeColor = Color.Lime;
                passwordBox.Clear();
            }
            else
            {
                attempts++;
                passwordBox.Clear();

                status.Text =
                    "НЕВЕРНЫЙ ПАРОЛЬ! Осталось: " + (5 - attempts);

                if (attempts == 5)
                {
                    status.Text = "ДЕМОНСТРАЦИЯ ЗАВЕРШЕНА";
                    passwordBox.Enabled = false;
                }
            }
        }
    }
}
