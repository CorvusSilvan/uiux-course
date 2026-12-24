using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using NyxHelix.Models;
using NyxHelix.Services;

namespace NyxHelix;

public partial class ProtocolWizardWindow : Window
{
    private int _step = 1;
    private Strain? _selectedStrain;
    private string? _selectedSlot;

    private readonly (string Time, bool Busy, string Reason)[] _slots =
    {
        ("09:00", false, ""),
        ("09:30", false, ""),
        ("10:00", true, "10:00 — камера на УФ-стерилізації. Оберіть інший час."),
        ("10:30", false, ""),
        ("11:00", true, "11:00 — зарезервовано під аудит біобезпеки."),
        ("11:30", false, ""),
        ("13:00", false, ""),
        ("14:00", true, "14:00 — планове обслуговування фільтрів.")
    };

    public ProtocolWizardWindow()
    {
        InitializeComponent();
        WizardStrainList.ItemsSource = StateService.Current.Strains;
        BuildSlots();
    }

    private void WizardStrainList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selectedStrain = WizardStrainList.SelectedItem as Strain;
        if (_selectedStrain == null) return;

        if (_selectedStrain.ClearanceLevel == "L4")
        {
            ClearanceInfoText.Text = $"⚠ Увага: {_selectedStrain.Code} потребує спецдопуску L4 (погодження з Артемом Л.). Запис буде позначено в аудиті.";
            ClearanceInfoText.Foreground = (Brush)Application.Current.Resources["StatusWarnBrush"];
        }
        else
        {
            ClearanceInfoText.Text = $"✅ Допуск L3 підтверджено для {_selectedStrain.Code}. Можна переходити до вибору слоту.";
            ClearanceInfoText.Foreground = (Brush)Application.Current.Resources["StatusOkBrush"];
        }
        BtnNext.IsEnabled = true;
    }

    private void BuildSlots()
    {
        SlotsGrid.Children.Clear();
        foreach (var slot in _slots)
        {
            var btn = new Button
            {
                Content = slot.Busy ? $"⛔ {slot.Time}" : slot.Time,
                Margin = new Thickness(4),
                Padding = new Thickness(8, 10, 8, 10),
                Tag = slot,
                Cursor = slot.Busy ? Cursors.No : Cursors.Hand,
                Opacity = slot.Busy ? 0.45 : 1.0,
                Style = (Style)Application.Current.Resources["SecondaryBtn"]
            };
            btn.Click += Slot_Click;
            SlotsGrid.Children.Add(btn);
        }
    }

    private void Slot_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button clicked) return;
        var slot = ((string Time, bool Busy, string Reason))clicked.Tag;

        if (slot.Busy)
        {
            SlotStatusText.Text = $"⛔ {slot.Reason}";
            SlotStatusText.Foreground = (Brush)Application.Current.Resources["StatusDangerBrush"];
            return;
        }

        _selectedSlot = slot.Time;
        foreach (Button b in SlotsGrid.Children)
        {
            var s = ((string Time, bool Busy, string Reason))b.Tag;
            b.Style = (Style)Application.Current.Resources[s.Time == _selectedSlot ? "PrimaryBtn" : "SecondaryBtn"];
        }

        var dateStr = (DateCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
        SlotStatusText.Text = $"✔ Обрано: {dateStr} о {_selectedSlot}";
        SlotStatusText.Foreground = (Brush)Application.Current.Resources["StatusOkBrush"];
        BtnNext.IsEnabled = true;
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        if (_step == 2) ShowStep(1);
        else if (_step == 3) ShowStep(2);
    }

    private void Next_Click(object sender, RoutedEventArgs e)
    {
        if (_step == 1) ShowStep(2);
        else if (_step == 2) ShowStep(3);
        else if (_step == 3) CompleteWizard();
        else if (_step == 4) { DialogResult = true; Close(); }
    }

    private void ShowStep(int step)
    {
        _step = step;
        Step1Panel.Visibility = step == 1 ? Visibility.Visible : Visibility.Collapsed;
        Step2Panel.Visibility = step == 2 ? Visibility.Visible : Visibility.Collapsed;
        Step3Panel.Visibility = step == 3 ? Visibility.Visible : Visibility.Collapsed;
        SummaryPanel.Visibility = step == 4 ? Visibility.Visible : Visibility.Collapsed;

        BtnBack.Visibility = (step == 2 || step == 3) ? Visibility.Visible : Visibility.Collapsed;
        BtnNext.Content = step == 3 ? "✔ Підтвердити запис" : step == 4 ? "Закрити" : "Далі →";

        StepIndicator.Text = step switch
        {
            1 => "Крок 1 з 3 — оберіть штам і перевірте допуск",
            2 => "Крок 2 з 3 — оберіть дату та слот камери",
            3 => "Крок 3 з 3 — внесіть результат експерименту",
            _ => "Готово"
        };

        BtnNext.IsEnabled = step switch
        {
            1 => _selectedStrain != null,
            2 => _selectedSlot != null,
            _ => true
        };
    }

    private void CompleteWizard()
    {
        if (string.IsNullOrWhiteSpace(ResearcherBox.Text) || string.IsNullOrWhiteSpace(NotesBox.Text))
        {
            Step3Error.Text = "⚠ Вкажіть дослідника та примітку експерименту.";
            return;
        }
        Step3Error.Text = "";

        var newStatus = (NewStatusCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Дослідження";
        var dateStr = (DateCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

        _selectedStrain!.Status = newStatus;
        _selectedStrain.LastUpdated = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        _selectedStrain.Notes = NotesBox.Text.Trim();

        StateService.Current.AuditLogs.Insert(0, new AuditEntry
        {
            Timestamp = DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
            Actor = ResearcherBox.Text.Trim(),
            StrainCode = _selectedStrain.Code,
            Action = $"Протокол ({newStatus})",
            Details = $"Слот: {dateStr} {_selectedSlot}. {NotesBox.Text.Trim()}"
        });
        StateService.Save();

        SummaryText.Text = $"Штам: {_selectedStrain.Code} — {_selectedStrain.Name}\n" +
                           $"Новий статус: {_selectedStrain.StatusBadge}\n" +
                           $"Час камери: {dateStr} о {_selectedSlot}\n" +
                           $"Дослідник: {ResearcherBox.Text.Trim()}\n" +
                           $"Запис збережено локально та додано до журналу аудиту.";
        ShowStep(4);
    }
}
