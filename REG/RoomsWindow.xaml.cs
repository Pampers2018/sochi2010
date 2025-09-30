using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace REG
{
    public partial class RoomsWindow : Window
    {
        public ObservableCollection<Room> Rooms { get; set; }

        public RoomsWindow()
        {
            InitializeComponent();
            Rooms = new ObservableCollection<Room>();
            RoomsDataGrid.ItemsSource = Rooms;
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            // Тестовые данные
            Rooms.Add(new Room
            {
                RoomNumber = "101",
                Floor = 1,
                RoomType = "Стандарт",
                Status = "Свободна",
                Price = 2500,
                Capacity = 2,
                Description = "Одноместный стандартный номер"
            });

            Rooms.Add(new Room
            {
                RoomNumber = "205",
                Floor = 2,
                RoomType = "Люкс",
                Status = "Занята",
                Price = 5000,
                Capacity = 3,
                Description = "Трехместный люкс с видом на море"
            });

            StatusText.Text = $"Всего комнат: {Rooms.Count}";
        }

        private void AddRoom_Click(object sender, RoutedEventArgs e)
        {
            // ОТКРЫВАЕМ ОКНО ДОБАВЛЕНИЯ КОМНАТЫ
            AddRoomWindow addWindow = new AddRoomWindow();

            if (addWindow.ShowDialog() == true)
            {
                // Добавляем новую комнату в список
                Rooms.Add(addWindow.NewRoom);
                StatusText.Text = $"Комната {addWindow.NewRoom.RoomNumber} добавлена! Всего: {Rooms.Count}";
            }
        }

        private void EditRoom_Click(object sender, RoutedEventArgs e)
        {
            if (RoomsDataGrid.SelectedItem is Room selectedRoom)
            {
                // ОТКРЫВАЕМ ОКНО РЕДАКТИРОВАНИЯ КОМНАТЫ
                EditRoomWindow editWindow = new EditRoomWindow(selectedRoom);
                if (editWindow.ShowDialog() == true)
                {
                    // Обновляем DataGrid
                    RoomsDataGrid.Items.Refresh();
                    StatusText.Text = $"Комната {selectedRoom.RoomNumber} обновлена!";
                }
            }
            else
            {
                MessageBox.Show("Выберите комнату для редактирования!");
            }
        }

        private void DeleteRoom_Click(object sender, RoutedEventArgs e)
        {
            if (RoomsDataGrid.SelectedItem is Room selectedRoom)
            {
                if (MessageBox.Show($"Удалить комнату {selectedRoom.RoomNumber}?",
                    "Подтверждение удаления", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    Rooms.Remove(selectedRoom);
                    StatusText.Text = $"Комната удалена! Всего: {Rooms.Count}";
                }
            }
            else
            {
                MessageBox.Show("Выберите комнату для удаления!");
            }
        }

        private void UpdateStatus_Click(object sender, RoutedEventArgs e)
        {
            if (RoomsDataGrid.SelectedItem is Room selectedRoom)
            {
                MessageBox.Show($"Изменяем статус комнаты {selectedRoom.RoomNumber}");
                // Здесь будет изменение статуса
            }
            else
            {
                MessageBox.Show("Выберите комнату для изменения статуса!");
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

    public class Room
    {
        public string RoomNumber { get; set; }
        public int Floor { get; set; }
        public string RoomType { get; set; }
        public string Status { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public string Description { get; set; }
    }
}