using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DiskShieldV1.Models;

namespace DiskShieldV1.Services;

public class LogManager
{
    private readonly string _logDirectory;
    private readonly string _archiveDirectory;
    private readonly string _currentLogFile;
    private const long MaxLogSizeBytes = 10 * 1024 * 1024; // 10MB

    public LogManager()
    {
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        _logDirectory = Path.Combine(localAppData, "DiskShield", "Logs");
        _archiveDirectory = Path.Combine(_logDirectory, "Archive");
        _currentLogFile = Path.Combine(_logDirectory, "DiskShield_v1.log");

        Directory.CreateDirectory(_logDirectory);
        Directory.CreateDirectory(_archiveDirectory);
    }

    public async Task WriteLogAsync(LogEntry entry)
    {
        await Task.Run(async () =>
        {
            try
            {
                RotateLogIfNeeded();
                
                if (string.IsNullOrWhiteSpace(entry.ProcessName))
                {
                    entry.ProcessName = "[System Event]";
                }

                using StreamWriter sw = new(_currentLogFile, append: true);
                await sw.WriteLineAsync(entry.ToString());
            }
            catch
            {
                // Logging should never crash the app
            }
        });
    }

    public void RotateLogIfNeeded()
    {
        try
        {
            if (File.Exists(_currentLogFile))
            {
                var info = new FileInfo(_currentLogFile);
                if (info.Length >= MaxLogSizeBytes)
                {
                    string newFileName = $"DiskShield_v1_{DateTime.Now:yyyyMMdd_HHmmss}.log";
                    string newPath = Path.Combine(_archiveDirectory, newFileName);
                    File.Move(_currentLogFile, newPath);
                }
            }
        }
        catch { }
    }

    public void CleanupOldLogs()
    {
        try
        {
            var now = DateTime.Now;
            
            // Move logs older than 7 days to Archive (if not already there)
            var logsToArchive = Directory.GetFiles(_logDirectory, "*.log", SearchOption.TopDirectoryOnly)
                .Where(f => f != _currentLogFile && (now - File.GetLastWriteTime(f)).TotalDays > 7);

            foreach (var log in logsToArchive)
            {
                string dest = Path.Combine(_archiveDirectory, Path.GetFileName(log));
                File.Move(log, dest, true);
            }

            // Delete logs older than 30 days
            var logsToDelete = Directory.GetFiles(_archiveDirectory, "*.log", SearchOption.TopDirectoryOnly)
                .Where(f => (now - File.GetLastWriteTime(f)).TotalDays > 30);

            foreach (var log in logsToDelete)
            {
                File.Delete(log);
            }
        }
        catch { }
    }
}
