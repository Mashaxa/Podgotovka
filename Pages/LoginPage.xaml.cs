using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Podgotovka.Helpers;
using Podgotovka.Models;

namespace Podgotovka.Pages
{
    public partial class LoginPage : Page
    {
        private Frame _mainFrame;
        private int _loginAttempts = 0;
        private bool _isBlocked = false;
        private string _captchaCode = "";

        public LoginPage(Frame frame)
        {
            InitializeComponent();
            _mainFrame = frame;
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            if (_isBlocked)
            {
                tbError.Text = $"Подождите {(int)progressBlock.Value} секунд";
                return;
            }

            string login = tbLogin.Text.Trim();
            string password = pbPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                tbError.Text = "Заполните логин и пароль";
                return;
            }

            if (_loginAttempts >= 1)
            {
                if (string.IsNullOrEmpty(tbCaptcha.Text) || tbCaptcha.Text.Trim() != _captchaCode)
                {
                    tbError.Text = "Неверная CAPTCHA";
                    tbCaptcha.Text = "";
                    await BlockLogin();
                    return;
                }
            }

            using (var context = new AISModelEntities())
            {
                var user = context.Employees
                    .Include("Statuses")
                    .Include("Specialties")
                    .Include("Roles")
                    .FirstOrDefault(u => u.Login == login && u.Password == password);

                if (user == null)
                {
                    tbError.Text = "Неверный логин или пароль";
                    _loginAttempts++;
                    if (_loginAttempts >= 1) ShowCaptcha();
                    return;
                }

                UserSession.CurrentUser = user;
                NavigateToRolePage(user.Role ?? 0);
            }
        }

        private void ShowCaptcha()
        {
            lblCaptcha.Visibility = Visibility.Visible;
            captchaCanvas.Visibility = Visibility.Visible;
            tbCaptcha.Visibility = Visibility.Visible;
            _captchaCode = CaptchaGenerator.GenerateCaptcha(captchaCanvas);
        }

        private async Task BlockLogin()
        {
            _isBlocked = true;
            progressBlock.Visibility = Visibility.Visible;
            tbBlock.Visibility = Visibility.Visible;

            for (int i = 10; i >= 0; i--)
            {
                progressBlock.Value = i;
                tbBlock.Text = $"Блокировка {i} сек.";
                await Task.Delay(1000);
            }

            progressBlock.Visibility = Visibility.Collapsed;
            tbBlock.Visibility = Visibility.Collapsed;
            _isBlocked = false;
            tbCaptcha.Text = "";
            _captchaCode = CaptchaGenerator.GenerateCaptcha(captchaCanvas);
        }

        private void NavigateToRolePage(int roleId)
        {
            switch (roleId)
            {
                case 1: _mainFrame.Navigate(new EmployeesPage(_mainFrame)); break;
                case 2: _mainFrame.Navigate(new TeacherPage(_mainFrame)); break;
                case 3: _mainFrame.Navigate(new HeadPage(_mainFrame)); break;
                default: _mainFrame.Navigate(new LoginPage(_mainFrame)); break;
            }
        }

        private void CbShowPassword_Checked(object sender, RoutedEventArgs e)
        {
            tbPasswordVisible.Text = pbPassword.Password;
            tbPasswordVisible.Visibility = Visibility.Visible;
            pbPassword.Visibility = Visibility.Collapsed;
        }

        private void CbShowPassword_Unchecked(object sender, RoutedEventArgs e)
        {
            pbPassword.Password = tbPasswordVisible.Text;
            pbPassword.Visibility = Visibility.Visible;
            tbPasswordVisible.Visibility = Visibility.Collapsed;
        }
    }
}