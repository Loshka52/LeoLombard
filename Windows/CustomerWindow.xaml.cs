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
using System.Windows.Shapes;
using LeoLombard.WPF.Models;
using LeoLombard.WPF.Services;

namespace LeoLombard.WPF.Windows
{
    public partial class CustomerWindow : Window
    {
        private Customer _customer;
        private DatabaseService _dbService;

        // Свойство, чтобы вернуть результат в родительское окно
        public bool IsSaved { get; private set; } = false;

        public CustomerWindow(Customer customer = null)
        {
            InitializeComponent();
            _dbService = new DatabaseService();

            if (customer != null)
            {
                // Режим РЕДАКТИРОВАНИЯ
                _customer = customer;
                TitleText.Text = "Редактирование клиента";

                // Заполняем поля
                FullNameBox.Text = _customer.FullName;
                PhoneBox.Text = _customer.Phone;
                EmailBox.Text = _customer.Email;
                NotesBox.Text = _customer.Notes;

                // Установка статуса
                foreach (ComboBoxItem item in StatusCombo.Items)
                {
                    if (item.Content.ToString() == _customer.Status)
                    {
                        StatusCombo.SelectedItem = item;
                        break;
                    }
                }
            }
            else
            {
                // Режим СОЗДАНИЯ
                _customer = new Customer();
                TitleText.Text = "Новый клиент";
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(FullNameBox.Text))
            {
                MessageBox.Show("Введите ФИО клиента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(PhoneBox.Text))
            {
                MessageBox.Show("Введите телефон!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Заполняем объект данными из формы
                _customer.FullName = FullNameBox.Text.Trim();
                _customer.Phone = PhoneBox.Text.Trim();
                _customer.Email = EmailBox.Text.Trim();
                _customer.Notes = NotesBox.Text.Trim();
                _customer.Status = (StatusCombo.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Active";

                if (_customer.CustomerID == 0)
                {
                    // Добавление нового
                    _dbService.AddCustomer(_customer);
                }
                else
                {
                    // Обновление существующего
                    _dbService.UpdateCustomer(_customer);
                }

                IsSaved = true;
                Close(); // Закрываем окно
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}


