using LeoLombard.WPF.Models;
using LeoLombard.WPF.Pages;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace LeoLombard.WPF.Pages
{
    public partial class MainPage : Page
    {
        private User _currentUser;

        public MainPage(User user)
        {
            InitializeComponent();
            _currentUser = user;
            InitializeUI();
        }

        private void InitializeUI()
        {
            UserNameText.Text = _currentUser.FullName;
            UserRoleText.Text = _currentUser.RoleName;

            // Логика отображения меню по ролям
            if (_currentUser.RoleName == "User" || _currentUser.RoleName == "Пользователь")
            {
                // ПОЛЬЗОВАТЕЛЬ: Видит только каталог и корзину
                DashboardBtn.Visibility = Visibility.Collapsed;
                CustomersBtn.Visibility = Visibility.Collapsed;
                PawnItemsBtn.Visibility = Visibility.Collapsed;
                LoansBtn.Visibility = Visibility.Collapsed;
                UsersBtn.Visibility = Visibility.Collapsed;

                CatalogBtn.Visibility = Visibility.Visible;
                CartBtn.Visibility = Visibility.Visible;
                MyOrdersBtn.Visibility = Visibility.Visible;

                LoadCatalog();
            }
            else
            {
                // АДМИН И МЕНЕДЖЕР: Видят рабочие таблицы
                DashboardBtn.Visibility = Visibility.Visible;
                CustomersBtn.Visibility = Visibility.Visible;
                PawnItemsBtn.Visibility = Visibility.Visible;
                LoansBtn.Visibility = Visibility.Visible;

                CatalogBtn.Visibility = Visibility.Collapsed;
                CartBtn.Visibility = Visibility.Collapsed;
                MyOrdersBtn.Visibility = Visibility.Collapsed;

                // ТОЛЬКО АДМИН видит кнопку "Сотрудники"
                if (_currentUser.RoleName == "Admin" || _currentUser.RoleID == 1)
                {
                    UsersBtn.Visibility = Visibility.Visible;
                }
                else
                {
                    UsersBtn.Visibility = Visibility.Collapsed;
                }

                LoadDashboard();
            }
        }

        // --- Переходы ---
        private void DashboardBtn_Click(object sender, RoutedEventArgs e) => LoadDashboard();
        private void CustomersBtn_Click(object sender, RoutedEventArgs e) => LoadCustomers();
        private void PawnItemsBtn_Click(object sender, RoutedEventArgs e) => LoadPawnItems();
        private void LoansBtn_Click(object sender, RoutedEventArgs e) => LoadLoans();
        private void UsersBtn_Click(object sender, RoutedEventArgs e) => LoadUsers();

        private void CatalogBtn_Click(object sender, RoutedEventArgs e) => LoadCatalog();
        private void CartBtn_Click(object sender, RoutedEventArgs e) => LoadCart();
        private void MyOrdersBtn_Click(object sender, RoutedEventArgs e) => LoadMyOrders();

        private void ProfileBtn_Click(object sender, RoutedEventArgs e)
        {
            PageTitleText.Text = "Мой профиль";
            ContentFrame.Navigate(new ProfilePage(_currentUser));
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Выйти из системы?", "Выход", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                ((App)Application.Current).CurrentUser = null;
                this.NavigationService.Navigate(new LoginPage());
            }
        }

        // --- Загрузка контента во фрейм ---
        private void LoadDashboard() { PageTitleText.Text = "Главная"; ContentFrame.Navigate(new DashboardPage(_currentUser)); }
        private void LoadCustomers() { PageTitleText.Text = "Клиенты"; ContentFrame.Navigate(new CustomersPage(_currentUser)); }
        private void LoadPawnItems() { PageTitleText.Text = "Залоги"; ContentFrame.Navigate(new PawnItemsPage(_currentUser)); }
        private void LoadLoans() { PageTitleText.Text = "Кредиты"; ContentFrame.Navigate(new LoansPage(_currentUser)); }
        private void LoadUsers() { PageTitleText.Text = "Управление сотрудниками"; ContentFrame.Navigate(new UsersPage()); }

        private void LoadCatalog()
        {
            PageTitleText.Text = "Каталог товаров";
            ContentFrame.Navigate(new CatalogPage(_currentUser));
        }

        private void LoadCart()
        {
            PageTitleText.Text = "Корзина";
            ContentFrame.Navigate(new CartPage(_currentUser));
        }

        private void LoadMyOrders()
        {
            PageTitleText.Text = "Мои заказы";
            ContentFrame.Navigate(new MyOrdersPage(_currentUser));
        }
    }
}
