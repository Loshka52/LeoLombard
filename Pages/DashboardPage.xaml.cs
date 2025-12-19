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


namespace LeoLombard.WPF.Pages
{
    public partial class DashboardPage : Page
    {
        private User _currentUser;
        private DatabaseService _dbService;

        public DashboardPage(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _dbService = new DatabaseService();
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            try
            {
                var customers = _dbService.GetAllCustomers();
                CustomersCountText.Text = customers.Count.ToString();

                var pawnItems = _dbService.GetAllPawnItems();
                PawnItemsCountText.Text = pawnItems.Count.ToString();

                var loans = _dbService.GetAllLoans();
                var activeLoans = loans.FindAll(l => l.Status == "Active");
                LoansCountText.Text = activeLoans.Count.ToString();

                decimal totalAmount = 0;
                foreach (var loan in activeLoans)
                {
                    totalAmount += loan.Amount;
                }
                TotalAmountText.Text = $"{totalAmount:N0} ₽";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}

