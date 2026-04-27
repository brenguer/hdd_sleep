using Avalonia.Controls;
using Avalonia.Interactivity;
using DiskShieldV1.ViewModels;
using System.Collections.ObjectModel;
using DiskShieldV1.Models;

namespace DiskShieldV1.Pages;

public partial class LogsPage : UserControl
{
    private MainViewModel _viewModel = MainViewModel.Instance;
    public ObservableCollection<LogEntry> DisplayLogs { get; set; } = new();

    public LogsPage()
    {
        InitializeComponent();
        this.DataContext = this;
    }

    private void ToggleFilter_Changed(object sender, RoutedEventArgs e)
    {
    }

    private void ComboFilter_Changed(object sender, SelectionChangedEventArgs e)
    {
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
    }
}
