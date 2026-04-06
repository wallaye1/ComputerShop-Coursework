using System.Windows;
using System.Collections.Generic;

namespace ComputerShopWPF
{
    public partial class MainWindow : Window
    {
        private ShopManager manager;

        public MainWindow()
        {
            InitializeComponent();
            manager = new ShopManager();
            RefreshGrid(manager.GetAll()); // При старті одразу завантажуємо всі дані
        }

        // ГОЛОВНА МАГІЯ: Перетворюємо об'єкти з бази на "рядки для таблиці"
        private void RefreshGrid(IEnumerable<Computer> computers)
        {
            var displayList = new List<ComputerDisplayItem>();

            foreach (var c in computers)
            {
                var item = new ComputerDisplayItem
                {
                    Id = c.Id,
                    Manufacturer = c.Manufacturer,
                    Price = c.Price,
                    Type = c.GetType().Name // Автоматично підставить "PC" або "Laptop"
                };

                // Заповнюємо колонку "Деталі" залежно від типу
                if (c is PC pc)
                {
                    item.Details = $"Модель: {pc.Model} | Корпус: {pc.CaseType} | RAM: {pc.Ram}GB | Диск: {pc.Disk}";
                }
                else if (c is Laptop lap)
                {
                    item.Details = $"Екран: {lap.ScreenDiagonal}\" | Динаміки: {lap.Speakers} | RAM: {lap.Ram}GB | Диск: {lap.Disk}";
                }

                displayList.Add(item);
            }

            // Віддаємо таблиці готові "сплющені" дані
            MainDataGrid.ItemsSource = displayList;
        }

        // Обробники кнопок (Викликають менеджера і просять оновити таблицю)
        private void BtnShowAll_Click(object sender, RoutedEventArgs e) => RefreshGrid(manager.GetAll());
        private void BtnShowPCs_Click(object sender, RoutedEventArgs e) => RefreshGrid(manager.GetPCsSortedByPrice());
        private void BtnShowLaptops_Click(object sender, RoutedEventArgs e) => RefreshGrid(manager.GetAllLaptops());
        private void BtnAvailableLaptops_Click(object sender, RoutedEventArgs e) => RefreshGrid(manager.GetAvailableLaptops());

        private void BtnSearchBrand_Click(object sender, RoutedEventArgs e)
        {
            string brand = TxtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(brand))
            {
                RefreshGrid(manager.GetLaptopsByBrand(brand));
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            // Перевіряємо, чи користувач реально клікнув на якийсь рядок у таблиці
            if (MainDataGrid.SelectedItem is ComputerDisplayItem selectedItem)
            {
                // Стандартне віконце підтвердження Windows
                var result = MessageBox.Show($"Ви точно хочете видалити пристрій ID: {selectedItem.Id}?", 
                                             "Підтвердження видалення", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                
                if (result == MessageBoxResult.Yes)
                {
                    manager.RemoveById(selectedItem.Id); // Логіка видаляє
                    RefreshGrid(manager.GetAll());       // Інтерфейс оновлюється
                }
            }
            else
            {
                MessageBox.Show("Спочатку виберіть пристрій у таблиці!", "Увага", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}