using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;

// 3-step interactive illustrated onboarding & What's New wizard (inspired by visual-first step cards).
// Embeds a live VSync-driven CatScene so users can test typing, 3/4 stretch, AI badges, and desk pairings on the spot.
internal sealed class WhatsNewWindow : Window
{
    internal const string ReleaseNotesId = "1.9.2";

    internal sealed class Callbacks
    {
        public Func<CatStyle> GetCat;
        public Action<CatStyle> SetCat;
        public Func<KeyboardStyle> GetKeyboard;
        public Func<MouseStyle> GetMouse;
        public Action<KeyboardStyle, MouseStyle> SetDeskPair;
        public Func<bool> GetPasswordMode;
        public Action<bool> SetPasswordMode;
        public Func<bool> GetMealReminder;
        public Action<bool> SetMealReminder;
        public Func<bool> GetBreakReminderEnabled;
        public Action<bool> SetBreakReminderEnabled;
        public Func<bool> GetAutoHideFullscreen;
        public Action<bool> SetAutoHideFullscreen;
        public Action OpenContextSettings;
        public Action OpenWorkshopSettings;
    }

    private sealed class CatChoice
    {
        public Border Card;
        public CatStyle Style;
    }

    private sealed class DeskChoice
    {
        public Border Chip;
        public TextBlock Label;
        public KeyboardStyle Keyboard;
        public MouseStyle Mouse;
    }

    private static readonly FontFamily UiFont = new FontFamily("Microsoft YaHei UI, Segoe UI");
    private static readonly Brush ShellBg = BrushOf(0xFAF6EE);
    private static readonly Brush ShellBorder = BrushOf(0xE4D8C5);
    private static readonly Brush CardBg = BrushOf(0xFFFFFF);
    private static readonly Brush StageBg = BrushOf(0xFCF6EC);
    private static readonly Brush SoftChipBg = BrushOf(0xF5EFE4);
    private static readonly Brush CardBorder = BrushOf(0xE8DEC9);
    private static readonly Brush DividerBrush = BrushOf(0xECE3D4);
    private static readonly Brush TextPrimary = BrushOf(0x2D241E);
    private static readonly Brush TextSecondary = BrushOf(0x7A6D60);
    private static readonly Brush BrandOrange = BrushOf(0xDF6F2C);
    private static readonly Brush BrandOrangeHover = BrushOf(0xCC5E1E);
    private static readonly Brush BrandOrangeSoft = BrushOf(0xFFF1E4);
    private static readonly Brush BrandOrangeBorder = BrushOf(0xE88F52);
    private static readonly Brush DarkCardBg = BrushOf(0x26211D);
    private static readonly Brush DarkKeyBg = BrushOf(0x3B332C);
    private static readonly Brush DarkKeyBorder = BrushOf(0x5A4F45);

    private readonly Callbacks cb;
    private readonly Stopwatch previewClock = Stopwatch.StartNew();
    private readonly List<Border> stepPills = new List<Border>();
    private readonly List<TextBlock> stepLabels = new List<TextBlock>();
    private readonly List<UIElement> stepPages = new List<UIElement>();
    private readonly List<CatChoice> catChoices = new List<CatChoice>();
    private readonly List<DeskChoice> deskChoices = new List<DeskChoice>();

    private Border stageHostStep1, stageHostStep2;
    private Border liveSceneWrapper;
    private Border prevBtn, extraBtn, nextBtn;
    private TextBlock nextBtnText, tryStatusText;
    private int currentStep;
    private int tryKeyHits;
    private int aiDemoIdx, avDemoIdx, designDemoIdx;
    private bool renderHooked;
    private TimeSpan lastRenderTime = TimeSpan.MinValue;

    public CatScene PreviewScene { get; private set; }
    public bool IsLiveTryStep { get { return currentStep == 0; } }

    public WhatsNewWindow(Callbacks callbacks)
    {
        cb = callbacks ?? new Callbacks();
        Title = "星期三的键盘 v" + UpdateManager.CurrentVersionText + " 使用引导";
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        Topmost = false;
        ShowInTaskbar = true;
        Width = 684;
        SizeToContent = SizeToContent.Height;
        FontFamily = UiFont;

        PreviewScene = new CatScene();
        PreviewScene.LabelsEnabled = true;
        PreviewScene.PasswordModeEnabled = false;
        PreviewScene.IdleMinutes = 0;
        if (cb.GetCat != null) PreviewScene.Cat = cb.GetCat();
        if (cb.GetKeyboard != null) PreviewScene.Keyboard = cb.GetKeyboard();
        if (cb.GetMouse != null) PreviewScene.Mouse = cb.GetMouse();

        liveSceneWrapper = BuildPreviewSceneHost();
        Content = BuildRoot();
        SelectStep(0);

        Loaded += delegate { HookRender(true); };
        Closed += delegate { HookRender(false); };
        KeyDown += delegate(object s, KeyEventArgs e)
        {
            if (e.Key == Key.Escape) Close();
        };
    }

    public void NotifyUserKeyStrike()
    {
        tryKeyHits++;
        if (tryStatusText != null)
        {
            tryStatusText.Text = "已响应 " + tryKeyHits + " 次敲击 · 原生高刷 VSync";
        }
    }

    private void HookRender(bool attach)
    {
        if (attach && !renderHooked)
        {
            lastRenderTime = TimeSpan.MinValue;
            CompositionTarget.Rendering += OnPreviewRendering;
            renderHooked = true;
        }
        else if (!attach && renderHooked)
        {
            CompositionTarget.Rendering -= OnPreviewRendering;
            renderHooked = false;
        }
    }

    private void OnPreviewRendering(object sender, EventArgs e)
    {
        RenderingEventArgs args = e as RenderingEventArgs;
        if (args != null)
        {
            if (args.RenderingTime == lastRenderTime) return;
            lastRenderTime = args.RenderingTime;
        }
        if (currentStep > 1) return;
        double now = previewClock.Elapsed.TotalSeconds;
        PreviewScene.Advance(now);
    }

    private Border BuildPreviewSceneHost()
    {
        Canvas canvas = new Canvas
        {
            Width = 306,
            Height = 298,
            ClipToBounds = true,
            Background = Brushes.Transparent
        };
        PreviewScene.Width = 480;
        PreviewScene.Height = 320;
        Canvas.SetLeft(PreviewScene, -75);
        Canvas.SetTop(PreviewScene, -9);
        canvas.Children.Add(PreviewScene);

        Viewbox vb = new Viewbox
        {
            Stretch = Stretch.Uniform,
            Child = canvas,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        Border host = new Border
        {
            Background = Brushes.Transparent,
            Child = vb,
            Cursor = Cursors.Hand
        };
        host.MouseMove += delegate(object s, MouseEventArgs e)
        {
            if (currentStep != 0) return;
            Point pt = e.GetPosition(PreviewScene);
            double now = previewClock.Elapsed.TotalSeconds;
            Vector onMon = new Vector(Math.Max(-1, Math.Min(1, (pt.X - 214.0) / 140.0)), Math.Max(-1, Math.Min(1, (pt.Y - 140.0) / 120.0)));
            PreviewScene.SetDragVisual(true, 0, false);
            PreviewScene.Pointer(pt, e.LeftButton == MouseButtonState.Pressed, e.RightButton == MouseButtonState.Pressed, now, onMon);
        };
        host.MouseLeave += delegate { PreviewScene.SetDragVisual(false, 0, false); };
        host.MouseLeftButtonDown += delegate
        {
            if (currentStep == 0)
            {
                PreviewScene.QuickPat(previewClock.Elapsed.TotalSeconds);
                if (tryStatusText != null) tryStatusText.Text = "摸头贴贴成功 · 开心冒爱心！";
            }
        };
        return host;
    }

    private UIElement BuildRoot()
    {
        Border outer = new Border
        {
            Margin = new Thickness(12),
            Background = ShellBg,
            BorderBrush = ShellBorder,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(16),
            Effect = new DropShadowEffect
            {
                Color = Color.FromRgb(42, 32, 22),
                BlurRadius = 24,
                ShadowDepth = 6,
                Opacity = 0.22
            }
        };

        DockPanel root = new DockPanel { LastChildFill = true };

        Border header = BuildHeader();
        DockPanel.SetDock(header, Dock.Top);
        root.Children.Add(header);

        Border footer = BuildFooter();
        DockPanel.SetDock(footer, Dock.Bottom);
        root.Children.Add(footer);

        ScrollViewer scroll = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Padding = new Thickness(18, 12, 18, 12)
        };

        Grid pageStack = new Grid();
        UIElement p0 = BuildStep1TryPage();
        UIElement p1 = BuildStep2PickPage();
        UIElement p2 = BuildStep3SecretsPage();
        stepPages.Add(p0);
        stepPages.Add(p1);
        stepPages.Add(p2);
        pageStack.Children.Add(p0);
        pageStack.Children.Add(p1);
        pageStack.Children.Add(p2);

        scroll.Content = pageStack;
        root.Children.Add(scroll);

        outer.Child = root;
        return outer;
    }

    private Border BuildHeader()
    {
        Border header = new Border
        {
            Background = ShellBg,
            BorderBrush = DividerBrush,
            BorderThickness = new Thickness(0, 0, 0, 1),
            CornerRadius = new CornerRadius(15, 15, 0, 0),
            Padding = new Thickness(20, 13, 18, 12)
        };
        header.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                try { DragMove(); } catch (Exception) { }
            }
        };

        DockPanel row = new DockPanel { LastChildFill = false };

        StackPanel leftWrap = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        leftWrap.Children.Add(new Border
        {
            Width = 34,
            Height = 34,
            CornerRadius = new CornerRadius(9),
            Background = BrushOf(0xFFF3CE),
            BorderBrush = BrushOf(0xE6C682),
            BorderThickness = new Thickness(1.2),
            Margin = new Thickness(0, 0, 10, 0),
            VerticalAlignment = VerticalAlignment.Center,
            Child = new Image
            {
                Source = BuildCatHeadThumb(CatStyle.Wednesday),
                Width = 26,
                Height = 26,
                Stretch = Stretch.Uniform
            }
        });

        StackPanel titleWrap = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        titleWrap.Children.Add(new TextBlock
        {
            Text = "CATNESDAY · v" + UpdateManager.CurrentVersionText,
            FontSize = 10,
            FontWeight = FontWeights.Bold,
            Foreground = BrandOrange
        });
        titleWrap.Children.Add(new TextBlock
        {
            Text = "欢迎来到星期三的键盘 · 陪你敲完这一周",
            FontSize = 15.5,
            FontWeight = FontWeights.Bold,
            Foreground = TextPrimary,
            Margin = new Thickness(0, 1, 0, 0)
        });
        leftWrap.Children.Add(titleWrap);
        DockPanel.SetDock(leftWrap, Dock.Left);
        row.Children.Add(leftWrap);

        StackPanel pills = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        string[] names = new string[] { "01 实时试玩", "02 挑个搭子", "03 场景秘籍" };
        for (int i = 0; i < names.Length; ++i)
        {
            int idx = i;
            TextBlock tb = new TextBlock
            {
                Text = names[i],
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = TextSecondary,
                VerticalAlignment = VerticalAlignment.Center
            };
            Border pill = new Border
            {
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(11, 5.5, 11, 5.5),
                Margin = new Thickness(6, 0, 0, 0),
                Background = SoftChipBg,
                BorderBrush = CardBorder,
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand,
                Child = tb
            };
            pill.MouseLeftButtonUp += delegate { SelectStep(idx); };
            stepPills.Add(pill);
            stepLabels.Add(tb);
            pills.Children.Add(pill);
        }
        DockPanel.SetDock(pills, Dock.Right);
        row.Children.Add(pills);

        header.Child = row;
        return header;
    }

    // Step 01: Live interactive sandbox stage + 4 fun one-click demo buttons
    private UIElement BuildStep1TryPage()
    {
        Border card = MakePageCard();
        StackPanel sp = new StackPanel();

        DockPanel head = new DockPanel { LastChildFill = false, Margin = new Thickness(0, 0, 0, 10) };
        StackPanel leftText = new StackPanel();
        leftText.Children.Add(new TextBlock
        {
            Text = "现在直接在键盘上敲几个字，或点下方按钮试试手感！",
            FontSize = 13,
            FontWeight = FontWeights.Bold,
            Foreground = TextPrimary
        });
        leftText.Children.Add(new TextBlock
        {
            Text = "原生高刷 VSync 丝滑动画 · 鼠标移到小猫头上可体验摸头贴贴",
            FontSize = 11,
            Foreground = TextSecondary,
            Margin = new Thickness(0, 2, 0, 0)
        });
        DockPanel.SetDock(leftText, Dock.Left);
        head.Children.Add(leftText);

        tryStatusText = new TextBlock
        {
            Text = "等待你的第一次敲击…",
            FontSize = 11,
            FontWeight = FontWeights.SemiBold,
            Foreground = BrandOrange
        };
        Border badge = new Border
        {
            Background = BrandOrangeSoft,
            BorderBrush = BrandOrangeBorder,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9),
            Padding = new Thickness(10, 4, 10, 4),
            VerticalAlignment = VerticalAlignment.Center,
            Child = tryStatusText
        };
        DockPanel.SetDock(badge, Dock.Right);
        head.Children.Add(badge);
        sp.Children.Add(head);

        stageHostStep1 = new Border
        {
            Background = StageBg,
            BorderBrush = DividerBrush,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            Height = 236,
            Padding = new Thickness(8),
            Margin = new Thickness(0, 0, 0, 11)
        };
        sp.Children.Add(stageHostStep1);

        UniformGrid demoBtns = new UniformGrid { Columns = 4, Margin = new Thickness(0) };
        demoBtns.Children.Add(MakeSoftDemoButton("体验 3/4 伸懒腰", delegate
        {
            PreviewScene.StartStretchShowcase(previewClock.Elapsed.TotalSeconds);
            tryStatusText.Text = "正在展示：斜前方 3/4 视角大伸懒腰";
        }));
        demoBtns.Children.Add(MakeSoftDemoButton("轮播 AI 专属角标", delegate
        {
            AiToolKind[] list = new AiToolKind[]
            {
                AiToolKind.Claude, AiToolKind.Antigravity, AiToolKind.Cursor, AiToolKind.Gemini,
                AiToolKind.DeepSeek, AiToolKind.ChatGPT, AiToolKind.Kimi, AiToolKind.Doubao
            };
            string[] labels = new string[] { "Claude", "Antigravity", "Cursor", "Gemini", "DeepSeek", "ChatGPT", "Kimi", "豆包" };
            int idx = aiDemoIdx++ % list.Length;
            PreviewScene.StartPreview(ContextPreviewKind.Ai, previewClock.Elapsed.TotalSeconds, list[idx]);
            tryStatusText.Text = "AI 专属角标预览：" + labels[idx];
        }));
        demoBtns.Children.Add(MakeSoftDemoButton("影音耳机 / 音箱", delegate
        {
            ContextPreviewKind[] list = new ContextPreviewKind[]
            {
                ContextPreviewKind.Headphones, ContextPreviewKind.Speaker, ContextPreviewKind.Popcorn
            };
            string[] labels = new string[] { "耳机听歌模式", "2.5D 复古外放音箱", "看视频捧爆米花" };
            int idx = avDemoIdx++ % list.Length;
            PreviewScene.StartPreview(list[idx], previewClock.Elapsed.TotalSeconds);
            tryStatusText.Text = "影音场景预览：" + labels[idx];
        }));
        demoBtns.Children.Add(MakeSoftDemoButton("PS · CAD 换装", delegate
        {
            bool cad = (designDemoIdx++ % 2) == 1;
            PreviewScene.StartPreview(cad ? ContextPreviewKind.Cad : ContextPreviewKind.Design, previewClock.Elapsed.TotalSeconds);
            tryStatusText.Text = cad ? "工程 CAD：安全帽 + 蓝图卷" : "画图设计：贝雷帽 + 调色盘";
        }));
        sp.Children.Add(demoBtns);

        card.Child = sp;
        return card;
    }

    // Step 02: Live preview on left + Pick Cat & Desk Pair on right
    private UIElement BuildStep2PickPage()
    {
        Border card = MakePageCard();
        Grid grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(228) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(16) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        StackPanel leftCol = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        stageHostStep2 = new Border
        {
            Background = StageBg,
            BorderBrush = DividerBrush,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            Height = 224,
            Padding = new Thickness(6)
        };
        leftCol.Children.Add(stageHostStep2);
        leftCol.Children.Add(new TextBlock
        {
            Text = "点击右侧搭配，桌面小猫立即同步切换",
            FontSize = 10.8,
            Foreground = TextSecondary,
            TextAlignment = TextAlignment.Center,
            Margin = new Thickness(0, 8, 0, 0)
        });
        Grid.SetColumn(leftCol, 0);
        grid.Children.Add(leftCol);

        StackPanel rightCol = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        rightCol.Children.Add(new TextBlock
        {
            Text = "1. 挑一位首发桌面猫咪（皮肤工坊还可自由混搭）",
            FontSize = 12,
            FontWeight = FontWeights.Bold,
            Foreground = TextPrimary,
            Margin = new Thickness(0, 0, 0, 7)
        });

        UniformGrid catGrid = new UniformGrid { Columns = 3, Margin = new Thickness(0, 0, 0, 12) };
        var cats = new[]
        {
            new { Style = CatStyle.Wednesday, Name = "星期三黑猫" },
            new { Style = CatStyle.Ginger, Name = "奶油橘猫" },
            new { Style = CatStyle.JapaneseBobtail, Name = "日系短尾" },
            new { Style = CatStyle.PhotoTabby, Name = "银虎斑缅因" },
            new { Style = CatStyle.AmericanShorthair, Name = "美短" },
            new { Style = CatStyle.SilverShaded, Name = "银渐层" }
        };
        for (int i = 0; i < cats.Length; ++i)
        {
            CatStyle st = cats[i].Style;
            Border c = MakeCatMiniCard(st, cats[i].Name, delegate
            {
                PreviewScene.Cat = st;
                PreviewScene.CustomSkin = null;
                PreviewScene.InvalidateVisual();
                if (cb.SetCat != null) cb.SetCat(st);
                SyncPickSelection();
            });
            catChoices.Add(new CatChoice { Card = c, Style = st });
            catGrid.Children.Add(c);
        }
        rightCol.Children.Add(catGrid);

        rightCol.Children.Add(new TextBlock
        {
            Text = "2. 搭配一套桌面键鼠（含全新苹果妙控）",
            FontSize = 12,
            FontWeight = FontWeights.Bold,
            Foreground = TextPrimary,
            Margin = new Thickness(0, 0, 0, 7)
        });

        UniformGrid deskGrid = new UniformGrid { Columns = 2, Margin = new Thickness(0) };
        var desks = new[]
        {
            new { Name = "苹果妙控极简", Kb = KeyboardStyle.Apple, Ms = MouseStyle.Apple },
            new { Name = "经典奶油复古", Kb = KeyboardStyle.Classic, Ms = MouseStyle.Classic },
            new { Name = "冰蓝电竞霓虹", Kb = KeyboardStyle.Neon, Ms = MouseStyle.Gaming },
            new { Name = "胡桃原木暖棕", Kb = KeyboardStyle.Wood, Ms = MouseStyle.Trackball }
        };
        for (int i = 0; i < desks.Length; ++i)
        {
            KeyboardStyle kb = desks[i].Kb;
            MouseStyle ms = desks[i].Ms;
            TextBlock lbl = new TextBlock
            {
                Text = desks[i].Name,
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = TextPrimary,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            Border chip = new Border
            {
                Background = SoftChipBg,
                BorderBrush = CardBorder,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(8, 8, 8, 8),
                Margin = new Thickness(4, 0, 4, 7),
                Cursor = Cursors.Hand,
                Child = lbl
            };
            chip.MouseLeftButtonUp += delegate
            {
                PreviewScene.Keyboard = kb;
                PreviewScene.Mouse = ms;
                PreviewScene.InvalidateVisual();
                if (cb.SetDeskPair != null) cb.SetDeskPair(kb, ms);
                SyncPickSelection();
            };
            deskChoices.Add(new DeskChoice { Chip = chip, Label = lbl, Keyboard = kb, Mouse = ms });
            deskGrid.Children.Add(chip);
        }
        rightCol.Children.Add(deskGrid);

        Grid.SetColumn(rightCol, 2);
        grid.Children.Add(rightCol);

        card.Child = grid;
        SyncPickSelection();
        return card;
    }

    // Step 03: Quick switches + sleek dark shortcut & gesture cheat sheet
    private UIElement BuildStep3SecretsPage()
    {
        StackPanel wrap = new StackPanel();

        Border topCard = MakePageCard();
        topCard.Margin = new Thickness(0, 0, 0, 11);
        StackPanel switches = new StackPanel();
        switches.Children.Add(new TextBlock
        {
            Text = "按你的工作习惯调整保护与关怀开关",
            FontSize = 12.5,
            FontWeight = FontWeights.Bold,
            Foreground = TextPrimary,
            Margin = new Thickness(0, 0, 0, 9)
        });

        UniformGrid chkGrid = new UniformGrid { Columns = 2 };
        chkGrid.Children.Add(MakeQuickCheck("输入密码自动捂眼（纯本地防窥）",
            cb.GetPasswordMode != null ? cb.GetPasswordMode() : true,
            delegate(bool on) { if (cb.SetPasswordMode != null) cb.SetPasswordMode(on); }));
        chkGrid.Children.Add(MakeQuickCheck("饭点温柔提醒「记得吃饭喵~」",
            cb.GetMealReminder != null ? cb.GetMealReminder() : true,
            delegate(bool on) { if (cb.SetMealReminder != null) cb.SetMealReminder(on); }));
        chkGrid.Children.Add(MakeQuickCheck("久坐 45 分钟举杯喝水 / 伸懒腰",
            cb.GetBreakReminderEnabled != null ? cb.GetBreakReminderEnabled() : true,
            delegate(bool on) { if (cb.SetBreakReminderEnabled != null) cb.SetBreakReminderEnabled(on); }));
        chkGrid.Children.Add(MakeQuickCheck("全屏游戏 / 视频 / 投屏自动隐身",
            cb.GetAutoHideFullscreen != null ? cb.GetAutoHideFullscreen() : false,
            delegate(bool on) { if (cb.SetAutoHideFullscreen != null) cb.SetAutoHideFullscreen(on); }));
        switches.Children.Add(chkGrid);
        topCard.Child = switches;
        wrap.Children.Add(topCard);

        // Sleek dark cheat-sheet card
        Border darkCard = new Border
        {
            Background = DarkCardBg,
            CornerRadius = new CornerRadius(14),
            Padding = new Thickness(18, 14, 18, 14)
        };
        StackPanel darkStack = new StackPanel();
        darkStack.Children.Add(new TextBlock
        {
            Text = "高频快捷键与手势速查",
            FontSize = 12.5,
            FontWeight = FontWeights.Bold,
            Foreground = Brushes.White,
            Margin = new Thickness(0, 0, 0, 10)
        });
        darkStack.Children.Add(MakeShortcutRow(new[] { "Ctrl", "Alt", "H" }, "一键老板键：秒速隐藏 / 呼出桌面小猫"));
        darkStack.Children.Add(MakeShortcutRow(new[] { "按住 Alt" }, "鼠标穿透模式下临时破穿透，直接拖动位置或右键设置"));
        darkStack.Children.Add(MakeShortcutRow(new[] { "轻滑 / 长按 0.2s" }, "轻滑摸头贴贴冒爱心 · 长按提起后颈自由拖动"));
        darkStack.Children.Add(MakeShortcutRow(new[] { "右键小猫" }, "打开 5 标签设置页（支持百分比与分钟级时间直接手输）"));
        darkCard.Child = darkStack;
        wrap.Children.Add(darkCard);

        return wrap;
    }

    private Border BuildFooter()
    {
        Border footer = new Border
        {
            Background = ShellBg,
            BorderBrush = DividerBrush,
            BorderThickness = new Thickness(0, 1, 0, 0),
            CornerRadius = new CornerRadius(0, 0, 15, 15),
            Padding = new Thickness(20, 11, 18, 11)
        };
        DockPanel row = new DockPanel { LastChildFill = false };

        TextBlock hint = new TextBlock
        {
            Text = "托盘右键「新手与新功能引导…」随时重开",
            FontSize = 11,
            Foreground = TextSecondary,
            VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(hint, Dock.Left);
        row.Children.Add(hint);

        StackPanel right = new StackPanel { Orientation = Orientation.Horizontal };

        prevBtn = MakeFooterButton("← 上一步", false, delegate { SelectStep(Math.Max(0, currentStep - 1)); });
        prevBtn.Margin = new Thickness(0, 0, 8, 0);
        right.Children.Add(prevBtn);

        extraBtn = MakeFooterButton("打开场景互动", false, delegate
        {
            Close();
            if (cb.OpenContextSettings != null) cb.OpenContextSettings();
        });
        extraBtn.Margin = new Thickness(0, 0, 8, 0);
        right.Children.Add(extraBtn);

        nextBtn = MakeFooterButton("下一步：挑个搭子 →", true, delegate
        {
            if (currentStep < 2) SelectStep(currentStep + 1);
            else Close();
        }, out nextBtnText);
        right.Children.Add(nextBtn);

        DockPanel.SetDock(right, Dock.Right);
        row.Children.Add(right);
        footer.Child = row;
        return footer;
    }

    private void SelectStep(int step)
    {
        currentStep = Math.Max(0, Math.Min(2, step));
        for (int i = 0; i < stepPages.Count; ++i)
        {
            bool active = i == currentStep;
            stepPages[i].Visibility = active ? Visibility.Visible : Visibility.Collapsed;
            stepPills[i].Background = active ? BrandOrange : SoftChipBg;
            stepPills[i].BorderBrush = active ? BrandOrange : CardBorder;
            stepLabels[i].Foreground = active ? Brushes.White : TextSecondary;
        }

        // Move the single live VSync CatScene host cleanly between Step 1 and Step 2
        if (stageHostStep1 != null && stageHostStep1.Child == liveSceneWrapper) stageHostStep1.Child = null;
        if (stageHostStep2 != null && stageHostStep2.Child == liveSceneWrapper) stageHostStep2.Child = null;
        if (currentStep == 0 && stageHostStep1 != null) stageHostStep1.Child = liveSceneWrapper;
        else if (currentStep == 1 && stageHostStep2 != null) stageHostStep2.Child = liveSceneWrapper;

        if (prevBtn != null) prevBtn.Visibility = currentStep > 0 ? Visibility.Visible : Visibility.Collapsed;
        if (extraBtn != null) extraBtn.Visibility = currentStep > 0 ? Visibility.Visible : Visibility.Collapsed;
        if (nextBtnText != null)
        {
            if (currentStep == 0) nextBtnText.Text = "下一步：挑个搭子 →";
            else if (currentStep == 1) nextBtnText.Text = "下一步：场景秘籍 →";
            else nextBtnText.Text = "开始桌面陪伴";
        }
    }

    private void SyncPickSelection()
    {
        for (int i = 0; i < catChoices.Count; ++i)
        {
            bool on = catChoices[i].Style == PreviewScene.Cat;
            catChoices[i].Card.BorderBrush = on ? BrandOrange : CardBorder;
            catChoices[i].Card.Background = on ? BrandOrangeSoft : CardBg;
        }
        for (int i = 0; i < deskChoices.Count; ++i)
        {
            bool on = deskChoices[i].Keyboard == PreviewScene.Keyboard && deskChoices[i].Mouse == PreviewScene.Mouse;
            deskChoices[i].Chip.BorderBrush = on ? BrandOrange : CardBorder;
            deskChoices[i].Chip.Background = on ? BrandOrangeSoft : SoftChipBg;
            deskChoices[i].Label.Foreground = on ? BrandOrange : TextPrimary;
        }
    }

    private static Border MakePageCard()
    {
        return new Border
        {
            Background = CardBg,
            BorderBrush = CardBorder,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(14),
            Padding = new Thickness(16, 14, 16, 14)
        };
    }

    private static Border MakeCatMiniCard(CatStyle style, string name, Action onClick)
    {
        DrawingImage thumb = BuildCatHeadThumb(style);
        StackPanel sp = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
        sp.Children.Add(new Image
        {
            Source = thumb,
            Width = 38,
            Height = 36,
            Stretch = Stretch.Uniform,
            Margin = new Thickness(0, 0, 0, 4)
        });
        sp.Children.Add(new TextBlock
        {
            Text = name,
            FontSize = 11,
            FontWeight = FontWeights.SemiBold,
            Foreground = TextPrimary,
            HorizontalAlignment = HorizontalAlignment.Center
        });
        Border card = new Border
        {
            Background = CardBg,
            BorderBrush = CardBorder,
            BorderThickness = new Thickness(1.3),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(6, 7, 6, 7),
            Margin = new Thickness(4, 0, 4, 7),
            Cursor = Cursors.Hand,
            Child = sp
        };
        card.MouseLeftButtonUp += delegate { onClick(); };
        return card;
    }

    private static DrawingImage BuildCatHeadThumb(CatStyle style)
    {
        DrawingGroup group = new DrawingGroup();
        using (DrawingContext dc = group.Open())
        {
            dc.PushClip(new RectangleGeometry(new Rect(148, 22, 132, 128)));
            CatMood calm = new CatMood();
            Point lp = new Point(191, 226), rp = new Point(237, 226);
            if (style == CatStyle.PhotoTabby) TabbyArt.Draw(dc, 0, 0, 0, 0, lp, rp, 0, 0, null, -1, calm);
            else if (style == CatStyle.JapaneseBobtail) BobtailArt.Draw(dc, 0, 0, 0, 0, lp, rp, 0, 0, null, -1, calm);
            else CatArt.DrawStyled(dc, style, 0, 0, 0, 0, lp, rp, 0, 0, -1, null, calm);
            dc.Pop();
        }
        group.Freeze();
        DrawingImage img = new DrawingImage(group);
        img.Freeze();
        return img;
    }

    private static CheckBox MakeQuickCheck(string text, bool initial, Action<bool> onChanged)
    {
        CheckBox chk = new CheckBox
        {
            Content = new TextBlock
            {
                Text = text,
                FontSize = 11.5,
                Foreground = TextPrimary,
                TextWrapping = TextWrapping.Wrap
            },
            IsChecked = initial,
            Margin = new Thickness(0, 4, 10, 4),
            VerticalContentAlignment = VerticalAlignment.Center,
            Cursor = Cursors.Hand
        };
        chk.Checked += delegate { onChanged(true); };
        chk.Unchecked += delegate { onChanged(false); };
        return chk;
    }

    private static UIElement MakeShortcutRow(string[] keys, string desc)
    {
        DockPanel row = new DockPanel { LastChildFill = true, Margin = new Thickness(0, 0, 0, 8) };
        StackPanel keyWrap = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, MinWidth = 148 };
        for (int i = 0; i < keys.Length; ++i)
        {
            if (i > 0)
            {
                keyWrap.Children.Add(new TextBlock
                {
                    Text = "+",
                    FontSize = 11,
                    Foreground = BrushOf(0xA6998C),
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(4, 0, 4, 0)
                });
            }
            keyWrap.Children.Add(new Border
            {
                Background = DarkKeyBg,
                BorderBrush = DarkKeyBorder,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(7, 2.5, 7, 2.5),
                Child = new TextBlock
                {
                    Text = keys[i],
                    FontSize = 10.5,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = Brushes.White
                }
            });
        }
        DockPanel.SetDock(keyWrap, Dock.Left);
        row.Children.Add(keyWrap);

        row.Children.Add(new TextBlock
        {
            Text = desc,
            FontSize = 11.2,
            Foreground = BrushOf(0xE2D8CC),
            VerticalAlignment = VerticalAlignment.Center,
            TextWrapping = TextWrapping.Wrap
        });
        return row;
    }

    private static Border MakeSoftDemoButton(string text, Action onClick)
    {
        Border b = new Border
        {
            Background = SoftChipBg,
            BorderBrush = CardBorder,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9),
            Padding = new Thickness(6, 7.5, 6, 7.5),
            Margin = new Thickness(4, 0, 4, 0),
            Cursor = Cursors.Hand,
            Child = new TextBlock
            {
                Text = text,
                FontSize = 11.2,
                FontWeight = FontWeights.SemiBold,
                Foreground = TextPrimary,
                HorizontalAlignment = HorizontalAlignment.Center
            }
        };
        b.MouseEnter += delegate { b.Background = BrandOrangeSoft; b.BorderBrush = BrandOrangeBorder; };
        b.MouseLeave += delegate { b.Background = SoftChipBg; b.BorderBrush = CardBorder; };
        b.MouseLeftButtonUp += delegate { onClick(); };
        return b;
    }

    private static Border MakeFooterButton(string text, bool primary, Action onClick)
    {
        TextBlock unused;
        return MakeFooterButton(text, primary, onClick, out unused);
    }

    private static Border MakeFooterButton(string text, bool primary, Action onClick, out TextBlock labelOut)
    {
        Brush normalBg = primary ? BrandOrange : CardBg;
        Brush hoverBg = primary ? BrandOrangeHover : BrandOrangeSoft;
        labelOut = new TextBlock
        {
            Text = text,
            FontSize = 12,
            FontWeight = FontWeights.SemiBold,
            Foreground = primary ? Brushes.White : TextPrimary,
            VerticalAlignment = VerticalAlignment.Center
        };
        Border btn = new Border
        {
            Background = normalBg,
            BorderBrush = primary ? BrandOrangeHover : CardBorder,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9),
            Padding = new Thickness(14, 6.5, 14, 6.5),
            Cursor = Cursors.Hand,
            Child = labelOut
        };
        btn.MouseEnter += delegate { btn.Background = hoverBg; };
        btn.MouseLeave += delegate { btn.Background = normalBg; };
        btn.MouseLeftButtonUp += delegate { onClick(); };
        return btn;
    }

    private static SolidColorBrush BrushOf(int rgb)
    {
        SolidColorBrush b = new SolidColorBrush(Color.FromRgb((byte)((rgb >> 16) & 255), (byte)((rgb >> 8) & 255), (byte)(rgb & 255)));
        b.Freeze();
        return b;
    }
}
