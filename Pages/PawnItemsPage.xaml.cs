using LeoLombard.WPF.Models;
using LeoLombard.WPF.Services;
using LeoLombard.WPF.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LeoLombard.WPF.Pages
{
    public partial class PawnItemsPage : Page
    {
        private User _currentUser;
        private DatabaseService _dbService;
        private List<PawnItem> _allItems;

        public PawnItemsPage(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _dbService = new DatabaseService();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _allItems = _dbService.GetAllPawnItems();
                ItemsGrid.ItemsSource = _allItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        // F2: Скрытие кнопки удаления для НЕ Админов (Менеджер не может удалять)
        private void DeleteBtn_Loaded(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (_currentUser.RoleName != "Admin" && _currentUser.RoleID != 1)
            {
                btn.Visibility = Visibility.Collapsed;
            }
        }

        // F3: Визуализация > 1000 (порог 30000 для наглядности)
        private void ItemsGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            var item = e.Row.DataContext as PawnItem;
            if (item != null && item.EstimatedValue > 30000)
            {
                e.Row.Background = new SolidColorBrush(Color.FromRgb(255, 250, 205)); // Светло-желтый
            }
        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e) => LoadData();

        private void AddItemBtn_Click(object sender, RoutedEventArgs e)
        {
            var w = new PawnItemWindow(null);
            w.ShowDialog();
            if (w.IsSaved) LoadData();
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            var item = ((FrameworkElement)sender).DataContext as PawnItem;
            if (item != null)
            {
                var w = new PawnItemWindow(item);
                w.ShowDialog();
                if (w.IsSaved) LoadData();
            }
        }

        // F4: Валидация удаления + Защита прав
        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            // Двойная защита: если кнопку не скрыли, проверим тут
            if (_currentUser.RoleName != "Admin" && _currentUser.RoleID != 1)
            {
                MessageBox.Show("У вас нет прав удалять записи!", "Ошибка доступа", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var item = ((FrameworkElement)sender).DataContext as PawnItem;
            if (item != null)
            {
                if (MessageBox.Show($"Вы уверены, что хотите удалить товар #{item.ItemID}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    try
                    {
                        _dbService.DeletePawnItem(item.ItemID);
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // Заглушка для поиска (если используется в XAML)
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Если нужно, добавь фильтрацию _allItems
        }
    }
}
