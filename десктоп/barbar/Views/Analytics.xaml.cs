using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using barbar.Data;
using barbar.Models;
using Rectangle = System.Windows.Shapes.Rectangle;

namespace barbar.Views
{
    public partial class Analytics : Page
    {
        private AppDbContext _context;
        private const int MAX_AMOUNT = 150000;
        private const int MAX_HEIGHT = 400;
        private const int STEP_AMOUNT = 10000;
        private const int STEP_HEIGHT = 27;
        private DateTime _currentWeekMonday = DateTime.Now;
        private DateTime _currentMonth = DateTime.Now;

        public Analytics()
        {
            InitializeComponent();
            _context = new AppDbContext();
            Loaded += Analytics_Loaded;
        }

        private void Analytics_Loaded(object sender, RoutedEventArgs e)
        {
            SetDefaultDates();
            LoadWeeklyAnalytics();
            LoadMonthlyAnalytics();
            CheckDatabaseConnection();
        }

        private void SetDefaultDates()
        {
            _currentWeekMonday = GetNearestMonday(DateTime.Now);
            WeekStartDateTextBlock.Text = _currentWeekMonday.ToString("dd.MM.yyyy");
            _currentMonth = DateTime.Now;
            MonthStartDateTextBlock.Text = _currentMonth.ToString("MMMM yyyy", new System.Globalization.CultureInfo("ru-RU"));
        }

        private void CheckDatabaseConnection()
        {
            try
            {
                if (_context.Database.CanConnect())
                {
                    StatusTextBlock.Text = "✅ База данных подключена";
                    StatusTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(88, 176, 94));
                }
                else
                {
                    StatusTextBlock.Text = "❌ База данных не найдена";
                    StatusTextBlock.Foreground = Brushes.Red;
                }
            }
            catch
            {
                StatusTextBlock.Text = "❌ Ошибка подключения к БД";
                StatusTextBlock.Foreground = Brushes.Red;
            }
        }

        private DateTime GetNearestMonday(DateTime date)
        {
            int daysToSubtract = ((int)date.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            return date.AddDays(-daysToSubtract);
        }

        private void UpdateBarHeightFixed(Rectangle bar, int amount)
        {
            if (bar == null) return;

            int height = (int)((double)amount / STEP_AMOUNT * STEP_HEIGHT);
            height = Math.Min(height, MAX_HEIGHT);

            if (amount > 0 && height < 5) height = 5;

            bar.Height = height;

            if (height >= 300)
                bar.Fill = new SolidColorBrush(Color.FromRgb(255, 87, 34));
            else if (height >= 200)
                bar.Fill = new SolidColorBrush(Color.FromRgb(255, 193, 7));
            else
                bar.Fill = new SolidColorBrush(Color.FromRgb(88, 176, 94));

            bar.ToolTip = $"{amount:N0} ₽";
        }

        private void WeekStartDateTextBlock_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            WeekCalendar.SelectedDate = _currentWeekMonday;
            WeekDatePickerPopup.IsOpen = true;
        }

        private void WeekCalendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            if (WeekCalendar.SelectedDate.HasValue)
            {
                _currentWeekMonday = GetNearestMonday(WeekCalendar.SelectedDate.Value);
                WeekStartDateTextBlock.Text = _currentWeekMonday.ToString("dd.MM.yyyy");
                WeekDatePickerPopup.IsOpen = false;
                LoadWeeklyAnalytics();
            }
        }

        private void WeekPrevButton_Click(object sender, RoutedEventArgs e)
        {
            _currentWeekMonday = _currentWeekMonday.AddDays(-7);
            WeekStartDateTextBlock.Text = _currentWeekMonday.ToString("dd.MM.yyyy");
            LoadWeeklyAnalytics();
        }

        private void WeekNextButton_Click(object sender, RoutedEventArgs e)
        {
            _currentWeekMonday = _currentWeekMonday.AddDays(7);
            WeekStartDateTextBlock.Text = _currentWeekMonday.ToString("dd.MM.yyyy");
            LoadWeeklyAnalytics();
        }

        private void LoadWeeklyAnalytics()
        {
            try
            {
                DateTime weekStart = _currentWeekMonday;
                DateTime weekEnd = weekStart.AddDays(7).AddSeconds(-1);
                WeekDateTextBox.Text = $"{weekStart:dd.MM.yyyy} - {weekEnd:dd.MM.yyyy}";

                int weekTotal = _context.Appointments
                    .Where(r => r.Appointment_Date.Date >= weekStart.Date && r.Appointment_Date.Date <= weekEnd.Date && r.Status == AppointmentStatus.Оплачено)
                    .Sum(r => (int?)r.ForPayment) ?? 0;
                WeekSumTextBlock.Text = $"{weekTotal:N0} ₽";

                int[] weeklyData = new int[7];
                for (int i = 0; i < 7; i++)
                {
                    DateTime day = weekStart.AddDays(i);
                    weeklyData[i] = _context.Appointments
                        .Where(r => r.Appointment_Date.Date == day.Date && r.Status == AppointmentStatus.Оплачено)
                        .Sum(r => (int?)r.ForPayment) ?? 0;
                }

                UpdateBarHeightFixed(MonBar, weeklyData[0]);
                UpdateBarHeightFixed(TueBar, weeklyData[1]);
                UpdateBarHeightFixed(WedBar, weeklyData[2]);
                UpdateBarHeightFixed(ThuBar, weeklyData[3]);
                UpdateBarHeightFixed(FriBar, weeklyData[4]);
                UpdateBarHeightFixed(SatBar, weeklyData[5]);
                UpdateBarHeightFixed(SunBar, weeklyData[6]);
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"❌ Ошибка: {ex.Message}";
                StatusTextBlock.Foreground = Brushes.Red;
                WeekSumTextBlock.Text = "0 ₽";
            }
        }

        private void MonthStartDateTextBlock_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MonthCalendar.DisplayDate = _currentMonth;
            MonthDatePickerPopup.IsOpen = true;
        }

        private void MonthCalendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MonthCalendar.SelectedDate.HasValue)
            {
                _currentMonth = MonthCalendar.SelectedDate.Value;
                MonthStartDateTextBlock.Text = _currentMonth.ToString("MMMM yyyy", new System.Globalization.CultureInfo("ru-RU"));
                MonthDatePickerPopup.IsOpen = false;
                LoadMonthlyAnalytics();
            }
        }

        private void MonthPrevButton_Click(object sender, RoutedEventArgs e)
        {
            _currentMonth = _currentMonth.AddMonths(-1);
            MonthStartDateTextBlock.Text = _currentMonth.ToString("MMMM yyyy", new System.Globalization.CultureInfo("ru-RU"));
            LoadMonthlyAnalytics();
        }

        private void MonthNextButton_Click(object sender, RoutedEventArgs e)
        {
            _currentMonth = _currentMonth.AddMonths(1);
            MonthStartDateTextBlock.Text = _currentMonth.ToString("MMMM yyyy", new System.Globalization.CultureInfo("ru-RU"));
            LoadMonthlyAnalytics();
        }

        private void LoadMonthlyAnalytics()
        {
            try
            {
                DateTime monthStart = new DateTime(_currentMonth.Year, _currentMonth.Month, 1);
                DateTime monthEnd = monthStart.AddMonths(1).AddDays(-1);
                MonthDateTextBox.Text = $"{monthStart:dd.MM.yyyy} - {monthEnd:dd.MM.yyyy}";

                int monthTotal = _context.Appointments
                    .Where(r => r.Appointment_Date.Date >= monthStart.Date && r.Appointment_Date.Date <= monthEnd.Date && r.Status == AppointmentStatus.Оплачено)
                    .Sum(r => (int?)r.ForPayment) ?? 0;
                MonthSumTextBlock.Text = $"{monthTotal:N0} ₽";

                int[] monthlyData = new int[4];
                for (int week = 0; week < 4; week++)
                {
                    DateTime weekStart = monthStart.AddDays(week * 7);
                    DateTime weekEnd = weekStart.AddDays(7).AddDays(-1);
                    if (weekStart > monthEnd) break;
                    if (weekEnd > monthEnd) weekEnd = monthEnd;

                    monthlyData[week] = _context.Appointments
                        .Where(r => r.Appointment_Date.Date >= weekStart.Date && r.Appointment_Date.Date <= weekEnd.Date && r.Status == AppointmentStatus.Оплачено)
                        .Sum(r => (int?)r.ForPayment) ?? 0;
                }

                UpdateBarHeightFixed(Week1Bar, monthlyData[0]);
                UpdateBarHeightFixed(Week2Bar, monthlyData[1]);
                UpdateBarHeightFixed(Week3Bar, monthlyData[2]);
                UpdateBarHeightFixed(Week4Bar, monthlyData[3]);
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"❌ Ошибка: {ex.Message}";
                StatusTextBlock.Foreground = Brushes.Red;
                MonthSumTextBlock.Text = "0 ₽";
            }
        }
    }
}