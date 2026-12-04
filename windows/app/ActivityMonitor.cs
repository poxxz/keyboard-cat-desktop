using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

public enum AppContextKind
{
    None,
    Video,
    Claude,
    WorkBuddy,
    AiAssistant,
    Coding,
    Meeting,
    Gaming,
    CreativeDesign,
    EngineeringCad,
    Office
}

public enum AiToolKind
{
    None,
    Claude,
    WorkBuddy,
    Codex,
    Antigravity,
    Qoder,
    Cursor,
    Windsurf,
    Trae,
    ChatGPT,
    Gemini,
    DeepSeek,
    Kimi,
    Doubao,
    Copilot
}

public enum CodingEditorKind
{
    None,
    VsCode,
    VisualStudio,
    JetBrains,
    Terminal,
    Other
}

public enum OfficeAppKind
{
    None,
    Word,
    Excel,
    PowerPoint,
    Wps,
    XMind,
    Mail,
    Doc
}

internal sealed class ActivitySnapshot
{
    public static readonly ActivitySnapshot Empty = new ActivitySnapshot();

    public AppContextKind Context;
    public AiToolKind AiTool;
    public CodingEditorKind CodingEditor;
    public OfficeAppKind OfficeApp;
    public string AppDisplayName = "";
    public bool IsListeningMusic;
    public bool IsVideoAudioActive;
    public bool IsUsingHeadphones;
    public double AudioLevel;
    public string StatusText = "待机陪伴";
}

// Background MTA monitor for real-time local PC activity:
// 1) WASAPI Core Audio endpoint property inspection (Headphones/Headset vs Speakers)
// 2) WASAPI active audio session + peak meter detection (supports minimized music players)
// 3) Foreground window process, title, and fullscreen detection (Claude/WorkBuddy/AI/Video/IDE/Meeting/Gaming)
// Everything runs strictly in-memory with zero disk logging and zero network calls.
internal static class ActivityMonitor
{
    private const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
    private const uint MONITOR_DEFAULTTONEAREST = 2;
    private const uint STGM_READ = 0;
    private const int AudioSessionStateActive = 1;
    private const int EndpointFormFactorHeadphones = 3;
    private const int EndpointFormFactorHeadset = 5;

    private static readonly Guid CLSID_MMDeviceEnumerator = new Guid("BCDE0395-E52F-467C-8E3D-C4579291692E");
    private static readonly Guid IID_IAudioSessionManager2 = new Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F");

    private static readonly PROPERTYKEY PKEY_AudioEndpoint_FormFactor = new PROPERTYKEY
    {
        fmtid = new Guid("1da5d803-d492-4edd-8c23-e0c0ffee7f0e"),
        pid = 0
    };

    private static readonly PROPERTYKEY PKEY_Device_FriendlyName = new PROPERTYKEY
    {
        fmtid = new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"),
        pid = 14
    };

    private static readonly string[] MusicProcesses = new string[]
    {
        "cloudmusic", "qqmusic", "kugou", "kuwo", "spotify", "applemusic", "itunes",
        "qishui", "soda", "foobar2000", "musicbee", "aimp", "lx-music-desktop",
        "yesplaymusic", "cider", "tidal", "deezer", "music.ui", "hyplayer", "migu"
    };

    private static readonly string[] VideoProcesses = new string[]
    {
        "potplayermini64", "potplayermini", "vlc", "mpv", "bilibili", "qqlive",
        "txvideo", "qyclient", "iqiyi", "youkuclient", "douyin", "video.ui",
        "wmplayer", "mpc-hc64", "mpc-hc", "mpc-be64", "kodi", "iina", "kmplayer", "mgtv"
    };

    private static readonly string[] BrowserProcesses = new string[]
    {
        "chrome", "msedge", "firefox", "brave", "opera", "vivaldi", "arc",
        "360chrome", "360se", "quark", "ucbrowser", "sogouexplorer", "centbrowser", "qqbrowser"
    };

    private static readonly string[] MusicTitleKeywords = new string[]
    {
        "网易云音乐", "qq音乐", "酷狗音乐", "酷我音乐", "汽水音乐", "youtube music",
        "spotify", "apple music", "soundcloud", "喜马拉雅", "music.163.com", "y.qq.com"
    };

    private static readonly string[] VideoTitleKeywords = new string[]
    {
        "哔哩哔哩", "bilibili", "youtube", "爱奇艺", "腾讯视频", "优酷", "芒果tv",
        "抖音", "西瓜视频", "netflix", "twitch", "斗鱼", "虎牙", "disney+",
        "prime video", "acfun", "nico", "弹幕视频网"
    };

    private static readonly string[] MeetingProcesses = new string[]
    {
        "wemeetapp", "voovmeeting", "zoom", "ms-teams", "teams", "webexmta",
        "ciscocollabhost", "gotomeeting", "skype"
    };

    private static readonly string[] MeetingTitleKeywords = new string[]
    {
        "腾讯会议", "voov meeting", "zoom meeting", "google meet", "microsoft teams",
        "飞书会议", "视频会议", "钉钉会议", "语音通话", "视频通话", "webex meeting"
    };

    private sealed class CodingEditorRule
    {
        public readonly string Proc;
        public readonly string DisplayName;
        public readonly CodingEditorKind Kind;
        public CodingEditorRule(string proc, string displayName, CodingEditorKind kind)
        {
            Proc = proc;
            DisplayName = displayName;
            Kind = kind;
        }
    }

    private static readonly CodingEditorRule[] CodingEditorRules = new CodingEditorRule[]
    {
        new CodingEditorRule("code", "VS Code", CodingEditorKind.VsCode),
        new CodingEditorRule("code - insiders", "VS Code", CodingEditorKind.VsCode),
        new CodingEditorRule("code-insiders", "VS Code", CodingEditorKind.VsCode),
        new CodingEditorRule("vscodium", "VS Code", CodingEditorKind.VsCode),
        new CodingEditorRule("codium", "VS Code", CodingEditorKind.VsCode),
        new CodingEditorRule("devenv", "Visual Studio", CodingEditorKind.VisualStudio),
        new CodingEditorRule("idea64", "IntelliJ IDEA", CodingEditorKind.JetBrains),
        new CodingEditorRule("idea", "IntelliJ IDEA", CodingEditorKind.JetBrains),
        new CodingEditorRule("pycharm64", "PyCharm", CodingEditorKind.JetBrains),
        new CodingEditorRule("pycharm", "PyCharm", CodingEditorKind.JetBrains),
        new CodingEditorRule("webstorm64", "WebStorm", CodingEditorKind.JetBrains),
        new CodingEditorRule("webstorm", "WebStorm", CodingEditorKind.JetBrains),
        new CodingEditorRule("rider64", "Rider", CodingEditorKind.JetBrains),
        new CodingEditorRule("rider", "Rider", CodingEditorKind.JetBrains),
        new CodingEditorRule("clion64", "CLion", CodingEditorKind.JetBrains),
        new CodingEditorRule("clion", "CLion", CodingEditorKind.JetBrains),
        new CodingEditorRule("goland64", "GoLand", CodingEditorKind.JetBrains),
        new CodingEditorRule("goland", "GoLand", CodingEditorKind.JetBrains),
        new CodingEditorRule("datagrip64", "DataGrip", CodingEditorKind.JetBrains),
        new CodingEditorRule("datagrip", "DataGrip", CodingEditorKind.JetBrains),
        new CodingEditorRule("androidstudio64", "Android Studio", CodingEditorKind.JetBrains),
        new CodingEditorRule("studio64", "Android Studio", CodingEditorKind.JetBrains),
        new CodingEditorRule("phpstorm64", "PhpStorm", CodingEditorKind.JetBrains),
        new CodingEditorRule("phpstorm", "PhpStorm", CodingEditorKind.JetBrains),
        new CodingEditorRule("rubymine64", "RubyMine", CodingEditorKind.JetBrains),
        new CodingEditorRule("rubymine", "RubyMine", CodingEditorKind.JetBrains),
        new CodingEditorRule("zed", "Zed", CodingEditorKind.Other),
        new CodingEditorRule("sublime_text", "Sublime Text", CodingEditorKind.Other),
        new CodingEditorRule("hbuilderx", "HBuilderX", CodingEditorKind.Other),
        new CodingEditorRule("wechatdevtools", "微信开发者工具", CodingEditorKind.Other),
        new CodingEditorRule("neovide", "Neovim", CodingEditorKind.Other),
        new CodingEditorRule("gvim", "Vim", CodingEditorKind.Other),
        new CodingEditorRule("windowsterminal", "终端", CodingEditorKind.Terminal),
        new CodingEditorRule("wezterm-gui", "终端", CodingEditorKind.Terminal),
        new CodingEditorRule("alacritty", "终端", CodingEditorKind.Terminal),
        new CodingEditorRule("mintty", "终端", CodingEditorKind.Terminal)
    };

    private static readonly string[] GameProcesses = new string[]
    {
        "genshinimpact", "yuanshen", "starrail", "zenlesszonezero", "wutheringwaves",
        "league of legends", "valorant", "valorant-win64-shipping", "cs2", "csgo",
        "dota2", "eldenring", "cyberpunk2077", "b1-win64-shipping", "blackmyth",
        "minecraft", "naraka", "narakabladepoint", "tslgame", "r5apex", "overwatch",
        "hearthstone", "stardew valley", "terraria", "hollow_knight", "palworld",
        "monsterhunterworld", "monsterhunterrise", "monsterhunterwilds", "gta5",
        "rdr2", "bg3", "bg3_dx11", "helldivers2", "destiny2", "pubg", "ffxiv_dx11",
        "wow", "diablo iv", "deadlock", "marvel-win64-shipping", "honkai3rd"
    };

    private sealed class OfficeAppRule
    {
        public readonly string Key;
        public readonly string DisplayName;
        public readonly OfficeAppKind Kind;
        public readonly bool PrefixMatch;
        public OfficeAppRule(string key, string displayName, OfficeAppKind kind, bool prefixMatch)
        {
            Key = key;
            DisplayName = displayName;
            Kind = kind;
            PrefixMatch = prefixMatch;
        }
    }

    private static readonly OfficeAppRule[] OfficeProcesses = new OfficeAppRule[]
    {
        new OfficeAppRule("winword", "Word", OfficeAppKind.Word, false),
        new OfficeAppRule("excel", "Excel", OfficeAppKind.Excel, false),
        new OfficeAppRule("powerpnt", "PowerPoint", OfficeAppKind.PowerPoint, false),
        new OfficeAppRule("wps", "WPS 文字", OfficeAppKind.Wps, false),
        new OfficeAppRule("wpsoffice", "WPS Office", OfficeAppKind.Wps, true),
        new OfficeAppRule("et", "WPS 表格", OfficeAppKind.Wps, false),
        new OfficeAppRule("wpp", "WPS 演示", OfficeAppKind.Wps, false),
        new OfficeAppRule("xmind", "XMind", OfficeAppKind.XMind, true),
        new OfficeAppRule("outlook", "Outlook", OfficeAppKind.Mail, false),
        new OfficeAppRule("olk", "Outlook", OfficeAppKind.Mail, false),
        new OfficeAppRule("mailmaster", "网易邮箱大师", OfficeAppKind.Mail, true),
        new OfficeAppRule("neteasemail", "网易邮箱大师", OfficeAppKind.Mail, true),
        new OfficeAppRule("foxmail", "Foxmail", OfficeAppKind.Mail, true),
        new OfficeAppRule("thunderbird", "Thunderbird", OfficeAppKind.Mail, false),
        new OfficeAppRule("hxmail", "邮件", OfficeAppKind.Mail, false),
        new OfficeAppRule("mailspring", "Mailspring", OfficeAppKind.Mail, false),
        new OfficeAppRule("spark", "Spark 邮箱", OfficeAppKind.Mail, true),
        new OfficeAppRule("emclient", "eM Client", OfficeAppKind.Mail, true),
        new OfficeAppRule("notion", "Notion", OfficeAppKind.Doc, false),
        new OfficeAppRule("obsidian", "Obsidian", OfficeAppKind.Doc, false),
        new OfficeAppRule("typora", "Typora", OfficeAppKind.Doc, false),
        new OfficeAppRule("onenote", "OneNote", OfficeAppKind.Doc, false),
        new OfficeAppRule("yuque", "语雀", OfficeAppKind.Doc, true)
    };

    private static readonly OfficeAppRule[] OfficeBrowserTitles = new OfficeAppRule[]
    {
        new OfficeAppRule("qq邮箱", "QQ 邮箱", OfficeAppKind.Mail, false),
        new OfficeAppRule("网易邮箱", "网易邮箱", OfficeAppKind.Mail, false),
        new OfficeAppRule("163邮箱", "163 邮箱", OfficeAppKind.Mail, false),
        new OfficeAppRule("126邮箱", "126 邮箱", OfficeAppKind.Mail, false),
        new OfficeAppRule("腾讯企业邮", "腾讯企业邮", OfficeAppKind.Mail, false),
        new OfficeAppRule("阿里邮箱", "阿里邮箱", OfficeAppKind.Mail, false),
        new OfficeAppRule("飞书邮箱", "飞书邮箱", OfficeAppKind.Mail, false),
        new OfficeAppRule("新浪邮箱", "新浪邮箱", OfficeAppKind.Mail, false),
        new OfficeAppRule("outlook", "Outlook", OfficeAppKind.Mail, false),
        new OfficeAppRule("gmail", "Gmail", OfficeAppKind.Mail, false),
        new OfficeAppRule("飞书文档", "飞书文档", OfficeAppKind.Doc, false),
        new OfficeAppRule("腾讯文档", "腾讯文档", OfficeAppKind.Doc, false),
        new OfficeAppRule("金山文档", "金山文档", OfficeAppKind.Doc, false),
        new OfficeAppRule("石墨文档", "石墨文档", OfficeAppKind.Doc, false),
        new OfficeAppRule("语雀", "语雀", OfficeAppKind.Doc, false),
        new OfficeAppRule("google docs", "Google Docs", OfficeAppKind.Doc, false),
        new OfficeAppRule("google sheets", "Google Sheets", OfficeAppKind.Doc, false),
        new OfficeAppRule("notion", "Notion", OfficeAppKind.Doc, false)
    };

    private static readonly string[] NonGameFullscreenProcesses = new string[]
    {
        "explorer", "progman", "workerw", "shellexperiencehost", "searchhost",
        "startmenuexperiencehost", "lockapp", "powerpnt", "wpp", "wps", "wpsoffice", "et",
        "winword", "excel", "acrobat", "foxitpdfreader", "wpspdf", "xmind",
        "mailmaster", "neteasemail", "outlook", "olk", "foxmail", "thunderbird", "hxmail",
        "notion", "obsidian", "typora", "onenote", "wechat", "weixin", "qq", "dingtalk",
        "feishu", "lark", "slack", "discord", "telegram", "notepad", "notepad++", "everything",
        "msedgewebview2", "applicationframehost", "dwm", "taskmgr", "mstsc"
    };

    private static readonly string[] HeadphoneNameKeywords = new string[]
    {
        "headphone", "headset", "earphone", "earbud", "airpods", "buds", "freebuds",
        "wh-1000", "wf-1000", "bose qc", "beats", "jabra", "hyperx", "arctis",
        "razer blackshark", "razer kraken", "razer barracuda", "g pro x", "g733",
        "耳机", "耳麦", "耳塞", "头戴", "蓝牙音频", "hands-free"
    };

    private sealed class AiToolRule
    {
        public readonly string Keyword;
        public readonly string DisplayName;
        public readonly AiToolKind Kind;
        public readonly bool WordBoundary;
        public AiToolRule(string keyword, string displayName, AiToolKind kind, bool wordBoundary)
        {
            Keyword = keyword;
            DisplayName = displayName;
            Kind = kind;
            WordBoundary = wordBoundary;
        }
    }

    private static readonly AiToolRule[] AiRules = new AiToolRule[]
    {
        new AiToolRule("codex", "Codex", AiToolKind.Codex, true),
        new AiToolRule("antigravity", "Antigravity", AiToolKind.Antigravity, false),
        new AiToolRule("agy", "Antigravity", AiToolKind.Antigravity, true),
        new AiToolRule("qoder", "Qoder", AiToolKind.Qoder, true),
        new AiToolRule("cursor", "Cursor", AiToolKind.Cursor, true),
        new AiToolRule("windsurf", "Windsurf", AiToolKind.Windsurf, false),
        new AiToolRule("trae", "Trae", AiToolKind.Trae, true),
        new AiToolRule("chatgpt", "ChatGPT", AiToolKind.ChatGPT, false),
        new AiToolRule("gemini", "Gemini", AiToolKind.Gemini, true),
        new AiToolRule("deepseek", "DeepSeek", AiToolKind.DeepSeek, false),
        new AiToolRule("kimi", "Kimi", AiToolKind.Kimi, true),
        new AiToolRule("doubao", "豆包", AiToolKind.Doubao, false),
        new AiToolRule("豆包", "豆包", AiToolKind.Doubao, false),
        new AiToolRule("copilot", "Copilot", AiToolKind.Copilot, true)
    };

    private sealed class SoftwareRule
    {
        public readonly string Key;
        public readonly string DisplayName;
        public readonly bool PrefixMatch;
        public SoftwareRule(string key, string displayName, bool prefixMatch)
        {
            Key = key;
            DisplayName = displayName;
            PrefixMatch = prefixMatch;
        }
    }

    // Visual/UI design & video editing suites (desktop processes)
    private static readonly SoftwareRule[] CreativeDesignProcesses = new SoftwareRule[]
    {
        new SoftwareRule("photoshop", "Photoshop", false),
        new SoftwareRule("illustrator", "Illustrator", false),
        new SoftwareRule("indesign", "InDesign", false),
        new SoftwareRule("lightroom", "Lightroom", true),
        new SoftwareRule("figma", "Figma", false),
        new SoftwareRule("adobe premiere pro", "Premiere Pro", false),
        new SoftwareRule("afterfx", "After Effects", false),
        new SoftwareRule("jianyingpro", "剪映", true),
        new SoftwareRule("capcut", "CapCut", true),
        new SoftwareRule("resolve", "DaVinci Resolve", false),
        new SoftwareRule("photo", "Affinity Photo", false),
        new SoftwareRule("designer", "Affinity Designer", false),
        new SoftwareRule("publisher", "Affinity Publisher", false),
        new SoftwareRule("sai", "SAI", false),
        new SoftwareRule("sai2", "SAI2", false),
        new SoftwareRule("clipstudiopaint", "Clip Studio Paint", true),
        new SoftwareRule("krita", "Krita", false),
        new SoftwareRule("coreldrw", "CorelDRAW", true),
        new SoftwareRule("xd", "Adobe XD", false),
        new SoftwareRule("animate", "Adobe Animate", false),
        new SoftwareRule("mastergo", "MasterGo", true),
        new SoftwareRule("jsdesign", "即时设计", true),
        new SoftwareRule("pixso", "Pixso", true)
    };

    // Web-based visual/UI design apps (matched on browser window title)
    private static readonly SoftwareRule[] CreativeDesignBrowserTitles = new SoftwareRule[]
    {
        new SoftwareRule("figma", "Figma", false),
        new SoftwareRule("蓝湖", "蓝湖", false),
        new SoftwareRule("即时设计", "即时设计", false),
        new SoftwareRule("mastergo", "MasterGo", false),
        new SoftwareRule("pixso", "Pixso", false),
        new SoftwareRule("photopea", "Photopea", false),
        new SoftwareRule("canva", "Canva", false)
    };

    // Mechanical/AEC CAD, 3D modeling & electronics EDA suites (desktop processes)
    private static readonly SoftwareRule[] EngineeringCadProcesses = new SoftwareRule[]
    {
        new SoftwareRule("acad", "AutoCAD", false),
        new SoftwareRule("acadlt", "AutoCAD LT", false),
        new SoftwareRule("zwcad", "中望CAD", true),
        new SoftwareRule("gcad", "浩辰CAD", true),
        new SoftwareRule("gstarcad", "浩辰CAD", true),
        new SoftwareRule("tarch", "天正建筑", true),
        new SoftwareRule("sldworks", "SolidWorks", false),
        new SoftwareRule("ugraf", "UG NX", false),
        new SoftwareRule("cnext", "CATIA", false),
        new SoftwareRule("xtop", "Creo", false),
        new SoftwareRule("parametric", "Creo", false),
        new SoftwareRule("inventor", "Inventor", false),
        new SoftwareRule("revit", "Revit", false),
        new SoftwareRule("sketchup", "SketchUp", false),
        new SoftwareRule("rhino", "Rhino", false),
        new SoftwareRule("blender", "Blender", false),
        new SoftwareRule("cinema 4d", "Cinema 4D", true),
        new SoftwareRule("3dsmax", "3ds Max", false),
        new SoftwareRule("maya", "Maya", false),
        new SoftwareRule("zbrush", "ZBrush", false),
        new SoftwareRule("keyshot", "KeyShot", true),
        new SoftwareRule("fusion360", "Fusion 360", false),
        new SoftwareRule("freecad", "FreeCAD", false),
        new SoftwareRule("x2", "Altium Designer", false),
        new SoftwareRule("kicad", "KiCad", false),
        new SoftwareRule("pcbnew", "KiCad", false),
        new SoftwareRule("eeschema", "KiCad", false),
        new SoftwareRule("lceda", "立创EDA", true),
        new SoftwareRule("easyeda", "立创EDA", true),
        new SoftwareRule("matlab", "MATLAB", false),
        new SoftwareRule("uv4", "Keil", false),
        new SoftwareRule("uv5", "Keil", false),
        new SoftwareRule("gtj", "广联达", true),
        new SoftwareRule("gccp", "广联达", true),
        new SoftwareRule("gqi", "广联达", true),
        new SoftwareRule("glodon", "广联达", true),
        new SoftwareRule("ansys", "ANSYS", true),
        new SoftwareRule("abaqus", "Abaqus", true),
        new SoftwareRule("comsol", "COMSOL", true)
    };

    // Web/title matches for CAD & EDA (e.g. 立创EDA 网页版, 天正插件宿主, 广联达)
    private static readonly SoftwareRule[] EngineeringCadBrowserTitles = new SoftwareRule[]
    {
        new SoftwareRule("立创eda", "立创EDA", false),
        new SoftwareRule("easyeda", "立创EDA", false),
        new SoftwareRule("onshape", "Onshape", false),
        new SoftwareRule("tinkercad", "Tinkercad", false)
    };

    #region Win32 & Core Audio COM Interop

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential)]
    private struct MONITORINFO
    {
        public int cbSize;
        public RECT rcMonitor;
        public RECT rcWork;
        public uint dwFlags;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PROPERTYKEY
    {
        public Guid fmtid;
        public uint pid;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct PROPVARIANT
    {
        [FieldOffset(0)] public ushort vt;
        [FieldOffset(8)] public uint uintVal;
        [FieldOffset(8)] public IntPtr ptrVal;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int maxCount);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromWindow(IntPtr hWnd, uint flags);

    [DllImport("user32.dll")]
    private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(uint access, bool inherit, uint pid);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool QueryFullProcessImageName(IntPtr hProcess, uint flags, StringBuilder exeName, ref uint size);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr handle);

    [DllImport("ole32.dll")]
    private static extern int PropVariantClear(ref PROPVARIANT pvar);

    [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDeviceEnumerator
    {
        int NotImpl1();
        [PreserveSig]
        int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice ppDevice);
    }

    [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDevice
    {
        [PreserveSig]
        int Activate(ref Guid iid, uint dwClsCtx, IntPtr pActivationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
        [PreserveSig]
        int OpenPropertyStore(uint stgmAccess, out IPropertyStore ppProperties);
    }

    [ComImport, Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IPropertyStore
    {
        [PreserveSig]
        int GetCount(out uint cProps);
        [PreserveSig]
        int GetAt(uint iProp, out PROPERTYKEY pkey);
        [PreserveSig]
        int GetValue(ref PROPERTYKEY key, out PROPVARIANT pv);
    }

    [ComImport, Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioSessionManager2
    {
        int NotImpl1();
        int NotImpl2();
        [PreserveSig]
        int GetSessionEnumerator(out IAudioSessionEnumerator sessionEnum);
    }

    [ComImport, Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioSessionEnumerator
    {
        [PreserveSig]
        int GetCount(out int sessionCount);
        [PreserveSig]
        int GetSession(int sessionIndex, out IAudioSessionControl session);
    }

    [ComImport, Guid("F4B1A599-7266-4319-A8CA-E70ACB11E8CD"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioSessionControl
    {
        [PreserveSig]
        int GetState(out int state);
    }

    [ComImport, Guid("bfb7ff88-7239-4fc9-8fa2-07c950be9c6d"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioSessionControl2
    {
        // IAudioSessionControl vtable slots (9 methods)
        [PreserveSig] int GetState(out int state);
        [PreserveSig] int GetDisplayName([MarshalAs(UnmanagedType.LPWStr)] out string retVal);
        [PreserveSig] int SetDisplayName([MarshalAs(UnmanagedType.LPWStr)] string value, ref Guid eventContext);
        [PreserveSig] int GetIconPath([MarshalAs(UnmanagedType.LPWStr)] out string retVal);
        [PreserveSig] int SetIconPath([MarshalAs(UnmanagedType.LPWStr)] string value, ref Guid eventContext);
        [PreserveSig] int GetGroupingParam(out Guid retVal);
        [PreserveSig] int SetGroupingParam(ref Guid overrideValue, ref Guid eventContext);
        [PreserveSig] int RegisterAudioSessionNotification(IntPtr newNotifications);
        [PreserveSig] int UnregisterAudioSessionNotification(IntPtr newNotifications);
        // IAudioSessionControl2 methods
        [PreserveSig] int GetSessionIdentifier([MarshalAs(UnmanagedType.LPWStr)] out string retVal);
        [PreserveSig] int GetSessionInstanceIdentifier([MarshalAs(UnmanagedType.LPWStr)] out string retVal);
        [PreserveSig] int GetProcessId(out uint retVal);
        [PreserveSig] int IsSystemSoundsSession();
    }

    [ComImport, Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioMeterInformation
    {
        [PreserveSig]
        int GetPeakValue(out float peak);
    }

    #endregion

    private static readonly object Sync = new object();
    private static readonly Dictionary<uint, string> ProcessNameCache = new Dictionary<uint, string>();
    private static readonly StringBuilder TitleBuffer = new StringBuilder(512);
    private static readonly StringBuilder PathBuffer = new StringBuilder(512);
    private static Thread worker;
    private static AutoResetEvent stopSignal;
    private static volatile bool running;
    private static volatile ActivitySnapshot current = ActivitySnapshot.Empty;

    private static DateTime lastMusicAudioAt = DateTime.MinValue;
    private static DateTime lastVideoAudioAt = DateTime.MinValue;
    private static double smoothedAudioLevel;

    public static ActivitySnapshot Current
    {
        get { return current; }
    }

    public static void Start()
    {
        lock (Sync)
        {
            if (running) return;
            running = true;
            stopSignal = new AutoResetEvent(false);
            worker = new Thread(Run);
            worker.IsBackground = true;
            worker.Name = "KeycatActivityMonitor";
            worker.SetApartmentState(ApartmentState.MTA);
            worker.Start();
        }
    }

    public static void Stop()
    {
        Thread toJoin;
        AutoResetEvent signal;
        lock (Sync)
        {
            if (!running) return;
            running = false;
            signal = stopSignal;
            toJoin = worker;
            stopSignal = null;
            worker = null;
        }
        if (signal != null)
        {
            try { signal.Set(); } catch (ObjectDisposedException) { }
        }
        if (toJoin != null)
        {
            try { toJoin.Join(350); } catch (Exception) { }
        }
        if (signal != null)
        {
            try { signal.Dispose(); } catch (ObjectDisposedException) { }
        }
        current = ActivitySnapshot.Empty;
    }

    private static void Run()
    {
        int cacheCleanupCounter = 0;
        while (running)
        {
            try
            {
                ActivitySnapshot next = SampleOnce();
                current = next;
                if (++cacheCleanupCounter >= 30)
                {
                    cacheCleanupCounter = 0;
                    if (ProcessNameCache.Count > 128) ProcessNameCache.Clear();
                }
            }
            catch (Exception)
            {
                // Never crash the background monitor; keep last known safe snapshot.
            }

            AutoResetEvent signal = stopSignal;
            if (signal == null || signal.WaitOne(1200)) break;
        }
    }

    private static ActivitySnapshot SampleOnce()
    {
        DateTime nowUtc = DateTime.UtcNow;

        // 1. Inspect foreground window
        IntPtr fg = GetForegroundWindow();
        string fgProc = "";
        string fgTitle = "";
        bool fgFullscreen = false;
        if (fg != IntPtr.Zero)
        {
            uint fgPid;
            GetWindowThreadProcessId(fg, out fgPid);
            if (fgPid != 0) fgProc = GetProcessNameLower(fgPid);
            TitleBuffer.Length = 0;
            int len = GetWindowText(fg, TitleBuffer, TitleBuffer.Capacity);
            if (len > 0) fgTitle = TitleBuffer.ToString();
            fgFullscreen = IsWindowFullscreen(fg);
        }
        string fgTitleLower = fgTitle.ToLowerInvariant();
        bool fgIsBrowser = MatchesAny(fgProc, BrowserProcesses);

        // 2. Inspect WASAPI default output endpoint & active audio sessions
        bool isHeadphones = false;
        bool musicAudioNow = false;
        bool videoAudioNow = false;
        bool browserAudioNow = false;
        float maxPeak = 0f;
        InspectAudio(out isHeadphones, out musicAudioNow, out videoAudioNow, out browserAudioNow, out maxPeak);

        if (browserAudioNow && fgIsBrowser)
        {
            if (ContainsAny(fgTitleLower, MusicTitleKeywords)) musicAudioNow = true;
            if (ContainsAny(fgTitleLower, VideoTitleKeywords)) videoAudioNow = true;
        }

        if (musicAudioNow) lastMusicAudioAt = nowUtc;
        if (videoAudioNow) lastVideoAudioAt = nowUtc;

        bool musicDebounced = (nowUtc - lastMusicAudioAt).TotalSeconds <= 3.5;
        bool videoAudioDebounced = (nowUtc - lastVideoAudioAt).TotalSeconds <= 3.5;
        double targetLevel = Math.Min(1.0, maxPeak * 2.2);
        smoothedAudioLevel = smoothedAudioLevel * 0.45 + targetLevel * 0.55;
        if (!musicDebounced && !videoAudioDebounced && maxPeak < 0.002f) smoothedAudioLevel *= 0.3;

        // 3. Classify foreground app context (strict priority)
        AppContextKind ctx = AppContextKind.None;
        AiToolKind aiTool = AiToolKind.None;
        CodingEditorKind codingEditor = CodingEditorKind.None;
        OfficeAppKind officeApp = OfficeAppKind.None;
        string displayName = "";

        if (IsMeeting(fgProc, fgTitleLower))
        {
            ctx = AppContextKind.Meeting;
            displayName = "会议中";
        }
        else if (IsGaming(fgProc, fgTitleLower, fgFullscreen, fgIsBrowser))
        {
            ctx = AppContextKind.Gaming;
            displayName = "全屏游戏";
        }
        else if (IsClaude(fgProc, fgTitleLower))
        {
            ctx = AppContextKind.Claude;
            aiTool = AiToolKind.Claude;
            displayName = "Claude";
        }
        else if (IsWorkBuddy(fgProc, fgTitleLower))
        {
            ctx = AppContextKind.WorkBuddy;
            aiTool = AiToolKind.WorkBuddy;
            displayName = fgTitleLower.Contains("codebuddy") || fgProc.Contains("codebuddy") ? "CodeBuddy" : "WorkBuddy";
        }
        else
        {
            AiToolKind matchedAiKind;
            string aiName = MatchAiAssistant(fgProc, fgTitleLower, out matchedAiKind);
            string designName = string.IsNullOrEmpty(aiName) ? MatchCreativeDesign(fgProc, fgTitleLower, fgIsBrowser) : "";
            string cadName = (string.IsNullOrEmpty(aiName) && string.IsNullOrEmpty(designName)) ? MatchEngineeringCad(fgProc, fgTitleLower, fgIsBrowser) : "";
            if (!string.IsNullOrEmpty(aiName))
            {
                ctx = AppContextKind.AiAssistant;
                aiTool = matchedAiKind;
                displayName = aiName;
            }
            else if (!string.IsNullOrEmpty(designName))
            {
                ctx = AppContextKind.CreativeDesign;
                displayName = designName;
            }
            else if (!string.IsNullOrEmpty(cadName))
            {
                ctx = AppContextKind.EngineeringCad;
                displayName = cadName;
            }
            else if (IsWatchingVideo(fgProc, fgTitleLower, fgIsBrowser, videoAudioDebounced))
            {
                ctx = AppContextKind.Video;
                displayName = "看视频";
            }
            else
            {
                CodingEditorKind matchedCodingKind;
                string codingName = MatchCodingEditor(fgProc, fgTitleLower, fgIsBrowser, out matchedCodingKind);
                if (!string.IsNullOrEmpty(codingName))
                {
                    ctx = AppContextKind.Coding;
                    codingEditor = matchedCodingKind;
                    displayName = codingName;
                }
                else
                {
                    OfficeAppKind matchedOfficeKind;
                    string officeName = MatchOfficeApp(fgProc, fgTitleLower, fgIsBrowser, out matchedOfficeKind);
                    if (!string.IsNullOrEmpty(officeName))
                    {
                        ctx = AppContextKind.Office;
                        officeApp = matchedOfficeKind;
                        displayName = officeName;
                    }
                }
            }
        }

        bool effectiveMusic = musicDebounced && ctx != AppContextKind.Video && ctx != AppContextKind.Meeting && ctx != AppContextKind.Gaming;
        bool effectiveVideoAudio = (ctx == AppContextKind.Video) && (videoAudioDebounced || maxPeak > 0.002f);

        ActivitySnapshot snap = new ActivitySnapshot();
        snap.Context = ctx;
        snap.AiTool = aiTool;
        snap.CodingEditor = codingEditor;
        snap.OfficeApp = officeApp;
        snap.AppDisplayName = displayName;
        snap.IsListeningMusic = effectiveMusic;
        snap.IsVideoAudioActive = effectiveVideoAudio;
        snap.IsUsingHeadphones = isHeadphones;
        snap.AudioLevel = smoothedAudioLevel;
        snap.StatusText = BuildStatusText(snap);

        if (DebugLog.Enabled)
        {
            string titleClip = fgTitle.Length > 60 ? fgTitle.Substring(0, 60) + "…" : fgTitle;
            string sig = fgProc + "|" + titleClip + "|" + fgFullscreen + "|" + ctx + "|" + aiTool + "|" + codingEditor + "|" + officeApp + "|" + effectiveMusic + "|" + effectiveVideoAudio + "|" + isHeadphones;
            if (!string.Equals(sig, lastDebugSig, StringComparison.Ordinal))
            {
                lastDebugSig = sig;
                DebugLog.Write("CTX",
                    "proc=" + (string.IsNullOrEmpty(fgProc) ? "<none>" : fgProc)
                    + " fs=" + (fgFullscreen ? "1" : "0")
                    + " ctx=" + ctx
                    + (aiTool != AiToolKind.None ? " ai=" + aiTool : "")
                    + (codingEditor != CodingEditorKind.None ? " code=" + codingEditor : "")
                    + (officeApp != OfficeAppKind.None ? " office=" + officeApp : "")
                    + " audio=" + (effectiveMusic ? "music" : (effectiveVideoAudio ? "video" : "none"))
                    + "(" + (isHeadphones ? "hp" : "spk") + ")"
                    + " title=\"" + titleClip + "\"");
            }
        }
        return snap;
    }
    private static string lastDebugSig = "";

    private static string BuildStatusText(ActivitySnapshot s)
    {
        string outDev = s.IsUsingHeadphones ? "耳机" : "外放";
        string main;
        switch (s.Context)
        {
            case AppContextKind.Meeting: main = "会议静音陪伴"; break;
            case AppContextKind.Gaming: main = "全屏游戏陪战"; break;
            case AppContextKind.Claude: main = "正在使用 Claude"; break;
            case AppContextKind.WorkBuddy: main = "正在使用 " + (string.IsNullOrEmpty(s.AppDisplayName) ? "WorkBuddy" : s.AppDisplayName); break;
            case AppContextKind.AiAssistant: main = "正在使用 " + s.AppDisplayName; break;
            case AppContextKind.CreativeDesign: main = "创意设计中 · " + (string.IsNullOrEmpty(s.AppDisplayName) ? "设计软件" : s.AppDisplayName); break;
            case AppContextKind.EngineeringCad: main = "工程制图中 · " + (string.IsNullOrEmpty(s.AppDisplayName) ? "CAD/3D" : s.AppDisplayName); break;
            case AppContextKind.Video: main = s.IsVideoAudioActive && s.IsUsingHeadphones ? "看视频中（耳机+爆米花）" : "看视频中（爆米花）"; break;
            case AppContextKind.Coding: main = "专注敲代码中" + (string.IsNullOrEmpty(s.AppDisplayName) ? "" : " · " + s.AppDisplayName); break;
            case AppContextKind.Office: main = "高效办公中" + (string.IsNullOrEmpty(s.AppDisplayName) ? "" : " · " + s.AppDisplayName); break;
            default: main = "待机陪伴"; break;
        }
        if (s.IsListeningMusic)
        {
            string musicTag = s.IsUsingHeadphones ? "耳机听歌中" : "外放小音箱听歌中";
            return s.Context == AppContextKind.None ? musicTag : (main + " · " + musicTag);
        }
        return main + " · " + outDev;
    }

    private static void InspectAudio(out bool isHeadphones, out bool musicAudio, out bool videoAudio, out bool browserAudio, out float maxPeak)
    {
        isHeadphones = false;
        musicAudio = false;
        videoAudio = false;
        browserAudio = false;
        maxPeak = 0f;

        IMMDeviceEnumerator enumerator = null;
        IMMDevice device = null;
        IPropertyStore store = null;
        object mgrObj = null;
        IAudioSessionEnumerator sessionEnum = null;

        try
        {
            Type t = Type.GetTypeFromCLSID(CLSID_MMDeviceEnumerator);
            if (t == null) return;
            enumerator = (IMMDeviceEnumerator)Activator.CreateInstance(t);
            if (enumerator == null) return;
            if (enumerator.GetDefaultAudioEndpoint(0, 1, out device) != 0 || device == null) return;

            // 1) Read default output endpoint FormFactor & FriendlyName to detect Headphones/Headset vs Speakers
            if (device.OpenPropertyStore(STGM_READ, out store) == 0 && store != null)
            {
                isHeadphones = DetectHeadphoneEndpoint(store);
            }

            // 2) Inspect active audio sessions and peak levels
            Guid iid = IID_IAudioSessionManager2;
            if (device.Activate(ref iid, 23, IntPtr.Zero, out mgrObj) != 0 || mgrObj == null) return;
            IAudioSessionManager2 mgr = mgrObj as IAudioSessionManager2;
            if (mgr == null) return;
            if (mgr.GetSessionEnumerator(out sessionEnum) != 0 || sessionEnum == null) return;

            int count;
            if (sessionEnum.GetCount(out count) != 0) return;

            for (int i = 0; i < count; ++i)
            {
                IAudioSessionControl ctrl = null;
                try
                {
                    if (sessionEnum.GetSession(i, out ctrl) != 0 || ctrl == null) continue;
                    int state;
                    if (ctrl.GetState(out state) != 0 || state != AudioSessionStateActive) continue;

                    IAudioSessionControl2 ctrl2 = ctrl as IAudioSessionControl2;
                    if (ctrl2 == null) continue;
                    if (ctrl2.IsSystemSoundsSession() == 0) continue;

                    float peak = 0f;
                    IAudioMeterInformation meter = ctrl as IAudioMeterInformation;
                    if (meter != null) meter.GetPeakValue(out peak);
                    if (peak < 0.0015f) continue;

                    if (peak > maxPeak) maxPeak = peak;

                    uint pid;
                    if (ctrl2.GetProcessId(out pid) != 0 || pid == 0) continue;
                    string proc = GetProcessNameLower(pid);
                    if (string.IsNullOrEmpty(proc)) continue;

                    if (MatchesAny(proc, MusicProcesses)) musicAudio = true;
                    else if (MatchesAny(proc, VideoProcesses)) videoAudio = true;
                    else if (MatchesAny(proc, BrowserProcesses)) browserAudio = true;
                }
                catch (Exception) { }
                finally
                {
                    if (ctrl != null) Marshal.ReleaseComObject(ctrl);
                }
            }
        }
        catch (Exception)
        {
            // No audio device or COM unavailable: degrade gracefully.
        }
        finally
        {
            if (sessionEnum != null) try { Marshal.ReleaseComObject(sessionEnum); } catch (Exception) { }
            if (mgrObj != null) try { Marshal.ReleaseComObject(mgrObj); } catch (Exception) { }
            if (store != null) try { Marshal.ReleaseComObject(store); } catch (Exception) { }
            if (device != null) try { Marshal.ReleaseComObject(device); } catch (Exception) { }
            if (enumerator != null) try { Marshal.ReleaseComObject(enumerator); } catch (Exception) { }
        }
    }

    private static bool DetectHeadphoneEndpoint(IPropertyStore store)
    {
        PROPVARIANT pvForm = new PROPVARIANT();
        try
        {
            PROPERTYKEY keyForm = PKEY_AudioEndpoint_FormFactor;
            if (store.GetValue(ref keyForm, out pvForm) == 0)
            {
                // VT_UI4 = 19, VT_I4 = 3
                if (pvForm.vt == 19 || pvForm.vt == 3)
                {
                    int ff = (int)pvForm.uintVal;
                    if (ff == EndpointFormFactorHeadphones || ff == EndpointFormFactorHeadset)
                        return true;
                }
            }
        }
        catch (Exception) { }
        finally
        {
            try { PropVariantClear(ref pvForm); } catch (Exception) { }
        }

        PROPVARIANT pvName = new PROPVARIANT();
        try
        {
            PROPERTYKEY keyName = PKEY_Device_FriendlyName;
            if (store.GetValue(ref keyName, out pvName) == 0 && pvName.vt == 31 && pvName.ptrVal != IntPtr.Zero)
            {
                string name = Marshal.PtrToStringUni(pvName.ptrVal);
                if (!string.IsNullOrEmpty(name))
                {
                    string lower = name.ToLowerInvariant();
                    if (ContainsAny(lower, HeadphoneNameKeywords)) return true;
                }
            }
        }
        catch (Exception) { }
        finally
        {
            try { PropVariantClear(ref pvName); } catch (Exception) { }
        }
        return false;
    }

    private static bool IsMeeting(string proc, string titleLower)
    {
        if (MatchesAny(proc, MeetingProcesses)) return true;
        if ((proc == "feishu" || proc == "lark" || proc == "dingtalk" || MatchesAny(proc, BrowserProcesses))
            && ContainsAny(titleLower, MeetingTitleKeywords))
            return true;
        return false;
    }

    private static bool IsGaming(string proc, string titleLower, bool fullscreen, bool isBrowser)
    {
        if (string.IsNullOrEmpty(proc)) return false;
        if (MatchesAny(proc, GameProcesses)) return true;
        if (proc.EndsWith("-win64-shipping") || proc.EndsWith("-win32-shipping")) return true;
        if (proc == "javaw" && titleLower.Contains("minecraft")) return true;
        if (!fullscreen) return false;
        if (isBrowser) return false;
        if (MatchesAny(proc, VideoProcesses)) return false;
        CodingEditorKind codingKind;
        if (!string.IsNullOrEmpty(MatchCodingEditor(proc, titleLower, isBrowser, out codingKind))) return false;
        if (MatchesAny(proc, MeetingProcesses)) return false;
        if (MatchesAny(proc, NonGameFullscreenProcesses)) return false;
        if (HotConfigManager.IsExtraNonGameProcess(proc)) return false;
        OfficeAppKind officeKind;
        if (!string.IsNullOrEmpty(MatchOfficeApp(proc, titleLower, isBrowser, out officeKind))) return false;
        if (proc.Contains("claude") || proc.Contains("workbuddy") || proc.Contains("codebuddy")) return false;
        if (!string.IsNullOrEmpty(MatchCreativeDesign(proc, titleLower, isBrowser))) return false;
        if (!string.IsNullOrEmpty(MatchEngineeringCad(proc, titleLower, isBrowser))) return false;
        if (proc == "keycatdesktop" || proc == "keyboardcat" || proc == "键盘小黑猫" || proc == "星期三的键盘" || proc == "catnesday") return false;
        return true;
    }

    private static bool IsClaude(string proc, string titleLower)
    {
        if (proc.Contains("claude")) return true;
        if (ContainsWord(titleLower, "claude")) return true;
        return false;
    }

    private static bool IsWorkBuddy(string proc, string titleLower)
    {
        if (proc.Contains("workbuddy") || proc.Contains("codebuddy")) return true;
        if (titleLower.Contains("workbuddy") || titleLower.Contains("codebuddy")) return true;
        return false;
    }

    private static string MatchAiAssistant(string proc, string titleLower, out AiToolKind kind)
    {
        for (int i = 0; i < AiRules.Length; ++i)
        {
            AiToolRule r = AiRules[i];
            if (r.WordBoundary)
            {
                if (proc == r.Keyword || ContainsWord(titleLower, r.Keyword))
                {
                    kind = r.Kind;
                    return r.DisplayName;
                }
            }
            else
            {
                if (proc.Contains(r.Keyword) || titleLower.Contains(r.Keyword))
                {
                    kind = r.Kind;
                    return r.DisplayName;
                }
            }
        }
        kind = AiToolKind.None;
        return "";
    }

    private static string MatchCreativeDesign(string proc, string titleLower, bool isBrowser)
    {
        if (!string.IsNullOrEmpty(proc))
        {
            for (int i = 0; i < CreativeDesignProcesses.Length; ++i)
            {
                SoftwareRule r = CreativeDesignProcesses[i];
                bool matched = r.PrefixMatch ? proc.StartsWith(r.Key, StringComparison.Ordinal) : (proc == r.Key);
                if (!matched) continue;
                // Guard short generic Affinity process names against Windows Photos or other apps
                if ((r.Key == "photo" || r.Key == "designer" || r.Key == "publisher")
                    && !titleLower.Contains("affinity"))
                    continue;
                return r.DisplayName;
            }
        }
        if (isBrowser && !string.IsNullOrEmpty(titleLower))
        {
            for (int i = 0; i < CreativeDesignBrowserTitles.Length; ++i)
            {
                SoftwareRule r = CreativeDesignBrowserTitles[i];
                if (titleLower.IndexOf(r.Key, StringComparison.Ordinal) >= 0)
                    return r.DisplayName;
            }
        }
        return "";
    }

    private static string MatchEngineeringCad(string proc, string titleLower, bool isBrowser)
    {
        if (!string.IsNullOrEmpty(proc))
        {
            for (int i = 0; i < EngineeringCadProcesses.Length; ++i)
            {
                SoftwareRule r = EngineeringCadProcesses[i];
                bool matched = r.PrefixMatch ? proc.StartsWith(r.Key, StringComparison.Ordinal) : (proc == r.Key);
                if (!matched) continue;
                if (r.Key == "x2" && !titleLower.Contains("altium")) continue;
                return r.DisplayName;
            }
        }
        if (isBrowser && !string.IsNullOrEmpty(titleLower))
        {
            for (int i = 0; i < EngineeringCadBrowserTitles.Length; ++i)
            {
                SoftwareRule r = EngineeringCadBrowserTitles[i];
                if (titleLower.IndexOf(r.Key, StringComparison.Ordinal) >= 0)
                    return r.DisplayName;
            }
        }
        return "";
    }

    private static string MatchCodingEditor(string proc, string titleLower, bool isBrowser, out CodingEditorKind kind)
    {
        if (!string.IsNullOrEmpty(proc))
        {
            for (int i = 0; i < CodingEditorRules.Length; ++i)
            {
                if (proc == CodingEditorRules[i].Proc)
                {
                    kind = CodingEditorRules[i].Kind;
                    return CodingEditorRules[i].DisplayName;
                }
            }
        }
        // Title fallbacks handle VS Code Insiders / elevated windows where process query is restricted.
        if (!isBrowser && !string.IsNullOrEmpty(titleLower))
        {
            if (titleLower.Contains("visual studio code") || titleLower.Contains("vscodium"))
            {
                kind = CodingEditorKind.VsCode;
                return "VS Code";
            }
            if (titleLower.Contains("microsoft visual studio"))
            {
                kind = CodingEditorKind.VisualStudio;
                return "Visual Studio";
            }
        }
        kind = CodingEditorKind.None;
        return "";
    }

    private static string MatchOfficeApp(string proc, string titleLower, bool isBrowser, out OfficeAppKind kind)
    {
        if (!string.IsNullOrEmpty(proc))
        {
            for (int i = 0; i < OfficeProcesses.Length; ++i)
            {
                OfficeAppRule r = OfficeProcesses[i];
                bool matched = r.PrefixMatch ? proc.StartsWith(r.Key, StringComparison.Ordinal) : (proc == r.Key);
                if (matched)
                {
                    kind = r.Kind;
                    return r.DisplayName;
                }
            }
            string hot = HotConfigManager.MatchExtraOfficeProcess(proc);
            if (!string.IsNullOrEmpty(hot))
            {
                kind = OfficeAppKind.Doc;
                return hot;
            }
        }
        if (isBrowser && !string.IsNullOrEmpty(titleLower))
        {
            for (int i = 0; i < OfficeBrowserTitles.Length; ++i)
            {
                OfficeAppRule r = OfficeBrowserTitles[i];
                if (titleLower.IndexOf(r.Key, StringComparison.Ordinal) >= 0)
                {
                    kind = r.Kind;
                    return r.DisplayName;
                }
            }
        }
        else if (!string.IsNullOrEmpty(titleLower))
        {
            if (titleLower.Contains("xmind")) { kind = OfficeAppKind.XMind; return "XMind"; }
            if (titleLower.Contains("网易邮箱大师")) { kind = OfficeAppKind.Mail; return "网易邮箱大师"; }
            if (titleLower.Contains("outlook")) { kind = OfficeAppKind.Mail; return "Outlook"; }
        }
        kind = OfficeAppKind.None;
        return "";
    }

    private static bool IsWatchingVideo(string proc, string titleLower, bool isBrowser, bool videoAudioActive)
    {
        if (MatchesAny(proc, VideoProcesses)) return true;
        if (isBrowser && ContainsAny(titleLower, VideoTitleKeywords) && videoAudioActive) return true;
        return false;
    }

    private static bool IsWindowFullscreen(IntPtr hwnd)
    {
        RECT r;
        if (!GetWindowRect(hwnd, out r)) return false;
        int w = r.Right - r.Left;
        int h = r.Bottom - r.Top;
        if (w < 640 || h < 480) return false;
        IntPtr mon = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);
        if (mon == IntPtr.Zero) return false;
        MONITORINFO mi = new MONITORINFO();
        mi.cbSize = Marshal.SizeOf(typeof(MONITORINFO));
        if (!GetMonitorInfo(mon, ref mi)) return false;
        int mw = mi.rcMonitor.Right - mi.rcMonitor.Left;
        int mh = mi.rcMonitor.Bottom - mi.rcMonitor.Top;
        if (mw <= 0 || mh <= 0) return false;

        // Must truly cover the entire monitor bounds (including taskbar area), not merely maximize within rcWork.
        bool coversMonitor = r.Left <= mi.rcMonitor.Left + 2 && r.Top <= mi.rcMonitor.Top + 2
            && r.Right >= mi.rcMonitor.Right - 2 && r.Bottom >= mi.rcMonitor.Bottom - 2;
        if (!coversMonitor) return false;

        // Standard titled + resizable desktop apps (e.g. Electron/Qt maximized windows) are not fullscreen games.
        const int GWL_STYLE = -16;
        const int WS_CAPTION = 0x00C00000;
        const int WS_THICKFRAME = 0x00040000;
        int style = GetWindowLong(hwnd, GWL_STYLE);
        if ((style & WS_CAPTION) == WS_CAPTION && (style & WS_THICKFRAME) == WS_THICKFRAME)
            return false;

        return true;
    }

    private static string GetProcessNameLower(uint pid)
    {
        string cached;
        if (ProcessNameCache.TryGetValue(pid, out cached)) return cached;

        string name = "";
        IntPtr hProc = IntPtr.Zero;
        try
        {
            hProc = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
            if (hProc != IntPtr.Zero)
            {
                PathBuffer.Length = 0;
                uint cap = (uint)PathBuffer.Capacity;
                if (QueryFullProcessImageName(hProc, 0, PathBuffer, ref cap) && cap > 0)
                {
                    string full = PathBuffer.ToString();
                    int slash = full.LastIndexOf('\\');
                    string file = slash >= 0 ? full.Substring(slash + 1) : full;
                    if (file.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                        file = file.Substring(0, file.Length - 4);
                    name = file.ToLowerInvariant();
                }
            }
        }
        catch (Exception) { }
        finally
        {
            if (hProc != IntPtr.Zero) CloseHandle(hProc);
        }

        ProcessNameCache[pid] = name;
        return name;
    }

    private static bool MatchesAny(string value, string[] list)
    {
        if (string.IsNullOrEmpty(value)) return false;
        for (int i = 0; i < list.Length; ++i)
            if (value == list[i]) return true;
        return false;
    }

    private static bool ContainsAny(string text, string[] keywords)
    {
        if (string.IsNullOrEmpty(text)) return false;
        for (int i = 0; i < keywords.Length; ++i)
            if (text.IndexOf(keywords[i], StringComparison.Ordinal) >= 0) return true;
        return false;
    }

    private static bool ContainsWord(string text, string word)
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(word)) return false;
        int idx = 0;
        while ((idx = text.IndexOf(word, idx, StringComparison.Ordinal)) >= 0)
        {
            bool leftOk = idx == 0 || !IsAsciiWordChar(text[idx - 1]);
            int end = idx + word.Length;
            bool rightOk = end >= text.Length || !IsAsciiWordChar(text[end]);
            if (leftOk && rightOk) return true;
            idx += word.Length;
        }
        return false;
    }

    private static bool IsAsciiWordChar(char c)
    {
        return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_';
    }
}
