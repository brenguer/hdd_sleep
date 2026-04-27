using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using DiskShieldV1.ViewModels;
using System.Collections.ObjectModel;
using DiskShieldV1.Models;

namespace DiskShieldV1.Pages;

public sealed partial class LogsPage : Page
{
    public MainViewModel ViewModel { get; } = MainViewModel.Instance;
    public ObservableCollection<LogEntry> DisplayLogs { get; set; } = new();

    public LogsPage()
    {
        this.InitializeComponent();
        LogListView.ItemsSource = DisplayLogs;
    }

//    private void ToggleFilter_Changed(object sender, RoutedEventArgs e)
    private void ComboFilter_Changed(object sender, Microsoft.UI.Xaml.Controls.SelectionChangedEventArgs args) 
    {
        // Filtra DisplayLogs baseado na seleção do ComboBox
    }

    private void ToggleFilter_Changed(object sender, RoutedEventArgs e)
    {
        // Filtra DisplayLogs baseado no estado dos ToggleButtons
    }

    private void SearchBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        // Filtra DisplayLogs baseado em sender.Text
    }
}
