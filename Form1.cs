using System;
using System.Drawing;
using System.Windows.Forms;
using Бухгалтерия.Helpers;

namespace Бухгалтерия
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            FormBackgroundHelper.Apply(this);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Добро пожаловать, {Session.Login}!";
            lblRole.Text = $"Роль: {Session.Role}";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Close();
        }
    }
}
