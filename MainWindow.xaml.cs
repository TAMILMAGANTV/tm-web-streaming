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

    // WebView2 சரியாகத் தயாரானதும் URL-ஐ லோட் செய்கிறோம்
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
