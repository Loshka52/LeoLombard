using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace LeoLombard.WPF.Helpers // <--- ВАЖНО: Добавлено .WPF
{
    public class PathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            try
            {
                string path = value.ToString();

                // Если путь полный (C:\...) или URL
                if (Path.IsPathRooted(path) || Uri.IsWellFormedUriString(path, UriKind.Absolute))
                {
                    return new BitmapImage(new Uri(path));
                }

                // Если путь относительный (images\pic.jpg)
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
                if (File.Exists(fullPath))
                {
                    return new BitmapImage(new Uri(fullPath));
                }
            }
            catch { }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
