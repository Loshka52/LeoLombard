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
using System.IO;       // Для работы с файлами
using Microsoft.Win32; // Для OpenFileDialog

namespace LeoLombard.WPF.Windows
{
    public partial class PawnItemWindow : Window
    {
        private PawnItem _item;
        private DatabaseService _dbService;
        public bool IsSaved { get; private set; } = false;

        private string _selectedPhotoPath = null;
        private string _relativePhotoPath = null;

        public PawnItemWindow(PawnItem item = null)
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            LoadDictionaries();

            if (item != null)
            {
                _item = item;
                TitleText.Text = "Редактирование предмета";

                DescriptionBox.Text = _item.Description;
                ValueBox.Text = _item.EstimatedValue.ToString("F0");
                ConditionBox.Text = _item.Condition;
                NotesBox.Text = _item.Notes;

                CustomerCombo.SelectedValue = _item.CustomerID;
                CategoryCombo.SelectedValue = _item.CategoryID;
                StatusCombo.SelectedValue = _item.StatusID;

                // Загружаем фото если есть
                if (!string.IsNullOrEmpty(_item.Photo))
                {
                    try
                    {
                        // Полный путь = Папка приложения + Относительный путь
                        string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _item.Photo);
                        if (File.Exists(fullPath))
                        {
                            ItemImage.Source = new BitmapImage(new Uri(fullPath));
                            _relativePhotoPath = _item.Photo; // Сохраняем текущий путь
                        }
                    }
                    catch { /* Игнорируем ошибки загрузки картинки */ }
                }
            }
            else
            {
                _item = new PawnItem();
                _item.ReceivedDate = DateTime.Now;
                TitleText.Text = "Новый предмет";
                StatusCombo.SelectedIndex = 0;
            }
        }

        private void LoadDictionaries()
        {
            try
            {
                CustomerCombo.ItemsSource = _dbService.GetAllCustomers();
                CategoryCombo.ItemsSource = _dbService.GetAllCategories();
                if (CategoryCombo.Items.Count > 0) CategoryCombo.SelectedIndex = 0;
                StatusCombo.ItemsSource = _dbService.GetAllItemStatuses();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        // Кнопка ЗАГРУЗИТЬ ФОТО
        private void UploadPhotoBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog op = new OpenFileDialog();
            op.Title = "Выберите изображение";
            op.Filter = "All supported graphics|*.jpg;*.jpeg;*.png|" +
                        "JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
                        "Portable Network Graphic (*.png)|*.png";

            if (op.ShowDialog() == true)
            {
                _selectedPhotoPath = op.FileName;
                ItemImage.Source = new BitmapImage(new Uri(op.FileName));
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (CustomerCombo.SelectedItem == null) { MessageBox.Show("Выберите владельца!"); return; }
            if (string.IsNullOrWhiteSpace(DescriptionBox.Text)) { MessageBox.Show("Введите описание!"); return; }
            if (!decimal.TryParse(ValueBox.Text, out decimal value)) { MessageBox.Show("Некорректная сумма!"); return; }

            try
            {
                // Логика сохранения ФОТО (F3)
                if (_selectedPhotoPath != null)
                {
                    // 1. Папка назначения: bin/Debug/ProductImages
                    string projectPath = AppDomain.CurrentDomain.BaseDirectory;
                    string imagesFolder = System.IO.Path.Combine(projectPath, "ProductImages");

                    if (!Directory.Exists(imagesFolder))
                        Directory.CreateDirectory(imagesFolder);

                    // 2. Уникальное имя
                    string ext = System.IO.Path.GetExtension(_selectedPhotoPath);
                    string newName = Guid.NewGuid().ToString() + ext;
                    string destPath = System.IO.Path.Combine(imagesFolder, newName);

                    // 3. Копируем
                    File.Copy(_selectedPhotoPath, destPath, true);

                    // 4. Относительный путь для БД
                    _relativePhotoPath = System.IO.Path.Combine("ProductImages", newName);
                }

                _item.CustomerID = (int)CustomerCombo.SelectedValue;
                _item.CategoryID = (int)CategoryCombo.SelectedValue;
                _item.StatusID = (int)StatusCombo.SelectedValue;
                _item.Description = DescriptionBox.Text.Trim();
                _item.EstimatedValue = value;
                _item.Condition = ConditionBox.Text.Trim();
                _item.Notes = NotesBox.Text.Trim();
                _item.Photo = _relativePhotoPath; // Сохраняем путь

                if (_item.ItemID == 0)
                    _dbService.AddPawnItem(_item);
                else
                    _dbService.UpdatePawnItem(_item);

                IsSaved = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }
    }
}


