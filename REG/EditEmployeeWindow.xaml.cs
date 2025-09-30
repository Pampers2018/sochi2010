using System;
using System.Windows;

namespace REG
{
    public partial class EditEmployeeWindow : Window
    {
        public Employee Employee { get; set; }

        public EditEmployeeWindow()
        {
            InitializeComponent();
            Employee = new Employee { HireDate = DateTime.Now };
        }

        public EditEmployeeWindow(Employee employee)
        {
            InitializeComponent();
            Employee = employee;
            LastNameTextBox.Text = employee.LastName;
            FirstNameTextBox.Text = employee.FirstName;
            PositionTextBox.Text = employee.Position;
            DepartmentTextBox.Text = employee.Department;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text) || string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                MessageBox.Show("Заполните фамилию и имя!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Employee.LastName = LastNameTextBox.Text;
            Employee.FirstName = FirstNameTextBox.Text;
            Employee.Position = PositionTextBox.Text;
            Employee.Department = DepartmentTextBox.Text;

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}