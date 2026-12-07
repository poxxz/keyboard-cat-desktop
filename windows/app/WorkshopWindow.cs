using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Forms = System.Windows.Forms;
using Drawing = System.Drawing;

// Independent Cream-style Workshop 2.0 Studio Window.
// Uses native DWM hardware-accelerated WindowChrome (zero drag lag, native Win11 rounded corners, edge resize),
// 3-column scroll-free default layout (1180 x 700 WorkArea-adaptive), custom Cream controls, and zero monochrome emojis.
internal sealed partial class WorkshopWindow : Window
{
    private enum StagePose { Idle, Typing, Happy, Sleep, Stretch }
    private enum StageBgKind { Light, Dark, Checker }

    private sealed class WorkshopStageHost : FrameworkElement
    {
        public CompiledSkinV2 Skin;
        public StagePose Pose = StagePose.Idle;
        public double Time;
        public double GazeX = 0.12;
        public double GazeY = 0.08;
        public double Zoom = 1.0;
        public double PanX;
        public double PanY;
        public Action<DrawingContext> DrawOverlay;

        public void GetBaseCanvasTransform(out double baseOx, out double baseOy, out double baseScale, out double cx, out double cy)
        {
            double w = ActualWidth;
            double h = ActualHeight;
            double usableH = Math.Max(40.0, h - 54.0);
            baseScale = Math.Min((w - 18.0) / 322.0, usableH / 324.0);
            baseOx = (w - 322.0 * baseScale) * 0.5 - 68.0 * baseScale;
            baseOy = 12.0 + (usableH - 324.0 * baseScale) * 0.5 + 10.0 * baseScale;
            cx = w * 0.5;
            cy = 12.0 + usableH * 0.5;
        }

        public void GetCanvasTransform(out double ox, out double oy, out double scale)
        {
            double baseOx, baseOy, baseScale, cx, cy;
            GetBaseCanvasTransform(out baseOx, out baseOy, out baseScale, out cx, out cy);
            scale = baseScale * Zoom;
            ox = cx + (baseOx - cx) * Zoom + PanX;
            oy = cy + (baseOy - cy) * Zoom + PanY;
        }

        public void ClampPan()
        {
            double limX = Math.Max(80.0, ActualWidth * 0.55 * Zoom);
            double limY = Math.Max(80.0, ActualHeight * 0.55 * Zoom);
            if (PanX < -limX) PanX = -limX; else if (PanX > limX) PanX = limX;
            if (PanY < -limY) PanY = -limY; else if (PanY > limY) PanY = limY;
        }

        public void SetZoomAround(double targetZoom, Point anchorStagePt)
        {
            double clamped = targetZoom < 0.65 ? 0.65 : (targetZoom > 3.2 ? 3.2 : targetZoom);
            Point canvasBefore = StageToCanvas(anchorStagePt);
            Zoom = clamped;
            double ox, oy, scale;
            GetCanvasTransform(out ox, out oy, out scale);
            // Adjust pan so the exact canvas point stays anchored under the cursor
            double newStageX = ox + canvasBefore.X * scale;
            double newStageY = oy + canvasBefore.Y * scale;
            PanX += anchorStagePt.X - newStageX;
            PanY += anchorStagePt.Y - newStageY;
            if (Math.Abs(Zoom - 1.0) < 0.04)
            {
                Zoom = 1.0;
                PanX *= 0.25;
                PanY *= 0.25;
            }
            ClampPan();
        }

        public void ResetView()
        {
            Zoom = 1.0;
            PanX = 0.0;
            PanY = 0.0;
        }

        public Point StageToCanvas(Point pt)
        {
            double ox, oy, scale;
            GetCanvasTransform(out ox, out oy, out scale);
            if (scale < 1e-4) return new Point(220, 150);
            return new Point((pt.X - ox) / scale, (pt.Y - oy) / scale);
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth;
            double h = ActualHeight;
            if (w <= 2 || h <= 2 || Skin == null) return;

            // Full-stage transparent hit rect so wheel zoom and right-drag pan work anywhere on the stage.
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));

            double ox, oy, scale;
            GetCanvasTransform(out ox, out oy, out scale);

            dc.PushClip(new RectangleGeometry(new Rect(0, 0, w, h)));
            dc.PushTransform(new TranslateTransform(ox, oy));
            dc.PushTransform(new ScaleTransform(scale, scale));

            CatMood mood = default(CatMood);
            Point lp = new Point(182, 236);
            Point rp = new Point(256, 236);
            double la = 0, ra = 0;
            double blinkCycle = Time % 4.6;
            double blink = blinkCycle > 4.44 ? Math.Sin(((blinkCycle - 4.44) / 0.16) * Math.PI) : 0.0;
            double gx = GazeX, gy = GazeY;

            if (Pose == StagePose.Typing)
            {
                double lt = Math.Max(0, Math.Sin(Time * 10.5));
                double rt = Math.Max(0, Math.Sin(Time * 10.5 + Math.PI));
                lp = new Point(182 - lt * 18, 236 + lt * 11);
                rp = new Point(256 + rt * 14, 236 + rt * 11);
                la = lt; ra = rt;
            }
            else if (Pose == StagePose.Happy)
            {
                mood.HappyPet = 1.0;
                mood.PetNuzzleX = Math.Sin(Time * 3.0) * 0.35;
            }
            else if (Pose == StagePose.Sleep)
            {
                mood.Sleep = 1.0;
                blink = 1.0; gx = 0; gy = 0;
                lp = new Point(182, 236); rp = new Point(242, 236);
            }
            else if (Pose == StagePose.Stretch)
            {
                mood.Stretch = 0.94;
                mood.StretchQuiver = Math.Sin(Time * 16.0) * 0.45;
                lp = new Point(134, 250); rp = new Point(216, 254);
                la = 0.1; ra = 0.1;
            }

            SkinV2Renderer.Draw(dc, Skin, Time, gx, gy, blink, lp, rp, la, ra, -1, delegate(DrawingContext d2)
            {
                DeskArt.DrawDesk(d2, null, 0, 0, KeyboardStyle.Classic, MouseStyle.Classic);
            }, mood);

            if (DrawOverlay != null) DrawOverlay(dc);

            dc.Pop();
            dc.Pop();
            dc.Pop();
        }
    }

    private static readonly FontFamily UiFont = new FontFamily("Microsoft YaHei UI, Segoe UI");
    private static readonly Brush CreamBg = CreamUi.CreamBg;
    private static readonly Brush TopBarBg = CreamUi.B(0xF3ECE0);
    private static readonly Brush CardBg = CreamUi.CardBg;
    private static readonly Brush CardBorder = CreamUi.BorderNormal;
    private static readonly Brush ItemBg = CreamUi.ItemBg;
    private static readonly Brush ActiveBg = CreamUi.B(0xFFF6DB);
    private static readonly Brush ActiveBorder = CreamUi.BorderActive;
    private static readonly Brush TextPrimary = CreamUi.TextPrimary;
    private static readonly Brush TextMuted = CreamUi.TextMuted;
    private static readonly Brush TextAmber = CreamUi.TextAmber;
    private static readonly Brush DarkStageBg = CreamUi.B(0x232028);

    private readonly Action<CatSkinV2Data> onSavedAndApplied;
    private readonly Action onLibraryChanged;
    private readonly DispatcherTimer animTimer = new DispatcherTimer(DispatcherPriority.Background);
    private readonly DispatcherTimer toastTimer = new DispatcherTimer();
    private readonly Random rng = new Random();
    private readonly List<CatSkinV2Data> undoStack = new List<CatSkinV2Data>();
    private readonly List<CatSkinV2Data> redoStack = new List<CatSkinV2Data>();
    private readonly List<CreamDropdown> allDropdowns = new List<CreamDropdown>();

    private CatSkinV2Data editing;
    private CompiledSkinV2 compiled;
    private int activeTier; // 0 = Official, 1 = Presets, 2 = Build
    private StageBgKind stageBg = StageBgKind.Light;
    private double targetGx = 0.14, targetGy = 0.08;
    private bool syncing;
    private bool dirty;
    private DateTime lastTick = DateTime.UtcNow;

    // UI references
    private Border outerFrame;
    private Border stageBorder;
    private WorkshopStageHost stageHost;
    private Border lowContrastPill;
    private Border toastPill;
    private TextBlock toastText;
    private TextBox nameBox;
    private TextBlock modeBadge;
    private System.Windows.Shapes.Path maxBtnPath;
    private Border undoBtn, redoBtn;
    private readonly List<Border> tierTabs = new List<Border>();
    private readonly List<UIElement> tierPanels = new List<UIElement>();
    private readonly List<KeyValuePair<CatStyle, Border>> officialBtns = new List<KeyValuePair<CatStyle, Border>>();
    private readonly List<KeyValuePair<StagePose, Border>> poseBtns = new List<KeyValuePair<StagePose, Border>>();
    private readonly List<KeyValuePair<StageBgKind, Border>> bgBtns = new List<KeyValuePair<StageBgKind, Border>>();
    private readonly List<KeyValuePair<SkinV2PupilStyle, Border>> pupilBtns = new List<KeyValuePair<SkinV2PupilStyle, Border>>();
    private readonly Dictionary<string, Border> swatchDots = new Dictionary<string, Border>();
    private readonly Dictionary<string, Slider> sliderMap = new Dictionary<string, Slider>();
    private readonly Dictionary<string, TextBlock> sliderValMap = new Dictionary<string, TextBlock>();

    private CreamDropdown cbHead, cbEarL, cbEarR, cbBody, cbTail, cbFacePat, cbBodyPat, cbBelly, cbPaw, cbTailPat;
    private CreamDropdown cbNeckAcc, cbHeadAcc, cbBackAcc;
    private CreamCheckBox chkRuff, chkDarkEarTips, chkHetero, chkHeteroEars;
    private Border rightEyeSwatchWrap, earLSwatchWrap, earRSwatchWrap;
    private Popup colorPopup;
    private string activeColorKey;
    private Action<string> activeColorSetter;
    private TextBox popupHexBox;
    private Border popupPreviewDot;

    public WorkshopWindow(CatSkinV2Data initialSkin, Action<CatSkinV2Data> onApply, Action onLibChanged)
    {
        onSavedAndApplied = onApply;
        onLibraryChanged = onLibChanged;

        Title = "星期三的键盘 · 皮肤工坊 2.0";
        CreamUi.AttachNativeChrome(this, 46, true);
        Topmost = false;
        FontFamily = UiFont;
        UseLayoutRounding = true;
        SnapsToDevicePixels = true;
        TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
        TextOptions.SetTextRenderingMode(this, TextRenderingMode.ClearType);

        Rect wa = SystemParameters.WorkArea;
        MinWidth = Math.Min(940.0, Math.Max(740.0, wa.Width - 24.0));
        MinHeight = Math.Min(580.0, Math.Max(480.0, wa.Height - 24.0));
        Width = Math.Min(1180.0, Math.Max(MinWidth, wa.Width - 36.0));
        Height = Math.Min(700.0, Math.Max(MinHeight, wa.Height - 38.0));
        Left = wa.Left + (wa.Width - Width) * 0.5;
        Top = wa.Top + (wa.Height - Height) * 0.5;

        if (initialSkin != null)
        {
            editing = initialSkin.Clone();
        }
        else if (SkinV2Store.HasDraft())
        {
            CatSkinV2Data draft = SkinV2Store.LoadDraft();
            if (draft != null && MessageBox.Show(
                "检测到上次未保存的工坊草稿「" + draft.Name + "」，是否恢复继续编辑？",
                "皮肤工坊 2.0 · 草稿恢复", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                editing = draft;
            }
            else
            {
                SkinV2Store.ClearDraft();
                editing = CatSkinV2Data.FromOfficial(CatStyle.PhotoTabby);
            }
        }
        else
        {
            editing = CatSkinV2Data.FromOfficial(CatStyle.PhotoTabby);
        }

        activeTier = editing.Mode == SkinV2Mode.Build ? 2 : 0;
        Content = BuildRoot();
        RecompileAndSync();

        StateChanged += delegate
        {
            bool max = WindowState == WindowState.Maximized;
            if (outerFrame != null) outerFrame.Padding = max ? new Thickness(7) : new Thickness(0);
            if (maxBtnPath != null) maxBtnPath.Data = Geometry.Parse(max ? "M 2.5,3.5 L 8.5,3.5 L 8.5,9.5 L 2.5,9.5 Z M 4.5,3.5 L 4.5,1.5 L 10.5,1.5 L 10.5,7.5 L 8.5,7.5" : "M 1.5,1.5 L 9.5,1.5 L 9.5,9.5 L 1.5,9.5 Z");
            SyncAnimTimerState();
        };
        PreviewKeyDown += OnWindowKeyDown;
        Closing += delegate
        {
            animTimer.Stop();
            toastTimer.Stop();
            if (dirty && editing != null) SkinV2Store.SaveDraft(editing);
        };

        toastTimer.Interval = TimeSpan.FromSeconds(3.2);
        toastTimer.Tick += delegate
        {
            toastTimer.Stop();
            if (toastPill != null) toastPill.Visibility = Visibility.Collapsed;
        };

        animTimer.Interval = TimeSpan.FromMilliseconds(33);
        animTimer.Tick += OnAnimTick;
        animTimer.Start();
    }

    private void SyncAnimTimerState()
    {
        bool shouldRun = IsVisible && WindowState != WindowState.Minimized && canvasTool == CanvasToolMode.View;
        if (shouldRun)
        {
            lastTick = DateTime.UtcNow;
            if (!animTimer.IsEnabled) animTimer.Start();
        }
        else if (animTimer.IsEnabled)
        {
            animTimer.Stop();
        }
    }

    public void LoadSkin(CatSkinV2Data skin)
    {
        if (skin == null) return;
        undoStack.Clear();
        redoStack.Clear();
        editing = skin.Clone();
        selectedPatchIndex = -1;
        activeTier = editing.Mode == SkinV2Mode.Build ? 2 : 0;
        dirty = false;
        if (stageHost != null) stageHost.ResetView();
        UpdateZoomLabel();
        RecompileAndSync();
    }

    private void ShowToast(string message)
    {
        if (toastPill == null || toastText == null) return;
        toastText.Text = message;
        toastPill.Visibility = Visibility.Visible;
        toastTimer.Stop();
        toastTimer.Start();
    }

    private void OnAnimTick(object sender, EventArgs e)
    {
        if (!IsVisible || WindowState == WindowState.Minimized || stageHost == null) return;
        if (CreamUi.IsAnyChromeWindowMoving) return;
        if (canvasTool != CanvasToolMode.View) { animTimer.Stop(); return; }
        DateTime now = DateTime.UtcNow;
        double dt = Math.Min(0.06, Math.Max(0.004, (now - lastTick).TotalSeconds));
        lastTick = now;
        stageHost.Time += dt;
        stageHost.GazeX += (targetGx - stageHost.GazeX) * 0.24;
        stageHost.GazeY += (targetGy - stageHost.GazeY) * 0.24;
        stageHost.InvalidateVisual();
    }

    private void OnWindowKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            if (colorPopup != null && colorPopup.IsOpen) { colorPopup.IsOpen = false; e.Handled = true; return; }
            for (int i = 0; i < allDropdowns.Count; ++i)
            {
                if (allDropdowns[i].IsDropDownOpen) { allDropdowns[i].IsDropDownOpen = false; e.Handled = true; return; }
            }
            Close();
            e.Handled = true;
            return;
        }
        if ((Keyboard.Modifiers & ModifierKeys.Control) != 0)
        {
            if (e.Key == Key.Z) { DoUndo(); e.Handled = true; }
            else if (e.Key == Key.Y) { DoRedo(); e.Handled = true; }
            else if (e.Key == Key.S) { SaveAndApply(); e.Handled = true; }
        }
    }

    private void PushUndo()
    {
        undoStack.Add(editing.Clone());
        if (undoStack.Count > 30) undoStack.RemoveAt(0);
        redoStack.Clear();
        dirty = true;
        UpdateUndoButtons();
    }

    private void DoUndo()
    {
        if (undoStack.Count == 0) return;
        redoStack.Add(editing.Clone());
        editing = undoStack[undoStack.Count - 1];
        undoStack.RemoveAt(undoStack.Count - 1);
        RecompileAndSync();
    }

    private void DoRedo()
    {
        if (redoStack.Count == 0) return;
        undoStack.Add(editing.Clone());
        editing = redoStack[redoStack.Count - 1];
        redoStack.RemoveAt(redoStack.Count - 1);
        RecompileAndSync();
    }

    private void UpdateUndoButtons()
    {
        if (undoBtn != null) undoBtn.Opacity = undoStack.Count > 0 ? 1.0 : 0.42;
        if (redoBtn != null) redoBtn.Opacity = redoStack.Count > 0 ? 1.0 : 0.42;
    }

    private UIElement BuildRoot()
    {
        outerFrame = new Border
        {
            Background = CreamBg,
            BorderBrush = CreamUi.B(0xDDD2BC),
            BorderThickness = new Thickness(1),
            SnapsToDevicePixels = true
        };

        DockPanel dock = new DockPanel { LastChildFill = true };
        UIElement topBar = BuildTopBar();
        DockPanel.SetDock(topBar, Dock.Top);
        dock.Children.Add(topBar);

        // 3-column wide studio: Left = Live Stage | Middle = Mode + Parts + Palette & 7 Pupils | Right = 3-Slot Accessories + 12 Sliders
        Grid cols = new Grid();
        cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.34, GridUnitType.Star), MinWidth = 310 });
        cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.35, GridUnitType.Star), MinWidth = 315 });
        cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.31, GridUnitType.Star), MinWidth = 285 });

        UIElement col0 = BuildLeftStagePane();
        UIElement col1 = BuildMiddleEditorPane();
        UIElement col2 = BuildRightTuningPane();
        Grid.SetColumn(col0, 0);
        Grid.SetColumn(col1, 1);
        Grid.SetColumn(col2, 2);
        cols.Children.Add(col0);
        cols.Children.Add(col1);
        cols.Children.Add(col2);

        dock.Children.Add(cols);
        outerFrame.Child = dock;

        BuildColorPickerPopup();
        return outerFrame;
    }

    private UIElement BuildTopBar()
    {
        Border bar = new Border
        {
            Height = 46,
            Background = CreamUi.Grad(0xFFFDF6, 0xF3EBDA),
            BorderBrush = CardBorder,
            BorderThickness = new Thickness(0, 0, 0, 1),
            Padding = new Thickness(14, 0, 10, 0)
        };

        DockPanel dp = new DockPanel { LastChildFill = false };

        StackPanel left = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        left.Children.Add(new Ellipse { Width = 10, Height = 10, Fill = CreamUi.Grad(0xFFCA52, 0xEB9F1D), Margin = new Thickness(0, 0, 8, 0) });
        left.Children.Add(new TextBlock { Text = "星期三的键盘 · 皮肤工坊 2.0", FontSize = 13.5, FontWeight = FontWeights.Bold, Foreground = TextPrimary, VerticalAlignment = VerticalAlignment.Center });
        left.Children.Add(new Border
        {
            Background = CreamUi.B(0xFFE8B2),
            BorderBrush = CreamUi.B(0xEBB95E),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9),
            Padding = new Thickness(7, 1.5, 7, 1.5),
            Margin = new Thickness(8, 0, 0, 0),
            Child = new TextBlock { Text = "v2.0 测试版", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = CreamUi.B(0x8A560E) }
        });

        toastText = new TextBlock { FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = CreamUi.B(0x3D6E2A) };
        toastPill = new Border
        {
            Background = CreamUi.B(0xEAF6E4),
            BorderBrush = CreamUi.B(0xB9DCAE),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9),
            Padding = new Thickness(9, 2.5, 9, 2.5),
            Margin = new Thickness(10, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center,
            Visibility = Visibility.Collapsed,
            Child = toastText
        };
        left.Children.Add(toastPill);

        DockPanel.SetDock(left, Dock.Left);
        dp.Children.Add(left);

        StackPanel right = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        undoBtn = MakeTopButton("撤销", false, delegate { DoUndo(); });
        redoBtn = MakeTopButton("重做", false, delegate { DoRedo(); });
        right.Children.Add(undoBtn);
        right.Children.Add(redoBtn);
        right.Children.Add(MakeTopButton("随机", false, delegate { PushUndo(); editing.RandomizeZoned(rng, lockRandShape, lockRandPalette, lockRandAcc); RecompileAndSync(); ShowToast("已按未锁定分区随机生成"); }));
        right.Children.Add(MakeTopButton("分享短码", false, CopyShareCode));
        right.Children.Add(MakeTopButton("打包备份", false, ExportCatPack));
        right.Children.Add(MakeTopButton("导入", false, ImportSkinOrPack));
        right.Children.Add(MakeTopButton("存为新皮肤", false, SaveAsNewSkin));
        right.Children.Add(MakeTopButton("保存并应用", true, SaveAndApply));

        // Pin (Topmost) toggle button
        Border pinBtn = CreamUi.MakePinChromeButton(this, false, delegate(bool on)
        {
            ShowToast(on ? "工坊窗口已置顶" : "已取消工坊窗口置顶");
        });
        pinBtn.Margin = new Thickness(8, 0, 0, 0);
        right.Children.Add(pinBtn);

        // Maximize / Restore button
        maxBtnPath = new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse("M 1.5,1.5 L 9.5,1.5 L 9.5,9.5 L 1.5,9.5 Z"),
            Width = 11, Height = 11,
            Stroke = TextMuted, StrokeThickness = 1.4,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
        };
        Border maxBtn = MakeWindowChromeBtn(maxBtnPath, "最大化 / 还原窗口", delegate
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        });
        maxBtn.Margin = new Thickness(4, 0, 0, 0);
        right.Children.Add(maxBtn);

        // Close button
        System.Windows.Shapes.Path closePath = new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse("M 1.5,1.5 L 9.5,9.5 M 9.5,1.5 L 1.5,9.5"),
            Width = 11, Height = 11,
            Stroke = TextMuted, StrokeThickness = 1.5,
            StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
        };
        Border closeBtn = MakeWindowChromeBtn(closePath, "关闭皮肤工坊", delegate { Close(); });
        closeBtn.Margin = new Thickness(4, 0, 0, 0);
        right.Children.Add(closeBtn);

        DockPanel.SetDock(right, Dock.Right);
        dp.Children.Add(right);
        bar.Child = dp;
        return bar;
    }

    private static Border MakeWindowChromeBtn(UIElement glyph, string tooltip, Action onClick)
    {
        Border btn = new Border
        {
            Width = 26, Height = 26, CornerRadius = new CornerRadius(7),
            Background = CreamUi.B(0xEFE7D8), BorderBrush = CreamUi.B(0xDFD5C0), BorderThickness = new Thickness(1),
            Cursor = Cursors.Hand, ToolTip = tooltip, SnapsToDevicePixels = true,
            Child = glyph
        };
        CreamUi.MakeCaptionInteractive(btn);
        btn.MouseEnter += delegate { btn.Background = CreamUi.B(0xE5DBC7); };
        btn.MouseLeave += delegate { btn.Background = CreamUi.B(0xEFE7D8); };
        btn.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        btn.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (onClick != null) onClick();
        };
        return btn;
    }

    private UIElement BuildLeftStagePane()
    {
        Border wrap = new Border
        {
            BorderBrush = CreamUi.B(0xEBE2D1),
            BorderThickness = new Thickness(0, 0, 1, 0),
            Padding = new Thickness(12, 10, 11, 10)
        };
        DockPanel dp = new DockPanel { LastChildFill = true };

        // Bottom: Name Cream TextBox + Export / Reset
        Grid bottomRow = new Grid { Margin = new Thickness(0, 8, 0, 0) };
        bottomRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        bottomRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        nameBox = new TextBox { FontSize = 12, FontWeight = FontWeights.SemiBold, MaxLength = 24 };
        nameBox.TextChanged += delegate
        {
            if (syncing) return;
            editing.Name = nameBox.Text;
            dirty = true;
        };
        Border nameWrap = CreamUi.WrapCreamTextBox(nameBox, 30, 8);
        Grid.SetColumn(nameWrap, 0);
        bottomRow.Children.Add(nameWrap);

        StackPanel bBtns = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 0, 0, 0) };
        bBtns.Children.Add(MakeSmallButton("导出", ExportSingleSkin));
        bBtns.Children.Add(MakeSmallButton("重置", delegate
        {
            PushUndo();
            editing = CatSkinV2Data.FromOfficial(editing.BaseCat);
            RecompileAndSync();
            ShowToast("已重置为当前基底默认样式");
        }));
        Grid.SetColumn(bBtns, 1);
        bottomRow.Children.Add(bBtns);
        DockPanel.SetDock(bottomRow, Dock.Bottom);
        dp.Children.Add(bottomRow);

        // Pose test bar: header + spacious 5-column UniformGrid so ALL 5 borders are crisp & never clipped
        Border poseBar = new Border
        {
            Background = CardBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(11), Padding = new Thickness(9, 7, 9, 7), Margin = new Thickness(0, 8, 0, 0),
            SnapsToDevicePixels = true
        };
        StackPanel poseStack = new StackPanel();
        DockPanel poseHdr = new DockPanel { Margin = new Thickness(1, 0, 1, 5) };
        TextBlock pLbl = new TextBlock { Text = "动作测试", FontSize = 11.2, FontWeight = FontWeights.Bold, Foreground = TextPrimary };
        TextBlock pSub = new TextBlock { Text = "点击切换实时姿态", FontSize = 10, Foreground = TextMuted, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
        DockPanel.SetDock(pLbl, Dock.Left);
        poseHdr.Children.Add(pLbl);
        poseHdr.Children.Add(pSub);
        poseStack.Children.Add(poseHdr);

        UniformGrid pGrid = new UniformGrid { Columns = 5 };
        AddPoseBtn(pGrid, StagePose.Idle, "待机");
        AddPoseBtn(pGrid, StagePose.Typing, "打字");
        AddPoseBtn(pGrid, StagePose.Happy, "开心");
        AddPoseBtn(pGrid, StagePose.Sleep, "熟睡");
        AddPoseBtn(pGrid, StagePose.Stretch, "伸懒腰");
        poseStack.Children.Add(pGrid);
        poseBar.Child = poseStack;
        DockPanel.SetDock(poseBar, Dock.Bottom);
        dp.Children.Add(poseBar);

        // Main interactive stage
        stageBorder = new Border
        {
            CornerRadius = new CornerRadius(13),
            BorderBrush = CardBorder,
            BorderThickness = new Thickness(1),
            Background = MakeLightStageBrush(),
            ClipToBounds = true,
            SnapsToDevicePixels = true
        };
        Grid stageGrid = new Grid();
        stageHost = new WorkshopStageHost();
        stageHost.MouseLeave += delegate { targetGx = 0.14; targetGy = 0.08; };
        WireStageCanvasTools();
        stageGrid.Children.Add(stageHost);

        // Floating top controls: Light/Dark/Checker + Low contrast pill + Mode badge (zero monochrome emojis)
        DockPanel floatTop = new DockPanel { VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(9, 9, 9, 0), LastChildFill = false };
        Border bgPill = new Border { Background = TopBarBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(2), SnapsToDevicePixels = true };
        StackPanel bgRow = new StackPanel { Orientation = Orientation.Horizontal };
        AddBgBtn(bgRow, StageBgKind.Light, "浅底");
        AddBgBtn(bgRow, StageBgKind.Dark, "深底");
        AddBgBtn(bgRow, StageBgKind.Checker, "棋盘");
        bgPill.Child = bgRow;
        DockPanel.SetDock(bgPill, Dock.Left);
        floatTop.Children.Add(bgPill);

        StackPanel rightPills = new StackPanel { Orientation = Orientation.Horizontal };
        lowContrastPill = new Border
        {
            Background = CreamUi.B(0xFFF0D6), BorderBrush = CreamUi.B(0xE9A64C), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9), Padding = new Thickness(7, 2.5, 7, 2.5), Margin = new Thickness(0, 0, 5, 0),
            Visibility = Visibility.Collapsed, SnapsToDevicePixels = true,
            Child = new TextBlock { Text = "对比度偏低", FontSize = 10.2, FontWeight = FontWeights.Bold, Foreground = CreamUi.B(0x9A4C06) }
        };
        rightPills.Children.Add(lowContrastPill);
        modeBadge = new TextBlock { Text = "官方换色", FontSize = 10.2, FontWeight = FontWeights.Bold, Foreground = TextMuted };
        rightPills.Children.Add(new Border
        {
            Background = CardBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9), Padding = new Thickness(8, 2.5, 8, 2.5), SnapsToDevicePixels = true,
            Child = modeBadge
        });
        DockPanel.SetDock(rightPills, Dock.Right);
        floatTop.Children.Add(rightPills);
        stageGrid.Children.Add(floatTop);

        stageGrid.Children.Add(BuildStageZoomPill());
        stageGrid.Children.Add(BuildCanvasToolStrip());

        stageHintText = new TextBlock
        {
            Text = "移动鼠标测试眼神跟随 · 滚轮缩放 · 右键拖动画布",
            FontSize = 10.2, Foreground = TextMuted, HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, 6), IsHitTestVisible = false
        };
        stageGrid.Children.Add(stageHintText);

        stageBorder.Child = stageGrid;
        dp.Children.Add(stageBorder);
        wrap.Child = dp;
        return wrap;
    }

    private UIElement BuildMiddleEditorPane()
    {
        Border wrap = new Border
        {
            BorderBrush = CreamUi.B(0xEBE2D1),
            BorderThickness = new Thickness(0, 0, 1, 0),
            Padding = new Thickness(11, 10, 11, 10)
        };
        DockPanel dp = new DockPanel { LastChildFill = true };

        // 3 Entry Tiers bar
        Border tierBar = new Border
        {
            Background = TopBarBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10), Padding = new Thickness(3), Margin = new Thickness(0, 0, 0, 8),
            SnapsToDevicePixels = true
        };
        UniformGrid tg = new UniformGrid { Columns = 3 };
        string[] tNames = new[] { "官方模板换色", "一键预设", "从零捏猫" };
        for (int i = 0; i < 3; ++i)
        {
            int idx = i;
            Border tb = new Border
            {
                CornerRadius = new CornerRadius(7), Padding = new Thickness(4, 5.5, 4, 5.5),
                Margin = new Thickness(1), BorderThickness = new Thickness(1), Cursor = Cursors.Hand,
                SnapsToDevicePixels = true,
                Child = new TextBlock { Text = tNames[i], FontSize = 11.2, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center }
            };
            tb.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
            tb.MouseLeftButtonUp += delegate
            {
                activeTier = idx;
                if (idx == 2 && editing.Mode != SkinV2Mode.Build) { PushUndo(); editing.Mode = SkinV2Mode.Build; RecompileAndSync(); }
                else if (idx == 0 && editing.Mode != SkinV2Mode.Recolor) { PushUndo(); editing.Mode = SkinV2Mode.Recolor; RecompileAndSync(); }
                else SyncTierVisibility();
            };
            tierTabs.Add(tb);
            tg.Children.Add(tb);
        }
        tierBar.Child = tg;
        DockPanel.SetDock(tierBar, Dock.Top);
        dp.Children.Add(tierBar);

        ScrollViewer sv = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
        };
        StackPanel body = new StackPanel();

        UIElement p0 = BuildOfficialTierPanel();
        UIElement p1 = BuildPresetsTierPanel();
        UIElement p2 = BuildPartsTierPanel();
        tierPanels.Add(p0); tierPanels.Add(p1); tierPanels.Add(p2);
        body.Children.Add(p0);
        body.Children.Add(p1);
        body.Children.Add(p2);
        body.Children.Add(BuildPaletteAndPupilCard());

        sv.Content = body;
        dp.Children.Add(sv);
        wrap.Child = dp;
        return wrap;
    }

    private UIElement BuildRightTuningPane()
    {
        Border wrap = new Border { Padding = new Thickness(11, 10, 12, 10) };
        DockPanel dp = new DockPanel { LastChildFill = true };

        UIElement tabHdr = BuildRightTabHeader();
        DockPanel.SetDock(tabHdr, Dock.Top);
        dp.Children.Add(tabHdr);

        ScrollViewer sv = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
        };
        Grid tabHost = new Grid { Margin = new Thickness(1, 0, 2, 2) };

        StackPanel basicBody = new StackPanel();
        basicBody.Children.Add(BuildAccessoriesCard());
        basicBody.Children.Add(BuildSlidersCard());
        basicBody.Children.Add(BuildRandomLockBar());
        rightTabBasicPanel = basicBody;

        rightTabAdvancedPanel = BuildAdvancedTabPanel();

        tabHost.Children.Add(rightTabBasicPanel);
        tabHost.Children.Add(rightTabAdvancedPanel);
        sv.Content = tabHost;
        dp.Children.Add(sv);
        wrap.Child = dp;

        SwitchRightPaneTab(0);
        return wrap;
    }

    private UIElement BuildOfficialTierPanel()
    {
        UniformGrid grid = new UniformGrid { Columns = 4 };
        var cats = new[]
        {
            new { S = CatStyle.PhotoTabby, N = "银虎斑缅因" },
            new { S = CatStyle.Wednesday, N = "星期三" },
            new { S = CatStyle.Ginger, N = "奶油橘猫" },
            new { S = CatStyle.JapaneseBobtail, N = "短尾三花" },
            new { S = CatStyle.Coffee, N = "简州猫" },
            new { S = CatStyle.SilverShaded, N = "银渐层" },
            new { S = CatStyle.Siamese, N = "暹罗猫" },
            new { S = CatStyle.AmericanShorthair, N = "美短" }
        };
        for (int i = 0; i < cats.Length; ++i)
        {
            CatStyle st = cats[i].S;
            string nm = cats[i].N;
            Border b = new Border
            {
                Margin = new Thickness(2.5), Padding = new Thickness(4, 6.5, 4, 6.5),
                CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1),
                Background = ItemBg, BorderBrush = CardBorder, Cursor = Cursors.Hand, SnapsToDevicePixels = true,
                Child = new TextBlock { Text = nm, FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = TextPrimary, HorizontalAlignment = HorizontalAlignment.Center }
            };
            b.MouseLeftButtonUp += delegate
            {
                PushUndo();
                string keepId = editing.Id;
                editing = CatSkinV2Data.FromOfficial(st);
                editing.Id = keepId;
                RecompileAndSync();
            };
            officialBtns.Add(new KeyValuePair<CatStyle, Border>(st, b));
            grid.Children.Add(b);
        }
        return MakeCard("选择官方基底猫", "8 只内置猫原版花纹", grid);
    }

    private UIElement BuildPresetsTierPanel()
    {
        UniformGrid grid = new UniformGrid { Columns = 2 };
        var presets = new[]
        {
            new { K = "cream_wednesday", N = "奶油蓝眼星期三" },
            new { K = "sakura_siamese", N = "樱花粉重点暹罗" },
            new { K = "ginger_mainecoon", N = "红金经典缅因" },
            new { K = "star_ragdoll", N = "星夜异瞳布偶" },
            new { K = "peach_fold", N = "甜心桃桃折耳" },
            new { K = "night_moon", N = "暗夜月神猫" }
        };
        for (int i = 0; i < presets.Length; ++i)
        {
            string key = presets[i].K;
            string nm = presets[i].N;
            Border b = new Border
            {
                Margin = new Thickness(2.5), Padding = new Thickness(6, 7.5, 6, 7.5),
                CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1),
                Background = ItemBg, BorderBrush = CardBorder, Cursor = Cursors.Hand, SnapsToDevicePixels = true,
                Child = new TextBlock { Text = nm, FontSize = 11.2, FontWeight = FontWeights.SemiBold, Foreground = TextPrimary, HorizontalAlignment = HorizontalAlignment.Center }
            };
            b.MouseEnter += delegate { b.Background = CreamUi.HoverBg; };
            b.MouseLeave += delegate { b.Background = ItemBg; };
            b.MouseLeftButtonUp += delegate
            {
                PushUndo();
                string keepId = editing.Id;
                editing = CatSkinV2Data.FromPreset(key);
                editing.Id = keepId;
                RecompileAndSync();
                ShowToast("已载入预设「" + nm + "」");
            };
            grid.Children.Add(b);
        }
        return MakeCard("一键创意预设", "含三槽配饰搭配", grid);
    }

    private UIElement BuildPartsTierPanel()
    {
        UniformGrid g = new UniformGrid { Columns = 2 };
        cbHead = AddEnumDropdown(g, "头型", new[] { "标准圆润", "圆滚英短", "缅因狮脸" }, typeof(SkinV2HeadShape), delegate(object v) { editing.HeadShape = (SkinV2HeadShape)v; });
        cbBody = AddEnumDropdown(g, "体型", new[] { "标准修长", "圆滚英短", "缅因壮硕", "长毛蓬松" }, typeof(SkinV2BodyShape), delegate(object v) { editing.BodyShape = (SkinV2BodyShape)v; });
        cbEarL = AddEnumDropdown(g, "左耳", new[] { "经典立耳", "猞猁耳簇", "软萌折耳", "圆润短耳" }, typeof(SkinV2EarShape), delegate(object v) { editing.EarLeft = (SkinV2EarShape)v; });
        cbEarR = AddEnumDropdown(g, "右耳", new[] { "经典立耳", "猞猁耳簇", "软萌折耳", "圆润短耳" }, typeof(SkinV2EarShape), delegate(object v) { editing.EarRight = (SkinV2EarShape)v; });
        cbTail = AddEnumDropdown(g, "尾型", new[] { "细长柔韧", "缅因大羽尾", "粗毛绒尾", "短尾毛球" }, typeof(SkinV2TailShape), delegate(object v) { editing.TailShape = (SkinV2TailShape)v; });
        cbFacePat = AddEnumDropdown(g, "脸纹", new[] { "无", "美短虎斑", "布偶开脸", "蓝白正八", "简州面具", "虎斑M", "暹罗重点", "燕尾服", "三花斑", "奶牛斑", "玳瑁斑" }, typeof(SkinFacePattern), delegate(object v) { editing.FacePattern = (SkinFacePattern)v; });
        cbBodyPat = AddEnumDropdown(g, "身纹", new[] { "纯色", "侧肋条纹", "美短旋涡", "豹纹斑点", "三花斑块", "披风背纹", "奶牛大斑", "鱼骨虎斑", "玳瑁泼墨", "双肩披肩" }, typeof(SkinBodyPattern), delegate(object v) { editing.BodyPattern = (SkinBodyPattern)v; });
        cbBelly = AddEnumDropdown(g, "胸腹", new[] { "无", "小围兜", "全白肚", "毛绒围脖", "爱心胸毛", "虎斑白肚", "燕尾V领", "小领带胸", "星胸毛", "下腹白" }, typeof(SkinBellyStyle), delegate(object v) { editing.BellyStyle = (SkinBellyStyle)v; });
        cbPaw = AddEnumDropdown(g, "爪袜", new[] { "同底色", "小奶袜", "长筒靴", "虎斑护腕", "暹罗黑爪" }, typeof(SkinPawStyle), delegate(object v) { editing.PawStyle = (SkinPawStyle)v; });
        cbTailPat = AddEnumDropdown(g, "尾纹", new[] { "纯色", "虎斑环纹", "白尾尖", "黑尾尖", "粗毛绒", "短尾球" }, typeof(SkinTailStyle), delegate(object v) { editing.TailPattern = (SkinTailStyle)v; });

        StackPanel wrap = new StackPanel();
        wrap.Children.Add(g);
        StackPanel chks = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(3, 7, 0, 1) };
        chkRuff = new CreamCheckBox("狮鬃大围脖") { Margin = new Thickness(0, 0, 16, 0) };
        chkRuff.Changed += delegate { if (syncing) return; PushUndo(); editing.ShowRuff = chkRuff.IsChecked; RecompileAndSync(); };
        chkDarkEarTips = new CreamCheckBox("深色耳尖簇");
        chkDarkEarTips.Changed += delegate { if (syncing) return; PushUndo(); editing.DarkEarTips = chkDarkEarTips.IsChecked; RecompileAndSync(); };
        chks.Children.Add(chkRuff);
        chks.Children.Add(chkDarkEarTips);
        wrap.Children.Add(chks);

        return MakeCard("部位自由拆解", "独立双耳深插 9px 零裂隙", wrap);
    }

    private UIElement BuildPaletteAndPupilCard()
    {
        StackPanel inner = new StackPanel();

        WrapPanel sw = new WrapPanel { Margin = new Thickness(0, 0, 0, 5) };
        sw.Children.Add(MakeSwatchButton("fur", "底毛", delegate(string hex) { editing.FurColor = hex; if (!editing.HeteroEars) { editing.EarLeftColor = hex; editing.EarRightColor = hex; } }));
        sw.Children.Add(MakeSwatchButton("accent", "花纹", delegate(string hex) { editing.AccentColor = hex; }));
        sw.Children.Add(MakeSwatchButton("muzzle", "嘴套/脸白", delegate(string hex) { editing.MuzzleColor = hex; }));
        sw.Children.Add(MakeSwatchButton("ruff", "狮鬃围脖", delegate(string hex) { editing.RuffColor = hex; }));
        sw.Children.Add(MakeSwatchButton("belly", "胸腹/白肚", delegate(string hex) { editing.BellyColor = hex; }));
        sw.Children.Add(MakeSwatchButton("paw", "爪袜", delegate(string hex) { editing.PawColor = hex; }));
        sw.Children.Add(MakeSwatchButton("eyeL", "瞳色/左瞳", delegate(string hex) { editing.LeftEyeColor = hex; if (!editing.Heterochromia) editing.RightEyeColor = hex; }));
        rightEyeSwatchWrap = MakeSwatchButton("eyeR", "右瞳", delegate(string hex) { editing.RightEyeColor = hex; });
        sw.Children.Add(rightEyeSwatchWrap);
        sw.Children.Add(MakeSwatchButton("earIn", "耳内", delegate(string hex) { editing.InnerEarColor = hex; }));
        sw.Children.Add(MakeSwatchButton("nose", "鼻子", delegate(string hex) { editing.NoseColor = hex; }));
        earLSwatchWrap = MakeSwatchButton("earL", "左耳色", delegate(string hex) { editing.EarLeftColor = hex; });
        earRSwatchWrap = MakeSwatchButton("earR", "右耳色", delegate(string hex) { editing.EarRightColor = hex; });
        sw.Children.Add(earLSwatchWrap);
        sw.Children.Add(earRSwatchWrap);
        inner.Children.Add(sw);

        StackPanel tRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(2, 1, 0, 8) };
        chkHetero = new CreamCheckBox("异瞳独立配色") { Margin = new Thickness(0, 0, 16, 0) };
        chkHetero.Changed += delegate
        {
            if (syncing) return;
            PushUndo();
            editing.Heterochromia = chkHetero.IsChecked;
            if (!editing.Heterochromia) editing.RightEyeColor = editing.LeftEyeColor;
            RecompileAndSync();
        };
        chkHeteroEars = new CreamCheckBox("异色双耳");
        chkHeteroEars.Changed += delegate
        {
            if (syncing) return;
            PushUndo();
            editing.HeteroEars = chkHeteroEars.IsChecked;
            if (!editing.HeteroEars) { editing.EarLeftColor = editing.FurColor; editing.EarRightColor = editing.FurColor; }
            RecompileAndSync();
        };
        tRow.Children.Add(chkHetero);
        tRow.Children.Add(chkHeteroEars);
        inner.Children.Add(tRow);

        inner.Children.Add(new TextBlock { Text = "瞳孔形态（7 款）", FontSize = 10.5, FontWeight = FontWeights.SemiBold, Foreground = TextMuted, Margin = new Thickness(2, 0, 0, 4) });
        UniformGrid pg = new UniformGrid { Columns = 7 };
        var pupils = new[]
        {
            new { P = SkinV2PupilStyle.Oval, N = "椭圆" },
            new { P = SkinV2PupilStyle.Round, N = "圆瞳" },
            new { P = SkinV2PupilStyle.Bead, N = "豆豆" },
            new { P = SkinV2PupilStyle.Slit, N = "竖瞳" },
            new { P = SkinV2PupilStyle.Star, N = "星星" },
            new { P = SkinV2PupilStyle.Heart, N = "爱心" },
            new { P = SkinV2PupilStyle.Crescent, N = "月牙" }
        };
        for (int i = 0; i < pupils.Length; ++i)
        {
            SkinV2PupilStyle ps = pupils[i].P;
            Border pb = new Border
            {
                Margin = new Thickness(1.5, 1, 1.5, 1), Padding = new Thickness(2, 5.5, 2, 5.5),
                CornerRadius = new CornerRadius(7), BorderThickness = new Thickness(1),
                Background = ItemBg, BorderBrush = CardBorder, Cursor = Cursors.Hand, SnapsToDevicePixels = true,
                Child = new TextBlock { Text = pupils[i].N, FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = TextPrimary, HorizontalAlignment = HorizontalAlignment.Center }
            };
            pb.MouseLeftButtonUp += delegate { PushUndo(); editing.PupilStyle = ps; RecompileAndSync(); };
            pupilBtns.Add(new KeyValuePair<SkinV2PupilStyle, Border>(ps, pb));
            pg.Children.Add(pb);
        }
        inner.Children.Add(pg);

        Border card = MakeCard("配色、吸色与瞳孔", "点击色块打开色盘 / 吸色", inner);
        card.Margin = new Thickness(0);
        return card;
    }

    private UIElement BuildAccessoriesCard()
    {
        StackPanel sp = new StackPanel();
        cbNeckAcc = AddAccSlotRow(sp, "颈部配饰", "accNeck",
            new[] { "无", "小领结", "金铃项圈", "暖围巾", "小领带" },
            typeof(SkinV2NeckAcc),
            delegate(object v) { editing.NeckAcc = (SkinV2NeckAcc)v; },
            delegate(string hex) { editing.NeckAccColor = hex; });
        cbHeadAcc = AddAccSlotRow(sp, "头部配饰", "accHead",
            new[] { "无", "贝雷帽", "小皇冠", "魔法帽", "耳畔发卡", "头顶橘子", "天使光环", "小恶魔角", "呆毛", "圆框眼镜" },
            typeof(SkinV2HeadAcc),
            delegate(object v) { editing.HeadAcc = (SkinV2HeadAcc)v; },
            delegate(string hex) { editing.HeadAccColor = hex; });
        cbBackAcc = AddAccSlotRow(sp, "背部配饰", "accBack",
            new[] { "无", "天使翅膀", "恶魔双翼", "英雄披风", "小书包" },
            typeof(SkinV2BackAcc),
            delegate(object v) { editing.BackAcc = (SkinV2BackAcc)v; },
            delegate(string hex) { editing.BackAccColor = hex; });
        return MakeCard("三槽独立配饰", "可同时穿戴 · 自动避让节日帽与耳机", sp);
    }

    private UIElement BuildSlidersCard()
    {
        StackPanel inner = new StackPanel();
        UniformGrid g = new UniformGrid { Columns = 2 };
        AddAdjustSlider(g, "faceW", "脸宽", 0.88, 1.16, 1.0, "0.00×", delegate(double v) { editing.Adjust.FaceWidth = v; });
        AddAdjustSlider(g, "faceH", "脸高", 0.88, 1.14, 1.0, "0.00×", delegate(double v) { editing.Adjust.FaceHeight = v; });
        AddAdjustSlider(g, "earS", "耳高", 0.80, 1.24, 1.0, "0.00×", delegate(double v) { editing.Adjust.EarScale = v; });
        AddAdjustSlider(g, "earSp", "耳距", -6.0, 6.0, 0.0, "+0.0;-0.0;0.0", delegate(double v) { editing.Adjust.EarSpread = v; });
        AddAdjustSlider(g, "eyeSz", "眼大小", 0.82, 1.18, 1.0, "0.00×", delegate(double v) { editing.Adjust.EyeSize = v; });
        AddAdjustSlider(g, "eyeSp", "眼距", -3.5, 3.5, 0.0, "+0.0;-0.0;0.0", delegate(double v) { editing.Adjust.EyeSpread = v; });
        AddAdjustSlider(g, "eyeT", "眼倾角", -10.0, 10.0, 0.0, "+0°;-0°;0°", delegate(double v) { editing.Adjust.EyeTilt = v; });
        AddAdjustSlider(g, "bodyW", "身体胖瘦", 0.88, 1.18, 1.0, "0.00×", delegate(double v) { editing.Adjust.BodyWidth = v; });
        AddAdjustSlider(g, "bodyH", "身体高矮", 0.90, 1.12, 1.0, "0.00×", delegate(double v) { editing.Adjust.BodyHeight = v; });
        AddAdjustSlider(g, "tailL", "尾巴长度", 0.78, 1.24, 1.0, "0.00×", delegate(double v) { editing.Adjust.TailLength = v; });
        AddAdjustSlider(g, "tailT", "尾巴粗细", 0.78, 1.28, 1.0, "0.00×", delegate(double v) { editing.Adjust.TailThick = v; });
        AddAdjustSlider(g, "ruffS", "围脖蓬松", 0.75, 1.28, 1.0, "0.00×", delegate(double v) { editing.Adjust.RuffScale = v; });
        inner.Children.Add(g);

        Border resetBtn = MakeSmallButton("全部微调归零", delegate
        {
            PushUndo();
            editing.Adjust.Reset();
            RecompileAndSync();
            ShowToast("12 项微调已归零");
        });
        resetBtn.HorizontalAlignment = HorizontalAlignment.Right;
        resetBtn.Margin = new Thickness(0, 6, 0, 0);
        inner.Children.Add(resetBtn);

        Border card = MakeCard("12 项体型与五官微调", "双击任意滑块复位", inner);
        card.Margin = new Thickness(0);
        return card;
    }

    private void BuildColorPickerPopup()
    {
        colorPopup = new Popup
        {
            StaysOpen = false,
            Placement = PlacementMode.Bottom,
            AllowsTransparency = true
        };
        Border card = new Border
        {
            Width = 250, Background = CardBg, BorderBrush = CreamUi.B(0xD8CBB4), BorderThickness = new Thickness(1.2),
            CornerRadius = new CornerRadius(11), Padding = new Thickness(10), Margin = new Thickness(0, 4, 0, 2),
            SnapsToDevicePixels = true
        };
        StackPanel sp = new StackPanel();
        sp.Children.Add(new TextBlock { Text = "选择颜色或屏幕吸色", FontSize = 11.5, FontWeight = FontWeights.Bold, Foreground = TextPrimary, Margin = new Thickness(0, 0, 0, 6) });

        string[] quick = new[]
        {
            "#1E1D20", "#4C515A", "#868E98", "#B4BAC2", "#E4E7EC", "#FAF7F2",
            "#DF8B42", "#C26F38", "#F0B870", "#BD8952", "#634328", "#E7D9C6",
            "#72C65A", "#64B4F2", "#EBB838", "#E25464", "#D87898", "#7458B8"
        };
        UniformGrid qg = new UniformGrid { Columns = 6, Margin = new Thickness(0, 0, 0, 8) };
        for (int i = 0; i < quick.Length; ++i)
        {
            string hex = quick[i];
            Border qb = new Border
            {
                Height = 22, Margin = new Thickness(2), CornerRadius = new CornerRadius(6),
                Background = new SolidColorBrush(CatSkinData.ParseHex(hex, Colors.Gray)),
                BorderBrush = CreamUi.B(0xCFC4B0), BorderThickness = new Thickness(1), Cursor = Cursors.Hand, SnapsToDevicePixels = true
            };
            qb.MouseLeftButtonUp += delegate { ApplyPickedColor(hex); };
            qg.Children.Add(qb);
        }
        sp.Children.Add(qg);

        DockPanel row = new DockPanel { LastChildFill = true };
        popupPreviewDot = new Border { Width = 24, Height = 24, CornerRadius = new CornerRadius(12), BorderBrush = CardBorder, BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 6, 0) };
        DockPanel.SetDock(popupPreviewDot, Dock.Left);
        row.Children.Add(popupPreviewDot);

        Border eyeBtn = MakeSmallButton("屏幕吸色", delegate
        {
            colorPopup.IsOpen = false;
            PickColorFromScreen();
        });
        eyeBtn.Margin = new Thickness(6, 0, 0, 0);
        DockPanel.SetDock(eyeBtn, Dock.Right);
        row.Children.Add(eyeBtn);

        popupHexBox = new TextBox { FontSize = 11.5 };
        popupHexBox.KeyDown += delegate(object s, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) { ApplyPickedColor(popupHexBox.Text); colorPopup.IsOpen = false; }
        };
        row.Children.Add(CreamUi.WrapCreamTextBox(popupHexBox, 26, 7));
        sp.Children.Add(row);

        UniformGrid bottomPickers = new UniformGrid { Columns = 2, Margin = new Thickness(0, 8, 0, 0) };
        Border imgBtn = MakeSmallButton("从图片取色", delegate
        {
            colorPopup.IsOpen = false;
            PickColorFromImage();
        });
        imgBtn.Margin = new Thickness(0, 0, 3, 0);
        bottomPickers.Children.Add(imgBtn);

        Border fullBtn = MakeSmallButton("系统调色盘", delegate
        {
            colorPopup.IsOpen = false;
            using (Forms.ColorDialog dlg = new Forms.ColorDialog { FullOpen = true })
            {
                Color cur = CatSkinData.ParseHex(popupHexBox.Text, Colors.Gray);
                dlg.Color = Drawing.Color.FromArgb(cur.R, cur.G, cur.B);
                if (dlg.ShowDialog() == Forms.DialogResult.OK)
                {
                    ApplyPickedColor(string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}", dlg.Color.R, dlg.Color.G, dlg.Color.B));
                }
            }
        });
        fullBtn.Margin = new Thickness(3, 0, 0, 0);
        bottomPickers.Children.Add(fullBtn);
        sp.Children.Add(bottomPickers);

        card.Child = sp;
        colorPopup.Child = card;
    }

    private void PickColorFromImage()
    {
        Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog
        {
            Title = "选择参考图片进行取色",
            Filter = "图片文件 (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
        };
        if (dlg.ShowDialog(this) != true) return;
        try
        {
            ImageColorPickerDialog picker = new ImageColorPickerDialog(this, dlg.FileName);
            if (picker.ShowDialog() == true && !string.IsNullOrEmpty(picker.PickedHex))
            {
                ApplyPickedColor(picker.PickedHex);
                ShowToast("已从图片取色 " + picker.PickedHex);
            }
        }
        catch (Exception ex)
        {
            ShowToast("打开图片失败：" + ex.Message);
        }
    }

    private void PickColorFromScreen()
    {
        Window overlay = new Window
        {
            WindowStyle = WindowStyle.None,
            AllowsTransparency = true,
            Background = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0)),
            Left = SystemParameters.VirtualScreenLeft,
            Top = SystemParameters.VirtualScreenTop,
            Width = SystemParameters.VirtualScreenWidth,
            Height = SystemParameters.VirtualScreenHeight,
            Topmost = true,
            ShowInTaskbar = false,
            Cursor = Cursors.Cross
        };
        overlay.MouseLeftButtonDown += delegate
        {
            try
            {
                Drawing.Point pt = Forms.Control.MousePosition;
                using (Drawing.Bitmap bmp = new Drawing.Bitmap(1, 1))
                using (Drawing.Graphics g = Drawing.Graphics.FromImage(bmp))
                {
                    g.CopyFromScreen(pt.X, pt.Y, 0, 0, new Drawing.Size(1, 1));
                    Drawing.Color c = bmp.GetPixel(0, 0);
                    string hex = string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B);
                    ApplyPickedColor(hex);
                }
            }
            catch { }
            overlay.Close();
        };
        overlay.KeyDown += delegate(object s, KeyEventArgs e) { if (e.Key == Key.Escape) overlay.Close(); };
        overlay.ShowDialog();
    }

    private void ApplyPickedColor(string rawHex)
    {
        if (activeColorSetter == null) return;
        string hex = CatSkinData.NormalizeHex(rawHex, "#B4BAC2");
        PushUndo();
        activeColorSetter(hex);
        if (popupHexBox != null) popupHexBox.Text = hex;
        if (popupPreviewDot != null) popupPreviewDot.Background = new SolidColorBrush(CatSkinData.ParseHex(hex, Colors.Gray));
        RecompileAndSync();
    }

    private void RecompileAndSync()
    {
        editing.Adjust.ClampAll();
        compiled = new CompiledSkinV2(editing);
        stageHost.Skin = compiled;
        stageHost.InvalidateVisual();

        syncing = true;
        try
        {
            nameBox.Text = editing.Name ?? "";
            modeBadge.Text = editing.Mode == SkinV2Mode.Recolor ? "官方换色" : "从零捏猫";
            lowContrastPill.Visibility = SkinV2Store.IsLowContrast(editing) ? Visibility.Visible : Visibility.Collapsed;
            SyncTierVisibility();
            UpdateUndoButtons();

            for (int i = 0; i < officialBtns.Count; ++i)
            {
                bool on = editing.Mode == SkinV2Mode.Recolor && officialBtns[i].Key == editing.BaseCat;
                officialBtns[i].Value.Background = on ? ActiveBg : ItemBg;
                officialBtns[i].Value.BorderBrush = on ? ActiveBorder : CardBorder;
            }
            for (int i = 0; i < pupilBtns.Count; ++i)
            {
                bool on = pupilBtns[i].Key == editing.PupilStyle;
                pupilBtns[i].Value.Background = on ? ActiveBg : ItemBg;
                pupilBtns[i].Value.BorderBrush = on ? ActiveBorder : CardBorder;
            }
            for (int i = 0; i < poseBtns.Count; ++i)
            {
                bool on = poseBtns[i].Key == stageHost.Pose;
                poseBtns[i].Value.Background = on ? ActiveBg : ItemBg;
                poseBtns[i].Value.BorderBrush = on ? ActiveBorder : CardBorder;
            }
            for (int i = 0; i < bgBtns.Count; ++i)
            {
                bool on = bgBtns[i].Key == stageBg;
                bgBtns[i].Value.Background = on ? CardBg : Brushes.Transparent;
                bgBtns[i].Value.BorderBrush = on ? CreamUi.B(0xE2C488) : Brushes.Transparent;
            }

            SetSwatch("fur", editing.FurColor);
            SetSwatch("accent", editing.AccentColor);
            SetSwatch("muzzle", editing.MuzzleColor);
            SetSwatch("ruff", editing.RuffColor);
            SetSwatch("belly", editing.BellyColor);
            SetSwatch("paw", editing.PawColor);
            SetSwatch("eyeL", editing.LeftEyeColor);
            SetSwatch("eyeR", editing.RightEyeColor);
            SetSwatch("earIn", editing.InnerEarColor);
            SetSwatch("nose", editing.NoseColor);
            SetSwatch("earL", editing.EarLeftColor);
            SetSwatch("earR", editing.EarRightColor);
            SetSwatch("accNeck", editing.NeckAccColor);
            SetSwatch("accHead", editing.HeadAccColor);
            SetSwatch("accBack", editing.BackAccColor);

            chkHetero.IsChecked = editing.Heterochromia;
            rightEyeSwatchWrap.Visibility = editing.Heterochromia ? Visibility.Visible : Visibility.Collapsed;
            chkHeteroEars.IsChecked = editing.HeteroEars;
            earLSwatchWrap.Visibility = editing.HeteroEars ? Visibility.Visible : Visibility.Collapsed;
            earRSwatchWrap.Visibility = editing.HeteroEars ? Visibility.Visible : Visibility.Collapsed;
            chkRuff.IsChecked = editing.ShowRuff;
            chkDarkEarTips.IsChecked = editing.DarkEarTips;

            cbHead.SelectedIndex = (int)editing.HeadShape;
            cbBody.SelectedIndex = (int)editing.BodyShape;
            cbEarL.SelectedIndex = (int)editing.EarLeft;
            cbEarR.SelectedIndex = (int)editing.EarRight;
            cbTail.SelectedIndex = (int)editing.TailShape;
            cbFacePat.SelectedIndex = (int)editing.FacePattern;
            cbBodyPat.SelectedIndex = (int)editing.BodyPattern;
            cbBelly.SelectedIndex = (int)editing.BellyStyle;
            cbPaw.SelectedIndex = (int)editing.PawStyle;
            cbTailPat.SelectedIndex = (int)editing.TailPattern;
            cbNeckAcc.SelectedIndex = (int)editing.NeckAcc;
            cbHeadAcc.SelectedIndex = (int)editing.HeadAcc;
            cbBackAcc.SelectedIndex = (int)editing.BackAcc;

            SetSlider("faceW", editing.Adjust.FaceWidth, "0.00×");
            SetSlider("faceH", editing.Adjust.FaceHeight, "0.00×");
            SetSlider("earS", editing.Adjust.EarScale, "0.00×");
            SetSlider("earSp", editing.Adjust.EarSpread, "+0.0;-0.0;0.0");
            SetSlider("eyeSz", editing.Adjust.EyeSize, "0.00×");
            SetSlider("eyeSp", editing.Adjust.EyeSpread, "+0.0;-0.0;0.0");
            SetSlider("eyeT", editing.Adjust.EyeTilt, "+0°;-0°;0°");
            SetSlider("bodyW", editing.Adjust.BodyWidth, "0.00×");
            SetSlider("bodyH", editing.Adjust.BodyHeight, "0.00×");
            SetSlider("tailL", editing.Adjust.TailLength, "0.00×");
            SetSlider("tailT", editing.Adjust.TailThick, "0.00×");
            SetSlider("ruffS", editing.Adjust.RuffScale, "0.00×");

            SyncAdvancedControls();
        }
        finally { syncing = false; }
    }

    private void SyncTierVisibility()
    {
        for (int i = 0; i < tierTabs.Count; ++i)
        {
            bool on = i == activeTier;
            tierTabs[i].Background = on ? CardBg : Brushes.Transparent;
            tierTabs[i].BorderBrush = on ? ActiveBorder : Brushes.Transparent;
            ((TextBlock)tierTabs[i].Child).Foreground = on ? TextAmber : TextMuted;
            tierPanels[i].Visibility = on ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    // Save / Save as New / Export / Backup / Import actions (non-blocking top-bar toast feedback!)
    private void SaveAndApply()
    {
        if (string.IsNullOrWhiteSpace(editing.Name)) editing.Name = "我的小猫";
        bool isNew = string.IsNullOrWhiteSpace(editing.Id) || SkinV2Store.FindById(editing.Id) == null;
        if (string.IsNullOrWhiteSpace(editing.Id)) editing.Id = CatSkinV2Data.NewId();
        SkinV2Store.Save(editing);
        SkinV2Store.ClearDraft();
        dirty = false;
        if (onSavedAndApplied != null) onSavedAndApplied(editing.Clone());
        if (onLibraryChanged != null) onLibraryChanged();
        ShowToast(isNew ? ("已保存新皮肤「" + editing.Name + "」并应用") : ("已更新皮肤「" + editing.Name + "」并应用"));
    }

    private void SaveAsNewSkin()
    {
        string baseName = string.IsNullOrWhiteSpace(editing.Name) ? "我的小猫" : editing.Name.Trim();
        // Only append suffix if an existing skin in the library already uses the exact same name
        List<CatSkinV2Data> existing = SkinV2Store.LoadAll();
        bool dupName = false;
        for (int i = 0; i < existing.Count; ++i)
        {
            if (string.Equals((existing[i].Name ?? "").Trim(), baseName, StringComparison.OrdinalIgnoreCase))
            {
                dupName = true;
                break;
            }
        }
        editing.Id = CatSkinV2Data.NewId();
        if (dupName && !baseName.EndsWith(" 副本", StringComparison.Ordinal))
            editing.Name = baseName.Length > 20 ? baseName.Substring(0, 20) + " 副本" : (baseName + " 副本");
        else
            editing.Name = baseName;

        SkinV2Store.Save(editing);
        SkinV2Store.ClearDraft();
        dirty = false;
        if (onSavedAndApplied != null) onSavedAndApplied(editing.Clone());
        if (onLibraryChanged != null) onLibraryChanged();
        RecompileAndSync();
        ShowToast("已存为新皮肤「" + editing.Name + "」并应用");
    }

    private void ExportSingleSkin()
    {
        Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog
        {
            Title = "导出 2.0 皮肤文件",
            Filter = "皮肤工坊 2.0 文件 (*.catskin2)|*.catskin2",
            FileName = (string.IsNullOrWhiteSpace(editing.Name) ? "my-cat" : editing.Name.Trim()) + ".catskin2"
        };
        if (dlg.ShowDialog(this) == true)
        {
            try
            {
                SkinV2Store.SaveToFile(editing, dlg.FileName);
                ShowToast("已导出 " + System.IO.Path.GetFileName(dlg.FileName));
            }
            catch (Exception ex) { MessageBox.Show("导出失败：" + ex.Message, "导出失败", MessageBoxButton.OK, MessageBoxImage.Warning); }
        }
    }

    private void ExportCatPack()
    {
        List<CatSkinV2Data> all = SkinV2Store.LoadAll();
        if (all.Count == 0) { ShowToast("当前皮肤库为空，请先保存一套皮肤"); return; }
        Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog
        {
            Title = "打包备份全部 2.0 皮肤",
            Filter = "皮肤合集包 (*.catpack)|*.catpack",
            FileName = "catnesday-skins-" + DateTime.Now.ToString("yyyyMMdd") + ".catpack"
        };
        if (dlg.ShowDialog(this) == true)
        {
            try
            {
                int n = SkinV2Store.ExportPack(dlg.FileName, all);
                ShowToast("已打包备份 " + n + " 套皮肤 (.catpack)");
            }
            catch (Exception ex) { MessageBox.Show("备份失败：" + ex.Message, "备份失败", MessageBoxButton.OK, MessageBoxImage.Warning); }
        }
    }

    private void ImportSkinOrPack()
    {
        WorkshopImportDialog dlg = new WorkshopImportDialog(this);
        if (dlg.ShowDialog() != true || dlg.ImportedSkins == null || dlg.ImportedSkins.Count == 0) return;
        int saved = 0;
        for (int i = 0; i < dlg.ImportedSkins.Count; ++i)
        {
            if (SkinV2Store.Save(dlg.ImportedSkins[i])) saved++;
        }
        if (dlg.ImportedSkins.Count == 1)
        {
            LoadSkin(dlg.ImportedSkins[0]);
            if (onLibraryChanged != null) onLibraryChanged();
            ShowToast("已导入并载入「" + dlg.ImportedSkins[0].Name + "」");
        }
        else
        {
            if (onLibraryChanged != null) onLibraryChanged();
            ShowToast("已批量导入 " + saved + " 套皮肤到皮肤库");
        }
    }

    // Small UI builder helpers
    private void AddPoseBtn(Panel parent, StagePose pose, string label)
    {
        Border b = new Border
        {
            Margin = new Thickness(2.5, 1, 2.5, 1), Padding = new Thickness(3, 5, 3, 5),
            CornerRadius = new CornerRadius(7), BorderThickness = new Thickness(1),
            Background = ItemBg, BorderBrush = CardBorder, Cursor = Cursors.Hand, SnapsToDevicePixels = true,
            Child = new TextBlock { Text = label, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = TextPrimary, HorizontalAlignment = HorizontalAlignment.Center }
        };
        b.MouseLeftButtonUp += delegate
        {
            stageHost.Pose = pose;
            if (pose != StagePose.Idle && canvasTool != CanvasToolMode.View)
            {
                canvasTool = CanvasToolMode.View;
                stageHost.Cursor = Cursors.Arrow;
                SyncAnimTimerState();
            }
            RecompileAndSync();
        };
        poseBtns.Add(new KeyValuePair<StagePose, Border>(pose, b));
        parent.Children.Add(b);
    }

    private void AddBgBtn(StackPanel parent, StageBgKind bg, string label)
    {
        Border b = new Border
        {
            Padding = new Thickness(8, 2.5, 8, 2.5), Margin = new Thickness(1),
            CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1), BorderBrush = Brushes.Transparent,
            Cursor = Cursors.Hand, SnapsToDevicePixels = true,
            Child = new TextBlock { Text = label, FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = TextPrimary }
        };
        b.MouseLeftButtonUp += delegate
        {
            stageBg = bg;
            stageBorder.Background = bg == StageBgKind.Dark ? DarkStageBg : (bg == StageBgKind.Checker ? MakeCheckerBrush() : MakeLightStageBrush());
            RecompileAndSync();
        };
        bgBtns.Add(new KeyValuePair<StageBgKind, Border>(bg, b));
        parent.Children.Add(b);
    }

    private Border MakeSwatchButton(string key, string label, Action<string> setter)
    {
        Border dot = new Border
        {
            Width = 13, Height = 13, CornerRadius = new CornerRadius(7),
            BorderBrush = CreamUi.B(0xB8AC99), BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 5, 0)
        };
        swatchDots[key] = dot;
        StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        sp.Children.Add(dot);
        sp.Children.Add(new TextBlock { Text = label, FontSize = 10.5, FontWeight = FontWeights.SemiBold, Foreground = TextPrimary });
        Border b = new Border
        {
            Margin = new Thickness(1, 1, 5, 5), Padding = new Thickness(7, 4, 8, 4),
            CornerRadius = new CornerRadius(8), Background = ItemBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1),
            Cursor = Cursors.Hand, SnapsToDevicePixels = true, Child = sp
        };
        b.MouseEnter += delegate { b.Background = CreamUi.HoverBg; };
        b.MouseLeave += delegate { b.Background = ItemBg; };
        b.MouseLeftButtonUp += delegate
        {
            activeColorKey = key;
            activeColorSetter = setter;
            string curHex = GetCurrentColorHex(key);
            popupHexBox.Text = curHex;
            popupPreviewDot.Background = new SolidColorBrush(CatSkinData.ParseHex(curHex, Colors.Gray));
            colorPopup.PlacementTarget = b;
            colorPopup.IsOpen = true;
        };
        return b;
    }

    private string GetCurrentColorHex(string key)
    {
        switch (key)
        {
            case "fur": return editing.FurColor;
            case "accent": return editing.AccentColor;
            case "muzzle": return editing.MuzzleColor;
            case "ruff": return editing.RuffColor;
            case "belly": return editing.BellyColor;
            case "paw": return editing.PawColor;
            case "eyeL": return editing.LeftEyeColor;
            case "eyeR": return editing.RightEyeColor;
            case "earIn": return editing.InnerEarColor;
            case "nose": return editing.NoseColor;
            case "earL": return editing.EarLeftColor;
            case "earR": return editing.EarRightColor;
            case "accNeck": return editing.NeckAccColor;
            case "accHead": return editing.HeadAccColor;
            case "accBack": return editing.BackAccColor;
            default: return "#B4BAC2";
        }
    }

    private void SetSwatch(string key, string hex)
    {
        Border dot;
        if (swatchDots.TryGetValue(key, out dot))
            dot.Background = new SolidColorBrush(CatSkinData.ParseHex(hex, Colors.Gray));
    }

    private CreamDropdown AddEnumDropdown(Panel parent, string label, string[] labels, Type enumType, Action<object> setter)
    {
        StackPanel sp = new StackPanel { Margin = new Thickness(3, 2, 3, 4) };
        sp.Children.Add(new TextBlock { Text = label, FontSize = 10.5, FontWeight = FontWeights.SemiBold, Foreground = TextMuted, Margin = new Thickness(1, 0, 0, 2.5) });
        CreamDropdown dd = new CreamDropdown(labels);
        Array vals = Enum.GetValues(enumType);
        dd.SelectionChanged += delegate
        {
            if (syncing || dd.SelectedIndex < 0 || dd.SelectedIndex >= vals.Length) return;
            PushUndo();
            editing.Mode = SkinV2Mode.Build;
            setter(vals.GetValue(dd.SelectedIndex));
            RecompileAndSync();
        };
        allDropdowns.Add(dd);
        sp.Children.Add(dd);
        parent.Children.Add(sp);
        return dd;
    }

    private CreamDropdown AddAccSlotRow(Panel parent, string label, string colorKey, string[] labels, Type enumType, Action<object> setter, Action<string> colorSetter)
    {
        Grid row = new Grid { Margin = new Thickness(0, 2, 0, 4) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(60) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(28) });

        TextBlock tl = new TextBlock { Text = label, FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = TextPrimary, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(tl, 0);
        row.Children.Add(tl);

        CreamDropdown dd = new CreamDropdown(labels);
        Array vals = Enum.GetValues(enumType);
        dd.SelectionChanged += delegate
        {
            if (syncing || dd.SelectedIndex < 0 || dd.SelectedIndex >= vals.Length) return;
            PushUndo();
            setter(vals.GetValue(dd.SelectedIndex));
            RecompileAndSync();
        };
        allDropdowns.Add(dd);
        Grid.SetColumn(dd, 1);
        row.Children.Add(dd);

        Border cdot = new Border
        {
            Width = 20, Height = 20, CornerRadius = new CornerRadius(10),
            BorderBrush = CreamUi.B(0xB8AC99), BorderThickness = new Thickness(1.2),
            HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center,
            Cursor = Cursors.Hand, ToolTip = "点击修改" + label + "颜色", SnapsToDevicePixels = true
        };
        swatchDots[colorKey] = cdot;
        cdot.MouseLeftButtonUp += delegate
        {
            activeColorKey = colorKey;
            activeColorSetter = colorSetter;
            string curHex = GetCurrentColorHex(colorKey);
            popupHexBox.Text = curHex;
            popupPreviewDot.Background = new SolidColorBrush(CatSkinData.ParseHex(curHex, Colors.Gray));
            colorPopup.PlacementTarget = cdot;
            colorPopup.IsOpen = true;
        };
        Grid.SetColumn(cdot, 2);
        row.Children.Add(cdot);

        parent.Children.Add(row);
        return dd;
    }

    private void AddAdjustSlider(Panel parent, string key, string label, double min, double max, double defVal, string fmt, Action<double> setter)
    {
        StackPanel sp = new StackPanel { Margin = new Thickness(4, 2, 4, 4) };
        DockPanel hdr = new DockPanel { Margin = new Thickness(0, 0, 0, 1) };
        TextBlock tl = new TextBlock { Text = label, FontSize = 10.5, FontWeight = FontWeights.SemiBold, Foreground = TextMuted };
        TextBlock tv = new TextBlock { Text = defVal.ToString(fmt, CultureInfo.InvariantCulture), FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = TextPrimary, HorizontalAlignment = HorizontalAlignment.Right };
        DockPanel.SetDock(tl, Dock.Left);
        hdr.Children.Add(tl);
        hdr.Children.Add(tv);
        sp.Children.Add(hdr);

        Slider sl = new Slider
        {
            Minimum = min, Maximum = max, Value = defVal,
            SmallChange = (max - min) / 40.0, LargeChange = (max - min) / 10.0,
            IsMoveToPointEnabled = true, Cursor = Cursors.Hand,
            Style = CreamUi.GetCreamSliderStyle()
        };
        bool pushedDrag = false;
        sl.PreviewMouseLeftButtonDown += delegate { pushedDrag = false; };
        sl.MouseDoubleClick += delegate { PushUndo(); setter(defVal); RecompileAndSync(); };
        sl.ValueChanged += delegate
        {
            if (syncing) return;
            if (!pushedDrag) { PushUndo(); pushedDrag = true; }
            setter(sl.Value);
            tv.Text = sl.Value.ToString(fmt, CultureInfo.InvariantCulture);
            if (compiled != null) compiled.SyncAdjustFrom(editing);
            else { compiled = new CompiledSkinV2(editing); stageHost.Skin = compiled; }
            stageHost.InvalidateVisual();
        };
        sliderMap[key] = sl;
        sliderValMap[key] = tv;
        sp.Children.Add(sl);
        parent.Children.Add(sp);
    }

    private void SetSlider(string key, double val, string fmt)
    {
        Slider sl; TextBlock tv;
        if (sliderMap.TryGetValue(key, out sl)) sl.Value = val;
        if (sliderValMap.TryGetValue(key, out tv)) tv.Text = val.ToString(fmt, CultureInfo.InvariantCulture);
    }

    private static Border MakeCard(string title, string sub, UIElement content)
    {
        Border card = new Border
        {
            Background = CardBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(11), Padding = new Thickness(10, 8, 10, 9), Margin = new Thickness(0, 0, 0, 8),
            SnapsToDevicePixels = true
        };
        StackPanel sp = new StackPanel();
        DockPanel hdr = new DockPanel { Margin = new Thickness(1, 0, 1, 6) };
        TextBlock t = new TextBlock { Text = title, FontSize = 11.8, FontWeight = FontWeights.Bold, Foreground = TextPrimary };
        TextBlock s = new TextBlock { Text = sub, FontSize = 10, Foreground = TextMuted, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
        DockPanel.SetDock(t, Dock.Left);
        hdr.Children.Add(t);
        hdr.Children.Add(s);
        sp.Children.Add(hdr);
        sp.Children.Add(content);
        card.Child = sp;
        return card;
    }

    private static Border MakeTopButton(string text, bool primary, Action onClick)
    {
        Brush normalBg = primary ? (Brush)CreamUi.Grad(0xFFCA52, 0xF0A019) : CardBg;
        Brush hoverBg = primary ? (Brush)CreamUi.Grad(0xFFD670, 0xF5AE28) : CreamUi.HoverBg;
        Border b = new Border
        {
            Margin = new Thickness(4, 1, 0, 1), Padding = new Thickness(10, 4.5, 10, 4.5),
            CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1), Cursor = Cursors.Hand,
            Background = normalBg, BorderBrush = primary ? CreamUi.B(0xDF9112) : CardBorder,
            SnapsToDevicePixels = true,
            Child = new TextBlock { Text = text, FontSize = 11.2, FontWeight = FontWeights.Bold, Foreground = primary ? CreamUi.B(0x4D2E05) : TextPrimary }
        };
        CreamUi.MakeCaptionInteractive(b);
        b.MouseEnter += delegate { b.Background = hoverBg; };
        b.MouseLeave += delegate { b.Background = normalBg; };
        b.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        b.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (onClick != null) onClick();
        };
        return b;
    }

    private static Border MakeSmallButton(string text, Action onClick)
    {
        Border b = new Border
        {
            Margin = new Thickness(4, 1, 0, 1), Padding = new Thickness(9, 5, 9, 5),
            CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1), Cursor = Cursors.Hand,
            Background = CardBg, BorderBrush = CardBorder, SnapsToDevicePixels = true,
            Child = new TextBlock { Text = text, FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = TextPrimary, HorizontalAlignment = HorizontalAlignment.Center }
        };
        b.MouseEnter += delegate { b.Background = CreamUi.HoverBg; };
        b.MouseLeave += delegate { b.Background = CardBg; };
        b.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        b.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (onClick != null) onClick();
        };
        return b;
    }

    private static Brush MakeLightStageBrush()
    {
        RadialGradientBrush r = new RadialGradientBrush(Color.FromRgb(255, 253, 249), Color.FromRgb(244, 236, 221));
        r.Freeze();
        return r;
    }

    private static Brush MakeCheckerBrush()
    {
        DrawingGroup dg = new DrawingGroup();
        dg.Children.Add(new GeometryDrawing(CreamUi.B(0xEFE9DD), null, new RectangleGeometry(new Rect(0, 0, 20, 20))));
        dg.Children.Add(new GeometryDrawing(CreamUi.B(0xE1D8C7), null, new RectangleGeometry(new Rect(0, 0, 10, 10))));
        dg.Children.Add(new GeometryDrawing(CreamUi.B(0xE1D8C7), null, new RectangleGeometry(new Rect(10, 10, 10, 10))));
        dg.Freeze();
        DrawingBrush db = new DrawingBrush(dg) { TileMode = TileMode.Tile, Viewport = new Rect(0, 0, 20, 20), ViewportUnits = BrushMappingMode.Absolute };
        db.Freeze();
        return db;
    }
}
