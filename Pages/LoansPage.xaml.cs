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
using LeoLombard.WPF.Windows; // Убедись что есть этот using
using System.IO; // Для работы с файлами


namespace LeoLombard.WPF.Pages
{
    public partial class LoansPage : Page
    {
        private User _currentUser;
        private DatabaseService _dbService;
        private List<Loan> _allLoans;


        private void ExportBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_allLoans == null || _allLoans.Count == 0)
                {
                    MessageBox.Show("Нет данных для экспорта");
                    return;
                }

                // Формируем CSV (текст с разделителями)
                StringBuilder csv = new StringBuilder();

                // Заголовки
                csv.AppendLine("ID;Клиент;Предмет;Сумма;Ставка;Дата выдачи;Срок до;Итого;Статус");

                foreach (var loan in _allLoans)
                {
                    csv.AppendLine($"{loan.LoanID};{loan.CustomerName};{loan.ItemDescription};{loan.Amount};{loan.InterestRate};{loan.IssuedDate:dd.MM.yyyy};{loan.DueDate:dd.MM.yyyy};{loan.TotalAmount};{loan.Status}");
                }

                // Сохраняем файл
                string path = "Loans_Export.csv";
                File.WriteAllText(path, csv.ToString(), Encoding.UTF8);

                // Открываем файл (запустится Excel, если установлен)
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = path,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}");
            }
        }

        public LoansPage(User user)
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
                _allLoans = _dbService.GetAllLoans();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void ApplyFilters()
        {
            if (_allLoans == null) return;

            var filtered = _allLoans.AsEnumerable();

            // Фильтр по тексту
            string search = SearchBox.Text.ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                filtered = filtered.Where(l =>
                    l.CustomerName.ToLower().Contains(search) ||
                    l.ItemDescription.ToLower().Contains(search));
            }

            // Фильтр по активности
            if (ActiveOnlyCheck.IsChecked == true)
            {
                filtered = filtered.Where(l => l.Status == "Active");
            }

            LoansGrid.ItemsSource = filtered.ToList();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void Filter_Changed(object sender, RoutedEventArgs e) => ApplyFilters();
        private void RefreshBtn_Click(object sender, RoutedEventArgs e) => LoadData();

        private void NewLoanBtn_Click(object sender, RoutedEventArgs e)
        {
            var window = new LoanWindow();
            window.ShowDialog();

            if (window.IsSaved)
            {
                LoadData(); // Обновляем таблицу кредитов
            }
        }

        private void CloseLoanBtn_Click(object sender, RoutedEventArgs e)
        {
            // Получаем выбранный кредит из строки таблицы
            var selectedLoan = ((FrameworkElement)sender).DataContext as Loan;

            if (selectedLoan == null) return;

            // Если кредит уже закрыт - не даем закрыть повторно
            if (selectedLoan.Status == "Closed")
            {
                MessageBox.Show("Этот кредит уже закрыт!", "Информация");
                return;
            }

            // Спрашиваем подтверждение
            var result = MessageBox.Show(
                $"Клиент: {selectedLoan.CustomerName}\n" +
                $"Предмет: {selectedLoan.ItemDescription}\n\n" +
                $"К ВОЗВРАТУ: {selectedLoan.TotalAmount:N2} ₽\n\n" +
                "Подтверждаете погашение кредита и возврат предмета?",
                "Погашение кредита",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // Вызываем сервис
                    _dbService.CloseLoan(selectedLoan.LoanID, selectedLoan.ItemID);

                    MessageBox.Show("Кредит успешно закрыт! Предмет возвращен владельцу.", "Успех");

                    // Обновляем таблицу
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
                }
            }
        }

        // Сценарий 1: Клиент вернул деньги (Хороший исход)
        private void RepayLoan_Click(object sender, RoutedEventArgs e)
        {
            var loan = ((FrameworkElement)sender).DataContext as Loan;
            if (loan == null) return;

            if (MessageBox.Show($"Клиент вернул {loan.TotalAmount:N0} ₽?\nТовар будет возвращен владельцу.", "Погашение кредита", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    // 1. Кредит закрыт успешно (Closed)
                    _dbService.ExecuteSql($"UPDATE Loans SET Status = 'Closed' WHERE LoanID = {loan.LoanID}");

                    // 2. Предмет ВЫКУПЛЕН (StatusID = 2 'Redeemed' или 6 'Выкуплен' - проверь свою БД!)
                    // В твоем скрипте ID=2 это 'Redeemed'. Ставим его.
                    _dbService.ExecuteSql($"UPDATE PawnItems SET StatusID = 2 WHERE ItemID = {loan.ItemID}");

                    MessageBox.Show("Кредит погашен! Товар возвращен владельцу.");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }

        // Сценарий 2: Клиент НЕ вернул деньги (Плохой исход -> Продажа)
        private void ConfiscateBtn_Click(object sender, RoutedEventArgs e)
        {
            var loan = ((FrameworkElement)sender).DataContext as Loan;
            if (loan == null) return;

            if (MessageBox.Show($"Срок вышел? Конфисковать '{loan.ItemDescription}'?\nТовар будет выставлен на продажу в Каталоге.", "Конфискация", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    // 1. Кредит просрочен (Expired)
                    _dbService.ExecuteSql($"UPDATE Loans SET Status = 'Expired' WHERE LoanID = {loan.LoanID}");

                    // 2. Предмет НА ПРОДАЖУ (StatusID = 4 'ForSale')
                    _dbService.ExecuteSql($"UPDATE PawnItems SET StatusID = 4 WHERE ItemID = {loan.ItemID}");

                    MessageBox.Show("Предмет конфискован и отправлен в Каталог!");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }


    }
}
