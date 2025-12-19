using System.Linq;
using System.Windows;
using System.Windows.Controls;
using LeoLombard.WPF.Models;
using LeoLombard.WPF.Services;
using System.Collections.Generic; // Добавлено для List

namespace LeoLombard.WPF.Pages
{
    public partial class CatalogPage : Page
    {
        private User _user;
        private DatabaseService _dbService;
        private List<PawnItem> _catalogItems; // Кэшируем список товаров

        public CatalogPage(User user)
        {
            InitializeComponent();
            _user = user;
            _dbService = new DatabaseService();
            LoadCatalog();
        }

        private void LoadCatalog()
        {
            // Используем новый правильный метод (Только StatusID = 4)
            _catalogItems = _dbService.GetCatalogItems();
            ProductsList.ItemsSource = _catalogItems;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string search = SearchBox.Text.ToLower().Trim();

            // Если список пустой, нечего искать
            if (_catalogItems == null) return;

            if (!string.IsNullOrWhiteSpace(search))
            {
                // Фильтруем уже загруженный правильный список
                var filtered = _catalogItems
                    .Where(i => i.Description != null && i.Description.ToLower().Contains(search))
                    .ToList();
                ProductsList.ItemsSource = filtered;
            }
            else
            {
                // Если поиск пустой - показываем всё "На продажу"
                ProductsList.ItemsSource = _catalogItems;
            }
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            var item = ((FrameworkElement)sender).DataContext as PawnItem;
            if (item != null)
            {
                CartService.AddToCart(item);
                MessageBox.Show($"{item.Description} добавлен в корзину!", "Корзина", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
