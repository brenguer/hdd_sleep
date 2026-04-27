using System;
using System.Management;
using System.Threading.Tasks;

namespace DiskShieldV1.Services;

public class WakeMonitorService
{
    private ManagementEventWatcher? _volumeWatcher;
    private ManagementEventWatcher? _powerWatcher;

    public event Action<string>? OnDriveInserted;
    public event Action<string>? OnDriveRemoved;
    public event Action<string>? OnWakeAttemptDetected;

    public void StartMonitoring()
    {
        Task.Run(() =>
        {
            try
            {
                // Watch for Plug & Play volume arrival/removal
                WqlEventQuery volumeQuery = new WqlEventQuery("SELECT * FROM Win32_VolumeChangeEvent WHERE EventType = 2 OR EventType = 3");
                _volumeWatcher = new ManagementEventWatcher(volumeQuery);
                _volumeWatcher.EventArrived += VolumeWatcher_EventArrived;
                _volumeWatcher.Start();

                // Watch for Power State Changes on Disk Drives
                // Polling every 10 seconds for testing/implementation
                WqlEventQuery powerQuery = new WqlEventQuery("SELECT * FROM __InstanceModificationEvent WITHIN 10 WHERE TargetInstance ISA 'Win32_DiskDrive'");
                _powerWatcher = new ManagementEventWatcher(powerQuery);
                _powerWatcher.EventArrived += PowerWatcher_EventArrived;
                _powerWatcher.Start();
            }
            catch { }
        });
    }

    private void VolumeWatcher_EventArrived(object sender, EventArrivedEventArgs e)
    {
        try
        {
            int eventType = Convert.ToInt32(e.NewEvent.Properties["EventType"].Value);
            string? driveName = e.NewEvent.Properties["DriveName"].Value?.ToString();

            if (eventType == 2 && driveName != null) // Device Arrival
            {
                OnDriveInserted?.Invoke(driveName);
            }
            else if (eventType == 3 && driveName != null) // Device Removal
            {
                OnDriveRemoved?.Invoke(driveName);
            }
        }
        catch { }
    }

    private void PowerWatcher_EventArrived(object sender, EventArrivedEventArgs e)
    {
        try
        {
            ManagementBaseObject targetInstance = (ManagementBaseObject)e.NewEvent["TargetInstance"];
            ManagementBaseObject previousInstance = (ManagementBaseObject)e.NewEvent["PreviousInstance"];

            // A typical check: Availability might change from 3 (Running) to 8 (Off Line) or similar. 
            // Or Status changes. WMI depends on the driver. Let's trigger a wake if anything changes indicating it's back online.
            // As a proxy for Wake Attempt Detected, we trigger on any state modification that indicates a spin up.
            
            // Extract a possible drive name mapping if we can, or just pass generic ID
            string deviceId = targetInstance["DeviceID"]?.ToString() ?? "Unknown";

            // Since it's hard to get the exact DriveLetter directly from Win32_DiskDrive synchronously without blocking,
            // we will pass the DeviceID or "System" for now, which the UI/Notification system can handle.
            OnWakeAttemptDetected?.Invoke(deviceId);
        }
        catch { }
    }

    public void SimulateWakeAttempt(string driveName)
    {
        OnWakeAttemptDetected?.Invoke(driveName);
    }

    public void StopMonitoring()
    {
        _volumeWatcher?.Stop();
        _volumeWatcher?.Dispose();
        
        _powerWatcher?.Stop();
        _powerWatcher?.Dispose();
    }
}
