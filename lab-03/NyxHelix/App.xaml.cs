using System.Windows;
using NyxHelix.Services;

namespace NyxHelix;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        StateService.Load();
        ThemeAndLangManager.ApplyAll();
        new SplashWindow().Show();
    }
}
