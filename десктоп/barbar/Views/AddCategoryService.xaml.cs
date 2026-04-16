using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using barbar.Data;
using barbar.Models;

namespace barbar.Views
{
    public partial class AddCategoryService : Window
    {
        public AddCategoryService()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameCategoryTextBox.Text))
            {
                MessageBox.Show("Введите название категории", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newService = new Service
            {
                Category = NameCategoryTextBox.Text.Trim(),
                Name = "Новая услуга",
                Price = 0,
                Duration = 30
            };

            try
            {
                using (var db = new AppDbContext())
                {
                    db.Services.Add(newService);
                    db.SaveChanges();
                }

                MessageBox.Show("Категория успешно добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is FrameworkElement element && !(element is Button) && !(element is TextBox) && !(element is ComboBox))
            {
                this.DragMove();
            }
        }
    }
}