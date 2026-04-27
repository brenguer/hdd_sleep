using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using DiskShieldV1.Models;
using DiskShieldV1.ViewModels;

namespace DiskShieldV1.Pages
{
    public sealed partial class DashboardPage : Page
    {
        private readonly MainViewModel _viewModel;
        
        public DashboardPage()
        {
            this.InitializeComponent();
            _viewModel = MainViewModel.Instance; 
            
            // Initialize Binding layout scope so pure XAML bindings work natively 
            this.DataContext = this;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            // No manual gauge creation here - handled by ItemsControl via Binding
        }

        private async Task WriteDebugLogAsync(string message)
        {
            try
            {
                var logPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), 
                    "DiskShield", "Logs", "startup.txt");
                
                // Create directory if not exists
                var dir = Path.GetDirectoryName(logPath);
                if (!string.IsNullOrEmpty(dir)) 
                {
                    Directory.CreateDirectory(dir);
                }
                
                await File.AppendAllTextAsync(logPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}\n", Encoding.UTF8);
            } 
            catch (Exception) { /* Log silently */ }
        }

        // ViewModel Reference for Property Binding
        public MainViewModel ViewModel => _viewModel;
    }
}
