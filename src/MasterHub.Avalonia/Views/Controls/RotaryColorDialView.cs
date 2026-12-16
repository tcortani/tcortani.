using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace MasterHub.Avalonia.Views.Controls;

/// <summary>A compact rotary control for one 8-bit RGB channel. Drag around the upper arc to change 0–255.</summary>
public sealed class RotaryColorDialView : UserControl
{
    public static readonly StyledProperty<int> ValueProperty =
        AvaloniaProperty.Register<RotaryColorDialView, int>(nameof(Value), 128);
    public static readonly StyledProperty<string> ChannelLabelProperty =
        AvaloniaProperty.Register<RotaryColorDialView, string>(nameof(ChannelLabel), "R");
    public static readonly StyledProperty<string> AccentColorProperty =
        AvaloniaProperty.Register<RotaryColorDialView, string>(nameof(AccentColor), "#E34B4B");

    private readonly Border _face;
    private readonly Border _needle;
    private readonly TextBlock _valueText;
    private readonly TextBlock _label;
    private bool _isDragging;

    public int Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, Math.Clamp(value, 0, 255)); }
    public string ChannelLabel { get => GetValue(ChannelLabelProperty); set => SetValue(ChannelLabelProperty, value); }
    public string AccentColor { get => GetValue(AccentColorProperty); set => SetValue(AccentColorProperty, value); }

    public RotaryColorDialView()
    {
        _label = new TextBlock
        {
            FontSize = 11,
            FontWeight = FontWeight.SemiBold,
            HorizontalAlignment = HorizontalAlignment.Center,
            Foreground = Brush.Parse("#AAB5C8")
        };

        var ring = new Ellipse
        {
            Width = 66,
            Height = 66,
            Stroke = Brush.Parse("#526078"),
            StrokeThickness = 3,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        _needle = new Border
        {
            Width = 4,
            Height = 23,
            CornerRadius = new CornerRadius(2),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top,
            RenderTransformOrigin = new RelativePoint(0.5, 1, RelativeUnit.Relative)
        };

        _valueText = new TextBlock
        {
            FontSize = 15,
            FontWeight = FontWeight.Bold,
            Foreground = Brush.Parse("#FFFFFF"),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        var faceGrid = new Grid();
        faceGrid.Children.Add(ring);
        faceGrid.Children.Add(_needle);
        faceGrid.Children.Add(_valueText);

        _face = new Border
        {
            Width = 82,
            Height = 82,
            CornerRadius = new CornerRadius(41),
            Background = Brush.Parse("#202A3A"),
            BorderBrush = Brush.Parse("#3B4960"),
            BorderThickness = new Thickness(1),
            Child = faceGrid
        };

        var panel = new StackPanel
        {
            Spacing = 5,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        panel.Children.Add(_label);
        panel.Children.Add(_face);
        Content = panel;

        _face.PointerPressed += OnPointerPressed;
        _face.PointerMoved += OnPointerMoved;
        _face.PointerReleased += OnPointerReleased;
        UpdateVisuals();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValueProperty ||
            change.Property == ChannelLabelProperty ||
            change.Property == AccentColorProperty)
            UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        if (_valueText == null) return;
        _valueText.Text = Value.ToString();
        _label.Text = ChannelLabel;
        _needle.Background = Brush.Parse(AccentColor);
        _needle.RenderTransform = new RotateTransform(-135 + (270.0 * Value / 255.0));
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        _isDragging = true;
        e.Pointer.Capture(_face);
        SetValueFromPointer(e.GetPosition(_face));
        e.Handled = true;
    }

    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!_isDragging) return;
        SetValueFromPointer(e.GetPosition(_face));
        e.Handled = true;
    }

    private void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _isDragging = false;
        e.Pointer.Capture(null);
        e.Handled = true;
    }

    private void SetValueFromPointer(Point point)
    {
        double dx = point.X - (_face.Width / 2);
        double dy = point.Y - (_face.Height / 2);
        double angle = Math.Atan2(dy, dx) * 180.0 / Math.PI;
        double progress = (angle - 135 + 360) % 360;
        progress = Math.Clamp(progress, 0, 270);
        Value = (int)Math.Round(progress / 270.0 * 255.0);
    }
}
