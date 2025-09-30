using System;
using System.Windows;

namespace REG
{
    public partial class EditRoomWindow : Window
    {
        public Room Room { get; set; }

        public EditRoomWindow(Room room)
        {
            InitializeComponent();
            Room = room;

            // Заполняем поля данными комнаты
            NumberTextBox.Text = room.RoomNumber;
            FloorTextBox.Text = room.Floor.ToString();
            TypeTextBox.Text = room.RoomType;
            PriceTextBox.Text = room.Price.ToString();
            CapacityTextBox.Text = room.Capacity.ToString();
            StatusTextBox.Text = room.Status;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Обновляем данные комнаты
            Room.RoomNumber = NumberTextBox.Text;
            Room.Floor = int.Parse(FloorTextBox.Text);
            Room.RoomType = TypeTextBox.Text;
            Room.Price = decimal.Parse(PriceTextBox.Text);
            Room.Capacity = int.Parse(CapacityTextBox.Text);
            Room.Status = StatusTextBox.Text;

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