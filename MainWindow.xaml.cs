using System;
using System.Windows;
using Microsoft.Web.WebView2.Wpf;
using DirectShowLib;
using NAudio.Wave;

namespace TMWebStreaming
{
    public partial class MainWindow : Window
    {
        private Window? _cleanOutputWindow;
        private WebView2? _outputWebView;
        private WasapiLoopbackCapture? _audioCapture;

        public MainWindow()
        {
            InitializeComponent();
        }

        // விடுபட்ட 3 பட்டன் கோடுகள்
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

        // 'Start Feed' பட்டனை அழுத்தும் போது இயங்கும் செயல்பாடு
        private void StartStreaming_Click(object sender, RoutedEventArgs e)
        {
            StartAudioLoopback();
            CreateCleanOutputWindow();
        }

        private void StartAudioLoopback()
        {
            try
            {
                if (_audioCapture != null) return;

                // சரிசெய்யப்பட்டது: StartWithConfigurableBuffer என்பதற்குப் பதிலாக StartRecording()
                _audioCapture = new WasapiLoopbackCapture();
                _audioCapture.StartRecording();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ஆடியோவை இணைப்பதில் சிக்கல்: " + ex.Message);
            }
        }

        private void CreateCleanOutputWindow()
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
                // சரிசெய்யப்பட்டது: System.Windows.WindowStyle.None
                WindowStyle = System.Windows.WindowStyle.None,
                Background = System.Windows.Media.Brushes.Black,
                ShowInTaskbar = false
            };

            _outputWebView = new WebView2();
            _cleanOutputWindow.Content = _outputWebView;

            _outputWebView.EnsureCoreWebView2Async().ContinueWith(task =>
            {
                Dispatcher.Invoke(() =>
                {
                    if (MainWebView?.CoreWebView2 != null)
                    {
                        string sourceUrl = MainWebView.CoreWebView2.Source;
                        _outputWebView.CoreWebView2.Navigate(sourceUrl);
                    }
                    _cleanOutputWindow.Show();
                });
            });
        }

        // 'Stop Feed' பட்டனை அழுத்தும் போது இயங்கும் செயல்பாடு
        private void StopStreaming_Click(object sender, RoutedEventArgs e)
        {
            if (_audioCapture != null)
            {
                _audioCapture.StopRecording();
                _audioCapture.Dispose();
                _audioCapture = null;
            }

            if (_cleanOutputWindow != null)
            {
                _cleanOutputWindow.Close();
                _cleanOutputWindow = null;
            }
        }
    }
}
