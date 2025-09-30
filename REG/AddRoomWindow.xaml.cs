using System;
using System.Windows;

namespace REG
{
    public partial class AddRoomWindow : Window
    {
        public Room NewRoom { get; set; }

        public AddRoomWindow()
        {
            InitializeComponent();
            NewRoom = new Room();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RoomNumberTextBox.Text))
            {
                MessageBox.Show("Введите номер комнаты!");
                return;
            }

            // Сохраняем данные
            NewRoom.RoomNumber = RoomNumberTextBox.Text;
            NewRoom.Floor = int.Parse(FloorTextBox.Text);
            NewRoom.RoomType = RoomTypeTextBox.Text;
            NewRoom.Price = decimal.Parse(PriceTextBox.Text);
            NewRoom.Capacity = int.Parse(CapacityTextBox.Text);
            NewRoom.Status = "Свободна"; // Статус по умолчанию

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