using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using LeoLombard.WPF.Models;
using LeoLombard.WPF.Services; // <--- ОБЯЗАТЕЛЬНО ЭТА СТРОКА

namespace LeoLombard.WPF.Pages
{
    public partial class CartPage : Page
    {
        private User _user;
        private DatabaseService _dbService;

        public CartPage(User user)
        {
            InitializeComponent();
            _user = user;
            _dbService = new DatabaseService(); // Теперь класс будет виден
            LoadCart();
        }

        private void LoadCart()
        {
            var items = CartService.GetItems();
            CartList.ItemsSource = null;
            CartList.ItemsSource = items;

            // Форматирование валюты
            TotalAmountText.Text = $"{CartService.GetTotalAmount():N0} ₽";

            if (items.Count == 0)
            {
                EmptyCartText.Visibility = Visibility.Visible;
                CheckoutBtn.IsEnabled = false;
            }
            else
            {
                EmptyCartText.Visibility = Visibility.Collapsed;
                CheckoutBtn.IsEnabled = true;
            }
        }

        private void RemoveBtn_Click(object sender, RoutedEventArgs e)
        {
            var item = ((FrameworkElement)sender).DataContext as PawnItem;
            if (item != null)
            {
                CartService.RemoveFromCart(item);
                LoadCart();
            }
        }

        private void CheckoutBtn_Click(object sender, RoutedEventArgs e)
        {
            var items = CartService.GetItems();
            if (items.Count == 0) return;

            if (MessageBox.Show($"Купить {items.Count} товаров на сумму {CartService.GetTotalAmount():N0} ₽?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                // Используем UserID (так поле называется в твоем классе User)
                bool success = _dbService.Checkout(_user.UserID, items);

                if (success)
                {
                    MessageBox.Show("Покупка успешно совершена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    CartService.Clear();
                    LoadCart();
                    // Переход обратно в каталог
                    if (NavigationService != null)
                        NavigationService.Navigate(new CatalogPage(_user));
                }
                else
                {
                    MessageBox.Show("Ошибка при оформлении заказа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}

