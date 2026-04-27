using Avalonia.Controls;
using Avalonia.Interactivity;
using DiskShieldV1.Pages;

namespace DiskShieldV1;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        
        if (MenuListBox.Items.Count > 0)
        {
            MenuListBox.SelectedIndex = 0;
        }
    }

    private void MenuButton_Click(object sender, RoutedEventArgs e)
    {
        NavView.IsPaneOpen = !NavView.IsPaneOpen;
    }

    private void MenuListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (MenuListBox.SelectedItem is ListBoxItem item && item.Tag is string tag)
        {
            switch (tag)
            {
                case "dashboard":
                    NavFrame.Content = new DashboardPage();
                    break;
                case "driveconfig":
                    NavFrame.Content = new DriveConfigPage();
                    break;
                case "logs":
                    NavFrame.Content = new LogsPage();
                    break;
                case "settings":
                    NavFrame.Content = new SettingsPage();
                    break;
            }
        }
    }

    public void ShowWakeAlert(string driveLetter, string processName)
    {
        // Primitive dialog equivalent
        var dialog = new Window
        {
            Title = "Power Management Alert",
            Width = 400,
            Height = 200,
            Content = new TextBlock { Text = $"Disk Wake requested for {driveLetter} by {processName}. Review permissions before proceeding.", TextWrapping = Avalonia.Media.TextWrapping.Wrap, Margin = new Avalonia.Thickness(20) },
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        dialog.ShowDialog(this);
    }
}
