using Avalonia.Controls;
using Avalonia.Interactivity;
using DiskShieldV1.ViewModels;
using DiskShieldV1.Models;
using DiskShieldV1.Services;
using System;

namespace DiskShieldV1.Pages;

public partial class DriveConfigPage : UserControl
{
    private readonly MainViewModel _viewModel;
    
    public DriveConfigPage()
    {
        InitializeComponent();
        _viewModel = MainViewModel.Instance;
        this.DataContext = this;
    }

    public MainViewModel ViewModel => _viewModel;

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        try
        {
            if (ViewModel.MechanicalDrives != null)
            {
                foreach (var drive in ViewModel.MechanicalDrives)
                {
                    App.WriteDebugMessage($"DriveConfig: Rendering validation for {drive.DriveLetter ?? "Unknown"}"); 
                }
            }
        } 
        catch (Exception ex) 
        {
            App.WriteDebugMessage($"DRIVE CONFIG INIT CRASHED! Type: {ex.GetType().Name}\nMessage: {ex.Message}\nStack Trace:\n{ex.StackTrace}");
        }
    }

    private void ApplyChanges_Click(object sender, RoutedEventArgs e)
    {
        if (DriveList.SelectedItem is DriveConfig selectedDrive)
        {
            if (selectedDrive.BlockWakeEnabled)
            {
                RegistryPowerManager.BlockAutoWake();
                ViewModel.AppState.GlobalSleepEnabled = true;
            }
            else
            {
                RegistryPowerManager.SetGlobalDiskIdleTimeout(selectedDrive.IdleTimeoutMinutes);
            }
        }
    }

    private void IncrementTimeout_Click(object sender, RoutedEventArgs e)
    {
        if (DriveList.SelectedItem is DriveConfig selectedDrive)
        {
            if (selectedDrive.IdleTimeoutMinutes < 65535)
            {
                selectedDrive.IdleTimeoutMinutes++;
            }
        }
    }

    private void DecrementTimeout_Click(object sender, RoutedEventArgs e)
    {
        if (DriveList.SelectedItem is DriveConfig selectedDrive)
        {
            if (selectedDrive.IdleTimeoutMinutes > 1)
            {
                selectedDrive.IdleTimeoutMinutes--;
            }
        }
    }

    private void ForceSpinDown_Click(object sender, RoutedEventArgs e)
    {
        if (DriveList.SelectedItem is DriveConfig selectedDrive)
        {
            RegistryPowerManager.SetGlobalDiskIdleTimeout(0); // 0 = immediate spin down
        }
    }
}
