using System.Windows.Controls;

namespace NetworkMonitor.UI.Views;

public partial class SettingsView : UserControl
{
    public SettingsView()
    {
        InitializeComponent();
    }

    private void SmtpPasswordBox_OnPasswordChanged(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is ViewModels.SettingsViewModel vm && sender is PasswordBox passwordBox)
            vm.SmtpPassword = passwordBox.Password;
    }
}
