using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using barbar.Data;
using barbar.Models;
using Microsoft.EntityFrameworkCore;

namespace barbar.Views
{
    public partial class Payment : Page
    {
        private AppDbContext _context;
        private Appointment _currentAppointment;

        public Payment()
        {
            InitializeComponent();
            _context = new AppDbContext();
            IdRecordTextBox.TextChanged += IdRecordTextBox_TextChanged;
        }

        private void IdRecordTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = IdRecordTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                ClearFields();
                return;
            }

            // Пытаемся найти запись по ID
            if (int.TryParse(searchText, out int recordId))
            {
                try
                {
                    _currentAppointment = _context.Appointments
                        .Include(r => r.Client)
                        .Include(r => r.Service)
                        .Include(r => r.Master)
                        .Include(r => r.Promocode)
                        .FirstOrDefault(r => r.Id == recordId);

                    if (_currentAppointment != null)
                    {
                        if (_currentAppointment.Status == AppointmentStatus.Оплачено)
                        {
                            AmountTextBox.Text = _currentAppointment.ForPayment.ToString();
                            ClientNameTextBox.Text = _currentAppointment.Client?.Name ?? "Клиент не найден";
                            ServiceNameTextBox.Text = _currentAppointment.Service?.Name ?? "Услуга не найдена";
                            return;
                        }

                        AmountTextBox.Text = _currentAppointment.ForPayment.ToString();
                        ClientNameTextBox.Text = _currentAppointment.Client?.Name ?? "Клиент не найден";
                        ServiceNameTextBox.Text = _currentAppointment.Service?.Name ?? "Услуга не найдена";
                    }
                    else
                    {
                        ClearFields();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    ClearFields();
                }
            }
            else
            {
                ClearFields();
            }
        }

        private void ClearFields()
        {
            AmountTextBox.Text = "";
            ClientNameTextBox.Text = "";
            ServiceNameTextBox.Text = "";
            _currentAppointment = null;
        }

        private void TerminalButton_Click(object sender, RoutedEventArgs e)
        {
            ProcessPayment("терминал");
        }

        private void CashButton_Click(object sender, RoutedEventArgs e)
        {
            ProcessPayment("наличные/перевод");
        }

        private void ProcessPayment(string paymentMethod)
        {
            if (_currentAppointment == null)
            {
                MessageBox.Show("Сначала введите ID записи!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_currentAppointment.Status == AppointmentStatus.Оплачено)
            {
                MessageBox.Show("Эта запись уже оплачена!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                ClearFields();
                IdRecordTextBox.Text = "";
                return;
            }

            try
            {
                _currentAppointment.Status = AppointmentStatus.Оплачено;
                _context.SaveChanges();

                MessageBox.Show($"Оплата прошла успешно!\n\nID записи: {_currentAppointment.Id}\nКлиент: {_currentAppointment.Client?.Name ?? "Клиент не найден"}\nУслуга: {_currentAppointment.Service?.Name ?? "Услуга не найдена"}\nСумма: {_currentAppointment.ForPayment}₽\nСпособ оплаты: {paymentMethod}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                ClearFields();
                IdRecordTextBox.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оплате: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}