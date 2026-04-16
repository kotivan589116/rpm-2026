using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using barbar.Data;
using barbar.Models;

namespace barbar.Views
{
    public partial class EditServiceWindow : Window
    {
        private Service _currentService;
        private readonly int _serviceId;
        private List<MasterCheckItem> _allMasters;

        public EditServiceWindow()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
            Loaded += EditServiceWindow_Loaded;
        }

        public EditServiceWindow(Service service) : this()
        {
            _currentService = service;
            _serviceId = service.Id;
        }

        public EditServiceWindow(int serviceId) : this()
        {
            _serviceId = serviceId;
        }

        private void EditServiceWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCategories();
            LoadMasters();
            LoadServiceData();
        }

        private void LoadServiceById()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    _currentService = db.Services.FirstOrDefault(s => s.Id == _serviceId);
                }

                if (_currentService == null)
                {
                    ShowError("Услуга не найдена");
                    DialogResult = false;
                    Close();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при загрузке данных: {ex.Message}");
                DialogResult = false;
                Close();
            }
        }

        private void LoadCategories()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    if (!db.Database.CanConnect())
                    {
                        ShowError("Не удалось подключиться к базе данных");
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
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при загрузке категорий: {ex.Message}");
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
                            Name = m.Name,
                            IsSelected = false
                        })
                        .ToList();

                    var currentMasterIds = db.MasterService
                        .Where(ms => ms.Service_Id == _serviceId)
                        .Select(ms => ms.Master_Id)
                        .ToList();

                    foreach (var master in masters)
                    {
                        master.IsSelected = currentMasterIds.Contains(master.Id);
                    }

                    _allMasters = masters;
                    MastersListBox.ItemsSource = _allMasters;
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при загрузке мастеров: {ex.Message}");
                _allMasters = new List<MasterCheckItem>();
                MastersListBox.ItemsSource = _allMasters;
            }
        }

        private void LoadServiceData()
        {
            if (_currentService == null && _serviceId > 0)
            {
                LoadServiceById();
            }

            if (_currentService == null)
                return;

            NameTextBox.Text = _currentService.Name;
            PriceTextBox.Text = _currentService.Price.ToString();
            DurationTextBox.Text = _currentService.Duration.ToString();

            if (!string.IsNullOrEmpty(_currentService.Category))
            {
                var categories = CategoryComboBox.ItemsSource as List<CategoryItem>;
                if (categories != null)
                {
                    var selectedCategory = categories.FirstOrDefault(c => c.Name == _currentService.Category);
                    if (selectedCategory != null)
                    {
                        CategoryComboBox.SelectedItem = selectedCategory;
                    }
                }
            }
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs(out int price, out int duration, out string errorMessage))
            {
                ShowWarning(errorMessage);
                return;
            }

            var selectedMasters = _allMasters?.Where(m => m.IsSelected).ToList() ?? new List<MasterCheckItem>();

            if (!selectedMasters.Any())
            {
                ShowWarning("Выберите хотя бы одного мастера для этой услуги");
                return;
            }

            if (!ValidateServiceUniqueness(NameTextBox.Text.Trim(), _serviceId))
            {
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    var serviceToUpdate = db.Services.FirstOrDefault(s => s.Id == _serviceId);

                    if (serviceToUpdate == null)
                    {
                        ShowError("Услуга не найдена в базе данных");
                        return;
                    }

                    var selectedCategory = CategoryComboBox.SelectedItem as CategoryItem;
                    serviceToUpdate.Category = selectedCategory?.Name ?? "Без категории";
                    serviceToUpdate.Name = NameTextBox.Text.Trim();
                    serviceToUpdate.Price = price;
                    serviceToUpdate.Duration = duration;

                    var oldMasterServices = db.MasterService.Where(ms => ms.Service_Id == _serviceId).ToList();
                    db.MasterService.RemoveRange(oldMasterServices);

                    foreach (var master in selectedMasters)
                    {
                        db.MasterService.Add(new MasterService
                        {
                            Master_Id = master.Id,
                            Service_Id = _serviceId
                        });
                    }

                    db.SaveChanges();
                }

                ShowInfo($"Услуга успешно обновлена!\nСвязано мастеров: {selectedMasters.Count}");
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при обновлении: {ex.Message}");
            }
        }

        private bool ValidateInputs(out int price, out int duration, out string errorMessage)
        {
            price = 0;
            duration = 0;

            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                errorMessage = "Введите название услуги";
                return false;
            }

            string serviceName = NameTextBox.Text.Trim();

            if (serviceName.Length < 2)
            {
                errorMessage = "Название услуги должно содержать минимум 2 символа";
                return false;
            }

            if (serviceName.Length > 100)
            {
                errorMessage = "Название услуги не должно превышать 100 символов";
                return false;
            }

            if (serviceName.Any(char.IsDigit))
            {
                errorMessage = "Название услуги не должно содержать цифры";
                return false;
            }

            if (!char.IsUpper(serviceName[0]))
            {
                errorMessage = "Название услуги должно начинаться с заглавной буквы";
                return false;
            }

            if (string.IsNullOrWhiteSpace(PriceTextBox.Text))
            {
                errorMessage = "Введите стоимость услуги";
                return false;
            }

            if (!int.TryParse(PriceTextBox.Text, out price))
            {
                errorMessage = "Стоимость должна быть целым числом";
                return false;
            }

            if (price <= 0)
            {
                errorMessage = "Стоимость должна быть положительным числом";
                return false;
            }

            if (price < 100)
            {
                errorMessage = "Минимальная стоимость услуги - 100 рублей";
                return false;
            }

            if (price > 100000)
            {
                errorMessage = "Максимальная стоимость услуги - 100 000 рублей";
                return false;
            }

            if (price % 50 != 0)
            {
                errorMessage = "Стоимость должна быть кратной 50 рублям";
                return false;
            }

            if (string.IsNullOrWhiteSpace(DurationTextBox.Text))
            {
                errorMessage = "Введите длительность услуги";
                return false;
            }

            if (!int.TryParse(DurationTextBox.Text, out duration))
            {
                errorMessage = "Длительность должна быть целым числом (в минутах)";
                return false;
            }

            if (duration <= 0)
            {
                errorMessage = "Длительность должна быть положительным числом";
                return false;
            }

            if (duration < 15)
            {
                errorMessage = "Минимальная длительность услуги - 15 минут";
                return false;
            }

            if (duration > 240)
            {
                errorMessage = "Максимальная длительность услуги - 240 минут (4 часа)";
                return false;
            }

            if (duration % 5 != 0)
            {
                errorMessage = "Длительность должна быть кратной 5 минутам";
                return false;
            }

            if (CategoryComboBox.SelectedItem == null)
            {
                errorMessage = "Выберите категорию услуги";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        private bool ValidateServiceUniqueness(string serviceName, int excludeId)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    bool exists = db.Services.Any(s => s.Name.ToLower() == serviceName.ToLower() && s.Id != excludeId);

                    if (exists)
                    {
                        ShowWarning("Услуга с таким названием уже существует");
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при проверке уникальности: {ex.Message}");
                return false;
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
            if (e.OriginalSource is FrameworkElement element && !IsInteractiveElement(element))
            {
                DragMove();
            }
        }

        private static bool IsInteractiveElement(FrameworkElement element)
        {
            return element is Button || element is TextBox || element is ComboBox ||
                   element is ListBox || element is ListBoxItem || element is CheckBox;
        }

        private void MasterCheckBox_Click(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.DataContext is MasterCheckItem master)
            {
                master.IsSelected = checkBox.IsChecked ?? false;
            }
        }

        private void PriceTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsNumericInput(e.Text);
        }

        private void DurationTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsNumericInput(e.Text);
        }

        private static bool IsNumericInput(string text)
        {
            return text.All(char.IsDigit);
        }

        private void PriceTextBox_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                if (!IsNumericInput(text))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private void DurationTextBox_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                if (!IsNumericInput(text))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private void NameTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                string trimmed = NameTextBox.Text.Trim();
                if (trimmed.Length > 0 && char.IsLower(trimmed[0]))
                {
                    trimmed = char.ToUpper(trimmed[0]) + trimmed.Substring(1);
                }
                NameTextBox.Text = trimmed;
            }
        }

        private void PriceTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(PriceTextBox.Text) && int.TryParse(PriceTextBox.Text, out int price))
            {
                if (price < 100)
                    PriceTextBox.Text = "100";
                else if (price > 100000)
                    PriceTextBox.Text = "100000";
                else if (price % 50 != 0)
                    PriceTextBox.Text = ((price + 25) / 50 * 50).ToString();
            }
        }

        private void DurationTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(DurationTextBox.Text) && int.TryParse(DurationTextBox.Text, out int duration))
            {
                if (duration < 15)
                    DurationTextBox.Text = "15";
                else if (duration > 240)
                    DurationTextBox.Text = "240";
                else if (duration % 5 != 0)
                    DurationTextBox.Text = ((duration + 2) / 5 * 5).ToString();
            }
        }

        private static void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private static void ShowWarning(string message)
        {
            MessageBox.Show(message, "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private static void ShowInfo(string message)
        {
            MessageBox.Show(message, "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    public class CategoryItem
    {
        public string Name { get; set; }
    }

    public class MasterCheckItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsSelected { get; set; }
    }
}