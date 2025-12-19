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
using System.Globalization;
using LeoLombard.WPF.Models;
using LeoLombard.WPF.Services;

namespace LeoLombard.WPF.Windows
{
    public partial class LoanWindow : Window
    {
        private DatabaseService _dbService;
        public bool IsSaved { get; private set; } = false;

        public LoanWindow()
        {
            InitializeComponent();
            _dbService = new DatabaseService();

            DateIssuedText.Text = DateTime.Now.ToString("dd.MM.yyyy");
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                var customers = _dbService.GetAllCustomers();
                CustomerCombo.ItemsSource = customers;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки клиентов: " + ex.Message);
            }
        }

        // Когда выбрали клиента -> грузим его предметы
        private void CustomerCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CustomerCombo.SelectedValue != null)
            {
                int customerId = (int)CustomerCombo.SelectedValue;
                var items = _dbService.GetItemsByCustomer(customerId);

                ItemCombo.ItemsSource = items;

                if (items.Count == 0)
                {
                    ItemValueText.Text = "Нет доступных предметов для залога";
                    ItemCombo.IsEnabled = false;
                }
                else
                {
                    ItemValueText.Text = "Выберите предмет...";
                    ItemCombo.IsEnabled = true;
                }
            }
        }

        // Когда выбрали предмет -> подставляем его оценочную стоимость как рекомендуемую сумму
        private void ItemCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = ItemCombo.SelectedItem as PawnItem;
            if (selectedItem != null)
            {
                ItemValueText.Text = $"Оценочная стоимость: {selectedItem.EstimatedValue:N0} ₽";

                // Автоматически предлагаем выдать 50-80% от оценки (для примера 100%)
                AmountBox.Text = selectedItem.EstimatedValue.ToString("F0");
            }
        }

        // Пересчет при любом изменении цифр
        private void Calculate_TextChanged(object sender, TextChangedEventArgs e)
        {
            CalculateLoan();
        }

        private void CalculateLoan()
        {
            // ЗАЩИТА ОТ NULL (Пока окно не загрузилось полностью)
            if (AmountBox == null || TermBox == null || RateBox == null ||
                ResultAmountText == null || ResultInterestText == null || TotalResultText == null || DateDueText == null)
            {
                return;
            }

            // ... дальше твой код ...
            if (decimal.TryParse(AmountBox.Text, out decimal amount) &&
                int.TryParse(TermBox.Text, out int days) &&
                decimal.TryParse(RateBox.Text.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal rate))
            {
                // Формула: Сумма * (Процент/100) * Дни
                decimal interest = amount * (rate / 100) * days;
                decimal total = amount + interest;

                DateTime dueDate = DateTime.Now.AddDays(days);

                // Вывод в UI
                DateDueText.Text = dueDate.ToString("dd.MM.yyyy");
                ResultAmountText.Text = $"{amount:N0} ₽";
                ResultInterestText.Text = $"+ {interest:N0} ₽";
                TotalResultText.Text = $"{total:N0} ₽";
            }
            else
            {
                TotalResultText.Text = "0 ₽";
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (CustomerCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента!");
                return;
            }
            if (ItemCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите предмет залога!");
                return;
            }
            if (!decimal.TryParse(AmountBox.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Введите корректную сумму!");
                return;
            }
            if (!int.TryParse(TermBox.Text, out int days) || days <= 0)
            {
                MessageBox.Show("Введите корректный срок!");
                return;
            }

            try
            {
                // Парсим процентную ставку (учитывая точку или запятую)
                decimal.TryParse(RateBox.Text.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal rate);

                // Итоговая сумма
                decimal interest = amount * (rate / 100) * days;
                decimal total = amount + interest;

                var loan = new Loan
                {
                    CustomerID = (int)CustomerCombo.SelectedValue,
                    ItemID = (int)ItemCombo.SelectedValue,
                    Amount = amount,
                    InterestRate = rate,
                    Term_Days = days,
                    IssuedDate = DateTime.Now,
                    DueDate = DateTime.Now.AddDays(days),
                    TotalAmount = total
                };

                _dbService.AddLoan(loan);

                IsSaved = true;
                MessageBox.Show("Кредит успешно выдан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка оформления: {ex.Message}");
            }
        }
    }
}


