using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Shell;

// Shared Cream-themed WPF primitives & native DWM hardware-accelerated WindowChrome helpers.
internal static class CreamUi
{
    public static readonly Brush CreamBg = B(0xFAF6EC);
    public static readonly Brush CardBg = B(0xFFFDF7);
    public static readonly Brush ItemBg = B(0xFAF6EC);
    public static readonly Brush HoverBg = B(0xFFF6DF);
    public static readonly Brush ActiveBg = B(0xFFF3CF);
    public static readonly Brush BorderNormal = B(0xE2D6BE);
    public static readonly Brush BorderActive = B(0xEB9F1D);
    public static readonly Brush TextPrimary = B(0x423529);
    public static readonly Brush TextMuted = B(0x857564);
    public static readonly Brush TextAmber = B(0x6C440C);

    private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    private const int DWMWCP_ROUND = 2;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    private static Style cachedSliderStyle;

    public static SolidColorBrush B(uint rgb)
    {
        SolidColorBrush br = new SolidColorBrush(Color.FromRgb((byte)((rgb >> 16) & 255), (byte)((rgb >> 8) & 255), (byte)(rgb & 255)));
        br.Freeze();
        return br;
    }

    public static LinearGradientBrush Grad(uint topRgb, uint botRgb)
    {
        LinearGradientBrush g = new LinearGradientBrush(
            Color.FromRgb((byte)((topRgb >> 16) & 255), (byte)((topRgb >> 8) & 255), (byte)(topRgb & 255)),
            Color.FromRgb((byte)((botRgb >> 16) & 255), (byte)((botRgb >> 8) & 255), (byte)(botRgb & 255)),
            new Point(0, 0), new Point(0, 1));
        g.Freeze();
        return g;
    }

    // Configures a borderless WPF window with native DWM hardware compositing (zero WS_EX_LAYERED drag stutter),
    // native OS drop shadow, and native Windows 11 rounded corners.
    public static void AttachNativeChrome(Window win, double captionHeight, bool resizable)
    {
        win.WindowStyle = WindowStyle.None;
        win.AllowsTransparency = false;
        win.Background = CreamBg;
        win.ResizeMode = resizable ? ResizeMode.CanResize : ResizeMode.NoResize;

        WindowChrome chrome = new WindowChrome
        {
            CaptionHeight = captionHeight,
            CornerRadius = new CornerRadius(0),
            GlassFrameThickness = new Thickness(1),
            ResizeBorderThickness = resizable ? new Thickness(6) : new Thickness(0),
            UseAeroCaptionButtons = false
        };
        WindowChrome.SetWindowChrome(win, chrome);

        win.SourceInitialized += delegate
        {
            try
            {
                IntPtr hwnd = new WindowInteropHelper(win).Handle;
                if (hwnd != IntPtr.Zero)
                {
                    int pref = DWMWCP_ROUND;
                    DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref pref, sizeof(int));
                }
            }
            catch { }
        };
    }

    // Marks an interactive element inside the WindowChrome caption strip so clicks always hit WPF instead of OS drag.
    public static void MakeCaptionInteractive(UIElement element)
    {
        if (element == null) return;
        WindowChrome.SetIsHitTestVisibleInChrome(element, true);
        element.PreviewMouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
        {
            // Keep click routing inside WPF while still allowing the element's own MouseLeftButtonUp/Click to run.
            if (e.ClickCount >= 2) e.Handled = true;
        };
    }

    public static Style GetCreamSliderStyle()
    {
        if (cachedSliderStyle != null) return cachedSliderStyle;
        const string xaml =
            "<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
            "xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Slider'>" +
            "<Setter Property='SnapsToDevicePixels' Value='True'/>" +
            "<Setter Property='OverridesDefaultStyle' Value='True'/>" +
            "<Setter Property='Height' Value='18'/>" +
            "<Setter Property='Template'>" +
            "<Setter.Value>" +
            "<ControlTemplate TargetType='Slider'>" +
            "<Grid VerticalAlignment='Center'>" +
            "<Border Height='5' CornerRadius='2.5' Background='#E5DAC5' BorderBrush='#D8CCB4' BorderThickness='0.6' VerticalAlignment='Center'/>" +
            "<Track x:Name='PART_Track'>" +
            "<Track.DecreaseRepeatButton>" +
            "<RepeatButton Command='Slider.DecreaseLarge' Focusable='False'>" +
            "<RepeatButton.Template>" +
            "<ControlTemplate TargetType='RepeatButton'>" +
            "<Border Height='5' CornerRadius='2.5,0,0,2.5' Background='#F2A322' VerticalAlignment='Center'/>" +
            "</ControlTemplate>" +
            "</RepeatButton.Template>" +
            "</RepeatButton>" +
            "</Track.DecreaseRepeatButton>" +
            "<Track.IncreaseRepeatButton>" +
            "<RepeatButton Command='Slider.IncreaseLarge' Focusable='False'>" +
            "<RepeatButton.Template>" +
            "<ControlTemplate TargetType='RepeatButton'>" +
            "<Border Height='5' Background='Transparent' VerticalAlignment='Center'/>" +
            "</ControlTemplate>" +
            "</RepeatButton.Template>" +
            "</RepeatButton>" +
            "</Track.IncreaseRepeatButton>" +
            "<Track.Thumb>" +
            "<Thumb Width='14' Height='14' Cursor='Hand'>" +
            "<Thumb.Template>" +
            "<ControlTemplate TargetType='Thumb'>" +
            "<Ellipse x:Name='dot' Width='14' Height='14' Fill='#FFFDF8' Stroke='#E59514' StrokeThickness='2'/>" +
            "<ControlTemplate.Triggers>" +
            "<Trigger Property='IsMouseOver' Value='True'><Setter TargetName='dot' Property='Fill' Value='#FFF3CF'/></Trigger>" +
            "<Trigger Property='IsDragging' Value='True'><Setter TargetName='dot' Property='Fill' Value='#FFE39B'/><Setter TargetName='dot' Property='Stroke' Value='#C97C0A'/></Trigger>" +
            "</ControlTemplate.Triggers>" +
            "</ControlTemplate>" +
            "</Thumb.Template>" +
            "</Thumb>" +
            "</Track.Thumb>" +
            "</Track>" +
            "</Grid>" +
            "</ControlTemplate>" +
            "</Setter.Value>" +
            "</Setter>" +
            "</Style>";
        try
        {
            cachedSliderStyle = (Style)XamlReader.Parse(xaml);
        }
        catch
        {
            cachedSliderStyle = null;
        }
        return cachedSliderStyle;
    }

    public static Border WrapCreamTextBox(TextBox tb, double height, double radius)
    {
        tb.Background = Brushes.Transparent;
        tb.BorderThickness = new Thickness(0);
        tb.VerticalContentAlignment = VerticalAlignment.Center;
        tb.Foreground = TextPrimary;

        Border wrap = new Border
        {
            Height = height,
            CornerRadius = new CornerRadius(radius),
            Background = CardBg,
            BorderBrush = BorderNormal,
            BorderThickness = new Thickness(1),
            Padding = new Thickness(7, 0, 7, 0),
            SnapsToDevicePixels = true,
            Child = tb
        };
        tb.GotKeyboardFocus += delegate { wrap.BorderBrush = BorderActive; };
        tb.LostKeyboardFocus += delegate { wrap.BorderBrush = BorderNormal; };
        return wrap;
    }
}

// Custom Cream-themed dropdown control (replaces raw Windows Aero ComboBox with 100% consistent Cream styling).
internal sealed class CreamDropdown : Border
{
    private readonly List<string> items = new List<string>();
    private readonly TextBlock labelText;
    private readonly Path chevron;
    private readonly Popup popup;
    private readonly StackPanel listPanel;
    private readonly List<Border> itemRows = new List<Border>();
    private int selectedIndex = -1;
    private DateTime lastPopupClosedUtc = DateTime.MinValue;

    public event Action SelectionChanged;

    public int SelectedIndex
    {
        get { return selectedIndex; }
        set { SetSelectedIndex(value, false); }
    }

    public bool IsDropDownOpen
    {
        get { return popup.IsOpen; }
        set { popup.IsOpen = value; }
    }

    public CreamDropdown(string[] options)
    {
        Height = 26;
        CornerRadius = new CornerRadius(7);
        Background = CreamUi.CardBg;
        BorderBrush = CreamUi.BorderNormal;
        BorderThickness = new Thickness(1);
        Padding = new Thickness(8, 0, 7, 0);
        Cursor = Cursors.Hand;
        SnapsToDevicePixels = true;

        DockPanel dp = new DockPanel { LastChildFill = true };
        chevron = new Path
        {
            Data = Geometry.Parse("M 0,0 L 3.8,4 L 7.6,0"),
            Stroke = CreamUi.TextMuted,
            StrokeThickness = 1.5,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            StrokeLineJoin = PenLineJoin.Round,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(4, 1, 0, 0)
        };
        DockPanel.SetDock(chevron, Dock.Right);
        dp.Children.Add(chevron);

        labelText = new TextBlock
        {
            FontSize = 11.2,
            FontWeight = FontWeights.SemiBold,
            Foreground = CreamUi.TextPrimary,
            VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis
        };
        dp.Children.Add(labelText);
        Child = dp;

        listPanel = new StackPanel();
        ScrollViewer sv = new ScrollViewer
        {
            MaxHeight = 230,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Content = listPanel
        };
        Border popFrame = new Border
        {
            Background = CreamUi.CardBg,
            BorderBrush = CreamUi.B(0xD8CBB4),
            BorderThickness = new Thickness(1.2),
            CornerRadius = new CornerRadius(9),
            Padding = new Thickness(3),
            Margin = new Thickness(0, 3, 0, 2),
            SnapsToDevicePixels = true,
            Child = sv
        };
        popup = new Popup
        {
            PlacementTarget = this,
            Placement = PlacementMode.Bottom,
            StaysOpen = false,
            AllowsTransparency = true,
            Child = popFrame
        };
        popup.Opened += delegate
        {
            popFrame.MinWidth = Math.Max(ActualWidth, 108);
            BorderBrush = CreamUi.BorderActive;
            RefreshRowStyles();
        };
        popup.Closed += delegate
        {
            lastPopupClosedUtc = DateTime.UtcNow;
            BorderBrush = IsMouseOver ? CreamUi.B(0xD8B46C) : CreamUi.BorderNormal;
        };

        MouseEnter += delegate
        {
            if (!popup.IsOpen)
            {
                Background = CreamUi.HoverBg;
                BorderBrush = CreamUi.B(0xD8B46C);
            }
        };
        MouseLeave += delegate
        {
            Background = CreamUi.CardBg;
            if (!popup.IsOpen) BorderBrush = CreamUi.BorderNormal;
        };
        MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
        };
        MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (popup.IsOpen)
            {
                popup.IsOpen = false;
                return;
            }
            // If clicking this trigger just auto-dismissed the StaysOpen=false popup on MouseDown, keep it closed.
            if ((DateTime.UtcNow - lastPopupClosedUtc).TotalMilliseconds < 180.0) return;
            popup.IsOpen = true;
        };

        if (options != null)
        {
            for (int i = 0; i < options.Length; ++i) AddItem(options[i]);
        }
    }

    private void AddItem(string text)
    {
        int idx = items.Count;
        items.Add(text);
        TextBlock tb = new TextBlock
        {
            Text = text,
            FontSize = 11.2,
            Foreground = CreamUi.TextPrimary,
            VerticalAlignment = VerticalAlignment.Center
        };
        Border row = new Border
        {
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(8, 5, 8, 5),
            Margin = new Thickness(0, 1, 0, 1),
            Background = Brushes.Transparent,
            Cursor = Cursors.Hand,
            Child = tb
        };
        row.MouseEnter += delegate
        {
            if (idx != selectedIndex) row.Background = CreamUi.HoverBg;
        };
        row.MouseLeave += delegate
        {
            row.Background = idx == selectedIndex ? CreamUi.ActiveBg : Brushes.Transparent;
        };
        row.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
        };
        row.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
            popup.IsOpen = false;
            SetSelectedIndex(idx, true);
        };
        itemRows.Add(row);
        listPanel.Children.Add(row);
    }

    private void SetSelectedIndex(int idx, bool fireEvent)
    {
        if (idx < 0 || idx >= items.Count) return;
        bool changed = selectedIndex != idx;
        selectedIndex = idx;
        labelText.Text = items[idx];
        RefreshRowStyles();
        if (fireEvent && changed && SelectionChanged != null) SelectionChanged();
    }

    private void RefreshRowStyles()
    {
        for (int i = 0; i < itemRows.Count; ++i)
        {
            bool on = i == selectedIndex;
            itemRows[i].Background = on ? CreamUi.ActiveBg : Brushes.Transparent;
            TextBlock tb = (TextBlock)itemRows[i].Child;
            tb.FontWeight = on ? FontWeights.Bold : FontWeights.Normal;
            tb.Foreground = on ? CreamUi.TextAmber : CreamUi.TextPrimary;
        }
    }
}

// Custom Cream-themed rounded checkbox matching SettingsWindow's warm amber palette.
internal sealed class CreamCheckBox : StackPanel
{
    private readonly Border box;
    private readonly Path mark;
    private bool isChecked;

    public event Action Changed;

    public bool IsChecked
    {
        get { return isChecked; }
        set
        {
            isChecked = value;
            UpdateVisual();
        }
    }

    public CreamCheckBox(string label)
    {
        Orientation = Orientation.Horizontal;
        VerticalAlignment = VerticalAlignment.Center;
        Cursor = Cursors.Hand;
        Background = Brushes.Transparent;

        mark = new Path
        {
            Data = Geometry.Parse("M 2.8,7.2 L 5.8,10.2 L 11.4,4.2"),
            Stroke = Brushes.White,
            StrokeThickness = 1.9,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            StrokeLineJoin = PenLineJoin.Round,
            Visibility = Visibility.Collapsed
        };
        box = new Border
        {
            Width = 15,
            Height = 15,
            CornerRadius = new CornerRadius(4.5),
            BorderThickness = new Thickness(1.2),
            Margin = new Thickness(0, 0, 5, 0),
            VerticalAlignment = VerticalAlignment.Center,
            SnapsToDevicePixels = true,
            Child = mark
        };
        Children.Add(box);
        Children.Add(new TextBlock
        {
            Text = label,
            FontSize = 11.2,
            FontWeight = FontWeights.SemiBold,
            Foreground = CreamUi.TextPrimary,
            VerticalAlignment = VerticalAlignment.Center
        });

        MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
            isChecked = !isChecked;
            UpdateVisual();
            if (Changed != null) Changed();
        };
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (isChecked)
        {
            box.Background = CreamUi.Grad(0xFFCA52, 0xEC9813);
            box.BorderBrush = CreamUi.B(0xD8870D);
            mark.Visibility = Visibility.Visible;
        }
        else
        {
            box.Background = CreamUi.CardBg;
            box.BorderBrush = CreamUi.B(0xD3C6AE);
            mark.Visibility = Visibility.Collapsed;
        }
    }
}
