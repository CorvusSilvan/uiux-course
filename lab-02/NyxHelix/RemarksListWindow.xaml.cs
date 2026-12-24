using System.Windows;
using System.Windows.Input;
using NyxHelix.Models;
using NyxHelix.Services;

namespace NyxHelix;

public partial class RemarksListWindow : Window
{
    public RemarksListWindow()
    {
        InitializeComponent();
        RemarksList.ItemsSource = StateService.Current.Remarks;
        UpdateCounter();
    }

    private void UpdateCounter()
    {
        int open = StateService.Current.Remarks.Count(r => !r.IsDone);
        int done = StateService.Current.Remarks.Count(r => r.IsDone);
        CounterText.Text = $"Відкрито: {open} · Виконано: {done}";
    }

    private void Check_Click(object sender, RoutedEventArgs e)
    {
        StateService.Save();
        UpdateCounter();
    }

    private void RemarksList_DoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (RemarksList.SelectedItem is UserRemark r)
        {
            MessageBox.Show($"{r.Description}\n\nАвтор: {r.Author} · Дата: {r.DateCreated}",
                r.Title, MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
