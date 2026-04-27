using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DiskShieldV1.Controls;

public partial class CircularGauge : UserControl, IDisposable
{
    public CircularGauge()
    {
        this.InitializeComponent();
    }

    public void Dispose() { }

    public static readonly DependencyProperty DisplayNameProperty =
        DependencyProperty.Register("DisplayName", typeof(string), typeof(CircularGauge), new PropertyMetadata("Unknown Drive"));

    public string DisplayName
    {
        get => (string)GetValue(DisplayNameProperty);
        set => SetValue(DisplayNameProperty, value);
    }

    public static readonly DependencyProperty IdleTimeoutMinutesProperty =
        DependencyProperty.Register("IdleTimeoutMinutes", typeof(int), typeof(CircularGauge), new PropertyMetadata(5, OnTimeoutChanged));

    public int IdleTimeoutMinutes
    {
        get => (int)GetValue(IdleTimeoutMinutesProperty);
        set => SetValue(IdleTimeoutMinutesProperty, value);
    }

    public static readonly DependencyProperty SubtextProperty =
        DependencyProperty.Register("Subtext", typeof(string), typeof(CircularGauge), new PropertyMetadata(""));

    public string Subtext
    {
        get => (string)GetValue(SubtextProperty);
        set => SetValue(SubtextProperty, value);
    }

    public static readonly DependencyProperty StatusMessageProperty =
        DependencyProperty.Register("StatusMessage", typeof(string), typeof(CircularGauge), new PropertyMetadata("Status Unknown"));

    public string StatusMessage
    {
        get => (string)GetValue(StatusMessageProperty);
        set => SetValue(StatusMessageProperty, value);
    }

    private static void OnTimeoutChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is CircularGauge gauge)
        {
            gauge.UpdateTimeText();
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

    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateTimeText();
    }
}
