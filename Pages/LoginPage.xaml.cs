using System;
using System.Windows;
using System.Windows.Controls;
using LeoLombard.WPF.Services;
using LeoLombard.WPF.Models;
namespace LeoLombard.WPF.Pages
{
    public partial class LoginPage : Page
    {
        private DatabaseService _dbService;

        private void RegisterLink_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            this.NavigationService.Navigate(new RegisterPage());
        }

        public LoginPage()
        {
            InitializeComponent();
        
            _dbService = new DatabaseService();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Вход"
        /// </summary>
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ErrorMessage.Text = "";

                // Получаем данные из текстовых полей
                string email = EmailTextBox.Text.Trim();
                string password = PasswordBox.Password;

                // Валидация
                if (string.IsNullOrEmpty(email))
                {
                    ErrorMessage.Text = "Пожалуйста, введите email";
                    return;
                }

                if (string.IsNullOrEmpty(password))
                {
                    ErrorMessage.Text = "Пожалуйста, введите пароль";
                    return;
                }

                // Проверяем учётные данные в БД (без хеширования)
                User user = _dbService.AuthenticateUser(email, password);

                if (user != null)
                {
                    // Успешная авторизация!
                    MessageBox.Show(
                        $"Добро пожаловать, {user.FullName}!",
                        "Успешная авторизация",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    // Сохраняем пользователя в глобальный контекст приложения
                    App app = (App)Application.Current;
                    app.CurrentUser = user;

                    // Переходим на главную страницу
                    this.NavigationService.Navigate(new MainPage(user));
                }
                else
                {
                    // Неверные учётные данные
                    ErrorMessage.Text = "Неверный email или пароль";
                    PasswordBox.Clear();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage.Text = $"Ошибка при авторизации: {ex.Message}";
                MessageBox.Show(
                    $"Произошла ошибка: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


    


        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Находим MediaElement по имени (нужно добавить x:Name в XAML, см. ниже)
            // Или просто убедиться, что он запускается

            // Но лучше всего проверить путь прямо здесь:
            string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "coins.gif");

            // Если ты дал имя элементу (например x:Name="BgVideo"), то можно так:
            // BgVideo.Source = new Uri(path);
            // BgVideo.Play();
        }


    }
}
