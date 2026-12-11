using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Drawing = System.Drawing;
using Forms = System.Windows.Forms;

[assembly: AssemblyTitle("星期三的键盘")]
[assembly: AssemblyProduct("星期三的键盘 (Catnesday)")]
[assembly: AssemblyDescription("星期三的键盘 · 陪你敲完这一周")]
[assembly: AssemblyVersion("2.0.0.0")]
internal static class Program
{
    [STAThread]
    public static void Main()
    {
        bool first;
        using (var mutex = new Mutex(true, @"Local\KeycatDesktop.B48D8B", out first))
        using (var show = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\KeycatDesktop.B48D8B.Show"))
        {
            if (!first) { show.Set(); return; }
            var app = new Application();
            app.ShutdownMode = ShutdownMode.OnMainWindowClose;
            var pet = new PetWindow();
            RegisteredWaitHandle wake = ThreadPool.RegisterWaitForSingleObject(show,
                delegate { pet.Dispatcher.BeginInvoke(new Action(pet.Reveal)); }, null, Timeout.Infinite, false);
            try { app.Run(pet); }
            finally { wake.Unregister(null); mutex.ReleaseMutex(); }
        }
    }
}

internal sealed class PetWindow : Window
{
    private const double LongPressDragSeconds = 0.20;
    private const double HoldCancelDistance = 12.0;

    private static readonly string[] LunchMessages = new string[]
    {
        "到饭点啦，记得吃饭喵~",
        "中午啦，先歇一会儿记得吃饭喵~",
        "小猫敲碗提醒：记得按时吃饭喵~"
    };
    private static readonly string[] DinnerMessages = new string[]
    {
        "到晚饭点啦，记得吃饭喵~",
        "忙碌一天辛苦啦，记得好好吃饭喵~",
        "小猫敲碗提醒：晚饭时间到，记得吃饭喵~"
    };
    private static readonly string[] WaterMessages = new string[]
    {
        "已经连续用电脑好久啦，先起来喝口温水润润嗓子吧~",
        "喝水提醒喵！顺便眨眨眼看看远处放松一下~"
    };
    private static readonly string[] StretchMessages = new string[]
    {
        "坐太久肩膀会僵哦，跟小猫一起伸个大懒腰吧~",
        "主人专注好久啦，起身活动下肩颈歇两分钟喵~"
    };

    private readonly Preferences settings = Preferences.Load();
    private readonly CatScene cat = new CatScene();
    private readonly Canvas stage = new Canvas();
    private readonly DispatcherTimer watchdogTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(450) };
    private static readonly Stopwatch clock = Stopwatch.StartNew();
    // The scene's clock, shared with the gamepad poller so its event
    // timestamps line up with the keyboard / mouse ones.
    internal static double Now { get { return clock.Elapsed.TotalSeconds; } }
    private readonly Forms.ContextMenuStrip menu = new Forms.ContextMenuStrip();
    private readonly Forms.NotifyIcon tray = new Forms.NotifyIcon();
    private readonly Drawing.Icon icon;
    private readonly Random uiRandom = new Random();
    private readonly Dictionary<string, DateTime> appToastCooldown = new Dictionary<string, DateTime>();
    private SettingsWindow settingsWindow;
    private WorkshopWindow workshopWindow;
    private bool pendingWorkshopV2MigrationNotice;
    private SpeechBubbleWindow bubbleWindow;
    private WhatsNewWindow whatsNewWindow;
    private UpgradeV2Window upgradeV2Window;
    private DebugWindow debugWindow;
    private UpdateManager.CheckResult pendingUpdate;
    private Action pendingHotfixNow;
    private Action pendingHotfixOnExit;
    private string stagedHotfixKey = "";
    private string lastNotifiedUpdateKey = "";
    private string lastAfternoonCheckDate = "";
    private DateTime lastUpdateCheckUtc = DateTime.MinValue;
    private volatile bool updateCheckInFlight;
    private int afternoonCheckMinuteOffset;
    private bool bubbleUpdateBusy;
    private string lastHolidayOutfitDate = "";
    private HolidayOutfitKind? debugHolidayOverride;
    private DispatcherTimer debugSimTimer;
    private IntPtr hwnd, inputBuffer;
    private Drawing.Rectangle cursorMonitor;
    private bool listening, menuOpen, disposed, renderSubscribed;
    private bool userHidden, fullscreenHidden, appliedClickThrough;
    private bool holdingForDrag, dragging;
    private double pressStartAt, lastPetMouseOverAt = -10;
    private double lastFsCheck = -10, lastStatsSave = 0;
    private double lastTickAt = -1.0;
    private bool forceNextFrame;
    private TimeSpan lastRenderTime = TimeSpan.MinValue;
    private Point pressStartDip;
    private Point? dragStart;
    private Point dragOrigin;
    private HwndSource source;
    // Context & wellness reminder scheduler state
    private double lastContextCheckAt = -10;
    private DateTime lastContextCheckUtc = DateTime.UtcNow;
    private double continuousUsageSeconds;
    private bool nextBreakIsWater = true;
    private bool deferredBreakReminder;
    private DateTime breakSnoozeUntil = DateTime.MinValue;
    private bool deferredMealActive, deferredMealIsDinner;
    private DateTime deferredMealExpires = DateTime.MinValue;
    private bool mealSnoozeActive, mealSnoozeIsDinner;
    private DateTime mealSnoozeUntil = DateTime.MinValue;
    private AppContextKind lastSeenAppContext = AppContextKind.None;
    private string lastSeenAppName = "";
    private double designCadUnsavedSeconds;
    private double designCadAwaySeconds;

    public PetWindow()
    {
        Title = "星期三的键盘";
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        Topmost = settings.OnTop;
        ShowActivated = false;
        ShowInTaskbar = false;
        Focusable = false;
        Content = stage;
        stage.ClipToBounds = true;
        stage.Children.Add(cat);
        cat.LabelsEnabled = settings.Labels;
        cat.PasswordModeEnabled = settings.PasswordMode;
        cat.IdleMinutes = settings.IdleMinutes;
        cat.TodayKeyCount = settings.TodayKeyCount;
        cat.TodayBurstCount = settings.TodayBurstCount;
        cat.Cat = settings.Cat;
        ApplyStoredCustomSkin();
        cat.Keyboard = settings.Keyboard;
        cat.Mouse = settings.Mouse;
        cat.Gamepad = settings.Gamepad;
        cat.SetGamepadMode(settings.Mode);
        GamepadInput.Start(cat);
        DualSenseInput.OnDualSenseConnected = delegate
        {
            settings.Gamepad = cat.Gamepad = GamepadStyle.PS5;
            cat.InvalidateVisual();
            Save();
            if (settingsWindow != null && settingsWindow.IsVisible) settingsWindow.SyncFromState();
        };
        DualSenseInput.Start(cat);
        PasswordMonitor.Start();
        HotConfigManager.Start();
        HolidayManager.Start();
        RefreshTodayHolidayOutfit(DateTime.Now);
        afternoonCheckMinuteOffset = uiRandom.Next(0, 16);
        if (settings.ContextInteraction) ActivityMonitor.Start();
        UpdateManager.CleanupLeftovers();
        ApplySize();
        icon = Drawing.Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);
        tray.Icon = icon;
        tray.Text = "星期三的键盘 · 点击打开设置";
        tray.ContextMenuStrip = menu;
        tray.MouseClick += delegate(object sender, Forms.MouseEventArgs e)
        {
            if (e.Button == Forms.MouseButtons.Left) OpenSettings(null, false);
        };
        tray.DoubleClick += delegate { Reveal(); OpenSettings(null, false); };
        tray.BalloonTipClicked += delegate { Reveal(); OpenSettings(4, false); };
        menu.Font = new Drawing.Font("Microsoft YaHei UI", 9f);
        menu.Opening += BuildMenu;
        menu.Closed += delegate { menuOpen = false; };
        MouseLeftButtonDown += BeginDrag;
        MouseMove += ContinueDrag;
        MouseLeftButtonUp += delegate { EndDrag(true); };
        LostMouseCapture += delegate { if (holdingForDrag || dragging) EndDrag(false); };
        MouseLeave += delegate
        {
            if (!dragging && !holdingForDrag)
            {
                cat.SetDragVisual(false, 0, false);
                if (Cursor != Cursors.Arrow) Cursor = Cursors.Arrow;
            }
        };
        MouseRightButtonUp += delegate(object sender, MouseButtonEventArgs e)
        {
            OpenSettings(null, true); e.Handled = true;
        };
        Cursor = Cursors.Arrow;
        watchdogTimer.Tick += delegate
        {
            if (IsVisible) UpdateFrameLoop();
            else TickHiddenWatchdog();
        };
        IsVisibleChanged += delegate { UpdateFrameLoop(); };
        Closed += delegate { CleanUp(); };
    }

    private void ApplyStoredCustomSkin()
    {
        if (string.IsNullOrEmpty(settings.CustomSkinId))
        {
            cat.CustomSkinV2 = null;
            cat.CustomSkin = null;
            return;
        }
        CatSkinV2Data foundV2 = SkinV2Store.FindById(settings.CustomSkinId);
        if (foundV2 != null)
        {
            cat.CustomSkinV2 = new CompiledSkinV2(foundV2);
            cat.CustomSkin = null;
        }
        else
        {
            // Legacy v1 .catskin files are left untouched on disk; gracefully fall back to Wednesday.
            settings.Cat = cat.Cat = CatStyle.Wednesday;
            settings.CustomSkinId = "";
            cat.CustomSkinV2 = null;
            cat.CustomSkin = null;
            if (!settings.SeenWorkshopV2Notice)
            {
                settings.SeenWorkshopV2Notice = true;
                pendingWorkshopV2MigrationNotice = true;
            }
            settings.Save();
        }
    }

    protected override void OnSourceInitialized(EventArgs args)
    {
        base.OnSourceInitialized(args);
        hwnd = new WindowInteropHelper(this).Handle;
        source = HwndSource.FromHwnd(hwnd);
        source.AddHook(Messages);
        ApplyStyle();
        inputBuffer = Marshal.AllocHGlobal(128);
        tray.Visible = true;
        try { WindowsInput.Listen(hwnd, true); listening = true; }
        catch (Win32Exception e)
        {
            tray.ShowBalloonTip(4500, Title, "键鼠输入监听未能启动。请退出后重开。\n" + e.Message, Forms.ToolTipIcon.Warning);
        }
        if (Preferences.Finite(settings.X) && Preferences.Finite(settings.Y))
        {
            Left = settings.X; Top = settings.Y;
            if (!InView()) DockToCorner();
        }
        else DockToCorner();
        UpdateFrameLoop();
        if (settings.AutoCheckUpdate) StartBackgroundUpdateCheck();
        if (pendingWorkshopV2MigrationNotice)
        {
            pendingWorkshopV2MigrationNotice = false;
            DispatcherTimer migTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1500) };
            migTimer.Tick += delegate
            {
                migTimer.Stop();
                if (disposed || bubbleUpdateBusy) return;
                SpeechBubbleWindow b = EnsureBubble();
                b.ShowBubble(
                    BubbleBadgeKind.Palette, 0xE69219u,
                    "皮肤工坊已升级 2.0！",
                    "旧版皮肤文件已保留不删，已切回星期三；点击可打开全新独立大窗重新定制~",
                    12.0,
                    "打开工坊 2.0", delegate { OpenWorkshopV2Window(null); },
                    null, null, null, false);
                PositionBubbleNearCat();
            };
            migTimer.Start();
        }
        string seenVer = (settings.LastSeenReleaseNotesVersion ?? "").Trim();
        if (!string.Equals(seenVer, UpgradeV2Window.ReleaseVersionId, StringComparison.Ordinal))
        {
            bool isBrandNew = string.IsNullOrEmpty(seenVer) && double.IsNaN(settings.X);
            settings.LastSeenReleaseNotesVersion = UpgradeV2Window.ReleaseVersionId;
            Save();
            DispatcherTimer introTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(850) };
            introTimer.Tick += delegate
            {
                introTimer.Stop();
                if (disposed) return;
                if (isBrandNew) ShowWhatsNew();
                else ShowUpgradeV2Spotlight();
            };
            introTimer.Start();
        }
    }

    private void RefreshTodayHolidayOutfit(DateTime nowLocal)
    {
        if (debugHolidayOverride.HasValue)
        {
            if (cat.ActiveHolidayOutfit != debugHolidayOverride.Value)
            {
                cat.ActiveHolidayOutfit = debugHolidayOverride.Value;
                cat.InvalidateVisual();
            }
            return;
        }
        string slot = nowLocal.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            + (HolidayManager.IsEvePreviewTime(nowLocal) ? ":EVE" : ":DAY");
        if (lastHolidayOutfitDate == slot) return;
        lastHolidayOutfitDate = slot;
        HolidayOutfitKind next = HolidayManager.GetActiveHolidayOutfit(nowLocal);
        if (cat.ActiveHolidayOutfit != next)
        {
            cat.ActiveHolidayOutfit = next;
            cat.InvalidateVisual();
        }
    }

    private void StartBackgroundUpdateCheck(int delayMs = 4500)
    {
        if (updateCheckInFlight || disposed) return;
        updateCheckInFlight = true;
        lastUpdateCheckUtc = DateTime.UtcNow;
        ThreadPool.QueueUserWorkItem(delegate
        {
            try
            {
                if (delayMs > 0) Thread.Sleep(delayMs);
                if (disposed) return;
                UpdateManager.CheckResult res = UpdateManager.CheckLatest();
                if (disposed || res == null || !string.IsNullOrEmpty(res.Error) || !res.HasUpdate) return;

                string releaseKey = (res.LatestVersion ?? "") + ":" + (res.RemoteCommitSha ?? "");

                if (res.IsHotfix)
                {
                    if (string.Equals(stagedHotfixKey, releaseKey, StringComparison.Ordinal))
                        return;
                    Action launchNow, launchOnExit;
                    string hotErr = UpdateManager.DownloadHotfixAndStage(res, null, out launchNow, out launchOnExit);
                    if (string.IsNullOrEmpty(hotErr) && launchNow != null)
                    {
                        Dispatcher.BeginInvoke(new Action(delegate
                        {
                            if (disposed) return;
                            pendingUpdate = res;
                            pendingHotfixNow = launchNow;
                            pendingHotfixOnExit = launchOnExit;
                            stagedHotfixKey = releaseKey;
                            if (settingsWindow != null) settingsWindow.NotifyUpdateAvailable(res);
                            if (string.Equals(lastNotifiedUpdateKey, releaseKey, StringComparison.Ordinal)) return;
                            lastNotifiedUpdateKey = releaseKey;
                            if (IsVisible && !PasswordMonitor.IsPasswordFocused)
                            {
                                SpeechBubbleWindow b = EnsureBubble();
                                b.ShowBubble(
                                    BubbleBadgeKind.Hotfix, 0x16A34Au,
                                    "已在后台静默热更至 v" + res.LatestDisplayVersion,
                                    "点「立即生效」秒速重启；或在你离开空闲 / 退出时无感自动生效喵~",
                                    22.0,
                                    "立即生效", delegate
                                    {
                                        pendingHotfixNow = null;
                                        pendingHotfixOnExit = null;
                                        launchNow();
                                        Close();
                                    },
                                    "下次再说", null, null, false);
                                PositionBubbleNearCat();
                            }
                        }));
                        return;
                    }
                }

                Dispatcher.BeginInvoke(new Action(delegate
                {
                    if (disposed) return;
                    pendingUpdate = res;
                    if (settingsWindow != null) settingsWindow.NotifyUpdateAvailable(res);
                    if (string.Equals(lastNotifiedUpdateKey, releaseKey, StringComparison.Ordinal)) return;
                    lastNotifiedUpdateKey = releaseKey;
                    ShowStartupUpdateBubble(res);
                }));
            }
            finally
            {
                updateCheckInFlight = false;
            }
        });
    }

    private void ShowStartupUpdateBubble(UpdateManager.CheckResult res)
    {
        if (disposed || res == null) return;
        ActivitySnapshot cur = settings.ContextInteraction ? ActivityMonitor.Current : ActivitySnapshot.Empty;
        bool quiet = !IsVisible || PasswordMonitor.IsPasswordFocused
            || cur.Context == AppContextKind.Meeting || cur.Context == AppContextKind.Gaming;
        if (quiet)
        {
            try
            {
                tray.ShowBalloonTip(5500,
                    "发现新版本 v" + res.LatestVersion,
                    "已从 " + res.SourceName + " 检测到正式版更新，点击此通知打开设置一键升级",
                    Forms.ToolTipIcon.Info);
            }
            catch (Exception) { }
            return;
        }

        SpeechBubbleWindow b = EnsureBubble();
        b.ShowBubble(
            BubbleBadgeKind.Update, 0xE69219u,
            "发现新版本 v" + res.LatestVersion + " 啦~",
            "已从 " + res.SourceName + " 就绪，点「立即更新」一键下载安装喵",
            24.0,
            "立即更新", delegate { StartBubbleUpdateDownload(res); },
            "稍后提醒", null, null, true);
        PositionBubbleNearCat();
    }

    private void StartBubbleUpdateDownload(UpdateManager.CheckResult res)
    {
        if (disposed || res == null || bubbleUpdateBusy) return;
        bubbleUpdateBusy = true;
        SpeechBubbleWindow b = EnsureBubble();
        string label = res.IsHotfix ? res.LatestDisplayVersion : res.LatestVersion;
        b.ShowProgress(BubbleBadgeKind.Update, 0xE69219u, "正在更新至 v" + label, 0, "正在连接 " + res.SourceName + "…");
        PositionBubbleNearCat();

        ThreadPool.QueueUserWorkItem(delegate
        {
            Action launchUpdater;
            string err = UpdateManager.DownloadAndPrepareInstall(res, delegate(int pct)
            {
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    if (!disposed && bubbleWindow != null && bubbleWindow.IsInProgress)
                        bubbleWindow.UpdateProgress(pct, "正在下载更新包…");
                }));
            }, out launchUpdater);

            Dispatcher.BeginInvoke(new Action(delegate
            {
                if (disposed) return;
                if (!string.IsNullOrEmpty(err) || launchUpdater == null)
                {
                    bubbleUpdateBusy = false;
                    SpeechBubbleWindow bw = EnsureBubble();
                    bw.ShowBubble(
                        BubbleBadgeKind.Update, 0xD9534Fu,
                        "自动更新遇到一点小阻碍",
                        string.IsNullOrEmpty(err) ? "更新准备失败，可前往发布页手动下载" : err,
                        14.0,
                        "前往发布页", delegate { UpdateManager.OpenReleasePage(res.ReleaseUrl); },
                        "稍后再试", null, null, false);
                    PositionBubbleNearCat();
                    return;
                }

                if (bubbleWindow != null)
                    bubbleWindow.UpdateProgress(100, "下载完成，正在安装并重启小猫…");
                DispatcherTimer restartDelay = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(380) };
                restartDelay.Tick += delegate
                {
                    restartDelay.Stop();
                    if (disposed) return;
                    pendingHotfixNow = null;
                    pendingHotfixOnExit = null;
                    launchUpdater();
                    Close();
                };
                restartDelay.Start();
            }));
        });
    }

    private IntPtr Messages(IntPtr window, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == 0xFF && listening && inputBuffer != IntPtr.Zero)
        {
            if (WindowsInput.CheckBossHotkey(lParam, inputBuffer))
            {
                ToggleUserVisibility();
                handled = true;
                return IntPtr.Zero;
            }
            if (whatsNewWindow != null && whatsNewWindow.IsVisible && whatsNewWindow.IsLiveTryStep)
            {
                WindowsInput.Process(lParam, inputBuffer, whatsNewWindow.PreviewScene, clock.Elapsed.TotalSeconds);
                whatsNewWindow.NotifyUserKeyStrike();
            }
            if (IsVisible && !menuOpen)
            {
                WindowsInput.Process(lParam, inputBuffer, cat, clock.Elapsed.TotalSeconds);
                forceNextFrame = true;
            }
        }
        if (msg == 0x21) { handled = true; return new IntPtr(3); } // MA_NOACTIVATE
        if (msg == 0x7E) Dispatcher.BeginInvoke(new Action(delegate
        {
            cursorMonitor = Drawing.Rectangle.Empty;
            if (!InView()) DockToCorner();
        }));
        return IntPtr.Zero;
    }

    private void ApplyStyle()
    {
        ApplyStyle(settings.ClickThrough);
    }

    private void ApplyStyle(bool effectiveClickThrough)
    {
        if (hwnd == IntPtr.Zero) return;
        appliedClickThrough = effectiveClickThrough;
        int style = WindowsInput.GetWindowLong(hwnd, -20) | 0x08000000 | 0x80;
        style = effectiveClickThrough ? style | 0x20 : style & ~0x20;
        WindowsInput.SetWindowLong(hwnd, -20, style);
        if (effectiveClickThrough)
        {
            if (holdingForDrag || dragging) EndDrag(false);
            cat.SetDragVisual(false, 0, false);
            Cursor = Cursors.Arrow;
        }
    }

    private void UpdateFrameLoop()
    {
        bool active = IsVisible && hwnd != IntPtr.Zero && !disposed;
        if (active && !renderSubscribed)
        {
            lastRenderTime = TimeSpan.MinValue;
            lastTickAt = -1.0;
            CompositionTarget.Rendering += OnRendering;
            renderSubscribed = true;
        }
        else if (!active && renderSubscribed)
        {
            CompositionTarget.Rendering -= OnRendering;
            renderSubscribed = false;
        }
        bool needWatchdog = !IsVisible && hwnd != IntPtr.Zero && !disposed && !userHidden && settings.AutoHideFullscreen;
        if (needWatchdog)
        {
            if (!watchdogTimer.IsEnabled) watchdogTimer.Start();
        }
        else if (watchdogTimer.IsEnabled)
        {
            watchdogTimer.Stop();
        }
    }

    private void OnRendering(object sender, EventArgs e)
    {
        RenderingEventArgs args = e as RenderingEventArgs;
        if (args != null)
        {
            if (args.RenderingTime == lastRenderTime) return;
            lastRenderTime = args.RenderingTime;
        }
        // Pause layered-window redraws while dragging/resizing Settings or Workshop windows for OS-native smoothness.
        if (CreamUi.IsAnyChromeWindowMoving) return;

        double now = clock.Elapsed.TotalSeconds;
        bool needHigh = dragging || holdingForDrag || IsMouseOver || cat.NeedsHighFrameRate(now);
        double minInterval = needHigh ? (1.0 / 60.0) : (1.0 / 28.0);
        if (!forceNextFrame && lastTickAt >= 0.0 && (now - lastTickAt) < (minInterval - 0.0015))
            return;
        forceNextFrame = false;
        lastTickAt = now;
        Tick();
    }

    private void ToggleUserVisibility()
    {
        if (userHidden || !IsVisible)
        {
            userHidden = false;
            fullscreenHidden = false;
            Reveal();
        }
        else
        {
            userHidden = true;
            fullscreenHidden = false;
            Hide();
            cat.ClearLabels();
            if (bubbleWindow != null && bubbleWindow.IsVisible) bubbleWindow.DismissNow(false);
            UpdateFrameLoop();
        }
        if (settingsWindow != null && settingsWindow.IsVisible) settingsWindow.SyncFromState();
    }

    private void TickHiddenWatchdog()
    {
        if (disposed || userHidden || !settings.AutoHideFullscreen || hwnd == IntPtr.Zero) return;
        bool settingsOpen = settingsWindow != null && settingsWindow.IsVisible;
        bool guideOpen = (whatsNewWindow != null && whatsNewWindow.IsVisible)
            || (upgradeV2Window != null && upgradeV2Window.IsVisible);
        bool fs = !menuOpen && !settingsOpen && !guideOpen && WindowsInput.IsOtherAppFullscreen(hwnd);
        if (!fs && fullscreenHidden)
        {
            fullscreenHidden = false;
            Reveal();
        }
    }

    private void SyncStatsToSettings()
    {
        string today = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (settings.StatsDate != today)
        {
            settings.StatsDate = today;
            settings.TodayKeyCount = cat.TodayKeyCount = 0;
            settings.TodayBurstCount = cat.TodayBurstCount = 0;
        }
        else
        {
            settings.TodayKeyCount = cat.TodayKeyCount;
            settings.TodayBurstCount = cat.TodayBurstCount;
        }
    }

    private void ApplySize()
    {
        double s = settings.Scale;
        Width = 306 * s; Height = (284 + DeskLayout.Forward) * s;
        cat.Width = 480 * s; cat.Height = 320 * s;
        Canvas.SetLeft(cat, -75 * s); Canvas.SetTop(cat, -9 * s);
    }

    private void Tick()
    {
        WindowsInput.ScreenPoint screen;
        double now = clock.Elapsed.TotalSeconds;
        bool leftDown = WindowsInput.GetAsyncKeyState(1) < 0;
        bool rightDown = WindowsInput.GetAsyncKeyState(2) < 0;
        if (designCadUnsavedSeconds > 0 && WindowsInput.GetAsyncKeyState(0x11) < 0 && WindowsInput.GetAsyncKeyState(0x53) < 0)
            designCadUnsavedSeconds = 0.0;

        // Hold Alt in click-through mode to temporarily grab/drag or right-click the pet
        bool altHeld = settings.ClickThrough && WindowsInput.GetAsyncKeyState(0x12) < 0;
        bool desiredThrough = settings.ClickThrough && !altHeld && !dragging && !menuOpen;
        if (desiredThrough != appliedClickThrough)
            ApplyStyle(desiredThrough);

        // Optional fullscreen auto-hide (pauses when settings/guide/menu is open)
        if (hwnd != IntPtr.Zero && !userHidden && settings.AutoHideFullscreen && now - lastFsCheck >= 0.45)
        {
            lastFsCheck = now;
            bool settingsOpen = settingsWindow != null && settingsWindow.IsVisible;
            bool guideOpen = (whatsNewWindow != null && whatsNewWindow.IsVisible)
                || (upgradeV2Window != null && upgradeV2Window.IsVisible);
            bool fs = !menuOpen && !settingsOpen && !guideOpen && WindowsInput.IsOtherAppFullscreen(hwnd);
            if (fs && !fullscreenHidden)
            {
                fullscreenHidden = true;
                Hide();
                cat.ClearLabels();
                if (bubbleWindow != null && bubbleWindow.IsVisible) bubbleWindow.DismissNow(false);
                UpdateFrameLoop();
                return;
            }
        }

        double holdProgress = 0.0;
        if (holdingForDrag && !dragging)
        {
            if (!leftDown)
            {
                EndDrag(false);
            }
            else
            {
                double elapsed = now - pressStartAt;
                holdProgress = Math.Max(0.0, Math.Min(1.0, elapsed / LongPressDragSeconds));
                if (elapsed >= LongPressDragSeconds)
                {
                    holdingForDrag = false;
                    dragging = true;
                    dragStart = CursorInDips();
                    dragOrigin = new Point(Left, Top);
                }
            }
        }
        else if (dragging && !leftDown)
        {
            EndDrag(false);
        }

        if (IsMouseOver) lastPetMouseOverAt = now;
        bool petGrace = cat.CurrentPetZone != PetZone.None && (now - lastPetMouseOverAt) < 0.08;
        bool allowHand = !appliedClickThrough && IsVisible && (IsMouseOver || dragging || holdingForDrag || petGrace);
        cat.SetDragVisual(allowHand, dragging ? 1.0 : holdProgress, dragging);

        if (WindowsInput.GetCursorPos(out screen))
        {
            Point p = cat.PointFromScreen(new Point(screen.X, screen.Y));
            if (!cursorMonitor.Contains(screen.X, screen.Y))
                cursorMonitor = Forms.Screen.FromPoint(new Drawing.Point(screen.X, screen.Y)).Bounds;
            Vector onMonitor = new Vector(
                2.0 * (screen.X - cursorMonitor.Left) / Math.Max(1, cursorMonitor.Width - 1) - 1,
                2.0 * (screen.Y - cursorMonitor.Top) / Math.Max(1, cursorMonitor.Height - 1) - 1);
            cat.Pointer(new Point(p.X / settings.Scale, p.Y / settings.Scale), leftDown, rightDown, now, onMonitor);
        }
        cat.SetPasswordFocused(PasswordMonitor.IsPasswordFocused);
        ActivitySnapshot snap = settings.ContextInteraction ? ActivityMonitor.Current : ActivitySnapshot.Empty;
        cat.ApplyActivitySnapshot(snap,
            settings.ContextInteraction && settings.MusicInteraction,
            settings.ContextInteraction && settings.VideoInteraction,
            settings.ContextInteraction && settings.AppInteraction);
        cat.Advance(now);

        if (now - lastContextCheckAt >= 1.0)
        {
            lastContextCheckAt = now;
            SyncStatsToSettings();
            if (settingsWindow != null && settingsWindow.IsVisible)
                settingsWindow.UpdateDailyStats(settings.TodayKeyCount, settings.TodayBurstCount);
            UpdateContextAndReminders(now, snap);
        }
        if (now - lastStatsSave >= 30.0)
        {
            lastStatsSave = now;
            SyncStatsToSettings();
            Save();
        }
        if (bubbleWindow != null && bubbleWindow.IsVisible)
        {
            PositionBubbleNearCat();
        }

        Cursor desired = (!appliedClickThrough && cat.IsPetHandVisible) ? Cursors.None : Cursors.Arrow;
        if (Cursor != desired) Cursor = desired;
    }

    private string FormatLiveContextStatus()
    {
        if (!settings.ContextInteraction) return "当前识别：实时场景互动已关闭";
        ActivitySnapshot s = ActivityMonitor.Current;
        string status = s != null && !string.IsNullOrEmpty(s.StatusText) ? s.StatusText : "待机陪伴";
        if (settings.BreakReminderMinutes > 0)
        {
            int mins = (int)(continuousUsageSeconds / 60.0);
            return "当前识别：" + status + " · 已连续使用 " + mins + " 分钟";
        }
        return "当前识别：" + status;
    }

    private void UpdateContextAndReminders(double now, ActivitySnapshot snap)
    {
        DateTime nowUtc = DateTime.UtcNow;
        double wallGap = (nowUtc - lastContextCheckUtc).TotalSeconds;
        lastContextCheckUtc = nowUtc;

        bool quietMode = PasswordMonitor.IsPasswordFocused
            || snap.Context == AppContextKind.Meeting
            || snap.Context == AppContextKind.Gaming;

        if (quietMode && bubbleWindow != null && bubbleWindow.IsShowing && !bubbleWindow.IsInProgress)
        {
            bubbleWindow.DismissNow(false);
            cat.ClearReminderPose();
        }

        // 1. Update continuous active computer usage timer (resets after 5 min idle or sleep/lock)
        if (wallGap > 120.0 || (now - cat.LastActivityTime) >= 300.0)
        {
            continuousUsageSeconds = 0.0;
            deferredBreakReminder = false;
            breakSnoozeUntil = DateTime.MinValue;
        }
        else if (wallGap > 0)
        {
            continuousUsageSeconds += Math.Min(5.0, wallGap);
        }

        if (settingsWindow != null && settingsWindow.IsVisible)
        {
            settingsWindow.UpdateLiveContextStatus(FormatLiveContextStatus());
        }

        DateTime nowLocal = DateTime.Now;
        string todayStr = nowLocal.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        RefreshTodayHolidayOutfit(nowLocal);
        HolidayManager.CheckPeriodicRefresh(nowLocal);

        // Daily afternoon background update catch-up (14:30 + 0~15 min jitter) for long-running / never-reboot PCs.
        if (settings.AutoCheckUpdate && !updateCheckInFlight && !bubbleUpdateBusy && lastAfternoonCheckDate != todayStr)
        {
            DateTime afternoonTarget = new DateTime(nowLocal.Year, nowLocal.Month, nowLocal.Day, 14, 30, 0)
                .AddMinutes(afternoonCheckMinuteOffset);
            if (nowLocal >= afternoonTarget)
            {
                lastAfternoonCheckDate = todayStr;
                if ((nowUtc - lastUpdateCheckUtc).TotalHours >= 2.0)
                {
                    DebugLog.Write("UPD", "Daily afternoon scheduled update check triggered");
                    StartBackgroundUpdateCheck(0);
                }
            }
        }

        // If a hotfix was already downloaded & staged, silently swap and restart once the user is away/idle >= 10 min
        // with no dialogs/bubbles open and not in meeting/gaming/password/hidden mode.
        if (pendingHotfixNow != null && !bubbleUpdateBusy && !userHidden && !quietMode && IsVisible
            && (now - cat.LastActivityTime) >= 600.0
            && (settingsWindow == null || !settingsWindow.IsVisible)
            && (debugWindow == null || !debugWindow.IsVisible)
            && (whatsNewWindow == null || !whatsNewWindow.IsVisible)
            && (upgradeV2Window == null || !upgradeV2Window.IsVisible)
            && (bubbleWindow == null || !bubbleWindow.IsShowing))
        {
            DebugLog.Write("UPD", "User idle >= 10m with staged hotfix -> applying silently");
            Action applyHotfix = pendingHotfixNow;
            pendingHotfixNow = null;
            pendingHotfixOnExit = null;
            applyHotfix();
            Close();
            return;
        }

        if (!IsVisible) return;

        // 2. Mealtime reminder check (lunch & dinner, deferred cleanly during meetings/fullscreen gaming)
        if (settings.ContextInteraction && settings.MealReminder)
        {
            if (mealSnoozeActive && nowLocal >= mealSnoozeUntil)
            {
                if (!quietMode && !cat.IsReminderActive)
                {
                    mealSnoozeActive = false;
                    ShowMealReminder(mealSnoozeIsDinner, false);
                    return;
                }
            }
            if (deferredMealActive)
            {
                if (nowLocal > deferredMealExpires)
                {
                    deferredMealActive = false;
                }
                else if (!quietMode && !cat.IsReminderActive)
                {
                    bool isDin = deferredMealIsDinner;
                    deferredMealActive = false;
                    ShowMealReminder(isDin, false);
                    return;
                }
            }
            if (CheckMealSlotDue(nowLocal, todayStr, false, settings.LunchTime, settings.LastLunchDate, quietMode)) return;
            if (CheckMealSlotDue(nowLocal, todayStr, true, settings.DinnerTime, settings.LastDinnerDate, quietMode)) return;
        }

        // 3. Continuous-usage hydration / stretch break reminder
        if (settings.ContextInteraction && settings.BreakReminderMinutes > 0)
        {
            bool snoozeDue = breakSnoozeUntil != DateTime.MinValue && nowLocal >= breakSnoozeUntil;
            bool thresholdHit = breakSnoozeUntil == DateTime.MinValue && continuousUsageSeconds >= settings.BreakReminderMinutes * 60.0;
            if (snoozeDue || thresholdHit || deferredBreakReminder)
            {
                if (quietMode || cat.IsReminderActive)
                {
                    deferredBreakReminder = true;
                }
                else
                {
                    deferredBreakReminder = false;
                    breakSnoozeUntil = DateTime.MinValue;
                    bool drinkWater = nextBreakIsWater;
                    nextBreakIsWater = !nextBreakIsWater;
                    ShowBreakReminder(drinkWater, false);
                    return;
                }
            }
        }

        // 3.5. Chinese holiday eve reminder, makeup workday eve reminder (17:30+), and festival-day greeting bubble.
        // Delay slightly after startup so update bubbles or What's New finish first without clashing.
        if (now >= 12.0 && !quietMode && !cat.IsReminderActive && (bubbleWindow == null || !bubbleWindow.IsShowing))
        {
            HolidayManager.ReminderNotice greet = HolidayManager.CheckTodayFestivalGreeting(nowLocal, settings.LastFestivalGreetKey);
            if (greet != null)
            {
                settings.LastFestivalGreetKey = greet.Key;
                Save();
                ShowHolidayNoticeBubble(greet, 18.0);
                return;
            }
            HolidayManager.ReminderNotice holEve = HolidayManager.CheckHolidayEveReminder(nowLocal, settings.LastHolidayRemindKey);
            if (holEve != null)
            {
                settings.LastHolidayRemindKey = holEve.Key;
                Save();
                ShowHolidayNoticeBubble(holEve, 22.0);
                return;
            }
            HolidayManager.ReminderNotice workEve = HolidayManager.CheckMakeupWorkdayEveReminder(nowLocal, settings.LastWorkdayRemindDate);
            if (workEve != null)
            {
                settings.LastWorkdayRemindDate = workEve.Key;
                Save();
                ShowHolidayNoticeBubble(workEve, 20.0);
                return;
            }
        }

        // 4. Warm + witty short context toast when entering AI / WorkBuddy / Design / CAD / Coding / Office apps
        //    (5-min per-app cooldown) plus a gentle 25-min Ctrl+S save nudge for Design / CAD / Office docs.
        bool isOfficeDoc = snap.Context == AppContextKind.Office
            && (snap.OfficeApp == OfficeAppKind.Word
                || snap.OfficeApp == OfficeAppKind.Excel
                || snap.OfficeApp == OfficeAppKind.PowerPoint
                || snap.OfficeApp == OfficeAppKind.Wps
                || snap.OfficeApp == OfficeAppKind.XMind);
        bool inDesignOrCad = snap.Context == AppContextKind.CreativeDesign
            || snap.Context == AppContextKind.EngineeringCad
            || isOfficeDoc;
        if (settings.ContextInteraction && settings.AppInteraction && inDesignOrCad)
        {
            designCadAwaySeconds = 0.0;
            if (wallGap > 120.0 || (now - cat.LastActivityTime) >= 300.0)
            {
                designCadUnsavedSeconds = 0.0;
            }
            else if (wallGap > 0 && (now - cat.LastActivityTime) < 120.0)
            {
                designCadUnsavedSeconds += Math.Min(5.0, wallGap);
            }
        }
        else if (designCadUnsavedSeconds > 0)
        {
            designCadAwaySeconds += Math.Min(5.0, Math.Max(0, wallGap));
            if (designCadAwaySeconds >= 120.0) designCadUnsavedSeconds = 0.0;
        }

        if (settings.ContextInteraction && settings.AppInteraction && !quietMode && !cat.IsReminderActive)
        {
            bool changed = snap.Context != lastSeenAppContext || snap.AppDisplayName != lastSeenAppName;
            lastSeenAppContext = snap.Context;
            lastSeenAppName = snap.AppDisplayName ?? "";
            bool isToastApp = snap.Context == AppContextKind.Claude
                || snap.Context == AppContextKind.WorkBuddy
                || snap.Context == AppContextKind.AiAssistant
                || snap.Context == AppContextKind.CreativeDesign
                || snap.Context == AppContextKind.EngineeringCad
                || snap.Context == AppContextKind.Coding
                || snap.Context == AppContextKind.Office;
            if (changed && isToastApp)
            {
                if (bubbleWindow == null || !bubbleWindow.IsShowing)
                {
                    string key = snap.Context.ToString() + ":" + lastSeenAppName;
                    DateTime prevAt;
                    if (!appToastCooldown.TryGetValue(key, out prevAt) || (nowUtc - prevAt).TotalSeconds >= 300.0)
                    {
                        appToastCooldown[key] = nowUtc;
                        ShowAppContextToast(snap.Context, snap.AiTool, lastSeenAppName, snap.CodingEditor, snap.OfficeApp);
                    }
                }
            }
            else if (inDesignOrCad && designCadUnsavedSeconds >= 1500.0)
            {
                if (bubbleWindow == null || !bubbleWindow.IsShowing)
                {
                    designCadUnsavedSeconds = 0.0;
                    ShowDesignCadSaveNudge(snap.Context, lastSeenAppName);
                }
            }
        }
        else
        {
            lastSeenAppContext = snap.Context;
            lastSeenAppName = snap.AppDisplayName ?? "";
        }
    }

    private void ShowHolidayNoticeBubble(HolidayManager.ReminderNotice notice, double durationSeconds)
    {
        if (notice == null || disposed) return;
        DebugLog.Write("HOL", "Bubble [" + notice.Badge + "] " + notice.Title + (string.IsNullOrEmpty(notice.Subtitle) ? "" : (" | " + notice.Subtitle)));
        SpeechBubbleWindow b = EnsureBubble();
        b.ShowBubble(
            notice.Badge, notice.AccentRgb,
            notice.Title, notice.Subtitle, durationSeconds,
            notice.ButtonText, delegate { cat.CelebrateReminderAccepted(Now); },
            null, null, null, false);
        PositionBubbleNearCat();
    }

    private bool CheckMealSlotDue(DateTime nowLocal, string todayStr, bool isDinner, string timeStr, string lastDoneDate, bool quietMode)
    {
        if (lastDoneDate == todayStr) return false;
        int h, m;
        if (!Preferences.TryParseHourMinute(timeStr, out h, out m)) return false;
        DateTime target = new DateTime(nowLocal.Year, nowLocal.Month, nowLocal.Day, h, m, 0);
        double diffMin = (nowLocal - target).TotalMinutes;
        if (diffMin < 0 || diffMin >= 15.0) return false;

        if (quietMode || cat.IsReminderActive)
        {
            deferredMealActive = true;
            deferredMealIsDinner = isDinner;
            deferredMealExpires = nowLocal.AddMinutes(60);
            return false;
        }
        ShowMealReminder(isDinner, false);
        return true;
    }

    private void MarkMealDoneToday(bool isDinner)
    {
        string todayStr = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (isDinner) settings.LastDinnerDate = todayStr;
        else settings.LastLunchDate = todayStr;
        Save();
    }

    private SpeechBubbleWindow EnsureBubble()
    {
        if (bubbleWindow == null) bubbleWindow = new SpeechBubbleWindow();
        return bubbleWindow;
    }

    private void PositionBubbleNearCat()
    {
        if (bubbleWindow == null || !bubbleWindow.IsVisible || source == null || source.CompositionTarget == null) return;
        Point headCanvas = cat.GetHeadCanvasPoint();
        Point headDip = new Point(Left + (-75.0 + headCanvas.X) * settings.Scale, Top + (-9.0 + headCanvas.Y) * settings.Scale);
        Point headDev = source.CompositionTarget.TransformToDevice.Transform(headDip);
        Forms.Screen scr = Forms.Screen.FromPoint(new Drawing.Point((int)headDev.X, (int)headDev.Y));
        Rect safe = SettingsSafeArea(scr, bubbleWindow);
        bubbleWindow.PositionNearCat(headDip, safe);
    }

    private void ShowMealReminder(bool isDinner, bool isPreview)
    {
        string custom = (settings.CustomMealText ?? "").Trim();
        string msg;
        if (!string.IsNullOrEmpty(custom))
        {
            msg = custom;
        }
        else
        {
            string[] pool = isDinner ? DinnerMessages : LunchMessages;
            msg = pool[uiRandom.Next(pool.Length)];
        }
        cat.TriggerMealReminder(Now, 300.0);
        SpeechBubbleWindow b = EnsureBubble();
        b.ShowBubble(
            BubbleBadgeKind.Meal, 0xEA9A24, msg, 20.0,
            "好的", delegate
            {
                if (!isPreview) MarkMealDoneToday(isDinner);
                mealSnoozeActive = false;
                cat.CelebrateReminderAccepted(Now);
            },
            "15分钟后", delegate
            {
                cat.ClearReminderPose();
                if (!isPreview)
                {
                    mealSnoozeActive = true;
                    mealSnoozeIsDinner = isDinner;
                    mealSnoozeUntil = DateTime.Now.AddMinutes(15);
                }
            },
            delegate
            {
                // 20s unclicked: gracefully fade away & mark delivered so it doesn't spam.
                cat.ClearReminderPose();
                if (!isPreview) MarkMealDoneToday(isDinner);
            });
        PositionBubbleNearCat();
    }

    private void ShowBreakReminder(bool drinkWater, bool isPreview)
    {
        string[] pool = drinkWater ? WaterMessages : StretchMessages;
        string msg = pool[uiRandom.Next(pool.Length)];
        if (!isPreview && settings.BreakReminderMinutes > 0)
        {
            int mins = Math.Max(settings.BreakReminderMinutes, (int)(continuousUsageSeconds / 60.0));
            msg = "已连续用电脑 " + mins + " 分钟，" + (drinkWater ? "喝口水润润嗓子吧~" : "跟我一起伸个懒腰活动下肩颈喵~");
        }
        cat.TriggerBreakReminder(drinkWater, Now, 300.0);
        SpeechBubbleWindow b = EnsureBubble();
        b.ShowBubble(
            drinkWater ? BubbleBadgeKind.Water : BubbleBadgeKind.Stretch,
            drinkWater ? 0x3A9EDBu : 0xE69528u,
            msg, 20.0,
            "好的", delegate
            {
                if (!isPreview)
                {
                    continuousUsageSeconds = 0.0;
                    breakSnoozeUntil = DateTime.MinValue;
                }
                cat.CelebrateReminderAccepted(Now);
            },
            "10分钟后", delegate
            {
                cat.ClearReminderPose();
                if (!isPreview)
                {
                    breakSnoozeUntil = DateTime.Now.AddMinutes(10);
                }
            },
            delegate
            {
                // 20s unclicked: gracefully fade away and start the next usage cycle.
                cat.ClearReminderPose();
                if (!isPreview)
                {
                    continuousUsageSeconds = 0.0;
                    breakSnoozeUntil = DateTime.MinValue;
                }
            });
        PositionBubbleNearCat();
    }

    private int aiPreviewCycleIndex;

    private void ShowAppContextToast(AppContextKind kind, AiToolKind aiTool, string appName,
                                     CodingEditorKind codingEditor = CodingEditorKind.None,
                                     OfficeAppKind officeApp = OfficeAppKind.None)
    {
        string name = string.IsNullOrEmpty(appName) ? "AI 助手" : appName;
        BubbleBadgeKind badge = BubbleBadgeKind.Spark;
        uint color = 0xD97757;
        string msg;

        if (kind == AppContextKind.Office)
        {
            badge = BubbleBadgeKind.Office;
            string[] lines;
            switch (officeApp)
            {
                case OfficeAppKind.Word:
                    color = 0x2B579A;
                    lines = new string[]
                    {
                        "Word 码字模式开启！小猫戴好金丝眼镜陪你写文档喵~",
                        "字字珠玑进行中，记得顺手 Ctrl+S 存个档防崩溃哦~",
                        "文档写累了就揉揉小猫，灵感马上回来喵！"
                    };
                    break;
                case OfficeAppKind.Excel:
                    color = 0x217346;
                    lines = new string[]
                    {
                        "Excel 表格大师上线！小猫祝你今天公式零报错喵~",
                        "拉表、透视、VLOOKUP 一气呵成，顺手按 Ctrl+S 哦~",
                        "这么多行数据辛苦啦，小猫在桌边陪你稳稳核对喵！"
                    };
                    break;
                case OfficeAppKind.PowerPoint:
                    color = 0xD24726;
                    lines = new string[]
                    {
                        "PPT 精雕细琢中！小猫祝你这版汇报一遍过喵~",
                        "配色排版拿捏住了，记得勤保存别让心血白费哦~",
                        "幻灯片灵感全开，今天讲演肯定全场叫好喵！"
                    };
                    break;
                case OfficeAppKind.Wps:
                    color = 0xE63946;
                    lines = new string[]
                    {
                        "WPS 办公搭子就位！小猫系好领带陪你高效搬砖喵~",
                        "文档表格稳步推进中，记得顺手 Ctrl+S 保存哦~",
                        "效率拉满喵！搞定这一份就能早点摸鱼休息啦~"
                    };
                    break;
                case OfficeAppKind.XMind:
                    color = 0xE84B3C;
                    lines = new string[]
                    {
                        "XMind 思维导图展开！小猫陪你把思路理得清清楚楚喵~",
                        "脑暴分支越画越清晰啦，记得顺手保存导图哦~",
                        "逻辑小能手上线！小猫歪着头跟你一起发散灵感喵~"
                    };
                    break;
                case OfficeAppKind.Mail:
                    color = 0x0078D4;
                    string mailLabel = string.IsNullOrEmpty(appName) ? "邮箱" : appName;
                    lines = new string[]
                    {
                        mailLabel + " 收发邮件中~ 寄出前记得确认一下附件有没有带喵！",
                        "小猫当你的贴身邮件小秘：重要收件人和附件再瞄一眼哦~",
                        "清完这一波邮件就轻松啦，小猫在旁边陪你稳稳处理喵！"
                    };
                    break;
                default:
                    color = 0x3B82F6;
                    string docLabel = string.IsNullOrEmpty(appName) ? "在线文档" : appName;
                    lines = new string[]
                    {
                        docLabel + " 专注记录中！小猫戴好眼镜陪你整理思路喵~",
                        "好记性不如烂笔头，小猫陪你把每一条要点都记牢喵！"
                    };
                    break;
            }
            msg = lines[uiRandom.Next(lines.Length)];
        }
        else if (kind == AppContextKind.Coding)
        {
            badge = BubbleBadgeKind.Code;
            string[] lines;
            switch (codingEditor)
            {
                case CodingEditorKind.VsCode:
                    color = 0x007ACC;
                    lines = new string[]
                    {
                        "VS Code 启动！小猫戴好眼镜陪你写代码，祝今天零 Bug 喵~",
                        "在 VS Code 专注敲代码中，记得顺手 Ctrl+S 存个档哦~",
                        "小猫已切到 VS Code 陪跑模式，今天思路拉满喵！"
                    };
                    break;
                case CodingEditorKind.VisualStudio:
                    color = 0x7B42BC;
                    lines = new string[]
                    {
                        "Visual Studio 火力全开！小猫帮你祈祷编译一次过喵~",
                        "戴上专注眼镜陪你写工程代码，顺手保存别忘了哦~"
                    };
                    break;
                case CodingEditorKind.Terminal:
                    color = 0x1F9D68;
                    lines = new string[]
                    {
                        "终端窗口已就绪，小猫帮你盯紧每一行命令输出喵~",
                        "命令行全速运转中，今天脚本肯定一遍跑通喵！"
                    };
                    break;
                default:
                    color = codingEditor == CodingEditorKind.JetBrains ? 0xFE6C4Eu : 0x3B82F6u;
                    string ideName = string.IsNullOrEmpty(appName) ? "编辑器" : appName;
                    lines = new string[]
                    {
                        "在 " + ideName + " 专注敲代码中，小猫戴好眼镜陪你一起肝喵~",
                        ideName + " 编码模式已上线，祝今天编译秒过、测试全绿喵！"
                    };
                    break;
            }
            msg = lines[uiRandom.Next(lines.Length)];
        }
        else if (kind == AppContextKind.WorkBuddy)
        {
            badge = BubbleBadgeKind.Spark;
            color = 0x0EB893;
            string[] lines = new string[]
            {
                name + " AI 办公搭子已就位，热咖啡给你备好啦~",
                "WorkBuddy 智能体开干！小猫戴好眼镜陪你稳稳交付喵~",
                "端着咖啡陪你冲，复杂任务交给 WorkBuddy 一起搞定喵！"
            };
            msg = lines[uiRandom.Next(lines.Length)];
        }
        else if (kind == AppContextKind.CreativeDesign)
        {
            badge = BubbleBadgeKind.Palette;
            color = 0xDE6C60;
            string[] lines = new string[]
            {
                name + " 开搞！小猫戴上贝雷帽当你的首席美术指导喵~",
                "灵感爆棚中！记得常按 Ctrl+S，图层可别忘命名呀~",
                "调色盘已摆好，这版配色绝对一遍过喵！"
            };
            msg = lines[uiRandom.Next(lines.Length)];
        }
        else if (kind == AppContextKind.EngineeringCad)
        {
            badge = BubbleBadgeKind.Blueprint;
            color = 0x3E84D6;
            string[] lines = new string[]
            {
                name + " 大师上线！安全帽戴稳，陪你严控每一毫米公差~",
                "蓝图和三角尺已就位，记得勤按 Ctrl+S 防崩溃喵！",
                "建模/画图辛苦啦，这波渲染和出图一定稳稳的喵~"
            };
            msg = lines[uiRandom.Next(lines.Length)];
        }
        else
        {
            if (aiTool == AiToolKind.None && kind == AppContextKind.Claude) aiTool = AiToolKind.Claude;
            string[] lines;
            switch (aiTool)
            {
                case AiToolKind.Claude:
                    color = 0xD97757;
                    lines = new string[]
                    {
                        "和 Claude 一起头脑风暴，小猫陪你想方案~",
                        "又在让 Claude 写代码了喵？等它写完我来验收！",
                        "Claude 深度思考中…小猫也歪头假装看懂了喵~"
                    };
                    break;
                case AiToolKind.Antigravity:
                    color = 0x5B7CFA;
                    lines = new string[]
                    {
                        "Antigravity 反重力起飞！小猫陪你丝滑推进项目喵~",
                        "AGY 全速运转中，小猫负责在桌边加油助威~",
                        "反重力引擎已点火，今天代码肯定一遍过喵！"
                    };
                    break;
                case AiToolKind.Codex:
                    color = 0x10A37F;
                    lines = new string[]
                    {
                        "Codex 终端全速编码中，小猫帮你盯着每一行改动喵~",
                        "把脏活累活交给 Codex，主人顺便活动下手腕呀~"
                    };
                    break;
                case AiToolKind.Cursor:
                    color = 0x2E3543;
                    lines = new string[]
                    {
                        "Cursor Tab 补全停不下来啦？小猫也想帮你按一下 Tab 喵~",
                        "和 Cursor 结对写代码中，这波重构一定超丝滑！"
                    };
                    break;
                case AiToolKind.Windsurf:
                    color = 0x09B6A2;
                    lines = new string[]
                    {
                        "Windsurf 乘风破浪写代码，小猫扶稳键盘一起冲浪喵~",
                        "Cascade 思路飞起，小猫在旁边陪你稳稳拿捏~"
                    };
                    break;
                case AiToolKind.Trae:
                    color = 0xFF3B5C;
                    lines = new string[]
                    {
                        "Trae 开发搭子上线！小猫戴好眼镜陪你丝滑冲刺喵~",
                        "有 Trae 帮忙，今天准点下班稳稳的喵！"
                    };
                    break;
                case AiToolKind.Qoder:
                    color = 0x2396F3;
                    lines = new string[]
                    {
                        "Qoder 工程助手已就位，复杂仓库一起稳稳拆解喵~",
                        "Qoder 正在梳理代码，小猫帮你守着键盘不添乱~"
                    };
                    break;
                case AiToolKind.ChatGPT:
                    color = 0x10A37F;
                    lines = new string[]
                    {
                        "又在和 ChatGPT 聊天找灵感啦？小猫也凑过来听听喵~",
                        "ChatGPT 疯狂输出中，记得顺手核对关键细节哦~"
                    };
                    break;
                case AiToolKind.Gemini:
                    color = 0x6B7CFF;
                    lines = new string[]
                    {
                        "Gemini 灵光一闪！多模态超能力上线，小猫围观学习中喵~",
                        "和 Gemini 一起探索新点子，今天灵感绝对爆棚~"
                    };
                    break;
                case AiToolKind.DeepSeek:
                    color = 0x4D6BFE;
                    lines = new string[]
                    {
                        "DeepSeek 深度推理启动！小猫托着下巴陪你等它想完喵~",
                        "看 DeepSeek 一步步推演，感觉小猫也要长脑子了喵！"
                    };
                    break;
                case AiToolKind.Kimi:
                    color = 0x1F8FE6;
                    lines = new string[]
                    {
                        "Kimi 正在一口气读完超长文档，小猫佩服得直眨眼喵~",
                        "长文总结交给 Kimi，主人正好放松一下眼睛吧~"
                    };
                    break;
                case AiToolKind.Doubao:
                    color = 0xF06454;
                    lines = new string[]
                    {
                        "和豆包聊天好轻松呀，小猫也在旁边竖起耳朵听着喵~",
                        "豆包随时待命，有什么奇思妙想尽管抛给它喵！"
                    };
                    break;
                case AiToolKind.Copilot:
                    color = 0x3A8CE0;
                    lines = new string[]
                    {
                        "Copilot 副驾驶已系好安全带，小猫当你的第二副驾喵~",
                        "和 Copilot 配合一路绿灯，代码补全默契满分！"
                    };
                    break;
                default:
                    color = 0x6E7CF2;
                    lines = new string[]
                    {
                        "和 " + name + " 结对干活中，小猫在旁边陪你~",
                        "又请 " + name + " 出马啦？让我戴上眼镜一起审审看喵！"
                    };
                    break;
            }
            msg = lines[uiRandom.Next(lines.Length)];
        }

        DebugLog.Write("BBL", "ContextToast kind=" + kind + " app=" + name + " -> " + msg);
        SpeechBubbleWindow b = EnsureBubble();
        b.ShowBubble(badge, color, msg, 4.5, null, null, null, null, null);
        PositionBubbleNearCat();
    }

    private void ShowDesignCadSaveNudge(AppContextKind kind, string appName)
    {
        string name = string.IsNullOrEmpty(appName)
            ? (kind == AppContextKind.EngineeringCad ? "工程软件" : (kind == AppContextKind.Office ? "办公文档" : "设计软件"))
            : appName;
        BubbleBadgeKind badge = kind == AppContextKind.EngineeringCad
            ? BubbleBadgeKind.Blueprint
            : (kind == AppContextKind.Office ? BubbleBadgeKind.Office : BubbleBadgeKind.Palette);
        uint color = kind == AppContextKind.EngineeringCad
            ? 0x3E84D6u
            : (kind == AppContextKind.Office ? 0x2B579Au : 0xDE6C60u);
        string[] lines = kind == AppContextKind.Office
            ? new string[]
            {
                "在 " + name + " 专注编辑 25 分钟啦，顺手按一下 Ctrl+S 存个档防丢失喵~",
                "小猫友情巡检：" + name + " 写得好认真，记得 Ctrl+S 保存一下哦~"
            }
            : new string[]
            {
                "在 " + name + " 专注 25 分钟啦，顺手按一下 Ctrl+S 保存防崩溃喵~",
                "小猫友情巡检：" + name + " 画得好认真，记得 Ctrl+S 存个档哦~"
            };
        SpeechBubbleWindow b = EnsureBubble();
        b.ShowBubble(badge, color, lines[uiRandom.Next(lines.Length)], 6.5, null, null, null, null, null);
        PositionBubbleNearCat();
    }

    private void HandleContextPreview(ContextPreviewKind kind)
    {
        Reveal();
        if (kind == ContextPreviewKind.Meal)
        {
            ShowMealReminder(DateTime.Now.Hour >= 15, true);
        }
        else if (kind == ContextPreviewKind.Hydrate)
        {
            ShowBreakReminder(true, true);
        }
        else if (kind == ContextPreviewKind.Ai)
        {
            AiToolKind[] cycle = new AiToolKind[]
            {
                AiToolKind.Claude, AiToolKind.Antigravity, AiToolKind.Cursor, AiToolKind.Gemini,
                AiToolKind.DeepSeek, AiToolKind.ChatGPT, AiToolKind.Kimi, AiToolKind.Doubao,
                AiToolKind.Codex, AiToolKind.Windsurf, AiToolKind.Trae, AiToolKind.Qoder, AiToolKind.Copilot
            };
            string[] names = new string[]
            {
                "Claude", "Antigravity", "Cursor", "Gemini",
                "DeepSeek", "ChatGPT", "Kimi", "豆包",
                "Codex", "Windsurf", "Trae", "Qoder", "Copilot"
            };
            int idx = aiPreviewCycleIndex % cycle.Length;
            aiPreviewCycleIndex++;
            AiToolKind picked = cycle[idx];
            cat.StartPreview(kind, Now, picked);
            ShowAppContextToast(picked == AiToolKind.Claude ? AppContextKind.Claude : AppContextKind.AiAssistant, picked, names[idx]);
        }
        else if (kind == ContextPreviewKind.Design)
        {
            cat.StartPreview(kind, Now);
            ShowAppContextToast(AppContextKind.CreativeDesign, AiToolKind.None, "Photoshop");
        }
        else if (kind == ContextPreviewKind.Cad)
        {
            cat.StartPreview(kind, Now);
            ShowAppContextToast(AppContextKind.EngineeringCad, AiToolKind.None, "AutoCAD");
        }
        else
        {
            if (bubbleWindow != null && bubbleWindow.IsVisible) bubbleWindow.DismissNow(false);
            cat.StartPreview(kind, Now);
        }
    }

    private Point CursorInDips()
    {
        var p = Forms.Cursor.Position;
        return source.CompositionTarget.TransformFromDevice.Transform(new Point(p.X, p.Y));
    }
    private void BeginDrag(object sender, MouseButtonEventArgs e)
    {
        if (settings.ClickThrough) return;
        pressStartAt = Now;
        pressStartDip = CursorInDips();
        dragOrigin = new Point(Left, Top);
        dragStart = null;
        holdingForDrag = true;
        dragging = false;
        CaptureMouse();
        e.Handled = true;
    }
    private void ContinueDrag(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed)
        {
            if (holdingForDrag || dragging) EndDrag(false);
            return;
        }
        if (dragging && dragStart.HasValue)
        {
            Vector delta = CursorInDips() - dragStart.Value;
            double nextLeft = dragOrigin.X + delta.X;
            double dx = nextLeft - Left;
            Left = nextLeft;
            Top = dragOrigin.Y + delta.Y;
            if (Math.Abs(dx) > 0.05) cat.NotifyDragMove(dx);
            return;
        }
        if (holdingForDrag)
        {
            Vector drift = CursorInDips() - pressStartDip;
            if (drift.Length > HoldCancelDistance)
            {
                // Moving rapidly before 0.35s cancels long-press drag so rubbing works naturally.
                holdingForDrag = false;
                if (IsMouseCaptured) ReleaseMouseCapture();
            }
        }
    }
    private void EndDrag(bool fromMouseUp)
    {
        bool wasDragging = dragging;
        bool wasHolding = holdingForDrag;
        double heldFor = Now - pressStartAt;
        holdingForDrag = false;
        dragging = false;
        dragStart = null;
        if (IsMouseCaptured) ReleaseMouseCapture();
        cat.SetDragVisual(!settings.ClickThrough && IsMouseOver, 0, false);
        if (wasDragging)
        {
            if (!InView()) DockToCorner();
            Save();
        }
        else if (fromMouseUp && wasHolding && heldFor < LongPressDragSeconds && cat.CurrentPetZone != PetZone.None)
        {
            cat.QuickPat(Now);
        }
    }
    private Rect LogicalArea(Drawing.Rectangle r)
    {
        var transform = source.CompositionTarget.TransformFromDevice;
        return new Rect(transform.Transform(new Point(r.Left, r.Top)), transform.Transform(new Point(r.Right, r.Bottom)));
    }
    private bool InView()
    {
        if (!Preferences.Finite(Left) || !Preferences.Finite(Top)) return false;
        var center = new Point(Left + Width * .45, Top + Height * .48);
        foreach (Forms.Screen screen in Forms.Screen.AllScreens)
            if (LogicalArea(screen.WorkingArea).Contains(center)) return true;
        return false;
    }
    private void DockToCorner()
    {
        Rect area = LogicalArea(Forms.Screen.PrimaryScreen.WorkingArea);
        Left = area.Right - Width - 16; Top = area.Bottom - Height - 12;
    }
    public void Reveal()
    {
        userHidden = false;
        fullscreenHidden = false;
        if (!IsVisible) Show();
        if (!InView()) DockToCorner();
        cat.InvalidateVisual();
        UpdateFrameLoop();
    }
    private void Save()
    {
        SyncStatsToSettings();
        settings.X = Left; settings.Y = Top; settings.Save();
    }
    private static Forms.ToolStripMenuItem Item(string text, bool selected, Action action)
    {
        var item = new Forms.ToolStripMenuItem(text) { Checked = selected };
        item.Click += delegate { action(); };
        return item;
    }
    private void OpenSettings(int? tabIndex, bool anchorToPet)
    {
        if (settingsWindow == null)
        {
            settingsWindow = new SettingsWindow(new SettingsWindow.Callbacks
            {
                GetCat = delegate { return settings.Cat; },
                SetCat = delegate(CatStyle next)
                {
                    settings.Cat = cat.Cat = next;
                    settings.CustomSkinId = "";
                    cat.CustomSkin = null;
                    cat.CustomSkinV2 = null;
                    cat.InvalidateVisual(); Save();
                },
                GetCustomSkinId = delegate { return settings.CustomSkinId; },
                ApplyCustomSkin = delegate(CatSkinData skin)
                {
                    if (skin == null)
                    {
                        settings.CustomSkinId = "";
                        cat.CustomSkin = null;
                        cat.CustomSkinV2 = null;
                    }
                    else
                    {
                        settings.CustomSkinId = skin.Id;
                        cat.CustomSkin = new CompiledSkin(skin);
                        cat.CustomSkinV2 = null;
                    }
                    cat.InvalidateVisual(); Save();
                },
                ApplyCustomSkinV2 = delegate(CatSkinV2Data skin)
                {
                    ApplySkinV2AndSave(skin);
                },
                OpenWorkshopV2 = delegate(CatSkinV2Data editSkin)
                {
                    OpenWorkshopV2Window(editSkin);
                },
                GetScale = delegate { return settings.Scale; },
                SetScale = delegate(double next)
                {
                    Point anchor = new Point(Left + Width, Top + Height);
                    settings.Scale = Math.Max(Preferences.MinPercent / 100.0, Math.Min(Preferences.MaxPercent / 100.0, next));
                    ApplySize();
                    Left = anchor.X - Width; Top = anchor.Y - Height;
                },
                CommitScale = delegate
                {
                    if (!InView()) DockToCorner();
                    Save();
                },
                GetKeyboard = delegate { return settings.Keyboard; },
                SetKeyboard = delegate(KeyboardStyle next)
                {
                    settings.Keyboard = cat.Keyboard = next;
                    cat.InvalidateVisual(); Save();
                },
                GetMouse = delegate { return settings.Mouse; },
                SetMouse = delegate(MouseStyle next)
                {
                    settings.Mouse = cat.Mouse = next;
                    cat.InvalidateVisual(); Save();
                },
                GetGamepadMode = delegate { return settings.Mode; },
                SetGamepadMode = delegate(GamepadMode next)
                {
                    settings.Mode = next;
                    cat.SetGamepadMode(next);
                    Save();
                },
                GetGamepad = delegate { return settings.Gamepad; },
                SetGamepad = delegate(GamepadStyle next)
                {
                    settings.Gamepad = cat.Gamepad = next;
                    cat.InvalidateVisual(); Save();
                },
                GetPasswordMode = delegate { return settings.PasswordMode; },
                SetPasswordMode = delegate(bool on)
                {
                    settings.PasswordMode = cat.PasswordModeEnabled = on;
                    cat.InvalidateVisual(); Save();
                },
                GetIdleMinutes = delegate { return settings.IdleMinutes; },
                SetIdleMinutes = delegate(int mins)
                {
                    settings.IdleMinutes = cat.IdleMinutes = mins;
                    Save();
                },
                GetLabels = delegate { return settings.Labels; },
                SetLabels = delegate(bool on)
                {
                    settings.Labels = cat.LabelsEnabled = on;
                    cat.ClearLabels(); Save();
                },
                GetAutoCheckUpdate = delegate { return settings.AutoCheckUpdate; },
                SetAutoCheckUpdate = delegate(bool on)
                {
                    settings.AutoCheckUpdate = on;
                    Save();
                },
                GetAutoHideFullscreen = delegate { return settings.AutoHideFullscreen; },
                SetAutoHideFullscreen = delegate(bool on)
                {
                    settings.AutoHideFullscreen = on;
                    if (!on && fullscreenHidden && !userHidden)
                    {
                        fullscreenHidden = false;
                        Reveal();
                    }
                    UpdateFrameLoop();
                    Save();
                },
                GetOnTop = delegate { return settings.OnTop; },
                SetOnTop = delegate(bool on)
                {
                    Topmost = settings.OnTop = on;
                    Save();
                },
                GetClickThrough = delegate { return settings.ClickThrough; },
                SetClickThrough = delegate(bool on)
                {
                    settings.ClickThrough = on;
                    ApplyStyle(); Save();
                },
                GetDailyStats = delegate
                {
                    SyncStatsToSettings();
                    return new KeyValuePair<int, int>(settings.TodayKeyCount, settings.TodayBurstCount);
                },
                GetPetVisible = delegate { return IsVisible; },
                TogglePetVisible = delegate { ToggleUserVisibility(); },
                DockToCorner = delegate { DockToCorner(); Reveal(); Save(); },
                ExitApp = delegate { Close(); },
                GetContextInteraction = delegate { return settings.ContextInteraction; },
                SetContextInteraction = delegate(bool on)
                {
                    settings.ContextInteraction = on;
                    if (on) ActivityMonitor.Start();
                    else
                    {
                        ActivityMonitor.Stop();
                        if (bubbleWindow != null && bubbleWindow.IsVisible) bubbleWindow.DismissNow(false);
                        cat.ClearReminderPose();
                    }
                    Save();
                    if (settingsWindow != null) settingsWindow.UpdateLiveContextStatus(FormatLiveContextStatus());
                },
                GetMusicInteraction = delegate { return settings.MusicInteraction; },
                SetMusicInteraction = delegate(bool on) { settings.MusicInteraction = on; Save(); },
                GetVideoInteraction = delegate { return settings.VideoInteraction; },
                SetVideoInteraction = delegate(bool on) { settings.VideoInteraction = on; Save(); },
                GetAppInteraction = delegate { return settings.AppInteraction; },
                SetAppInteraction = delegate(bool on) { settings.AppInteraction = on; Save(); },
                GetMealReminder = delegate { return settings.MealReminder; },
                SetMealReminder = delegate(bool on) { settings.MealReminder = on; Save(); },
                GetLunchTime = delegate { return settings.LunchTime; },
                SetLunchTime = delegate(string t) { settings.LunchTime = Preferences.NormalizeTime(t, "11:45"); settings.LastLunchDate = ""; Save(); },
                GetDinnerTime = delegate { return settings.DinnerTime; },
                SetDinnerTime = delegate(string t) { settings.DinnerTime = Preferences.NormalizeTime(t, "17:45"); settings.LastDinnerDate = ""; Save(); },
                GetCustomMealText = delegate { return settings.CustomMealText; },
                SetCustomMealText = delegate(string txt)
                {
                    string clean = (txt ?? "").Trim();
                    if (clean.Length > 48) clean = clean.Substring(0, 48);
                    settings.CustomMealText = clean;
                    Save();
                },
                GetBreakReminderMinutes = delegate { return settings.BreakReminderMinutes; },
                SetBreakReminderMinutes = delegate(int mins)
                {
                    settings.BreakReminderMinutes = Math.Max(0, Math.Min(180, mins));
                    continuousUsageSeconds = 0;
                    breakSnoozeUntil = DateTime.MinValue;
                    deferredBreakReminder = false;
                    Save();
                    if (settingsWindow != null) settingsWindow.UpdateLiveContextStatus(FormatLiveContextStatus());
                },
                GetLiveContextStatus = delegate { return FormatLiveContextStatus(); },
                TriggerContextPreview = delegate(ContextPreviewKind kind) { HandleContextPreview(kind); },
                OpenDebugConsole = ShowDebugConsole
            });
            if (pendingUpdate != null) settingsWindow.NotifyUpdateAvailable(pendingUpdate);
            settingsWindow.SizeChanged += delegate
            {
                if (settingsWindow != null && settingsWindow.IsVisible)
                    ClampSettingsWindow(ScreenForSettingsWindow());
            };
        }
        settingsWindow.SyncFromState();
        if (tabIndex.HasValue) settingsWindow.OpenTab(tabIndex.Value);
        if (anchorToPet || !settingsWindow.IsVisible)
        {
            PositionSettingsWindow(anchorToPet);
        }
        else
        {
            ClampSettingsWindow(ScreenForSettingsWindow());
        }
        if (settingsWindow.WindowState == WindowState.Minimized)
            settingsWindow.WindowState = WindowState.Normal;
        settingsWindow.Activate();
    }
    private Rect LogicalAreaFor(Drawing.Rectangle r, Visual target)
    {
        PresentationSource ps = target != null ? PresentationSource.FromVisual(target) : null;
        if (ps == null || ps.CompositionTarget == null) ps = source;
        if (ps == null || ps.CompositionTarget == null)
            return new Rect(r.Left, r.Top, r.Width, r.Height);
        Matrix transform = ps.CompositionTarget.TransformFromDevice;
        return new Rect(transform.Transform(new Point(r.Left, r.Top)), transform.Transform(new Point(r.Right, r.Bottom)));
    }
    private Rect SettingsSafeArea(Forms.Screen screen, Visual target)
    {
        Rect area = LogicalAreaFor(screen.WorkingArea, target);
        double bottomSafe = 16.0;
        // If the Windows taskbar is set to auto-hide (WorkingArea == Bounds),
        // still reserve a safe bottom strip so a popping taskbar never obscures controls.
        if (screen.WorkingArea == screen.Bounds) bottomSafe = 52.0;
        double left = area.Left + 8.0;
        double top = area.Top + 8.0;
        double width = Math.Max(320.0, area.Width - 16.0);
        double height = Math.Max(360.0, area.Height - 8.0 - bottomSafe);
        return new Rect(left, top, width, height);
    }
    private Forms.Screen ScreenForSettingsWindow()
    {
        if (settingsWindow == null || !Preferences.Finite(settingsWindow.Left) || !Preferences.Finite(settingsWindow.Top))
            return Forms.Screen.PrimaryScreen;
        PresentationSource ps = PresentationSource.FromVisual(settingsWindow) ?? source;
        if (ps == null || ps.CompositionTarget == null) return Forms.Screen.PrimaryScreen;
        double w = settingsWindow.ActualWidth > 120 ? settingsWindow.ActualWidth : settingsWindow.Width;
        double h = settingsWindow.ActualHeight > 120 ? settingsWindow.ActualHeight : 650.0;
        Point dev = ps.CompositionTarget.TransformToDevice.Transform(
            new Point(settingsWindow.Left + w * 0.5, settingsWindow.Top + h * 0.5));
        return Forms.Screen.FromPoint(new Drawing.Point((int)dev.X, (int)dev.Y));
    }
    private void ClampSettingsWindow(Forms.Screen screen)
    {
        if (settingsWindow == null) return;
        Rect safe = SettingsSafeArea(screen, settingsWindow);
        settingsWindow.MaxHeight = safe.Height;
        double w = settingsWindow.ActualWidth > 120 ? settingsWindow.ActualWidth : settingsWindow.Width;
        double h = settingsWindow.ActualHeight > 120 ? settingsWindow.ActualHeight : Math.Min(650.0, safe.Height);
        if (h > safe.Height) h = safe.Height;
        double left = settingsWindow.Left;
        double top = settingsWindow.Top;
        if (!Preferences.Finite(left)) left = safe.Left + (safe.Width - w) * 0.5;
        if (!Preferences.Finite(top)) top = safe.Top + (safe.Height - h) * 0.5;
        settingsWindow.Left = Math.Max(safe.Left, Math.Min(safe.Right - w, left));
        settingsWindow.Top = Math.Max(safe.Top, Math.Min(safe.Bottom - h, top));
    }
    private void PositionSettingsWindow(bool anchorToPet)
    {
        Point petCenterDip = new Point(Left + Width * 0.5, Top + Height * 0.5);
        Forms.Screen screen;
        if (anchorToPet)
        {
            Point petCenterDev = source.CompositionTarget.TransformToDevice.Transform(petCenterDip);
            screen = Forms.Screen.FromPoint(new Drawing.Point((int)petCenterDev.X, (int)petCenterDev.Y));
        }
        else
        {
            screen = Forms.Screen.FromPoint(Forms.Cursor.Position);
        }

        // Pass 1: estimate bounds before Show() so the window appears close to its final spot.
        Rect safe = SettingsSafeArea(screen, settingsWindow);
        settingsWindow.MaxHeight = safe.Height;
        double w = settingsWindow.ActualWidth > 120 ? settingsWindow.ActualWidth : settingsWindow.Width;
        double h = settingsWindow.ActualHeight > 120 ? settingsWindow.ActualHeight : Math.Min(650.0, safe.Height);
        ApplyAnchoredSettingsCoords(safe, anchorToPet, petCenterDip, w, h);

        if (!settingsWindow.IsVisible) settingsWindow.Show();
        settingsWindow.UpdateLayout();

        // Pass 2: re-clamp using the exact realized height and monitor DPI after layout.
        Rect finalSafe = SettingsSafeArea(screen, settingsWindow);
        settingsWindow.MaxHeight = finalSafe.Height;
        double actualW = settingsWindow.ActualWidth > 120 ? settingsWindow.ActualWidth : settingsWindow.Width;
        double actualH = settingsWindow.ActualHeight > 120 ? settingsWindow.ActualHeight : h;
        if (actualH > finalSafe.Height) actualH = finalSafe.Height;
        ApplyAnchoredSettingsCoords(finalSafe, anchorToPet, petCenterDip, actualW, actualH);
    }
    private void ApplyAnchoredSettingsCoords(Rect safe, bool anchorToPet, Point petCenterDip, double w, double h)
    {
        double x, y;
        if (anchorToPet)
        {
            if (Left - w - 8 >= safe.Left) x = Left - w - 8;
            else if (Left + Width + 8 + w <= safe.Right) x = Left + Width + 8;
            else x = petCenterDip.X - w * 0.5;
            y = petCenterDip.Y - h * 0.5;
        }
        else
        {
            Point curDip = CursorInDips();
            x = curDip.X - w * 0.5;
            y = curDip.Y - h - 14;
            if (y < safe.Top) y = curDip.Y + 14;
        }
        settingsWindow.Left = Math.Max(safe.Left, Math.Min(safe.Right - w, x));
        settingsWindow.Top = Math.Max(safe.Top, Math.Min(safe.Bottom - h, y));
    }
    private void ApplySkinV2AndSave(CatSkinV2Data skin)
    {
        if (skin == null)
        {
            settings.CustomSkinId = "";
            cat.CustomSkinV2 = null;
            cat.CustomSkin = null;
        }
        else
        {
            settings.CustomSkinId = skin.Id;
            cat.CustomSkinV2 = new CompiledSkinV2(skin);
            cat.CustomSkin = null;
        }
        cat.InvalidateVisual();
        Save();
        if (settingsWindow != null)
        {
            settingsWindow.RefreshSavedSkinLists();
            settingsWindow.SyncFromState();
        }
    }

    private void OpenWorkshopV2Window(CatSkinV2Data editSkin)
    {
        if (disposed) return;
        if (workshopWindow != null && workshopWindow.IsVisible)
        {
            if (editSkin != null) workshopWindow.LoadSkin(editSkin);
            if (workshopWindow.WindowState == WindowState.Minimized)
                workshopWindow.WindowState = WindowState.Normal;
            workshopWindow.Activate();
            return;
        }
        WorkshopWindow ww = new WorkshopWindow(
            editSkin,
            delegate(CatSkinV2Data applied) { ApplySkinV2AndSave(applied); },
            delegate
            {
                if (settingsWindow != null)
                {
                    settingsWindow.RefreshSavedSkinLists();
                    settingsWindow.SyncFromState();
                }
            });
        workshopWindow = ww;
        ww.Closed += delegate { if (workshopWindow == ww) workshopWindow = null; };
        ww.Show();
        ww.Activate();
    }

    private void ShowWhatsNew()
    {
        if (disposed) return;
        if (whatsNewWindow != null && whatsNewWindow.IsVisible)
        {
            whatsNewWindow.Activate();
            return;
        }
        WhatsNewWindow.Callbacks guideCb = new WhatsNewWindow.Callbacks
        {
            GetCat = delegate { return settings.Cat; },
            SetCat = delegate(CatStyle next)
            {
                settings.Cat = cat.Cat = next;
                settings.CustomSkinId = "";
                cat.CustomSkin = null;
                cat.CustomSkinV2 = null;
                cat.InvalidateVisual(); Save();
                if (settingsWindow != null && settingsWindow.IsVisible) settingsWindow.SyncFromState();
            },
            GetKeyboard = delegate { return settings.Keyboard; },
            GetMouse = delegate { return settings.Mouse; },
            SetDeskPair = delegate(KeyboardStyle kb, MouseStyle ms)
            {
                settings.Keyboard = cat.Keyboard = kb;
                settings.Mouse = cat.Mouse = ms;
                cat.InvalidateVisual(); Save();
                if (settingsWindow != null && settingsWindow.IsVisible) settingsWindow.SyncFromState();
            },
            GetPasswordMode = delegate { return settings.PasswordMode; },
            SetPasswordMode = delegate(bool on)
            {
                settings.PasswordMode = cat.PasswordModeEnabled = on;
                cat.InvalidateVisual(); Save();
                if (settingsWindow != null && settingsWindow.IsVisible) settingsWindow.SyncFromState();
            },
            GetMealReminder = delegate { return settings.MealReminder; },
            SetMealReminder = delegate(bool on)
            {
                settings.MealReminder = on; Save();
                if (settingsWindow != null && settingsWindow.IsVisible) settingsWindow.SyncFromState();
            },
            GetBreakReminderEnabled = delegate { return settings.BreakReminderMinutes > 0; },
            SetBreakReminderEnabled = delegate(bool on)
            {
                settings.BreakReminderMinutes = on ? 45 : 0; Save();
                if (settingsWindow != null && settingsWindow.IsVisible) settingsWindow.SyncFromState();
            },
            GetAutoHideFullscreen = delegate { return settings.AutoHideFullscreen; },
            SetAutoHideFullscreen = delegate(bool on)
            {
                settings.AutoHideFullscreen = on;
                UpdateFrameLoop(); Save();
                if (settingsWindow != null && settingsWindow.IsVisible) settingsWindow.SyncFromState();
            },
            OpenContextSettings = delegate
            {
                Reveal();
                OpenSettings(3, true);
            },
            OpenWorkshopSettings = delegate
            {
                Reveal();
                OpenWorkshopV2Window(null);
            }
        };
        WhatsNewWindow w = new WhatsNewWindow(guideCb);
        whatsNewWindow = w;
        w.Closed += delegate { if (whatsNewWindow == w) whatsNewWindow = null; };
        Point petCenterDip = new Point(Left + Width * 0.5, Top + Height * 0.5);
        Forms.Screen screen = Forms.Screen.PrimaryScreen;
        if (source != null && source.CompositionTarget != null)
        {
            Point petCenterDev = source.CompositionTarget.TransformToDevice.Transform(petCenterDip);
            screen = Forms.Screen.FromPoint(new Drawing.Point((int)petCenterDev.X, (int)petCenterDev.Y));
        }
        Rect safe = SettingsSafeArea(screen, w);
        w.MaxHeight = safe.Height;
        w.MaxWidth = Math.Max(460.0, safe.Width);
        double estW = Math.Min(w.Width, w.MaxWidth);
        double estH = Math.Min(540.0, safe.Height);
        w.Left = safe.Left + Math.Max(0, (safe.Width - estW) * 0.5);
        w.Top = safe.Top + Math.Max(0, (safe.Height - estH) * 0.5);
        w.Show();
        w.UpdateLayout();
        Rect finalSafe = SettingsSafeArea(screen, w);
        w.MaxHeight = finalSafe.Height;
        double actualW = w.ActualWidth > 120 ? w.ActualWidth : estW;
        double actualH = w.ActualHeight > 120 ? w.ActualHeight : estH;
        if (actualH > finalSafe.Height) actualH = finalSafe.Height;
        w.Left = Math.Max(finalSafe.Left, Math.Min(finalSafe.Right - actualW, finalSafe.Left + (finalSafe.Width - actualW) * 0.5));
        w.Top = Math.Max(finalSafe.Top, Math.Min(finalSafe.Bottom - actualH, finalSafe.Top + (finalSafe.Height - actualH) * 0.5));
        w.Activate();
    }

    private void ShowUpgradeV2Spotlight()
    {
        if (disposed) return;
        if (upgradeV2Window != null && upgradeV2Window.IsVisible)
        {
            upgradeV2Window.Activate();
            return;
        }
        UpgradeV2Window w = new UpgradeV2Window(delegate
        {
            Reveal();
            OpenWorkshopV2Window(null);
        });
        upgradeV2Window = w;
        w.Closed += delegate { if (upgradeV2Window == w) upgradeV2Window = null; };
        Point petCenterDip = new Point(Left + Width * 0.5, Top + Height * 0.5);
        Forms.Screen screen = Forms.Screen.PrimaryScreen;
        if (source != null && source.CompositionTarget != null)
        {
            Point petCenterDev = source.CompositionTarget.TransformToDevice.Transform(petCenterDip);
            screen = Forms.Screen.FromPoint(new Drawing.Point((int)petCenterDev.X, (int)petCenterDev.Y));
        }
        Rect safe = SettingsSafeArea(screen, w);
        double wDip = Math.Min(w.Width, safe.Width);
        double hDip = Math.Min(w.Height, safe.Height);
        w.Left = Math.Max(safe.Left, safe.Left + (safe.Width - wDip) * 0.5);
        w.Top = Math.Max(safe.Top, safe.Top + (safe.Height - hDip) * 0.5);
        w.Show();
        w.Activate();
    }

    private void BuildMenu(object sender, CancelEventArgs e)
    {
        menuOpen = true;
        while (menu.Items.Count > 0) menu.Items[0].Dispose();
        var openItem = Item("打开设置…", false, delegate { OpenSettings(null, false); });
        openItem.Font = new Drawing.Font(menu.Font, Drawing.FontStyle.Bold);
        menu.Items.Add(openItem);
        menu.Items.Add(Item("v2.0 新功能速览…", false, delegate { ShowUpgradeV2Spotlight(); }));
        menu.Items.Add(Item("新手互动引导…", false, delegate { ShowWhatsNew(); }));
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add(Item("回到屏幕右下角", false, delegate { DockToCorner(); Reveal(); Save(); }));
        menu.Items.Add(Item(IsVisible ? "暂时隐藏 (Ctrl+Alt+H)" : "显示小猫 (Ctrl+Alt+H)", false, ToggleUserVisibility));
        menu.Items.Add(Item("退出星期三的键盘", false, Close));
        e.Cancel = false;
    }
    private void StopDebugSimTimer()
    {
        if (debugSimTimer != null)
        {
            debugSimTimer.Stop();
            debugSimTimer = null;
        }
    }
    private void ShowDebugConsole()
    {
        if (disposed) return;
        Reveal();
        if (debugWindow != null && debugWindow.IsVisible)
        {
            debugWindow.Activate();
            return;
        }
        DebugWindow.Callbacks dcb = new DebugWindow.Callbacks
        {
            SetHolidayOverride = delegate(HolidayOutfitKind? kind)
            {
                debugHolidayOverride = kind;
                lastHolidayOutfitDate = "";
                RefreshTodayHolidayOutfit(DateTime.Now);
            },
            PreviewFestivalGreeting = delegate(HolidayOutfitKind kind, bool altVariant, bool isEvePreview)
            {
                StopDebugSimTimer();
                HolidayManager.ReminderNotice n = HolidayManager.BuildFestivalGreeting(kind, altVariant, isEvePreview);
                if (n != null) ShowHolidayNoticeBubble(n, 16.0);
            },
            PreviewContextToast = delegate(AppContextKind ctx, AiToolKind ai, CodingEditorKind code, OfficeAppKind off, string label, bool syncProp)
            {
                StopDebugSimTimer();
                if (syncProp) cat.SetDebugContext(ctx, ai, code, off);
                ShowAppContextToast(ctx, ai, label, code, off);
            },
            PreviewSaveNudge = delegate(AppContextKind ctx, string label)
            {
                StopDebugSimTimer();
                ShowDesignCadSaveNudge(ctx, label);
            },
            PreviewMeal = delegate(bool isDinner)
            {
                StopDebugSimTimer();
                ShowMealReminder(isDinner, true);
            },
            PreviewBreak = delegate(bool drinkWater)
            {
                StopDebugSimTimer();
                ShowBreakReminder(drinkWater, true);
            },
            PreviewHolidayEve = delegate(HolidayManager.HolidayEntry entry)
            {
                StopDebugSimTimer();
                HolidayManager.ReminderNotice n = HolidayManager.BuildHolidayEveNotice(entry);
                if (n != null) ShowHolidayNoticeBubble(n, 18.0);
            },
            PreviewWorkdayEve = delegate(HolidayManager.HolidayEntry entry, DateTime workday)
            {
                StopDebugSimTimer();
                HolidayManager.ReminderNotice n = HolidayManager.BuildWorkdayEveNotice(entry, workday);
                if (n != null) ShowHolidayNoticeBubble(n, 18.0);
            },
            SimulateUpdateBubble = delegate
            {
                StopDebugSimTimer();
                SpeechBubbleWindow b = EnsureBubble();
                b.ShowBubble(
                    BubbleBadgeKind.Update, 0xE69219u,
                    "发现新版本 v1.9.7 啦~（调试模拟）",
                    "已从 Gitee 就绪，点「立即更新」体验原地进度条动画喵",
                    22.0,
                    "立即更新", StartSimulatedUpdateProgress,
                    "稍后提醒", null, null, true);
                PositionBubbleNearCat();
            },
            SimulateHotfixBubble = delegate
            {
                StopDebugSimTimer();
                SpeechBubbleWindow b = EnsureBubble();
                b.ShowBubble(
                    BubbleBadgeKind.Hotfix, 0x16A34Au,
                    "已在后台静默热更至 v1.9.6 (demo123)",
                    "模拟演示：无需重下安装包，点任意按钮安全关闭不重启喵~",
                    20.0,
                    "立即生效", delegate { cat.CelebrateReminderAccepted(Now); },
                    "下次再说", null, null, false);
                PositionBubbleNearCat();
            },
            SetEmotionScenario = delegate(bool anger, bool sweat, bool pwd,
                AppContextKind ctx, AiToolKind ai, CodingEditorKind code,
                bool hp, bool spk, bool pop)
            {
                cat.SetDebugEmotions(anger, sweat, pwd);
                cat.SetDebugContext(ctx, ai, code, OfficeAppKind.None, hp, spk, pop);
            },
            ClearAllOverrides = delegate
            {
                StopDebugSimTimer();
                debugHolidayOverride = null;
                lastHolidayOutfitDate = "";
                cat.ClearDebugOverrides();
                RefreshTodayHolidayOutfit(DateTime.Now);
                if (bubbleWindow != null && bubbleWindow.IsVisible && !bubbleUpdateBusy)
                    bubbleWindow.DismissNow(false);
            }
        };
        DebugWindow dw = new DebugWindow(dcb);
        debugWindow = dw;
        dw.Closed += delegate { if (debugWindow == dw) debugWindow = null; };
        Forms.Screen screen = Forms.Screen.FromPoint(Forms.Cursor.Position);
        Rect safe = SettingsSafeArea(screen, dw);
        double w = dw.Width;
        double h = Math.Min(dw.Height, safe.Height);
        dw.Height = h;
        double x = (settingsWindow != null && settingsWindow.IsVisible && Preferences.Finite(settingsWindow.Left))
            ? (settingsWindow.Left - w - 10 >= safe.Left ? settingsWindow.Left - w - 10 : settingsWindow.Left + settingsWindow.ActualWidth + 10)
            : (safe.Left + 24);
        double y = safe.Top + Math.Max(0, (safe.Height - h) * 0.5);
        dw.Left = Math.Max(safe.Left, Math.Min(safe.Right - w, x));
        dw.Top = Math.Max(safe.Top, Math.Min(safe.Bottom - h, y));
        dw.Show();
        dw.Activate();
    }
    private void StartSimulatedUpdateProgress()
    {
        if (disposed) return;
        StopDebugSimTimer();
        SpeechBubbleWindow b = EnsureBubble();
        int pct = 0;
        b.ShowProgress(BubbleBadgeKind.Update, 0xE69219u, "正在更新至 v1.9.7（模拟）", 0, "正在连接 Gitee 更新源…");
        PositionBubbleNearCat();
        debugSimTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(95) };
        debugSimTimer.Tick += delegate
        {
            if (disposed || bubbleWindow == null || !bubbleWindow.IsInProgress)
            {
                StopDebugSimTimer();
                return;
            }
            pct = Math.Min(100, pct + 4);
            string status = pct < 25 ? "正在从 Gitee 拉取更新包…"
                : pct < 85 ? "正在高速下载更新包…"
                : pct < 100 ? "正在校验数字完整性…"
                : "模拟演示完成！即将自动关闭气泡~";
            bubbleWindow.UpdateProgress(pct, status);
            if (pct >= 100)
            {
                StopDebugSimTimer();
                DispatcherTimer endDelay = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1100) };
                endDelay.Tick += delegate
                {
                    endDelay.Stop();
                    if (!disposed && bubbleWindow != null && !bubbleUpdateBusy)
                        bubbleWindow.DismissNow(false);
                };
                endDelay.Start();
            }
        };
        debugSimTimer.Start();
    }
    private void CleanUp()
    {
        disposed = true;
        StopDebugSimTimer();
        if (renderSubscribed) { CompositionTarget.Rendering -= OnRendering; renderSubscribed = false; }
        watchdogTimer.Stop(); Save();
        if (debugWindow != null)
        {
            DebugWindow dw = debugWindow;
            debugWindow = null;
            try { dw.Close(); } catch (Exception) { }
        }
        if (whatsNewWindow != null)
        {
            WhatsNewWindow wn = whatsNewWindow;
            whatsNewWindow = null;
            try { wn.Close(); } catch (Exception) { }
        }
        if (upgradeV2Window != null)
        {
            UpgradeV2Window uw = upgradeV2Window;
            upgradeV2Window = null;
            try { uw.Close(); } catch (Exception) { }
        }
        if (workshopWindow != null)
        {
            WorkshopWindow ww = workshopWindow;
            workshopWindow = null;
            try { ww.Close(); } catch (Exception) { }
        }
        if (settingsWindow != null)
        {
            SettingsWindow w = settingsWindow;
            settingsWindow = null;
            w.AllowClose = true;
            try { w.Close(); } catch (Exception) { }
        }
        if (bubbleWindow != null)
        {
            SpeechBubbleWindow b = bubbleWindow;
            bubbleWindow = null;
            b.AllowClose = true;
            try { b.Close(); } catch (Exception) { }
        }
        ActivityMonitor.Stop();
        PasswordMonitor.Stop();
        GamepadInput.Stop();
        DualSenseInput.Stop();
        if (listening) { listening = false; try { WindowsInput.Listen(hwnd, false); } catch (Win32Exception) { } }
        if (source != null) source.RemoveHook(Messages);
        if (inputBuffer != IntPtr.Zero) { Marshal.FreeHGlobal(inputBuffer); inputBuffer = IntPtr.Zero; }
        tray.Visible = false; tray.Dispose(); menu.Dispose(); if (icon != null) icon.Dispose();
        if (pendingHotfixOnExit != null)
        {
            Action hotfix = pendingHotfixOnExit;
            pendingHotfixOnExit = null;
            hotfix();
        }
    }
}
