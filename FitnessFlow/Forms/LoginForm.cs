using System;
using System.Windows.Forms;
using FitnessFlow.Data;
using FitnessFlow.Services;
using FitnessFlow.Models;

namespace FitnessFlow.Forms
{
    public partial class LoginForm : Form
    {
        private readonly CaptchaService _captcha;
        private readonly AuthService _authService;
        private readonly UserRepository _userRepo;

        public LoginForm()
        {
            InitializeComponent();
            _captcha = new CaptchaService();
            _userRepo = new UserRepository();
            _authService = new AuthService(_userRepo);
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            lblCaptcha.Text = _captcha.Generate();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_captcha.Validate(txtCaptcha.Text))
                {
                    lblCaptcha.Text = _captcha.Generate();
                    txtCaptcha.Clear();
                    MessageBox.Show("CAPTCHA введена неверно.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                User user = _authService.Login(txtLogin.Text.Trim(), txtPassword.Text);
                MainForm mainForm = new MainForm(user);
                mainForm.Show();
                Hide();
            }
            catch (Exception ex)
            {
                lblCaptcha.Text = _captcha.Generate();
                txtCaptcha.Clear();
                MessageBox.Show(ex.Message, "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm regForm = new RegisterForm();
            regForm.ShowDialog();
        }
    }
}