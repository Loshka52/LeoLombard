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
    public partial class MyOrdersPage : Page
    {
        private User _user;
        private DatabaseService _dbService;

        public MyOrdersPage(User user)
        {
            InitializeComponent();
            _user = user;
            _dbService = new DatabaseService();
            LoadOrders();
        }

        private void LoadOrders()
        {
            var orders = _dbService.GetUserOrders(_user.UserID);

            if (orders.Count > 0)
            {
                OrdersList.ItemsSource = orders;
                EmptyText.Visibility = Visibility.Collapsed;
            }
            else
            {
                EmptyText.Visibility = Visibility.Visible;
            }
        }
    }
}

