using System.Windows;
using StudentNameWPF.Views;

namespace StudentNameWPF;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        
        // Create and show LoginWindow
        var loginWindow = new LoginWindow();
        loginWindow.Show();
    }
}

