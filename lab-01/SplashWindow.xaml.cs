using System.Windows;

namespace NyxHelix;

public partial class SplashWindow : Window
{
    private const int SplashMilliseconds = 5000; 

    public SplashWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        const int steps = 50;
        for (int i = 1; i <= steps; i++)
        {
            await Task.Delay(SplashMilliseconds / steps);
            Progress.Value = i * 100.0 / steps;
            if (i == 20) StatusText.Text = "Завантаження реєстру штамів…";
            if (i == 40) StatusText.Text = "Перевірка рівня допуску…";
        }

        var main = new MainWindow();
        Application.Current.MainWindow = main;
        main.Show();
        Close();
    }
}
