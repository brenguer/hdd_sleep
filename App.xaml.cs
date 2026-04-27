using System;
using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace DiskShieldV1;

/// <summary>
/// Provides application-specific behavior to supplement the default Application class.
/// </summary>
public partial class App : Application
{
    private Window? _window;
    
    /// <summary>
    /// Initializes the singleton application object.  This is the first line of authored code
    /// executed, and as such is the logical equivalent of main() or WinMain().
    /// </summary>
    public App()
    {
        InitializeComponent();
        
        // Ensure exception tracking
        this.UnhandledException += App_UnhandledException;
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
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

            // Attempt Toast Notification via internal mechanisms if allowed, or simple trace.
            // Using placeholder or comment if Windows.UI.Notifications.ToastNotificationManager is needed.
        }
        catch { }
    }

    private void App_UnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        WriteDebugMessage($"[CRITICAL UI ERROR] Type: {e.Exception.GetType().Name}");
        WriteDebugMessage($"[CRITICAL UI ERROR] Message: {e.Exception.Message}");
        WriteDebugMessage($"[CRITICAL UI ERROR] Stack Trace:\n{e.Exception.StackTrace}");
        
        LogCrash(e.Exception, "UIThread");
        e.Handled = true; // Attempt to keep alive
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

    /// <summary>
    /// Invoked when the application is launched.
    /// </summary>
    /// <param name="args">Details about the launch request and process.</param>
    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        WriteDebugMessage("App Launched (Initialization Phase)");
        try 
        {
            WriteDebugMessage("Creating MainWindow Window object");
            _window = new MainWindow();
            _window.Activate();
            WriteDebugMessage("MainWindow Activated successfully");
        } 
        catch (Exception ex) 
        {
            WriteDebugMessage($"[FATAL CRASH ON LAUNCH] Exception: {ex.GetType().Name}");
            WriteDebugMessage($"[FATAL CRASH ON LAUNCH] Message: {ex.Message}");
            WriteDebugMessage($"[FATAL CRASH ON LAUNCH] Stack Trace:\n{ex.StackTrace}");
        }
    }
}
