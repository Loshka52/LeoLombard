using LeoLombard.WPF.Models;
using LeoLombard.WPF.Pages;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace LeoLombard.WPF
{
    public partial class App : Application
    {
        // Текущий авторизованный пользователь
        public User CurrentUser { get; set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Создаём главное окно
            Window mainWindow = new Window
            {
                Title = "LeoLombard - Система управления ломбардом",
                Width = 1200,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            // Создаём Frame для навигации между страницами
            Frame mainFrame = new Frame
            {
                NavigationUIVisibility = NavigationUIVisibility.Hidden,
                Background = System.Windows.Media.Brushes.White
            };

            mainWindow.Content = mainFrame;
            mainWindow.Show();

            // Загружаем страницу входа при запуске
            mainFrame.Navigate(new LoginPage());
        }
    }
}
