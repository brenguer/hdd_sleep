using System;

namespace DiskShieldV1.Models;

public enum LogStatus { Allowed = 1, Blocked = -1, Unknown = 0, Warning = 2 }
public enum ActionType { Read = 1, Write = 2, Mount = 3, Wake = 4 }

public class LogEntry
{
    public DateTime Timestamp { get; set; }
    public LogStatus Status { get; set; }
    public string ProcessName { get; set; } = string.Empty;
    public ActionType Action { get; set; }
    public string TargetPath { get; set; } = string.Empty;
    public string TargetDrive { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"[{Timestamp:O}] [{Status}] [{ProcessName}] -> [{Action}] : [{TargetPath}]";
    }
}
