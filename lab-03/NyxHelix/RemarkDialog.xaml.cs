using System.Windows;
using NyxHelix.Models;
using NyxHelix.Services;

namespace NyxHelix;

public partial class RemarkDialog : Window
{
    public RemarkDialog() => InitializeComponent();

    private void Cancel_Click(object sender, RoutedEventArgs e) => Close();

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleBox.Text))
        {
            ErrorText.Text = "⚠ Вкажіть короткий заголовок.";
            return;
        }
        if (string.IsNullOrWhiteSpace(DescBox.Text))
        {
            ErrorText.Text = "⚠ Додайте докладний опис.";
            return;
        }

        StateService.Current.Remarks.Insert(0, new UserRemark
        {
            Title = TitleBox.Text.Trim(),
            Author = string.IsNullOrWhiteSpace(AuthorBox.Text) ? "Користувач" : AuthorBox.Text.Trim(),
            Description = DescBox.Text.Trim(),
            DateCreated = DateTime.Now.ToString("dd.MM.yyyy"),
            IsDone = false
        });
        StateService.Save();
        DialogResult = true;
        Close();
    }
}
