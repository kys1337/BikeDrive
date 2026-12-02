using System;
using System.Data.SqlClient;
using System.Windows;
using BikeDrive.WPF.Services;

namespace BikeDrive.WPF.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow() { InitializeComponent(); }

        private void OnLogin(object sender, RoutedEventArgs e)
        {
            try
            {
                var user = AuthService.Authenticate(TbLogin.Text.Trim(), PbPassword.Password.Trim());
                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                new ProductsWindow(user).Show();
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Ошибка БД.\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnGuest(object sender, RoutedEventArgs e)
        {
            new ProductsWindow(null).Show();
            Close();
        }
    }
}