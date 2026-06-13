using System;
using System.Drawing;
using System.Windows.Forms;
using Бухгалтерия.Helpers;

namespace Бухгалтерия
{
    public partial class LoginForm : Form
    {
        private readonly Timer _clockTimer;
        private bool _captchaPassed;
        private bool _passwordVisible;

        public LoginForm()
        {
            InitializeComponent();
            FormBackgroundHelper.Apply(this);
            _clockTimer = new Timer { Interval = 1000 };
            _clockTimer.Tick += ClockTimer_Tick;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            UpdateClock();
            _clockTimer.Start();
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _clockTimer.Stop();
            _clockTimer.Dispose();
        }

        private void ClockTimer_Tick(object sender, EventArgs e)
        {
            UpdateClock();
        }

        private void UpdateClock()
        {
            
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            _passwordVisible = !_passwordVisible;
            txtPassword.UseSystemPasswordChar = !_passwordVisible;
            btnTogglePassword.Text = _passwordVisible ? "👁" : "🙈";
        }

        private void btnOpenCaptcha_Click(object sender, EventArgs e)
        {
            using (var captchaForm = new PuzzleCaptchaForm())
            {
                if (captchaForm.ShowDialog() == DialogResult.OK)
                {
                    _captchaPassed = true;
                    lblCaptchaStatus.Text = "Капча пройдена ✓";
                    lblCaptchaStatus.ForeColor = Color.Black;
                }
                else
                {
                    _captchaPassed = false;
                    lblCaptchaStatus.Text = "Капча не пройдена";
                    lblCaptchaStatus.ForeColor = Color.Black;
                }
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Авторизация",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_captchaPassed)
            {
                MessageBox.Show("Сначала пройдите проверку капчи.", "Авторизация",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!DatabaseHelper.TryLogin(login, password, out int userId, out string role))
                {
                    MessageBox.Show("Неверный логин или пароль.", "Авторизация",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Session.UserId = userId;
                Session.Login = login;
                Session.Role = role;

                Hide();
                using (Form roleForm = CreateRoleForm(role))
                {
                    roleForm.ShowDialog();
                }
                _captchaPassed = false;
                lblCaptchaStatus.Text = string.Empty;
                txtLogin.Clear();
                txtPassword.Clear();
                Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Hide();
            using (var registerForm = new RegisterForm())
            {
                registerForm.ShowDialog();
            }
            Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private static Form CreateRoleForm(string role)
        {
            switch (role)
            {
                case "admin":
                    return new AdminForm();
                case "accountant":
                    return new AccountantForm();
                default:
                    return new UserForm();
            }
        }
    }
}
