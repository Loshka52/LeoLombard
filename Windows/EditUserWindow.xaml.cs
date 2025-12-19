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
    public partial class EditUserWindow : Window
    {
        private User _user;
        private DatabaseService _db;

        public EditUserWindow(User user)
        {
            InitializeComponent();
            _user = user;
            _db = new DatabaseService();

            // Загружаем роли
            RoleCombo.ItemsSource = _db.GetAllRoles();

            // Заполняем поля
            EmailBox.Text = _user.Email;
            PhoneBox.Text = _user.Phone;
            RoleCombo.SelectedValue = _user.RoleID;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            _user.Email = EmailBox.Text;
            _user.Phone = PhoneBox.Text;
            _user.RoleID = (int)RoleCombo.SelectedValue;

            if (_db.UpdateUser(_user))
            {
                MessageBox.Show("Данные обновлены!");
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("Ошибка сохранения.");
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}

