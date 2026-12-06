using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using Forms = System.Windows.Forms;
using Drawing = System.Drawing;

// Independent Cream-style Workshop 2.0 popup studio window (880 x 620, DPI WorkArea-clamped).
internal sealed class WorkshopWindow : Window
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

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth;
            double h = ActualHeight;
            if (w <= 2 || h <= 2 || Skin == null) return;

            // Crop [68..390] x [0..312] = 322 x 312 for crisp centered framing across tall ears, plume tail & wings.
            double scale = Math.Min((w - 16.0) / 322.0, (h - 32.0) / 312.0);
            double ox = (w - 322.0 * scale) * 0.5 - 68.0 * scale;
            double oy = 10.0 + (h - 32.0 - 312.0 * scale) * 0.5;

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

            dc.Pop();
            dc.Pop();
            dc.Pop();
        }
    }

    // Cream palette matching SettingsWindow
    private static readonly FontFamily UiFont = new FontFamily("Microsoft YaHei UI, Segoe UI");
    private static readonly Brush CreamBg = B(0xFAF6EC);
    private static readonly Brush TopBarBg = B(0xF3ECE0);
    private static readonly Brush CardBg = B(0xFFFDF7);
    private static readonly Brush CardBorder = B(0xE6DCC8);
    private static readonly Brush ItemBg = B(0xFAF6EC);
    private static readonly Brush ActiveBg = B(0xFFF7DF);
    private static readonly Brush ActiveBorder = B(0xEB9F1D);
    private static readonly Brush TextPrimary = B(0x423529);
    private static readonly Brush TextMuted = B(0x857564);
    private static readonly Brush TextAmber = B(0x6C440C);
    private static readonly Brush DarkStageBg = B(0x232028);

    private readonly Action<CatSkinV2Data> onSavedAndApplied;
    private readonly Action onLibraryChanged;
    private readonly DispatcherTimer animTimer = new DispatcherTimer(DispatcherPriority.Render);
    private readonly Random rng = new Random();
    private readonly List<CatSkinV2Data> undoStack = new List<CatSkinV2Data>();
    private readonly List<CatSkinV2Data> redoStack = new List<CatSkinV2Data>();

    private CatSkinV2Data editing;
    private CompiledSkinV2 compiled;
    private int activeTier; // 0 = Official, 1 = Presets, 2 = Build
    private StageBgKind stageBg = StageBgKind.Light;
    private double targetGx = 0.14, targetGy = 0.08;
    private bool syncing;
    private bool dirty;
    private DateTime lastTick = DateTime.UtcNow;

    // UI references
    private Border stageBorder;
    private WorkshopStageHost stageHost;
    private Border lowContrastPill;
    private TextBox nameBox;
    private TextBlock modeBadge;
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

    private ComboBox cbHead, cbEarL, cbEarR, cbBody, cbTail, cbFacePat, cbBodyPat, cbBelly, cbPaw, cbTailPat;
    private ComboBox cbNeckAcc, cbHeadAcc, cbBackAcc;
    private CheckBox chkRuff, chkDarkEarTips, chkHetero, chkHeteroEars;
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
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        ResizeMode = ResizeMode.NoResize;
        Topmost = true;
        FontFamily = UiFont;
        UseLayoutRounding = true;
        SnapsToDevicePixels = true;
        TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);

        Rect wa = SystemParameters.WorkArea;
        Width = Math.Min(880.0, Math.Max(700.0, wa.Width - 28.0));
        Height = Math.Min(620.0, Math.Max(520.0, wa.Height - 28.0));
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

        PreviewKeyDown += OnWindowKeyDown;
        Closing += delegate
        {
            animTimer.Stop();
            if (dirty && editing != null) SkinV2Store.SaveDraft(editing);
        };

        animTimer.Interval = TimeSpan.FromMilliseconds(16);
        animTimer.Tick += OnAnimTick;
        animTimer.Start();
    }

    public void LoadSkin(CatSkinV2Data skin)
    {
        if (skin == null) return;
        undoStack.Clear();
        redoStack.Clear();
        editing = skin.Clone();
        activeTier = editing.Mode == SkinV2Mode.Build ? 2 : 0;
        dirty = false;
        RecompileAndSync();
    }

    private void OnAnimTick(object sender, EventArgs e)
    {
        if (!IsVisible || stageHost == null) return;
        DateTime now = DateTime.UtcNow;
        double dt = Math.Min(0.05, Math.Max(0.004, (now - lastTick).TotalSeconds));
        lastTick = now;
        stageHost.Time += dt;
        stageHost.GazeX += (targetGx - stageHost.GazeX) * 0.18;
        stageHost.GazeY += (targetGy - stageHost.GazeY) * 0.18;
        stageHost.InvalidateVisual();
    }

    private void OnWindowKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            if (colorPopup != null && colorPopup.IsOpen) { colorPopup.IsOpen = false; e.Handled = true; return; }
            Close();
            e.Handled = true;
            return;
        }
        if ((Keyboard.Modifiers & ModifierKeys.Control) != 0)
        {
            if (e.Key == Key.Z) { DoUndo(); e.Handled = true; }
            else if (e.Key == Key.Y) { DoRedo(); e.Handled = true; }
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
        Border outer = new Border
        {
            Margin = new Thickness(8),
            CornerRadius = new CornerRadius(16),
            Background = CreamBg,
            BorderBrush = B(0xDFD4BE),
            BorderThickness = new Thickness(1.2),
            Effect = new DropShadowEffect { Color = Colors.Black, Opacity = 0.22, BlurRadius = 18, ShadowDepth = 4 }
        };

        DockPanel dock = new DockPanel { LastChildFill = true };
        UIElement topBar = BuildTopBar();
        DockPanel.SetDock(topBar, Dock.Top);
        dock.Children.Add(topBar);

        Grid split = new Grid();
        split.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.51, GridUnitType.Star) });
        split.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.49, GridUnitType.Star) });

        UIElement leftPane = BuildLeftStagePane();
        UIElement rightPane = BuildRightEditorPane();
        Grid.SetColumn(leftPane, 0);
        Grid.SetColumn(rightPane, 1);
        split.Children.Add(leftPane);
        split.Children.Add(rightPane);

        dock.Children.Add(split);
        outer.Child = dock;

        BuildColorPickerPopup();
        return outer;
    }

    private UIElement BuildTopBar()
    {
        Border bar = new Border
        {
            Height = 44,
            Background = TopBarBg,
            BorderBrush = CardBorder,
            BorderThickness = new Thickness(0, 0, 0, 1),
            CornerRadius = new CornerRadius(16, 16, 0, 0),
            Padding = new Thickness(14, 0, 12, 0)
        };
        bar.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed) { try { DragMove(); } catch { } }
        };

        DockPanel dp = new DockPanel { LastChildFill = false };

        StackPanel left = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        left.Children.Add(new Ellipse { Width = 10, Height = 10, Fill = Grad(0xFFCA52, 0xEB9F1D), Margin = new Thickness(0, 0, 8, 0) });
        left.Children.Add(new TextBlock { Text = "星期三的键盘 · 皮肤工坊 2.0", FontSize = 13.5, FontWeight = FontWeights.Bold, Foreground = TextPrimary, VerticalAlignment = VerticalAlignment.Center });
        left.Children.Add(new Border
        {
            Background = B(0xFFE8B2),
            BorderBrush = B(0xEBB95E),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9),
            Padding = new Thickness(7, 1.5, 7, 1.5),
            Margin = new Thickness(8, 0, 0, 0),
            Child = new TextBlock { Text = "v2.0 测试版", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = B(0x8A560E) }
        });
        DockPanel.SetDock(left, Dock.Left);
        dp.Children.Add(left);

        StackPanel right = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        undoBtn = MakeTopButton("↶ 撤销", false, delegate { DoUndo(); });
        redoBtn = MakeTopButton("↷ 重做", false, delegate { DoRedo(); });
        right.Children.Add(undoBtn);
        right.Children.Add(redoBtn);
        right.Children.Add(MakeTopButton("🎲 随机", false, delegate { PushUndo(); editing.RandomizeZoned(rng); RecompileAndSync(); }));
        right.Children.Add(MakeTopButton("📦 备份", false, ExportCatPack));
        right.Children.Add(MakeTopButton("📥 导入", false, ImportSkinOrPack));
        right.Children.Add(MakeTopButton("✨ 保存并应用", true, SaveAndApply));

        Border closeBtn = new Border
        {
            Width = 26, Height = 26, CornerRadius = new CornerRadius(8),
            Background = B(0xEFE7D8), Margin = new Thickness(6, 0, 0, 0), Cursor = Cursors.Hand,
            Child = new TextBlock { Text = "✕", FontSize = 12, FontWeight = FontWeights.Bold, Foreground = TextMuted, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
        };
        closeBtn.MouseLeftButtonUp += delegate { Close(); };
        right.Children.Add(closeBtn);

        DockPanel.SetDock(right, Dock.Right);
        dp.Children.Add(right);
        bar.Child = dp;
        return bar;
    }

    private UIElement BuildLeftStagePane()
    {
        Border wrap = new Border
        {
            BorderBrush = B(0xECE4D4),
            BorderThickness = new Thickness(0, 0, 1, 0),
            Padding = new Thickness(14, 12, 12, 12)
        };
        DockPanel dp = new DockPanel { LastChildFill = true };

        // Bottom: Name + Save Copy + Export Single + Reset
        Grid bottomRow = new Grid { Margin = new Thickness(0, 8, 0, 0) };
        bottomRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        bottomRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        nameBox = new TextBox
        {
            Height = 30, Padding = new Thickness(8, 5, 8, 4), FontSize = 12, FontWeight = FontWeights.SemiBold,
            Background = CardBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1), Foreground = TextPrimary,
            MaxLength = 24
        };
        nameBox.TextChanged += delegate
        {
            if (syncing) return;
            editing.Name = nameBox.Text;
            dirty = true;
        };
        Grid.SetColumn(nameBox, 0);
        bottomRow.Children.Add(nameBox);

        StackPanel bBtns = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 0, 0, 0) };
        bBtns.Children.Add(MakeSmallButton("导出", ExportSingleSkin));
        bBtns.Children.Add(MakeSmallButton("另存副本", SaveAsCopy));
        bBtns.Children.Add(MakeSmallButton("重置", delegate
        {
            PushUndo();
            editing = CatSkinV2Data.FromOfficial(editing.BaseCat);
            RecompileAndSync();
        }));
        Grid.SetColumn(bBtns, 1);
        bottomRow.Children.Add(bBtns);
        DockPanel.SetDock(bottomRow, Dock.Bottom);
        dp.Children.Add(bottomRow);

        // Pose test bar
        Border poseBar = new Border
        {
            Background = CardBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(11), Padding = new Thickness(10, 6, 8, 6), Margin = new Thickness(0, 8, 0, 0)
        };
        DockPanel pdp = new DockPanel();
        TextBlock pLbl = new TextBlock { Text = "动作测试", FontSize = 11.5, FontWeight = FontWeights.Bold, Foreground = TextMuted, VerticalAlignment = VerticalAlignment.Center };
        DockPanel.SetDock(pLbl, Dock.Left);
        pdp.Children.Add(pLbl);
        StackPanel pRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        AddPoseBtn(pRow, StagePose.Idle, "待机");
        AddPoseBtn(pRow, StagePose.Typing, "打字");
        AddPoseBtn(pRow, StagePose.Happy, "开心");
        AddPoseBtn(pRow, StagePose.Sleep, "熟睡");
        AddPoseBtn(pRow, StagePose.Stretch, "伸懒腰");
        pdp.Children.Add(pRow);
        poseBar.Child = pdp;
        DockPanel.SetDock(poseBar, Dock.Bottom);
        dp.Children.Add(poseBar);

        // Main interactive stage
        stageBorder = new Border
        {
            CornerRadius = new CornerRadius(14),
            BorderBrush = CardBorder,
            BorderThickness = new Thickness(1.2),
            Background = MakeLightStageBrush(),
            ClipToBounds = true
        };
        Grid stageGrid = new Grid();
        stageHost = new WorkshopStageHost();
        stageHost.MouseMove += delegate(object s, MouseEventArgs e)
        {
            Point pt = e.GetPosition(stageHost);
            if (stageHost.ActualWidth > 1 && stageHost.ActualHeight > 1)
            {
                targetGx = CatArt.Limit((pt.X / stageHost.ActualWidth - 0.5) * 2.0, -1, 1);
                targetGy = CatArt.Limit((pt.Y / stageHost.ActualHeight - 0.42) * 2.0, -1, 1);
            }
        };
        stageHost.MouseLeave += delegate { targetGx = 0.14; targetGy = 0.08; };
        stageGrid.Children.Add(stageHost);

        // Floating top controls: Light/Dark/Checker + Low contrast warning + mode badge
        DockPanel floatTop = new DockPanel { VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(10, 9, 10, 0), LastChildFill = false };
        Border bgPill = new Border { Background = B(0xF3ECE0), BorderBrush = CardBorder, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(2) };
        StackPanel bgRow = new StackPanel { Orientation = Orientation.Horizontal };
        AddBgBtn(bgRow, StageBgKind.Light, "☀ 浅底");
        AddBgBtn(bgRow, StageBgKind.Dark, "🌙 深底");
        AddBgBtn(bgRow, StageBgKind.Checker, "▦ 棋盘");
        bgPill.Child = bgRow;
        DockPanel.SetDock(bgPill, Dock.Left);
        floatTop.Children.Add(bgPill);

        StackPanel rightPills = new StackPanel { Orientation = Orientation.Horizontal };
        lowContrastPill = new Border
        {
            Background = B(0xFFF0D6), BorderBrush = B(0xE9A64C), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10), Padding = new Thickness(7, 2, 7, 2), Margin = new Thickness(0, 0, 5, 0),
            Visibility = Visibility.Collapsed,
            Child = new TextBlock { Text = "⚠ 对比度偏低", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = B(0x9A4C06) }
        };
        rightPills.Children.Add(lowContrastPill);
        modeBadge = new TextBlock { Text = "recolor", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = TextMuted };
        rightPills.Children.Add(new Border
        {
            Background = CardBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10), Padding = new Thickness(7, 2, 7, 2),
            Child = modeBadge
        });
        DockPanel.SetDock(rightPills, Dock.Right);
        floatTop.Children.Add(rightPills);
        stageGrid.Children.Add(floatTop);

        stageGrid.Children.Add(new TextBlock
        {
            Text = "移动鼠标测试眼神跟随 · 1:1 实时 WPF 矢量引擎渲染",
            FontSize = 10.5, Foreground = TextMuted, HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, 7), IsHitTestVisible = false
        });

        stageBorder.Child = stageGrid;
        dp.Children.Add(stageBorder);
        wrap.Child = dp;
        return wrap;
    }

    private UIElement BuildRightEditorPane()
    {
        DockPanel dp = new DockPanel { LastChildFill = true, Margin = new Thickness(12, 10, 14, 12) };

        // 3 Entry Tiers bar
        Border tierBar = new Border
        {
            Background = TopBarBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(11), Padding = new Thickness(3), Margin = new Thickness(0, 0, 0, 8)
        };
        UniformGrid tg = new UniformGrid { Columns = 3 };
        string[] tNames = new[] { "① 官方模板换色", "② 一键预设", "③ 从零捏猫" };
        for (int i = 0; i < 3; ++i)
        {
            int idx = i;
            Border tb = new Border
            {
                CornerRadius = new CornerRadius(8), Padding = new Thickness(4, 6, 4, 6),
                BorderThickness = new Thickness(1), Cursor = Cursors.Hand,
                Child = new TextBlock { Text = tNames[i], FontSize = 11.5, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center }
            };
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
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Padding = new Thickness(0, 0, 4, 0)
        };
        StackPanel body = new StackPanel();

        // Tier panels
        UIElement p0 = BuildOfficialTierPanel();
        UIElement p1 = BuildPresetsTierPanel();
        UIElement p2 = BuildPartsTierPanel();
        tierPanels.Add(p0); tierPanels.Add(p1); tierPanels.Add(p2);
        body.Children.Add(p0);
        body.Children.Add(p1);
        body.Children.Add(p2);

        // Shared editor cards: Palette + 7 Pupils, 3-Slot Accessories, 12 Adjust Sliders
        body.Children.Add(BuildPaletteAndPupilCard());
        body.Children.Add(BuildAccessoriesCard());
        body.Children.Add(BuildSlidersCard());

        sv.Content = body;
        dp.Children.Add(sv);
        return dp;
    }

    private UIElement BuildOfficialTierPanel()
    {
        StackPanel inner = new StackPanel();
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
                Margin = new Thickness(2.5), Padding = new Thickness(4, 6, 4, 6),
                CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1),
                Background = ItemBg, BorderBrush = CardBorder, Cursor = Cursors.Hand,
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
        inner.Children.Add(grid);
        return MakeCard("选择官方基底猫", "8 只内置猫原版花纹", inner);
    }

    private UIElement BuildPresetsTierPanel()
    {
        UniformGrid grid = new UniformGrid { Columns = 3 };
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
                Margin = new Thickness(2.5), Padding = new Thickness(5, 7, 5, 7),
                CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1),
                Background = ItemBg, BorderBrush = CardBorder, Cursor = Cursors.Hand,
                Child = new TextBlock { Text = nm, FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = TextPrimary, HorizontalAlignment = HorizontalAlignment.Center }
            };
            b.MouseLeftButtonUp += delegate
            {
                PushUndo();
                string keepId = editing.Id;
                editing = CatSkinV2Data.FromPreset(key);
                editing.Id = keepId;
                RecompileAndSync();
            };
            grid.Children.Add(b);
        }
        return MakeCard("一键创意预设", "含三槽配饰搭配", grid);
    }

    private UIElement BuildPartsTierPanel()
    {
        UniformGrid g = new UniformGrid { Columns = 2 };
        cbHead = AddEnumCombo(g, "头型 Head", new[] { "标准圆润", "圆滚英短", "缅因狮脸" }, typeof(SkinV2HeadShape), delegate(object v) { editing.HeadShape = (SkinV2HeadShape)v; });
        cbBody = AddEnumCombo(g, "体型 Body", new[] { "标准修长", "圆滚英短", "缅因壮硕", "长毛蓬松" }, typeof(SkinV2BodyShape), delegate(object v) { editing.BodyShape = (SkinV2BodyShape)v; });
        cbEarL = AddEnumCombo(g, "左耳 EarLeft", new[] { "经典立耳", "猞猁耳簇", "软萌折耳", "圆润短耳" }, typeof(SkinV2EarShape), delegate(object v) { editing.EarLeft = (SkinV2EarShape)v; });
        cbEarR = AddEnumCombo(g, "右耳 EarRight", new[] { "经典立耳", "猞猁耳簇", "软萌折耳", "圆润短耳" }, typeof(SkinV2EarShape), delegate(object v) { editing.EarRight = (SkinV2EarShape)v; });
        cbTail = AddEnumCombo(g, "尾型 Tail", new[] { "细长柔韧", "缅因大羽尾", "粗毛绒尾", "短尾毛球" }, typeof(SkinV2TailShape), delegate(object v) { editing.TailShape = (SkinV2TailShape)v; });
        cbFacePat = AddEnumCombo(g, "脸纹 Face", new[] { "无", "美短虎斑", "布偶开脸", "蓝白正八", "简州面具", "虎斑M", "暹罗重点", "燕尾服", "三花斑", "奶牛斑", "玳瑁斑" }, typeof(SkinFacePattern), delegate(object v) { editing.FacePattern = (SkinFacePattern)v; });
        cbBodyPat = AddEnumCombo(g, "身纹 Body", new[] { "纯色", "侧肋条纹", "美短旋涡", "豹纹斑点", "三花斑块", "披风背纹", "奶牛大斑", "鱼骨虎斑", "玳瑁泼墨", "双肩披肩" }, typeof(SkinBodyPattern), delegate(object v) { editing.BodyPattern = (SkinBodyPattern)v; });
        cbBelly = AddEnumCombo(g, "胸腹 Belly", new[] { "无", "小围兜", "全白肚", "毛绒围脖", "爱心胸毛", "虎斑白肚", "燕尾V领", "小领带胸", "星胸毛", "下腹白" }, typeof(SkinBellyStyle), delegate(object v) { editing.BellyStyle = (SkinBellyStyle)v; });
        cbPaw = AddEnumCombo(g, "爪袜 Paw", new[] { "同底色", "小奶袜", "长筒靴", "虎斑护腕", "暹罗黑爪" }, typeof(SkinPawStyle), delegate(object v) { editing.PawStyle = (SkinPawStyle)v; });
        cbTailPat = AddEnumCombo(g, "尾纹 TailPat", new[] { "纯色", "虎斑环纹", "白尾尖", "黑尾尖", "粗毛绒", "短尾球" }, typeof(SkinTailStyle), delegate(object v) { editing.TailPattern = (SkinTailStyle)v; });

        StackPanel wrap = new StackPanel();
        wrap.Children.Add(g);
        StackPanel chks = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(2, 6, 0, 0) };
        chkRuff = new CheckBox { Content = "狮鬃大围脖", FontSize = 11, Foreground = TextPrimary, Margin = new Thickness(0, 0, 14, 0) };
        chkRuff.Click += delegate { if (syncing) return; PushUndo(); editing.ShowRuff = chkRuff.IsChecked == true; RecompileAndSync(); };
        chkDarkEarTips = new CheckBox { Content = "深色耳尖簇", FontSize = 11, Foreground = TextPrimary };
        chkDarkEarTips.Click += delegate { if (syncing) return; PushUndo(); editing.DarkEarTips = chkDarkEarTips.IsChecked == true; RecompileAndSync(); };
        chks.Children.Add(chkRuff);
        chks.Children.Add(chkDarkEarTips);
        wrap.Children.Add(chks);

        return MakeCard("部位自由拆解", "独立双耳深入颅骨 9px 零裂隙", wrap);
    }

    private UIElement BuildPaletteAndPupilCard()
    {
        StackPanel inner = new StackPanel();

        // Swatches wrap
        WrapPanel sw = new WrapPanel { Margin = new Thickness(0, 0, 0, 6) };
        sw.Children.Add(MakeSwatchButton("fur", "底毛", delegate(string hex) { editing.FurColor = hex; if (!editing.HeteroEars) { editing.EarLeftColor = hex; editing.EarRightColor = hex; } }));
        sw.Children.Add(MakeSwatchButton("accent", "花纹", delegate(string hex) { editing.AccentColor = hex; }));
        sw.Children.Add(MakeSwatchButton("belly", "围脖/白肚", delegate(string hex) { editing.BellyColor = hex; }));
        sw.Children.Add(MakeSwatchButton("paw", "爪袜", delegate(string hex) { editing.PawColor = hex; }));
        sw.Children.Add(MakeSwatchButton("eyeL", "左瞳/瞳色", delegate(string hex) { editing.LeftEyeColor = hex; if (!editing.Heterochromia) editing.RightEyeColor = hex; }));
        rightEyeSwatchWrap = MakeSwatchButton("eyeR", "右瞳", delegate(string hex) { editing.RightEyeColor = hex; });
        sw.Children.Add(rightEyeSwatchWrap);
        sw.Children.Add(MakeSwatchButton("earIn", "耳内", delegate(string hex) { editing.InnerEarColor = hex; }));
        sw.Children.Add(MakeSwatchButton("nose", "鼻子", delegate(string hex) { editing.NoseColor = hex; }));
        earLSwatchWrap = MakeSwatchButton("earL", "左耳色", delegate(string hex) { editing.EarLeftColor = hex; });
        earRSwatchWrap = MakeSwatchButton("earR", "右耳色", delegate(string hex) { editing.EarRightColor = hex; });
        sw.Children.Add(earLSwatchWrap);
        sw.Children.Add(earRSwatchWrap);
        inner.Children.Add(sw);

        // Heterochromia & HeteroEars toggles
        StackPanel tRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 7) };
        chkHetero = new CheckBox { Content = "异瞳独立配色", FontSize = 11, Foreground = TextMuted, Margin = new Thickness(0, 0, 14, 0) };
        chkHetero.Click += delegate
        {
            if (syncing) return;
            PushUndo();
            editing.Heterochromia = chkHetero.IsChecked == true;
            if (!editing.Heterochromia) editing.RightEyeColor = editing.LeftEyeColor;
            RecompileAndSync();
        };
        chkHeteroEars = new CheckBox { Content = "异色双耳", FontSize = 11, Foreground = TextMuted };
        chkHeteroEars.Click += delegate
        {
            if (syncing) return;
            PushUndo();
            editing.HeteroEars = chkHeteroEars.IsChecked == true;
            if (!editing.HeteroEars) { editing.EarLeftColor = editing.FurColor; editing.EarRightColor = editing.FurColor; }
            RecompileAndSync();
        };
        tRow.Children.Add(chkHetero);
        tRow.Children.Add(chkHeteroEars);
        inner.Children.Add(tRow);

        // 7 Pupil styles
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
                Margin = new Thickness(1.5), Padding = new Thickness(2, 5, 2, 5),
                CornerRadius = new CornerRadius(7), BorderThickness = new Thickness(1),
                Background = ItemBg, BorderBrush = CardBorder, Cursor = Cursors.Hand,
                Child = new TextBlock { Text = pupils[i].N, FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = TextPrimary, HorizontalAlignment = HorizontalAlignment.Center }
            };
            pb.MouseLeftButtonUp += delegate { PushUndo(); editing.PupilStyle = ps; RecompileAndSync(); };
            pupilBtns.Add(new KeyValuePair<SkinV2PupilStyle, Border>(ps, pb));
            pg.Children.Add(pb);
        }
        inner.Children.Add(pg);

        return MakeCard("配色、屏幕吸色与 7 种瞳孔", "点击色块打开色盘 / 吸色", inner);
    }

    private UIElement BuildAccessoriesCard()
    {
        UniformGrid g = new UniformGrid { Columns = 3 };
        cbNeckAcc = AddAccSlot(g, "颈部 Neck", "accNeck", new[] { "无", "🎀 小领结", "🔔 金铃项圈", "🧣 暖围巾", "👔 小领带" }, typeof(SkinV2NeckAcc),
            delegate(object v) { editing.NeckAcc = (SkinV2NeckAcc)v; },
            delegate(string hex) { editing.NeckAccColor = hex; });
        cbHeadAcc = AddAccSlot(g, "头部 Head", "accHead", new[] { "无", "🎨 贝雷帽", "👑 小皇冠", "🧙 魔法帽", "🎀 耳畔发卡", "🍊 头顶橘子", "😇 天使光环", "😈 小恶魔角", "🌱 呆毛", "👓 圆框眼镜" }, typeof(SkinV2HeadAcc),
            delegate(object v) { editing.HeadAcc = (SkinV2HeadAcc)v; },
            delegate(string hex) { editing.HeadAccColor = hex; });
        cbBackAcc = AddAccSlot(g, "背部 Back", "accBack", new[] { "无", "🪽 天使翅膀", "🦇 恶魔双翼", "🦸 英雄披风", "🎒 小书包" }, typeof(SkinV2BackAcc),
            delegate(object v) { editing.BackAcc = (SkinV2BackAcc)v; },
            delegate(string hex) { editing.BackAccColor = hex; });
        return MakeCard("三槽独立配饰（可同时穿戴）", "自动避让节日帽与耳机", g);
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
        });
        resetBtn.HorizontalAlignment = HorizontalAlignment.Right;
        resetBtn.Margin = new Thickness(0, 6, 0, 0);
        inner.Children.Add(resetBtn);

        return MakeCard("12 项体型与五官微调", "双击任意滑块单独复位", inner);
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
            Width = 248, Background = CardBg, BorderBrush = B(0xD8CBB4), BorderThickness = new Thickness(1.2),
            CornerRadius = new CornerRadius(12), Padding = new Thickness(10),
            Effect = new DropShadowEffect { Color = Colors.Black, Opacity = 0.2, BlurRadius = 12, ShadowDepth = 3 }
        };
        StackPanel sp = new StackPanel();
        sp.Children.Add(new TextBlock { Text = "选择颜色或屏幕吸色", FontSize = 11.5, FontWeight = FontWeights.Bold, Foreground = TextPrimary, Margin = new Thickness(0, 0, 0, 6) });

        // 18 curated cat & accessory quick swatches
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
                BorderBrush = B(0xCFC4B0), BorderThickness = new Thickness(1), Cursor = Cursors.Hand
            };
            qb.MouseLeftButtonUp += delegate { ApplyPickedColor(hex); };
            qg.Children.Add(qb);
        }
        sp.Children.Add(qg);

        // Hex input + Preview dot + Screen Eyedropper
        DockPanel row = new DockPanel { LastChildFill = true };
        popupPreviewDot = new Border { Width = 24, Height = 24, CornerRadius = new CornerRadius(12), BorderBrush = CardBorder, BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 6, 0) };
        DockPanel.SetDock(popupPreviewDot, Dock.Left);
        row.Children.Add(popupPreviewDot);

        Border eyeBtn = MakeSmallButton("🎯 吸色", delegate
        {
            colorPopup.IsOpen = false;
            PickColorFromScreen();
        });
        eyeBtn.Margin = new Thickness(6, 0, 0, 0);
        DockPanel.SetDock(eyeBtn, Dock.Right);
        row.Children.Add(eyeBtn);

        popupHexBox = new TextBox { Height = 24, FontSize = 11.5, Padding = new Thickness(5, 2, 5, 2), Background = ItemBg, BorderBrush = CardBorder, Foreground = TextPrimary };
        popupHexBox.KeyDown += delegate(object s, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) { ApplyPickedColor(popupHexBox.Text); colorPopup.IsOpen = false; }
        };
        row.Children.Add(popupHexBox);
        sp.Children.Add(row);

        // WinForms full ColorDialog fallback button for arbitrary RGB/HSV picking
        Border fullBtn = MakeSmallButton("🎨 打开完整调色盘...", delegate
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
        fullBtn.Margin = new Thickness(0, 8, 0, 0);
        fullBtn.HorizontalAlignment = HorizontalAlignment.Stretch;
        sp.Children.Add(fullBtn);

        card.Child = sp;
        colorPopup.Child = card;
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
            }

            SetSwatch("fur", editing.FurColor);
            SetSwatch("accent", editing.AccentColor);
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

    // Save / Export / Backup / Import actions
    private void SaveAndApply()
    {
        if (string.IsNullOrWhiteSpace(editing.Name)) editing.Name = "我的小猫";
        if (string.IsNullOrWhiteSpace(editing.Id)) editing.Id = CatSkinV2Data.NewId();
        SkinV2Store.Save(editing);
        SkinV2Store.ClearDraft();
        dirty = false;
        if (onSavedAndApplied != null) onSavedAndApplied(editing.Clone());
        if (onLibraryChanged != null) onLibraryChanged();
        MessageBox.Show("已保存并应用皮肤「" + editing.Name + "」到桌面小猫！", "皮肤工坊 2.0", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void SaveAsCopy()
    {
        editing.Id = CatSkinV2Data.NewId();
        editing.Name = (string.IsNullOrWhiteSpace(editing.Name) ? "小猫" : editing.Name.Trim()) + " 副本";
        SaveAndApply();
        RecompileAndSync();
    }

    private void ExportSingleSkin()
    {
        using (Forms.SaveFileDialog dlg = new Forms.SaveFileDialog { Filter = "工坊 2.0 皮肤 (*.catskin2)|*.catskin2", FileName = (editing.Name ?? "myskin") + ".catskin2" })
        {
            if (dlg.ShowDialog() == Forms.DialogResult.OK)
            {
                try { SkinV2Store.SaveToFile(editing, dlg.FileName); MessageBox.Show("已导出至：" + dlg.FileName, "导出成功", MessageBoxButton.OK, MessageBoxImage.Information); }
                catch (Exception ex) { MessageBox.Show("导出失败：" + ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Warning); }
            }
        }
    }

    private void ExportCatPack()
    {
        List<CatSkinV2Data> all = SkinV2Store.LoadAll();
        if (all.Count == 0)
        {
            all.Add(editing.Clone());
        }
        using (Forms.SaveFileDialog dlg = new Forms.SaveFileDialog { Filter = "皮肤合集包 (*.catpack)|*.catpack", FileName = "Catnesday-Skins-Backup.catpack" })
        {
            if (dlg.ShowDialog() == Forms.DialogResult.OK)
            {
                try
                {
                    int n = SkinV2Store.ExportPack(dlg.FileName, all);
                    MessageBox.Show("已打包备份 " + n + " 套皮肤到：\n" + dlg.FileName, "备份成功", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex) { MessageBox.Show("打包失败：" + ex.Message, "错误", MessageBoxButton.OK, MessageBoxImage.Warning); }
            }
        }
    }

    private void ImportSkinOrPack()
    {
        using (Forms.OpenFileDialog dlg = new Forms.OpenFileDialog { Filter = "工坊 2.0 皮肤或合集包 (*.catskin2;*.catpack)|*.catskin2;*.catpack" })
        {
            if (dlg.ShowDialog() != Forms.DialogResult.OK) return;
            string path = dlg.FileName;
            if (path.EndsWith(".catpack", StringComparison.OrdinalIgnoreCase))
            {
                int skippedTooNew; string err;
                List<CatSkinV2Data> items = SkinV2Store.InspectPack(path, out skippedTooNew, out err);
                if (!string.IsNullOrEmpty(err)) { MessageBox.Show(err, "导入失败", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
                if (items.Count == 0)
                {
                    MessageBox.Show(skippedTooNew > 0 ? "包内皮肤均需要更新版本才能导入。" : "合集包中未找到可导入的 .catskin2 皮肤。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                int imported = 0;
                for (int i = 0; i < items.Count; ++i)
                {
                    CatSkinV2Data sk = items[i];
                    if (SkinV2Store.HasConflict(sk))
                    {
                        MessageBoxResult r = MessageBox.Show("本地已存在同 ID 皮肤「" + sk.Name + "」。\n选「是」覆盖，选「否」另存为新副本，选「取消」跳过。",
                            "导入冲突", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                        if (r == MessageBoxResult.Cancel) continue;
                        if (r == MessageBoxResult.No) { sk.Id = CatSkinV2Data.NewId(); sk.Name += " (导入)"; }
                    }
                    SkinV2Store.Save(sk);
                    imported++;
                }
                if (onLibraryChanged != null) onLibraryChanged();
                MessageBox.Show("成功导入 " + imported + " 套皮肤" + (skippedTooNew > 0 ? "（跳过 " + skippedTooNew + " 套过高版本皮肤）" : "") + "！", "导入完成", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                bool tooNew; string err;
                CatSkinV2Data sk = SkinV2Store.LoadFile(path, out tooNew, out err);
                if (sk == null) { MessageBox.Show(err ?? "无法解析该皮肤文件。", tooNew ? "版本过低提示" : "导入失败", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
                if (SkinV2Store.HasConflict(sk))
                {
                    MessageBoxResult r = MessageBox.Show("本地已存在同 ID 皮肤「" + sk.Name + "」。\n选「是」覆盖，选「否」另存为新副本。",
                        "导入冲突", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                    if (r == MessageBoxResult.Cancel) return;
                    if (r == MessageBoxResult.No) { sk.Id = CatSkinV2Data.NewId(); sk.Name += " (导入)"; }
                }
                SkinV2Store.Save(sk);
                LoadSkin(sk);
                if (onLibraryChanged != null) onLibraryChanged();
                MessageBox.Show("已导入并在画布加载「" + sk.Name + "」！", "导入成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }

    // Small UI builder helpers
    private void AddPoseBtn(StackPanel parent, StagePose pose, string label)
    {
        Border b = new Border
        {
            Margin = new Thickness(3, 0, 0, 0), Padding = new Thickness(8, 3.5, 8, 3.5),
            CornerRadius = new CornerRadius(7), BorderThickness = new Thickness(1),
            Background = ItemBg, BorderBrush = CardBorder, Cursor = Cursors.Hand,
            Child = new TextBlock { Text = label, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = TextPrimary }
        };
        b.MouseLeftButtonUp += delegate { stageHost.Pose = pose; RecompileAndSync(); };
        poseBtns.Add(new KeyValuePair<StagePose, Border>(pose, b));
        parent.Children.Add(b);
    }

    private void AddBgBtn(StackPanel parent, StageBgKind bg, string label)
    {
        Border b = new Border
        {
            Padding = new Thickness(7, 2.5, 7, 2.5), CornerRadius = new CornerRadius(9), Cursor = Cursors.Hand,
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
            BorderBrush = B(0xB8AC99), BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 5, 0)
        };
        swatchDots[key] = dot;
        StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        sp.Children.Add(dot);
        sp.Children.Add(new TextBlock { Text = label, FontSize = 10.5, FontWeight = FontWeights.SemiBold, Foreground = TextPrimary });
        Border b = new Border
        {
            Margin = new Thickness(0, 0, 5, 5), Padding = new Thickness(7, 3.5, 8, 3.5),
            CornerRadius = new CornerRadius(8), Background = ItemBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1),
            Cursor = Cursors.Hand, Child = sp
        };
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

    private ComboBox AddEnumCombo(Panel parent, string label, string[] labels, Type enumType, Action<object> setter)
    {
        StackPanel sp = new StackPanel { Margin = new Thickness(3, 2, 3, 4) };
        sp.Children.Add(new TextBlock { Text = label, FontSize = 10.5, FontWeight = FontWeights.SemiBold, Foreground = TextMuted, Margin = new Thickness(0, 0, 0, 2) });
        ComboBox cb = new ComboBox { FontSize = 11, Height = 25 };
        for (int i = 0; i < labels.Length; ++i) cb.Items.Add(labels[i]);
        Array vals = Enum.GetValues(enumType);
        cb.SelectionChanged += delegate
        {
            if (syncing || cb.SelectedIndex < 0 || cb.SelectedIndex >= vals.Length) return;
            PushUndo();
            editing.Mode = SkinV2Mode.Build;
            setter(vals.GetValue(cb.SelectedIndex));
            RecompileAndSync();
        };
        sp.Children.Add(cb);
        parent.Children.Add(sp);
        return cb;
    }

    private ComboBox AddAccSlot(Panel parent, string label, string colorKey, string[] labels, Type enumType, Action<object> setter, Action<string> colorSetter)
    {
        Border box = new Border
        {
            Margin = new Thickness(2.5), Padding = new Thickness(7, 6, 7, 7),
            CornerRadius = new CornerRadius(9), Background = ItemBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1)
        };
        StackPanel sp = new StackPanel();
        DockPanel hdr = new DockPanel { Margin = new Thickness(0, 0, 0, 4) };
        TextBlock tl = new TextBlock { Text = label, FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = TextMuted, VerticalAlignment = VerticalAlignment.Center };
        DockPanel.SetDock(tl, Dock.Left);
        hdr.Children.Add(tl);

        Border cdot = new Border { Width = 14, Height = 14, CornerRadius = new CornerRadius(7), BorderBrush = B(0xB8AC99), BorderThickness = new Thickness(1), Cursor = Cursors.Hand };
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
        DockPanel.SetDock(cdot, Dock.Right);
        hdr.Children.Add(cdot);
        sp.Children.Add(hdr);

        ComboBox cb = new ComboBox { FontSize = 11, Height = 25 };
        for (int i = 0; i < labels.Length; ++i) cb.Items.Add(labels[i]);
        Array vals = Enum.GetValues(enumType);
        cb.SelectionChanged += delegate
        {
            if (syncing || cb.SelectedIndex < 0 || cb.SelectedIndex >= vals.Length) return;
            PushUndo();
            setter(vals.GetValue(cb.SelectedIndex));
            RecompileAndSync();
        };
        sp.Children.Add(cb);
        box.Child = sp;
        parent.Children.Add(box);
        return cb;
    }

    private void AddAdjustSlider(Panel parent, string key, string label, double min, double max, double defVal, string fmt, Action<double> setter)
    {
        StackPanel sp = new StackPanel { Margin = new Thickness(4, 2, 4, 4) };
        DockPanel hdr = new DockPanel();
        TextBlock tl = new TextBlock { Text = label, FontSize = 10.5, FontWeight = FontWeights.SemiBold, Foreground = TextMuted };
        TextBlock tv = new TextBlock { Text = defVal.ToString(fmt, CultureInfo.InvariantCulture), FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = TextPrimary, HorizontalAlignment = HorizontalAlignment.Right };
        DockPanel.SetDock(tl, Dock.Left);
        hdr.Children.Add(tl);
        hdr.Children.Add(tv);
        sp.Children.Add(hdr);

        Slider sl = new Slider { Minimum = min, Maximum = max, Value = defVal, SmallChange = (max - min) / 40.0, LargeChange = (max - min) / 10.0, Cursor = Cursors.Hand };
        bool pushedDrag = false;
        sl.PreviewMouseLeftButtonDown += delegate { pushedDrag = false; };
        sl.MouseDoubleClick += delegate { PushUndo(); setter(defVal); RecompileAndSync(); };
        sl.ValueChanged += delegate
        {
            if (syncing) return;
            if (!pushedDrag) { PushUndo(); pushedDrag = true; }
            setter(sl.Value);
            tv.Text = sl.Value.ToString(fmt, CultureInfo.InvariantCulture);
            compiled = new CompiledSkinV2(editing);
            stageHost.Skin = compiled;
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
            CornerRadius = new CornerRadius(12), Padding = new Thickness(10, 8, 10, 9), Margin = new Thickness(0, 0, 0, 8)
        };
        StackPanel sp = new StackPanel();
        DockPanel hdr = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
        TextBlock t = new TextBlock { Text = title, FontSize = 11.5, FontWeight = FontWeights.Bold, Foreground = TextPrimary };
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
        Border b = new Border
        {
            Margin = new Thickness(4, 0, 0, 0), Padding = new Thickness(9, 4, 9, 4),
            CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1), Cursor = Cursors.Hand,
            Background = primary ? Grad(0xFFCA52, 0xF0A019) : CardBg,
            BorderBrush = primary ? B(0xDF9112) : CardBorder,
            Child = new TextBlock { Text = text, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = primary ? B(0x4D2E05) : TextPrimary }
        };
        b.MouseLeftButtonUp += delegate { if (onClick != null) onClick(); };
        return b;
    }

    private static Border MakeSmallButton(string text, Action onClick)
    {
        Border b = new Border
        {
            Margin = new Thickness(4, 0, 0, 0), Padding = new Thickness(8, 5, 8, 5),
            CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1), Cursor = Cursors.Hand,
            Background = CardBg, BorderBrush = CardBorder,
            Child = new TextBlock { Text = text, FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = TextPrimary, HorizontalAlignment = HorizontalAlignment.Center }
        };
        b.MouseLeftButtonUp += delegate { if (onClick != null) onClick(); };
        return b;
    }

    private static SolidColorBrush B(uint rgb)
    {
        SolidColorBrush br = new SolidColorBrush(Color.FromRgb((byte)((rgb >> 16) & 255), (byte)((rgb >> 8) & 255), (byte)(rgb & 255)));
        br.Freeze();
        return br;
    }

    private static LinearGradientBrush Grad(uint topRgb, uint botRgb)
    {
        LinearGradientBrush g = new LinearGradientBrush(
            Color.FromRgb((byte)((topRgb >> 16) & 255), (byte)((topRgb >> 8) & 255), (byte)(topRgb & 255)),
            Color.FromRgb((byte)((botRgb >> 16) & 255), (byte)((botRgb >> 8) & 255), (byte)(botRgb & 255)),
            new Point(0, 0), new Point(0, 1));
        g.Freeze();
        return g;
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
        dg.Children.Add(new GeometryDrawing(B(0xEFE9DD), null, new RectangleGeometry(new Rect(0, 0, 20, 20))));
        dg.Children.Add(new GeometryDrawing(B(0xE1D8C7), null, new RectangleGeometry(new Rect(0, 0, 10, 10))));
        dg.Children.Add(new GeometryDrawing(B(0xE1D8C7), null, new RectangleGeometry(new Rect(10, 10, 10, 10))));
        dg.Freeze();
        DrawingBrush db = new DrawingBrush(dg) { TileMode = TileMode.Tile, Viewport = new Rect(0, 0, 20, 20), ViewportUnits = BrushMappingMode.Absolute };
        db.Freeze();
        return db;
    }
}
