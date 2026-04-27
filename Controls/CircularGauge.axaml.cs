using Avalonia;
using Avalonia.Controls;
using System;

namespace DiskShieldV1.Controls;

public partial class CircularGauge : UserControl, IDisposable
{
    public CircularGauge()
    {
        InitializeComponent();
    }

    public void Dispose() { }

    public static readonly StyledProperty<string> DisplayNameProperty =
        AvaloniaProperty.Register<CircularGauge, string>(nameof(DisplayName), "Unknown Drive");

    public string DisplayName
    {
        get => GetValue(DisplayNameProperty);
        set => SetValue(DisplayNameProperty, value);
    }

    public static readonly StyledProperty<int> IdleTimeoutMinutesProperty =
        AvaloniaProperty.Register<CircularGauge, int>(nameof(IdleTimeoutMinutes), 5);

    public int IdleTimeoutMinutes
    {
        get => GetValue(IdleTimeoutMinutesProperty);
        set => SetValue(IdleTimeoutMinutesProperty, value);
    }

    public static readonly StyledProperty<string> SubtextProperty =
        AvaloniaProperty.Register<CircularGauge, string>(nameof(Subtext), "");

    public string Subtext
    {
        get => GetValue(SubtextProperty);
        set => SetValue(SubtextProperty, value);
    }

    public static readonly StyledProperty<string> StatusMessageProperty =
        AvaloniaProperty.Register<CircularGauge, string>(nameof(StatusMessage), "Status Unknown");

    public string StatusMessage
    {
        get => GetValue(StatusMessageProperty);
        set => SetValue(StatusMessageProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IdleTimeoutMinutesProperty)
        {
            UpdateTimeText();
        }
    }

    private void UpdateTimeText()
    {
        var minutes = IdleTimeoutMinutes % 60;
        var hours = IdleTimeoutMinutes / 60;
        if (TimeText != null) 
        {
            TimeText.Text = $"{hours}h:{minutes:D2} min";
        }
    }

    protected override void OnLoaded(Avalonia.Interactivity.RoutedEventArgs e)
    {
        base.OnLoaded(e);
        UpdateTimeText();
    }
}
