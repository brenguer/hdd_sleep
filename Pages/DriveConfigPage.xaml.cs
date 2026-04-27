using System;                     
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using DiskShieldV1.ViewModels;
using DiskShieldV1.Models;
using DiskShieldV1.Services;

namespace DiskShieldV1.Pages;

public sealed partial class DriveConfigPage : Page
{
    public MainViewModel ViewModel { get; } = MainViewModel.Instance;

    public DriveConfigPage()
    {
        this.InitializeComponent();
    }

    protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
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
            // In full WinUI3, trigger toast
            // Windows.UI.Notifications.ToastNotificationManager.Show(...);
        }
    }
}
