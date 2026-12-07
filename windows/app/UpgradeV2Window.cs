using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

// Dedicated post-upgrade "What's New in v2.0" spotlight window for existing users upgrading from v1.x -> v2.0.
// Built with native DWM hardware-accelerated WindowChrome (zero drag stutter), Cream UI, zero monochrome emojis,
// and a live real-time SkinV2Renderer showcase cat with 3 interactive preview switches.
internal sealed class UpgradeV2Window : Window
{
    internal const string ReleaseVersionId = "2.0.0";

    private sealed class ShowcaseStage : FrameworkElement
    {
        public CompiledSkinV2 Skin;
        public bool StretchPose;
        public double Time;
        public double GazeX = 0.12;
        public double GazeY = 0.06;

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth;
            double h = ActualHeight;
            if (w <= 2 || h <= 2 || Skin == null) return;

            dc.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, w, h));

            double scale = Math.Min((w - 14.0) / 322.0, (h - 14.0) / 322.0);
            double ox = (w - 322.0 * scale) * 0.5 - 68.0 * scale;
            double oy = (h - 322.0 * scale) * 0.5 + 8.0 * scale;

            dc.PushClip(new RectangleGeometry(new Rect(0, 0, w, h)));
            dc.PushTransform(new TranslateTransform(ox, oy));
            dc.PushTransform(new ScaleTransform(scale, scale));

            CatMood mood = default(CatMood);
            Point lp = new Point(182, 236);
            Point rp = new Point(256, 236);
            double la = 0, ra = 0;
            double blinkCycle = Time % 4.4;
            double blink = blinkCycle > 4.24 ? Math.Sin(((blinkCycle - 4.24) / 0.16) * Math.PI) : 0.0;
            double gx = GazeX, gy = GazeY;

            if (StretchPose)
            {
                mood.Stretch = 0.94;
                mood.StretchQuiver = Math.Sin(Time * 15.0) * 0.42;
                lp = new Point(134, 250);
                rp = new Point(216, 254);
                la = 0.1; ra = 0.1;
            }
            else
            {
                double lt = Math.Max(0, Math.Sin(Time * 4.2) - 0.68) * 3.1;
                double rt = Math.Max(0, Math.Sin(Time * 4.2 + Math.PI) - 0.68) * 3.1;
                lp = new Point(182 - lt * 10, 236 + lt * 7);
                rp = new Point(256 + rt * 10, 236 + rt * 7);
                la = lt * 0.6; ra = rt * 0.6;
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

    private static readonly FontFamily UiFont = new FontFamily("Microsoft YaHei UI, Segoe UI");
    private readonly Action onOpenWorkshop;
    private readonly DispatcherTimer animTimer = new DispatcherTimer(DispatcherPriority.Background);
    private readonly List<Border> sampleChips = new List<Border>();
    private readonly CompiledSkinV2 sakuraSkin;
    private readonly CompiledSkinV2 moonSkin;

    private ShowcaseStage stage;
    private int activeSample;
    private double targetGx = 0.12, targetGy = 0.06;
    private DateTime lastTick = DateTime.UtcNow;

    public UpgradeV2Window(Action openWorkshop)
    {
        onOpenWorkshop = openWorkshop;

        Title = "星期三的键盘 v" + UpdateManager.CurrentVersionText + " · 新功能速览";
        CreamUi.AttachNativeChrome(this, 46, false);
        Topmost = false;
        ShowInTaskbar = true;
        FontFamily = UiFont;
        UseLayoutRounding = true;
        SnapsToDevicePixels = true;
        TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
        TextOptions.SetTextRenderingMode(this, TextRenderingMode.ClearType);

        Rect wa = SystemParameters.WorkArea;
        Width = Math.Min(790.0, Math.Max(660.0, wa.Width - 48.0));
        Height = Math.Min(530.0, Math.Max(460.0, wa.Height - 48.0));
        Left = wa.Left + (wa.Width - Width) * 0.5;
        Top = wa.Top + (wa.Height - Height) * 0.5;

        sakuraSkin = BuildSakuraShowcase();
        moonSkin = BuildMoonShowcase();

        Content = BuildRoot();
        SelectSample(0);

        PreviewKeyDown += delegate(object s, KeyEventArgs e)
        {
            if (e.Key == Key.Escape) { Close(); e.Handled = true; }
        };
        Closing += delegate { animTimer.Stop(); };

        animTimer.Interval = TimeSpan.FromMilliseconds(33);
        animTimer.Tick += OnAnimTick;
        animTimer.Start();
    }

    private static CompiledSkinV2 BuildSakuraShowcase()
    {
        CatSkinV2Data d = CatSkinV2Data.FromOfficial(CatStyle.PhotoTabby, "樱花星星猫");
        d.Mode = SkinV2Mode.Build;
        d.ShowRuff = true;
        d.FurColor = "#F6DCE2";
        d.AccentColor = "#C96684";
        d.MuzzleColor = "#FFF9FA";
        d.RuffColor = "#FFF3F6";
        d.BellyColor = "#FFF8FA";
        d.PawColor = "#FFF9FA";
        d.InnerEarColor = "#F2A5B8";
        d.NoseColor = "#DF6F88";
        d.EarLeftColor = d.FurColor;
        d.EarRightColor = d.FurColor;
        d.LeftEyeColor = "#5AC8B8";
        d.RightEyeColor = "#F2B63D";
        d.Heterochromia = true;
        d.PupilStyle = SkinV2PupilStyle.Star;
        d.Adjust.FaceWidth = 1.10;
        d.Adjust.EarScale = 1.14;
        d.HeadAcc = SkinV2HeadAcc.Beret;
        d.HeadAccColor = "#C85574";
        d.NeckAcc = SkinV2NeckAcc.BowTie;
        d.NeckAccColor = "#E66B8A";
        d.BackAcc = SkinV2BackAcc.Backpack;
        d.BackAccColor = "#F4C44E";

        CompiledSkinV2 tmp = new CompiledSkinV2(d);
        Matrix invB = SkinV2Renderer.GetZoneMatrix(tmp, SkinV2Zone.Body);
        if (invB.HasInverse)
        {
            invB.Invert();
            Point pBody = invB.Transform(new Point(220, 206));
            d.Patches.Add(new SkinV2Patch
            {
                Id = "up_h1", Zone = SkinV2Zone.Body, Kind = SkinV2PatchKind.Heart,
                X = pBody.X, Y = pBody.Y, Scale = 1.05, Color = "#E85C7A", Opacity = 0.94
            });
        }
        d.Strokes.Add(new SkinV2Stroke
        {
            Zone = SkinV2Zone.Head, Color = "#F27C96", Width = 6.0, Opacity = 0.68,
            Points = new List<Point> { new Point(-33, 5), new Point(-26, 9), new Point(-18, 5) }
        });
        d.Strokes.Add(new SkinV2Stroke
        {
            Zone = SkinV2Zone.Head, Color = "#F27C96", Width = 6.0, Opacity = 0.68,
            Points = new List<Point> { new Point(33, 5), new Point(26, 9), new Point(18, 5) }
        });
        return new CompiledSkinV2(d);
    }

    private static CompiledSkinV2 BuildMoonShowcase()
    {
        CatSkinV2Data d = CatSkinV2Data.FromPreset("night_moon");
        d.Mode = SkinV2Mode.Build;
        d.Adjust.FaceWidth = 1.08;
        d.Adjust.EarScale = 1.12;

        CompiledSkinV2 tmp = new CompiledSkinV2(d);
        Matrix invB = SkinV2Renderer.GetZoneMatrix(tmp, SkinV2Zone.Body);
        if (invB.HasInverse)
        {
            invB.Invert();
            Point pBody = invB.Transform(new Point(214, 194));
            d.Patches.Add(new SkinV2Patch
            {
                Id = "up_s1", Zone = SkinV2Zone.Body, Kind = SkinV2PatchKind.Star,
                X = pBody.X, Y = pBody.Y, Scale = 1.05, Color = "#F4CE58", Opacity = 0.96
            });
        }
        d.Strokes.Add(new SkinV2Stroke
        {
            Zone = SkinV2Zone.Head, Color = "#9E84E8", Width = 5.5, Opacity = 0.72,
            Points = new List<Point> { new Point(-33, 5), new Point(-26, 9), new Point(-18, 5) }
        });
        d.Strokes.Add(new SkinV2Stroke
        {
            Zone = SkinV2Zone.Head, Color = "#9E84E8", Width = 5.5, Opacity = 0.72,
            Points = new List<Point> { new Point(33, 5), new Point(26, 9), new Point(18, 5) }
        });
        return new CompiledSkinV2(d);
    }

    private void OnAnimTick(object sender, EventArgs e)
    {
        if (!IsVisible || WindowState == WindowState.Minimized || stage == null) return;
        if (CreamUi.IsAnyChromeWindowMoving) return;
        DateTime now = DateTime.UtcNow;
        double dt = Math.Min(0.06, Math.Max(0.004, (now - lastTick).TotalSeconds));
        lastTick = now;
        stage.Time += dt;
        stage.GazeX += (targetGx - stage.GazeX) * 0.22;
        stage.GazeY += (targetGy - stage.GazeY) * 0.22;
        stage.InvalidateVisual();
    }

    private UIElement BuildRoot()
    {
        DockPanel root = new DockPanel { LastChildFill = true, Background = CreamUi.CreamBg };

        // Top Bar
        Border topBar = new Border
        {
            Height = 46,
            Background = CreamUi.B(0xF3ECE0),
            BorderBrush = CreamUi.BorderNormal,
            BorderThickness = new Thickness(0, 0, 0, 1),
            Padding = new Thickness(16, 0, 12, 0),
            SnapsToDevicePixels = true
        };
        DockPanel tdp = new DockPanel { LastChildFill = true };

        StackPanel leftTitle = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        leftTitle.Children.Add(new Ellipse { Width = 10, Height = 10, Fill = CreamUi.BorderActive, Margin = new Thickness(0, 0, 8, 0) });
        leftTitle.Children.Add(new TextBlock
        {
            Text = "欢迎升级到 v" + UpdateManager.CurrentVersionText,
            FontSize = 14, FontWeight = FontWeights.Bold, Foreground = CreamUi.TextPrimary,
            VerticalAlignment = VerticalAlignment.Center
        });
        leftTitle.Children.Add(new Border
        {
            Background = CreamUi.ActiveBg, BorderBrush = CreamUi.BorderActive, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10), Padding = new Thickness(8, 2, 8, 2), Margin = new Thickness(10, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center, SnapsToDevicePixels = true,
            Child = new TextBlock { Text = "皮肤工坊 2.0 正式上线", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = CreamUi.TextAmber }
        });
        DockPanel.SetDock(leftTitle, Dock.Left);
        tdp.Children.Add(leftTitle);

        // Close button
        Path closePath = new Path
        {
            Data = Geometry.Parse("M 1.5,1.5 L 9.5,9.5 M 9.5,1.5 L 1.5,9.5"),
            Width = 11, Height = 11,
            Stroke = CreamUi.TextMuted, StrokeThickness = 1.5,
            StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
        };
        Border closeBtn = new Border
        {
            Width = 26, Height = 26, CornerRadius = new CornerRadius(7),
            Background = CreamUi.B(0xEFE7D8), BorderBrush = CreamUi.B(0xDFD5C0), BorderThickness = new Thickness(1),
            Cursor = Cursors.Hand, ToolTip = "关闭", HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center, SnapsToDevicePixels = true,
            Child = closePath
        };
        CreamUi.MakeCaptionInteractive(closeBtn);
        closeBtn.MouseEnter += delegate { closeBtn.Background = CreamUi.B(0xE5DBC7); };
        closeBtn.MouseLeave += delegate { closeBtn.Background = CreamUi.B(0xEFE7D8); };
        closeBtn.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        closeBtn.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; Close(); };
        DockPanel.SetDock(closeBtn, Dock.Right);
        tdp.Children.Add(closeBtn);

        topBar.Child = tdp;
        DockPanel.SetDock(topBar, Dock.Top);
        root.Children.Add(topBar);

        // Bottom Footer CTA Bar
        Border footer = new Border
        {
            Background = CreamUi.B(0xF6F0E4),
            BorderBrush = CreamUi.BorderNormal,
            BorderThickness = new Thickness(0, 1, 0, 0),
            Padding = new Thickness(16, 10, 16, 10),
            SnapsToDevicePixels = true
        };
        DockPanel fdp = new DockPanel { LastChildFill = false };
        TextBlock footHint = new TextBlock
        {
            Text = "原有配置与老皮肤文件已安全保留 · 右键系统托盘可随时重看",
            FontSize = 11, Foreground = CreamUi.TextMuted, VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(footHint, Dock.Left);
        fdp.Children.Add(footHint);

        StackPanel fBtns = new StackPanel { Orientation = Orientation.Horizontal };
        Border laterBtn = new Border
        {
            Background = CreamUi.CardBg, BorderBrush = CreamUi.BorderNormal, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8), Padding = new Thickness(14, 6, 14, 6), Margin = new Thickness(0, 0, 8, 0),
            Cursor = Cursors.Hand, SnapsToDevicePixels = true,
            Child = new TextBlock { Text = "知道了", FontSize = 11.8, FontWeight = FontWeights.SemiBold, Foreground = CreamUi.TextPrimary }
        };
        laterBtn.MouseEnter += delegate { laterBtn.Background = CreamUi.HoverBg; };
        laterBtn.MouseLeave += delegate { laterBtn.Background = CreamUi.CardBg; };
        laterBtn.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        laterBtn.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; Close(); };

        Border tryBtn = new Border
        {
            Background = CreamUi.Grad(0xF7BB38, 0xE99B19), BorderBrush = CreamUi.B(0xD6890E), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8), Padding = new Thickness(16, 6, 16, 6),
            Cursor = Cursors.Hand, SnapsToDevicePixels = true,
            Child = new TextBlock { Text = "立即体验皮肤工坊 2.0", FontSize = 11.8, FontWeight = FontWeights.Bold, Foreground = Brushes.White }
        };
        tryBtn.MouseEnter += delegate { tryBtn.Background = CreamUi.Grad(0xF9C64E, 0xEDAA2C); };
        tryBtn.MouseLeave += delegate { tryBtn.Background = CreamUi.Grad(0xF7BB38, 0xE99B19); };
        tryBtn.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        tryBtn.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
            Close();
            if (onOpenWorkshop != null) onOpenWorkshop();
        };

        fBtns.Children.Add(laterBtn);
        fBtns.Children.Add(tryBtn);
        DockPanel.SetDock(fBtns, Dock.Right);
        fdp.Children.Add(fBtns);
        footer.Child = fdp;
        DockPanel.SetDock(footer, Dock.Bottom);
        root.Children.Add(footer);

        // Main 2-column Content
        Grid body = new Grid { Margin = new Thickness(16, 14, 16, 14) };
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(290) });
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        // Left: Live Workshop 2.0 Showcase Stage Card
        Border stageCard = new Border
        {
            Background = CreamUi.CardBg, BorderBrush = CreamUi.BorderNormal, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(13), Padding = new Thickness(10), SnapsToDevicePixels = true
        };
        DockPanel sdp = new DockPanel { LastChildFill = true };

        StackPanel sFoot = new StackPanel { Margin = new Thickness(0, 8, 0, 0) };
        UniformGrid chipGrid = new UniformGrid { Columns = 3 };
        AddSampleChip(chipGrid, 0, "暗夜月神猫");
        AddSampleChip(chipGrid, 1, "伸懒腰演示");
        AddSampleChip(chipGrid, 2, "樱花星星猫");
        sFoot.Children.Add(chipGrid);
        sFoot.Children.Add(new TextBlock
        {
            Text = "实时矢量渲染 · 移动鼠标测试眼神跟随",
            FontSize = 10.2, Foreground = CreamUi.TextMuted, HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 6, 0, 0)
        });
        DockPanel.SetDock(sFoot, Dock.Bottom);
        sdp.Children.Add(sFoot);

        Border stageInner = new Border
        {
            Background = CreamUi.B(0xF6F0E3), BorderBrush = CreamUi.B(0xE8DEC9), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10), ClipToBounds = true, SnapsToDevicePixels = true
        };
        stage = new ShowcaseStage();
        stage.MouseMove += delegate(object s, MouseEventArgs e)
        {
            Point pt = e.GetPosition(stage);
            if (stage.ActualWidth > 1 && stage.ActualHeight > 1)
            {
                targetGx = CatArt.Limit((pt.X / stage.ActualWidth - 0.5) * 2.0, -1, 1);
                targetGy = CatArt.Limit((pt.Y / stage.ActualHeight - 0.42) * 2.0, -1, 1);
            }
        };
        stage.MouseLeave += delegate { targetGx = 0.12; targetGy = 0.06; };
        stageInner.Child = stage;
        sdp.Children.Add(stageInner);
        stageCard.Child = sdp;
        Grid.SetColumn(stageCard, 0);
        body.Children.Add(stageCard);

        // Right: 4 crisp feature highlight cards
        StackPanel rightList = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        rightList.Children.Add(MakeHighlightCard("01", "独立「皮肤工坊 2.0」创作工作台",
            "三栏奶油风大窗免滚动调色；官方模板换色、一键预设、从零捏猫自由拼装，支持嘴套/围脖/胸腹独立配色、7 款瞳孔、12 项形态微调与 3 槽贴身配饰。"));
        rightList.Children.Add(MakeHighlightCard("02", "自由贴花 · 镜像画笔 · 画布缩放",
            "8 款矢量贴花不限部位，拖动跨头/身/尾自动无缝归属裁剪；新增自由画笔（左右镜像 + 自动平滑）、整笔橡皮、本地图片吸色与滚轮缩放/右键平移。"));
        rightList.Children.Add(MakeHighlightCard("03", "短码一键分享与整库备份",
            "一键复制 CAT2 短码发给好友（剪贴板被占自动弹手动框）；导入窗自带实时矢量头像预览，支持单文件与 .catpack 整库打包备份。"));
        Border lastCard = MakeHighlightCard("04", "丝滑拖窗与 CPU 占用大幅优化",
            "全面切换原生硬件加速奶油窗 + 拖窗暂停重绘；桌面小猫自适应帧率（活跃封顶 60fps、静坐自动降频），工坊静态编辑零帧率按需刷新。");
        lastCard.Margin = new Thickness(0);
        rightList.Children.Add(lastCard);

        Grid.SetColumn(rightList, 2);
        body.Children.Add(rightList);

        root.Children.Add(body);
        return root;
    }

    private void AddSampleChip(Panel parent, int idx, string label)
    {
        Border b = new Border
        {
            Margin = new Thickness(2, 1.5, 2, 1.5), Padding = new Thickness(3, 5, 3, 5),
            CornerRadius = new CornerRadius(7), BorderThickness = new Thickness(1),
            Background = CreamUi.ItemBg, BorderBrush = CreamUi.BorderNormal,
            Cursor = Cursors.Hand, SnapsToDevicePixels = true,
            Child = new TextBlock { Text = label, FontSize = 10.6, FontWeight = FontWeights.Bold, Foreground = CreamUi.TextPrimary, HorizontalAlignment = HorizontalAlignment.Center }
        };
        b.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        b.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; SelectSample(idx); };
        sampleChips.Add(b);
        parent.Children.Add(b);
    }

    private void SelectSample(int idx)
    {
        activeSample = idx;
        if (stage != null)
        {
            stage.Skin = idx == 2 ? sakuraSkin : moonSkin;
            stage.StretchPose = idx == 1;
            stage.InvalidateVisual();
        }
        for (int i = 0; i < sampleChips.Count; ++i)
        {
            bool on = i == idx;
            sampleChips[i].Background = on ? CreamUi.ActiveBg : CreamUi.ItemBg;
            sampleChips[i].BorderBrush = on ? CreamUi.BorderActive : CreamUi.BorderNormal;
            ((TextBlock)sampleChips[i].Child).Foreground = on ? CreamUi.TextAmber : CreamUi.TextPrimary;
        }
    }

    private static Border MakeHighlightCard(string num, string title, string desc)
    {
        Border card = new Border
        {
            Background = CreamUi.CardBg, BorderBrush = CreamUi.BorderNormal, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(11), Padding = new Thickness(11, 8.5, 11, 9), Margin = new Thickness(0, 0, 0, 8),
            SnapsToDevicePixels = true
        };
        DockPanel dp = new DockPanel { LastChildFill = true };

        Border badge = new Border
        {
            Width = 28, Height = 28, CornerRadius = new CornerRadius(8),
            Background = CreamUi.ActiveBg, BorderBrush = CreamUi.BorderActive, BorderThickness = new Thickness(1),
            Margin = new Thickness(0, 1, 10, 0), VerticalAlignment = VerticalAlignment.Top, SnapsToDevicePixels = true,
            Child = new TextBlock { Text = num, FontSize = 11.5, FontWeight = FontWeights.Bold, Foreground = CreamUi.TextAmber, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
        };
        DockPanel.SetDock(badge, Dock.Left);
        dp.Children.Add(badge);

        StackPanel sp = new StackPanel();
        sp.Children.Add(new TextBlock
        {
            Text = title, FontSize = 12.2, FontWeight = FontWeights.Bold, Foreground = CreamUi.TextPrimary,
            Margin = new Thickness(0, 0, 0, 2.5)
        });
        sp.Children.Add(new TextBlock
        {
            Text = desc, FontSize = 10.8, Foreground = CreamUi.TextMuted, TextWrapping = TextWrapping.Wrap, LineHeight = 16.5
        });
        dp.Children.Add(sp);

        card.Child = dp;
        return card;
    }
}
