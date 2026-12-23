using System.Windows;

namespace NyxHelix;

public record Strain(string Code, string Name, string Lab, string Status);

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
 
        StrainGrid.ItemsSource = new List<Strain>
        {
            new("NX-01", "Man-made evolution", "Лабораторія «Нікта»", "Ізольовано"),
            new("NX-04", "Twilight Herald",   "Лабораторія «Ерен»", "Дослідження"),
            new("NX-07", "Reaper",         "Лабораторія «Нікта»", "Архів"),
            new("NX-11", "Red Thread",       "Лабораторія «Гекса»", "Тестування"),
            new("NX-13", "Black Zenith",        "Лабораторія «Гекса»", "Ізольовано"),
        };
    }

    private void AboutButton_Click(object sender, RoutedEventArgs e) => AboutPanel.Visibility = Visibility.Visible;
    private void CloseAbout_Click(object sender, RoutedEventArgs e) => AboutPanel.Visibility = Visibility.Collapsed;
}
