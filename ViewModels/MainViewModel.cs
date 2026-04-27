using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using DiskShieldV1.Models;
using DiskShieldV1.Services;
using System;
using Avalonia.Threading;
using System.ComponentModel;

namespace DiskShieldV1.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private static MainViewModel? _instance;
    public static MainViewModel Instance => _instance ??= new MainViewModel();

    [ObservableProperty]
    private AppState _appState = new();

    public ObservableCollection<DriveConfig> Drives { get; } = new();
    public ObservableCollection<DriveConfig> MechanicalDrives { get; } = new();

    private readonly WakeMonitorService _wakeMonitor = new();
    public readonly LogManager AppLogManager = new();
    private readonly Dispatcher _dispatcher;

    private MainViewModel()
    {
        _dispatcher = Dispatcher.UIThread;
        App.WriteDebugMessage("MainViewModel Initialization Started.");
        
        LoadDrives();
        
        try
        {
            _wakeMonitor.OnWakeAttemptDetected += HandleWakeAttempt;
            _wakeMonitor.StartMonitoring();
            AppState.MonitoringActive = true;
            App.WriteDebugMessage("WakeMonitorService started successfully.");
        }
        catch (Exception ex)
        {
            App.WriteDebugMessage($"WakeMonitorService initialization failed: {ex.Message}");
            AppState.MonitoringActive = false;
        }
        
        AppState.PropertyChanged += AppState_PropertyChanged;
        App.WriteDebugMessage("MainViewModel Initialization Finished.");
    }

    private void AppState_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppState.GlobalSleepEnabled))
        {
            if (AppState.GlobalSleepEnabled)
            {
                foreach (var d in MechanicalDrives)
                {
                    RegistryPowerManager.SetGlobalDiskIdleTimeout(d.IdleTimeoutMinutes);
                }
            }
            else
            {
                RegistryPowerManager.SetGlobalDiskIdleTimeout(0); // Assuming 0 disables it depending on OS
            }
        }
    }

    public void LoadDrives()
    {
        App.WriteDebugMessage("LoadDrives execution started.");
        Drives.Clear();
        MechanicalDrives.Clear();
        try
        {
            var detected = DriveDetectionService.GetDrives();
            foreach (var d in detected) 
            {
                Drives.Add(d);
                if (d.IsHddMechanical)
                {
                    MechanicalDrives.Add(d);
                }
            }
            App.WriteDebugMessage($"Loaded {Drives.Count} total drives, {MechanicalDrives.Count} mechanical.");
        }
        catch (Exception ex)
        {
            App.WriteDebugMessage($"LoadDrives execution failed: {ex.Message}");
        }
    }

    private async void HandleWakeAttempt(string driveId)
    {
        var targetDrive = System.Linq.Enumerable.FirstOrDefault(Drives, d => d.DevicePath == driveId);
        string driveInfo = targetDrive != null 
                           ? $"{driveId} [{targetDrive.Type} | {targetDrive.TotalSpace}]" 
                           : driveId;

        await AppLogManager.WriteLogAsync(new LogEntry 
        { 
            Timestamp = DateTime.Now, 
            Status = LogStatus.Warning, 
            Action = ActionType.Wake, 
            TargetDrive = driveInfo 
        });

        if (AppState.GlobalSleepEnabled)
        {
            bool consent = await NotificationSystem.RequestWakeConsentAsync(driveId, AppState);
            if (!consent)
            {
                // Action blocked by user
                await AppLogManager.WriteLogAsync(new LogEntry 
                { 
                    Timestamp = DateTime.Now, 
                    Status = LogStatus.Blocked, 
                    Action = ActionType.Wake, 
                    TargetDrive = driveInfo 
                });
            }
            else
            {
                await AppLogManager.WriteLogAsync(new LogEntry 
                { 
                    Timestamp = DateTime.Now, 
                    Status = LogStatus.Allowed, 
                    Action = ActionType.Wake, 
                    TargetDrive = driveInfo 
                });
            }
        }
    }
}
