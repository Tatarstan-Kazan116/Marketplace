using Core;
using System;
using System.Data.SqlClient;
using System.Windows;

namespace Marketplace
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow() { InitializeComponent(); }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Core.Core.Register(txtLogin.Text, txtPassword.Password, txtPassword2.Password);
                MessageBox.Show("Регистрация успешна! Войдите в систему.");
                new LoginWindow().Show();
                this.Close();
            }
            catch (Exception ex) { lblError.Text = ex.Message; }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            this.Close();
        }
    }
}