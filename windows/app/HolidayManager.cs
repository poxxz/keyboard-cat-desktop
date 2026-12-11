using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;

// Chinese statutory holiday reminders (embedded 2025-2027 data from muhac/chinese-holidays-calendar
// + automatic background refresh for future years) and dynamic lunar/solar seasonal festival resolver.
internal static class HolidayManager
{
    internal sealed class HolidayEntry
    {
        public string Name;
        public DateTime StartDate;
        public DateTime EndDate;
        public List<DateTime> Workdays = new List<DateTime>();
        public int Days { get { return (int)(EndDate.Date - StartDate.Date).TotalDays + 1; } }
    }

    internal sealed class ReminderNotice
    {
        public string Key;
        public string Title;
        public string Subtitle;
        public string ButtonText;
        public BubbleBadgeKind Badge;
        public uint AccentRgb;
    }

    private const string JsDelivrDataUrlFmt = "https://cdn.jsdelivr.net/gh/muhac/chinese-holidays-calendar@main/data/{0}.txt";
    private const string GitHubDataUrlFmt = "https://raw.githubusercontent.com/muhac/chinese-holidays-calendar/main/data/{0}.txt";
    private static readonly ChineseLunisolarCalendar Lunar = new ChineseLunisolarCalendar();
    private static readonly object Sync = new object();
    private static readonly Dictionary<int, List<HolidayEntry>> CacheByYear = new Dictionary<int, List<HolidayEntry>>();
    private static readonly Dictionary<int, DateTime> LastFetchAttemptUtc = new Dictionary<int, DateTime>();
    private static DateTime lastPeriodicCheckUtc = DateTime.MinValue;
    private static bool started;

    // Embedded baseline from muhac/chinese-holidays-calendar (2025-2027) so offline works 100% out of the box.
    private static readonly Dictionary<int, string> BuiltInYears = new Dictionary<int, string>
    {
        { 2025,
            "元旦;2025.1.1\n" +
            "春节;2025.1.28-2025.2.4;2025.1.26,2025.2.8\n" +
            "清明节;2025.4.4-2025.4.6\n" +
            "劳动节;2025.5.1-2025.5.5;2025.4.27\n" +
            "端午节;2025.5.31-2025.6.2\n" +
            "国庆节、中秋节;2025.10.1-2025.10.8;2025.9.28,2025.10.11\n" },
        { 2026,
            "元旦;2026.1.1-2026.1.3;2026.1.4\n" +
            "春节;2026.2.15-2026.2.23;2026.2.14,2026.2.28\n" +
            "清明节;2026.4.4-2026.4.6\n" +
            "劳动节;2026.5.1-2026.5.5;2026.5.9\n" +
            "端午节;2026.6.19-2026.6.21\n" +
            "中秋节;2026.9.25-2026.9.27\n" +
            "国庆节;2026.10.1-2026.10.7;2026.9.20,2026.10.10\n" },
        { 2027,
            "元旦;2027.1.1-2027.1.3\n" +
            "春节;2027.2.5-2027.2.13;2027.1.31,2027.2.14\n" +
            "清明节;2027.4.3-2027.4.5\n" +
            "劳动节;2027.5.1-2027.5.5;2027.5.8\n" +
            "端午节;2027.6.9\n" +
            "中秋节;2027.9.15\n" +
            "国庆节;2027.10.1-2027.10.7;2027.9.26,2027.10.9\n" }
    };

    private static string CacheDir
    {
        get
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "KeycatDesktop", "Holidays");
            Directory.CreateDirectory(dir);
            return dir;
        }
    }

    public static void Start()
    {
        if (started) return;
        started = true;
        DateTime now = DateTime.Now;
        EnsureYearLoaded(now.Year);
        EnsureYearLoaded(now.Year + 1);
        ScheduleBackgroundRefresh(now, 8000);
    }

    // Called periodically on date rollover / daily tick so long-running sessions proactively pull
    // next year's calendar during Oct–Dec (long before Dec 31 / Jan 1!) without waiting for Jan 1.
    public static void CheckPeriodicRefresh(DateTime nowLocal)
    {
        DateTime nowUtc = DateTime.UtcNow;
        if ((nowUtc - lastPeriodicCheckUtc).TotalHours < 12.0) return;
        lastPeriodicCheckUtc = nowUtc;
        EnsureYearLoaded(nowLocal.Year);
        EnsureYearLoaded(nowLocal.Year + 1);
        ScheduleBackgroundRefresh(nowLocal, 0);
    }

    private static void ScheduleBackgroundRefresh(DateTime nowLocal, int delayMs)
    {
        int y = nowLocal.Year;
        int m = nowLocal.Month;
        int d = nowLocal.Day;
        ThreadPool.QueueUserWorkItem(delegate
        {
            try
            {
                if (delayMs > 0) Thread.Sleep(delayMs);
                RefreshYearIfStale(y, false);
                // From Oct 15 through Dec 31, aggressively pre-fetch next year's schedule
                // (State Council publishes next year's holidays in Oct/Nov/Dec).
                bool preNewYearWindow = (m == 10 && d >= 15) || m >= 11;
                RefreshYearIfStale(y + 1, preNewYearWindow);
            }
            catch (Exception) { }
        });
    }

    // --- Dynamic lunar + solar + astronomical solar-term outfit resolver ---
    public static HolidayOutfitKind GetTodayHolidayOutfit(DateTime today)
    {
        DateTime d = today.Date;
        // 1. Dynamic Chinese lunar festivals via ChineseLunisolarCalendar (handles leap months automatically)
        if (IsLunarSpringFestivalWindow(d)) return HolidayOutfitKind.SpringFestival;
        if (IsLunarDay(d, 1, 15)) return HolidayOutfitKind.LanternFestival;
        if (IsLunarDay(d, 5, 5)) return HolidayOutfitKind.DragonBoat;
        if (IsLunarDay(d, 7, 7)) return HolidayOutfitKind.Valentines;
        if (IsLunarDay(d, 8, 15)) return HolidayOutfitKind.MidAutumn;
        if (IsLunarDay(d, 9, 9)) return HolidayOutfitKind.DoubleNinth;
        if (IsLunarDay(d, 12, 8)) return HolidayOutfitKind.Laba;

        // 2. Dynamic astronomical solar-term check (Winter Solstice: Dec 21 or Dec 22)
        if (IsWinterSolstice(d)) return HolidayOutfitKind.WinterSolstice;

        // 3. Solar & community festivals
        if (d.Month == 1 && d.Day == 1) return HolidayOutfitKind.NewYear;
        if (d.Month == 2 && d.Day == 14) return HolidayOutfitKind.Valentines;
        if ((d.Month == 2 && d.Day == 22) || (d.Month == 8 && d.Day == 8)) return HolidayOutfitKind.CatDay;
        if (d.Month == 4 && d.Day == 1) return HolidayOutfitKind.AprilFools;
        if (d.Month == 5 && d.Day == 1) return HolidayOutfitKind.LaborDay;
        if (d.Month == 6 && d.Day == 1) return HolidayOutfitKind.ChildrensDay;
        if (d.Month == 10 && d.Day >= 1 && d.Day <= 3) return HolidayOutfitKind.NationalDay;
        if (d.Month == 10 && d.Day == 24) return HolidayOutfitKind.ProgrammerDay;
        if (d.Month == 10 && d.Day == 31) return HolidayOutfitKind.Halloween;
        if (d.Month == 12 && (d.Day == 24 || d.Day == 25)) return HolidayOutfitKind.Christmas;

        return HolidayOutfitKind.None;
    }

    public const int EvePreviewHour = 17;
    public const int EvePreviewMinute = 30;

    public static bool IsEvePreviewTime(DateTime nowLocal)
    {
        return nowLocal.Hour > EvePreviewHour
            || (nowLocal.Hour == EvePreviewHour && nowLocal.Minute >= EvePreviewMinute);
    }

    public static HolidayOutfitKind GetActiveHolidayOutfit(DateTime nowLocal)
    {
        bool isEve;
        return GetActiveHolidayOutfit(nowLocal, out isEve);
    }

    public static HolidayOutfitKind GetActiveHolidayOutfit(DateTime nowLocal, out bool isEvePreview)
    {
        isEvePreview = false;
        HolidayOutfitKind todayKind = GetTodayHolidayOutfit(nowLocal.Date);
        if (todayKind != HolidayOutfitKind.None) return todayKind;
        if (IsEvePreviewTime(nowLocal))
        {
            HolidayOutfitKind tomorrowKind = GetTodayHolidayOutfit(nowLocal.Date.AddDays(1));
            if (tomorrowKind != HolidayOutfitKind.None)
            {
                isEvePreview = true;
                return tomorrowKind;
            }
        }
        return HolidayOutfitKind.None;
    }

    internal static int GetWinterSolsticeDay(int year)
    {
        int y = year % 100;
        double c = year >= 2000 ? 21.94 : 22.60;
        int day = (int)(y * 0.2422 + c) - (y / 4);
        if (year == 1918 || year == 2021) day -= 1;
        return day;
    }

    private static bool IsWinterSolstice(DateTime d)
    {
        return d.Month == 12 && d.Day == GetWinterSolsticeDay(d.Year);
    }

    private static bool IsLunarSpringFestivalWindow(DateTime d)
    {
        // Eve (tomorrow is Lunar 1/1) through Lunar 1/3
        if (IsLunarDay(d.AddDays(1), 1, 1)) return true;
        if (IsLunarDay(d, 1, 1) || IsLunarDay(d, 1, 2) || IsLunarDay(d, 1, 3)) return true;
        return false;
    }

    private static bool IsLunarDay(DateTime d, int targetLunarMonth, int targetLunarDay)
    {
        try
        {
            if (d < Lunar.MinSupportedDateTime || d > Lunar.MaxSupportedDateTime) return false;
            int ly = Lunar.GetYear(d);
            int lm = Lunar.GetMonth(d);
            int ld = Lunar.GetDayOfMonth(d);
            int leap = Lunar.GetLeapMonth(ly);
            if (leap > 0)
            {
                if (lm == leap) return false; // skip leap month
                if (lm > leap) lm -= 1;
            }
            return lm == targetLunarMonth && ld == targetLunarDay;
        }
        catch (Exception) { return false; }
    }

    // --- Festival-day & D-1 17:30 pre-holiday evening greeting bubble (once per day/eve slot) ---
    public static ReminderNotice CheckTodayFestivalGreeting(DateTime nowLocal, string lastGreetKey)
    {
        bool isEvePreview;
        HolidayOutfitKind kind = GetActiveHolidayOutfit(nowLocal, out isEvePreview);
        if (kind == HolidayOutfitKind.None) return null;
        DateTime festDate = isEvePreview ? nowLocal.Date.AddDays(1) : nowLocal.Date;
        string key = nowLocal.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            + ":" + kind.ToString()
            + (isEvePreview ? ":eve" : "");
        if (string.Equals(lastGreetKey, key, StringComparison.Ordinal)) return null;

        bool altVariant = (kind == HolidayOutfitKind.SpringFestival && IsLunarDay(festDate.AddDays(1), 1, 1))
            || (kind == HolidayOutfitKind.Christmas && festDate.Month == 12 && festDate.Day == 24)
            || (kind == HolidayOutfitKind.Valentines && (festDate.Month != 2 || festDate.Day != 14))
            || (kind == HolidayOutfitKind.CatDay && festDate.Month == 2 && festDate.Day == 22);
        ReminderNotice n = BuildFestivalGreeting(kind, altVariant, isEvePreview);
        if (n != null) n.Key = key;
        return n;
    }

    internal static ReminderNotice BuildFestivalGreeting(HolidayOutfitKind kind, bool altVariant, bool isEvePreview = false)
    {
        if (kind == HolidayOutfitKind.None) return null;
        ReminderNotice n = new ReminderNotice
        {
            Badge = BubbleBadgeKind.HolidayGreet,
            AccentRgb = 0xD93829u
        };

        switch (kind)
        {
            case HolidayOutfitKind.SpringFestival:
                n.Title = altVariant ? "除夕快乐！小猫换上醒狮红围巾陪你守岁啦~" : "新春快乐！小猫戴着醒狮帽来给你拜年啦~";
                n.Subtitle = "祝你新岁平安喜乐、代码无 Bug、财源滚滚喵！";
                n.ButtonText = "新年快乐！";
                n.AccentRgb = 0xD93829u;
                break;
            case HolidayOutfitKind.MidAutumn:
                n.Title = "中秋快乐！小猫戴上兔耳朵备好月饼啦~";
                n.Subtitle = "今晚记得抬头看看圆月，祝你阖家团圆、万事顺遂喵！";
                n.ButtonText = "中秋快乐！";
                n.AccentRgb = 0xD98B1Eu;
                break;
            case HolidayOutfitKind.Halloween:
                n.Title = "万圣节快乐！不给小鱼干就捣蛋喵~";
                n.Subtitle = "巫师帽和发光南瓜灯都就位啦，今晚一起奇妙冒险吧！";
                n.ButtonText = "给你小鱼干";
                n.AccentRgb = 0x7E49B8u;
                break;
            case HolidayOutfitKind.Christmas:
                n.Title = altVariant ? "平安夜快乐！小猫挂好铃铛陪你等雪啦~" : "圣诞快乐！叮叮当，圣诞小猫来送祝福啦~";
                n.Subtitle = "愿你的冬天温暖又闪亮，想要的礼物都如愿喵！";
                n.ButtonText = "圣诞快乐！";
                n.AccentRgb = 0xCC3636u;
                break;
            case HolidayOutfitKind.NewYear:
                n.Title = "元旦快乐！一起迈进闪闪发光的新一年喵~";
                n.Subtitle = "派对帽和彩带都准备好了，今年也要多多指教呀！";
                n.ButtonText = "新年你好！";
                n.AccentRgb = 0xD9961Eu;
                break;
            case HolidayOutfitKind.DragonBoat:
                n.Title = "端午安康！小猫端来热乎乎的箬叶粽子啦~";
                n.Subtitle = "甜粽咸粽都好吃，祝你清风常伴、顺遂安康喵！";
                n.ButtonText = "端午安康！";
                n.AccentRgb = 0x2F8A4Cu;
                break;
            case HolidayOutfitKind.Valentines:
                n.Title = altVariant ? "七夕快乐！小猫捧着小红玫瑰来比心啦~" : "情人节快乐！小猫把小红玫瑰送给你喵~";
                n.Subtitle = "愿你每天都被温柔与偏爱包围，甜甜蜜蜜每一天！";
                n.ButtonText = "收下玫瑰~";
                n.AccentRgb = 0xE04E78u;
                break;
            case HolidayOutfitKind.ChildrensDay:
                n.Title = "儿童节快乐！小猫戴上竹蜻蜓带你去兜风~";
                n.Subtitle = "不管几岁，开心万岁，今天记得犒劳一下自己喵！";
                n.ButtonText = "童心未泯！";
                n.AccentRgb = 0xE59A18u;
                break;
            case HolidayOutfitKind.WinterSolstice:
                n.Title = "冬至大如年！热饺子甜汤圆都备好，小猫陪你暖暖过冬~";
                n.Subtitle = "南北甜咸都不落，小猫戴好护耳暖帽陪你暖暖和和别冻着喵！";
                n.ButtonText = "冬至安康！";
                n.AccentRgb = 0xC87838u;
                break;
            case HolidayOutfitKind.LanternFestival:
                n.Title = "元宵快乐！小猫挂起小宫灯、煮好热汤圆啦~";
                n.Subtitle = "祝你新的一年花好月圆、诸事圆满、甜甜蜜蜜喵！";
                n.ButtonText = "元宵快乐！";
                n.AccentRgb = 0xD94C30u;
                break;
            case HolidayOutfitKind.Laba:
                n.Title = "腊八安康！小猫熬好一碗热乎乎的腊八粥啦~";
                n.Subtitle = "过了腊八就是年，天冷记得喝碗热粥暖暖胃喵！";
                n.ButtonText = "喝碗热粥~";
                n.AccentRgb = 0xA83B32u;
                break;
            case HolidayOutfitKind.AprilFools:
                n.Title = "愚人节快乐！叮咚，小猫送你一个神秘礼盒喵~";
                n.Subtitle = "放心没有 Bug，只有一整天的好心情和轻松小惊喜！";
                n.ButtonText = "才不上当！";
                n.AccentRgb = 0x7852C4u;
                break;
            case HolidayOutfitKind.LaborDay:
                n.Title = "劳动节快乐！颁发给你的「模范打工人」小红花与小奖杯~";
                n.Subtitle = "辛苦啦！假期记得好好放空休息，把电量充满喵！";
                n.ButtonText = "劳动光荣！";
                n.AccentRgb = 0xD9503Au;
                break;
            case HolidayOutfitKind.CatDay:
                n.Title = altVariant ? "222 猫之日快乐！今天也是本喵的主场喵~" : "国际猫咪日快乐！戴上小鱼干皇冠接受rua摸~";
                n.Subtitle = "豪华猫罐头已经开好啦，感谢你每天带着我一起敲键盘！";
                n.ButtonText = "给本喵加餐！";
                n.AccentRgb = 0xDF9A20u;
                break;
            case HolidayOutfitKind.DoubleNinth:
                n.Title = "重阳安康！小猫泡好热菊花茶陪你赏秋啦~";
                n.Subtitle = "岁岁重阳，愿你和家人都健康平安、顺心自在喵！";
                n.ButtonText = "重阳安康！";
                n.AccentRgb = 0xCC8220u;
                break;
            case HolidayOutfitKind.NationalDay:
                n.Title = "国庆快乐！小猫戴上红金星帽陪你一起放烟花啦~";
                n.Subtitle = "祝祖国繁荣昌盛，也祝你假期玩得尽兴、一路好心情喵！";
                n.ButtonText = "国庆快乐！";
                n.AccentRgb = 0xD6342Cu;
                break;
            case HolidayOutfitKind.ProgrammerDay:
                n.Title = "1024 程序员节快乐！Debug 小黄鸭和像素护目镜已就位~";
                n.Subtitle = "愿你写的每行代码一次编译通过、永不加班、需求不改喵！";
                n.ButtonText = "0 Bug！";
                n.AccentRgb = 0x1F9C8Au;
                break;
            default:
                return null;
        }
        if (isEvePreview)
        {
            string eveTitle = GetFestivalEveTitle(kind, altVariant);
            if (!string.IsNullOrEmpty(eveTitle)) n.Title = eveTitle;
        }
        return n;
    }

    private static string GetFestivalEveTitle(HolidayOutfitKind kind, bool altVariant)
    {
        string name;
        string wish;
        switch (kind)
        {
            case HolidayOutfitKind.SpringFestival:
                name = altVariant ? "除夕" : "春节";
                wish = altVariant ? "除夕团圆" : "新春快乐";
                break;
            case HolidayOutfitKind.MidAutumn:
                name = "中秋节";
                wish = "中秋快乐";
                break;
            case HolidayOutfitKind.Halloween:
                name = "万圣节";
                wish = "万圣节快乐";
                break;
            case HolidayOutfitKind.Christmas:
                name = altVariant ? "平安夜" : "圣诞节";
                wish = altVariant ? "平安喜乐" : "圣诞快乐";
                break;
            case HolidayOutfitKind.NewYear:
                name = "元旦";
                wish = "新年快乐";
                break;
            case HolidayOutfitKind.DragonBoat:
                name = "端午节";
                wish = "端午安康";
                break;
            case HolidayOutfitKind.Valentines:
                name = altVariant ? "七夕" : "情人节";
                wish = altVariant ? "七夕快乐" : "情人节快乐";
                break;
            case HolidayOutfitKind.ChildrensDay:
                name = "儿童节";
                wish = "儿童节快乐";
                break;
            case HolidayOutfitKind.WinterSolstice:
                name = "冬至";
                wish = "冬至安康";
                break;
            case HolidayOutfitKind.LanternFestival:
                name = "元宵节";
                wish = "元宵快乐";
                break;
            case HolidayOutfitKind.Laba:
                name = "腊八节";
                wish = "腊八安康";
                break;
            case HolidayOutfitKind.AprilFools:
                name = "愚人节";
                wish = "愚人节快乐";
                break;
            case HolidayOutfitKind.LaborDay:
                name = "劳动节";
                wish = "劳动节快乐";
                break;
            case HolidayOutfitKind.CatDay:
                name = altVariant ? "222 猫之日" : "国际猫咪日";
                wish = altVariant ? "猫之日快乐" : "猫咪日快乐";
                break;
            case HolidayOutfitKind.DoubleNinth:
                name = "重阳节";
                wish = "重阳安康";
                break;
            case HolidayOutfitKind.NationalDay:
                name = "国庆节";
                wish = "国庆快乐";
                break;
            case HolidayOutfitKind.ProgrammerDay:
                name = "1024 程序员节";
                wish = "程序员节快乐";
                break;
            default:
                return null;
        }
        return "明天就是" + name + "啦！小猫提前换装祝你" + wish + "~";
    }

    internal static List<HolidayEntry> GetAllKnownHolidayEntries()
    {
        List<HolidayEntry> all = new List<HolidayEntry>();
        int[] years = new int[] { 2025, 2026, 2027 };
        for (int i = 0; i < years.Length; ++i)
            all.AddRange(GetEntriesForYear(years[i]));
        return all;
    }

    internal static ReminderNotice BuildHolidayEveNotice(HolidayEntry h)
    {
        if (h == null) return null;
        string span = h.StartDate == h.EndDate
            ? FormatMonthDay(h.StartDate)
            : FormatMonthDay(h.StartDate) + " ~ " + FormatMonthDay(h.EndDate);
        string title = "明天起" + h.Name + "放假：" + span + "（共 " + h.Days + " 天）";
        string sub;
        if (h.Workdays.Count > 0)
        {
            StringBuilder sb = new StringBuilder("调休上班：");
            for (int w = 0; w < h.Workdays.Count; ++w)
            {
                if (w > 0) sb.Append("、");
                sb.Append(FormatMonthDay(h.Workdays[w]));
                sb.Append("（").Append(ChineseWeekday(h.Workdays[w].DayOfWeek)).Append("）");
            }
            sub = sb.ToString();
        }
        else
        {
            sub = "本次放假无需调休，安心计划假期喵~";
        }
        return new ReminderNotice
        {
            Key = h.StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ":" + h.Name,
            Title = title,
            Subtitle = sub,
            ButtonText = "知道啦喵~",
            Badge = BubbleBadgeKind.HolidayRest,
            AccentRgb = 0xD63E34u
        };
    }

    internal static ReminderNotice BuildWorkdayEveNotice(HolidayEntry h, DateTime workday)
    {
        if (h == null) return null;
        return new ReminderNotice
        {
            Key = workday.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Title = "明天（" + ChineseWeekday(workday.DayOfWeek) + "）为" + h.Name + "调休上班日",
            Subtitle = "别忘了定好闹钟、早点休息，明天继续陪你喵~",
            ButtonText = "定好啦",
            Badge = BubbleBadgeKind.HolidayWork,
            AccentRgb = 0x2563EBu
        };
    }

    // --- Day-before-holiday reminder (shows holiday span + makeup workdays) ---
    public static ReminderNotice CheckHolidayEveReminder(DateTime nowLocal, string lastHolidayKey)
    {
        DateTime tomorrow = nowLocal.Date.AddDays(1);
        List<HolidayEntry> list = GetEntriesForYear(tomorrow.Year);
        for (int i = 0; i < list.Count; ++i)
        {
            HolidayEntry h = list[i];
            if (h.StartDate.Date != tomorrow) continue;

            string key = h.StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ":" + h.Name;
            if (string.Equals(lastHolidayKey, key, StringComparison.Ordinal)) return null;
            return BuildHolidayEveNotice(h);
        }
        return null;
    }

    // --- Evening-before-makeup-workday reminder (after 17:30) ---
    public static ReminderNotice CheckMakeupWorkdayEveReminder(DateTime nowLocal, string lastWorkdayKey)
    {
        if (nowLocal.Hour < 17 || (nowLocal.Hour == 17 && nowLocal.Minute < 30)) return null;
        DateTime tomorrow = nowLocal.Date.AddDays(1);
        List<HolidayEntry> list = GetEntriesForYear(tomorrow.Year);
        List<HolidayEntry> combined = new List<HolidayEntry>(list);
        if (tomorrow.Month == 12) combined.AddRange(GetEntriesForYear(tomorrow.Year + 1));
        else if (tomorrow.Month == 1) combined.AddRange(GetEntriesForYear(tomorrow.Year - 1));

        for (int i = 0; i < combined.Count; ++i)
        {
            HolidayEntry h = combined[i];
            for (int w = 0; w < h.Workdays.Count; ++w)
            {
                if (h.Workdays[w].Date != tomorrow) continue;
                string key = tomorrow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                if (string.Equals(lastWorkdayKey, key, StringComparison.Ordinal)) return null;
                return BuildWorkdayEveNotice(h, tomorrow);
            }
        }
        return null;
    }

    private static List<HolidayEntry> GetEntriesForYear(int year)
    {
        EnsureYearLoaded(year);
        lock (Sync)
        {
            List<HolidayEntry> list;
            return CacheByYear.TryGetValue(year, out list) ? list : new List<HolidayEntry>();
        }
    }

    private static void EnsureYearLoaded(int year)
    {
        lock (Sync)
        {
            if (CacheByYear.ContainsKey(year)) return;
        }
        string text = null;
        try
        {
            string path = Path.Combine(CacheDir, year.ToString(CultureInfo.InvariantCulture) + ".txt");
            if (File.Exists(path)) text = File.ReadAllText(path, Encoding.UTF8);
        }
        catch (Exception) { }

        if (string.IsNullOrEmpty(text))
        {
            string builtIn;
            if (BuiltInYears.TryGetValue(year, out builtIn)) text = builtIn;
        }
        List<HolidayEntry> parsed = ParseCalendarText(text);
        lock (Sync)
        {
            CacheByYear[year] = parsed;
        }
    }

    private static void RefreshYearIfStale(int year, bool preNewYearWindow)
    {
        try
        {
            string path = Path.Combine(CacheDir, year.ToString(CultureInfo.InvariantCulture) + ".txt");
            bool cached = File.Exists(path);
            double maxAgeDays = preNewYearWindow ? 7.0 : 30.0;
            if (cached && (DateTime.UtcNow - File.GetLastWriteTimeUtc(path)).TotalDays < maxAgeDays)
                return;

            lock (Sync)
            {
                DateTime prev;
                if (LastFetchAttemptUtc.TryGetValue(year, out prev))
                {
                    double minRetryHours = preNewYearWindow ? 12.0 : 24.0;
                    if ((DateTime.UtcNow - prev).TotalHours < minRetryHours) return;
                }
                LastFetchAttemptUtc[year] = DateTime.UtcNow;
            }

            string[] urls = new string[]
            {
                string.Format(CultureInfo.InvariantCulture, JsDelivrDataUrlFmt, year),
                string.Format(CultureInfo.InvariantCulture, GitHubDataUrlFmt, year)
            };
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | (SecurityProtocolType)768 | SecurityProtocolType.Tls;

            for (int u = 0; u < urls.Length; ++u)
            {
                try
                {
                    HttpWebRequest req = (HttpWebRequest)WebRequest.Create(urls[u]);
                    req.UserAgent = "KeycatDesktop/" + UpdateManager.CurrentVersionText;
                    req.Timeout = 8000;
                    req.ReadWriteTimeout = 8000;
                    using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                    {
                        if (resp.StatusCode != HttpStatusCode.OK) continue;
                        string body;
                        using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                            body = sr.ReadToEnd();
                        List<HolidayEntry> parsed = ParseCalendarText(body);
                        if (parsed.Count > 0)
                        {
                            File.WriteAllText(path, body, Encoding.UTF8);
                            lock (Sync) { CacheByYear[year] = parsed; }
                            DebugLog.Write("HOL", "Refreshed " + year + " holiday calendar (" + parsed.Count + " entries) from " + (u == 0 ? "jsDelivr" : "GitHub"));
                            return;
                        }
                    }
                }
                catch (Exception) { }
            }
        }
        catch (Exception) { }
    }

    internal static List<HolidayEntry> ParseCalendarText(string raw)
    {
        List<HolidayEntry> list = new List<HolidayEntry>();
        if (string.IsNullOrEmpty(raw)) return list;
        string[] lines = raw.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < lines.Length; ++i)
        {
            string line = lines[i];
            int comment = line.IndexOf("//", StringComparison.Ordinal);
            if (comment >= 0) line = line.Substring(0, comment);
            line = line.Trim();
            if (string.IsNullOrEmpty(line)) continue;

            string[] cols = line.Split(';');
            if (cols.Length < 2) continue;
            string name = cols[0].Trim();
            string range = cols[1].Trim();
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(range)) continue;

            DateTime start, end;
            int dash = range.IndexOf('-');
            if (dash > 0)
            {
                if (!TryParseDotDate(range.Substring(0, dash), out start)) continue;
                if (!TryParseDotDate(range.Substring(dash + 1), out end)) continue;
            }
            else
            {
                if (!TryParseDotDate(range, out start)) continue;
                end = start;
            }

            HolidayEntry entry = new HolidayEntry { Name = name, StartDate = start, EndDate = end };
            if (cols.Length >= 3)
            {
                string[] works = cols[2].Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                for (int w = 0; w < works.Length; ++w)
                {
                    DateTime wd;
                    if (TryParseDotDate(works[w], out wd)) entry.Workdays.Add(wd);
                }
            }
            list.Add(entry);
        }
        return list;
    }

    private static bool TryParseDotDate(string s, out DateTime dt)
    {
        dt = DateTime.MinValue;
        if (string.IsNullOrEmpty(s)) return false;
        string[] p = s.Trim().Split('.');
        int y, m, d;
        if (p.Length != 3 || !int.TryParse(p[0], out y) || !int.TryParse(p[1], out m) || !int.TryParse(p[2], out d))
            return false;
        try { dt = new DateTime(y, m, d); return true; }
        catch (Exception) { return false; }
    }

    private static string FormatMonthDay(DateTime d)
    {
        return d.Month.ToString(CultureInfo.InvariantCulture) + "." + d.Day.ToString(CultureInfo.InvariantCulture);
    }

    private static string ChineseWeekday(DayOfWeek dow)
    {
        switch (dow)
        {
            case DayOfWeek.Monday: return "周一";
            case DayOfWeek.Tuesday: return "周二";
            case DayOfWeek.Wednesday: return "周三";
            case DayOfWeek.Thursday: return "周四";
            case DayOfWeek.Friday: return "周五";
            case DayOfWeek.Saturday: return "周六";
            default: return "周日";
        }
    }
}
