using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.Win32;

// Workshop 2.0 launcher hub & saved .catskin2 skin library inside SettingsWindow.
// Full interactive creation happens in the independent 880x620 Cream WorkshopWindow.
internal sealed partial class SettingsWindow
{
    private sealed class WorkshopV2CardRef
    {
        public Border Root;
        public Ellipse ActiveDot;
        public string SkinId;
    }

    private List<CatSkinV2Data> savedSkinsV2 = new List<CatSkinV2Data>();
    private readonly List<WorkshopV2CardRef> workshopV2Cards = new List<WorkshopV2CardRef>();
    private UniformGrid workshopLibraryGrid;
    private Border workshopEmptyBanner;
    private TextBlock workshopHubCountText;
    private TextBlock workshopHubStatusText;

    private UIElement BuildWorkshopTab()
    {
        StackPanel root = new StackPanel();

        // 1. Hero launcher banner card for independent Workshop 2.0 popup window
        StackPanel heroStack = new StackPanel();
        DockPanel heroTop = new DockPanel { LastChildFill = true };

        Border openStudioBtn = new Border
        {
            CornerRadius = new CornerRadius(11),
            Padding = new Thickness(14, 9, 14, 9),
            Background = Gradient(0xFFCD57, 0xEC9813, 0, 0, 0, 1),
            BorderBrush = BrushOf(0xD8870D),
            BorderThickness = new Thickness(1),
            Cursor = Cursors.Hand,
            VerticalAlignment = VerticalAlignment.Center,
            Child = new TextBlock
            {
                Text = "打开皮肤工坊 2.0 独立大窗",
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Foreground = BrushOf(0x4C2D05)
            }
        };
        openStudioBtn.MouseEnter += delegate { openStudioBtn.Background = Gradient(0xFFD673, 0xF3A624, 0, 0, 0, 1); };
        openStudioBtn.MouseLeave += delegate { openStudioBtn.Background = Gradient(0xFFCD57, 0xEC9813, 0, 0, 0, 1); };
        openStudioBtn.MouseLeftButtonUp += delegate
        {
            if (cb.OpenWorkshopV2 != null) cb.OpenWorkshopV2(null);
        };
        DockPanel.SetDock(openStudioBtn, Dock.Right);
        heroTop.Children.Add(openStudioBtn);

        StackPanel heroTitles = new StackPanel { Margin = new Thickness(0, 0, 12, 0), VerticalAlignment = VerticalAlignment.Center };
        heroTitles.Children.Add(new TextBlock
        {
            Text = "皮肤工坊 2.0 · 独立创作大窗",
            FontSize = 14,
            FontWeight = FontWeights.Bold,
            Foreground = TextPrimary
        });
        heroTitles.Children.Add(new TextBlock
        {
            Text = "支持 8 只官方猫换色、6 套一键预设、从零捏猫解耦五官、7 种瞳孔、12 项细调滑块与 3 槽位独立配饰。",
            FontSize = 11,
            Foreground = TextSecondary,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 3, 0, 0)
        });
        heroTop.Children.Add(heroTitles);
        heroStack.Children.Add(heroTop);

        // Quick file tools row + clean status line below (no horizontal squeeze / border clipping)
        heroStack.Children.Add(new Border { Height = 1, Background = DividerBrush, Margin = new Thickness(0, 10, 0, 8) });
        WrapPanel toolBtns = new WrapPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        toolBtns.Children.Add(MakeHubToolButton("导入 .catskin2 / .catpack", ImportV2FromHub));
        toolBtns.Children.Add(MakeHubToolButton("打包备份全部 (.catpack)", ExportAllPackFromHub));
        heroStack.Children.Add(toolBtns);

        workshopHubStatusText = new TextBlock
        {
            Text = "旧版 .catskin 文件已保留在本地目录，不会自动删除",
            FontSize = 10.5,
            Foreground = TextSecondary,
            TextTrimming = TextTrimming.CharacterEllipsis,
            Margin = new Thickness(1, 6, 0, 0)
        };
        heroStack.Children.Add(workshopHubStatusText);

        Border heroCard = MakeSectionCard(heroStack, new Thickness(12, 11, 12, 10));
        heroCard.Background = BrushOf(0xFFFBF0);
        heroCard.BorderBrush = BrushOf(0xE8D3A4);
        root.Children.Add(heroCard);

        // 2. Saved .catskin2 local skin library
        StackPanel libSec = new StackPanel();
        DockPanel libHead = new DockPanel { LastChildFill = false, Margin = new Thickness(0, 0, 0, 8) };
        TextBlock libTitle = new TextBlock
        {
            Text = "我的 2.0 皮肤库",
            FontSize = 12.5,
            FontWeight = FontWeights.Bold,
            Foreground = TextPrimary,
            VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(libTitle, Dock.Left);
        libHead.Children.Add(libTitle);

        workshopHubCountText = new TextBlock
        {
            Text = "共 0 套",
            FontSize = 11,
            Foreground = TextSecondary,
            VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(workshopHubCountText, Dock.Right);
        libHead.Children.Add(workshopHubCountText);
        libSec.Children.Add(libHead);

        workshopEmptyBanner = new Border
        {
            Background = BrushOf(0xFAF5E9),
            BorderBrush = BrushOf(0xE8DFCE),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(14, 24, 14, 24),
            Visibility = Visibility.Collapsed,
            Child = new TextBlock
            {
                Text = "还没有保存过 2.0 皮肤哦~\n点击上方「打开皮肤工坊 2.0 独立大窗」，挑一只官方猫换色或从零捏一只专属小猫吧！",
                FontSize = 11.5,
                Foreground = TextSecondary,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 19
            }
        };
        libSec.Children.Add(workshopEmptyBanner);

        workshopLibraryGrid = new UniformGrid { Columns = 3, Margin = new Thickness(-3, 0, -3, 0) };
        libSec.Children.Add(workshopLibraryGrid);

        Border libCard = MakeSectionCard(libSec, new Thickness(11, 10, 11, 10));
        libCard.Margin = new Thickness(0);
        root.Children.Add(libCard);

        return root;
    }

    private Border MakeHubToolButton(string text, Action onClick)
    {
        Border b = new Border
        {
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(11, 5.5, 11, 5.5),
            Margin = new Thickness(1, 2, 8, 2),
            Background = BrushOf(0xFFFDF8),
            BorderBrush = BrushOf(0xDDD0B7),
            BorderThickness = new Thickness(1),
            SnapsToDevicePixels = true,
            Cursor = Cursors.Hand,
            Child = new TextBlock
            {
                Text = text,
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Foreground = BrushOf(0x5A4734)
            }
        };
        b.MouseEnter += delegate { b.Background = BrushOf(0xFFF3D4); };
        b.MouseLeave += delegate { b.Background = BrushOf(0xFFFDF8); };
        b.MouseLeftButtonUp += delegate { if (onClick != null) onClick(); };
        return b;
    }

    public void RefreshSavedSkinLists()
    {
        savedSkinsV2 = SkinV2Store.LoadAll();
        string activeId = cb.GetCustomSkinId != null ? (cb.GetCustomSkinId() ?? "") : "";

        // 1. Rebuild Appearance tab compact quick strip
        if (appearanceCustomStrip != null)
        {
            appearanceCustomStrip.Children.Clear();
            appearanceCustomCards.Clear();
            if (savedSkinsV2.Count == 0)
            {
                appearanceCustomStrip.Children.Add(new TextBlock
                {
                    Text = "暂无 2.0 自定义皮肤，点击右上角「打开工坊 2.0」开始定制",
                    FontSize = 11,
                    Foreground = TextSecondary,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(2, 0, 0, 0)
                });
            }
            else
            {
                for (int i = 0; i < savedSkinsV2.Count; ++i)
                {
                    CatSkinV2Data sk = savedSkinsV2[i];
                    Border chip = BuildAppearanceCustomV2Chip(sk, string.Equals(sk.Id, activeId, StringComparison.OrdinalIgnoreCase));
                    appearanceCustomStrip.Children.Add(chip);
                }
            }
        }

        // 2. Rebuild Workshop Hub 3-column library grid
        if (workshopHubCountText != null)
            workshopHubCountText.Text = "共 " + savedSkinsV2.Count + " 套 · 点击即用";

        if (workshopLibraryGrid != null)
        {
            workshopLibraryGrid.Children.Clear();
            workshopV2Cards.Clear();
            bool isEmpty = savedSkinsV2.Count == 0;
            if (workshopEmptyBanner != null)
                workshopEmptyBanner.Visibility = isEmpty ? Visibility.Visible : Visibility.Collapsed;
            workshopLibraryGrid.Visibility = isEmpty ? Visibility.Collapsed : Visibility.Visible;
            if (!isEmpty)
            {
                for (int i = 0; i < savedSkinsV2.Count; ++i)
                {
                    CatSkinV2Data sk = savedSkinsV2[i];
                    workshopLibraryGrid.Children.Add(BuildHubSkinCard(sk, string.Equals(sk.Id, activeId, StringComparison.OrdinalIgnoreCase)));
                }
            }
        }
    }

    private Border BuildAppearanceCustomV2Chip(CatSkinV2Data skin, bool active)
    {
        StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        sp.Children.Add(RenderCustomV2Thumb(skin, 26, 26));
        sp.Children.Add(new TextBlock
        {
            Text = string.IsNullOrEmpty(skin.Name) ? "未命名小猫" : skin.Name,
            FontSize = 11,
            FontWeight = FontWeights.SemiBold,
            Foreground = TextPrimary,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(5, 0, 2, 0),
            MaxWidth = 84,
            TextTrimming = TextTrimming.CharacterEllipsis
        });
        Ellipse dot = new Ellipse
        {
            Width = 6,
            Height = 6,
            Fill = HoneyDot,
            Margin = new Thickness(4, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center,
            Visibility = active ? Visibility.Visible : Visibility.Collapsed
        };
        sp.Children.Add(dot);

        Border root = new Border
        {
            Background = active ? ActiveItemBg : ItemBg,
            BorderBrush = active ? ActiveBorder : ItemBorder,
            BorderThickness = new Thickness(1.4),
            CornerRadius = new CornerRadius(9),
            Padding = new Thickness(6, 3, 8, 3),
            Margin = new Thickness(1, 2, 6, 2),
            SnapsToDevicePixels = true,
            Cursor = Cursors.Hand,
            Child = sp
        };
        CatSkinV2Data captured = skin;
        root.MouseLeftButtonUp += delegate
        {
            if (cb.ApplyCustomSkinV2 != null) cb.ApplyCustomSkinV2(captured.Clone());
        };
        appearanceCustomCards.Add(new SelectableCard { Root = root, Dot = dot, Value = skin.Id });
        return root;
    }

    private Border BuildHubSkinCard(CatSkinV2Data skin, bool active)
    {
        Grid grid = new Grid();
        StackPanel body = new StackPanel { HorizontalAlignment = HorizontalAlignment.Stretch };

        Border thumbBox = new Border
        {
            Width = 70,
            Height = 56,
            CornerRadius = new CornerRadius(9),
            Background = Gradient(0xFFFDF8, 0xF5ECDA, 0, 0, 0, 1),
            BorderBrush = BrushOf(0xEAE0CC),
            BorderThickness = new Thickness(1),
            HorizontalAlignment = HorizontalAlignment.Center,
            SnapsToDevicePixels = true,
            Child = RenderCustomV2Thumb(skin, 58, 50)
        };
        body.Children.Add(thumbBox);

        body.Children.Add(new TextBlock
        {
            Text = string.IsNullOrEmpty(skin.Name) ? "未命名小猫" : skin.Name,
            FontSize = 11.2,
            FontWeight = FontWeights.Bold,
            Foreground = TextPrimary,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(2, 5, 2, 1),
            TextTrimming = TextTrimming.CharacterEllipsis
        });

        string modeLabel = skin.Mode == SkinV2Mode.Recolor ? "官方换色" : "自由捏猫";
        body.Children.Add(new TextBlock
        {
            Text = modeLabel,
            FontSize = 9.5,
            Foreground = TextSecondary,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 0, 0, 6)
        });

        UniformGrid btns = new UniformGrid { Columns = 3, Margin = new Thickness(1, 0, 1, 0) };
        CatSkinV2Data captured = skin;
        btns.Children.Add(MakeTinyCardBtn("编辑", false, delegate
        {
            if (cb.OpenWorkshopV2 != null) cb.OpenWorkshopV2(captured.Clone());
        }));
        btns.Children.Add(MakeTinyCardBtn("导出", false, delegate
        {
            ExportSingleV2FromHub(captured);
        }));
        btns.Children.Add(MakeTinyCardBtn("删除", true, delegate
        {
            DeleteV2FromHub(captured);
        }));
        body.Children.Add(btns);
        grid.Children.Add(body);

        Ellipse activeDot = new Ellipse
        {
            Width = 7,
            Height = 7,
            Fill = HoneyDot,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Top,
            Visibility = active ? Visibility.Visible : Visibility.Collapsed
        };
        grid.Children.Add(activeDot);

        Border card = new Border
        {
            Background = active ? ActiveItemBg : ItemBg,
            BorderBrush = active ? ActiveBorder : ItemBorder,
            BorderThickness = new Thickness(1.4),
            CornerRadius = new CornerRadius(11),
            Padding = new Thickness(7, 8, 7, 7),
            Margin = new Thickness(3.5),
            SnapsToDevicePixels = true,
            Cursor = Cursors.Hand,
            Child = grid
        };
        card.MouseLeftButtonUp += delegate
        {
            if (cb.ApplyCustomSkinV2 != null) cb.ApplyCustomSkinV2(captured.Clone());
        };
        workshopV2Cards.Add(new WorkshopV2CardRef { Root = card, ActiveDot = activeDot, SkinId = skin.Id });
        return card;
    }

    private Border MakeTinyCardBtn(string label, bool danger, Action onClick)
    {
        Border b = new Border
        {
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(2, 3, 2, 3),
            Margin = new Thickness(2, 1, 2, 1),
            Background = danger ? BrushOf(0xFDF1EC) : BrushOf(0xFFFDF8),
            BorderBrush = danger ? BrushOf(0xEFCAC0) : BrushOf(0xDFD5C1),
            BorderThickness = new Thickness(1),
            SnapsToDevicePixels = true,
            Cursor = Cursors.Hand,
            Child = new TextBlock
            {
                Text = label,
                FontSize = 10,
                FontWeight = FontWeights.SemiBold,
                Foreground = danger ? BrushOf(0xA64231) : BrushOf(0x5E4A36),
                HorizontalAlignment = HorizontalAlignment.Center
            }
        };
        b.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (onClick != null) onClick();
        };
        return b;
    }

    private void RefreshWorkshopActiveMarkers()
    {
        string activeId = cb.GetCustomSkinId != null ? (cb.GetCustomSkinId() ?? "") : "";
        for (int i = 0; i < workshopV2Cards.Count; ++i)
        {
            bool on = !string.IsNullOrEmpty(activeId) && string.Equals(workshopV2Cards[i].SkinId, activeId, StringComparison.OrdinalIgnoreCase);
            workshopV2Cards[i].Root.Background = on ? ActiveItemBg : ItemBg;
            workshopV2Cards[i].Root.BorderBrush = on ? ActiveBorder : ItemBorder;
            if (workshopV2Cards[i].ActiveDot != null)
                workshopV2Cards[i].ActiveDot.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    private void ExportSingleV2FromHub(CatSkinV2Data skin)
    {
        if (skin == null) return;
        string cleanName = string.IsNullOrWhiteSpace(skin.Name) ? "cat-skin" : skin.Name.Trim();
        char[] bad = System.IO.Path.GetInvalidFileNameChars();
        for (int i = 0; i < bad.Length; ++i) cleanName = cleanName.Replace(bad[i], '_');
        SaveFileDialog dlg = new SaveFileDialog
        {
            Title = "导出 2.0 皮肤文件",
            Filter = "皮肤工坊 2.0 文件 (*.catskin2)|*.catskin2",
            DefaultExt = ".catskin2",
            FileName = cleanName + ".catskin2"
        };
        if (dlg.ShowDialog(this) == true)
        {
            try
            {
                SkinV2Store.SaveToFile(skin, dlg.FileName);
                SetHubStatus("已导出「" + skin.Name + "」");
            }
            catch
            {
                SetHubStatus("导出失败，请检查写入权限");
            }
        }
    }

    private void ExportAllPackFromHub()
    {
        if (savedSkinsV2 == null || savedSkinsV2.Count == 0)
        {
            SetHubStatus("当前没有可打包的 2.0 皮肤");
            return;
        }
        SaveFileDialog dlg = new SaveFileDialog
        {
            Title = "打包备份全部 2.0 皮肤",
            Filter = "小猫皮肤合集包 (*.catpack)|*.catpack",
            DefaultExt = ".catpack",
            FileName = "catnesday-skins-" + DateTime.Now.ToString("yyyyMMdd") + ".catpack"
        };
        if (dlg.ShowDialog(this) == true)
        {
            try
            {
                int n = SkinV2Store.ExportPack(dlg.FileName, savedSkinsV2);
                SetHubStatus("已成功打包备份 " + n + " 套皮肤 (.catpack)");
            }
            catch
            {
                SetHubStatus("打包备份失败，请重试");
            }
        }
    }

    private void ImportV2FromHub()
    {
        OpenFileDialog dlg = new OpenFileDialog
        {
            Title = "导入 2.0 皮肤或备份合集包",
            Filter = "皮肤工坊 2.0 (*.catskin2;*.catpack)|*.catskin2;*.catpack|单个皮肤 (*.catskin2)|*.catskin2|备份合集包 (*.catpack)|*.catpack"
        };
        if (dlg.ShowDialog(this) != true) return;

        string path = dlg.FileName;
        if (path.EndsWith(".catpack", StringComparison.OrdinalIgnoreCase))
        {
            int skippedTooNew;
            string err;
            List<CatSkinV2Data> list = SkinV2Store.InspectPack(path, out skippedTooNew, out err);
            if (!string.IsNullOrEmpty(err))
            {
                SetHubStatus(err);
                return;
            }
            if (list.Count == 0)
            {
                SetHubStatus(skippedTooNew > 0 ? "包内皮肤需要更新版本的程序才能打开" : "未在合集包中找到有效 .catskin2 皮肤");
                return;
            }
            int importedCount = 0;
            for (int i = 0; i < list.Count; ++i)
            {
                CatSkinV2Data item = ResolveConflictForImport(list[i]);
                if (item != null && SkinV2Store.Save(item)) importedCount++;
            }
            RefreshSavedSkinLists();
            SyncFromState();
            string note = "已导入 " + importedCount + " 套皮肤";
            if (skippedTooNew > 0) note += "（跳过 " + skippedTooNew + " 套新版格式）";
            SetHubStatus(note);
        }
        else
        {
            bool tooNew;
            string err;
            CatSkinV2Data loaded = SkinV2Store.LoadFile(path, out tooNew, out err);
            if (loaded == null)
            {
                SetHubStatus(tooNew ? "该皮肤由更新版本创建，请升级应用后再导入" : (err ?? "无效的 .catskin2 皮肤文件"));
                return;
            }
            CatSkinV2Data resolved = ResolveConflictForImport(loaded);
            if (resolved == null) return;
            if (SkinV2Store.Save(resolved))
            {
                if (cb.ApplyCustomSkinV2 != null) cb.ApplyCustomSkinV2(resolved.Clone());
                SetHubStatus("已导入并应用「" + resolved.Name + "」");
            }
        }
    }

    private CatSkinV2Data ResolveConflictForImport(CatSkinV2Data incoming)
    {
        if (incoming == null) return null;
        if (!SkinV2Store.HasConflict(incoming)) return incoming;
        MessageBoxResult r = MessageBox.Show(
            "本地已存在同 ID 皮肤「" + incoming.Name + "」。\n\n点击「是」覆盖原皮肤；点击「否」保留两者（存为新副本）；点击「取消」跳过导入。",
            "导入皮肤冲突处理", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
        if (r == MessageBoxResult.Cancel) return null;
        if (r == MessageBoxResult.No)
        {
            CatSkinV2Data copy = incoming.Clone();
            copy.Id = CatSkinV2Data.NewId();
            copy.Name = (copy.Name ?? "小猫") + " (导入)";
            return copy;
        }
        return incoming;
    }

    private void DeleteV2FromHub(CatSkinV2Data skin)
    {
        if (skin == null) return;
        if (MessageBox.Show("确定删除皮肤「" + skin.Name + "」吗？删除后无法恢复。",
            "删除皮肤", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        string activeId = cb.GetCustomSkinId != null ? (cb.GetCustomSkinId() ?? "") : "";
        SkinV2Store.Delete(skin.Id);
        if (string.Equals(activeId, skin.Id, StringComparison.OrdinalIgnoreCase))
        {
            if (cb.ApplyCustomSkinV2 != null) cb.ApplyCustomSkinV2(null);
        }
        RefreshSavedSkinLists();
        SyncFromState();
        SetHubStatus("已删除皮肤「" + skin.Name + "」");
    }

    private void SetHubStatus(string text)
    {
        if (workshopHubStatusText != null) workshopHubStatusText.Text = text;
    }
}
