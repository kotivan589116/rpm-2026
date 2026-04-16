using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using barbar.Data;
using barbar.Models;

namespace barbar.Views.Windows
{
    public partial class AddServiceWindow : Window
    {
        private List<MasterCheckItem> _allMasters;

        public AddServiceWindow()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
            Loaded += AddServiceWindow_Loaded;
        }

        private void AddServiceWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCategories();
            LoadMasters();
        }

        private void LoadCategories()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    if (!db.Database.CanConnect())
                    {
                        MessageBox.Show("Не удалось подключиться к базе данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        LoadDefaultCategories();
                        return;
                    }

                    var categories = db.Services
                        .Where(s => !string.IsNullOrEmpty(s.Category))
                        .Select(s => s.Category)
                        .Distinct()
                        .OrderBy(c => c)
                        .Select(c => new CategoryItem { Name = c })
                        .ToList();

                    if (!categories.Any())
                    {
                        LoadDefaultCategories();
                    }
                    else
                    {
                        CategoryComboBox.ItemsSource = categories;
                        if (categories.Any()) CategoryComboBox.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке категорий: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                LoadDefaultCategories();
            }
        }

        private void LoadDefaultCategories()
        {
            var defaultCategories = new List<CategoryItem>
            {
                new CategoryItem { Name = "У барбера" },
                new CategoryItem { Name = "У визажиста" },
                new CategoryItem { Name = "У массажиста" }
            };
            CategoryComboBox.ItemsSource = defaultCategories;
            CategoryComboBox.SelectedIndex = 0;
        }

        private void LoadMasters()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var masters = db.Users
                        .Where(u => u.Role == "master")
                        .Select(m => new MasterCheckItem
                        {
                            Id = m.Id,
                            Name = m.Name ?? "Без имени",
                            IsSelected = false
                        })
                        .ToList();

                    _allMasters = masters;
                    MastersListBox.ItemsSource = _allMasters;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке мастеров: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs()) return;

            string selectedCategory = ((CategoryItem)CategoryComboBox.SelectedItem).Name;
            var selectedMasters = _allMasters.Where(m => m.IsSelected).ToList();

            var newService = new Service
            {
                Category = selectedCategory,
                Name = NameTextBox.Text.Trim(),
                Price = int.Parse(PriceTextBox.Text),
                Duration = int.Parse(DurationTextBox.Text)
            };

            try
            {
                using (var db = new AppDbContext())
                {
                    db.Services.Add(newService);
                    db.SaveChanges();

                    foreach (var master in selectedMasters)
                    {
                        db.MasterService.Add(new MasterService
                        {
                            Master_Id = master.Id,
                            Service_Id = newService.Id
                        });
                    }
                    db.SaveChanges();
                }

                MessageBox.Show($"Услуга успешно добавлена!\nСвязано мастеров: {selectedMasters.Count}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateInputs()
        {
            if (CategoryComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию услуги", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название услуги", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(PriceTextBox.Text))
            {
                MessageBox.Show("Введите стоимость услуги", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            int price;
            if (!int.TryParse(PriceTextBox.Text, out price) || price <= 0)
            {
                MessageBox.Show("Введите корректную стоимость (целое положительное число)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(DurationTextBox.Text))
            {
                MessageBox.Show("Введите длительность услуги", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            int duration;
            if (!int.TryParse(DurationTextBox.Text, out duration) || duration <= 0)
            {
                MessageBox.Show("Введите корректную длительность (целое положительное число)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (_allMasters == null || !_allMasters.Any(m => m.IsSelected))
            {
                MessageBox.Show("Выберите хотя бы одного мастера для этой услуги", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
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
            if (e.OriginalSource is FrameworkElement element &&
                !(element is Button) && !(element is TextBox) && !(element is ComboBox) &&
                !(element is ListBox) && !(element is ListBoxItem) && !(element is CheckBox))
            {
                this.DragMove();
            }
        }

        private void MasterCheckBox_Click(object sender, RoutedEventArgs e)
        {
            var checkBox = sender as CheckBox;
            if (checkBox?.DataContext is MasterCheckItem master)
            {
                master.IsSelected = checkBox.IsChecked ?? false;
            }
        }
    }

    public class CategoryItem
    {
        public string Name { get; set; } = "";
    }

    public class MasterCheckItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Specialty { get; set; } = "";
        public bool IsSelected { get; set; }
        public string DisplayName => Name;
    }
}