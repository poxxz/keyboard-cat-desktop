using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;

internal enum BubbleBadgeKind
{
    Spark, Coffee, Meal, Water, Stretch, Palette, Blueprint, Code,
    Office, Update, Hotfix, HolidayRest, HolidayWork, HolidayGreet
}

// Non-activating Cream-styled floating speech bubble anchored cleanly above the cat's head.
// Never steals keyboard focus (WS_EX_NOACTIVATE + MA_NOACTIVATE), pauses auto-dismiss while hovered,
// supports crisp two-line title+subtitle typography, centered Chinese badge pills, and an in-place
// smooth amber download progress bar for one-click updates.
internal sealed class SpeechBubbleWindow : Window
{
    private static readonly FontFamily UiFont = new FontFamily("Microsoft YaHei UI, Segoe UI");
    private static readonly Brush CardBg = BrushOf(0xFFFDF7);
    private static readonly Brush CardBorder = BrushOf(0xE2D6BE);
    private static readonly Brush TextPrimary = BrushOf(0x423529);
    private static readonly Brush TextMuted = BrushOf(0x756452);
    private static readonly Brush SecondaryBg = BrushOf(0xF5EFE2);
    private static readonly Brush SecondaryHover = BrushOf(0xECE3D1);
    private static readonly Brush SecondaryBorder = BrushOf(0xDFD4BE);
    private static readonly Brush SecondaryText = BrushOf(0x6E5D4B);
    private static readonly Brush TrackBg = BrushOf(0xEFE7D8);
    private static readonly Brush TrackBorder = BrushOf(0xDFD3BE);

    private readonly Grid badgeBox;
    private readonly Rectangle badgeBgRect;
    private readonly Grid badgeIconHost;
    private readonly TextBlock messageText;
    private readonly TextBlock subtitleText;
    private readonly StackPanel progressPanel;
    private readonly TextBlock progressStatusText;
    private readonly TextBlock progressPctText;
    private readonly Border progressTrack;
    private readonly Border progressFill;
    private readonly StackPanel buttonRow;
    private readonly Border primaryBtn;
    private readonly TextBlock primaryBtnText;
    private readonly Border secondaryBtn;
    private readonly TextBlock secondaryBtnText;
    private readonly Grid bottomPointer;
    private readonly DispatcherTimer animTimer = new DispatcherTimer(DispatcherPriority.Render);

    private HwndSource hwndSource;
    private Action onPrimaryAction;
    private Action onSecondaryAction;
    private Action onTimeoutOrDismiss;
    private DateTime lastTickUtc;
    private double remainingSeconds;
    private double fadePhase; // 0 = fading in, 1 = visible
    private bool fadingOut;
    private bool hasButtons;
    private bool keepOpenOnPrimaryClick;
    private bool inProgressMode;
    private int currentProgressPct;
    public bool AllowClose;

    public bool IsShowing { get { return IsVisible && !fadingOut; } }
    public bool IsInProgress { get { return IsShowing && inProgressMode; } }

    public SpeechBubbleWindow()
    {
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        ShowActivated = false;
        Topmost = true;
        SizeToContent = SizeToContent.WidthAndHeight;
        MaxWidth = 316;
        FontFamily = UiFont;
        UseLayoutRounding = true;
        SnapsToDevicePixels = true;
        TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
        TextOptions.SetTextRenderingMode(this, TextRenderingMode.ClearType);

        Grid outer = new Grid { Margin = new Thickness(10, 10, 10, 4) };
        StackPanel stack = new StackPanel();

        Grid cardHost = new Grid();
        Border shadow = new Border
        {
            Background = CardBg,
            CornerRadius = new CornerRadius(14),
            IsHitTestVisible = false,
            Effect = new DropShadowEffect
            {
                BlurRadius = 14,
                ShadowDepth = 3,
                Direction = 270,
                Opacity = 0.20,
                Color = Color.FromRgb(66, 53, 41)
            }
        };
        cardHost.Children.Add(shadow);

        Border card = new Border
        {
            Background = CardBg,
            BorderBrush = CardBorder,
            BorderThickness = new Thickness(1.3),
            CornerRadius = new CornerRadius(14),
            Padding = new Thickness(12, 10, 13, 10),
            Cursor = Cursors.Hand
        };

        StackPanel inner = new StackPanel();

        DockPanel topRow = new DockPanel { LastChildFill = true };
        badgeBgRect = new Rectangle
        {
            Width = 25.5,
            Height = 25.5,
            RadiusX = 7.5,
            RadiusY = 7.5,
            StrokeThickness = 1.2,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            SnapsToDevicePixels = false
        };
        badgeIconHost = new Grid
        {
            Width = 25.5,
            Height = 25.5,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        badgeBox = new Grid
        {
            Width = 28,
            Height = 28,
            Margin = new Thickness(-1, 0, 8, 0),
            VerticalAlignment = VerticalAlignment.Top,
            UseLayoutRounding = false,
            SnapsToDevicePixels = false
        };
        badgeBox.Children.Add(badgeBgRect);
        badgeBox.Children.Add(badgeIconHost);
        DockPanel.SetDock(badgeBox, Dock.Left);
        topRow.Children.Add(badgeBox);

        StackPanel textCol = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,
            MaxWidth = 244
        };
        messageText = new TextBlock
        {
            FontSize = 12.2,
            FontWeight = FontWeights.Bold,
            Foreground = TextPrimary,
            TextWrapping = TextWrapping.Wrap,
            LineHeight = 17.5
        };
        subtitleText = new TextBlock
        {
            FontSize = 11.2,
            FontWeight = FontWeights.Normal,
            Foreground = TextMuted,
            TextWrapping = TextWrapping.Wrap,
            LineHeight = 16.5,
            Margin = new Thickness(0, 3, 0, 0),
            Visibility = Visibility.Collapsed
        };
        textCol.Children.Add(messageText);
        textCol.Children.Add(subtitleText);
        topRow.Children.Add(textCol);
        inner.Children.Add(topRow);

        // In-place smooth amber progress bar (hidden unless ShowProgress is active)
        progressPanel = new StackPanel
        {
            Margin = new Thickness(0, 9, 0, 0),
            Visibility = Visibility.Collapsed
        };
        DockPanel progHeader = new DockPanel { Margin = new Thickness(0, 0, 0, 5) };
        progressPctText = new TextBlock
        {
            Text = "0%",
            FontSize = 11,
            FontWeight = FontWeights.Bold,
            Foreground = BrushOf(0xC9760B),
            VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(progressPctText, Dock.Right);
        progHeader.Children.Add(progressPctText);

        progressStatusText = new TextBlock
        {
            Text = "正在连接更新源…",
            FontSize = 11,
            Foreground = TextMuted,
            TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 8, 0)
        };
        progHeader.Children.Add(progressStatusText);
        progressPanel.Children.Add(progHeader);

        progressFill = new Border
        {
            Height = 8,
            Width = 0,
            CornerRadius = new CornerRadius(4),
            HorizontalAlignment = HorizontalAlignment.Left,
            Background = Gradient(0xF6B638, 0xDF8812)
        };
        progressTrack = new Border
        {
            Height = 10,
            MinWidth = 228,
            CornerRadius = new CornerRadius(5),
            Background = TrackBg,
            BorderBrush = TrackBorder,
            BorderThickness = new Thickness(1),
            Padding = new Thickness(0),
            Child = progressFill
        };
        progressTrack.SizeChanged += delegate { ApplyProgressFillWidth(); };
        progressPanel.Children.Add(progressTrack);
        inner.Children.Add(progressPanel);

        buttonRow = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, 9, 0, 0),
            Visibility = Visibility.Collapsed
        };

        secondaryBtnText = new TextBlock
        {
            FontSize = 11,
            FontWeight = FontWeights.SemiBold,
            Foreground = SecondaryText,
            VerticalAlignment = VerticalAlignment.Center
        };
        secondaryBtn = new Border
        {
            Background = SecondaryBg,
            BorderBrush = SecondaryBorder,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9),
            Padding = new Thickness(10, 4, 10, 4),
            Margin = new Thickness(0, 0, 6, 0),
            Cursor = Cursors.Hand,
            Child = secondaryBtnText
        };
        secondaryBtn.MouseEnter += delegate { secondaryBtn.Background = SecondaryHover; };
        secondaryBtn.MouseLeave += delegate { secondaryBtn.Background = SecondaryBg; };
        secondaryBtn.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        secondaryBtn.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
            Action act = onSecondaryAction;
            ClearCallbacks();
            BeginFadeOut();
            if (act != null) act();
        };
        buttonRow.Children.Add(secondaryBtn);

        primaryBtnText = new TextBlock
        {
            FontSize = 11,
            FontWeight = FontWeights.Bold,
            Foreground = BrushOf(0xFFFDF8),
            VerticalAlignment = VerticalAlignment.Center
        };
        primaryBtn = new Border
        {
            Background = Gradient(0xF5AE34, 0xDF8A14),
            BorderBrush = BrushOf(0xCE7C0E),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9),
            Padding = new Thickness(11, 4, 11, 4),
            Cursor = Cursors.Hand,
            Child = primaryBtnText
        };
        primaryBtn.MouseEnter += delegate { primaryBtn.Background = Gradient(0xF8BA48, 0xE7961F); };
        primaryBtn.MouseLeave += delegate { primaryBtn.Background = Gradient(0xF5AE34, 0xDF8A14); };
        primaryBtn.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        primaryBtn.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
            Action act = onPrimaryAction;
            bool keepOpen = keepOpenOnPrimaryClick;
            ClearCallbacks();
            if (!keepOpen) BeginFadeOut();
            if (act != null) act();
        };
        buttonRow.Children.Add(primaryBtn);

        inner.Children.Add(buttonRow);
        card.Child = inner;

        // Clicking anywhere on a buttonless toast dismisses it cleanly (disabled during download progress).
        card.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
        {
            if (!hasButtons && !inProgressMode)
            {
                e.Handled = true;
                DismissNow(true);
            }
        };

        cardHost.Children.Add(card);
        Panel.SetZIndex(cardHost, 1);
        stack.Children.Add(cardHost);

        // Seamless organic rounded speech-bubble tail:
        // Fill mask overlaps card's 1.3px bottom border to erase the seam completely,
        // and the open stroke curve continues smoothly from the bottom border edge.
        bottomPointer = new Grid
        {
            Width = 24,
            Height = 10,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, -2.3, 0, 0),
            IsHitTestVisible = false
        };
        Panel.SetZIndex(bottomPointer, 10);
        bottomPointer.Children.Add(new Path
        {
            Data = Geometry.Parse("M 0,0 L 24,0 L 24,1.65 C 18.2,1.65 15.6,4.2 13.5,7.4 Q 12,9.5 10.5,7.4 C 8.4,4.2 5.8,1.65 0,1.65 Z"),
            Fill = CardBg,
            Stroke = null,
            SnapsToDevicePixels = false
        });
        bottomPointer.Children.Add(new Path
        {
            Data = Geometry.Parse("M 0.5,1.65 C 5.8,1.65 8.4,4.2 10.5,7.4 Q 12,9.5 13.5,7.4 C 15.6,4.2 18.2,1.65 23.5,1.65"),
            Fill = null,
            Stroke = CardBorder,
            StrokeThickness = 1.3,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            SnapsToDevicePixels = false
        });
        stack.Children.Add(bottomPointer);

        outer.Children.Add(stack);
        Content = outer;

        Closing += delegate(object s, System.ComponentModel.CancelEventArgs e)
        {
            if (!AllowClose)
            {
                e.Cancel = true;
                Hide();
            }
        };

        animTimer.Interval = TimeSpan.FromMilliseconds(25);
        animTimer.Tick += OnAnimTick;
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        IntPtr hwnd = new WindowInteropHelper(this).Handle;
        int exStyle = WindowsInput.GetWindowLong(hwnd, -20) | 0x08000000 | 0x80; // WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW
        WindowsInput.SetWindowLong(hwnd, -20, exStyle);
        hwndSource = HwndSource.FromHwnd(hwnd);
        if (hwndSource != null) hwndSource.AddHook(WndProc);
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == 0x0021) // WM_MOUSEACTIVATE -> MA_NOACTIVATE
        {
            handled = true;
            return new IntPtr(3);
        }
        return IntPtr.Zero;
    }

    public void ShowBubble(BubbleBadgeKind badge, uint accentRgb, string text, double durationSeconds,
                           string primaryLabel, Action onPrimary,
                           string secondaryLabel, Action onSecondary,
                           Action onTimeout)
    {
        ShowBubble(badge, accentRgb, text, null, durationSeconds,
            primaryLabel, onPrimary, secondaryLabel, onSecondary, onTimeout, false);
    }

    public void ShowBubble(BubbleBadgeKind badge, uint accentRgb, string title, string subtitle, double durationSeconds,
                           string primaryLabel, Action onPrimary,
                           string secondaryLabel, Action onSecondary,
                           Action onTimeout, bool keepOpenOnPrimary)
    {
        inProgressMode = false;
        keepOpenOnPrimaryClick = keepOpenOnPrimary;
        onPrimaryAction = onPrimary;
        onSecondaryAction = onSecondary;
        onTimeoutOrDismiss = onTimeout;

        messageText.Text = title ?? "";
        if (!string.IsNullOrEmpty(subtitle))
        {
            subtitleText.Text = subtitle;
            subtitleText.Visibility = Visibility.Visible;
        }
        else
        {
            subtitleText.Text = "";
            subtitleText.Visibility = Visibility.Collapsed;
        }
        progressPanel.Visibility = Visibility.Collapsed;
        BuildBadgeIcon(badge, accentRgb);

        hasButtons = !string.IsNullOrEmpty(primaryLabel);
        if (hasButtons)
        {
            primaryBtnText.Text = primaryLabel;
            primaryBtn.Visibility = Visibility.Visible;
            if (!string.IsNullOrEmpty(secondaryLabel))
            {
                secondaryBtnText.Text = secondaryLabel;
                secondaryBtn.Visibility = Visibility.Visible;
            }
            else
            {
                secondaryBtn.Visibility = Visibility.Collapsed;
            }
            buttonRow.Visibility = Visibility.Visible;
        }
        else
        {
            buttonRow.Visibility = Visibility.Collapsed;
        }

        remainingSeconds = Math.Max(1.5, durationSeconds);
        fadingOut = false;
        fadePhase = IsVisible ? Math.Max(fadePhase, 0.85) : 0.0;
        Opacity = fadePhase;
        lastTickUtc = DateTime.UtcNow;

        if (!IsVisible) Show();
        UpdateLayout();
        animTimer.Start();
    }

    public void ShowProgress(BubbleBadgeKind badge, uint accentRgb, string title, int percent, string statusText)
    {
        ClearCallbacks();
        inProgressMode = true;
        hasButtons = false;
        keepOpenOnPrimaryClick = false;
        fadingOut = false;

        BuildBadgeIcon(badge, accentRgb);
        messageText.Text = title ?? "正在更新…";
        subtitleText.Text = "";
        subtitleText.Visibility = Visibility.Collapsed;
        buttonRow.Visibility = Visibility.Collapsed;
        progressPanel.Visibility = Visibility.Visible;

        currentProgressPct = Math.Max(0, Math.Min(100, percent));
        progressPctText.Text = currentProgressPct + "%";
        progressStatusText.Text = statusText ?? "";

        fadePhase = 1.0;
        Opacity = 1.0;
        remainingSeconds = 9999.0;
        lastTickUtc = DateTime.UtcNow;

        if (!IsVisible) Show();
        UpdateLayout();
        ApplyProgressFillWidth();
        animTimer.Start();
    }

    public void UpdateProgress(int percent, string statusText)
    {
        if (!inProgressMode) return;
        currentProgressPct = Math.Max(0, Math.Min(100, percent));
        progressPctText.Text = currentProgressPct + "%";
        if (!string.IsNullOrEmpty(statusText)) progressStatusText.Text = statusText;
        ApplyProgressFillWidth();
    }

    private void ApplyProgressFillWidth()
    {
        double innerW = progressTrack.ActualWidth > 4 ? (progressTrack.ActualWidth - 2.0) : 226.0;
        double target = innerW * (currentProgressPct / 100.0);
        if (currentProgressPct > 0 && target < 8.0) target = 8.0;
        progressFill.Width = Math.Max(0.0, Math.Min(innerW, target));
    }

    public void PositionNearCat(Point headScreenDip, Rect safeArea)
    {
        if (!IsVisible) return;
        double w = ActualWidth > 20 ? ActualWidth : 240;
        double h = ActualHeight > 20 ? ActualHeight : 68;

        double x = headScreenDip.X - w * 0.5;
        double y = headScreenDip.Y - h - 4.0;
        bool flippedSide = false;

        if (y < safeArea.Top + 4.0)
        {
            flippedSide = true;
            if (headScreenDip.X - 54.0 - w >= safeArea.Left + 4.0)
                x = headScreenDip.X - 54.0 - w;
            else
                x = headScreenDip.X + 54.0;
            y = headScreenDip.Y - h * 0.45;
        }

        bottomPointer.Visibility = flippedSide ? Visibility.Collapsed : Visibility.Visible;
        Left = Math.Max(safeArea.Left + 4.0, Math.Min(safeArea.Right - w - 4.0, x));
        Top = Math.Max(safeArea.Top + 4.0, Math.Min(safeArea.Bottom - h - 4.0, y));
    }

    public void DismissNow(bool fireTimeoutCallback)
    {
        inProgressMode = false;
        Action cb = fireTimeoutCallback ? onTimeoutOrDismiss : null;
        ClearCallbacks();
        BeginFadeOut();
        if (cb != null) cb();
    }

    private void ClearCallbacks()
    {
        onPrimaryAction = null;
        onSecondaryAction = null;
        onTimeoutOrDismiss = null;
    }

    private void BeginFadeOut()
    {
        if (!IsVisible) return;
        fadingOut = true;
        if (!animTimer.IsEnabled)
        {
            lastTickUtc = DateTime.UtcNow;
            animTimer.Start();
        }
    }

    private void OnAnimTick(object sender, EventArgs e)
    {
        DateTime now = DateTime.UtcNow;
        double dt = Math.Max(0.005, Math.Min(0.1, (now - lastTickUtc).TotalSeconds));
        lastTickUtc = now;

        if (fadingOut)
        {
            Opacity = Math.Max(0.0, Opacity - dt * 3.4);
            if (Opacity <= 0.01)
            {
                animTimer.Stop();
                Hide();
                fadingOut = false;
                inProgressMode = false;
            }
            return;
        }

        if (fadePhase < 1.0)
        {
            fadePhase = Math.Min(1.0, fadePhase + dt * 5.0);
            Opacity = fadePhase;
        }

        // Stay pinned open while actively downloading an update or while hovered by mouse.
        if (!inProgressMode && !IsMouseOver)
        {
            remainingSeconds -= dt;
            if (remainingSeconds <= 0)
            {
                Action cb = onTimeoutOrDismiss;
                ClearCallbacks();
                BeginFadeOut();
                if (cb != null) cb();
            }
        }
    }

    private void BuildBadgeIcon(BubbleBadgeKind kind, uint rgb)
    {
        Color c = Color.FromRgb((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);
        bool solidPill = kind == BubbleBadgeKind.HolidayRest
            || kind == BubbleBadgeKind.HolidayWork
            || kind == BubbleBadgeKind.HolidayGreet
            || kind == BubbleBadgeKind.Hotfix;

        if (solidPill)
        {
            badgeBgRect.Fill = new SolidColorBrush(c);
            badgeBgRect.Stroke = new SolidColorBrush(Color.FromArgb(140, (byte)(c.R * 0.72), (byte)(c.G * 0.72), (byte)(c.B * 0.72)));
            badgeIconHost.Children.Clear();
            string glyph = kind == BubbleBadgeKind.HolidayRest ? "假"
                : kind == BubbleBadgeKind.HolidayWork ? "班"
                : kind == BubbleBadgeKind.HolidayGreet ? "福" : "热";
            badgeIconHost.Children.Add(new TextBlock
            {
                Text = glyph,
                FontSize = 13,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                TextAlignment = TextAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                LineHeight = 13,
                LineStackingStrategy = LineStackingStrategy.BlockLineHeight,
                Margin = new Thickness(0, -0.5, 0, 0)
            });
            return;
        }

        badgeBgRect.Fill = new SolidColorBrush(Color.FromArgb(38, c.R, c.G, c.B));
        badgeBgRect.Stroke = new SolidColorBrush(Color.FromArgb(95, c.R, c.G, c.B));
        badgeIconHost.Children.Clear();

        Brush fg = new SolidColorBrush(c);
        Path icon = new Path
        {
            Width = 14,
            Height = 14,
            Stretch = Stretch.Uniform,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        switch (kind)
        {
            case BubbleBadgeKind.Meal:
                icon.Fill = fg;
                icon.Data = Geometry.Parse("M 2,8 L 14,8 C 14,12 11.5,14 8,14 C 4.5,14 2,12 2,8 Z M 4,6 Q 8,2 12,6 Z");
                break;
            case BubbleBadgeKind.Water:
                icon.Fill = fg;
                icon.Data = Geometry.Parse("M 8,1 C 8,1 3,7 3,10.5 C 3,13.2 5.2,15 8,15 C 10.8,15 13,13.2 13,10.5 C 13,7 8,1 8,1 Z");
                break;
            case BubbleBadgeKind.Stretch:
                icon.Fill = fg;
                icon.Data = Geometry.Parse("M 8,1 L 9.8,6.2 L 15,8 L 9.8,9.8 L 8,15 L 6.2,9.8 L 1,8 L 6.2,6.2 Z");
                break;
            case BubbleBadgeKind.Coffee:
                icon.Fill = fg;
                icon.Data = Geometry.Parse("M 2,5 L 11,5 L 11,11.5 C 11,13 9.8,14 8.2,14 L 4.8,14 C 3.2,14 2,13 2,11.5 Z M 11,6.5 L 13,6.5 C 14,6.5 14.5,7.2 14.5,8.5 C 14.5,9.8 14,10.5 13,10.5 L 11,10.5 Z");
                break;
            case BubbleBadgeKind.Palette:
                icon.Fill = fg;
                icon.Data = Geometry.Parse("M 8,2 C 4.2,2 1.5,4.8 1.5,8.2 C 1.5,11.6 4.2,14 7.6,14 C 9.2,14 10,13 10,12 C 10,11.2 9.4,10.6 9.4,10 C 9.4,9.2 10.2,8.8 11.4,8.8 L 12.8,8.8 C 14,8.8 14.8,7.9 14.8,6.7 C 14.8,4 11.8,2 8,2 Z");
                break;
            case BubbleBadgeKind.Blueprint:
                icon.Fill = fg;
                icon.Data = Geometry.Parse("M 2,14 L 2,2 L 14,14 Z M 4.5,11.5 L 8.5,11.5 L 4.5,7.5 Z");
                break;
            case BubbleBadgeKind.Code:
                icon.Stroke = fg;
                icon.StrokeThickness = 1.7;
                icon.StrokeStartLineCap = PenLineCap.Round;
                icon.StrokeEndLineCap = PenLineCap.Round;
                icon.StrokeLineJoin = PenLineJoin.Round;
                icon.Data = Geometry.Parse("M 5,4.2 L 1.6,8 L 5,11.8 M 11,4.2 L 14.4,8 L 11,11.8 M 9.2,3 L 6.8,13");
                break;
            case BubbleBadgeKind.Office:
                // Clean document page icon with folded corner
                icon.Stroke = fg;
                icon.StrokeThickness = 1.5;
                icon.StrokeLineJoin = PenLineJoin.Round;
                icon.StrokeStartLineCap = PenLineCap.Round;
                icon.StrokeEndLineCap = PenLineCap.Round;
                icon.Data = Geometry.Parse("M 3,2 L 10,2 L 13,5 L 13,14 L 3,14 Z M 10,2 L 10,5 L 13,5 M 5.2,8 L 10.8,8 M 5.2,11 L 9.4,11");
                break;
            case BubbleBadgeKind.Update:
                // Upward upgrade arrow + base bar
                icon.Stroke = fg;
                icon.StrokeThickness = 1.8;
                icon.StrokeStartLineCap = PenLineCap.Round;
                icon.StrokeEndLineCap = PenLineCap.Round;
                icon.StrokeLineJoin = PenLineJoin.Round;
                icon.Data = Geometry.Parse("M 8,11.5 L 8,2.5 M 4,6.2 L 8,2.2 L 12,6.2 M 3,14 L 13,14");
                break;
            default:
                icon.Fill = fg;
                icon.Data = Geometry.Parse("M 8,1 L 9.4,5.6 L 14,4 L 10.4,8 L 14,12 L 9.4,10.4 L 8,15 L 6.6,10.4 L 2,12 L 5.6,8 L 2,4 L 6.6,5.6 Z");
                break;
        }
        badgeIconHost.Children.Add(icon);
    }

    private static SolidColorBrush BrushOf(uint rgb)
    {
        SolidColorBrush b = new SolidColorBrush(Color.FromRgb((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb));
        b.Freeze();
        return b;
    }

    private static LinearGradientBrush Gradient(uint top, uint bot)
    {
        LinearGradientBrush b = new LinearGradientBrush(
            Color.FromRgb((byte)(top >> 16), (byte)(top >> 8), (byte)top),
            Color.FromRgb((byte)(bot >> 16), (byte)(bot >> 8), (byte)bot),
            new Point(0, 0), new Point(0, 1));
        b.Freeze();
        return b;
    }
}
