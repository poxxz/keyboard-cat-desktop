using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;

// Hidden Cream-styled floating developer debug console (triggered by 5 rapid clicks on the version label).
// Allows live inspection of all seasonal outfits, festival greeting bubbles, tool/context toasts & props,
// Chinese statutory holiday & makeup-workday bubbles, update/hotfix bubble simulations, and burst/emotion states.
// Closing the window automatically restores the real calendar outfit and clears all temporary overrides.
internal sealed class DebugWindow : Window
{
    internal sealed class Callbacks
    {
        public Action<HolidayOutfitKind?> SetHolidayOverride;
        public Action<HolidayOutfitKind, bool, bool> PreviewFestivalGreeting;
        public Action<AppContextKind, AiToolKind, CodingEditorKind, OfficeAppKind, string, bool> PreviewContextToast;
        public Action<AppContextKind, string> PreviewSaveNudge;
        public Action<bool> PreviewMeal;
        public Action<bool> PreviewBreak;
        public Action<HolidayManager.HolidayEntry> PreviewHolidayEve;
        public Action<HolidayManager.HolidayEntry, DateTime> PreviewWorkdayEve;
        public Action SimulateUpdateBubble;
        public Action SimulateHotfixBubble;
        public Action<bool, bool, bool, AppContextKind, AiToolKind, CodingEditorKind, bool, bool, bool> SetEmotionScenario;
        public Action ClearAllOverrides;
    }

    private static readonly FontFamily UiFont = new FontFamily("Microsoft YaHei UI, Segoe UI");
    private static readonly Brush ShellBg = BrushOf(0xFBF7EE);
    private static readonly Brush ShellBorder = BrushOf(0xDFD3BC);
    private static readonly Brush CardBg = BrushOf(0xFFFDF8);
    private static readonly Brush CardBorder = BrushOf(0xE8DEC9);
    private static readonly Brush TextPrimary = BrushOf(0x423529);
    private static readonly Brush TextMuted = BrushOf(0x7A6957);
    private static readonly Brush ChipBg = BrushOf(0xF5EFE2);
    private static readonly Brush ChipHover = BrushOf(0xFFEFCC);
    private static readonly Brush ChipBorder = BrushOf(0xE2D6BE);
    private static readonly Brush ChipActiveBg = BrushOf(0xFFE39E);
    private static readonly Brush ChipActiveBorder = BrushOf(0xE39B1E);

    private readonly Callbacks cb;
    private readonly List<Border> holidayButtons = new List<Border>();
    private readonly List<HolidayOutfitKind?> holidayValues = new List<HolidayOutfitKind?>();
    private HolidayOutfitKind selectedHoliday = HolidayOutfitKind.SpringFestival;
    private CheckBox syncPropCheck;
    private CheckBox liveLogCheck;
    private TextBox logTextBox;
    private Action<string> onLogLine;
    private ComboBox holidayEntryCombo;
    private List<HolidayManager.HolidayEntry> knownHolidays;
    private TextBlock statusBanner;
    private bool cleanedUp;

    public DebugWindow(Callbacks callbacks)
    {
        cb = callbacks ?? new Callbacks();
        Title = "星期三的键盘 · 调试台";
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        Topmost = true;
        Width = 468;
        Height = 620;
        FontFamily = UiFont;
        UseLayoutRounding = true;
        SnapsToDevicePixels = true;
        TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
        TextOptions.SetTextRenderingMode(this, TextRenderingMode.ClearType);

        PreviewKeyDown += delegate(object s, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                Close();
            }
        };
        Closed += delegate { RunCleanupOnce(); };

        Content = BuildRoot();
        onLogLine = delegate(string line)
        {
            Dispatcher.BeginInvoke(new Action(delegate
            {
                if (cleanedUp || logTextBox == null) return;
                if (logTextBox.Text.Length > 24000)
                    logTextBox.Text = DebugLog.GetSnapshot();
                else
                    logTextBox.AppendText(line + Environment.NewLine);
                logTextBox.ScrollToEnd();
            }));
        };
        DebugLog.LineAdded += onLogLine;
    }

    private void RunCleanupOnce()
    {
        if (cleanedUp) return;
        cleanedUp = true;
        if (onLogLine != null)
        {
            DebugLog.LineAdded -= onLogLine;
            onLogLine = null;
        }
        if (cb.ClearAllOverrides != null) cb.ClearAllOverrides();
    }

    private UIElement BuildRoot()
    {
        Grid outer = new Grid { Margin = new Thickness(12) };
        outer.Children.Add(new Border
        {
            Background = ShellBg,
            CornerRadius = new CornerRadius(16),
            IsHitTestVisible = false,
            Effect = new DropShadowEffect
            {
                BlurRadius = 18,
                ShadowDepth = 4,
                Direction = 270,
                Opacity = 0.24,
                Color = Color.FromRgb(56, 42, 28)
            }
        });

        Border shell = new Border
        {
            Background = ShellBg,
            BorderBrush = ShellBorder,
            BorderThickness = new Thickness(1.3),
            CornerRadius = new CornerRadius(16)
        };

        DockPanel layout = new DockPanel { LastChildFill = true };

        // Draggable Header
        Border header = new Border
        {
            Background = BrushOf(0xF5EEDB),
            BorderBrush = BrushOf(0xE6D9BE),
            BorderThickness = new Thickness(0, 0, 0, 1),
            CornerRadius = new CornerRadius(15, 15, 0, 0),
            Padding = new Thickness(14, 10, 12, 10),
            Cursor = Cursors.SizeAll
        };
        header.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left) DragMove();
        };

        DockPanel headRow = new DockPanel();
        Border closeBtn = new Border
        {
            Width = 24,
            Height = 24,
            CornerRadius = new CornerRadius(7),
            Background = Brushes.Transparent,
            Cursor = Cursors.Hand,
            Child = new TextBlock
            {
                Text = "×",
                FontSize = 15,
                FontWeight = FontWeights.Bold,
                Foreground = TextMuted,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };
        closeBtn.MouseEnter += delegate { closeBtn.Background = BrushOf(0xE9DFC9); };
        closeBtn.MouseLeave += delegate { closeBtn.Background = Brushes.Transparent; };
        closeBtn.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; };
        closeBtn.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e) { e.Handled = true; Close(); };
        DockPanel.SetDock(closeBtn, Dock.Right);
        headRow.Children.Add(closeBtn);

        StackPanel titleStack = new StackPanel();
        titleStack.Children.Add(new TextBlock
        {
            Text = "开发者调试台 · v" + UpdateManager.CurrentDisplayVersion,
            FontSize = 13,
            FontWeight = FontWeights.Bold,
            Foreground = TextPrimary
        });
        statusBanner = new TextBlock
        {
            Text = "点击任意模块实时驱动桌面小猫；关闭窗口自动恢复正常状态",
            FontSize = 10.5,
            Foreground = TextMuted,
            Margin = new Thickness(0, 2, 0, 0)
        };
        titleStack.Children.Add(statusBanner);
        headRow.Children.Add(titleStack);
        header.Child = headRow;
        DockPanel.SetDock(header, Dock.Top);
        layout.Children.Add(header);

        // Footer restore bar
        Border footer = new Border
        {
            Background = BrushOf(0xF5EEDB),
            BorderBrush = BrushOf(0xE6D9BE),
            BorderThickness = new Thickness(0, 1, 0, 0),
            CornerRadius = new CornerRadius(0, 0, 15, 15),
            Padding = new Thickness(12, 8, 12, 8)
        };
        DockPanel footRow = new DockPanel();
        Border restoreCloseBtn = MakePrimaryChip("恢复正常并关闭", delegate { Close(); });
        DockPanel.SetDock(restoreCloseBtn, Dock.Right);
        footRow.Children.Add(restoreCloseBtn);

        Border resetBtn = MakeChip("仅清除覆盖", delegate
        {
            if (cb.ClearAllOverrides != null) cb.ClearAllOverrides();
            SelectHolidayChip(null);
            SetStatus("已清除所有临时调试覆盖，恢复当日真实状态");
        });
        DockPanel.SetDock(resetBtn, Dock.Left);
        footRow.Children.Add(resetBtn);
        footer.Child = footRow;
        DockPanel.SetDock(footer, Dock.Bottom);
        layout.Children.Add(footer);

        // Scrollable Body
        ScrollViewer scroll = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Padding = new Thickness(12, 10, 12, 10)
        };
        StackPanel body = new StackPanel();

        body.Children.Add(BuildHolidayOutfitSection());
        body.Children.Add(BuildContextToastSection());
        body.Children.Add(BuildStatutoryHolidaySection());
        body.Children.Add(BuildUpdateSimSection());
        body.Children.Add(BuildEmotionScenarioSection());
        body.Children.Add(BuildLiveLogSection());

        scroll.Content = body;
        layout.Children.Add(scroll);

        shell.Child = layout;
        outer.Children.Add(shell);
        return outer;
    }

    private UIElement BuildHolidayOutfitSection()
    {
        StackPanel sp = new StackPanel();
        sp.Children.Add(MakeSectionTitle("1. 节日限定套装与祝福气泡", "实时试穿头饰/围巾/道具/粒子"));

        WrapPanel wrap = new WrapPanel { Margin = new Thickness(0, 4, 0, 6) };
        AddHolidayChoice(wrap, "恢复今日", null);
        AddHolidayChoice(wrap, "春节", HolidayOutfitKind.SpringFestival);
        AddHolidayChoice(wrap, "元宵", HolidayOutfitKind.LanternFestival);
        AddHolidayChoice(wrap, "猫咪日", HolidayOutfitKind.CatDay);
        AddHolidayChoice(wrap, "情人/七夕", HolidayOutfitKind.Valentines);
        AddHolidayChoice(wrap, "愚人节", HolidayOutfitKind.AprilFools);
        AddHolidayChoice(wrap, "劳动节", HolidayOutfitKind.LaborDay);
        AddHolidayChoice(wrap, "端午", HolidayOutfitKind.DragonBoat);
        AddHolidayChoice(wrap, "儿童节", HolidayOutfitKind.ChildrensDay);
        AddHolidayChoice(wrap, "中秋", HolidayOutfitKind.MidAutumn);
        AddHolidayChoice(wrap, "重阳", HolidayOutfitKind.DoubleNinth);
        AddHolidayChoice(wrap, "国庆", HolidayOutfitKind.NationalDay);
        AddHolidayChoice(wrap, "1024", HolidayOutfitKind.ProgrammerDay);
        AddHolidayChoice(wrap, "万圣节", HolidayOutfitKind.Halloween);
        AddHolidayChoice(wrap, "冬至", HolidayOutfitKind.WinterSolstice);
        AddHolidayChoice(wrap, "圣诞节", HolidayOutfitKind.Christmas);
        AddHolidayChoice(wrap, "腊八", HolidayOutfitKind.Laba);
        AddHolidayChoice(wrap, "元旦", HolidayOutfitKind.NewYear);
        sp.Children.Add(wrap);

        WrapPanel greetRow = new WrapPanel();
        greetRow.Children.Add(MakePrimaryChip("弹当前节日祝福", delegate
        {
            if (cb.PreviewFestivalGreeting != null) cb.PreviewFestivalGreeting(selectedHoliday, false, false);
            SetStatus("已预览节日祝福：" + selectedHoliday);
        }));
        greetRow.Children.Add(MakeChip("弹副文案（除夕/平安夜/七夕/猫之日）", delegate
        {
            if (cb.PreviewFestivalGreeting != null) cb.PreviewFestivalGreeting(selectedHoliday, true, false);
            SetStatus("已预览节日副文案：" + selectedHoliday);
        }));
        greetRow.Children.Add(MakeChip("弹前晚提前祝福", delegate
        {
            if (cb.PreviewFestivalGreeting != null) cb.PreviewFestivalGreeting(selectedHoliday, false, true);
            SetStatus("已预览前晚提前祝福：" + selectedHoliday);
        }));
        sp.Children.Add(greetRow);
        return MakeCard(sp);
    }

    private void AddHolidayChoice(WrapPanel wrap, string label, HolidayOutfitKind? kind)
    {
        Border chip = MakeChip(label, delegate
        {
            if (kind.HasValue) selectedHoliday = kind.Value;
            SelectHolidayChip(kind);
            if (cb.SetHolidayOverride != null) cb.SetHolidayOverride(kind);
            SetStatus(kind.HasValue ? ("试穿节日套装：" + label) : "已恢复今日真实节日装扮");
        });
        holidayButtons.Add(chip);
        holidayValues.Add(kind);
        wrap.Children.Add(chip);
    }

    private void SelectHolidayChip(HolidayOutfitKind? kind)
    {
        for (int i = 0; i < holidayButtons.Count; ++i)
        {
            bool active = holidayValues[i] == kind;
            holidayButtons[i].Background = active ? ChipActiveBg : ChipBg;
            holidayButtons[i].BorderBrush = active ? ChipActiveBorder : ChipBorder;
        }
    }

    private UIElement BuildContextToastSection()
    {
        StackPanel sp = new StackPanel();
        sp.Children.Add(MakeSectionTitle("2. 全套提示语气泡浏览器", "覆盖 AI / 编程 / 办公 / 设计 / 健康"));

        syncPropCheck = new CheckBox
        {
            Content = "同步切换小猫对应道具与角标（方便核对位置）",
            IsChecked = true,
            FontSize = 11,
            Foreground = TextMuted,
            Margin = new Thickness(0, 3, 0, 6)
        };
        sp.Children.Add(syncPropCheck);

        // AI tools
        sp.Children.Add(MakeSubLabel("14 款 AI 工具"));
        WrapPanel aiWrap = new WrapPanel { Margin = new Thickness(0, 2, 0, 5) };
        AddAiChip(aiWrap, "Claude", AiToolKind.Claude, AppContextKind.Claude);
        AddAiChip(aiWrap, "WorkBuddy", AiToolKind.WorkBuddy, AppContextKind.WorkBuddy);
        AddAiChip(aiWrap, "Antigravity", AiToolKind.Antigravity, AppContextKind.AiAssistant);
        AddAiChip(aiWrap, "Codex", AiToolKind.Codex, AppContextKind.AiAssistant);
        AddAiChip(aiWrap, "Cursor", AiToolKind.Cursor, AppContextKind.AiAssistant);
        AddAiChip(aiWrap, "Windsurf", AiToolKind.Windsurf, AppContextKind.AiAssistant);
        AddAiChip(aiWrap, "Trae", AiToolKind.Trae, AppContextKind.AiAssistant);
        AddAiChip(aiWrap, "Qoder", AiToolKind.Qoder, AppContextKind.AiAssistant);
        AddAiChip(aiWrap, "ChatGPT", AiToolKind.ChatGPT, AppContextKind.AiAssistant);
        AddAiChip(aiWrap, "Gemini", AiToolKind.Gemini, AppContextKind.AiAssistant);
        AddAiChip(aiWrap, "DeepSeek", AiToolKind.DeepSeek, AppContextKind.AiAssistant);
        AddAiChip(aiWrap, "Kimi", AiToolKind.Kimi, AppContextKind.AiAssistant);
        AddAiChip(aiWrap, "豆包", AiToolKind.Doubao, AppContextKind.AiAssistant);
        AddAiChip(aiWrap, "Copilot", AiToolKind.Copilot, AppContextKind.AiAssistant);
        sp.Children.Add(aiWrap);

        // Coding IDEs
        sp.Children.Add(MakeSubLabel("编程编辑器"));
        WrapPanel codeWrap = new WrapPanel { Margin = new Thickness(0, 2, 0, 5) };
        AddCodeChip(codeWrap, "VS Code", CodingEditorKind.VsCode);
        AddCodeChip(codeWrap, "Visual Studio", CodingEditorKind.VisualStudio);
        AddCodeChip(codeWrap, "JetBrains", CodingEditorKind.JetBrains);
        AddCodeChip(codeWrap, "终端", CodingEditorKind.Terminal);
        sp.Children.Add(codeWrap);

        // Office / WPS / XMind / Mail / Docs
        sp.Children.Add(MakeSubLabel("Office / WPS / XMind / 邮箱 / 在线文档"));
        WrapPanel offWrap = new WrapPanel { Margin = new Thickness(0, 2, 0, 5) };
        AddOfficeChip(offWrap, "Word", OfficeAppKind.Word);
        AddOfficeChip(offWrap, "Excel", OfficeAppKind.Excel);
        AddOfficeChip(offWrap, "PPT", OfficeAppKind.PowerPoint);
        AddOfficeChip(offWrap, "WPS", OfficeAppKind.Wps);
        AddOfficeChip(offWrap, "XMind", OfficeAppKind.XMind);
        AddOfficeChip(offWrap, "邮箱(Outlook/网易)", OfficeAppKind.Mail);
        AddOfficeChip(offWrap, "在线文档", OfficeAppKind.Doc);
        sp.Children.Add(offWrap);

        // Design / CAD / WorkBuddy / Save Nudge / Wellness
        sp.Children.Add(MakeSubLabel("设计 / 工程 / 存档提醒 / 健康关怀"));
        WrapPanel miscWrap = new WrapPanel { Margin = new Thickness(0, 2, 0, 0) };
        miscWrap.Children.Add(MakeChip("PS/设计", delegate { TriggerContext(AppContextKind.CreativeDesign, AiToolKind.None, CodingEditorKind.None, OfficeAppKind.None, "Photoshop"); }));
        miscWrap.Children.Add(MakeChip("AutoCAD", delegate { TriggerContext(AppContextKind.EngineeringCad, AiToolKind.None, CodingEditorKind.None, OfficeAppKind.None, "AutoCAD"); }));
        miscWrap.Children.Add(MakeChip("打工搭子", delegate { TriggerContext(AppContextKind.WorkBuddy, AiToolKind.None, CodingEditorKind.None, OfficeAppKind.None, "WorkBuddy"); }));
        miscWrap.Children.Add(MakeChip("Ctrl+S(办公)", delegate { if (cb.PreviewSaveNudge != null) cb.PreviewSaveNudge(AppContextKind.Office, "Word"); SetStatus("预览办公 Ctrl+S 保存提醒"); }));
        miscWrap.Children.Add(MakeChip("Ctrl+S(CAD)", delegate { if (cb.PreviewSaveNudge != null) cb.PreviewSaveNudge(AppContextKind.EngineeringCad, "AutoCAD"); SetStatus("预览 CAD Ctrl+S 保存提醒"); }));
        miscWrap.Children.Add(MakeChip("午饭提醒", delegate { if (cb.PreviewMeal != null) cb.PreviewMeal(false); SetStatus("预览午饭气泡与米饭碗"); }));
        miscWrap.Children.Add(MakeChip("晚饭提醒", delegate { if (cb.PreviewMeal != null) cb.PreviewMeal(true); SetStatus("预览晚饭气泡与米饭碗"); }));
        miscWrap.Children.Add(MakeChip("喝水提醒", delegate { if (cb.PreviewBreak != null) cb.PreviewBreak(true); SetStatus("预览喝水提醒"); }));
        miscWrap.Children.Add(MakeChip("伸懒腰提醒", delegate { if (cb.PreviewBreak != null) cb.PreviewBreak(false); SetStatus("预览伸懒腰提醒"); }));
        sp.Children.Add(miscWrap);

        return MakeCard(sp);
    }

    private void AddAiChip(WrapPanel wrap, string label, AiToolKind tool, AppContextKind ctx)
    {
        wrap.Children.Add(MakeChip(label, delegate { TriggerContext(ctx, tool, CodingEditorKind.None, OfficeAppKind.None, label); }));
    }

    private void AddCodeChip(WrapPanel wrap, string label, CodingEditorKind ed)
    {
        wrap.Children.Add(MakeChip(label, delegate { TriggerContext(AppContextKind.Coding, AiToolKind.None, ed, OfficeAppKind.None, label); }));
    }

    private void AddOfficeChip(WrapPanel wrap, string label, OfficeAppKind off)
    {
        wrap.Children.Add(MakeChip(label, delegate { TriggerContext(AppContextKind.Office, AiToolKind.None, CodingEditorKind.None, off, label); }));
    }

    private void TriggerContext(AppContextKind ctx, AiToolKind ai, CodingEditorKind code, OfficeAppKind off, string label)
    {
        bool syncProp = syncPropCheck != null && syncPropCheck.IsChecked == true;
        if (cb.PreviewContextToast != null) cb.PreviewContextToast(ctx, ai, code, off, label, syncProp);
        SetStatus("已预览提示语：" + label);
    }

    private UIElement BuildStatutoryHolidaySection()
    {
        StackPanel sp = new StackPanel();
        sp.Children.Add(MakeSectionTitle("3. 中国法定节假日 & 调休气泡", "内置 2025–2027 全部假期数据"));

        knownHolidays = HolidayManager.GetAllKnownHolidayEntries();
        holidayEntryCombo = new ComboBox
        {
            FontSize = 11.5,
            Margin = new Thickness(0, 5, 0, 6),
            Padding = new Thickness(6, 4, 6, 4)
        };
        int defaultIdx = 0;
        for (int i = 0; i < knownHolidays.Count; ++i)
        {
            HolidayManager.HolidayEntry h = knownHolidays[i];
            string label = h.StartDate.Year + " " + h.Name + "（" + h.StartDate.Month + "." + h.StartDate.Day + "~" + h.EndDate.Month + "." + h.EndDate.Day + "，调休 " + h.Workdays.Count + " 天）";
            holidayEntryCombo.Items.Add(label);
            if (h.StartDate.Year == 2026 && h.Name.IndexOf("国庆", StringComparison.Ordinal) >= 0) defaultIdx = i;
        }
        if (holidayEntryCombo.Items.Count > 0) holidayEntryCombo.SelectedIndex = defaultIdx;
        sp.Children.Add(holidayEntryCombo);

        WrapPanel btns = new WrapPanel();
        btns.Children.Add(MakePrimaryChip("预览放假前一天「假」", delegate
        {
            HolidayManager.HolidayEntry h = SelectedHolidayEntry();
            if (h != null && cb.PreviewHolidayEve != null)
            {
                cb.PreviewHolidayEve(h);
                SetStatus("预览放假前一天气泡：" + h.StartDate.Year + " " + h.Name);
            }
        }));
        btns.Children.Add(MakeChip("预览调休前晚「班」", delegate
        {
            HolidayManager.HolidayEntry h = SelectedHolidayEntry();
            if (h != null && cb.PreviewWorkdayEve != null)
            {
                DateTime wd = h.Workdays.Count > 0 ? h.Workdays[0] : h.EndDate.AddDays(1);
                cb.PreviewWorkdayEve(h, wd);
                SetStatus("预览调休上班气泡：" + wd.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            }
        }));
        sp.Children.Add(btns);
        return MakeCard(sp);
    }

    private HolidayManager.HolidayEntry SelectedHolidayEntry()
    {
        if (knownHolidays == null || holidayEntryCombo == null) return null;
        int idx = holidayEntryCombo.SelectedIndex;
        if (idx < 0 || idx >= knownHolidays.Count) return null;
        return knownHolidays[idx];
    }

    private UIElement BuildUpdateSimSection()
    {
        StackPanel sp = new StackPanel();
        sp.Children.Add(MakeSectionTitle("4. 更新与热更气泡模拟", "纯界面演练，不会下载或重启"));
        WrapPanel row = new WrapPanel { Margin = new Thickness(0, 5, 0, 0) };
        row.Children.Add(MakePrimaryChip("模拟发现新版本（含进度条）", delegate
        {
            if (cb.SimulateUpdateBubble != null) cb.SimulateUpdateBubble();
            SetStatus("已弹出模拟更新气泡，可点「立即更新」体验原地进度条");
        }));
        row.Children.Add(MakeChip("模拟后台静默热更「热」", delegate
        {
            if (cb.SimulateHotfixBubble != null) cb.SimulateHotfixBubble();
            SetStatus("已弹出模拟静默热更气泡");
        }));
        sp.Children.Add(row);
        return MakeCard(sp);
    }

    private UIElement BuildEmotionScenarioSection()
    {
        StackPanel sp = new StackPanel();
        sp.Children.Add(MakeSectionTitle("5. 情绪与重叠状态快捷检验", "验证暴走怒号、角标与气泡间距"));
        WrapPanel row = new WrapPanel { Margin = new Thickness(0, 5, 0, 0) };
        row.Children.Add(MakeChip("暴走愤怒（无角标）", delegate
        {
            TriggerEmotion(true, false, false, AppContextKind.None, AiToolKind.None, CodingEditorKind.None, false, false, false, "暴走愤怒（右太阳穴）");
        }));
        row.Children.Add(MakeChip("暴走 + 豆包角标", delegate
        {
            TriggerEmotion(true, false, false, AppContextKind.AiAssistant, AiToolKind.Doubao, CodingEditorKind.None, false, false, false, "暴走 + 豆包角标（怒号左翻）");
        }));
        row.Children.Add(MakeChip("暴走 + VS Code", delegate
        {
            TriggerEmotion(true, false, false, AppContextKind.Coding, AiToolKind.None, CodingEditorKind.VsCode, false, false, false, "暴走 + VS Code（怒号左翻）");
        }));
        row.Children.Add(MakeChip("高速流汗", delegate
        {
            TriggerEmotion(false, true, false, AppContextKind.None, AiToolKind.None, CodingEditorKind.None, false, false, false, "高速打字流汗");
        }));
        row.Children.Add(MakeChip("密码防窥遮罩", delegate
        {
            TriggerEmotion(false, false, true, AppContextKind.None, AiToolKind.None, CodingEditorKind.None, false, false, false, "密码防窥遮罩");
        }));
        row.Children.Add(MakeChip("听歌（耳机）", delegate
        {
            TriggerEmotion(false, false, false, AppContextKind.None, AiToolKind.None, CodingEditorKind.None, true, false, false, "听歌耳机");
        }));
        row.Children.Add(MakeChip("听歌（音箱）", delegate
        {
            TriggerEmotion(false, false, false, AppContextKind.None, AiToolKind.None, CodingEditorKind.None, false, true, false, "听歌 2.5D 音箱");
        }));
        row.Children.Add(MakeChip("看视频（爆米花）", delegate
        {
            TriggerEmotion(false, false, false, AppContextKind.None, AiToolKind.None, CodingEditorKind.None, false, true, true, "看视频爆米花 + 音箱");
        }));
        sp.Children.Add(row);
        return MakeCard(sp);
    }

    private void TriggerEmotion(bool anger, bool sweat, bool pwd,
                                AppContextKind ctx, AiToolKind ai, CodingEditorKind code,
                                bool hp, bool spk, bool pop, string desc)
    {
        if (cb.SetEmotionScenario != null) cb.SetEmotionScenario(anger, sweat, pwd, ctx, ai, code, hp, spk, pop);
        SetStatus("已激活检验状态：" + desc);
    }

    private UIElement BuildLiveLogSection()
    {
        StackPanel sp = new StackPanel();
        sp.Children.Add(MakeSectionTitle("6. 实时日志采集", "默认关闭零开销，开启后落盘 debug.log"));

        liveLogCheck = new CheckBox
        {
            Content = "开启实时日志采集（前台识别 / 场景 / 更新 / 气泡）",
            IsChecked = DebugLog.Enabled,
            FontSize = 11.5,
            FontWeight = FontWeights.SemiBold,
            Foreground = TextPrimary,
            Margin = new Thickness(0, 6, 0, 6)
        };
        liveLogCheck.Checked += delegate
        {
            DebugLog.SetEnabled(true);
            SetStatus("已开启实时日志采集 -> " + DebugLog.LogFilePath);
        };
        liveLogCheck.Unchecked += delegate
        {
            DebugLog.SetEnabled(false);
            SetStatus("已关闭实时日志采集");
        };
        sp.Children.Add(liveLogCheck);

        WrapPanel tools = new WrapPanel { Margin = new Thickness(0, 0, 0, 4) };
        tools.Children.Add(MakeChip("复制全部日志", delegate
        {
            try
            {
                string txt = logTextBox != null ? logTextBox.Text : DebugLog.GetSnapshot();
                if (!string.IsNullOrEmpty(txt)) Clipboard.SetText(txt);
                SetStatus("已复制当前日志到剪贴板");
            }
            catch (Exception) { SetStatus("复制日志失败"); }
        }));
        tools.Children.Add(MakeChip("清空日志", delegate
        {
            DebugLog.Clear();
            if (logTextBox != null) logTextBox.Clear();
            SetStatus("已清空实时日志与本地 debug.log");
        }));
        tools.Children.Add(MakeChip("打开日志目录", delegate
        {
            DebugLog.OpenLogFolder();
            SetStatus("已打开日志目录");
        }));
        sp.Children.Add(tools);

        logTextBox = new TextBox
        {
            Text = DebugLog.GetSnapshot(),
            IsReadOnly = true,
            AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Height = 148,
            FontFamily = new FontFamily("Consolas, Microsoft YaHei UI"),
            FontSize = 10.5,
            Foreground = BrushOf(0x3E3125),
            Background = BrushOf(0xFAF4E6),
            BorderBrush = ChipBorder,
            BorderThickness = new Thickness(1),
            Padding = new Thickness(6, 5, 6, 5)
        };
        if (logTextBox.Text.Length > 0) logTextBox.ScrollToEnd();
        sp.Children.Add(logTextBox);
        return MakeCard(sp);
    }

    private void SetStatus(string text)
    {
        if (statusBanner != null) statusBanner.Text = text ?? "";
    }

    private static Border MakeCard(UIElement child)
    {
        return new Border
        {
            Background = CardBg,
            BorderBrush = CardBorder,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(11, 9, 11, 9),
            Margin = new Thickness(0, 0, 0, 9),
            Child = child
        };
    }

    private static UIElement MakeSectionTitle(string title, string hint)
    {
        DockPanel dp = new DockPanel();
        TextBlock t = new TextBlock
        {
            Text = title,
            FontSize = 12,
            FontWeight = FontWeights.Bold,
            Foreground = TextPrimary,
            VerticalAlignment = VerticalAlignment.Center
        };
        DockPanel.SetDock(t, Dock.Left);
        dp.Children.Add(t);
        if (!string.IsNullOrEmpty(hint))
        {
            TextBlock h = new TextBlock
            {
                Text = hint,
                FontSize = 10,
                Foreground = TextMuted,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            DockPanel.SetDock(h, Dock.Right);
            dp.Children.Add(h);
        }
        return dp;
    }

    private static TextBlock MakeSubLabel(string text)
    {
        return new TextBlock
        {
            Text = text,
            FontSize = 10.5,
            FontWeight = FontWeights.SemiBold,
            Foreground = TextMuted,
            Margin = new Thickness(0, 2, 0, 1)
        };
    }

    private static Border MakeChip(string label, Action onClick)
    {
        Border b = new Border
        {
            Background = ChipBg,
            BorderBrush = ChipBorder,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(8, 4, 8, 4),
            Margin = new Thickness(0, 0, 5, 5),
            Cursor = Cursors.Hand,
            Child = new TextBlock
            {
                Text = label,
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Foreground = TextPrimary
            }
        };
        b.MouseEnter += delegate { if (b.Background != ChipActiveBg) b.Background = ChipHover; };
        b.MouseLeave += delegate { if (b.Background != ChipActiveBg) b.Background = ChipBg; };
        b.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (onClick != null) onClick();
        };
        return b;
    }

    private static Border MakePrimaryChip(string label, Action onClick)
    {
        Brush normal = Gradient(0xF5AE34, 0xDF8A14);
        Brush hover = Gradient(0xF8BA48, 0xE7961F);
        Border b = new Border
        {
            Background = normal,
            BorderBrush = BrushOf(0xCE7C0E),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(10, 4.5, 10, 4.5),
            Margin = new Thickness(0, 0, 6, 5),
            Cursor = Cursors.Hand,
            Child = new TextBlock
            {
                Text = label,
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                Foreground = BrushOf(0xFFFDF8)
            }
        };
        b.MouseEnter += delegate { b.Background = hover; };
        b.MouseLeave += delegate { b.Background = normal; };
        b.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (onClick != null) onClick();
        };
        return b;
    }

    private static SolidColorBrush BrushOf(uint rgb)
    {
        SolidColorBrush b = new SolidColorBrush(Color.FromRgb((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb));
        b.Freeze();
        return b;
    }

    private static LinearGradientBrush Gradient(uint top, uint bot)
    {
        LinearGradientBrush b = new LinearGradientBrush(
            Color.FromRgb((byte)(top >> 16), (byte)(top >> 8), (byte)top),
            Color.FromRgb((byte)(bot >> 16), (byte)(bot >> 8), (byte)bot),
            new Point(0, 0), new Point(0, 1));
        b.Freeze();
        return b;
    }
}
