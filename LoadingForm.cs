using System;
using System.Drawing;
using System.Windows.Forms;
using Бухгалтерия.Helpers;

namespace Бухгалтерия
{
    public partial class LoadingForm : Form
    {
        private int _progress;

        public LoadingForm()
        {
            InitializeComponent();
            FormBackgroundHelper.Apply(this);
        }

        private void LoadingForm_Load(object sender, EventArgs e)
        {
            _progress = 0;
            progressBar.Value = 0;
            lblPercent.Text = "0%";

            try
            {
                DatabaseHelper.EnsureSchema();
            }
            catch
            {
                // Схема может быть создана вручную через SQL-скрипт
            }

            progressTimer.Start();
        }

        private void ProgressTimer_Tick(object sender, EventArgs e)
        {
            _progress += 2;
            if (_progress > 100)
                _progress = 100;

            progressBar.Value = _progress;
            lblPercent.Text = _progress + "%";

            if (_progress >= 100)
            {
                progressTimer.Stop();
                Hide();
                using (var loginForm = new LoginForm())
                {
                    loginForm.ShowDialog();
                }
                Close();
            }
        }
    }
}
