using LeoLombard.WPF.Models;
using LeoLombard.WPF.Services;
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
using LeoLombard.WPF.Windows; // Для EditUserWindow

namespace LeoLombard.WPF.Pages
{
    public partial class UsersPage : Page
    {
        private DatabaseService _db = new DatabaseService();

        public UsersPage()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            UsersGrid.ItemsSource = _db.GetAllUsers();
        }

        // Кнопка "Редактировать"
        private void EditUser_Click(object sender, RoutedEventArgs e)
        {
            var user = ((FrameworkElement)sender).DataContext as User;
            if (user == null) return;

            // Если EditUserWindow еще нет, закомментируй эти 3 строки
            var win = new EditUserWindow(user);
            if (win.ShowDialog() == true)
                LoadUsers();
        }

        // Кнопка "Удалить"
        private void DeleteUser_Click(object sender, RoutedEventArgs e)
{
    var user = ((FrameworkElement)sender).DataContext as User;
    if (user == null) return;

    if (user.UserID == ((App)Application.Current).CurrentUser.UserID)
    {
        MessageBox.Show("Нельзя удалить себя!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        return;
    }

    if (MessageBox.Show($"Удалить сотрудника {user.FullName}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
    {
        try
        {
            _db.DeleteUser(user.UserID);
            LoadUsers();
        }
        catch (System.Data.SqlClient.SqlException ex)
        {
            // Ошибка 547 = Foreign Key Violation (Связанные данные)
            if (ex.Number == 547)
            {
                MessageBox.Show("Невозможно удалить этого пользователя, так как у него есть связанные данные (заказы)", 
                                "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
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
