using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using barbar.Data;
using barbar.Models;
using barbar.Views.Windows;

namespace barbar.Views
{
    public partial class Users : Page
    {
        public Users()
        {
            InitializeComponent();
            Loaded += Users_Loaded;
        }

        private void Users_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUsersFromDatabase();
        }

        private void LoadUsersFromDatabase()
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

                    var users = db.Users.OrderBy(p => p.Name).ToList();
                    var masterProfiles = db.MasterProfiles.ToDictionary(mp => mp.User_Id, mp => mp.Type);

                    UsersListBox.ItemsSource = users.Select(p => new UserViewModel
                    {
                        Id = p.Id,
                        Name = p.Name ?? "Без имени",
                        Email = p.Email ?? "Не указан",
                        Phone = p.Phone ?? "Не указан",
                        RegistrationDate = p.Registration_Date.ToString("dd.MM.yyyy"),
                        Role = p.Role == "admin" ? "Админ" : (p.Role == "master" ? "Мастер" : (p.Role == "client" ? "Клиент" : (p.Role ?? "Неизвестно"))),
                        Specialty = (p.Role == "master" && masterProfiles.ContainsKey(p.Id)) ? (masterProfiles[p.Id] ?? "") : "",
                        User = p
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

                var addWindow = new AddUserWindow();
                addWindow.Owner = mainWindow;
                addWindow.Closed += (s, args) =>
                {
                    if (mainWindow != null) mainWindow.HideDimOverlay();
                    if (addWindow.DialogResult == true) LoadUsersFromDatabase();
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
            var selectedItem = UsersListBox.SelectedItem as UserViewModel;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите пользователя для удаления", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show($"Удалить пользователя '{selectedItem.Name}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                using (var db = new AppDbContext())
                {
                    var userToDelete = db.Users.Find(selectedItem.Id);
                    if (userToDelete != null)
                    {
                        if (userToDelete.Role == "master")
                        {
                            var masterProfile = db.MasterProfiles.FirstOrDefault(mp => mp.User_Id == selectedItem.Id);
                            if (masterProfile != null) db.MasterProfiles.Remove(masterProfile);
                        }
                        db.Users.Remove(userToDelete);
                        db.SaveChanges();
                    }
                }

                UsersListBox.SelectedItem = null;
                LoadUsersFromDatabase();
                MessageBox.Show("Пользователь успешно удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = UsersListBox.SelectedItem as UserViewModel;
            if (selectedItem == null)
            {
                MessageBox.Show("Выберите пользователя для изменения", "Изменение", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                if (mainWindow != null) mainWindow.ShowDimOverlay();

                var editWindow = new EditProfileWindow(selectedItem.Id);
                editWindow.Owner = mainWindow;
                editWindow.Closed += (s, args) =>
                {
                    if (mainWindow != null) mainWindow.HideDimOverlay();
                    if (editWindow.DialogResult == true) LoadUsersFromDatabase();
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

        private void ItemEditButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag == null) return;

            int userId = (int)button.Tag;
            try
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                if (mainWindow != null) mainWindow.ShowDimOverlay();

                var editWindow = new EditProfileWindow(userId);
                editWindow.Owner = mainWindow;
                editWindow.Closed += (s, args) =>
                {
                    if (mainWindow != null) mainWindow.HideDimOverlay();
                    if (editWindow.DialogResult == true) LoadUsersFromDatabase();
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

        private void ItemDeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag == null) return;

            int userId = (int)button.Tag;
            var result = MessageBox.Show("Удалить пользователя?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                using (var db = new AppDbContext())
                {
                    var userToDelete = db.Users.Find(userId);
                    if (userToDelete != null)
                    {
                        if (userToDelete.Role == "master")
                        {
                            var masterProfile = db.MasterProfiles.FirstOrDefault(mp => mp.User_Id == userId);
                            if (masterProfile != null) db.MasterProfiles.Remove(masterProfile);
                        }
                        db.Users.Remove(userToDelete);
                        db.SaveChanges();
                    }
                }

                LoadUsersFromDatabase();
                MessageBox.Show("Пользователь успешно удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class UserViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string RegistrationDate { get; set; } = "";
        public string Role { get; set; } = "";
        public string Specialty { get; set; } = "";
        public User User { get; set; }
    }
}