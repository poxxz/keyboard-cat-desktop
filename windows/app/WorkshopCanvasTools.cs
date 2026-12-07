using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

// P3 Free Patches (8 stamps + live canvas drag + inspector) & P4 Freehand Brush / Whole-Stroke Eraser
// implemented as a clean partial of WorkshopWindow.
internal sealed partial class WorkshopWindow
{
    private enum CanvasToolMode { View, Patch, Brush, Eraser }
    private enum PatchCatalogCat { All, Face, Body, Fun }
    private struct PatchCatalogEntry
    {
        public SkinV2PatchKind Kind;
        public string Name;
        public PatchCatalogCat Cat;
        public PatchCatalogEntry(SkinV2PatchKind k, string n, PatchCatalogCat c) { Kind = k; Name = n; Cat = c; }
    }

    private static readonly PatchCatalogEntry[] PatchCatalog = new PatchCatalogEntry[]
    {
        // 脸部毛纹 (11)
        new PatchCatalogEntry(SkinV2PatchKind.ChuanMark, "川字纹", PatchCatalogCat.Face),
        new PatchCatalogEntry(SkinV2PatchKind.TabbyM, "额头M", PatchCatalogCat.Face),
        new PatchCatalogEntry(SkinV2PatchKind.NoseBlaze, "通天鼻", PatchCatalogCat.Face),
        new PatchCatalogEntry(SkinV2PatchKind.SoftBlazeV, "柔边倒V", PatchCatalogCat.Face),
        new PatchCatalogEntry(SkinV2PatchKind.ForeheadCap, "双侧额帽", PatchCatalogCat.Face),
        new PatchCatalogEntry(SkinV2PatchKind.SideCap, "偏分额斑", PatchCatalogCat.Face),
        new PatchCatalogEntry(SkinV2PatchKind.CheekTabby, "虎斑颊纹", PatchCatalogCat.Face),
        new PatchCatalogEntry(SkinV2PatchKind.EyeLiner, "猫眼线纹", PatchCatalogCat.Face),
        new PatchCatalogEntry(SkinV2PatchKind.EyePatch, "眼周花斑", PatchCatalogCat.Face),
        new PatchCatalogEntry(SkinV2PatchKind.ChinSpot, "下巴小斑", PatchCatalogCat.Face),
        new PatchCatalogEntry(SkinV2PatchKind.Blush, "腮红", PatchCatalogCat.Face),
        // 身体与尾巴毛纹 (12)
        new PatchCatalogEntry(SkinV2PatchKind.MackerelRibs, "鱼骨肋纹", PatchCatalogCat.Body),
        new PatchCatalogEntry(SkinV2PatchKind.ChestNecklace, "胸前项链", PatchCatalogCat.Body),
        new PatchCatalogEntry(SkinV2PatchKind.SpineStripe, "背脊线", PatchCatalogCat.Body),
        new PatchCatalogEntry(SkinV2PatchKind.BullseyeMark, "美短牛眼", PatchCatalogCat.Body),
        new PatchCatalogEntry(SkinV2PatchKind.LeopardRosette, "豹猫玫瑰", PatchCatalogCat.Body),
        new PatchCatalogEntry(SkinV2PatchKind.CalicoPatch, "三花大斑", PatchCatalogCat.Body),
        new PatchCatalogEntry(SkinV2PatchKind.TortieSpeckles, "碎斑点簇", PatchCatalogCat.Body),
        new PatchCatalogEntry(SkinV2PatchKind.ChestTuft, "胸口毛簇", PatchCatalogCat.Body),
        new PatchCatalogEntry(SkinV2PatchKind.Saddle, "马鞍斑", PatchCatalogCat.Body),
        new PatchCatalogEntry(SkinV2PatchKind.TuxedoV, "燕尾V", PatchCatalogCat.Body),
        new PatchCatalogEntry(SkinV2PatchKind.Spot, "圆斑", PatchCatalogCat.Body),
        new PatchCatalogEntry(SkinV2PatchKind.TailRing, "尾环纹", PatchCatalogCat.Body),
        // 趣纹（兼容旧版）(2)
        new PatchCatalogEntry(SkinV2PatchKind.Heart, "爱心", PatchCatalogCat.Fun),
        new PatchCatalogEntry(SkinV2PatchKind.Star, "小星星", PatchCatalogCat.Fun)
    };

    private CanvasToolMode canvasTool = CanvasToolMode.View;
    private SkinV2Zone activePatchZone = SkinV2Zone.Head;
    private SkinV2Zone activeBrushZone = SkinV2Zone.Head;
    private PatchCatalogCat activePatchCat = PatchCatalogCat.All;
    private int selectedPatchIndex = -1;
    private bool draggingPatch;
    private bool pushedPatchDragUndo;
    private Vector patchDragCanvasOffset;

    private bool panningStage;
    private Point panStartStage;
    private double panOriginX, panOriginY;
    private TextBlock zoomLabel;

    private bool paintingStroke;
    private readonly List<Point> liveStrokePts = new List<Point>();
    private readonly List<Point> liveMirrorPts = new List<Point>();
    private string brushColor = "#4C515A";
    private double brushWidth = 6.5;
    private double brushOpacity = 0.92;
    private bool brushMirror;

    private bool lockRandShape, lockRandPalette, lockRandAcc;

    // Advanced tab UI refs
    private int rightPaneTab; // 0 = Acc & Sliders, 1 = Patches & Brush
    private readonly List<Border> rightTabBtns = new List<Border>();
    private UIElement rightTabBasicPanel;
    private UIElement rightTabAdvancedPanel;
    private readonly List<KeyValuePair<CanvasToolMode, Border>> canvasToolBtns = new List<KeyValuePair<CanvasToolMode, Border>>();
    private readonly List<KeyValuePair<SkinV2Zone, Border>> patchZoneBtns = new List<KeyValuePair<SkinV2Zone, Border>>();
    private readonly List<KeyValuePair<SkinV2Zone, Border>> brushZoneBtns = new List<KeyValuePair<SkinV2Zone, Border>>();
    private readonly List<KeyValuePair<PatchCatalogCat, Border>> patchCatBtns = new List<KeyValuePair<PatchCatalogCat, Border>>();
    private UniformGrid patchStampGrid;
    private Border brushModePill, eraserModePill;
    private TextBlock patchCountText, strokeCountText, selectedPatchLabel;
    private UIElement patchInspectorBox;
    private Slider slPatchScale, slPatchRot, slPatchOpacity;
    private TextBlock valPatchScale, valPatchRot, valPatchOpacity;
    private CreamCheckBox chkPatchFlip, chkBrushMirror;
    private Slider slBrushWidth, slBrushOpacity;
    private TextBlock valBrushWidth, valBrushOpacity;
    private Border patchColorDot, brushColorDot;
    private TextBlock stageHintText;

    private UIElement BuildStageZoomPill()
    {
        Border pill = new Border
        {
            Background = TopBarBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9), Padding = new Thickness(2),
            HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, 38, 9, 0), SnapsToDevicePixels = true
        };
        StackPanel row = new StackPanel { Orientation = Orientation.Horizontal };

        row.Children.Add(MakeZoomChip("−", "缩小画布", delegate { StepStageZoom(1.0 / 1.2); }));

        zoomLabel = new TextBlock
        {
            Text = "100%", FontSize = 10.2, FontWeight = FontWeights.Bold, Foreground = TextPrimary,
            VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center,
            MinWidth = 36, TextAlignment = TextAlignment.Center
        };
        Border resetBtn = new Border
        {
            Padding = new Thickness(4, 2, 4, 2), Margin = new Thickness(1),
            CornerRadius = new CornerRadius(6), Background = Brushes.Transparent,
            Cursor = Cursors.Hand, ToolTip = "点击恢复 100% 视图", SnapsToDevicePixels = true,
            Child = zoomLabel
        };
        resetBtn.MouseEnter += delegate { resetBtn.Background = CreamUi.HoverBg; };
        resetBtn.MouseLeave += delegate { resetBtn.Background = Brushes.Transparent; };
        resetBtn.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        resetBtn.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (stageHost != null)
            {
                stageHost.ResetView();
                UpdateZoomLabel();
                stageHost.InvalidateVisual();
            }
        };
        row.Children.Add(resetBtn);

        row.Children.Add(MakeZoomChip("+", "放大画布", delegate { StepStageZoom(1.2); }));

        pill.Child = row;
        return pill;
    }

    private Border MakeZoomChip(string label, string tip, Action onClick)
    {
        Border b = new Border
        {
            Width = 22, Height = 20, Margin = new Thickness(1),
            CornerRadius = new CornerRadius(6), Background = CardBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1),
            Cursor = Cursors.Hand, ToolTip = tip, SnapsToDevicePixels = true,
            Child = new TextBlock { Text = label, FontSize = 11.5, FontWeight = FontWeights.Bold, Foreground = TextPrimary, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
        };
        b.MouseEnter += delegate { b.Background = CreamUi.HoverBg; };
        b.MouseLeave += delegate { b.Background = CardBg; };
        b.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        b.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; if (onClick != null) onClick(); };
        return b;
    }

    private void StepStageZoom(double factor)
    {
        if (stageHost == null) return;
        Point center = new Point(stageHost.ActualWidth * 0.5, stageHost.ActualHeight * 0.48);
        stageHost.SetZoomAround(stageHost.Zoom * factor, center);
        UpdateZoomLabel();
        stageHost.InvalidateVisual();
    }

    private void UpdateZoomLabel()
    {
        if (zoomLabel != null && stageHost != null)
            zoomLabel.Text = ((int)Math.Round(stageHost.Zoom * 100.0)).ToString(CultureInfo.InvariantCulture) + "%";
    }

    private UIElement BuildCanvasToolStrip()
    {
        Border pill = new Border
        {
            Background = TopBarBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10), Padding = new Thickness(2),
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 0, 24), SnapsToDevicePixels = true
        };
        StackPanel row = new StackPanel { Orientation = Orientation.Horizontal };
        AddCanvasToolBtn(row, CanvasToolMode.View, "观察");
        AddCanvasToolBtn(row, CanvasToolMode.Patch, "拖贴花");
        AddCanvasToolBtn(row, CanvasToolMode.Brush, "画笔");
        AddCanvasToolBtn(row, CanvasToolMode.Eraser, "整笔橡皮");
        pill.Child = row;
        return pill;
    }

    private void AddCanvasToolBtn(StackPanel parent, CanvasToolMode mode, string label)
    {
        Border b = new Border
        {
            Padding = new Thickness(9, 3, 9, 3), Margin = new Thickness(1.5, 1, 1.5, 1),
            CornerRadius = new CornerRadius(7), BorderThickness = new Thickness(1), BorderBrush = Brushes.Transparent,
            Cursor = Cursors.Hand, SnapsToDevicePixels = true,
            Child = new TextBlock { Text = label, FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = TextPrimary }
        };
        b.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        b.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
            SetCanvasTool(mode);
        };
        canvasToolBtns.Add(new KeyValuePair<CanvasToolMode, Border>(mode, b));
        parent.Children.Add(b);
    }

    private void SetCanvasTool(CanvasToolMode mode)
    {
        canvasTool = mode;
        // Per v2.md §5.5: entering Patch/Brush/Eraser locks Idle pose for pixel-accurate editing!
        if (mode != CanvasToolMode.View && stageHost != null && stageHost.Pose != StagePose.Idle)
        {
            stageHost.Pose = StagePose.Idle;
            targetGx = 0.0; targetGy = 0.0;
            stageHost.GazeX = 0.0; stageHost.GazeY = 0.0;
        }
        if (mode != CanvasToolMode.View) SwitchRightPaneTab(1);
        if (stageHost != null)
        {
            stageHost.Cursor = (mode == CanvasToolMode.Brush || mode == CanvasToolMode.Eraser)
                ? Cursors.Cross : (mode == CanvasToolMode.Patch ? Cursors.Hand : Cursors.Arrow);
        }
        SyncAnimTimerState();
        SyncAdvancedControls();
        if (stageHost != null) stageHost.InvalidateVisual();
    }

    private void SwitchRightPaneTab(int idx)
    {
        rightPaneTab = idx;
        for (int i = 0; i < rightTabBtns.Count; ++i)
        {
            bool on = i == idx;
            rightTabBtns[i].Background = on ? CardBg : Brushes.Transparent;
            rightTabBtns[i].BorderBrush = on ? ActiveBorder : Brushes.Transparent;
            ((TextBlock)rightTabBtns[i].Child).Foreground = on ? TextAmber : TextMuted;
        }
        if (rightTabBasicPanel != null) rightTabBasicPanel.Visibility = idx == 0 ? Visibility.Visible : Visibility.Collapsed;
        if (rightTabAdvancedPanel != null) rightTabAdvancedPanel.Visibility = idx == 1 ? Visibility.Visible : Visibility.Collapsed;
    }

    private UIElement BuildRightTabHeader()
    {
        Border bar = new Border
        {
            Background = TopBarBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10), Padding = new Thickness(3), Margin = new Thickness(0, 0, 0, 8),
            SnapsToDevicePixels = true
        };
        UniformGrid g = new UniformGrid { Columns = 2 };
        string[] names = new[] { "配饰与微调", "贴花与画笔" };
        for (int i = 0; i < 2; ++i)
        {
            int idx = i;
            Border b = new Border
            {
                CornerRadius = new CornerRadius(7), Padding = new Thickness(4, 5.5, 4, 5.5),
                Margin = new Thickness(1), BorderThickness = new Thickness(1), Cursor = Cursors.Hand,
                SnapsToDevicePixels = true,
                Child = new TextBlock { Text = names[i], FontSize = 11.2, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center }
            };
            b.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
            b.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
            {
                e.Handled = true;
                SwitchRightPaneTab(idx);
            };
            rightTabBtns.Add(b);
            g.Children.Add(b);
        }
        bar.Child = g;
        return bar;
    }

    private UIElement BuildRandomLockBar()
    {
        StackPanel sp = new StackPanel();
        WrapPanel row = new WrapPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        CreamCheckBox cShape = new CreamCheckBox("锁造型") { Margin = new Thickness(0, 2, 12, 2) };
        cShape.Changed += delegate { lockRandShape = cShape.IsChecked; };
        CreamCheckBox cPal = new CreamCheckBox("锁配色") { Margin = new Thickness(0, 2, 12, 2) };
        cPal.Changed += delegate { lockRandPalette = cPal.IsChecked; };
        CreamCheckBox cAcc = new CreamCheckBox("锁配饰") { Margin = new Thickness(0, 2, 8, 2) };
        cAcc.Changed += delegate { lockRandAcc = cAcc.IsChecked; };
        row.Children.Add(cShape);
        row.Children.Add(cPal);
        row.Children.Add(cAcc);
        sp.Children.Add(row);
        Border card = MakeCard("随机骰子分区锁", "勾选后点击「随机」保持不变", sp);
        card.Margin = new Thickness(0, 8, 0, 0);
        return card;
    }

    private UIElement BuildAdvancedTabPanel()
    {
        StackPanel root = new StackPanel { Visibility = Visibility.Collapsed };

        // --- Card 1: P3 Free Patches (8 stamps + inspector) ---
        StackPanel pBody = new StackPanel();

        // Zone selector row (all 8 patch stamps work on ANY zone; dragging across body parts also auto-switches!)
        DockPanel pTopRow = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
        pTopRow.Children.Add(new TextBlock { Text = "新增落点", FontSize = 10.5, FontWeight = FontWeights.SemiBold, Foreground = TextMuted, VerticalAlignment = VerticalAlignment.Center });
        StackPanel pzRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        AddZonePill(pzRow, patchZoneBtns, SkinV2Zone.Head, "头部", OnPickPatchZone);
        AddZonePill(pzRow, patchZoneBtns, SkinV2Zone.Body, "身体", OnPickPatchZone);
        AddZonePill(pzRow, patchZoneBtns, SkinV2Zone.Tail, "尾巴", OnPickPatchZone);
        DockPanel.SetDock(pzRow, Dock.Right);
        pTopRow.Children.Add(pzRow);
        pBody.Children.Add(pTopRow);

        // Category filter row (for browsing convenience ONLY — all 24 decals remain unrestricted across Head/Body/Tail!)
        UniformGrid catRow = new UniformGrid { Columns = 4, Margin = new Thickness(0, 0, 0, 5) };
        AddPatchCatPill(catRow, PatchCatalogCat.All, "全部");
        AddPatchCatPill(catRow, PatchCatalogCat.Face, "脸部");
        AddPatchCatPill(catRow, PatchCatalogCat.Body, "身体");
        AddPatchCatPill(catRow, PatchCatalogCat.Fun, "趣纹");
        pBody.Children.Add(catRow);

        // 24 Patch Stamp Buttons with crisp mini vector thumbnails (4 columns, scrollable when showing All)
        patchStampGrid = new UniformGrid { Columns = 4 };
        ScrollViewer stampScroll = new ScrollViewer
        {
            MaxHeight = 166,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Margin = new Thickness(0, 0, 0, 6),
            Content = patchStampGrid
        };
        pBody.Children.Add(stampScroll);
        SelectPatchCategory(PatchCatalogCat.All);

        // Selected Patch Inspector
        StackPanel insp = new StackPanel();
        DockPanel inspHdr = new DockPanel { Margin = new Thickness(0, 0, 0, 5) };
        selectedPatchLabel = new TextBlock { Text = "在画布点击贴花可选中拖拽", FontSize = 10.8, FontWeight = FontWeights.Bold, Foreground = TextPrimary, VerticalAlignment = VerticalAlignment.Center };
        DockPanel.SetDock(selectedPatchLabel, Dock.Left);
        inspHdr.Children.Add(selectedPatchLabel);

        patchColorDot = new Border
        {
            Width = 18, Height = 18, CornerRadius = new CornerRadius(9),
            BorderBrush = CreamUi.B(0xB8AC99), BorderThickness = new Thickness(1.2),
            Cursor = Cursors.Hand, HorizontalAlignment = HorizontalAlignment.Right, ToolTip = "修改贴花颜色"
        };
        patchColorDot.MouseLeftButtonUp += delegate
        {
            SkinV2Patch p = GetSelectedPatch();
            if (p == null) return;
            OpenColorPopupFor(patchColorDot, p.Color, delegate(string hex)
            {
                SkinV2Patch cur = GetSelectedPatch();
                if (cur != null) cur.Color = hex;
            });
        };
        DockPanel.SetDock(patchColorDot, Dock.Right);
        inspHdr.Children.Add(patchColorDot);
        insp.Children.Add(inspHdr);

        UniformGrid pSlGrid = new UniformGrid { Columns = 3 };
        slPatchScale = AddMiniSlider(pSlGrid, "大小", 0.3, 2.4, 1.0, "0.0×", out valPatchScale, delegate(double v)
        {
            SkinV2Patch p = GetSelectedPatch(); if (p != null) p.Scale = v;
        });
        slPatchRot = AddMiniSlider(pSlGrid, "旋转", -180, 180, 0, "0°", out valPatchRot, delegate(double v)
        {
            SkinV2Patch p = GetSelectedPatch(); if (p != null) p.Rotation = v;
        });
        slPatchOpacity = AddMiniSlider(pSlGrid, "透明", 0.1, 1.0, 0.92, "0%", out valPatchOpacity, delegate(double v)
        {
            SkinV2Patch p = GetSelectedPatch(); if (p != null) p.Opacity = v;
        });
        insp.Children.Add(pSlGrid);

        // Spacious 2-row action bar so borders never crowd or clip at 125%/150% DPI
        DockPanel pActRow1 = new DockPanel { Margin = new Thickness(0, 5, 0, 4) };
        chkPatchFlip = new CreamCheckBox("水平翻转") { VerticalAlignment = VerticalAlignment.Center };
        chkPatchFlip.Changed += delegate
        {
            if (syncing) return;
            SkinV2Patch p = GetSelectedPatch();
            if (p == null) return;
            PushUndo();
            p.FlipX = chkPatchFlip.IsChecked;
            RecompileAndSync();
        };
        DockPanel.SetDock(chkPatchFlip, Dock.Left);
        pActRow1.Children.Add(chkPatchFlip);

        Border mirrorDupBtn = MakeTinyBtn("镜像复制", MirrorDuplicateSelectedPatch);
        mirrorDupBtn.HorizontalAlignment = HorizontalAlignment.Right;
        DockPanel.SetDock(mirrorDupBtn, Dock.Right);
        pActRow1.Children.Add(mirrorDupBtn);
        insp.Children.Add(pActRow1);

        UniformGrid pActRow2 = new UniformGrid { Columns = 3 };
        pActRow2.Children.Add(MakeTinyBtn("上移一层", delegate { MoveSelectedPatch(1); }));
        pActRow2.Children.Add(MakeTinyBtn("下移一层", delegate { MoveSelectedPatch(-1); }));
        pActRow2.Children.Add(MakeTinyBtn("删除贴花", DeleteSelectedPatch));
        insp.Children.Add(pActRow2);

        Border inspWrap = new Border
        {
            Background = ItemBg, BorderBrush = CardBorder, BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8), Padding = new Thickness(8, 6, 8, 7), SnapsToDevicePixels = true,
            Child = insp
        };
        patchInspectorBox = inspWrap;
        pBody.Children.Add(inspWrap);

        Border patchCard = MakeCard("自由贴花（任意部位拖拽）", "", pBody);
        patchCountText = FindCardSubtitle(patchCard);
        root.Children.Add(patchCard);

        // --- Card 2: P4 Freehand Brush & Whole-Stroke Eraser ---
        StackPanel bBody = new StackPanel();

        // Row 1: Spacious 2-column mode selector (prevents border clipping on Brush/Eraser chips!)
        UniformGrid bModeGrid = new UniformGrid { Columns = 2, Margin = new Thickness(0, 0, 0, 6) };
        brushModePill = MakeToolModeChip("自由画笔", delegate { SetCanvasTool(CanvasToolMode.Brush); });
        eraserModePill = MakeToolModeChip("整笔橡皮", delegate { SetCanvasTool(CanvasToolMode.Eraser); });
        bModeGrid.Children.Add(brushModePill);
        bModeGrid.Children.Add(eraserModePill);
        bBody.Children.Add(bModeGrid);

        // Row 2: Dedicated drawing zone row with comfortable spacing
        DockPanel bZoneRow = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
        bZoneRow.Children.Add(new TextBlock { Text = "绘制分区", FontSize = 10.5, FontWeight = FontWeights.SemiBold, Foreground = TextMuted, VerticalAlignment = VerticalAlignment.Center });
        StackPanel bzRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        AddZonePill(bzRow, brushZoneBtns, SkinV2Zone.Head, "头部", delegate(SkinV2Zone z) { activeBrushZone = z; SyncAdvancedControls(); });
        AddZonePill(bzRow, brushZoneBtns, SkinV2Zone.Body, "身体", delegate(SkinV2Zone z) { activeBrushZone = z; SyncAdvancedControls(); });
        AddZonePill(bzRow, brushZoneBtns, SkinV2Zone.Tail, "尾巴", delegate(SkinV2Zone z) { activeBrushZone = z; SyncAdvancedControls(); });
        DockPanel.SetDock(bzRow, Dock.Right);
        bZoneRow.Children.Add(bzRow);
        bBody.Children.Add(bZoneRow);

        DockPanel bColRow = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
        StackPanel bColorPick = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Cursor = Cursors.Hand };
        brushColorDot = new Border
        {
            Width = 18, Height = 18, CornerRadius = new CornerRadius(9),
            Background = new SolidColorBrush(CatSkinData.ParseHex(brushColor, Colors.Gray)),
            BorderBrush = CreamUi.B(0xB8AC99), BorderThickness = new Thickness(1.2), Margin = new Thickness(0, 0, 6, 0)
        };
        bColorPick.Children.Add(brushColorDot);
        bColorPick.Children.Add(new TextBlock { Text = "画笔颜色", FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = TextPrimary, VerticalAlignment = VerticalAlignment.Center });
        bColorPick.MouseLeftButtonUp += delegate
        {
            OpenColorPopupFor(brushColorDot, brushColor, delegate(string hex)
            {
                brushColor = hex;
                brushColorDot.Background = new SolidColorBrush(CatSkinData.ParseHex(hex, Colors.Gray));
            });
        };
        DockPanel.SetDock(bColorPick, Dock.Left);
        bColRow.Children.Add(bColorPick);

        chkBrushMirror = new CreamCheckBox("左右镜像绘制") { HorizontalAlignment = HorizontalAlignment.Right };
        chkBrushMirror.Changed += delegate { brushMirror = chkBrushMirror.IsChecked; };
        DockPanel.SetDock(chkBrushMirror, Dock.Right);
        bColRow.Children.Add(chkBrushMirror);
        bBody.Children.Add(bColRow);

        UniformGrid bSlGrid = new UniformGrid { Columns = 2 };
        slBrushWidth = AddMiniSlider(bSlGrid, "粗细", 2.0, 24.0, brushWidth, "0.0px", out valBrushWidth, delegate(double v) { brushWidth = v; });
        slBrushOpacity = AddMiniSlider(bSlGrid, "透明", 0.1, 1.0, brushOpacity, "0%", out valBrushOpacity, delegate(double v) { brushOpacity = v; });
        bBody.Children.Add(bSlGrid);

        UniformGrid bClearRow = new UniformGrid { Columns = 2, Margin = new Thickness(0, 6, 0, 0) };
        bClearRow.Children.Add(MakeTinyBtn("清空当前区", delegate
        {
            if (editing.Strokes == null || editing.Strokes.Count == 0) return;
            PushUndo();
            editing.Strokes.RemoveAll(delegate(SkinV2Stroke st) { return st != null && st.Zone == activeBrushZone; });
            RecompileAndSync();
            ShowToast("已清空当前分区笔触");
        }));
        bClearRow.Children.Add(MakeTinyBtn("清空全部画笔", delegate
        {
            if (editing.Strokes == null || editing.Strokes.Count == 0) return;
            PushUndo();
            editing.Strokes.Clear();
            RecompileAndSync();
            ShowToast("已清空全部手绘笔触");
        }));
        bBody.Children.Add(bClearRow);

        Border brushCard = MakeCard("自由画笔（自动平滑裁剪）", "", bBody);
        brushCard.Margin = new Thickness(0, 0, 0, 2);
        strokeCountText = FindCardSubtitle(brushCard);
        root.Children.Add(brushCard);

        return root;
    }

    private static TextBlock FindCardSubtitle(Border card)
    {
        StackPanel sp = card.Child as StackPanel;
        if (sp == null || sp.Children.Count == 0) return null;
        DockPanel hdr = sp.Children[0] as DockPanel;
        if (hdr == null || hdr.Children.Count < 2) return null;
        return hdr.Children[1] as TextBlock;
    }

    private void AddZonePill(StackPanel parent, List<KeyValuePair<SkinV2Zone, Border>> list, SkinV2Zone z, string label, Action<SkinV2Zone> onPick)
    {
        Border b = new Border
        {
            Margin = new Thickness(2.5, 1.5, 1, 1.5), Padding = new Thickness(8, 3, 8, 3),
            CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1),
            Background = ItemBg, BorderBrush = CardBorder, Cursor = Cursors.Hand, SnapsToDevicePixels = true,
            Child = new TextBlock { Text = label, FontSize = 10.2, FontWeight = FontWeights.SemiBold, Foreground = TextPrimary, HorizontalAlignment = HorizontalAlignment.Center }
        };
        b.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        b.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; onPick(z); };
        list.Add(new KeyValuePair<SkinV2Zone, Border>(z, b));
        parent.Children.Add(b);
    }

    private Border MakeToolModeChip(string label, Action onClick)
    {
        Border b = new Border
        {
            Margin = new Thickness(2, 1.5, 2, 1.5), Padding = new Thickness(8, 4.5, 8, 4.5),
            CornerRadius = new CornerRadius(7), BorderThickness = new Thickness(1),
            Background = ItemBg, BorderBrush = CardBorder, Cursor = Cursors.Hand, SnapsToDevicePixels = true,
            Child = new TextBlock { Text = label, FontSize = 10.8, FontWeight = FontWeights.Bold, Foreground = TextPrimary, HorizontalAlignment = HorizontalAlignment.Center }
        };
        b.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        b.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; onClick(); };
        return b;
    }

    private static Border MakeTinyBtn(string label, Action onClick)
    {
        Border b = new Border
        {
            Margin = new Thickness(2, 1.5, 2, 1.5), Padding = new Thickness(6, 3.5, 6, 3.5),
            CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1),
            Background = CardBg, BorderBrush = CardBorder, Cursor = Cursors.Hand, SnapsToDevicePixels = true,
            Child = new TextBlock { Text = label, FontSize = 10.2, FontWeight = FontWeights.SemiBold, Foreground = TextPrimary, HorizontalAlignment = HorizontalAlignment.Center }
        };
        b.MouseEnter += delegate { b.Background = CreamUi.HoverBg; };
        b.MouseLeave += delegate { b.Background = CardBg; };
        b.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        b.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; if (onClick != null) onClick(); };
        return b;
    }

    private Slider AddMiniSlider(Panel parent, string label, double min, double max, double defVal, string fmt, out TextBlock valTb, Action<double> setter)
    {
        StackPanel sp = new StackPanel { Margin = new Thickness(3, 1, 3, 2) };
        DockPanel hdr = new DockPanel();
        TextBlock tl = new TextBlock { Text = label, FontSize = 10, FontWeight = FontWeights.SemiBold, Foreground = TextMuted };
        TextBlock tv = new TextBlock { Text = defVal.ToString(fmt, CultureInfo.InvariantCulture), FontSize = 10, FontWeight = FontWeights.Bold, Foreground = TextPrimary, HorizontalAlignment = HorizontalAlignment.Right };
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
        bool pushed = false;
        sl.PreviewMouseLeftButtonDown += delegate { pushed = false; };
        sl.ValueChanged += delegate
        {
            if (syncing) return;
            if (!pushed && (sl == slPatchScale || sl == slPatchRot || sl == slPatchOpacity)) { PushUndo(); pushed = true; }
            setter(sl.Value);
            tv.Text = sl.Value.ToString(fmt, CultureInfo.InvariantCulture);
            if (sl == slPatchScale || sl == slPatchRot || sl == slPatchOpacity)
            {
                SkinV2Patch p = GetSelectedPatch();
                if (compiled != null && p != null)
                    compiled.RefreshZoneOverlay(editing, p.Zone);
                else
                {
                    compiled = new CompiledSkinV2(editing);
                    stageHost.Skin = compiled;
                }
                stageHost.InvalidateVisual();
            }
        };
        sp.Children.Add(sl);
        parent.Children.Add(sp);
        valTb = tv;
        return sl;
    }

    private void OpenColorPopupFor(UIElement target, string initialHex, Action<string> setter)
    {
        activeColorKey = "custom_tool";
        activeColorSetter = setter;
        popupHexBox.Text = initialHex;
        popupPreviewDot.Background = new SolidColorBrush(CatSkinData.ParseHex(initialHex, Colors.Gray));
        colorPopup.PlacementTarget = target;
        colorPopup.IsOpen = true;
    }

    // --- Patch Operations ---
    private SkinV2Patch GetSelectedPatch()
    {
        if (editing == null || editing.Patches == null || selectedPatchIndex < 0 || selectedPatchIndex >= editing.Patches.Count)
            return null;
        return editing.Patches[selectedPatchIndex];
    }

    private void OnPickPatchZone(SkinV2Zone z)
    {
        activePatchZone = z;
        SkinV2Patch sel = GetSelectedPatch();
        if (sel != null && sel.Zone != z && canvasTool == CanvasToolMode.Patch)
        {
            PushUndo();
            SkinV2Zone oldZone = sel.Zone;
            sel.Zone = z;
            Point defPos = DefaultPatchLocalForZone(z);
            sel.X = defPos.X;
            sel.Y = defPos.Y;
            if (compiled != null)
            {
                compiled.RefreshZoneOverlay(editing, oldZone);
                compiled.RefreshZoneOverlay(editing, z);
            }
            if (stageHost != null) stageHost.InvalidateVisual();
        }
        SyncAdvancedControls();
    }

    private Point DefaultPatchLocalForZone(SkinV2Zone zone)
    {
        if (zone == SkinV2Zone.Head) return new Point(0, -6);
        if (zone == SkinV2Zone.Body) return new Point(0, 0);
        if (editing != null && editing.TailShape == SkinV2TailShape.BobtailPom) return new Point(12, -2);
        if (editing != null && editing.TailShape == SkinV2TailShape.Plume) return new Point(46, -28);
        return new Point(42, -18);
    }

    private void AddPatchCatPill(Panel parent, PatchCatalogCat cat, string label)
    {
        Border b = new Border
        {
            Margin = new Thickness(2, 0, 2, 0),
            Padding = new Thickness(0, 3.5, 0, 3.5),
            CornerRadius = new CornerRadius(6),
            Background = ItemBg,
            BorderBrush = CardBorder,
            BorderThickness = new Thickness(1),
            Cursor = Cursors.Hand,
            SnapsToDevicePixels = true,
            Child = new TextBlock
            {
                Text = label,
                FontSize = 10.2,
                FontWeight = FontWeights.SemiBold,
                Foreground = TextMuted,
                HorizontalAlignment = HorizontalAlignment.Center
            }
        };
        b.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        b.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; SelectPatchCategory(cat); };
        patchCatBtns.Add(new KeyValuePair<PatchCatalogCat, Border>(cat, b));
        parent.Children.Add(b);
    }

    private void SelectPatchCategory(PatchCatalogCat cat)
    {
        activePatchCat = cat;
        for (int i = 0; i < patchCatBtns.Count; ++i)
        {
            bool active = patchCatBtns[i].Key == cat;
            Border b = patchCatBtns[i].Value;
            b.Background = active ? CreamUi.ActiveBg : ItemBg;
            b.BorderBrush = active ? CreamUi.BorderActive : CardBorder;
            TextBlock tb = b.Child as TextBlock;
            if (tb != null)
            {
                tb.Foreground = active ? CreamUi.TextAmber : TextMuted;
                tb.FontWeight = active ? FontWeights.Bold : FontWeights.SemiBold;
            }
        }
        RebuildPatchStampGrid();
    }

    private static Brush GetPatchThumbBrush(SkinV2PatchKind kind)
    {
        if (kind == SkinV2PatchKind.Blush || kind == SkinV2PatchKind.Heart)
            return CreamUi.B(0xE87C90);
        if (kind == SkinV2PatchKind.Star)
            return CreamUi.B(0xE2A425);
        return CreamUi.B(0x6D5A48);
    }

    private static bool IsSoftStripePatch(SkinV2PatchKind kind)
    {
        return kind == SkinV2PatchKind.ChuanMark || kind == SkinV2PatchKind.TabbyM
            || kind == SkinV2PatchKind.CheekTabby || kind == SkinV2PatchKind.EyeLiner
            || kind == SkinV2PatchKind.MackerelRibs || kind == SkinV2PatchKind.ChestNecklace
            || kind == SkinV2PatchKind.SpineStripe || kind == SkinV2PatchKind.BullseyeMark
            || kind == SkinV2PatchKind.LeopardRosette || kind == SkinV2PatchKind.TortieSpeckles
            || kind == SkinV2PatchKind.TailRing;
    }

    private void RebuildPatchStampGrid()
    {
        if (patchStampGrid == null) return;
        patchStampGrid.Children.Clear();
        for (int i = 0; i < PatchCatalog.Length; ++i)
        {
            PatchCatalogEntry entry = PatchCatalog[i];
            if (activePatchCat != PatchCatalogCat.All && entry.Cat != activePatchCat) continue;
            SkinV2PatchKind kind = entry.Kind;
            string nm = entry.Name;

            StackPanel sp = new StackPanel
            {
                Orientation = Orientation.Vertical,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            Path glyph = new Path
            {
                Data = SkinV2Renderer.GetPatchGeometry(kind),
                Fill = GetPatchThumbBrush(kind),
                Stretch = Stretch.Uniform,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            Border glyphBox = new Border
            {
                Width = 22,
                Height = 18,
                Margin = new Thickness(0, 0, 0, 2),
                HorizontalAlignment = HorizontalAlignment.Center,
                Child = glyph
            };
            sp.Children.Add(glyphBox);
            sp.Children.Add(new TextBlock
            {
                Text = nm,
                FontSize = 9.8,
                FontWeight = FontWeights.SemiBold,
                Foreground = TextPrimary,
                HorizontalAlignment = HorizontalAlignment.Center
            });

            Border sb = new Border
            {
                Margin = new Thickness(2, 2, 2, 2),
                Padding = new Thickness(2, 4, 2, 4),
                CornerRadius = new CornerRadius(7),
                Background = ItemBg,
                BorderBrush = CardBorder,
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand,
                SnapsToDevicePixels = true,
                ToolTip = nm + "（点击添加，可拖至头 / 身 / 尾任意位置）",
                Child = sp
            };
            sb.MouseEnter += delegate { sb.Background = CreamUi.HoverBg; };
            sb.MouseLeave += delegate { sb.Background = ItemBg; };
            sb.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
            sb.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; AddNewPatch(kind); };
            patchStampGrid.Children.Add(sb);
        }
    }

    private void AddNewPatch(SkinV2PatchKind kind)
    {
        if (editing.Patches == null) editing.Patches = new List<SkinV2Patch>();
        if (editing.Patches.Count >= CatSkinV2Data.MaxPatches)
        {
            ShowToast("已达贴花数量上限（64 个）");
            return;
        }
        PushUndo();
        // No per-kind zone restriction: all 25 patch kinds can be freely placed on Head / Body / Tail
        // and dragged seamlessly across body parts!
        SkinV2Zone zone = activePatchZone;
        Point spawn = DefaultPatchLocalForZone(zone);

        string col = (kind == SkinV2PatchKind.Blush || kind == SkinV2PatchKind.Heart) ? "#EF8B9C"
            : (kind == SkinV2PatchKind.Star) ? "#F4C244"
            : (kind == SkinV2PatchKind.NoseBlaze || kind == SkinV2PatchKind.SoftBlazeV || kind == SkinV2PatchKind.ChestTuft) ? editing.BellyColor
            : editing.AccentColor;
        double defaultOpacity = kind == SkinV2PatchKind.Blush ? 0.65
            : (IsSoftStripePatch(kind) ? 0.85 : 0.94);
        SkinV2Patch p = new SkinV2Patch
        {
            Id = "p_" + Guid.NewGuid().ToString("N").Substring(0, 6),
            Kind = kind, Zone = zone, X = spawn.X, Y = spawn.Y,
            Scale = 1.0, Rotation = 0, Opacity = defaultOpacity,
            Color = col, FlipX = false
        };
        editing.Patches.Add(p);
        selectedPatchIndex = editing.Patches.Count - 1;
        SetCanvasTool(CanvasToolMode.Patch);
        RecompileAndSync();
        ShowToast("已添加「" + PatchLabel(kind) + "」，可直接拖到头 / 身 / 尾任意位置");
    }

    private void MirrorDuplicateSelectedPatch()
    {
        SkinV2Patch p = GetSelectedPatch();
        if (p == null) return;
        if (editing.Patches.Count >= CatSkinV2Data.MaxPatches) { ShowToast("已达贴花上限（64 个）"); return; }
        PushUndo();
        SkinV2Patch copy = p.Clone();
        copy.Id = "p_" + Guid.NewGuid().ToString("N").Substring(0, 6);
        copy.X = -p.X;
        copy.Rotation = -p.Rotation;
        copy.FlipX = !p.FlipX;
        editing.Patches.Add(copy);
        selectedPatchIndex = editing.Patches.Count - 1;
        RecompileAndSync();
        ShowToast("已水平镜像复制贴花");
    }

    private void MoveSelectedPatch(int delta)
    {
        SkinV2Patch p = GetSelectedPatch();
        if (p == null) return;
        int next = selectedPatchIndex + delta;
        if (next < 0 || next >= editing.Patches.Count) return;
        PushUndo();
        editing.Patches.RemoveAt(selectedPatchIndex);
        editing.Patches.Insert(next, p);
        selectedPatchIndex = next;
        RecompileAndSync();
    }

    private void DeleteSelectedPatch()
    {
        SkinV2Patch p = GetSelectedPatch();
        if (p == null) return;
        PushUndo();
        editing.Patches.RemoveAt(selectedPatchIndex);
        if (selectedPatchIndex >= editing.Patches.Count) selectedPatchIndex = editing.Patches.Count - 1;
        RecompileAndSync();
    }

    // --- Interactive Stage Mouse Handlers, Zoom/Pan & Live Overlay ---
    private void WireStageCanvasTools()
    {
        stageHost.DrawOverlay = DrawStageToolOverlay;
        stageBorder.PreviewMouseWheel += OnStageMouseWheel;
        stageHost.MouseLeftButtonDown += OnStageMouseDown;
        stageHost.MouseMove += OnStageMouseMove;
        stageHost.MouseLeftButtonUp += OnStageMouseUp;
        stageHost.MouseRightButtonDown += OnStagePanDown;
        stageHost.MouseRightButtonUp += OnStagePanUp;
        stageHost.MouseDown += delegate(object s, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Middle) OnStagePanDown(s, e);
        };
        stageHost.MouseUp += delegate(object s, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Middle) OnStagePanUp(s, e);
        };
    }

    private void OnStageMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (stageHost == null) return;
        double factor = e.Delta > 0 ? 1.15 : (1.0 / 1.15);
        Point anchor = e.GetPosition(stageHost);
        stageHost.SetZoomAround(stageHost.Zoom * factor, anchor);
        UpdateZoomLabel();
        stageHost.InvalidateVisual();
        e.Handled = true;
    }

    private void OnStagePanDown(object sender, MouseButtonEventArgs e)
    {
        if (stageHost == null) return;
        panningStage = true;
        panStartStage = e.GetPosition(stageHost);
        panOriginX = stageHost.PanX;
        panOriginY = stageHost.PanY;
        stageHost.CaptureMouse();
        stageHost.Cursor = Cursors.SizeAll;
        e.Handled = true;
    }

    private void OnStagePanUp(object sender, MouseButtonEventArgs e)
    {
        if (!panningStage) return;
        panningStage = false;
        if (stageHost.IsMouseCaptured) stageHost.ReleaseMouseCapture();
        stageHost.Cursor = (canvasTool == CanvasToolMode.Brush || canvasTool == CanvasToolMode.Eraser)
            ? Cursors.Cross : (canvasTool == CanvasToolMode.Patch ? Cursors.Hand : Cursors.Arrow);
        e.Handled = true;
    }

    private void OnStageMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (compiled == null) return;
        Point stagePt = e.GetPosition(stageHost);
        Point canvasPt = stageHost.StageToCanvas(stagePt);

        // In View mode when zoomed in, left-drag conveniently pans the zoomed stage.
        if (canvasTool == CanvasToolMode.View && stageHost.Zoom > 1.01)
        {
            OnStagePanDown(sender, e);
            return;
        }

        if (canvasTool == CanvasToolMode.Patch)
        {
            int hit = HitTestPatch(canvasPt);
            selectedPatchIndex = hit;
            if (hit >= 0)
            {
                SkinV2Patch p = editing.Patches[hit];
                activePatchZone = p.Zone;
                Matrix m = SkinV2Renderer.GetZoneMatrix(compiled, p.Zone);
                Point centerCanvas = m.Transform(new Point(p.X, p.Y));
                patchDragCanvasOffset = centerCanvas - canvasPt;
                draggingPatch = true;
                pushedPatchDragUndo = false;
                stageHost.CaptureMouse();
            }
            SyncAdvancedControls();
            stageHost.InvalidateVisual();
            e.Handled = true;
        }
        else if (canvasTool == CanvasToolMode.Brush)
        {
            if (editing.Strokes.Count >= CatSkinV2Data.MaxStrokes)
            {
                ShowToast("已达手绘上限（200 笔），请用橡皮擦除后再画");
                return;
            }
            if (editing.TotalStrokePoints() >= CatSkinV2Data.MaxTotalStrokePoints)
            {
                ShowToast("已达总点数上限（5000 点）");
                return;
            }
            Matrix inv = SkinV2Renderer.GetZoneMatrix(compiled, activeBrushZone);
            if (!inv.HasInverse) return;
            inv.Invert();
            Point local = inv.Transform(canvasPt);
            liveStrokePts.Clear();
            liveMirrorPts.Clear();
            liveStrokePts.Add(local);
            if (brushMirror && activeBrushZone != SkinV2Zone.Tail) liveMirrorPts.Add(new Point(-local.X, local.Y));
            paintingStroke = true;
            stageHost.CaptureMouse();
            stageHost.InvalidateVisual();
            e.Handled = true;
        }
        else if (canvasTool == CanvasToolMode.Eraser)
        {
            TryEraseStrokeAt(canvasPt);
            stageHost.CaptureMouse();
            e.Handled = true;
        }
    }

    private void OnStageMouseMove(object sender, MouseEventArgs e)
    {
        if (compiled == null) return;
        Point pt = e.GetPosition(stageHost);

        if (panningStage)
        {
            stageHost.PanX = panOriginX + (pt.X - panStartStage.X);
            stageHost.PanY = panOriginY + (pt.Y - panStartStage.Y);
            stageHost.ClampPan();
            stageHost.InvalidateVisual();
            return;
        }

        if (canvasTool == CanvasToolMode.View)
        {
            if (stageHost.ActualWidth > 1 && stageHost.ActualHeight > 1)
            {
                targetGx = CatArt.Limit((pt.X / stageHost.ActualWidth - 0.5) * 2.0, -1, 1);
                targetGy = CatArt.Limit((pt.Y / stageHost.ActualHeight - 0.42) * 2.0, -1, 1);
            }
            return;
        }

        Point canvasPt = stageHost.StageToCanvas(pt);
        if (canvasTool == CanvasToolMode.Patch && draggingPatch && e.LeftButton == MouseButtonState.Pressed)
        {
            SkinV2Patch p = GetSelectedPatch();
            if (p == null) return;
            Point desiredCanvas = canvasPt + patchDragCanvasOffset;
            SkinV2Zone oldZone = p.Zone;
            SkinV2Zone nextZone = SkinV2Renderer.HitTestBodyZone(compiled, desiredCanvas, oldZone);
            Matrix inv = SkinV2Renderer.GetZoneMatrix(compiled, nextZone);
            if (!inv.HasInverse) return;
            inv.Invert();
            Point nextLocal = inv.Transform(desiredCanvas);

            double dx = nextLocal.X - p.X, dy = nextLocal.Y - p.Y;
            if (nextZone != oldZone || dx * dx + dy * dy > 0.05)
            {
                if (!pushedPatchDragUndo) { PushUndo(); pushedPatchDragUndo = true; }
                p.Zone = nextZone;
                p.X = nextLocal.X;
                p.Y = nextLocal.Y;
                p.Clamp();
                compiled.RefreshZoneOverlay(editing, oldZone);
                if (nextZone != oldZone)
                {
                    compiled.RefreshZoneOverlay(editing, nextZone);
                    activePatchZone = nextZone;
                    if (selectedPatchLabel != null)
                        selectedPatchLabel.Text = "已选：" + PatchLabel(p.Kind) + "（" + ZoneLabel(p.Zone) + "）";
                    for (int i = 0; i < patchZoneBtns.Count; ++i)
                    {
                        bool on = patchZoneBtns[i].Key == activePatchZone;
                        patchZoneBtns[i].Value.Background = on ? ActiveBg : ItemBg;
                        patchZoneBtns[i].Value.BorderBrush = on ? ActiveBorder : CardBorder;
                    }
                }
                stageHost.InvalidateVisual();
            }
        }
        else if (canvasTool == CanvasToolMode.Brush && paintingStroke && e.LeftButton == MouseButtonState.Pressed)
        {
            Matrix inv = SkinV2Renderer.GetZoneMatrix(compiled, activeBrushZone);
            if (!inv.HasInverse) return;
            inv.Invert();
            Point local = inv.Transform(canvasPt);
            Point prev = liveStrokePts[liveStrokePts.Count - 1];
            double dx = local.X - prev.X, dy = local.Y - prev.Y;
            // Per v2.md §5.5: minimum sampling spacing 2.2px
            if (dx * dx + dy * dy >= 2.2 * 2.2 && liveStrokePts.Count < 350)
            {
                liveStrokePts.Add(local);
                if (brushMirror && activeBrushZone != SkinV2Zone.Tail) liveMirrorPts.Add(new Point(-local.X, local.Y));
                stageHost.InvalidateVisual();
            }
        }
        else if (canvasTool == CanvasToolMode.Eraser && e.LeftButton == MouseButtonState.Pressed)
        {
            TryEraseStrokeAt(canvasPt);
        }
    }

    private void OnStageMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (panningStage)
        {
            OnStagePanUp(sender, e);
            return;
        }
        if (stageHost.IsMouseCaptured) stageHost.ReleaseMouseCapture();
        if (draggingPatch)
        {
            draggingPatch = false;
            SyncAdvancedControls();
            stageHost.InvalidateVisual();
        }
        if (paintingStroke)
        {
            paintingStroke = false;
            if (liveStrokePts.Count > 0)
            {
                List<Point> simp = SkinV2Stroke.Simplify(liveStrokePts, 1.35);
                List<Point> simpMirror = liveMirrorPts.Count > 0 ? SkinV2Stroke.Simplify(liveMirrorPts, 1.35) : null;
                int neededPts = simp.Count + (simpMirror != null ? simpMirror.Count : 0);
                if (editing.TotalStrokePoints() + neededPts > CatSkinV2Data.MaxTotalStrokePoints)
                {
                    ShowToast("点数超过 5000 上限，本次落笔未保存");
                }
                else
                {
                    PushUndo();
                    editing.Strokes.Add(new SkinV2Stroke
                    {
                        Zone = activeBrushZone, Color = brushColor,
                        Width = brushWidth, Opacity = brushOpacity, Points = simp
                    });
                    if (simpMirror != null && editing.Strokes.Count < CatSkinV2Data.MaxStrokes)
                    {
                        editing.Strokes.Add(new SkinV2Stroke
                        {
                            Zone = activeBrushZone, Color = brushColor,
                            Width = brushWidth, Opacity = brushOpacity, Points = simpMirror
                        });
                    }
                    RecompileAndSync();
                }
            }
            liveStrokePts.Clear();
            liveMirrorPts.Clear();
            stageHost.InvalidateVisual();
        }
    }

    private int HitTestPatch(Point canvasPt)
    {
        if (editing == null || editing.Patches == null) return -1;
        for (int i = editing.Patches.Count - 1; i >= 0; --i)
        {
            SkinV2Patch p = editing.Patches[i];
            if (p == null) continue;
            Matrix m = SkinV2Renderer.GetZoneMatrix(compiled, p.Zone);
            Point center = m.Transform(new Point(p.X, p.Y));
            double hitR = Math.Max(18.0, 18.0 * p.Scale);
            double dx = canvasPt.X - center.X, dy = canvasPt.Y - center.Y;
            if (dx * dx + dy * dy <= hitR * hitR) return i;
        }
        return -1;
    }

    private void TryEraseStrokeAt(Point canvasPt)
    {
        if (editing == null || editing.Strokes == null || editing.Strokes.Count == 0) return;
        for (int i = editing.Strokes.Count - 1; i >= 0; --i)
        {
            SkinV2Stroke st = editing.Strokes[i];
            if (st == null || st.Points == null || st.Points.Count == 0) continue;
            Matrix m = SkinV2Renderer.GetZoneMatrix(compiled, st.Zone);
            double hitDist = Math.Max(10.0, st.Width * 0.75);
            double hitSq = hitDist * hitDist;
            bool hit = false;
            if (st.Points.Count == 1)
            {
                Point p0 = m.Transform(st.Points[0]);
                double dx = canvasPt.X - p0.X, dy = canvasPt.Y - p0.Y;
                hit = dx * dx + dy * dy <= hitSq;
            }
            else
            {
                for (int k = 0; k < st.Points.Count - 1; ++k)
                {
                    Point a = m.Transform(st.Points[k]);
                    Point b = m.Transform(st.Points[k + 1]);
                    if (DistPointToSegmentSq(canvasPt, a, b) <= hitSq) { hit = true; break; }
                }
            }
            if (hit)
            {
                PushUndo();
                editing.Strokes.RemoveAt(i);
                RecompileAndSync();
                return;
            }
        }
    }

    private static double DistPointToSegmentSq(Point p, Point a, Point b)
    {
        double dx = b.X - a.X, dy = b.Y - a.Y;
        double lenSq = dx * dx + dy * dy;
        if (lenSq < 1e-6) return (p.X - a.X) * (p.X - a.X) + (p.Y - a.Y) * (p.Y - a.Y);
        double t = ((p.X - a.X) * dx + (p.Y - a.Y) * dy) / lenSq;
        if (t < 0) t = 0; else if (t > 1) t = 1;
        double px = a.X + t * dx - p.X, py = a.Y + t * dy - p.Y;
        return px * px + py * py;
    }

    private void DrawStageToolOverlay(DrawingContext dc)
    {
        if (compiled == null) return;
        // 1. Selected patch highlight ring in Patch mode
        if (canvasTool == CanvasToolMode.Patch)
        {
            SkinV2Patch p = GetSelectedPatch();
            if (p != null)
            {
                Matrix m = SkinV2Renderer.GetZoneMatrix(compiled, p.Zone);
                Point c = m.Transform(new Point(p.X, p.Y));
                double r = Math.Max(18.0, 17.0 * p.Scale);
                Pen dash = new Pen(CreamUi.BorderActive, 1.8) { DashStyle = DashStyles.Dash };
                dc.DrawEllipse(null, dash, c, r, r);
                dc.DrawEllipse(Brushes.White, new Pen(CreamUi.BorderActive, 1.4), c, 3.2, 3.2);
            }
        }
        // 2. Live freehand stroke preview while drawing
        if (paintingStroke && liveStrokePts.Count > 0)
        {
            Matrix m = SkinV2Renderer.GetZoneMatrix(compiled, activeBrushZone);
            Color col = CatSkinData.ParseHex(brushColor, Colors.Gray);
            byte a = (byte)Math.Max(20, Math.Min(255, (int)Math.Round(brushOpacity * 255.0)));
            SolidColorBrush br = new SolidColorBrush(Color.FromArgb(a, col.R, col.G, col.B));
            Pen pen = new Pen(br, brushWidth) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };

            dc.PushTransform(new MatrixTransform(m));
            DrawPreviewPts(dc, br, pen, liveStrokePts);
            if (liveMirrorPts.Count > 0) DrawPreviewPts(dc, br, pen, liveMirrorPts);
            dc.Pop();
        }
    }

    private static void DrawPreviewPts(DrawingContext dc, Brush br, Pen pen, List<Point> pts)
    {
        if (pts.Count == 1) dc.DrawEllipse(br, null, pts[0], pen.Thickness * 0.5, pen.Thickness * 0.5);
        else
        {
            Geometry g = SkinV2Renderer.BuildSmoothStrokeGeometry(pts);
            if (g != null) dc.DrawGeometry(null, pen, g);
        }
    }

    private void SyncAdvancedControls()
    {
        for (int i = 0; i < canvasToolBtns.Count; ++i)
        {
            bool on = canvasToolBtns[i].Key == canvasTool;
            canvasToolBtns[i].Value.Background = on ? ActiveBg : Brushes.Transparent;
            canvasToolBtns[i].Value.BorderBrush = on ? ActiveBorder : Brushes.Transparent;
        }
        for (int i = 0; i < patchZoneBtns.Count; ++i)
        {
            bool on = patchZoneBtns[i].Key == activePatchZone;
            patchZoneBtns[i].Value.Background = on ? ActiveBg : ItemBg;
            patchZoneBtns[i].Value.BorderBrush = on ? ActiveBorder : CardBorder;
        }
        for (int i = 0; i < brushZoneBtns.Count; ++i)
        {
            bool on = brushZoneBtns[i].Key == activeBrushZone;
            brushZoneBtns[i].Value.Background = on ? ActiveBg : ItemBg;
            brushZoneBtns[i].Value.BorderBrush = on ? ActiveBorder : CardBorder;
        }
        if (brushModePill != null)
        {
            bool on = canvasTool == CanvasToolMode.Brush;
            brushModePill.Background = on ? ActiveBg : ItemBg;
            brushModePill.BorderBrush = on ? ActiveBorder : CardBorder;
        }
        if (eraserModePill != null)
        {
            bool on = canvasTool == CanvasToolMode.Eraser;
            eraserModePill.Background = on ? ActiveBg : ItemBg;
            eraserModePill.BorderBrush = on ? ActiveBorder : CardBorder;
        }
        if (stageHintText != null)
        {
            stageHintText.Text = canvasTool == CanvasToolMode.View ? "移动鼠标测试眼神跟随 · 滚轮缩放 · 右键拖动画布"
                : canvasTool == CanvasToolMode.Patch ? "拖拽贴花跨头/身/尾自动归属 · 滚轮缩放 · 右键平移"
                : canvasTool == CanvasToolMode.Brush ? "按住左键绘制，松手自动平滑 · 滚轮缩放 · 右键平移"
                : "点击或划过笔触整笔擦除 · 滚轮缩放 · 右键平移";
        }
        if (patchCountText != null && editing != null)
            patchCountText.Text = (editing.Patches != null ? editing.Patches.Count : 0) + " / " + CatSkinV2Data.MaxPatches;
        if (strokeCountText != null && editing != null)
            strokeCountText.Text = (editing.Strokes != null ? editing.Strokes.Count : 0) + " 笔 · " + editing.TotalStrokePoints() + " / " + CatSkinV2Data.MaxTotalStrokePoints + " 点";

        SkinV2Patch sel = GetSelectedPatch();
        if (selectedPatchLabel != null)
        {
            if (sel == null)
            {
                selectedPatchLabel.Text = "未选中贴花（点击画布或上方新增）";
                if (patchColorDot != null) patchColorDot.Visibility = Visibility.Collapsed;
            }
            else
            {
                selectedPatchLabel.Text = "已选：" + PatchLabel(sel.Kind) + "（" + ZoneLabel(sel.Zone) + "）";
                if (patchColorDot != null)
                {
                    patchColorDot.Visibility = Visibility.Visible;
                    patchColorDot.Background = new SolidColorBrush(CatSkinData.ParseHex(sel.Color, Colors.Gray));
                }
                if (slPatchScale != null) { slPatchScale.Value = sel.Scale; valPatchScale.Text = sel.Scale.ToString("0.0×", CultureInfo.InvariantCulture); }
                if (slPatchRot != null) { slPatchRot.Value = sel.Rotation; valPatchRot.Text = sel.Rotation.ToString("0°", CultureInfo.InvariantCulture); }
                if (slPatchOpacity != null) { slPatchOpacity.Value = sel.Opacity; valPatchOpacity.Text = sel.Opacity.ToString("0%", CultureInfo.InvariantCulture); }
                if (chkPatchFlip != null) chkPatchFlip.IsChecked = sel.FlipX;
            }
        }
    }

    private static string PatchLabel(SkinV2PatchKind k)
    {
        for (int i = 0; i < PatchCatalog.Length; ++i)
            if (PatchCatalog[i].Kind == k) return PatchCatalog[i].Name;
        return "圆斑";
    }

    private static string ZoneLabel(SkinV2Zone z)
    {
        return z == SkinV2Zone.Head ? "头" : (z == SkinV2Zone.Body ? "身" : "尾");
    }

    private void CopyShareCode()
    {
        if (editing == null) return;
        string code;
        try
        {
            code = SkinV2Store.EncodeShareCode(editing);
        }
        catch (Exception ex)
        {
            ShowToast("生成短码失败：" + ex.Message);
            return;
        }
        bool openedFallback;
        if (CreamUi.TryCopyText(code, this, out openedFallback))
            ShowToast("已复制分享短码（" + code.Length + " 字符），直接粘贴发给好友即可");
        else if (openedFallback)
            ShowToast("系统剪贴板被占用，已在弹窗中为你选中短码");
    }
}
