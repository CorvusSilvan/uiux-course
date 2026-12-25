using System.Windows;
using System.Windows.Controls;
using NyxHelix.Services;

namespace NyxHelix;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
        LightThemeCheck.IsChecked = StateService.Current.IsLightTheme;
        ConfirmExitCheck.IsChecked = StateService.Current.ConfirmOnExit;
        RefreshRemarksModeUI();
    }

    private void SwitchPanel(UIElement panel, Button btn)
    {
        PanelGraphics.Visibility = Visibility.Collapsed;
        PanelLanguage.Visibility = Visibility.Collapsed;
        PanelRemarks.Visibility = Visibility.Collapsed;
        PanelGeneral.Visibility = Visibility.Collapsed;
        panel.Visibility = Visibility.Visible;

        TabGraphics.Style = (Style)Application.Current.Resources["SecondaryBtn"];
        TabLanguage.Style = (Style)Application.Current.Resources["SecondaryBtn"];
        TabRemarks.Style = (Style)Application.Current.Resources["SecondaryBtn"];
        TabGeneral.Style = (Style)Application.Current.Resources["SecondaryBtn"];
        btn.Style = (Style)Application.Current.Resources["PrimaryBtn"];
    }

    private void NavGraphics_Click(object sender, RoutedEventArgs e) => SwitchPanel(PanelGraphics, TabGraphics);
    private void NavLanguage_Click(object sender, RoutedEventArgs e) => SwitchPanel(PanelLanguage, TabLanguage);
    private void NavRemarks_Click(object sender, RoutedEventArgs e) => SwitchPanel(PanelRemarks, TabRemarks);
    private void NavGeneral_Click(object sender, RoutedEventArgs e) => SwitchPanel(PanelGeneral, TabGeneral);

    private void ThemeCheck_Click(object sender, RoutedEventArgs e)
    {
        StateService.Current.IsLightTheme = LightThemeCheck.IsChecked == true;
        ThemeAndLangManager.ApplyTheme(StateService.Current.IsLightTheme);
        StateService.Save();
    }

    private void Scale100_Click(object sender, RoutedEventArgs e) => SetScale(1.0);
    private void Scale120_Click(object sender, RoutedEventArgs e) => SetScale(1.2);
    private void Scale135_Click(object sender, RoutedEventArgs e) => SetScale(1.35);

    private void SetScale(double s)
    {
        StateService.Current.FontScale = s;
        ThemeAndLangManager.ApplyFontScale(s);
        StateService.Save();
    }

    private void LangUk_Click(object sender, RoutedEventArgs e) => SetLang("uk");
    private void LangEn_Click(object sender, RoutedEventArgs e) => SetLang("en");

    private void SetLang(string lang)
    {
        StateService.Current.Language = lang;
        ThemeAndLangManager.ApplyLanguage(lang);
        StateService.Save();
    }

    private void ExitCheck_Click(object sender, RoutedEventArgs e)
    {
        StateService.Current.ConfirmOnExit = ConfirmExitCheck.IsChecked == true;
        StateService.Save();
    }

    private void ToggleDevMode_Click(object sender, RoutedEventArgs e)
    {
        var next = !StateService.Current.IsDeveloperMode;
        var msg = next
            ? "Перейти в режим розробника? У розділі «Зауваження» відкриється список усіх зауважень зі статусами."
            : "Повернутися в режим користувача?";
        if (MessageBox.Show(msg, "Режим роботи", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            StateService.Current.IsDeveloperMode = next;
            StateService.Save();
            RefreshRemarksModeUI();
            SwitchPanel(PanelRemarks, TabRemarks);
        }
    }

    private void RefreshRemarksModeUI()
    {
        bool dev = StateService.Current.IsDeveloperMode;
        int open = StateService.Current.Remarks.Count(r => !r.IsDone);
        int done = StateService.Current.Remarks.Count(r => r.IsDone);

        ModeStatusText.Text = dev ? "Поточний режим: Розробник" : "Поточний режим: Користувач";
        BtnToggleDevMode.Content = dev ? "Перейти в режим користувача" : "Перейти в режим розробника";

        if (dev)
        {
            RemarkModeDesc.Text = $"Режим розробника: Відкрито: {open} · Виконано: {done}.";
            BtnRemarkAction.Content = "📋 Переглянути зауваження";
        }
        else
        {
            RemarkModeDesc.Text = "Опишіть незручність у застосунку — зауваження збережеться в локальному списку.";
            BtnRemarkAction.Content = "✍ Залишити зауваження";
        }
    }

    private void RemarkAction_Click(object sender, RoutedEventArgs e)
    {
        if (StateService.Current.IsDeveloperMode)
        {
            new RemarksListWindow { Owner = this }.ShowDialog();
            RefreshRemarksModeUI();
        }
        else
        {
            var dlg = new RemarkDialog { Owner = this };
            if (dlg.ShowDialog() == true)
                RemarkFeedbackText.Text = "✔ Зауваження збережено.";
        }
    }

    private void ResetAll_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show("Скинути всі штами, аудит і налаштування до початкових?", "Скидання",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
        {
            StateService.ResetToDefaults();
            ThemeAndLangManager.ApplyAll();
            LightThemeCheck.IsChecked = false;
            ConfirmExitCheck.IsChecked = true;
            RefreshRemarksModeUI();
        }
    }
}
