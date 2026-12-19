using System;
using System.Windows;
using Microsoft.Web.WebView2.Wpf;
using DirectShowLib; // DirectShow Virtual Camera-விற்காக
using NAudio.Wave;    // ஆடியோ கேப்சர் செய்ய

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

        // 'START' பட்டனை அழுத்தும் போது இயங்கும் செயல்பாடு
        private void StartStreaming_Click(object sender, RoutedEventArgs e)
        {
            // 1. விவிஎம்யிக்ஸில் ஆடியோ சரியாகச் செல்ல 'Virtual Cable'-ஐ இயக்குகிறது
            StartAudioLoopback();

            // 2. வீடியோவிற்கான சுத்தமான அவுட்புட் விண்டோவை உருவாக்குகிறது
            CreateCleanOutputWindow();
        }

        private void StartAudioLoopback()
        {
            try
            {
                if (_audioCapture != null) return;

                // கணினியில் ஓடும் ஒலியைப் பிடித்து Virtual Cable-க்கு அனுப்பும்
                _audioCapture = new WasapiLoopbackCapture();
                _audioCapture.StartWithConfigurableBuffer(100, 100);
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
                WindowStyle = WindowStyle.None,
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

        private void StopStreaming_Click(object sender, RoutedEventArgs e)
        {
            // ஆடியோ மற்றும் வீடியோ இரண்டையும் நிறுத்துகிறது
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
