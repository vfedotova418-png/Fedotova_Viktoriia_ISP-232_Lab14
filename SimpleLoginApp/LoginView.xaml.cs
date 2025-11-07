using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SimpleLoginApp
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void OnLoginBtnClicked(object sender, RoutedEventArgs e) {
            var passwordEntered = PasswordBox.Password;
            var usernameEntered = UsernameBox.Text;
            string? envPw = Environment.GetEnvironmentVariable("SimpleLoginAppPassword");
            string? envUn = Environment.GetEnvironmentVariable("SimpleLoginAppUsername");
            var pw = envPw;
            var un = envUn;
            if (envPw == null && envUn == null) {
                MessageBox.Show("Переменные среды не найдены!");
            } else if (pw == passwordEntered && un == usernameEntered) {
                MessageBox.Show($"Добро пожаловать, {usernameEntered}!");
                UsernameBox.Clear();
                PasswordBox.Clear();
            } else {
                MessageBox.Show("Неверные данные");
            }
        }
        public void OnPasswordChanged(object sender, EventArgs e) {
            LoginButton.IsEnabled = !string.IsNullOrEmpty(PasswordBox.Password);
        }
    }
}