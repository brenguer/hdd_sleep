using CommunityToolkit.Mvvm.ComponentModel;

namespace DiskShieldV1.Models;

public enum NotificationMode { Toast, Modal }

public partial class AppState : ObservableObject
{
    [ObservableProperty]
    private bool _globalSleepEnabled;

    [ObservableProperty]
    private int _toastDelaySeconds = 15;

    [ObservableProperty]
    private NotificationMode _currentNotificationMode = NotificationMode.Toast;

    [ObservableProperty]
    private string _lastError = string.Empty;

    [ObservableProperty]
    private bool _monitoringActive;
}
