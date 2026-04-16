using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using barbar.Data;
using barbar.Models;
using barbar.Views.Windows;

namespace barbar.Views
{
    public partial class Services : Page
    {
        public Services()
        {
            InitializeComponent();
            Loaded += Services_Loaded;
        }

        private void Services_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCategoriesAndServices();
        }

        private void LoadCategoriesAndServices()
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

                    var uniqueCategories = db.Services
                        .Where(s => !string.IsNullOrEmpty(s.Category))
                        .Select(s => s.Category)
                        .Distinct()
                        .OrderBy(c => c)
                        .ToList();

                    if (!uniqueCategories.Any())
                    {
                        uniqueCategories = new List<string> { "У барбера", "У визажиста", "У массажиста" };
                    }

                    DisplayCategoriesWithServices(uniqueCategories, db);
                    StatusTextBlock.Text = "✅ База данных подключена";
                    StatusTextBlock.Foreground = System.Windows.Media.Brushes.Green;
                }
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"❌ Ошибка: {ex.Message}";
                StatusTextBlock.Foreground = System.Windows.Media.Brushes.Red;

                var defaultCategories = new List<string> { "У барбера", "У визажиста", "У массажиста" };
                using (var db = new AppDbContext())
                {
                    DisplayCategoriesWithServices(defaultCategories, db);
                }
            }
        }

        private void DisplayCategoriesWithServices(List<string> categories, AppDbContext db)
        {
            CategoriesContainer.Children.Clear();

            foreach (var categoryName in categories)
            {
                var services = db.Services
                    .Where(s => s.Category == categoryName)
                    .OrderBy(s => s.Name)
                    .ToList();

                var categoryPanel = new StackPanel
                {
                    Width = 280,
                    Margin = new Thickness(10, 0, 20, 20),
                    VerticalAlignment = VerticalAlignment.Top
                };

                var border = new Border
                {
                    Width = 220,
                    Style = FindResource("GreenUnderLine") as Style,
                    Margin = new Thickness(0, 0, 0, 10)
                };

                var titleTextBlock = new TextBlock
                {
                    Text = categoryName,
                    FontSize = 30,
                    FontWeight = FontWeights.Bold,
                    Foreground = System.Windows.Media.Brushes.White
                };
                border.Child = titleTextBlock;

                var listBox = new ListBox
                {
                    Style = FindResource("ListBoxService") as Style,
                    Background = System.Windows.Media.Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    Tag = categoryName
                };

                var dataTemplate = new DataTemplate();
                var textBlockFactory = new FrameworkElementFactory(typeof(TextBlock));
                textBlockFactory.SetBinding(TextBlock.TextProperty, new Binding("DisplayText"));
                textBlockFactory.SetValue(TextBlock.FontSizeProperty, 20.0);
                textBlockFactory.SetValue(TextBlock.FontWeightProperty, FontWeights.Bold);
                textBlockFactory.SetValue(TextBlock.TextWrappingProperty, TextWrapping.Wrap);
                textBlockFactory.SetValue(TextBlock.WidthProperty, 250.0);
                textBlockFactory.SetValue(TextBlock.ForegroundProperty, System.Windows.Media.Brushes.White);
                textBlockFactory.SetValue(TextBlock.MarginProperty, new Thickness(5));

                dataTemplate.VisualTree = textBlockFactory;
                listBox.ItemTemplate = dataTemplate;

                var servicesViewModels = services.Select(s => new ServiceViewModel
                {
                    Id = s.Id,
                    DisplayText = $"• {s.Name ?? "Без названия"} — {s.Price}₽ ({s.Duration} мин.)",
                    Service = s
                }).ToList();

                listBox.ItemsSource = servicesViewModels;
                listBox.SelectionChanged += (sender, e) =>
                {
                    foreach (var child in CategoriesContainer.Children)
                    {
                        if (child is StackPanel panel)
                        {
                            var lb = panel.Children.OfType<ListBox>().FirstOrDefault();
                            if (lb != null && lb != sender)
                            {
                                lb.SelectedItem = null;
                            }
                        }
                    }
                };

                categoryPanel.Children.Add(border);
                categoryPanel.Children.Add(listBox);
                CategoriesContainer.Children.Add(categoryPanel);
            }
        }

        private ServiceViewModel GetSelectedService()
        {
            foreach (var child in CategoriesContainer.Children)
            {
                if (child is StackPanel panel)
                {
                    var listBox = panel.Children.OfType<ListBox>().FirstOrDefault();
                    if (listBox?.SelectedItem != null)
                    {
                        return listBox.SelectedItem as ServiceViewModel;
                    }
                }
            }
            return null;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                if (mainWindow != null) mainWindow.ShowDimOverlay();

                var addWindow = new AddServiceWindow();
                addWindow.Owner = mainWindow;
                addWindow.Closed += (s, args) =>
                {
                    if (mainWindow != null) mainWindow.HideDimOverlay();
                    if (addWindow.DialogResult == true) LoadCategoriesAndServices();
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
            var selectedItem = GetSelectedService();
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите услугу для удаления", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"Удалить услугу '{selectedItem.DisplayText}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                using (var db = new AppDbContext())
                {
                    var serviceToDelete = db.Services.Find(selectedItem.Id);
                    if (serviceToDelete != null)
                    {
                        db.Services.Remove(serviceToDelete);
                        db.SaveChanges();
                    }
                }
                LoadCategoriesAndServices();
                MessageBox.Show("Услуга успешно удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = GetSelectedService();
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите услугу для изменения", "Изменение", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                if (mainWindow != null) mainWindow.ShowDimOverlay();

                var editWindow = new EditServiceWindow(selectedItem.Id);
                editWindow.Owner = mainWindow;
                editWindow.Closed += (s, args) =>
                {
                    if (mainWindow != null) mainWindow.HideDimOverlay();
                    if (editWindow.DialogResult == true) LoadCategoriesAndServices();
                };
                editWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                var mainWindow = Window.GetWindow(this) as MainWindow;
                if (mainWindow != null) mainWindow.HideDimOverlay();
            }
        }

        private void AddCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                if (mainWindow != null) mainWindow.ShowDimOverlay();

                var addWindow = new AddCategoryService();
                addWindow.Owner = mainWindow;
                addWindow.Closed += (s, args) =>
                {
                    if (mainWindow != null) mainWindow.HideDimOverlay();
                    if (addWindow.DialogResult == true) LoadCategoriesAndServices();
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
    }

    public class ServiceViewModel
    {
        public int Id { get; set; }
        public string DisplayText { get; set; } = "";
        public Service Service { get; set; }
    }
}