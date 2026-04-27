using System;
using System.Diagnostics;
using Microsoft.Win32;

namespace DiskShieldV1.Services;

public class RegistryPowerManager
{
    private const string PowerActiveSchemePath = @"SYSTEM\CurrentControlSet\Control\Power\User\PowerSchemes";
    private const string SubgroupDisk = "0012ee47-9041-4b5d-9b77-535fba8b1442";
    private const string SettingDiskIdle = "6738e2c4-e8a5-4a42-b16a-e040e769756e";

    public static string GetActivePowerScheme()
    {
        try
        {
            using RegistryKey? key = Registry.LocalMachine.OpenSubKey(PowerActiveSchemePath);
            if (key != null)
            {
                return key.GetValue("ActivePowerScheme")?.ToString() ?? string.Empty;
            }
        }
        catch { }
        return string.Empty;
    }

    public static bool SetGlobalDiskIdleTimeout(int minutes)
    {
        if (minutes < 0 || minutes > 65535)
        {
            minutes = 5; // Fallback to safe value if invalid
        }

        try
        {
            string activeScheme = GetActivePowerScheme();
            if (string.IsNullOrEmpty(activeScheme)) 
            {
                App.WriteDebugMessage("[Registry] Failed to get active power scheme.");
                return false;
            }

            string path = $@"{PowerActiveSchemePath}\{activeScheme}\{SubgroupDisk}\{SettingDiskIdle}";
            using RegistryKey? key = Registry.LocalMachine.OpenSubKey(path, writable: true);
            if (key != null)
            {
                int seconds = minutes * 60;
                key.SetValue("ACSettingIndex", seconds, RegistryValueKind.DWord);
                key.SetValue("DCSettingIndex", seconds, RegistryValueKind.DWord);
                App.WriteDebugMessage($"[Registry] Set Idle Timeout to {seconds} seconds.");
                return true;
            }
            else
            {
                App.WriteDebugMessage($"[Registry] Key not found at {path}");
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            App.WriteDebugMessage($"[Registry] Admin Rights Lost or Missing: {ex.Message}");
            Debug.WriteLine($"Admin Rights Lost or Missing: {ex.Message}");
        }
        catch (Exception ex)
        {
            App.WriteDebugMessage($"[Registry] Error: {ex.Message}");
        }
        return false;
    }

    public static void BlockAutoWake()
    {
        SetGlobalDiskIdleTimeout(65535); // Essentially never spin down therefore no auto-wake
    }
}
