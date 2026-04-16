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
    public partial class AddAppointment : Window
    {
        private AppDbContext _context;
        private bool _isUpdating = false;
        private Promocode _appliedPromocode = null;
        private DateTime _defaultDate = DateTime.Today;
        private List<ServiceItem> _allServices;
        private List<MasterItem> _allMasters;

        public AddAppointment()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
            Loaded += AddAppointment_Loaded;
        }

        private void AddAppointment_Loaded(object sender, RoutedEventArgs e)
        {
            _context = new AppDbContext();
            LoadAllData();
            SetupEvents();
            RegistrationDateTextBox.Text = DateTime.Now.ToString("dd.MM.yyyy");
            ServiceComboBox.SelectedItem = null;
            MasterComboBox.SelectedItem = null;
        }

        private void LoadAllData()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var services = db.Services.ToList();
                    _allServices = services.Select(s => new ServiceItem
                    {
                        Id = s.Id,
                        DisplayName = $"{s.Name} - {s.Price}₽ ({s.Duration}мин)",
                        Category = s.Category,
                        Price = s.Price,
                        Duration = s.Duration
                    }).ToList();

                    var masters = db.Users.Where(p => p.Role == "master").ToList();
                    var masterServices = db.Set<MasterService>().ToList();

                    _allMasters = masters.Select(m => new MasterItem
                    {
                        Id = m.Id,
                        DisplayName = m.Name,
                        ServiceIds = masterServices.Where(ms => ms.Master_Id == m.Id).Select(ms => ms.Service_Id).ToList()
                    }).ToList();

                    ServiceComboBox.ItemsSource = _allServices;
                    MasterComboBox.ItemsSource = _allMasters;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SetupEvents()
        {
            PhoneTextBox.TextChanged += PhoneTextBox_TextChanged;
            ServiceComboBox.SelectionChanged += ServiceComboBox_SelectionChanged;
            MasterComboBox.SelectionChanged += MasterComboBox_SelectionChanged;
            PromocodeTextBox.TextChanged += PromocodeTextBox_TextChanged;
        }

        private void PhoneTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string phone = PhoneTextBox.Text;
            if (!string.IsNullOrWhiteSpace(phone))
            {
                using (var db = new AppDbContext())
                {
                    var client = db.Users.FirstOrDefault(p => p.Phone == phone && p.Role == "client");
                    ClientTextBox.Text = client?.Name ?? "";
                }
            }
            else
            {
                ClientTextBox.Text = "";
            }
        }

        private void ServiceComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isUpdating) return;

            if (ServiceComboBox.SelectedItem is ServiceItem selectedService)
            {
                _isUpdating = true;
                CoastTextBox.Text = selectedService.Price.ToString();
                DurationTextBox.Text = selectedService.Duration.ToString();
                CheckAndApplyPromocode();

                var filteredMasters = _allMasters.Where(m => m.ServiceIds.Contains(selectedService.Id)).ToList();
                MasterComboBox.ItemsSource = filteredMasters;

                if (MasterComboBox.SelectedItem is MasterItem currentMaster && !filteredMasters.Any(m => m.Id == currentMaster.Id))
                {
                    MasterComboBox.SelectedItem = null;
                }

                _isUpdating = false;
            }
            else
            {
                if (!_isUpdating)
                {
                    _isUpdating = true;
                    CoastTextBox.Text = "";
                    DurationTextBox.Text = "";
                    ForPaymentTextBox.Text = "";
                    MasterComboBox.ItemsSource = _allMasters;
                    MasterComboBox.SelectedItem = null;
                    _isUpdating = false;
                }
            }
        }

        private void MasterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isUpdating) return;

            if (MasterComboBox.SelectedItem is MasterItem selectedMaster)
            {
                _isUpdating = true;
                var filteredServices = _allServices.Where(s => selectedMaster.ServiceIds.Contains(s.Id)).ToList();
                ServiceComboBox.ItemsSource = filteredServices;

                if (ServiceComboBox.SelectedItem is ServiceItem currentService && !filteredServices.Any(s => s.Id == currentService.Id))
                {
                    ServiceComboBox.SelectedItem = null;
                    CoastTextBox.Text = "";
                    DurationTextBox.Text = "";
                    ForPaymentTextBox.Text = "";
                }

                _isUpdating = false;
            }
            else
            {
                if (!_isUpdating)
                {
                    _isUpdating = true;
                    ServiceComboBox.ItemsSource = _allServices;
                    ServiceComboBox.SelectedItem = null;
                    CoastTextBox.Text = "";
                    DurationTextBox.Text = "";
                    ForPaymentTextBox.Text = "";
                    _isUpdating = false;
                }
            }
        }

        private void CheckAndApplyPromocode()
        {
            _appliedPromocode = null;

            if (string.IsNullOrWhiteSpace(PromocodeTextBox.Text) || ServiceComboBox.SelectedItem == null)
            {
                CalculateForPayment();
                return;
            }

            var selectedService = (ServiceItem)ServiceComboBox.SelectedItem;

            using (var db = new AppDbContext())
            {
                var promocode = db.Promocodes.FirstOrDefault(p => p.Promocode_Name == PromocodeTextBox.Text.Trim() && p.Expiry_Date >= DateTime.Now);

                if (promocode != null)
                {
                    if (promocode.ServiceId == selectedService.Id)
                    {
                        _appliedPromocode = promocode;
                        ForPaymentTextBox.ToolTip = $"✅ Применен промокод {promocode.Promocode_Name}: скидка {promocode.Discount}%";
                    }
                    else if (promocode.ServiceId == null && promocode.Specialty == selectedService.Category)
                    {
                        _appliedPromocode = promocode;
                        ForPaymentTextBox.ToolTip = $"✅ Применен промокод {promocode.Promocode_Name}: скидка {promocode.Discount}%";
                    }
                    else
                    {
                        ForPaymentTextBox.ToolTip = $"❌ Промокод не подходит к выбранной услуге";
                    }
                }
                else
                {
                    ForPaymentTextBox.ToolTip = "❌ Промокод не найден или просрочен";
                }
            }

            CalculateForPayment();
        }

        private void CalculateForPayment()
        {
            if (int.TryParse(CoastTextBox.Text, out int cost))
            {
                int finalPrice = cost;
                if (_appliedPromocode != null)
                {
                    int discountApplied = (int)(cost * _appliedPromocode.Discount / 100.0);
                    finalPrice = cost - discountApplied;
                }
                ForPaymentTextBox.Text = finalPrice.ToString();
            }
            else
            {
                ForPaymentTextBox.Text = "";
            }
        }

        private void PromocodeTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            CheckAndApplyPromocode();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateAppointment()) return;

            var selectedService = (ServiceItem)ServiceComboBox.SelectedItem;
            var selectedMaster = (MasterItem)MasterComboBox.SelectedItem;
            DateTime appointmentDate = DateTime.ParseExact(RegistrationDateTextBox.Text, "dd.MM.yyyy", null);
            DateTime appointmentTime = DateTime.Parse(TimeTextBox.Text);

            int finalPrice = selectedService.Price;
            int discountApplied = 0;
            int? promocodeId = null;

            if (_appliedPromocode != null)
            {
                discountApplied = (int)(selectedService.Price * _appliedPromocode.Discount / 100.0);
                finalPrice = selectedService.Price - discountApplied;
                promocodeId = _appliedPromocode.Id;
            }

            AppointmentStatus status = StatusComboBox.SelectedIndex == 1 ? AppointmentStatus.Оплачено : AppointmentStatus.Не_оплачено;

            try
            {
                using (var db = new AppDbContext())
                {
                    var newAppointment = new Appointment
                    {
                        Appointment_Date = appointmentDate,
                        Appointment_Time = appointmentTime.ToString("HH:mm"),
                        ForPayment = finalPrice,
                        Discount_Applied = discountApplied,
                        Status = status,
                        Valid = true,
                        User_Id = GetOrCreateClient(PhoneTextBox.Text, ClientTextBox.Text),
                        Master_Id = selectedMaster.Id,
                        Service_Id = selectedService.Id,
                        Promocode_Id = promocodeId
                    };

                    db.Appointments.Add(newAppointment);
                    db.SaveChanges();
                }

                string discountMessage = discountApplied > 0 ? $"\nСкидка: {discountApplied}₽" : "";
                MessageBox.Show($"Запись успешно добавлена!{discountMessage}\nК оплате: {finalPrice}₽", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateAppointment()
        {
            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                MessageBox.Show("Введите номер телефона!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (ServiceComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите услугу!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (MasterComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите мастера!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            DateTime tempTime;
            if (!DateTime.TryParse(TimeTextBox.Text, out tempTime))
            {
                MessageBox.Show("Введите корректное время (например: 14:30)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            DateTime tempDate;
            if (!DateTime.TryParseExact(RegistrationDateTextBox.Text, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out tempDate))
            {
                MessageBox.Show("Введите корректную дату (ДД.ММ.ГГГГ)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (tempDate.Date < DateTime.Today.Date)
            {
                MessageBox.Show("Дата записи не может быть в прошлом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private int? GetOrCreateClient(string phone, string name)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var client = db.Users.FirstOrDefault(p => p.Phone == phone && p.Role == "client");

                    if (client == null)
                    {
                        if (string.IsNullOrWhiteSpace(name))
                        {
                            var inputDialog = new InputDialog("Введите имя клиента:", "Новый клиент");
                            if (inputDialog.ShowDialog() != true || string.IsNullOrWhiteSpace(inputDialog.Answer))
                                return null;
                            name = inputDialog.Answer;
                        }

                        client = new User
                        {
                            Name = name,
                            Phone = phone,
                            Email = "",
                            Registration_Date = DateTime.Now,
                            Role = "client",
                            Password = "",
                            Ava = "",
                            B_Date = DateTime.Now
                        };
                        db.Users.Add(client);
                        db.SaveChanges();
                    }
                    else if (!string.IsNullOrWhiteSpace(name) && client.Name != name)
                    {
                        client.Name = name;
                        db.SaveChanges();
                    }

                    return client.Id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании клиента: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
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
            if (e.OriginalSource is FrameworkElement element &&
                !(element is Button) &&
                !(element is TextBox) &&
                !(element is ComboBox))
            {
                DragMove();
            }
        }

        public void SetDefaultDate(DateTime date)
        {
            _defaultDate = date;
            RegistrationDateTextBox.Text = date.ToString("dd.MM.yyyy");
        }
    }

    public class ServiceItem
    {
        public int Id { get; set; }
        public string DisplayName { get; set; }
        public string Category { get; set; }
        public int Price { get; set; }
        public int Duration { get; set; }
    }

    public class MasterItem
    {
        public int Id { get; set; }
        public string DisplayName { get; set; }
        public string Specialty { get; set; }
        public List<int> ServiceIds { get; set; } = new List<int>();
    }

    public class InputDialog : Window
    {
        public string Answer { get; private set; }

        public InputDialog(string question, string title)
        {
            Title = title;
            Width = 400;
            Height = 150;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;
            Background = System.Windows.Media.Brushes.White;
            Foreground = System.Windows.Media.Brushes.Black;

            var stackPanel = new StackPanel { Margin = new Thickness(20) };
            stackPanel.Children.Add(new TextBlock
            {
                Text = question,
                FontSize = 14,
                Margin = new Thickness(0, 0, 0, 10),
                TextWrapping = TextWrapping.Wrap
            });

            var textBox = new TextBox { FontSize = 14, Margin = new Thickness(0, 0, 0, 10) };
            stackPanel.Children.Add(textBox);

            var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var okButton = new Button { Content = "OK", Width = 60, Margin = new Thickness(0, 0, 5, 0) };
            okButton.Click += (s, e) => { Answer = textBox.Text; DialogResult = true; Close(); };

            var cancelButton = new Button { Content = "Отмена", Width = 60 };
            cancelButton.Click += (s, e) => { DialogResult = false; Close(); };

            buttonPanel.Children.Add(okButton);
            buttonPanel.Children.Add(cancelButton);
            stackPanel.Children.Add(buttonPanel);

            Content = stackPanel;
        }
    }
}