using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

// Partial SettingsWindow implementation for the "场景互动" tab:
// Real-time PC context, minute-level manual meal/break reminders with Save buttons,
// live status & one-click previews.
internal sealed partial class SettingsWindow
{
    private CreamToggle contextMasterToggle, musicToggle, videoToggle, appInteractToggle, mealToggle;
    private readonly List<SegmentButton> breakSegs = new List<SegmentButton>();
    private TextBox lunchTimeBox, dinnerTimeBox, customMealTextBox, breakCustomBox;
    private TextBlock mealSaveStatus, breakSaveStatus, liveContextStatusText;
    private DispatcherTimer mealStatusTimer, breakStatusTimer;
    private string lunchTimeVal = "11:45";
    private string dinnerTimeVal = "17:45";

    private UIElement BuildContextTab()
    {
        StackPanel stack = new StackPanel();

        // 1. Master toggle card
        contextMasterToggle = new CreamToggle(delegate(bool on) { if (cb.SetContextInteraction != null) cb.SetContextInteraction(on); });
        stack.Children.Add(MakeSectionCard(MakeToggleRow(
            "桌面实时场景互动",
            "本地实时感知听歌、看视频、AI/设计/CAD/游戏与健康提醒（纯本地运行，不上传任何隐私）",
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
            "看视频吃爆米花（同步联动耳机 / 外放音箱）",
            "手离开键鼠 2 秒后捧出爆米花桶；耳机播放同步戴耳机，外放播放同步摆出复古音箱",
            videoToggle));
        subToggles.Children.Add(new Border { Height = 1, Background = DividerBrush, Margin = new Thickness(0, 8, 0, 8) });

        appInteractToggle = new CreamToggle(delegate(bool on) { if (cb.SetAppInteraction != null) cb.SetAppInteraction(on); });
        subToggles.Children.Add(MakeToggleRow(
            "AI、设计工程与全屏游戏联动",
            "Claude/Antigravity/Cursor/Gemini/DeepSeek 等各自专属角标与提示语、PS/CAD 联动与游戏",
            appInteractToggle));
        stack.Children.Add(MakeSectionCard(subToggles));

        // 3. Mealtime reminder card (minute-level stepper + direct manual HH:mm input + Save button)
        StackPanel mealSec = new StackPanel();
        mealToggle = new CreamToggle(delegate(bool on) { if (cb.SetMealReminder != null) cb.SetMealReminder(on); });
        mealSec.Children.Add(MakeToggleRow(
            "临近饭点提醒吃饭",
            "支持分钟级微调与手动输入（如 11:48），到点举小鱼干饭碗提醒，20 秒未点自动淡出",
            mealToggle));

        Grid timeGrid = new Grid { Margin = new Thickness(0, 9, 0, 0) };
        timeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        timeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
        timeGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        Border lunchBox = MakeTimeInputBox("午饭提醒", out lunchTimeBox,
            delegate { StepMealTime(true, -1); },
            delegate { StepMealTime(true, 1); },
            SaveMealSettings);
        Grid.SetColumn(lunchBox, 0);
        timeGrid.Children.Add(lunchBox);

        Border dinnerBox = MakeTimeInputBox("晚饭提醒", out dinnerTimeBox,
            delegate { StepMealTime(false, -1); },
            delegate { StepMealTime(false, 1); },
            SaveMealSettings);
        Grid.SetColumn(dinnerBox, 2);
        timeGrid.Children.Add(dinnerBox);
        mealSec.Children.Add(timeGrid);

        // Custom meal message input + Save button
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

        Border mealSaveBtn = MakeSaveChip("保存", SaveMealSettings);
        mealSaveBtn.Margin = new Thickness(8, 0, 0, 0);
        DockPanel.SetDock(mealSaveBtn, Dock.Right);
        customRow.Children.Add(mealSaveBtn);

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
            VerticalContentAlignment = VerticalAlignment.Center,
            ToolTip = "留空则默认提醒「到饭点啦，记得吃饭喵~」等暖心文案"
        };
        customMealTextBox.KeyDown += delegate(object s, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) { SaveMealSettings(); e.Handled = true; }
        };
        customRow.Children.Add(customMealTextBox);
        mealSec.Children.Add(customRow);

        DockPanel mealFoot = new DockPanel { LastChildFill = false, Margin = new Thickness(0, 4, 0, 0) };
        TextBlock mealHint = new TextBlock
        {
            Text = "留空默认提醒「到饭点啦，记得吃饭喵~」；修改时间后点「保存」生效",
            FontSize = 10.5,
            Foreground = TextSecondary,
            VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(mealHint, Dock.Left);
        mealFoot.Children.Add(mealHint);

        mealSaveStatus = new TextBlock
        {
            Text = "",
            FontSize = 10.5,
            FontWeight = FontWeights.SemiBold,
            Foreground = BrushOf(0x2F855A),
            VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(mealSaveStatus, Dock.Right);
        mealFoot.Children.Add(mealSaveStatus);
        mealSec.Children.Add(mealFoot);

        stack.Children.Add(MakeSectionCard(mealSec));

        // 4. Continuous usage hydration / stretch break reminder (presets + manual minute input + Save)
        StackPanel breakSec = new StackPanel();
        breakSec.Children.Add(MakeSectionHeader("久坐喝水 / 放松休息提醒", "连续使用电脑达设定时长时轮换举水杯喝水或伸懒腰；离开 5 分钟自动清零"));
        breakSec.Children.Add(MakeSegmentBar(
            breakSegs,
            new[] { "30 分钟", "45 分钟", "60 分钟", "90 分钟", "关闭" },
            new object[] { 30, 45, 60, 90, 0 },
            delegate(object v)
            {
                int mins = (int)v;
                if (breakCustomBox != null) breakCustomBox.Text = mins.ToString(CultureInfo.InvariantCulture);
                if (cb.SetBreakReminderMinutes != null) cb.SetBreakReminderMinutes(mins);
                UpdateSegmentGroup(breakSegs, mins);
                FlashStatus(breakSaveStatus, ref breakStatusTimer, mins == 0 ? "已关闭" : "已保存", false);
            }));

        DockPanel breakCustomRow = new DockPanel { LastChildFill = false, Margin = new Thickness(0, 8, 0, 0) };
        StackPanel breakLeft = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        breakLeft.Children.Add(new TextBlock
        {
            Text = "手动设置",
            FontSize = 11.5,
            FontWeight = FontWeights.SemiBold,
            Foreground = TextSecondary,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 7, 0)
        });
        breakCustomBox = new TextBox
        {
            Text = "45",
            Width = 52,
            FontSize = 12,
            FontWeight = FontWeights.Bold,
            FontFamily = UiFont,
            Foreground = TextPrimary,
            Background = ItemBg,
            BorderBrush = ItemBorder,
            BorderThickness = new Thickness(1),
            Padding = new Thickness(4, 3, 4, 3),
            MaxLength = 3,
            TextAlignment = TextAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            ToolTip = "输入 1~180 分钟，输入 0 表示关闭"
        };
        breakCustomBox.KeyDown += delegate(object s, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) { SaveBreakMinutes(); e.Handled = true; }
        };
        breakLeft.Children.Add(breakCustomBox);
        breakLeft.Children.Add(new TextBlock
        {
            Text = "分钟（1~180，0 为关闭）",
            FontSize = 11,
            Foreground = TextSecondary,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(6, 0, 0, 0)
        });
        DockPanel.SetDock(breakLeft, Dock.Left);
        breakCustomRow.Children.Add(breakLeft);

        StackPanel breakRight = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        breakSaveStatus = new TextBlock
        {
            Text = "",
            FontSize = 10.5,
            FontWeight = FontWeights.SemiBold,
            Foreground = BrushOf(0x2F855A),
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 8, 0)
        };
        breakRight.Children.Add(breakSaveStatus);
        breakRight.Children.Add(MakeSaveChip("保存", SaveBreakMinutes));
        DockPanel.SetDock(breakRight, Dock.Right);
        breakCustomRow.Children.Add(breakRight);
        breakSec.Children.Add(breakCustomRow);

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

    private Border MakeTimeInputBox(string title, out TextBox box, Action onMinus, Action onPlus, Action onEnter)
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
        box = new TextBox
        {
            Text = "11:45",
            FontSize = 12,
            FontWeight = FontWeights.Bold,
            FontFamily = UiFont,
            Foreground = TextPrimary,
            Background = CardBg,
            BorderBrush = BrushOf(0xDFD5C2),
            BorderThickness = new Thickness(1),
            Width = 54,
            Height = 22,
            Margin = new Thickness(4, 0, 4, 0),
            TextAlignment = TextAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
            MaxLength = 5,
            ToolTip = "直接输入时间（如 11:48）或点击 -/+ 按分钟微调"
        };
        TextBox captured = box;
        captured.KeyDown += delegate(object s, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) { if (onEnter != null) onEnter(); e.Handled = true; }
        };
        captured.GotKeyboardFocus += delegate { captured.SelectAll(); };
        controls.Children.Add(box);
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

    private Border MakeSaveChip(string text, Action onClick)
    {
        Brush normalBg = BrushOf(0xE89D2D);
        Brush hoverBg = BrushOf(0xD98B1E);
        Border b = new Border
        {
            CornerRadius = new CornerRadius(7),
            Padding = new Thickness(11, 4, 11, 4),
            Background = normalBg,
            BorderBrush = hoverBg,
            BorderThickness = new Thickness(1),
            Cursor = Cursors.Hand,
            VerticalAlignment = VerticalAlignment.Center,
            Child = new TextBlock
            {
                Text = text,
                FontSize = 11.2,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center
            }
        };
        b.MouseEnter += delegate { b.Background = hoverBg; };
        b.MouseLeave += delegate { b.Background = normalBg; };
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

    private static bool TryParseFlexibleTime(string raw, out string formatted)
    {
        formatted = "";
        if (string.IsNullOrEmpty(raw)) return false;
        string s = raw.Trim().Replace('：', ':');
        int h, m;
        if (Preferences.TryParseHourMinute(s, out h, out m))
        {
            formatted = string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}", h, m);
            return true;
        }
        // Also accept 4-digit shorthand like "1148" or 3-digit "930"
        if (s.IndexOf(':') < 0 && (s.Length == 3 || s.Length == 4))
        {
            int num;
            if (int.TryParse(s, out num))
            {
                h = num / 100;
                m = num % 100;
                if (h >= 0 && h <= 23 && m >= 0 && m <= 59)
                {
                    formatted = string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}", h, m);
                    return true;
                }
            }
        }
        return false;
    }

    private void StepMealTime(bool isLunch, int deltaMinutes)
    {
        string raw = isLunch
            ? (lunchTimeBox != null ? lunchTimeBox.Text : lunchTimeVal)
            : (dinnerTimeBox != null ? dinnerTimeBox.Text : dinnerTimeVal);
        string parsed;
        int h, m;
        if (TryParseFlexibleTime(raw, out parsed) && Preferences.TryParseHourMinute(parsed, out h, out m)) { }
        else
        {
            h = isLunch ? 11 : 17;
            m = 45;
        }
        int total = (h * 60 + m + deltaMinutes + 1440) % 1440;
        string formatted = string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}", total / 60, total % 60);
        if (isLunch)
        {
            lunchTimeVal = formatted;
            if (lunchTimeBox != null) lunchTimeBox.Text = formatted;
        }
        else
        {
            dinnerTimeVal = formatted;
            if (dinnerTimeBox != null) dinnerTimeBox.Text = formatted;
        }
    }

    private void SaveMealSettings()
    {
        string lunchFmt, dinnerFmt;
        if (!TryParseFlexibleTime(lunchTimeBox != null ? lunchTimeBox.Text : lunchTimeVal, out lunchFmt))
        {
            FlashStatus(mealSaveStatus, ref mealStatusTimer, "午饭时间格式有误 (00:00~23:59)", true);
            return;
        }
        if (!TryParseFlexibleTime(dinnerTimeBox != null ? dinnerTimeBox.Text : dinnerTimeVal, out dinnerFmt))
        {
            FlashStatus(mealSaveStatus, ref mealStatusTimer, "晚饭时间格式有误 (00:00~23:59)", true);
            return;
        }
        lunchTimeVal = lunchFmt;
        dinnerTimeVal = dinnerFmt;
        if (lunchTimeBox != null) lunchTimeBox.Text = lunchFmt;
        if (dinnerTimeBox != null) dinnerTimeBox.Text = dinnerFmt;
        if (cb.SetLunchTime != null) cb.SetLunchTime(lunchFmt);
        if (cb.SetDinnerTime != null) cb.SetDinnerTime(dinnerFmt);
        if (cb.SetCustomMealText != null && customMealTextBox != null)
            cb.SetCustomMealText(customMealTextBox.Text ?? "");
        FlashStatus(mealSaveStatus, ref mealStatusTimer, "已保存", false);
    }

    private void SaveBreakMinutes()
    {
        string raw = breakCustomBox != null ? (breakCustomBox.Text ?? "").Trim() : "";
        int mins;
        if (!int.TryParse(raw, out mins) || mins < 0 || mins > 180)
        {
            FlashStatus(breakSaveStatus, ref breakStatusTimer, "请输入 0~180", true);
            return;
        }
        if (breakCustomBox != null) breakCustomBox.Text = mins.ToString(CultureInfo.InvariantCulture);
        if (cb.SetBreakReminderMinutes != null) cb.SetBreakReminderMinutes(mins);
        UpdateSegmentGroup(breakSegs, mins);
        FlashStatus(breakSaveStatus, ref breakStatusTimer, mins == 0 ? "已关闭" : "已保存", false);
    }

    private static void FlashStatus(TextBlock target, ref DispatcherTimer timer, string text, bool isError)
    {
        if (target == null) return;
        target.Text = text;
        target.Foreground = isError ? BrushOf(0xC53030) : BrushOf(0x2F855A);
        if (timer != null) timer.Stop();
        DispatcherTimer t = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2.4) };
        TextBlock captured = target;
        t.Tick += delegate
        {
            t.Stop();
            captured.Text = "";
        };
        timer = t;
        t.Start();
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
            if (lunchTimeBox != null) lunchTimeBox.Text = lunchTimeVal;
        }
        if (cb.GetDinnerTime != null)
        {
            dinnerTimeVal = Preferences.NormalizeTime(cb.GetDinnerTime(), "17:45");
            if (dinnerTimeBox != null) dinnerTimeBox.Text = dinnerTimeVal;
        }
        if (cb.GetCustomMealText != null && customMealTextBox != null)
        {
            string val = cb.GetCustomMealText() ?? "";
            if (customMealTextBox.Text != val) customMealTextBox.Text = val;
        }
        if (cb.GetBreakReminderMinutes != null)
        {
            int brk = cb.GetBreakReminderMinutes();
            UpdateSegmentGroup(breakSegs, brk);
            if (breakCustomBox != null) breakCustomBox.Text = brk.ToString(CultureInfo.InvariantCulture);
        }
        if (cb.GetLiveContextStatus != null && liveContextStatusText != null)
            liveContextStatusText.Text = cb.GetLiveContextStatus() ?? "当前识别：待机陪伴";
    }
}
