using System.Windows;

namespace NyxHelix;

public partial class SplashWindow : Window
{
    private const int SplashMilliseconds = 2400;
    private bool _opened;

    public SplashWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        const int steps = 30;
        for (int i = 1; i <= steps; i++)
        {
            if (_opened) return;
            await Task.Delay(SplashMilliseconds / steps);
            Progress.Value = i * 100.0 / steps;
            if (i == 10) StatusText.Text = "Завантаження локального реєстру штамів…";
            if (i == 20) StatusText.Text = "Перевірка рівня допуску та архіву SVG…";
        }
        OpenMain();
    }

    private void Skip_Click(object sender, RoutedEventArgs e) => OpenMain();

    private void OpenMain()
    {
        if (_opened) return;
        _opened = true;
        var main = new MainWindow();
        Application.Current.MainWindow = main;
        main.Show();
        Close();
    }
}
