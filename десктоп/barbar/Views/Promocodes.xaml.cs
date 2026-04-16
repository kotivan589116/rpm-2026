using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using barbar.Data;
using barbar.Models;
using Microsoft.EntityFrameworkCore;

namespace barbar.Views
{
    public partial class Promocodes : Page
    {
        public Promocodes()
        {
            InitializeComponent();
            Loaded += Promocodes_Loaded;
        }

        private void Promocodes_Loaded(object sender, RoutedEventArgs e)
        {
            LoadPromocodesFromDatabase();
        }

        private void LoadPromocodesFromDatabase()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    if (!db.Database.CanConnect())
                    {
                        StatusTextBlock.Text = "❌ База данных не найдена";
                        StatusTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                        return;
                    }

                    var promocodesList = db.Promocodes
                        .Include(p => p.Service)
                        .OrderBy(s => s.Promocode_Name)
                        .ToList();

                    PromocodesListBox.ItemsSource = promocodesList.Select(s => new PromocodeViewModel
                    {
                        Id = s.Id,
                        DisplayText = s.DisplayName ?? $"{s.Promocode_Name} - {s.Discount}%",
                        Promocode = s
                    }).ToList();

                    StatusTextBlock.Text = "✅ База данных подключена";
                    StatusTextBlock.Foreground = System.Windows.Media.Brushes.Green;
                }
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"❌ Ошибка: {ex.Message}";
                StatusTextBlock.Foreground = System.Windows.Media.Brushes.Red;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                if (mainWindow != null) mainWindow.ShowDimOverlay();

                var addWindow = new AddPromocodeWindow();
                addWindow.Owner = mainWindow;
                addWindow.Closed += (s, args) =>
                {
                    if (mainWindow != null) mainWindow.HideDimOverlay();
                    if (addWindow.DialogResult == true) LoadPromocodesFromDatabase();
                };
                addWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                var mainWindow = Window.GetWindow(this) as MainWindow;
                if (mainWindow != null) mainWindow.HideDimOverlay();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = PromocodesListBox.SelectedItem as PromocodeViewModel;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите промокод для удаления", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"Удалить промокод '{selectedItem.DisplayText}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                using (var db = new AppDbContext())
                {
                    var promocodeToDelete = db.Promocodes.Find(selectedItem.Id);
                    if (promocodeToDelete != null)
                    {
                        db.Promocodes.Remove(promocodeToDelete);
                        db.SaveChanges();
                    }
                }

                PromocodesListBox.SelectedItem = null;
                LoadPromocodesFromDatabase();
                MessageBox.Show("Промокод успешно удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class PromocodeViewModel
    {
        public int Id { get; set; }
        public string DisplayText { get; set; } = "";
        public Promocode Promocode { get; set; }
    }
}