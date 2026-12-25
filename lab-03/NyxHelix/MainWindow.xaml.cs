using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using NyxHelix.Models;
using NyxHelix.Services;

namespace NyxHelix;

public partial class MainWindow : Window
{
    private double _zoom = 1.0;

    public MainWindow()
    {
        InitializeComponent();
        RefreshAllViews();
    }

    public void RefreshAllViews()
    {
        ApplyRegistryFilter();
        ArchiveList.ItemsSource = null;
        ArchiveList.ItemsSource = StateService.Current.VisualAssets;
        if (ArchiveList.Items.Count > 0 && ArchiveList.SelectedItem == null)
            ArchiveList.SelectedIndex = 0;

        AuditList.ItemsSource = null;
        AuditList.ItemsSource = StateService.Current.AuditLogs;

        LabNiktaCount.Text = $"Штамів у роботі: {StateService.Current.Strains.Count(s => s.Lab.Contains("Нікта"))}";
        LabErenCount.Text = $"Штамів у роботі: {StateService.Current.Strains.Count(s => s.Lab.Contains("Ерен"))}";
        LabHexaCount.Text = $"Штамів у роботі: {StateService.Current.Strains.Count(s => s.Lab.Contains("Гекса"))}";
    }

    private void ApplyRegistryFilter()
    {
        if (StrainList == null) return;

        var q = SearchBox?.Text?.Trim().ToLowerInvariant() ?? "";
        var lab = (LabFilterCombo?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Усі лабораторії";
        var st = (StatusFilterCombo?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Усі статуси";

        var filtered = StateService.Current.Strains.Where(s =>
            (string.IsNullOrEmpty(q) || s.Code.ToLowerInvariant().Contains(q) || s.Name.ToLowerInvariant().Contains(q)) &&
            (lab == "Усі лабораторії" || s.Lab == lab) &&
            (st == "Усі статуси" || s.Status == st)
        ).ToList();

        StrainList.ItemsSource = filtered;
    }

    private void FilterChanged(object sender, EventArgs e) => ApplyRegistryFilter();

    private void ResetFilter_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = "";
        LabFilterCombo.SelectedIndex = 0;
        StatusFilterCombo.SelectedIndex = 0;
        ApplyRegistryFilter();
    }

    private void StrainList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (StrainList.SelectedItem is Strain s)
        {
            SelectedStrainHeader.Text = $"{s.Code} — {s.Name} ({s.StatusBadge})";
            SelectedStrainMeta.Text = $"{s.Lab} · {s.ClearanceBadge} · Оновлено: {s.LastUpdated}\nПримітка: {s.Notes}";
        }
    }

    private void OpenSelectedSchema_Click(object sender, RoutedEventArgs e)
    {
        if (StrainList.SelectedItem is Strain s)
        {
            var match = StateService.Current.VisualAssets.FirstOrDefault(a => a.StrainCode == s.Code);
            SwitchTab(PanelArchive, BtnTabArchive, "S_NavArchive");
            if (match != null) ArchiveList.SelectedItem = match;
        }
        else
        {
            SwitchTab(PanelArchive, BtnTabArchive, "S_NavArchive");
        }
    }

    private void DeleteStrain_Click(object sender, RoutedEventArgs e)
    {
        if (StrainList.SelectedItem is not Strain s)
        {
            MessageBox.Show("Оберіть штам зі списку.", "NYX HELIX", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (MessageBox.Show($"Видалити запис {s.Code} ({s.Name}) з локального реєстру?", "Підтвердження",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            StateService.Current.Strains.Remove(s);
            StateService.Current.AuditLogs.Insert(0, new AuditEntry
            {
                Timestamp = DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
                Actor = "Ірина В. (L3)",
                StrainCode = s.Code,
                Action = "Видалення запису",
                Details = $"Видалено картку штаму {s.Name}."
            });
            StateService.Save();
            RefreshAllViews();
        }
    }

    private void SwitchTab(UIElement activePanel, Button activeBtn, string titleResKey)
    {
        PanelRegistry.Visibility = Visibility.Collapsed;
        PanelArchive.Visibility = Visibility.Collapsed;
        PanelLabs.Visibility = Visibility.Collapsed;
        activePanel.Visibility = Visibility.Visible;

        BtnTabRegistry.Style = (Style)Application.Current.Resources["SecondaryBtn"];
        BtnTabArchive.Style = (Style)Application.Current.Resources["SecondaryBtn"];
        BtnTabLabs.Style = (Style)Application.Current.Resources["SecondaryBtn"];
        activeBtn.Style = (Style)Application.Current.Resources["PrimaryBtn"];

        HeaderTitle.SetResourceReference(TextBlock.TextProperty, titleResKey);
    }

    private void NavRegistry_Click(object sender, RoutedEventArgs e) =>
        SwitchTab(PanelRegistry, BtnTabRegistry, "S_NavRegistry");

    private void NavArchive_Click(object sender, RoutedEventArgs e) =>
        SwitchTab(PanelArchive, BtnTabArchive, "S_NavArchive");

    private void NavLabs_Click(object sender, RoutedEventArgs e) =>
        SwitchTab(PanelLabs, BtnTabLabs, "S_NavLabs");

    private void HamburgerBtn_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.ContextMenu != null)
        {
            btn.ContextMenu.PlacementTarget = btn;
            btn.ContextMenu.IsOpen = true;
        }
    }

    private void OpenWizard_Click(object sender, RoutedEventArgs e)
    {
        var wiz = new ProtocolWizardWindow { Owner = this };
        if (wiz.ShowDialog() == true)
            RefreshAllViews();
    }

    private void OpenSettings_Click(object sender, RoutedEventArgs e)
    {
        var win = new SettingsWindow { Owner = this };
        win.ShowDialog();
        RefreshAllViews();
    }

    private void ArchiveList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ArchiveList.SelectedItem is not VisualAsset asset) return;

        AssetStrainBox.Text = asset.StrainCode;
        AssetVersionBox.Text = asset.Version;
        AssetNoteBox.Text = asset.Note;

        ArchiveSvgView.Visibility = Visibility.Collapsed;
        ArchiveBitmapView.Visibility = Visibility.Collapsed;

        if (!File.Exists(asset.FilePath)) return;

        if (asset.FilePath.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
        {
            ArchiveSvgView.Source = new Uri(asset.FilePath, UriKind.Absolute);
            ArchiveSvgView.Visibility = Visibility.Visible;
        }
        else
        {
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.UriSource = new Uri(asset.FilePath, UriKind.Absolute);
            bmp.EndInit();
            ArchiveBitmapView.Source = bmp;
            ArchiveBitmapView.Visibility = Visibility.Visible;
        }
    }

    private void AttachImage_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Title = "Оберіть локальну ілюстрацію (SVG або PNG)",
            Filter = "Зображення (*.svg;*.png;*.jpg)|*.svg;*.png;*.jpg"
        };
        if (dlg.ShowDialog() == true)
        {
            var asset = new VisualAsset
            {
                StrainCode = (StrainList.SelectedItem as Strain)?.Code ?? "NX-01",
                Title = Path.GetFileNameWithoutExtension(dlg.FileName),
                FilePath = dlg.FileName,
                Author = "Софія Р.",
                Version = "v1.0",
                DateAdded = DateTime.Now.ToString("dd.MM.yyyy"),
                Note = "Локальний файл прикріплено користувачем."
            };
            StateService.Current.VisualAssets.Insert(0, asset);
            StateService.Save();
            RefreshAllViews();
            ArchiveList.SelectedItem = asset;
        }
    }

    private void SaveAssetMeta_Click(object sender, RoutedEventArgs e)
    {
        if (ArchiveList.SelectedItem is not VisualAsset asset) return;
        asset.StrainCode = AssetStrainBox.Text.Trim();
        asset.Version = AssetVersionBox.Text.Trim();
        asset.Note = AssetNoteBox.Text.Trim();
        StateService.Save();
        RefreshAllViews();
        MessageBox.Show($"Локальну версію {asset.Version} для {asset.StrainCode} збережено!", "Візуальний архів",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void CanvasNeutral_Click(object sender, RoutedEventArgs e) =>
        ArchiveCanvas.Background = (SolidColorBrush)new BrushConverter().ConvertFromString("#7A7D82")!;
    private void CanvasWhite_Click(object sender, RoutedEventArgs e) =>
        ArchiveCanvas.Background = (SolidColorBrush)new BrushConverter().ConvertFromString("#F2F2F2")!;
    private void CanvasDark_Click(object sender, RoutedEventArgs e) =>
        ArchiveCanvas.Background = (SolidColorBrush)new BrushConverter().ConvertFromString("#16171C")!;

    private void ZoomIn_Click(object sender, RoutedEventArgs e) => SetZoom(Math.Min(2.0, _zoom + 0.25));
    private void ZoomOut_Click(object sender, RoutedEventArgs e) => SetZoom(Math.Max(0.5, _zoom - 0.25));

    private void SetZoom(double z)
    {
        _zoom = z;
        ArchiveZoomTransform.ScaleX = z;
        ArchiveZoomTransform.ScaleY = z;
        ZoomLabel.Text = $"{(int)(z * 100)}%";
    }

    private void AboutButton_Click(object sender, RoutedEventArgs e) => AboutPanel.Visibility = Visibility.Visible;
    private void CloseAbout_Click(object sender, RoutedEventArgs e) => AboutPanel.Visibility = Visibility.Collapsed;
    private void Exit_Click(object sender, RoutedEventArgs e) => Close();

    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        if (StateService.Current.ConfirmOnExit)
        {
            var res = MessageBox.Show("Завершити роботу з NYX HELIX? Усі дані вже збережено локально.",
                "Підтвердження виходу", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res != MessageBoxResult.Yes) e.Cancel = true;
        }
    }
}
