using System.Windows;
using System.Windows.Media;

namespace NyxHelix.Services;

public static class ThemeAndLangManager
{
    private static SolidColorBrush Brush(string hex) =>
        (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;

    public static void ApplyAll()
    {
        var state = StateService.Current;
        ApplyTheme(state.IsLightTheme);
        ApplyFontScale(state.FontScale);
        ApplyLanguage(state.Language);
    }

    public static void ApplyTheme(bool isLight)
    {
        var res = Application.Current.Resources;

        if (!isLight)
        {
            res["BgPrimaryBrush"] = Brush("#0D0D0F");
            res["BgSurfaceBrush"] = Brush("#16171C");
            res["BgCardBrush"] = Brush("#1C1E24");
            res["BgInputBrush"] = Brush("#121318");
            res["TextPrimaryBrush"] = Brush("#F2F2F2");
            res["TextSecondaryBrush"] = Brush("#9CA3AF");
            res["BorderSubtleBrush"] = Brush("#2E323D");
            res["AccentBrush"] = Brush("#C8102E");
            res["AccentHoverBrush"] = Brush("#A50D26");
            res["AccentTextBrush"] = Brush("#F2F2F2");
            res["StatusDangerBrush"] = Brush("#F87171");
            res["StatusInfoBrush"] = Brush("#60A5FA");
            res["StatusWarnBrush"] = Brush("#FBBF24");
            res["StatusOkBrush"] = Brush("#34D399");
        }
        else
        {
            res["BgPrimaryBrush"] = Brush("#F4F5F7");
            res["BgSurfaceBrush"] = Brush("#FFFFFF");
            res["BgCardBrush"] = Brush("#E9ECEF");
            res["BgInputBrush"] = Brush("#FFFFFF");
            res["TextPrimaryBrush"] = Brush("#14161A");
            res["TextSecondaryBrush"] = Brush("#4A505C");
            res["BorderSubtleBrush"] = Brush("#CBD2D9");
            res["AccentBrush"] = Brush("#C8102E");
            res["AccentHoverBrush"] = Brush("#9E0B23");
            res["AccentTextBrush"] = Brush("#FFFFFF");
            res["StatusDangerBrush"] = Brush("#B91C1C");
            res["StatusInfoBrush"] = Brush("#1D4ED8");
            res["StatusWarnBrush"] = Brush("#B45309");
            res["StatusOkBrush"] = Brush("#047857");
        }
    }

    public static void ApplyFontScale(double scale)
    {
        var res = Application.Current.Resources;
        res["FontSizeSmall"] = 12.0 * scale;
        res["FontSizeBody"] = 14.0 * scale;
        res["FontSizeSubheader"] = 16.0 * scale;
        res["FontSizeHeader"] = 20.0 * scale;
    }

    public static void ApplyLanguage(string lang)
    {
        var res = Application.Current.Resources;
        bool en = lang == "en";

        res["S_NavRegistry"] = en ? "Strain Registry" : "Реєстр штамів";
        res["S_NavArchive"] = en ? "Visual Archive" : "Візуальний архів";
        res["S_NavLabs"] = en ? "Labs & Audit" : "Лабораторії та аудит";
        res["S_NavWizard"] = en ? "+ New Protocol (3 steps)" : "+ Новий протокол (3 кроки)";
        res["S_About"] = en ? "About App" : "Про застосунок";
        res["S_Settings"] = en ? "Settings" : "Налаштування";
        res["S_Exit"] = en ? "Exit" : "Вихід";
        res["S_ClearanceBadge"] = en ? "Clearance: L3 Researcher" : "Допуск: L3 Дослідник";
        res["S_SearchHint"] = en ? "Search code or name..." : "Пошук за кодом або назвою...";
        res["S_BtnAddProtocol"] = en ? "+ Add Record (Wizard)" : "+ Новий запис (Майстер)";
        res["S_BtnDelete"] = en ? "Delete Selected" : "Видалити обране";
        res["S_BtnResetFilter"] = en ? "Reset" : "Скинути";
        res["S_BtnAttach"] = en ? "+ Attach SVG / PNG" : "+ Прикріпити SVG / PNG";
        res["S_BtnSaveAsset"] = en ? "Save Version Locally" : "Зберегти версію локально";
    }
}
