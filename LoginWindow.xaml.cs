using System;
using System.Windows;
using Core;

namespace Marketplace
{
    public partial class LoginWindow : Window
    {
        public LoginWindow() { InitializeComponent(); }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Core.Core.CurrentUser = Core.Core.Login(txtLogin.Text, txtPassword.Password);
                var main = new MainWindow();
                main.Show();
                this.Close();
            }
            catch (Exception ex) { lblError.Text = ex.Message; }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            new RegisterWindow().Show();
            this.Close();
        }
    }
}