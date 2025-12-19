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
    public partial class ProfilePage : Page
    {
        private User _user;
        private DatabaseService _dbService;

        public ProfilePage(User user)
        {
            InitializeComponent();
            _user = user;
            _dbService = new DatabaseService();

            // Заполняем поля
            NameBox.Text = _user.FullName;
            EmailBox.Text = _user.Email;
            PhoneBox.Text = _user.Phone;
            RoleBox.Text = _user.RoleName;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            // Обновляем объект
            _user.Email = EmailBox.Text;
            _user.Phone = PhoneBox.Text;

            // Сохраняем в БД
            if (_dbService.UpdateUser(_user))
            {
                MessageBox.Show("Данные успешно обновлены!", "Профиль", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Ошибка при сохранении.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
