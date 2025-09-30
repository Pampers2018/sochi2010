using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace REG
{
    public partial class UsersWindow : Window
    {
        public ObservableCollection<User> Users { get; set; }

        public UsersWindow()
        {
            InitializeComponent();
            Users = new ObservableCollection<User>();
            UsersDataGrid.ItemsSource = Users;
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            // Тестовые данные
            Users.Add(new User
            {
                Username = "admin",
                Role = "Главный администратор",
                EmployeeName = "Иванов И.И.",
                Status = "Активен"
            });
            Users.Add(new User
            {
                Username = "cleaner1",
                Role = "Обслуживающий персонал",
                EmployeeName = "Петрова М.С.",
                Status = "Активен"
            });
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Добавление нового пользователя");
            // Здесь будет окно добавления пользователя
        }

        private void EditUser_Click(object sender, RoutedEventArgs e)
        {
            if (UsersDataGrid.SelectedItem != null)
            {
                MessageBox.Show("Редактирование пользователя");
                // Здесь будет окно редактирования
            }
        }

        private void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (UsersDataGrid.SelectedItem != null)
            {
                MessageBox.Show("Удаление пользователя");
                // Здесь будет удаление
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Возврат в главное меню
            ListBoxWindow mainMenu = new ListBoxWindow();
            mainMenu.Show();
            this.Close();
        }
    }

    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string EmployeeName { get; set; }
        public string Status { get; set; }
    }
}