using System;
using System.Windows;

namespace REG
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            if (username == "admin" && password == "1234")
            {
                // Успешный вход - без сообщений
                ListBoxWindow mainMenu = new ListBoxWindow();
                mainMenu.Show();
                this.Close();
            }
            else
            {
                // ТОЛЬКО при ошибке показываем сообщение
                MessageBox.Show("Неверный логин или пароль!",
                               "Ошибка входа",
                               MessageBoxButton.OK,
                               MessageBoxImage.Error);
            }
        }
    }
}