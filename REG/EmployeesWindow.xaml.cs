using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace REG
{
    public partial class EmployeesWindow : Window
    {
        public ObservableCollection<Employee> Employees { get; set; }

        public EmployeesWindow()
        {
            InitializeComponent();
            Employees = new ObservableCollection<Employee>();
            EmployeesDataGrid.ItemsSource = Employees;
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            // Тестовые данные
            Employees.Add(new Employee { FirstName = "Иван", LastName = "Петров", Position = "Разработчик", Department = "IT", HireDate = DateTime.Now.AddDays(-30) });
            Employees.Add(new Employee { FirstName = "Мария", LastName = "Сидорова", Position = "Менеджер", Department = "Продажи", HireDate = DateTime.Now.AddDays(-15) });
            StatusText.Text = $"Количество работников: {Employees.Count}";
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Окно добавления работника
            var addWindow = new EditEmployeeWindow();
            if (addWindow.ShowDialog() == true)
            {
                Employees.Add(addWindow.Employee);
                StatusText.Text = $"Работник добавлен! Всего: {Employees.Count}";
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeesDataGrid.SelectedItem is Employee selectedEmployee)
            {
                // Окно редактирования работника
                var editWindow = new EditEmployeeWindow(selectedEmployee);
                if (editWindow.ShowDialog() == true)
                {
                    // Обновляем данные в списке
                    int index = Employees.IndexOf(selectedEmployee);
                    Employees[index] = editWindow.Employee;
                    EmployeesDataGrid.Items.Refresh();
                    StatusText.Text = "Данные работника обновлены!";
                }
            }
            else
            {
                MessageBox.Show("Выберите работника для редактирования!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeesDataGrid.SelectedItem is Employee selectedEmployee)
            {
                if (MessageBox.Show($"Удалить работника {selectedEmployee.LastName} {selectedEmployee.FirstName}?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    Employees.Remove(selectedEmployee);
                    StatusText.Text = $"Работник удален! Всего: {Employees.Count}";
                }
            }
            else
            {
                MessageBox.Show("Выберите работника для удаления!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Возврат в главное меню
            var mainMenu = new ListBoxWindow();
            mainMenu.Show();
            this.Close();
        }
    }

    public class Employee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public DateTime HireDate { get; set; }
    }
}