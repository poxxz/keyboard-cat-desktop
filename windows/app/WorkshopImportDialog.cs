using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;
using Drawing = System.Drawing;

// Unified Cream-styled Import Preview Dialog (supports CAT2: share codes, .catskin2 files, and .catpack zips)
// plus ImageColorPickerDialog for picking colors from local reference images.
internal sealed class WorkshopImportDialog : Window
{
    private static readonly FontFamily UiFont = new FontFamily("Microsoft YaHei UI, Segoe UI");

    private readonly TextBox codeBox;
    private readonly Border previewCard;
    private readonly Grid previewThumbHost;
    private readonly TextBlock previewTitle;
    private readonly TextBlock previewMeta;
    private readonly TextBlock statusText;
    private readonly Border overwriteBtn;
    private readonly Border copyBtn;
    private readonly Border applyBtn;

    private List<CatSkinV2Data> parsedSkins = new List<CatSkinV2Data>();
    private bool hasConflict;

    public List<CatSkinV2Data> ImportedSkins { get; private set; }
    public bool ImportAsCopy { get; private set; }

    public WorkshopImportDialog(Window owner)
    {
        Title = "导入 2.0 皮肤 / 短码 / 合集包";
        CreamUi.AttachNativeChrome(this, 42, false);
        Owner = owner;
        WindowStartupLocation = owner != null ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen;
        Topmost = owner != null && owner.Topmost;
        ShowInTaskbar = false;
        Width = 480;
        SizeToContent = SizeToContent.Height;
        FontFamily = UiFont;
        UseLayoutRounding = true;
        SnapsToDevicePixels = true;
        TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);

        ImportedSkins = new List<CatSkinV2Data>();

        Border frame = new Border
        {
            Background = CreamUi.CreamBg,
            BorderBrush = CreamUi.B(0xDDD2BC),
            BorderThickness = new Thickness(1),
            SnapsToDevicePixels = true
        };
        DockPanel root = new DockPanel { LastChildFill = true };

        // Top bar
        Border bar = new Border
        {
            Height = 42,
            Background = CreamUi.Grad(0xFFFDF6, 0xF3EBDA),
            BorderBrush = CreamUi.BorderNormal,
            BorderThickness = new Thickness(0, 0, 0, 1),
            Padding = new Thickness(14, 0, 10, 0)
        };
        DockPanel barRow = new DockPanel { LastChildFill = false };
        TextBlock barTitle = new TextBlock
        {
            Text = "导入皮肤（短码 / .catskin2 / .catpack）",
            FontSize = 13,
            FontWeight = FontWeights.Bold,
            Foreground = CreamUi.TextPrimary,
            VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(barTitle, Dock.Left);
        barRow.Children.Add(barTitle);

        System.Windows.Shapes.Path closePath = new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse("M 1.5,1.5 L 9.5,9.5 M 9.5,1.5 L 1.5,9.5"),
            Width = 11, Height = 11, Stroke = CreamUi.TextMuted, StrokeThickness = 1.5,
            StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
        };
        Border closeBtn = new Border
        {
            Width = 26, Height = 26, CornerRadius = new CornerRadius(7),
            Background = CreamUi.B(0xEFE7D8), BorderBrush = CreamUi.B(0xDFD5C0), BorderThickness = new Thickness(1),
            Cursor = Cursors.Hand, VerticalAlignment = VerticalAlignment.Center,
            Child = closePath
        };
        CreamUi.MakeCaptionInteractive(closeBtn);
        closeBtn.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        closeBtn.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; DialogResult = false; Close(); };
        DockPanel.SetDock(closeBtn, Dock.Right);
        barRow.Children.Add(closeBtn);
        bar.Child = barRow;
        DockPanel.SetDock(bar, Dock.Top);
        root.Children.Add(bar);

        // Content body
        StackPanel body = new StackPanel { Margin = new Thickness(14, 12, 14, 14) };

        // 1. File picker + Share code input
        DockPanel fileRow = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
        Border pickFileBtn = MakeBtn("选择本地文件 (.catskin2 / .catpack)", false, PickFile);
        DockPanel.SetDock(pickFileBtn, Dock.Left);
        fileRow.Children.Add(pickFileBtn);
        fileRow.Children.Add(new TextBlock
        {
            Text = "或在下方粘贴好友分享的 CAT2: 短码",
            FontSize = 11,
            Foreground = CreamUi.TextMuted,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(10, 0, 0, 0)
        });
        body.Children.Add(fileRow);

        DockPanel codeRow = new DockPanel { LastChildFill = true, Margin = new Thickness(0, 0, 0, 8) };
        Border parseBtn = MakeBtn("解析预览", false, ParseShareCode);
        parseBtn.Margin = new Thickness(6, 0, 0, 0);
        DockPanel.SetDock(parseBtn, Dock.Right);
        codeRow.Children.Add(parseBtn);

        codeBox = new TextBox { FontSize = 11.2, ToolTip = "粘贴以 CAT2: 开头的分享短码" };
        codeBox.KeyDown += delegate(object s, KeyEventArgs e) { if (e.Key == Key.Enter) ParseShareCode(); };
        codeRow.Children.Add(CreamUi.WrapCreamTextBox(codeBox, 28, 7));
        body.Children.Add(codeRow);

        statusText = new TextBlock
        {
            Text = "选择文件或粘贴短码后，将在此先预览小猫头像与信息",
            FontSize = 11,
            Foreground = CreamUi.TextMuted,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(2, 0, 2, 8)
        };
        body.Children.Add(statusText);

        // 2. Live Vector Portrait Preview Card
        previewCard = new Border
        {
            Background = CreamUi.CardBg,
            BorderBrush = CreamUi.BorderNormal,
            BorderThickness = new Thickness(1.2),
            CornerRadius = new CornerRadius(11),
            Padding = new Thickness(12, 10, 12, 10),
            Margin = new Thickness(0, 0, 0, 12),
            Visibility = Visibility.Collapsed,
            SnapsToDevicePixels = true
        };
        DockPanel pRow = new DockPanel { LastChildFill = true };
        previewThumbHost = new Grid { Width = 86, Height = 78, Margin = new Thickness(0, 0, 12, 0) };
        Border thumbFrame = new Border
        {
            Width = 86, Height = 78, CornerRadius = new CornerRadius(10),
            Background = CreamUi.Grad(0xFFFDF8, 0xF4EBD8),
            BorderBrush = CreamUi.B(0xE8DEC8), BorderThickness = new Thickness(1),
            Child = previewThumbHost
        };
        DockPanel.SetDock(thumbFrame, Dock.Left);
        pRow.Children.Add(thumbFrame);

        StackPanel metaCol = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        previewTitle = new TextBlock { FontSize = 14, FontWeight = FontWeights.Bold, Foreground = CreamUi.TextPrimary };
        previewMeta = new TextBlock { FontSize = 11, Foreground = CreamUi.TextMuted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0), LineHeight = 17 };
        metaCol.Children.Add(previewTitle);
        metaCol.Children.Add(previewMeta);
        pRow.Children.Add(metaCol);
        previewCard.Child = pRow;
        body.Children.Add(previewCard);

        // 3. Action footer
        StackPanel footer = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        Border cancelBtn = MakeBtn("取消", false, delegate { DialogResult = false; Close(); });
        copyBtn = MakeBtn("存为新副本", false, delegate { CommitImport(true); });
        copyBtn.Margin = new Thickness(6, 0, 0, 0);
        copyBtn.Visibility = Visibility.Collapsed;
        overwriteBtn = MakeBtn("覆盖原皮肤", true, delegate { CommitImport(false); });
        overwriteBtn.Margin = new Thickness(6, 0, 0, 0);
        overwriteBtn.Visibility = Visibility.Collapsed;
        applyBtn = MakeBtn("确认导入", true, delegate { CommitImport(false); });
        applyBtn.Margin = new Thickness(6, 0, 0, 0);
        applyBtn.Visibility = Visibility.Collapsed;

        footer.Children.Add(cancelBtn);
        footer.Children.Add(copyBtn);
        footer.Children.Add(overwriteBtn);
        footer.Children.Add(applyBtn);
        body.Children.Add(footer);

        root.Children.Add(body);
        frame.Child = root;
        Content = frame;

        PreviewKeyDown += delegate(object s, KeyEventArgs e)
        {
            if (e.Key == Key.Escape) { DialogResult = false; Close(); e.Handled = true; }
        };

        // Auto-detect CAT2: share code from clipboard for 1-click convenience
        try
        {
            if (Clipboard.ContainsText())
            {
                string clip = (Clipboard.GetText() ?? "").Trim();
                if (clip.StartsWith("CAT2:", StringComparison.OrdinalIgnoreCase) && clip.Length < 40000)
                {
                    codeBox.Text = clip;
                    ParseShareCode();
                }
            }
        }
        catch { }
    }

    private void PickFile()
    {
        OpenFileDialog dlg = new OpenFileDialog
        {
            Title = "选择 2.0 皮肤或合集包",
            Filter = "皮肤工坊 2.0 (*.catskin2;*.catpack)|*.catskin2;*.catpack|单个皮肤 (*.catskin2)|*.catskin2|合集包 (*.catpack)|*.catpack"
        };
        if (dlg.ShowDialog(this) != true) return;
        string path = dlg.FileName;
        if (path.EndsWith(".catpack", StringComparison.OrdinalIgnoreCase))
        {
            int skipped; string err;
            List<CatSkinV2Data> list = SkinV2Store.InspectPack(path, out skipped, out err);
            if (!string.IsNullOrEmpty(err)) { ShowError(err); return; }
            if (list.Count == 0) { ShowError(skipped > 0 ? "包内皮肤需要更新版本的程序才能打开。" : "合集包内没有有效的 .catskin2 皮肤。"); return; }
            ShowPreview(list, skipped);
        }
        else
        {
            bool tooNew; string err;
            CatSkinV2Data sk = SkinV2Store.LoadFile(path, out tooNew, out err);
            if (sk == null) { ShowError(err ?? "无法解析皮肤文件。"); return; }
            ShowPreview(new List<CatSkinV2Data> { sk }, 0);
        }
    }

    private void ParseShareCode()
    {
        bool tooNew; string err;
        CatSkinV2Data sk = SkinV2Store.DecodeShareCode(codeBox.Text, out tooNew, out err);
        if (sk == null) { ShowError(err ?? "短码无效。"); return; }
        ShowPreview(new List<CatSkinV2Data> { sk }, 0);
    }

    private void ShowError(string msg)
    {
        parsedSkins.Clear();
        previewCard.Visibility = Visibility.Collapsed;
        applyBtn.Visibility = Visibility.Collapsed;
        overwriteBtn.Visibility = Visibility.Collapsed;
        copyBtn.Visibility = Visibility.Collapsed;
        statusText.Foreground = CreamUi.B(0xA64231);
        statusText.Text = msg;
    }

    private void ShowPreview(List<CatSkinV2Data> list, int skippedTooNew)
    {
        parsedSkins = list;
        hasConflict = false;
        for (int i = 0; i < list.Count; ++i)
            if (SkinV2Store.HasConflict(list[i])) { hasConflict = true; break; }

        CatSkinV2Data first = list[0];
        previewThumbHost.Children.Clear();
        previewThumbHost.Children.Add(RenderPortrait(first, 74, 68));

        if (list.Count == 1)
        {
            previewTitle.Text = string.IsNullOrEmpty(first.Name) ? "未命名小猫" : first.Name;
            string modeStr = first.Mode == SkinV2Mode.Recolor ? "官方模板换色" : "从零捏猫";
            int pCnt = first.Patches != null ? first.Patches.Count : 0;
            int sCnt = first.Strokes != null ? first.Strokes.Count : 0;
            previewMeta.Text = string.Format(CultureInfo.InvariantCulture,
                "模式：{0}  ·  贴花：{1} 个  ·  手绘：{2} 笔\n{3}",
                modeStr, pCnt, sCnt,
                hasConflict ? "本地已存在同 ID 皮肤，请选择覆盖或存为新副本" : "无 ID 冲突，可直接导入并应用");
        }
        else
        {
            previewTitle.Text = "皮肤合集包（共 " + list.Count + " 套）";
            previewMeta.Text = "首套预览：「" + first.Name + "」"
                + (skippedTooNew > 0 ? ("\n已跳过 " + skippedTooNew + " 套需要新版程序的皮肤") : "")
                + (hasConflict ? "\n检测到部分同 ID 皮肤，请选择覆盖或全部存为新副本" : "\n无冲突，可直接批量导入");
        }

        previewCard.Visibility = Visibility.Visible;
        statusText.Foreground = CreamUi.B(0x3D6E2A);
        statusText.Text = "解析成功，请确认预览后导入：";

        if (hasConflict)
        {
            applyBtn.Visibility = Visibility.Collapsed;
            overwriteBtn.Visibility = Visibility.Visible;
            copyBtn.Visibility = Visibility.Visible;
        }
        else
        {
            applyBtn.Visibility = Visibility.Visible;
            overwriteBtn.Visibility = Visibility.Collapsed;
            copyBtn.Visibility = Visibility.Collapsed;
        }
    }

    private void CommitImport(bool asCopy)
    {
        if (parsedSkins == null || parsedSkins.Count == 0) return;
        ImportAsCopy = asCopy;
        ImportedSkins = new List<CatSkinV2Data>();
        for (int i = 0; i < parsedSkins.Count; ++i)
        {
            CatSkinV2Data sk = parsedSkins[i].Clone();
            if (asCopy && SkinV2Store.HasConflict(sk))
            {
                sk.Id = CatSkinV2Data.NewId();
                string nm = (sk.Name ?? "小猫").Trim();
                sk.Name = nm.Length > 18 ? nm.Substring(0, 18) + " (导入)" : (nm + " (导入)");
            }
            ImportedSkins.Add(sk);
        }
        DialogResult = true;
        Close();
    }

    public static Image RenderPortrait(CatSkinV2Data skin, double width, double height)
    {
        CompiledSkinV2 compiled = new CompiledSkinV2(skin);
        DrawingGroup art = new DrawingGroup();
        using (DrawingContext dc = art.Open())
        {
            dc.DrawRectangle(Brushes.Transparent, null, new Rect(-74, -98, 148, 148));
            SkinV2Renderer.DrawPortrait(dc, compiled);
        }
        art.Freeze();
        DrawingImage img = new DrawingImage(art);
        img.Freeze();
        return new Image { Source = img, Width = width, Height = height, Stretch = Stretch.Uniform };
    }

    private static Border MakeBtn(string text, bool primary, Action onClick)
    {
        Brush normalBg = primary ? (Brush)CreamUi.Grad(0xFFCA52, 0xF0A019) : CreamUi.CardBg;
        Brush hoverBg = primary ? (Brush)CreamUi.Grad(0xFFD670, 0xF5AE28) : CreamUi.HoverBg;
        Border b = new Border
        {
            Padding = new Thickness(12, 5.5, 12, 5.5),
            CornerRadius = new CornerRadius(8),
            Background = normalBg,
            BorderBrush = primary ? CreamUi.B(0xDF9112) : CreamUi.BorderNormal,
            BorderThickness = new Thickness(1),
            Cursor = Cursors.Hand,
            SnapsToDevicePixels = true,
            Child = new TextBlock
            {
                Text = text, FontSize = 11.2,
                FontWeight = primary ? FontWeights.Bold : FontWeights.SemiBold,
                Foreground = primary ? CreamUi.B(0x4D2E05) : CreamUi.TextPrimary
            }
        };
        b.MouseEnter += delegate { b.Background = hoverBg; };
        b.MouseLeave += delegate { b.Background = normalBg; };
        b.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        b.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; if (onClick != null) onClick(); };
        return b;
    }
}

// Local image pixel color picker dialog (v2.md §5.3: supports sampling colors from reference photos).
internal sealed class ImageColorPickerDialog : Window
{
    public string PickedHex { get; private set; }

    public ImageColorPickerDialog(Window owner, string imagePath)
    {
        Title = "从图片点击取色";
        CreamUi.AttachNativeChrome(this, 40, false);
        Owner = owner;
        WindowStartupLocation = owner != null ? WindowStartupLocation.CenterOwner : WindowStartupLocation.CenterScreen;
        Topmost = owner != null && owner.Topmost;
        ShowInTaskbar = false;
        Width = 520;
        Height = 440;
        FontFamily = new FontFamily("Microsoft YaHei UI, Segoe UI");

        Drawing.Bitmap bmp = new Drawing.Bitmap(imagePath);
        BitmapImage bi = new BitmapImage();
        bi.BeginInit();
        bi.CacheOption = BitmapCacheOption.OnLoad;
        bi.UriSource = new Uri(imagePath);
        bi.EndInit();
        bi.Freeze();

        Border frame = new Border { Background = CreamUi.CreamBg, BorderBrush = CreamUi.B(0xDDD2BC), BorderThickness = new Thickness(1) };
        DockPanel root = new DockPanel { LastChildFill = true };

        Border bar = new Border
        {
            Height = 40, Background = CreamUi.Grad(0xFFFDF6, 0xF3EBDA),
            BorderBrush = CreamUi.BorderNormal, BorderThickness = new Thickness(0, 0, 0, 1),
            Padding = new Thickness(14, 0, 10, 0)
        };
        DockPanel barRow = new DockPanel { LastChildFill = false };
        TextBlock title = new TextBlock { Text = "点击图片任意位置即可取色（Esc 取消）", FontSize = 12.5, FontWeight = FontWeights.Bold, Foreground = CreamUi.TextPrimary, VerticalAlignment = VerticalAlignment.Center };
        DockPanel.SetDock(title, Dock.Left);
        barRow.Children.Add(title);

        Border closeBtn = new Border
        {
            Width = 26, Height = 26, CornerRadius = new CornerRadius(7),
            Background = CreamUi.B(0xEFE7D8), BorderBrush = CreamUi.B(0xDFD5C0), BorderThickness = new Thickness(1),
            Cursor = Cursors.Hand, VerticalAlignment = VerticalAlignment.Center,
            Child = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M 1.5,1.5 L 9.5,9.5 M 9.5,1.5 L 1.5,9.5"),
                Width = 11, Height = 11, Stroke = CreamUi.TextMuted, StrokeThickness = 1.5,
                StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round,
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
            }
        };
        CreamUi.MakeCaptionInteractive(closeBtn);
        closeBtn.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        closeBtn.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; DialogResult = false; Close(); };
        DockPanel.SetDock(closeBtn, Dock.Right);
        barRow.Children.Add(closeBtn);
        bar.Child = barRow;
        DockPanel.SetDock(bar, Dock.Top);
        root.Children.Add(bar);

        Image img = new Image { Source = bi, Stretch = Stretch.Uniform, Cursor = Cursors.Cross, Margin = new Thickness(12) };
        img.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
        {
            Point p = e.GetPosition(img);
            if (img.ActualWidth > 1 && img.ActualHeight > 1)
            {
                int px = Math.Max(0, Math.Min(bmp.Width - 1, (int)Math.Floor(p.X / img.ActualWidth * bmp.Width)));
                int py = Math.Max(0, Math.Min(bmp.Height - 1, (int)Math.Floor(p.Y / img.ActualHeight * bmp.Height)));
                Drawing.Color c = bmp.GetPixel(px, py);
                PickedHex = string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B);
                DialogResult = true;
                Close();
            }
        };
        root.Children.Add(img);
        frame.Child = root;
        Content = frame;

        Closed += delegate { bmp.Dispose(); };
        PreviewKeyDown += delegate(object s, KeyEventArgs e) { if (e.Key == Key.Escape) { DialogResult = false; Close(); } };
    }
}
