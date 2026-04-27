using Avalonia.Controls;
using DiskShieldV1.ViewModels;

namespace DiskShieldV1.Pages;

public partial class DashboardPage : UserControl
{
    private readonly MainViewModel _viewModel;
    
    public DashboardPage()
    {
        InitializeComponent();
        _viewModel = MainViewModel.Instance; 
        this.DataContext = this;
    }

    public MainViewModel ViewModel => _viewModel;
}
