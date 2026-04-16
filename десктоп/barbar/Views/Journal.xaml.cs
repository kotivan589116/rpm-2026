using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using barbar.Data;
using barbar.Models;
using Microsoft.EntityFrameworkCore;

namespace barbar.Views
{
    public partial class Journal : Page
    {
        private AppDbContext _context;
        private DateTime _currentDate = DateTime.Today;
        private Appointment _selectedAppointment = null;
        private const int START_HOUR = 9;
        private const int END_HOUR = 21;
        private const int MINUTE_WIDTH = 5;
        private const int ROW_HEIGHT = 100;

        public Journal()
        {
            InitializeComponent();
            _context = new AppDbContext();
            InitializeDate();
        }

        private void InitializeDate()
        {
            _currentDate = DateTime.Today;
            UpdateDateDisplay();
            LoadAppointments();
        }

        private void UpdateDateDisplay()
        {
            DateTextBlock.Text = _currentDate.ToString("dd.MM.yyyy");
            DayOfWeekTextBlock.Text = GetRussianDayOfWeek(_currentDate.DayOfWeek);
        }

        private string GetRussianDayOfWeek(DayOfWeek dayOfWeek)
        {
            switch (dayOfWeek)
            {
                case DayOfWeek.Monday: return "Понедельник";
                case DayOfWeek.Tuesday: return "Вторник";
                case DayOfWeek.Wednesday: return "Среда";
                case DayOfWeek.Thursday: return "Четверг";
                case DayOfWeek.Friday: return "Пятница";
                case DayOfWeek.Saturday: return "Суббота";
                case DayOfWeek.Sunday: return "Воскресенье";
                default: return "Неизвестно";
            }
        }

        private void LoadAppointments()
        {
            try
            {
                var appointments = _context.Appointments
                    .Include(r => r.Client)
                    .Include(r => r.Master)
                    .Include(r => r.Service)
                    .Include(r => r.Promocode)
                    .Where(r => r.Appointment_Date.Date == _currentDate.Date)
                    .OrderBy(r => r.Appointment_Time)
                    .ToList();

                MastersItemsControl.Items.Clear();
                _selectedAppointment = null;

                var allMasters = _context.Users
                    .Where(u => u.Role == "master" || u.Role == "Мастер" || u.Role == "Master")
                    .ToList();

                if (!allMasters.Any())
                {
                    ShowEmptyState("Нет зарегистрированных мастеров");
                    return;
                }

                foreach (var master in allMasters)
                {
                    var masterAppointments = appointments.Where(a => a.Master_Id == master.Id).ToList();
                    var masterRow = CreateMasterRow(master, masterAppointments);
                    MastersItemsControl.Items.Add(masterRow);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки записей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowEmptyState(string message)
        {
            var emptyBorder = new Border
            {
                Background = (Brush)FindResource("DarkGreyStringBrush"),
                CornerRadius = new CornerRadius(10),
                Height = 200,
                Child = new TextBlock
                {
                    Text = message,
                    FontSize = 18,
                    Foreground = Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
            MastersItemsControl.Items.Add(emptyBorder);
        }

        private Border CreateMasterRow(User master, List<Appointment> appointments)
        {
            var masterRow = new Border
            {
                Style = (Style)FindResource("MasterRowStyle"),
                Height = ROW_HEIGHT,
                Margin = new Thickness(0, 0, 0, 5)
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(200) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var masterInfo = CreateMasterInfo(master);
            Grid.SetColumn(masterInfo, 0);
            grid.Children.Add(masterInfo);

            var timeline = CreateTimeline(appointments);
            Grid.SetColumn(timeline, 1);
            grid.Children.Add(timeline);

            masterRow.Child = grid;
            return masterRow;
        }

        private Border CreateMasterInfo(User master)
        {
            var border = new Border
            {
                Background = (Brush)FindResource("MasterColumnBackground"),
                CornerRadius = new CornerRadius(10, 0, 0, 10),
                Margin = new Thickness(0, 0, 5, 0)
            };

            var stackPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(15, 0, 15, 0)
            };

            var ellipse = new Ellipse
            {
                Width = 60,
                Height = 60,
                Stroke = Brushes.White,
                StrokeThickness = 1,
                Fill = new SolidColorBrush(Colors.Gray),
                Margin = new Thickness(0, 0, 15, 0)
            };

            var textPanel = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            textPanel.Children.Add(new TextBlock
            {
                Text = master.Name ?? "Мастер",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White
            });
            textPanel.Children.Add(new TextBlock
            {
                Text = "Мастер",
                FontSize = 12,
                Foreground = (Brush)FindResource("LightGreyBrush")
            });

            stackPanel.Children.Add(ellipse);
            stackPanel.Children.Add(textPanel);
            border.Child = stackPanel;
            return border;
        }

        private Grid CreateTimeline(List<Appointment> appointments)
        {
            var timeline = new Grid { Background = (Brush)FindResource("MasterColumnBackground") };
            var canvas = new Canvas { Background = Brushes.Transparent };
            AddHourMarkers(canvas);

            foreach (var appointment in appointments)
            {
                AddAppointmentToCanvas(canvas, appointment);
            }

            timeline.Children.Add(canvas);
            return timeline;
        }

        private void AddHourMarkers(Canvas canvas)
        {
            int totalMinutes = (END_HOUR - START_HOUR) * 60;
            double totalWidth = totalMinutes * MINUTE_WIDTH;
            canvas.Width = totalWidth;
            canvas.Height = ROW_HEIGHT;

            for (int hour = START_HOUR; hour <= END_HOUR; hour++)
            {
                double x = (hour - START_HOUR) * 60 * MINUTE_WIDTH;
                var line = new Line
                {
                    X1 = x,
                    Y1 = 0,
                    X2 = x,
                    Y2 = ROW_HEIGHT,
                    Stroke = (Brush)FindResource("LightGreyBrush"),
                    StrokeThickness = 1,
                    Opacity = 0.3
                };
                canvas.Children.Add(line);

                var hourText = new TextBlock
                {
                    Text = $"{hour}:00",
                    FontSize = 11,
                    Foreground = (Brush)FindResource("LightGreyBrush"),
                    Margin = new Thickness(x + 5, 5, 0, 0)
                };
                canvas.Children.Add(hourText);
            }
        }

        private TimeSpan ParseTimeString(string timeString)
        {
            if (TimeSpan.TryParse(timeString, out var time)) return time;
            if (TimeSpan.TryParseExact(timeString, @"hh\:mm", null, out time)) return time;
            return TimeSpan.Zero;
        }

        private void AddAppointmentToCanvas(Canvas canvas, Appointment appointment)
        {
            try
            {
                TimeSpan startTimeSpan = ParseTimeString(appointment.Appointment_Time ?? "10:00");
                int durationMinutes = appointment.Service?.Duration ?? 60;

                if (durationMinutes < 24) durationMinutes = durationMinutes * 60;
                if (durationMinutes < 30) durationMinutes = 30;
                if (durationMinutes > 240) durationMinutes = 240;

                double startMinutes = (startTimeSpan.Hours - START_HOUR) * 60 + startTimeSpan.Minutes;
                double width = durationMinutes * MINUTE_WIDTH;
                double left = startMinutes * MINUTE_WIDTH;

                var appointmentCard = CreateAppointmentCard(appointment, startTimeSpan, durationMinutes);
                Canvas.SetLeft(appointmentCard, left);
                Canvas.SetTop(appointmentCard, 5);
                appointmentCard.Width = width - 4;
                appointmentCard.Height = ROW_HEIGHT - 10;
                canvas.Children.Add(appointmentCard);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка добавления записи: {ex.Message}");
            }
        }

        private Border CreateAppointmentCard(Appointment appointment, TimeSpan startTime, int durationMinutes)
        {
            var border = new Border
            {
                Style = (Style)FindResource("RecordCardStyle"),
                Tag = appointment.Id,
                Cursor = Cursors.Hand
            };

            if (appointment.Status == AppointmentStatus.Оплачено)
            {
                border.Background = (Brush)FindResource("GreenBrush");
                border.BorderBrush = (Brush)FindResource("LightGreenBrush");
            }
            else
            {
                border.Background = (Brush)FindResource("RedBrush");
                border.BorderBrush = (Brush)FindResource("LightRedBrush");
            }
            border.BorderThickness = new Thickness(2);

            var stackPanel = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(8, 4, 8, 4)
            };

            // Добавляем ID записи в самом верху
            stackPanel.Children.Add(new TextBlock
            {
                Text = $"№{appointment.Id}",
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                Foreground = (Brush)FindResource("SemiTransparentWhite"),
                Margin = new Thickness(0, 0, 0, 4)
            });

            stackPanel.Children.Add(new TextBlock
            {
                Text = appointment.Service?.Name ?? "Услуга не указана",
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                TextWrapping = TextWrapping.Wrap,
                MaxHeight = 40
            });

            stackPanel.Children.Add(new TextBlock
            {
                Text = appointment.Client?.Name ?? "Клиент не указан",
                FontSize = 10,
                Foreground = (Brush)FindResource("SemiTransparentWhite"),
                Margin = new Thickness(0, 2, 0, 0)
            });

            stackPanel.Children.Add(new TextBlock
            {
                Text = $"{appointment.ForPayment} ₽",
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 2, 0, 0)
            });

            var endTime = startTime.Add(TimeSpan.FromMinutes(durationMinutes));
            stackPanel.Children.Add(new TextBlock
            {
                Text = $"{startTime:hh\\:mm}-{endTime:hh\\:mm}",
                FontSize = 9,
                Foreground = (Brush)FindResource("SemiTransparentWhite"),
                Margin = new Thickness(0, 2, 0, 0)
            });

            if (appointment.Promocode != null)
            {
                stackPanel.Children.Add(new TextBlock
                {
                    Text = $"Промокод: {appointment.Promocode.Promocode_Name}",
                    FontSize = 8,
                    Foreground = (Brush)FindResource("SemiTransparentWhite"),
                    Margin = new Thickness(0, 2, 0, 0)
                });

                if (appointment.Discount_Applied > 0)
                {
                    stackPanel.Children.Add(new TextBlock
                    {
                        Text = $"Скидка: {appointment.Discount_Applied}₽",
                        FontSize = 8,
                        Foreground = (Brush)FindResource("LightGreenBrush")
                    });
                }
            }

            border.Child = stackPanel;
            border.MouseLeftButtonDown += (s, e) => SelectAppointment(appointment, border);
            return border;
        }

        private void SelectAppointment(Appointment appointment, Border selectedBorder)
        {
            if (_selectedAppointment != null)
            {
                var previousBorder = FindBorderByAppointmentId(_selectedAppointment.Id);
                if (previousBorder != null)
                {
                    if (_selectedAppointment.Status == AppointmentStatus.Оплачено)
                    {
                        previousBorder.Background = (Brush)FindResource("GreenBrush");
                        previousBorder.BorderBrush = (Brush)FindResource("LightGreenBrush");
                    }
                    else
                    {
                        previousBorder.Background = (Brush)FindResource("RedBrush");
                        previousBorder.BorderBrush = (Brush)FindResource("LightRedBrush");
                    }
                    previousBorder.BorderThickness = new Thickness(2);
                }
            }

            _selectedAppointment = appointment;
            selectedBorder.Background = (Brush)FindResource("LightGreyBrush");
            selectedBorder.BorderBrush = Brushes.Yellow;
            selectedBorder.BorderThickness = new Thickness(3);
        }

        private Border FindBorderByAppointmentId(int appointmentId)
        {
            foreach (var item in MastersItemsControl.Items)
            {
                if (item is Border masterRow && masterRow.Child is Grid grid)
                {
                    foreach (var child in grid.Children)
                    {
                        if (child is Border timeline && timeline.Child is Canvas canvas)
                        {
                            foreach (var canvasChild in canvas.Children)
                            {
                                if (canvasChild is Border recordBorder && recordBorder.Tag is int id && id == appointmentId)
                                {
                                    return recordBorder;
                                }
                            }
                        }
                    }
                }
            }
            return null;
        }

        private async void DeleteSelectedAppointment()
        {
            if (_selectedAppointment == null)
            {
                MessageBox.Show("Пожалуйста, выберите запись для удаления.", "Нет выбранной записи", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Вы действительно хотите удалить запись #{_selectedAppointment.Id}?\n\nКлиент: {_selectedAppointment.Client?.Name ?? "Не указан"}\nУслуга: {_selectedAppointment.Service?.Name ?? "Не указана"}\nМастер: {_selectedAppointment.Master?.Name ?? "Не указан"}\nВремя: {_selectedAppointment.Appointment_Time}\n\nЭто действие нельзя отменить!", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _context.Appointments.Remove(_selectedAppointment);
                    await _context.SaveChangesAsync();
                    MessageBox.Show("Запись успешно удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    _selectedAppointment = null;
                    LoadAppointments();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении записи: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void PrevDateButton_Click(object sender, RoutedEventArgs e)
        {
            _currentDate = _currentDate.AddDays(-1);
            UpdateDateDisplay();
            LoadAppointments();
        }

        private void NextDateButton_Click(object sender, RoutedEventArgs e)
        {
            _currentDate = _currentDate.AddDays(1);
            UpdateDateDisplay();
            LoadAppointments();
        }

        private void DateTextBlock_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DateCalendar.SelectedDate = _currentDate;
            DatePickerPopup.IsOpen = true;
        }

        private void DateCalendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DateCalendar.SelectedDate.HasValue)
            {
                _currentDate = DateCalendar.SelectedDate.Value;
                UpdateDateDisplay();
                LoadAppointments();
                DatePickerPopup.IsOpen = false;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                if (mainWindow != null) mainWindow.ShowDimOverlay();

                var addWindow = new AddAppointment();
                addWindow.Owner = mainWindow;
                addWindow.SetDefaultDate(_currentDate);
                addWindow.Closed += (s, args) =>
                {
                    if (mainWindow != null) mainWindow.HideDimOverlay();
                    if (addWindow.DialogResult == true) LoadAppointments();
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
            DeleteSelectedAppointment();
        }
    }
}