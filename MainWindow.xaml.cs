using System;
using System.Windows;
using Microsoft.Web.WebView2.Wpf;

namespace TMWebStreaming
{
    public partial class MainWindow : Window
    {
        private Window _cleanOutputWindow;
        private WebView2 _outputWebView;

        public MainWindow()
        {
            InitializeComponent();
        }

        // 'START' பட்டனை அழுத்தும் போது இயங்கும் செயல்பாடு
        private void StartStreaming_Click(object sender, RoutedEventArgs e)
        {
            // 1. விஎம்யிக்ஸில் வீடியோவை கேமராவாக அனுப்ப, 
            // முன்பே செட் செய்த Virtual Camera மென்பொருளை இயக்கவும்.
            
            // 2. சுத்தமான அவுட்புட் விண்டோவை உருவாக்கவும்
            CreateCleanOutputWindow();

            // 3. மெயின் விண்டோவில் உள்ள URL-ஐ அவுட்புட் விண்டோவிற்கு அனுப்பவும்
            if (MainWebView?.CoreWebView2 != null && _outputWebView?.CoreWebView2 != null)
            {
                string currentUrl = MainWebView.CoreWebView2.Source;
                _outputWebView.CoreWebView2.Navigate(currentUrl);
            }
        }

        private void CreateCleanOutputWindow()
        {
            // ஏற்கனவே விண்டோ இருந்தால் அதைத் தவிர்க்கவும்
            if (_cleanOutputWindow != null) return;

            _cleanOutputWindow = new Window
            {
                Title = "TMWebStreaming - vMix Feed",
                Width = 1280,
                Height = 720,
                WindowStyle = WindowStyle.None, // அட்ரஸ் பார், பார்டர்கள் இருக்காது
                Background = System.Windows.Media.Brushes.Black,
                ShowInTaskbar = false
            };

            _outputWebView = new WebView2();
            _cleanOutputWindow.Content = _outputWebView;

            _outputWebView.EnsureCoreWebView2Async().ContinueWith(task =>
            {
                Dispatcher.Invoke(() =>
                {
                    _cleanOutputWindow.Show();
                });
            });
        }

        // விண்டோவை மூட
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
