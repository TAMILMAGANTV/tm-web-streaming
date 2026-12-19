using System;
using System.Windows;
using Microsoft.Web.WebView2.Wpf;

namespace TMWebStreaming
{
    public partial class MainWindow : Window
    {
        private Window? _cleanOutputWindow;
        private WebView2? _outputWebView;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainWebView?.CoreWebView2 != null && MainWebView.CoreWebView2.CanGoBack)
                MainWebView.CoreWebView2.GoBack();
        }

        private void ForwardButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainWebView?.CoreWebView2 != null && MainWebView.CoreWebView2.CanGoForward)
                MainWebView.CoreWebView2.GoForward();
        }

        private void GoButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(UrlTextBox.Text) && MainWebView?.CoreWebView2 != null)
            {
                string url = UrlTextBox.Text.Trim();
                if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                    url = "https://" + url;

                MainWebView.CoreWebView2.Navigate(url);
            }
        }

        private void StartStreaming_Click(object sender, RoutedEventArgs e)
        {
            if (_cleanOutputWindow != null)
            {
                _cleanOutputWindow.Show();
                return;
            }

            _cleanOutputWindow = new Window
            {
                Title = "TMWebStreaming - vMix Feed",
                Width = 1280,
                Height = 720,
                WindowStyle = WindowStyle.None,
                Background = System.Windows.Media.Brushes.Black,
                ShowInTaskbar = false
            };

            _outputWebView = new WebView2();
            _cleanOutputWindow.Content = _outputWebView;

            // WebView2 தயாரானதும் URL-ஐ லோட் செய்து விண்டோவைக் காட்டும்
            _outputWebView.EnsureCoreWebView2Async().ContinueWith(task =>
            {
                Dispatcher.Invoke(() =>
                {
                    if (MainWebView?.CoreWebView2 != null)
                    {
                        _outputWebView.CoreWebView2.Navigate(MainWebView.CoreWebView2.Source);
                    }
                    _cleanOutputWindow.Show();
                });
            });
        }

        private void StopStreaming_Click(object sender, RoutedEventArgs e)
        {
            if (_cleanOutputWindow != null)
            {
                _cleanOutputWindow.Close();
                _cleanOutputWindow = null;
            }
        }
    }
}
