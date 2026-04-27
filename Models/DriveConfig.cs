using CommunityToolkit.Mvvm.ComponentModel;

namespace DiskShieldV1.Models;

public partial class DriveConfig : ObservableObject
{
    [ObservableProperty]
    private string _driveLetter = string.Empty;

    [ObservableProperty]
    private string _devicePath = string.Empty;

    [ObservableProperty]
    private string _type = "Unknown"; // e.g., "Mechanical", "SSD"

    [ObservableProperty]
    private bool _isHddMechanical;

    [ObservableProperty]
    private int _idleTimeoutMinutes = 5;

    [ObservableProperty]
    private bool _blockWakeEnabled;

    [ObservableProperty]
    private string _statusMessage = "Idle";

    [ObservableProperty]
    private string _powerState = "Active";

    [ObservableProperty]
    private int _currentIdleTimeoutMinutes;

    [ObservableProperty]
    private bool _isMechanicalVerified;

    [ObservableProperty]
    private string _displayName = string.Empty;

    [ObservableProperty]
    private string _totalSpace = string.Empty;
}
