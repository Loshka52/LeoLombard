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
using LeoLombard.WPF.Services;

namespace LeoLombard.WPF.Pages
{
    public partial class RegisterPage : Page
    {
        private DatabaseService _dbService;

        public RegisterPage()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string name = FullNameBox.Text.Trim();
            string email = EmailBox.Text.Trim();
            string phone = PhoneBox.Text.Trim();
            string pass = PasswordBox.Password;

            // Валидация (F4)
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            {
                ErrorText.Text = "Заполните все обязательные поля!";
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                ErrorText.Text = "Некорректный Email!";
                return;
            }

            try
            {
                // Регистрируем (RoleID=4 - User)
                _dbService.RegisterUser(name, email, phone, pass);

                MessageBox.Show("Регистрация успешна! Теперь войдите в систему.", "Успех");
                this.NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Ошибка: " + ex.Message;
            }
        }

        private void BackToLogin_Click(object sender, MouseButtonEventArgs e)
        {
            this.NavigationService.GoBack();
        }
    }
}
