using System;
using System.Collections.Generic;
using System.Management;
using DiskShieldV1.Models;

namespace DiskShieldV1.Services;

public class DriveDetectionService
{
    public static List<DriveConfig> GetDrives()
    {
        var drives = new List<DriveConfig>();
        try
        {
            using var searcher = new ManagementObjectSearcher(@"root\cimv2", "SELECT * FROM Win32_DiskDrive");
            
            int physicalDiskCount = 1;
            foreach (ManagementObject disk in searcher.Get())
            {
                string mediaType = disk["MediaType"]?.ToString() ?? "";
                string model = disk["Model"]?.ToString() ?? "";
                string deviceId = disk["DeviceID"]?.ToString() ?? $"PhysicalDrive{physicalDiskCount}";
                
                ulong totalSize = 0;
                if (ulong.TryParse(disk["Size"]?.ToString(), out ulong sizeValue))
                {
                    totalSize = sizeValue;
                }
                
                bool isHdd = mediaType.IndexOf("Fixed hard disk", StringComparison.OrdinalIgnoreCase) >= 0 
                             && model.IndexOf("SSD", StringComparison.OrdinalIgnoreCase) < 0 
                             && model.IndexOf("NVMe", StringComparison.OrdinalIgnoreCase) < 0;

                List<string> partitions = new();
                try
                {
                    foreach (ManagementObject partition in disk.GetRelated("Win32_DiskPartition"))
                    {
                        foreach (ManagementBaseObject logical in partition.GetRelated("Win32_LogicalDisk"))
                        {
                            string letter = logical["DeviceID"]?.ToString() ?? "";
                            if (!string.IsNullOrEmpty(letter))
                            {
                                partitions.Add(letter);
                            }
                        }
                    }
                }
                catch { }

                if (partitions.Count > 0)
                {
                    string joinedParts = string.Join(", ", partitions);
                    drives.Add(new DriveConfig
                    {
                        DriveLetter = $"[Contains {joinedParts}]",
                        DevicePath = deviceId,
                        Type = isHdd ? "Mechanical HDD" : (model.Contains("NVMe") ? "NVMe SSD" : "SSD"),
                        IsHddMechanical = isHdd, 
                        IsMechanicalVerified = true,
                        IdleTimeoutMinutes = 5,
                        BlockWakeEnabled = false,
                        StatusMessage = "Idle",
                        PowerState = "Active",
                        DisplayName = $"Physical Disk {physicalDiskCount}",
                        TotalSpace = $"{(totalSize / (1024 * 1024 * 1024))}GB"
                    });
                }
                physicalDiskCount++;
            }

            // Fallback if no drives found
            if (drives.Count == 0)
            {
                using var fallbackSearcher = new ManagementObjectSearcher(@"root\cimv2", "SELECT * FROM Win32_LogicalDisk WHERE DriveType = 3");
                foreach (ManagementObject queryObj in fallbackSearcher.Get())
                {
                    string letter = queryObj["DeviceID"]?.ToString() ?? "";
                    if (!string.IsNullOrEmpty(letter))
                    {
                        drives.Add(new DriveConfig
                        {
                            DriveLetter = $"[Contains {letter}]",
                            DevicePath = queryObj["ProviderName"]?.ToString() ?? letter,
                            Type = "Unknown (Fallback)",
                            IsHddMechanical = false, 
                            IsMechanicalVerified = false,
                            IdleTimeoutMinutes = 5,
                            BlockWakeEnabled = false,
                            StatusMessage = "Idle",
                            PowerState = "Active",
                            DisplayName = "Unknown Disk",
                            TotalSpace = "Unknown"
                        });
                    }
                }
            }
        }
        catch { }
        return drives;
    }
}
