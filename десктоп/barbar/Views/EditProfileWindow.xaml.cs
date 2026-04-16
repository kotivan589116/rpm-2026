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
    public partial class EditProfileWindow : Window
    {
        private AppDbContext _context;
        private User _currentUser;
        private int _userId;

        public EditProfileWindow()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
            _context = new AppDbContext();
        }

        public EditProfileWindow(int userId) : this()
        {
            _userId = userId;
            LoadUserData();
        }

        private void LoadUserData()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    _currentUser = db.Users.FirstOrDefault(u => u.Id == _userId);
                    if (_currentUser == null)
                    {
                        MessageBox.Show("Пользователь не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        DialogResult = false;
                        Close();
                        return;
                    }
                }

                NameTextBox.Text = _currentUser.Name;
                EmailTextBox.Text = _currentUser.Email;
                PhoneTextBox.Text = _currentUser.Phone;
                RegistrationDateTextBox.Text = _currentUser.Registration_Date.ToString("dd.MM.yyyy");

                string roleLower = (_currentUser.Role ?? "client").ToLower();
                if (roleLower == "client") RoleComboBox.SelectedIndex = 0;
                else if (roleLower == "master") RoleComboBox.SelectedIndex = 1;
                else if (roleLower == "admin") RoleComboBox.SelectedIndex = 2;
                else RoleComboBox.SelectedIndex = 0;

                if (_currentUser.Role == "master")
                {
                    using (var db = new AppDbContext())
                    {
                        var masterProfile = db.MasterProfiles.FirstOrDefault(mp => mp.User_Id == _userId);
                        if (masterProfile != null && MasterTypeTextBox != null)
                        {
                            MasterTypeTextBox.Text = masterProfile.Type;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                DialogResult = false;
                Close();
            }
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

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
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

            try
            {
                using (var db = new AppDbContext())
                {
                    var userToUpdate = db.Users.FirstOrDefault(u => u.Id == _userId);
                    if (userToUpdate == null)
                    {
                        MessageBox.Show("Пользователь не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    var existingUser = db.Users.FirstOrDefault(u => (u.Email == EmailTextBox.Text.Trim() || u.Phone == PhoneTextBox.Text.Trim()) && u.Id != _userId);
                    if (existingUser != null)
                    {
                        MessageBox.Show("Пользователь с таким email или телефоном уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    userToUpdate.Name = NameTextBox.Text.Trim();
                    userToUpdate.Email = EmailTextBox.Text.Trim();
                    userToUpdate.Phone = PhoneTextBox.Text.Trim();
                    userToUpdate.Registration_Date = registrationDate;
                    userToUpdate.Role = role;

                    if (!string.IsNullOrWhiteSpace(PasswordTextBox.Text))
                    {
                        userToUpdate.Password = BCrypt.Net.BCrypt.HashPassword(PasswordTextBox.Text.Trim(), 10);
                    }

                    db.SaveChanges();

                    if (role == "master")
                    {
                        var masterProfile = db.MasterProfiles.FirstOrDefault(mp => mp.User_Id == _userId);
                        if (masterProfile != null)
                        {
                            masterProfile.Type = masterType;
                            db.SaveChanges();
                        }
                        else if (!string.IsNullOrEmpty(masterType))
                        {
                            db.MasterProfiles.Add(new MasterProfile
                            {
                                User_Id = userToUpdate.Id,
                                Type = masterType,
                                Rating = 0
                            });
                            db.SaveChanges();
                        }
                    }
                    else
                    {
                        var masterProfile = db.MasterProfiles.FirstOrDefault(mp => mp.User_Id == _userId);
                        if (masterProfile != null)
                        {
                            db.MasterProfiles.Remove(masterProfile);
                            db.SaveChanges();
                        }
                    }
                }

                MessageBox.Show("Профиль успешно обновлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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

            if (!string.IsNullOrWhiteSpace(PasswordTextBox.Text))
            {
                if (PasswordTextBox.Text.Length < 6)
                {
                    MessageBox.Show("Пароль должен содержать минимум 6 символов", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(ConfirmPasswordTextBox.Text))
                {
                    MessageBox.Show("Подтвердите новый пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                if (PasswordTextBox.Text != ConfirmPasswordTextBox.Text)
                {
                    MessageBox.Show("Пароли не совпадают", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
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