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
using LeoLombard.WPF.Services;
using LeoLombard.WPF.Windows;

namespace LeoLombard.WPF.Pages
{
    public partial class CustomersPage : Page
    {
        private User _currentUser;
        private DatabaseService _dbService;
        private List<Customer> _allCustomers; // Храним полный список для поиска

        public CustomersPage(User user)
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
                // Загружаем всех клиентов
                _allCustomers = _dbService.GetAllCustomers();
                CustomersGrid.ItemsSource = _allCustomers;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Поиск при вводе текста
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchBox.Text.ToLower();

            if (_allCustomers != null)
            {
                var filtered = _allCustomers.Where(c =>
                    c.FullName.ToLower().Contains(searchText) ||
                    c.Phone.Contains(searchText) ||
                    (c.Email != null && c.Email.ToLower().Contains(searchText))
                ).ToList();

                CustomersGrid.ItemsSource = filtered;
            }
        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void AddCustomerBtn_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно создания (передаем null)
            CustomerWindow window = new CustomerWindow(null);
            window.ShowDialog(); // Ждем закрытия окна

            if (window.IsSaved)
            {
                LoadData(); // Обновляем таблицу, если сохранили
                // Можно добавить уведомление, например в статус-бар (позже)
            }
        }


        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            Customer selectedCustomer = ((FrameworkElement)sender).DataContext as Customer;
            if (selectedCustomer != null)
            {
                // Открываем окно редактирования (передаем клиента)
                CustomerWindow window = new CustomerWindow(selectedCustomer);
                window.ShowDialog();

                if (window.IsSaved)
                {
                    LoadData(); // Обновляем таблицу
                }
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            var customer = ((FrameworkElement)sender).DataContext as Customer;
            if (customer == null) return;

            if (MessageBox.Show($"Удалить клиента {customer.FullName}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    _dbService.DeleteCustomer(customer.CustomerID);
                    LoadData(); // Обновить таблицу
                }
                catch (System.Data.SqlClient.SqlException ex)
                {
                    // Ошибка 547 = FK Constraint Conflict (Связанные данные)
                    if (ex.Number == 547)
                    {
                        MessageBox.Show("Невозможно удалить клиента, так как у него есть активные залоги или история операций.\n\nСначала удалите все вещи этого клиента.", "Ошибка целостности", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Ошибка БД: " + ex.Message);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }

    }
}
