using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using barbar.Data;
using barbar.Models;

namespace barbar.Views
{
    public partial class AddPromocodeWindow : Window
    {
        private bool _isUpdating = false;

        public AddPromocodeWindow()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
            Loaded += AddPromocodeWindow_Loaded;
        }

        private void AddPromocodeWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadComboBoxes();
            ExpiryDateTextBox.Text = DateTime.Now.AddMonths(1).ToString("dd.MM.yyyy");
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var specialties = db.Services
                        .Select(s => s.Category)
                        .Distinct()
                        .Where(c => !string.IsNullOrEmpty(c))
                        .Select(c => new SpecialtyViewModel { Name = c, DisplayName = $"• {c}" })
                        .ToList();

                    SpecialtyComboBox.ItemsSource = specialties;
                    SpecialtyComboBox.SelectedValuePath = "Name";
                    ServiceComboBox.ItemsSource = null;
                    ServiceComboBox.SelectedItem = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SpecialtyComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isUpdating) return;
            if (SpecialtyComboBox.SelectedItem == null) return;

            _isUpdating = true;

            try
            {
                using (var db = new AppDbContext())
                {
                    var selectedSpecialty = (SpecialtyViewModel)SpecialtyComboBox.SelectedItem;

                    var filteredServices = db.Services
                        .Where(s => s.Category == selectedSpecialty.Name)
                        .Select(s => new ServiceItemForPromocode
                        {
                            Id = s.Id,
                            DisplayName = $"{s.Name ?? "Без названия"} - {s.Price}₽ ({s.Duration}мин)",
                            Name = s.Name,
                            Price = s.Price,
                            Duration = s.Duration,
                            Category = s.Category
                        })
                        .ToList();

                    ServiceComboBox.ItemsSource = filteredServices;

                    if (filteredServices.Any())
                    {
                        ServiceComboBox.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке услуг: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            _isUpdating = false;
        }

        private void DiscountTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(DiscountTextBox.Text)) return;

            if (int.TryParse(DiscountTextBox.Text, out int discount))
            {
                if (discount < 1 || discount > 100)
                {
                    DiscountTextBox.Text = "10";
                    MessageBox.Show("Скидка должна быть от 1 до 100%", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs()) return;

            var selectedService = (ServiceItemForPromocode)ServiceComboBox.SelectedItem;
            var selectedSpecialty = (SpecialtyViewModel)SpecialtyComboBox.SelectedItem;
            int discount = int.Parse(DiscountTextBox.Text);
            DateTime expiryDate = DateTime.ParseExact(ExpiryDateTextBox.Text, "dd.MM.yyyy", null);
            DateTime expiryDateEnd = expiryDate.Date.AddDays(1).AddTicks(-1);

            using (var db = new AppDbContext())
            {
                if (db.Promocodes.Any(p => p.Promocode_Name == PromocodeTextBox.Text.Trim()))
                {
                    MessageBox.Show("Промокод с таким названием уже существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string description = $"Скидка {discount}% на услугу '{selectedService.Name}'";

                var newPromocode = new Promocode
                {
                    Promocode_Name = PromocodeTextBox.Text.Trim().ToUpper(),
                    Description_Promocode = description,
                    Expiry_Date = expiryDateEnd,
                    Discount = discount,
                    Specialty = selectedSpecialty.Name,
                    ServiceId = selectedService.Id
                };

                db.Promocodes.Add(newPromocode);
                db.SaveChanges();
            }

            MessageBox.Show($"Промокод успешно добавлен!\nДействует до: {expiryDate:dd.MM.yyyy}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(PromocodeTextBox.Text))
            {
                MessageBox.Show("Введите название промокода", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (SpecialtyComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите специализацию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (ServiceComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите услугу", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(DiscountTextBox.Text))
            {
                MessageBox.Show("Введите размер скидки", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            int discount;
            if (!int.TryParse(DiscountTextBox.Text, out discount) || discount < 1 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть числом от 1 до 100", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(ExpiryDateTextBox.Text))
            {
                MessageBox.Show("Введите дату окончания", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            DateTime expiryDate;
            if (!DateTime.TryParseExact(ExpiryDateTextBox.Text, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out expiryDate))
            {
                MessageBox.Show("Введите корректную дату в формате ДД.ММ.ГГГГ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (expiryDate.Date <= DateTime.Now.Date)
            {
                MessageBox.Show("Дата окончания должна быть позже сегодняшней даты", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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
            if (e.OriginalSource is FrameworkElement element && !(element is Button) && !(element is TextBox) && !(element is ComboBox))
            {
                this.DragMove();
            }
        }
    }

    public class SpecialtyViewModel
    {
        public string Name { get; set; } = "";
        public string DisplayName { get; set; } = "";
    }

    public class ServiceItemForPromocode
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = "";
        public string Name { get; set; } = "";
        public int Price { get; set; }
        public int Duration { get; set; }
        public string Category { get; set; } = "";
    }
}