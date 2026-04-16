using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace barbar.Views
{
    public partial class MainWindow : Window
    {
        private Border dimOverlay;

        public MainWindow()
        {
            InitializeComponent();
            CreateDimOverlay();
            NavigateToPage("Analytics");
        }

        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag != null)
            {
                NavigateToPage(button.Tag.ToString());
                HighlightActiveButton(button);
            }
        }

        private void NavigateToPage(string pageName)
        {
            try
            {
                switch (pageName)
                {
                    case "Services":
                        MainFrame.Navigate(new Services());
                        break;
                    case "Promocodes":
                        MainFrame.Navigate(new Promocodes());
                        break;
                    case "Profiles":
                        MainFrame.Navigate(new Users());
                        break;
                    case "Journal":
                        MainFrame.Navigate(new Journal());
                        break;
                    case "Analytics":
                        MainFrame.Navigate(new Analytics());
                        break;
                    case "Payment":
                        MainFrame.Navigate(new Payment());
                        break;
                    default:
                        MainFrame.Navigate(new Analytics());
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка навигации: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void HighlightActiveButton(Button activeButton)
        {
            if (activeButton?.Parent is StackPanel panel)
            {
                foreach (var child in panel.Children)
                {
                    if (child is Button btn)
                    {
                        btn.Background = Brushes.Transparent;
                        btn.Foreground = Brushes.White;
                    }
                }

                activeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#58B05E"));
                activeButton.Foreground = Brushes.White;
            }
        }

        private void CreateDimOverlay()
        {
            dimOverlay = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(250, 0, 0, 0)),
                Opacity = 0,
                Visibility = Visibility.Collapsed,
                IsHitTestVisible = true
            };

            MainGrid.Children.Add(dimOverlay);
            Grid.SetColumnSpan(dimOverlay, 3);
            Grid.SetRowSpan(dimOverlay, 1);
            Panel.SetZIndex(dimOverlay, 1000);
        }

        public void ShowDimOverlay()
        {
            if (dimOverlay == null) return;
            if (dimOverlay.Visibility == Visibility.Visible) return;

            dimOverlay.Visibility = Visibility.Visible;
            var fadeIn = new DoubleAnimation
            {
                From = 0,
                To = 0.6,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new QuadraticEase()
            };
            dimOverlay.BeginAnimation(Border.OpacityProperty, fadeIn);
        }

        public void HideDimOverlay()
        {
            if (dimOverlay == null) return;

            var fadeOut = new DoubleAnimation
            {
                From = 0.6,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new QuadraticEase()
            };
            fadeOut.Completed += (s, e) => dimOverlay.Visibility = Visibility.Collapsed;
            dimOverlay.BeginAnimation(Border.OpacityProperty, fadeOut);
        }
    }
}