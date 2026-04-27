using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace DiskShieldV1;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            WriteDebugMessage("Creating MainWindow Window object");
            desktop.MainWindow = new MainWindow();
            WriteDebugMessage("MainWindow Activated successfully");
        }

        base.OnFrameworkInitializationCompleted();
    }

    public static void WriteDebugMessage(string message)
    {
        try
        {
            Console.WriteLine($"[DiskShieldV2 Debug] {message}");
            string appData = System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData);
            string logDir = System.IO.Path.Combine(appData, "DiskShield", "Logs");
            System.IO.Directory.CreateDirectory(logDir);
            
            string file = System.IO.Path.Combine(logDir, "startup.txt");
            System.IO.File.AppendAllText(file, $"[{System.DateTime.Now:O}] {message}\n");
        }
        catch { }
    }

    private void LogCrash(Exception ex, string context)
    {
        try
        {
            string appData = System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData);
            string logDir = System.IO.Path.Combine(appData, "DiskShield");
            System.IO.Directory.CreateDirectory(logDir);
            
            string file = System.IO.Path.Combine(logDir, "CrashLog.txt");
            string errorLine = $"[{System.DateTime.Now:O}] [{context}] CRASH: {ex.GetType().Name}: {ex.Message}\n{ex.StackTrace}\n";
            System.IO.File.AppendAllText(file, errorLine);
        }
        catch { }
    }

    private void CurrentDomain_UnhandledException(object sender, System.UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
        {
            WriteDebugMessage($"[APP DOMAIN ERROR] Type: {ex.GetType().Name}");
            WriteDebugMessage($"[APP DOMAIN ERROR] Message: {ex.Message}");
            WriteDebugMessage($"[APP DOMAIN ERROR] Stack Trace:\n{ex.StackTrace}");
            LogCrash(ex, "AppDomain");
        }
    }
}
