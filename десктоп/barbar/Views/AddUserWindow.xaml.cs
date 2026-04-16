using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using barbar.Data;
using barbar.Models;
using BCrypt.Net;

namespace barbar.Views
{
    public partial class AddUserWindow : Window
    {
        public AddUserWindow()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
            Loaded += AddUserWindow_Loaded;
        }

        private void AddUserWindow_Loaded(object sender, RoutedEventArgs e)
        {
            RegistrationDateTextBox.Text = DateTime.Now.ToString("dd.MM.yyyy");
        }

        private void RoleComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RoleComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string role = selectedItem.Tag?.ToString() ?? "";
                if (MasterTypeBorder != null)
                {
                    MasterTypeBorder.Visibility = role == "master" ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs()) return;

            string role = ((ComboBoxItem)RoleComboBox.SelectedItem).Tag?.ToString() ?? "";
            string masterType = role == "master" ? MasterTypeTextBox.Text.Trim() : "";

            DateTime registrationDate;
            if (!DateTime.TryParseExact(RegistrationDateTextBox.Text, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out registrationDate))
            {
                MessageBox.Show("Неверный формат даты", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newUser = new User
            {
                Name = NameTextBox.Text.Trim(),
                Email = EmailTextBox.Text.Trim(),
                Phone = PhoneTextBox.Text.Trim(),
                Registration_Date = registrationDate,
                Role = role,
                Password = BCrypt.Net.BCrypt.HashPassword(PasswordTextBox.Text.Trim(), 10)
            };

            try
            {
                using (var db = new AppDbContext())
                {
                    if (db.Users.Any(u => u.Email == newUser.Email || u.Phone == newUser.Phone))
                    {
                        MessageBox.Show("Пользователь с таким email или телефоном уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    db.Users.Add(newUser);
                    db.SaveChanges();

                    if (role == "master" && !string.IsNullOrEmpty(masterType))
                    {
                        db.MasterProfiles.Add(new MasterProfile
                        {
                            User_Id = newUser.Id,
                            Type = masterType,
                            Rating = 0
                        });
                        db.SaveChanges();
                    }
                }

                MessageBox.Show("Профиль успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите имя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text) || !EmailTextBox.Text.Contains("@"))
            {
                MessageBox.Show("Введите корректный email", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                MessageBox.Show("Введите телефон", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (RoleComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(PasswordTextBox.Text))
            {
                MessageBox.Show("Введите пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (PasswordTextBox.Text.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (PasswordTextBox.Text != ConfirmPasswordTextBox.Text)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            DateTime tempDate;
            if (!DateTime.TryParseExact(RegistrationDateTextBox.Text, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out tempDate))
            {
                MessageBox.Show("Введите корректную дату в формате ДД.ММ.ГГГГ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            string role = ((ComboBoxItem)RoleComboBox.SelectedItem).Tag?.ToString() ?? "";
            if (role == "master" && string.IsNullOrWhiteSpace(MasterTypeTextBox.Text))
            {
                MessageBox.Show("Введите специализацию мастера", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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
}