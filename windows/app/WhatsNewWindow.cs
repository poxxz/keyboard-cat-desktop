using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

// First-launch "What's New & Visual Quick Guide" modal for major feature updates (v1.9+).
// Matches the warm cream aesthetic of SettingsWindow with pure WPF vector mini-diagrams.
internal sealed class WhatsNewWindow : Window
{
    internal const string ReleaseNotesId = "1.9.1";

    private static readonly FontFamily UiFont = new FontFamily("Microsoft YaHei UI, Segoe UI");
    private static readonly Brush ShellBg = BrushOf(0xFBF7EF);
    private static readonly Brush ShellBorder = BrushOf(0xE4D7C3);
    private static readonly Brush HeaderBg = BrushOf(0xF5EFE2);
    private static readonly Brush CardBg = BrushOf(0xFFFFFF);
    private static readonly Brush CardSoftBg = BrushOf(0xF7F1E5);
    private static readonly Brush CardBorder = BrushOf(0xE8DCC9);
    private static readonly Brush DividerBrush = BrushOf(0xECE2D2);
    private static readonly Brush TextPrimary = BrushOf(0x2F2721);
    private static readonly Brush TextSecondary = BrushOf(0x73665A);
    private static readonly Brush AccentAmber = BrushOf(0xE89D2D);
    private static readonly Brush AccentAmberHover = BrushOf(0xD98B1E);
    private static readonly Brush AccentAmberSoft = BrushOf(0xFFF3D8);
    private static readonly Brush AccentAmberText = BrushOf(0x9E5E0B);
    private static readonly Brush CatDark = BrushOf(0x26211F);
    private static readonly Brush CatEyeGold = BrushOf(0xF2B830);
    private static readonly Brush CoralSoft = BrushOf(0xE46F5E);
    private static readonly Brush SkySoft = BrushOf(0x5CA8DC);
    private static readonly Brush MintSoft = BrushOf(0x4EA97B);
    private static readonly Brush VioletSoft = BrushOf(0x8D74D6);

    private readonly Action onOpenContextPreview;

    public WhatsNewWindow(Action openContextPreview)
    {
        onOpenContextPreview = openContextPreview;
        Title = "键盘小黑猫 v1.9 更新说明与使用简图";
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        Topmost = true;
        ShowInTaskbar = false;
        Width = 608;
        SizeToContent = SizeToContent.Height;
        FontFamily = UiFont;

        Content = BuildRoot();
        KeyDown += delegate(object s, KeyEventArgs e)
        {
            if (e.Key == Key.Escape) Close();
        };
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
                BlurRadius = 22,
                ShadowDepth = 5,
                Opacity = 0.22
            }
        };

        DockPanel root = new DockPanel { LastChildFill = true };

        // Top draggable header banner
        Border header = BuildHeader();
        DockPanel.SetDock(header, Dock.Top);
        root.Children.Add(header);

        // Bottom action footer
        Border footer = BuildFooter();
        DockPanel.SetDock(footer, Dock.Bottom);
        root.Children.Add(footer);

        // Scrollable main content (auto-fits on standard screens, scrolls safely on compact/high-DPI screens)
        ScrollViewer scroll = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Padding = new Thickness(18, 14, 18, 12)
        };
        StackPanel body = new StackPanel();
        body.Children.Add(BuildQuickGuideSection());
        body.Children.Add(BuildHighlightsSection());
        scroll.Content = body;
        root.Children.Add(scroll);

        outer.Child = root;
        return outer;
    }

    private Border BuildHeader()
    {
        Border header = new Border
        {
            Background = HeaderBg,
            BorderBrush = DividerBrush,
            BorderThickness = new Thickness(0, 0, 0, 1),
            CornerRadius = new CornerRadius(15, 15, 0, 0),
            Padding = new Thickness(18, 13, 14, 13)
        };
        header.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                try { DragMove(); } catch (Exception) { }
            }
        };

        DockPanel row = new DockPanel { LastChildFill = true };

        // Close button
        Border closeBtn = new Border
        {
            Width = 28,
            Height = 28,
            CornerRadius = new CornerRadius(8),
            Background = Brushes.Transparent,
            Cursor = Cursors.Hand,
            VerticalAlignment = VerticalAlignment.Center,
            Child = new TextBlock
            {
                Text = "×",
                FontSize = 18,
                FontWeight = FontWeights.SemiBold,
                Foreground = TextSecondary,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, -2, 0, 0)
            }
        };
        closeBtn.MouseEnter += delegate { closeBtn.Background = BrushOf(0xEAE0CF); };
        closeBtn.MouseLeave += delegate { closeBtn.Background = Brushes.Transparent; };
        closeBtn.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
            Close();
        };
        DockPanel.SetDock(closeBtn, Dock.Right);
        row.Children.Add(closeBtn);

        // Left cat badge + title
        StackPanel left = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        left.Children.Add(BuildHeaderCatBadge());

        StackPanel titleStack = new StackPanel { Margin = new Thickness(11, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
        StackPanel titleLine = new StackPanel { Orientation = Orientation.Horizontal };
        titleLine.Children.Add(new TextBlock
        {
            Text = "键盘小黑猫 v" + UpdateManager.CurrentVersionText + " 大版本更新",
            FontSize = 15.5,
            FontWeight = FontWeights.Bold,
            Foreground = TextPrimary,
            VerticalAlignment = VerticalAlignment.Center
        });
        titleLine.Children.Add(new Border
        {
            Background = AccentAmberSoft,
            BorderBrush = BrushOf(0xF0C97E),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(6, 1, 6, 1),
            Margin = new Thickness(8, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center,
            Child = new TextBlock
            {
                Text = "全新升级",
                FontSize = 10.5,
                FontWeight = FontWeights.Bold,
                Foreground = AccentAmberText
            }
        });
        titleStack.Children.Add(titleLine);
        titleStack.Children.Add(new TextBlock
        {
            Text = "12 种真实猫咪自然行为 · 全本地电脑场景互动 · 温柔健康关怀",
            FontSize = 11.5,
            Foreground = TextSecondary,
            Margin = new Thickness(0, 3, 0, 0)
        });
        left.Children.Add(titleStack);
        row.Children.Add(left);

        header.Child = row;
        return header;
    }

    private UIElement BuildQuickGuideSection()
    {
        StackPanel sec = new StackPanel { Margin = new Thickness(0, 0, 0, 14) };
        sec.Children.Add(MakeSectionTitle("使用说明简图", "4 步快速玩转桌面小猫"));

        UniformGrid grid = new UniformGrid { Columns = 4, Margin = new Thickness(-4, 0, -4, 0) };
        grid.Children.Add(MakeDiagramCard(
            BuildPetDragDiagram(),
            "1. 摸头与拖动",
            "轻滑摸头贴贴\n长按 0.2 秒提后颈"));
        grid.Children.Add(MakeDiagramCard(
            BuildSettingsDiagram(),
            "2. 右键开设置",
            "换皮肤 / 调外设\n「场景互动」可预览"));
        grid.Children.Add(MakeDiagramCard(
            BuildContextDiagram(),
            "3. 场景自动联动",
            "听歌 / 视频 / 会议\nPS·CAD·AI 自动换装"));
        grid.Children.Add(MakeDiagramCard(
            BuildWellnessDiagram(),
            "4. 关怀与隐私",
            "饭点喝水 20 秒淡出\n纯本地 · 输密码捂眼"));
        sec.Children.Add(grid);
        return sec;
    }

    private UIElement BuildHighlightsSection()
    {
        StackPanel sec = new StackPanel();
        sec.Children.Add(MakeSectionTitle("v1.9 本次更新内容", "已全部就绪，立即生效"));

        UniformGrid grid = new UniformGrid { Columns = 2, Margin = new Thickness(-5, 0, -5, 0) };
        grid.Children.Add(MakeFeatureCard(
            AccentAmber,
            "12 种真实猫咪自然行为",
            "斜前方 3/4 视角大伸懒腰（微颤+收尾小哈欠）、飞机耳大哈欠、慢眨眼、踩奶、揣手手、舔爪洗脸、2.5D 毛线球、推陶瓷杯与追虫。"));
        grid.Children.Add(MakeFeatureCard(
            SkySoft,
            "实时音频与影音联动",
            "WASAPI 本地识别耳机与外放；听歌戴耳机或摆 2.5D 复古音箱，看视频捧爆米花并在戴耳机时自动叠戴耳机。"));
        grid.Children.Add(MakeFeatureCard(
            CoralSoft,
            "办公 · 设计 · CAD · AI 互动",
            "PS/Figma/剪映戴画家贝雷帽配调色盘；CAD/3D 戴安全帽配蓝图卷且连续 25 分钟提醒 Ctrl+S 保存；支持会议、Claude/AI 与游戏。"));
        grid.Children.Add(MakeFeatureCard(
            MintSoft,
            "温柔健康关怀与设置页预览",
            "到饭点暖心提醒「记得吃饭喵~」，久坐轮换举冰水杯或带做伸懒腰；20 秒未点击自动淡出，设置页新增 10 项一键预览。"));
        sec.Children.Add(grid);
        return sec;
    }

    private Border BuildFooter()
    {
        Border footer = new Border
        {
            Background = HeaderBg,
            BorderBrush = DividerBrush,
            BorderThickness = new Thickness(0, 1, 0, 0),
            CornerRadius = new CornerRadius(0, 0, 15, 15),
            Padding = new Thickness(18, 11, 18, 11)
        };

        DockPanel row = new DockPanel { LastChildFill = false };

        TextBlock tip = new TextBlock
        {
            Text = "提示：可在托盘右键菜单随时重看本指南",
            FontSize = 11,
            Foreground = TextSecondary,
            VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(tip, Dock.Left);
        row.Children.Add(tip);

        StackPanel btns = new StackPanel { Orientation = Orientation.Horizontal };

        Border previewBtn = MakeActionButton("打开「场景互动」预览", false, delegate
        {
            Close();
            if (onOpenContextPreview != null) onOpenContextPreview();
        });
        previewBtn.Margin = new Thickness(0, 0, 8, 0);
        btns.Children.Add(previewBtn);

        Border okBtn = MakeActionButton("知道了，开始体验", true, delegate { Close(); });
        btns.Children.Add(okBtn);

        DockPanel.SetDock(btns, Dock.Right);
        row.Children.Add(btns);

        footer.Child = row;
        return footer;
    }

    private static UIElement MakeSectionTitle(string title, string sub)
    {
        DockPanel row = new DockPanel { LastChildFill = false, Margin = new Thickness(0, 0, 0, 8) };
        TextBlock t = new TextBlock
        {
            Text = title,
            FontSize = 13,
            FontWeight = FontWeights.Bold,
            Foreground = TextPrimary,
            VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(t, Dock.Left);
        row.Children.Add(t);

        TextBlock s = new TextBlock
        {
            Text = sub,
            FontSize = 11,
            Foreground = TextSecondary,
            VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(s, Dock.Right);
        row.Children.Add(s);
        return row;
    }

    private static Border MakeDiagramCard(UIElement diagram, string title, string caption)
    {
        StackPanel sp = new StackPanel { HorizontalAlignment = HorizontalAlignment.Stretch };
        Border canvasWrap = new Border
        {
            Background = CardSoftBg,
            BorderBrush = DividerBrush,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9),
            Height = 66,
            Margin = new Thickness(0, 0, 0, 7),
            Child = diagram
        };
        sp.Children.Add(canvasWrap);
        sp.Children.Add(new TextBlock
        {
            Text = title,
            FontSize = 11.5,
            FontWeight = FontWeights.Bold,
            Foreground = TextPrimary,
            TextAlignment = TextAlignment.Center
        });
        sp.Children.Add(new TextBlock
        {
            Text = caption,
            FontSize = 10.2,
            Foreground = TextSecondary,
            TextAlignment = TextAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
            LineHeight = 14.5,
            Margin = new Thickness(0, 3, 0, 0)
        });
        return new Border
        {
            Background = CardBg,
            BorderBrush = CardBorder,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(11),
            Padding = new Thickness(7, 7, 7, 8),
            Margin = new Thickness(4, 0, 4, 0),
            Child = sp
        };
    }

    private static Border MakeFeatureCard(Brush accent, string title, string desc)
    {
        DockPanel row = new DockPanel { LastChildFill = true };
        Border bar = new Border
        {
            Width = 3.5,
            CornerRadius = new CornerRadius(2),
            Background = accent,
            Margin = new Thickness(0, 2, 9, 2)
        };
        DockPanel.SetDock(bar, Dock.Left);
        row.Children.Add(bar);

        StackPanel sp = new StackPanel();
        sp.Children.Add(new TextBlock
        {
            Text = title,
            FontSize = 12,
            FontWeight = FontWeights.Bold,
            Foreground = TextPrimary
        });
        sp.Children.Add(new TextBlock
        {
            Text = desc,
            FontSize = 10.8,
            Foreground = TextSecondary,
            TextWrapping = TextWrapping.Wrap,
            LineHeight = 16,
            Margin = new Thickness(0, 3.5, 0, 0)
        });
        row.Children.Add(sp);

        return new Border
        {
            Background = CardBg,
            BorderBrush = CardBorder,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(11),
            Padding = new Thickness(10, 9, 10, 9),
            Margin = new Thickness(5, 0, 5, 8),
            Child = row
        };
    }

    private static Border MakeActionButton(string text, bool primary, Action onClick)
    {
        Brush normalBg = primary ? AccentAmber : CardBg;
        Brush hoverBg = primary ? AccentAmberHover : AccentAmberSoft;
        Border btn = new Border
        {
            Background = normalBg,
            BorderBrush = primary ? AccentAmberHover : CardBorder,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9),
            Padding = new Thickness(13, 6.5, 13, 6.5),
            Cursor = Cursors.Hand,
            Child = new TextBlock
            {
                Text = text,
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Foreground = primary ? Brushes.White : TextPrimary,
                VerticalAlignment = VerticalAlignment.Center
            }
        };
        btn.MouseEnter += delegate { btn.Background = hoverBg; };
        btn.MouseLeave += delegate { btn.Background = normalBg; };
        btn.MouseLeftButtonUp += delegate { onClick(); };
        return btn;
    }

    // --- Pure WPF Vector Mini-Illustrations (Zero Emojis, Crisp at Every DPI) ---

    private static UIElement BuildHeaderCatBadge()
    {
        Canvas c = new Canvas { Width = 38, Height = 38 };
        c.Children.Add(new Border
        {
            Width = 38,
            Height = 38,
            CornerRadius = new CornerRadius(11),
            Background = AccentAmberSoft,
            BorderBrush = BrushOf(0xEFCA83),
            BorderThickness = new Thickness(1)
        });
        AddPath(c, "M 10,16 L 10,8.5 L 15.5,13 Q 19,12 22.5,13 L 28,8.5 L 28,16 C 30.2,18.2 30.8,21.5 29.8,24.5 C 28.4,28.8 24.4,30.8 19,30.8 C 13.6,30.8 9.6,28.8 8.2,24.5 C 7.2,21.5 7.8,18.2 10,16 Z", CatDark, null, 0);
        AddEllipse(c, 12.6, 18.8, 4.4, 4.6, CatEyeGold, null, 0);
        AddEllipse(c, 21.0, 18.8, 4.4, 4.6, CatEyeGold, null, 0);
        AddEllipse(c, 14.3, 19.6, 1.5, 3.0, CatDark, null, 0);
        AddEllipse(c, 22.7, 19.6, 1.5, 3.0, CatDark, null, 0);
        // Little amber sparkle star
        AddPath(c, "M 32.5,5.5 L 33.4,8.2 L 36.1,9.1 L 33.4,10.0 L 32.5,12.7 L 31.6,10.0 L 28.9,9.1 L 31.6,8.2 Z", AccentAmber, null, 0);
        return c;
    }

    private static UIElement BuildPetDragDiagram()
    {
        Canvas c = new Canvas { Width = 112, Height = 62, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        // Cute cat head with happy smiling eyes
        AddPath(c, "M 34,27 L 34,17 L 42,23 Q 48,21.5 54,23 L 62,17 L 62,27 C 65,30 65.5,35 64,40 C 62,46.5 56,49.5 48,49.5 C 40,49.5 34,46.5 32,40 C 30.5,35 31,30 34,27 Z", CatDark, null, 0);
        AddPath(c, "M 38,34 Q 42,30.5 45.5,34", null, CatEyeGold, 1.8);
        AddPath(c, "M 50.5,34 Q 54,30.5 58,34", null, CatEyeGold, 1.8);
        // Floating coral heart (petting)
        AddPath(c, "M 22,22 C 22,19 18,18.5 17.5,21.5 C 17,18.5 13,19 13,22 C 13,25.5 17.5,28.5 17.5,28.5 C 17.5,28.5 22,25.5 22,22 Z", CoralSoft, null, 0);
        // Gentle rub wave above head
        AddPath(c, "M 35,12 Q 48,7.5 61,12", null, AccentAmber, 1.6);
        // Upward drag arrow on the right (scruff drag)
        AddPath(c, "M 79,45 L 79,20 M 73.5,25.5 L 79,19.5 L 84.5,25.5", null, SkySoft, 1.9);
        AddPath(c, "M 73,48 L 85,48", null, BrushOf(0xC9B9A2), 1.6);
        return c;
    }

    private static UIElement BuildSettingsDiagram()
    {
        Canvas c = new Canvas { Width = 112, Height = 62, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        // Cream mouse on left with right-click highlighted in amber
        Border mouseBody = new Border
        {
            Width = 24,
            Height = 34,
            CornerRadius = new CornerRadius(11),
            Background = CardBg,
            BorderBrush = BrushOf(0xB5A48E),
            BorderThickness = new Thickness(1.3)
        };
        Canvas.SetLeft(mouseBody, 14);
        Canvas.SetTop(mouseBody, 15);
        c.Children.Add(mouseBody);
        AddPath(c, "M 26,16 L 26,29 L 37,29 C 37,21 33,16 26,16 Z", AccentAmber, null, 0);
        AddPath(c, "M 15,29 L 37,29 M 26,16 L 26,29", null, BrushOf(0xB5A48E), 1.1);
        // Arrow to mini settings panel
        AddPath(c, "M 42,32 L 52,32 M 48.5,28.5 L 52.5,32 L 48.5,35.5", null, AccentAmber, 1.7);
        // Mini settings card
        Border win = new Border
        {
            Width = 44,
            Height = 38,
            CornerRadius = new CornerRadius(6),
            Background = CardBg,
            BorderBrush = BrushOf(0xC6B79F),
            BorderThickness = new Thickness(1.2)
        };
        Canvas.SetLeft(win, 57);
        Canvas.SetTop(win, 13);
        c.Children.Add(win);
        // Left mini sidebar + highlighted 4th tab
        AddRect(c, 58.2, 14.2, 12, 35.6, HeaderBg, null, 0, 4);
        AddRect(c, 60, 34, 8.5, 4.5, AccentAmber, null, 0, 2);
        AddRect(c, 60, 20, 8.5, 3, BrushOf(0xD4C7B2), null, 0, 1.5);
        AddRect(c, 60, 27, 8.5, 3, BrushOf(0xD4C7B2), null, 0, 1.5);
        // Mini content lines
        AddRect(c, 74, 20, 22, 6, AccentAmberSoft, BrushOf(0xE8C882), 0.8, 3);
        AddRect(c, 74, 30, 10, 6, CardSoftBg, DividerBrush, 0.8, 2.5);
        AddRect(c, 86, 30, 10, 6, CardSoftBg, DividerBrush, 0.8, 2.5);
        AddRect(c, 74, 39, 22, 5, CardSoftBg, DividerBrush, 0.8, 2.5);
        return c;
    }

    private static UIElement BuildContextDiagram()
    {
        Canvas c = new Canvas { Width = 112, Height = 62, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        // Mini cat with headphones
        AddPath(c, "M 42,32 L 42,24 L 48,28.5 Q 53,27.5 58,28.5 L 64,24 L 64,32 C 66.5,34.5 67,39 65.5,43 C 64,48 59,50.5 53,50.5 C 47,50.5 42,48 40.5,43 C 39,39 39.5,34.5 42,32 Z", CatDark, null, 0);
        AddEllipse(c, 45.8, 35.5, 4.0, 4.2, CatEyeGold, null, 0);
        AddEllipse(c, 56.2, 35.5, 4.0, 4.2, CatEyeGold, null, 0);
        // Headphones band & cups
        AddPath(c, "M 37.5,37 C 37.5,20 44,16 53,16 C 62,16 68.5,20 68.5,37", null, BrushOf(0x4C413A), 2.5);
        AddRect(c, 34, 33, 5.5, 11.5, AccentAmber, BrushOf(0x4C413A), 1.0, 2.5);
        AddRect(c, 66.5, 33, 5.5, 11.5, AccentAmber, BrushOf(0x4C413A), 1.0, 2.5);
        // Floating music note (left)
        AddPath(c, "M 22,30 L 22,18 L 28,16.5", null, CoralSoft, 1.8);
        AddEllipse(c, 17.5, 28.5, 5.0, 3.8, CoralSoft, null, 0);
        // Floating AI/CAD star (right top)
        AddPath(c, "M 86,15 L 87.8,20.2 L 93,22 L 87.8,23.8 L 86,29 L 84.2,23.8 L 79,22 L 84.2,20.2 Z", VioletSoft, null, 0);
        // Tiny blueprint/palette badge (right bottom)
        AddRect(c, 79, 36, 17, 13, SkySoft, BrushOf(0x3672A6), 1.0, 3);
        AddPath(c, "M 82,42 L 93,42 M 87,38.5 L 87,46.5", null, Brushes.White, 1.0);
        return c;
    }

    private static UIElement BuildWellnessDiagram()
    {
        Canvas c = new Canvas { Width = 112, Height = 62, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        // Warm ceramic meal bowl (left)
        AddPath(c, "M 16,32 C 18,22 38,22 40,32 Z", CardBg, BrushOf(0xC9B9A2), 1.0);
        AddPath(c, "M 14,32 L 42,32 C 41,42 35,47 28,47 C 21,47 15,42 14,32 Z", CoralSoft, BrushOf(0xB44E40), 1.1);
        AddPath(c, "M 23,19 Q 25,15 23,12 M 31,19 Q 33,15 31,12", null, BrushOf(0xC9B9A2), 1.3);
        // Frosted water cup with straw (middle)
        AddPath(c, "M 55,14 L 58,24", null, CoralSoft, 1.8);
        AddPath(c, "M 49,24 L 65,24 L 63,46 Q 57,48 51,46 Z", BrushOf(0xE0F4FF), SkySoft, 1.1);
        AddPath(c, "M 50.5,31 L 63.5,31 L 62.2,45 Q 57,46.8 51.8,45 Z", SkySoft, null, 0);
        // Local privacy shield (right)
        AddPath(c, "M 86,16 L 98,20.5 L 98,32 C 98,39.5 92.5,45 86,47.5 C 79.5,45 74,39.5 74,32 L 74,20.5 Z", BrushOf(0xE1F5EB), MintSoft, 1.5);
        AddPath(c, "M 81.5,31.5 L 85,35 L 91.5,27.5", null, MintSoft, 2.0);
        return c;
    }

    private static void AddPath(Canvas c, string data, Brush fill, Brush stroke, double thickness)
    {
        Path p = new Path
        {
            Data = Geometry.Parse(data),
            Fill = fill,
            Stroke = stroke,
            StrokeThickness = thickness,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            StrokeLineJoin = PenLineJoin.Round
        };
        c.Children.Add(p);
    }

    private static void AddEllipse(Canvas c, double x, double y, double w, double h, Brush fill, Brush stroke, double thickness)
    {
        Ellipse e = new Ellipse { Width = w, Height = h, Fill = fill, Stroke = stroke, StrokeThickness = thickness };
        Canvas.SetLeft(e, x);
        Canvas.SetTop(e, y);
        c.Children.Add(e);
    }

    private static void AddRect(Canvas c, double x, double y, double w, double h, Brush fill, Brush stroke, double thickness, double radius)
    {
        Rectangle r = new Rectangle
        {
            Width = w,
            Height = h,
            RadiusX = radius,
            RadiusY = radius,
            Fill = fill,
            Stroke = stroke,
            StrokeThickness = thickness
        };
        Canvas.SetLeft(r, x);
        Canvas.SetTop(r, y);
        c.Children.Add(r);
    }

    private static SolidColorBrush BrushOf(int rgb)
    {
        SolidColorBrush b = new SolidColorBrush(Color.FromRgb((byte)((rgb >> 16) & 255), (byte)((rgb >> 8) & 255), (byte)(rgb & 255)));
        b.Freeze();
        return b;
    }
}
