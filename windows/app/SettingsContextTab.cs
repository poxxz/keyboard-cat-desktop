using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

// Partial SettingsWindow implementation for the 5th sidebar tab: "场景互动" (Real-time PC context,
// mealtime reminder, continuous-usage hydration/stretch break reminder, live status & one-click previews).
internal sealed partial class SettingsWindow
{
    private CreamToggle contextMasterToggle, musicToggle, videoToggle, appInteractToggle, mealToggle;
    private readonly List<SegmentButton> breakSegs = new List<SegmentButton>();
    private TextBlock lunchTimeLabel, dinnerTimeLabel, liveContextStatusText;
    private TextBox customMealTextBox;
    private string lunchTimeVal = "11:45";
    private string dinnerTimeVal = "17:45";

    private UIElement BuildContextTab()
    {
        StackPanel stack = new StackPanel();

        // 1. Master toggle card
        contextMasterToggle = new CreamToggle(delegate(bool on) { if (cb.SetContextInteraction != null) cb.SetContextInteraction(on); });
        stack.Children.Add(MakeSectionCard(MakeToggleRow(
            "桌面实时场景互动",
            "本地实时感知听歌、看视频、AI/办公/游戏应用与健康提醒（纯本地内存检测，不上传任何隐私）",
            contextMasterToggle)));

        // 2. Sub-toggles card (Music / Video / Apps)
        StackPanel subToggles = new StackPanel();
        musicToggle = new CreamToggle(delegate(bool on) { if (cb.SetMusicInteraction != null) cb.SetMusicInteraction(on); });
        subToggles.Children.Add(MakeToggleRow(
            "听音乐联动（自动识别耳机 / 外放）",
            "耳机输出戴上奶油耳机随节奏摇摆，外放音箱改为桌边复古小音箱微震飘音符",
            musicToggle));
        subToggles.Children.Add(new Border { Height = 1, Background = DividerBrush, Margin = new Thickness(0, 8, 0, 8) });

        videoToggle = new CreamToggle(delegate(bool on) { if (cb.SetVideoInteraction != null) cb.SetVideoInteraction(on); });
        subToggles.Children.Add(MakeToggleRow(
            "看视频吃爆米花（耳机输出同步戴耳机）",
            "检测视频播放且手离开键鼠 2 秒后捧出爆米花桶，重新打字立刻收起",
            videoToggle));
        subToggles.Children.Add(new Border { Height = 1, Background = DividerBrush, Margin = new Thickness(0, 8, 0, 8) });

        appInteractToggle = new CreamToggle(delegate(bool on) { if (cb.SetAppInteraction != null) cb.SetAppInteraction(on); });
        subToggles.Children.Add(MakeToggleRow(
            "AI、设计工程与全屏游戏联动",
            "支持 Claude/WorkBuddy/AI 工具、PS/Figma/剪映（画家贝雷帽）、CAD/3D/EDA（安全帽+25分钟防崩保存提醒）、会议与游戏",
            appInteractToggle));
        stack.Children.Add(MakeSectionCard(subToggles));

        // 3. Mealtime reminder card
        StackPanel mealSec = new StackPanel();
        mealToggle = new CreamToggle(delegate(bool on) { if (cb.SetMealReminder != null) cb.SetMealReminder(on); });
        mealSec.Children.Add(MakeToggleRow(
            "临近饭点提醒吃饭",
            "到点举小鱼干饭碗并弹出无焦点奶油气泡，20 秒无点击自动自然淡出",
            mealToggle));

        Grid timeGrid = new Grid { Margin = new Thickness(0, 9, 0, 0) };
        timeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        timeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
        timeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        Border lunchBox = MakeTimeStepper("午饭提醒", out lunchTimeLabel,
            delegate { StepMealTime(true, -15); },
            delegate { StepMealTime(true, 15); });
        Grid.SetColumn(lunchBox, 0);
        timeGrid.Children.Add(lunchBox);

        Border dinnerBox = MakeTimeStepper("晚饭提醒", out dinnerTimeLabel,
            delegate { StepMealTime(false, -15); },
            delegate { StepMealTime(false, 15); });
        Grid.SetColumn(dinnerBox, 2);
        timeGrid.Children.Add(dinnerBox);
        mealSec.Children.Add(timeGrid);

        // Custom meal message input
        DockPanel customRow = new DockPanel { LastChildFill = true, Margin = new Thickness(0, 8, 0, 0) };
        TextBlock customLbl = new TextBlock
        {
            Text = "专属文案",
            FontSize = 11.5,
            FontWeight = FontWeights.SemiBold,
            Foreground = TextSecondary,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 8, 0)
        };
        DockPanel.SetDock(customLbl, Dock.Left);
        customRow.Children.Add(customLbl);

        customMealTextBox = new TextBox
        {
            FontSize = 11.5,
            FontFamily = UiFont,
            Foreground = TextPrimary,
            Background = ItemBg,
            BorderBrush = ItemBorder,
            BorderThickness = new Thickness(1),
            Padding = new Thickness(7, 4, 7, 4),
            MaxLength = 48,
            ToolTip = "留空则默认提醒「到饭点啦，记得吃饭喵~」等暖心文案"
        };
        customMealTextBox.TextChanged += delegate
        {
            if (syncing) return;
            if (cb.SetCustomMealText != null) cb.SetCustomMealText(customMealTextBox.Text ?? "");
        };
        customRow.Children.Add(customMealTextBox);
        mealSec.Children.Add(customRow);

        mealSec.Children.Add(new TextBlock
        {
            Text = "提示：专属文案留空时默认提醒「到饭点啦，记得吃饭喵~」",
            FontSize = 10.5,
            Foreground = TextSecondary,
            Margin = new Thickness(0, 3, 0, 0)
        });
        stack.Children.Add(MakeSectionCard(mealSec));

        // 4. Continuous usage hydration / stretch break reminder
        StackPanel breakSec = new StackPanel();
        breakSec.Children.Add(MakeSectionHeader("久坐喝水 / 放松休息提醒", "连续使用电脑达设定时长时轮换举水杯喝水或伸懒腰；离开 5 分钟自动清零"));
        breakSec.Children.Add(MakeSegmentBar(
            breakSegs,
            new[] { "30 分钟", "45 分钟", "60 分钟", "90 分钟", "关闭" },
            new object[] { 30, 45, 60, 90, 0 },
            delegate(object v)
            {
                int mins = (int)v;
                if (cb.SetBreakReminderMinutes != null) cb.SetBreakReminderMinutes(mins);
                UpdateSegmentGroup(breakSegs, mins);
            }));
        stack.Children.Add(MakeSectionCard(breakSec));

        // 5. Live status & one-click previews
        StackPanel prevSec = new StackPanel();
        liveContextStatusText = new TextBlock
        {
            Text = "当前识别：待机陪伴",
            FontSize = 11.5,
            FontWeight = FontWeights.SemiBold,
            Foreground = TextAmber,
            Margin = new Thickness(0, 0, 0, 7),
            TextTrimming = TextTrimming.CharacterEllipsis
        };
        prevSec.Children.Add(liveContextStatusText);

        UniformGrid prevGrid = new UniformGrid { Columns = 5, Margin = new Thickness(-2, 0, -2, 0) };
        var previews = new[]
        {
            new { Label = "试看饭点", Kind = ContextPreviewKind.Meal },
            new { Label = "试看喝水", Kind = ContextPreviewKind.Hydrate },
            new { Label = "耳机听歌", Kind = ContextPreviewKind.Headphones },
            new { Label = "外放音箱", Kind = ContextPreviewKind.Speaker },
            new { Label = "爆米花", Kind = ContextPreviewKind.Popcorn },
            new { Label = "AI 联动", Kind = ContextPreviewKind.Ai },
            new { Label = "画图设计", Kind = ContextPreviewKind.Design },
            new { Label = "工程 CAD", Kind = ContextPreviewKind.Cad },
            new { Label = "全屏电竞", Kind = ContextPreviewKind.Gaming },
            new { Label = "随机动作", Kind = ContextPreviewKind.RandomIdle }
        };
        for (int i = 0; i < previews.Length; ++i)
        {
            ContextPreviewKind k = previews[i].Kind;
            prevGrid.Children.Add(MakeMiniPreviewButton(previews[i].Label, delegate
            {
                if (cb.TriggerContextPreview != null) cb.TriggerContextPreview(k);
            }));
        }
        prevSec.Children.Add(prevGrid);

        Border prevCard = MakeSectionCard(prevSec, new Thickness(11, 9, 11, 9));
        prevCard.Background = BrushOf(0xF6F0E3);
        prevCard.Margin = new Thickness(0);
        stack.Children.Add(prevCard);

        return stack;
    }

    private Border MakeTimeStepper(string title, out TextBlock valueLabel, Action onMinus, Action onPlus)
    {
        DockPanel row = new DockPanel { LastChildFill = false };
        TextBlock lbl = new TextBlock
        {
            Text = title,
            FontSize = 11.5,
            FontWeight = FontWeights.SemiBold,
            Foreground = TextSecondary,
            VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(lbl, Dock.Left);
        row.Children.Add(lbl);

        StackPanel controls = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        controls.Children.Add(MakeStepChip("-", onMinus));
        valueLabel = new TextBlock
        {
            Text = "11:45",
            FontSize = 12.5,
            FontWeight = FontWeights.Bold,
            Foreground = TextPrimary,
            Width = 46,
            TextAlignment = TextAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        controls.Children.Add(valueLabel);
        controls.Children.Add(MakeStepChip("+", onPlus));
        DockPanel.SetDock(controls, Dock.Right);
        row.Children.Add(controls);

        return new Border
        {
            Background = ItemBg,
            BorderBrush = ItemBorder,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(9),
            Padding = new Thickness(9, 5, 7, 5),
            Child = row
        };
    }

    private Border MakeStepChip(string glyph, Action onClick)
    {
        Border b = new Border
        {
            Width = 22,
            Height = 22,
            CornerRadius = new CornerRadius(6),
            Background = CardBg,
            BorderBrush = BrushOf(0xDFD5C2),
            BorderThickness = new Thickness(1),
            Cursor = Cursors.Hand,
            Child = new TextBlock
            {
                Text = glyph,
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Foreground = TextPrimary,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };
        b.MouseEnter += delegate { b.Background = BrushOf(0xFFF3D4); };
        b.MouseLeave += delegate { b.Background = CardBg; };
        b.MouseLeftButtonUp += delegate { onClick(); };
        return b;
    }

    private Border MakeMiniPreviewButton(string text, Action onClick)
    {
        Border b = new Border
        {
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(4, 5.5, 4, 5.5),
            Margin = new Thickness(2.5),
            Background = CardBg,
            BorderBrush = BrushOf(0xE2D8C3),
            BorderThickness = new Thickness(1),
            Cursor = Cursors.Hand,
            Child = new TextBlock
            {
                Text = text,
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Foreground = BrushOf(0x554434),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };
        b.MouseEnter += delegate { b.Background = BrushOf(0xFFF3D4); b.BorderBrush = ActiveBorder; };
        b.MouseLeave += delegate { b.Background = CardBg; b.BorderBrush = BrushOf(0xE2D8C3); };
        b.MouseLeftButtonUp += delegate { onClick(); };
        return b;
    }

    private void StepMealTime(bool isLunch, int deltaMinutes)
    {
        string raw = isLunch ? lunchTimeVal : dinnerTimeVal;
        int h, m;
        if (!Preferences.TryParseHourMinute(raw, out h, out m))
        {
            h = isLunch ? 11 : 17;
            m = 45;
        }
        int total = h * 60 + m + deltaMinutes;
        int minTotal = isLunch ? 9 * 60 : 15 * 60;
        int maxTotal = isLunch ? 14 * 60 + 45 : 22 * 60 + 45;
        if (total < minTotal) total = maxTotal;
        if (total > maxTotal) total = minTotal;
        string formatted = string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}", total / 60, total % 60);
        if (isLunch)
        {
            lunchTimeVal = formatted;
            if (lunchTimeLabel != null) lunchTimeLabel.Text = formatted;
            if (cb.SetLunchTime != null) cb.SetLunchTime(formatted);
        }
        else
        {
            dinnerTimeVal = formatted;
            if (dinnerTimeLabel != null) dinnerTimeLabel.Text = formatted;
            if (cb.SetDinnerTime != null) cb.SetDinnerTime(formatted);
        }
    }

    public void UpdateLiveContextStatus(string statusLine)
    {
        if (liveContextStatusText != null && !string.IsNullOrEmpty(statusLine))
            liveContextStatusText.Text = statusLine;
    }

    private void SyncContextTabFromState()
    {
        if (cb.GetContextInteraction != null && contextMasterToggle != null)
            contextMasterToggle.SetValue(cb.GetContextInteraction());
        if (cb.GetMusicInteraction != null && musicToggle != null)
            musicToggle.SetValue(cb.GetMusicInteraction());
        if (cb.GetVideoInteraction != null && videoToggle != null)
            videoToggle.SetValue(cb.GetVideoInteraction());
        if (cb.GetAppInteraction != null && appInteractToggle != null)
            appInteractToggle.SetValue(cb.GetAppInteraction());
        if (cb.GetMealReminder != null && mealToggle != null)
            mealToggle.SetValue(cb.GetMealReminder());
        if (cb.GetLunchTime != null)
        {
            lunchTimeVal = Preferences.NormalizeTime(cb.GetLunchTime(), "11:45");
            if (lunchTimeLabel != null) lunchTimeLabel.Text = lunchTimeVal;
        }
        if (cb.GetDinnerTime != null)
        {
            dinnerTimeVal = Preferences.NormalizeTime(cb.GetDinnerTime(), "17:45");
            if (dinnerTimeLabel != null) dinnerTimeLabel.Text = dinnerTimeVal;
        }
        if (cb.GetCustomMealText != null && customMealTextBox != null)
        {
            string val = cb.GetCustomMealText() ?? "";
            if (customMealTextBox.Text != val) customMealTextBox.Text = val;
        }
        if (cb.GetBreakReminderMinutes != null)
            UpdateSegmentGroup(breakSegs, cb.GetBreakReminderMinutes());
        if (cb.GetLiveContextStatus != null && liveContextStatusText != null)
            liveContextStatusText.Text = cb.GetLiveContextStatus() ?? "当前识别：待机陪伴";
    }
}
