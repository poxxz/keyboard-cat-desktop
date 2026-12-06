using System;
using System.Globalization;
using System.IO;
using System.Xml.Linq;

internal sealed class Preferences
{
    public const int MinPercent = 1, MaxPercent = 200;
    public double X = double.NaN, Y = double.NaN, Scale = 1.0;
    public bool Labels = true, ClickThrough = false, OnTop = true, PasswordMode = true, AutoCheckUpdate = true, AutoHideFullscreen = false;
    public int IdleMinutes = 5;
    public string StatsDate = "";
    public int TodayKeyCount = 0, TodayBurstCount = 0;
    public bool ContextInteraction = true, MusicInteraction = true, VideoInteraction = true, AppInteraction = true;
    public bool MealReminder = true;
    public string LunchTime = "11:45";
    public string DinnerTime = "17:45";
    public string CustomMealText = "";
    public string LastLunchDate = "";
    public string LastDinnerDate = "";
    public int BreakReminderMinutes = 45;
    public string LastSeenReleaseNotesVersion = "";
    public string LastHolidayRemindKey = "";
    public string LastWorkdayRemindDate = "";
    public string LastFestivalGreetKey = "";
    public CatStyle Cat = CatStyle.Wednesday;
    public string CustomSkinId = "";
    public bool SeenWorkshopV2Notice = false;
    public KeyboardStyle Keyboard = KeyboardStyle.Classic;
    public MouseStyle Mouse = MouseStyle.Classic;
    public GamepadStyle Gamepad = GamepadStyle.Xbox;
    public GamepadMode Mode = GamepadMode.Auto;
    private static string FileName
    {
        get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                  "KeycatDesktop", "preferences.xml"); }
    }
    public static Preferences Load()
    {
        Preferences p = new Preferences();
        try
        {
            if (File.Exists(FileName))
            {
                XElement root = XElement.Load(FileName);
                p.X = (double?)root.Attribute("x") ?? double.NaN;
                p.Y = (double?)root.Attribute("y") ?? double.NaN;
                double scale;
                if (double.TryParse((string)root.Attribute("scale"), NumberStyles.Float,
                                    CultureInfo.InvariantCulture, out scale) && Finite(scale))
                    p.Scale = Math.Max(MinPercent / 100.0, Math.Min(MaxPercent / 100.0, scale));
                p.Labels = (bool?)root.Attribute("labels") ?? true;
                p.ClickThrough = (bool?)root.Attribute("clickThrough") ?? false;
                p.OnTop = (bool?)root.Attribute("onTop") ?? true;
                p.PasswordMode = (bool?)root.Attribute("passwordMode") ?? true;
                p.AutoCheckUpdate = (bool?)root.Attribute("autoCheckUpdate") ?? true;
                p.AutoHideFullscreen = (bool?)root.Attribute("autoHideFullscreen") ?? false;
                int idle = (int?)root.Attribute("idleMinutes") ?? 5;
                p.IdleMinutes = Math.Max(0, Math.Min(60, idle));
                string today = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                p.StatsDate = ((string)root.Attribute("statsDate") ?? "").Trim();
                if (p.StatsDate == today)
                {
                    p.TodayKeyCount = Math.Max(0, (int?)root.Attribute("todayKeyCount") ?? 0);
                    p.TodayBurstCount = Math.Max(0, (int?)root.Attribute("todayBurstCount") ?? 0);
                }
                else
                {
                    p.StatsDate = today;
                    p.TodayKeyCount = 0;
                    p.TodayBurstCount = 0;
                }
                p.ContextInteraction = (bool?)root.Attribute("contextInteraction") ?? true;
                p.MusicInteraction = (bool?)root.Attribute("musicInteraction") ?? true;
                p.VideoInteraction = (bool?)root.Attribute("videoInteraction") ?? true;
                p.AppInteraction = (bool?)root.Attribute("appInteraction") ?? true;
                p.MealReminder = (bool?)root.Attribute("mealReminder") ?? true;
                p.LunchTime = NormalizeTime((string)root.Attribute("lunchTime"), "11:45");
                p.DinnerTime = NormalizeTime((string)root.Attribute("dinnerTime"), "17:45");
                p.CustomMealText = ((string)root.Attribute("customMealText") ?? "").Trim();
                if (p.CustomMealText.Length > 48) p.CustomMealText = p.CustomMealText.Substring(0, 48);
                p.LastLunchDate = ((string)root.Attribute("lastLunchDate") ?? "").Trim();
                p.LastDinnerDate = ((string)root.Attribute("lastDinnerDate") ?? "").Trim();
                int brk = (int?)root.Attribute("breakReminderMinutes") ?? 45;
                p.BreakReminderMinutes = Math.Max(0, Math.Min(180, brk));
                p.LastSeenReleaseNotesVersion = ((string)root.Attribute("lastSeenReleaseNotesVersion") ?? "").Trim();
                p.LastHolidayRemindKey = ((string)root.Attribute("lastHolidayRemindKey") ?? "").Trim();
                p.LastWorkdayRemindDate = ((string)root.Attribute("lastWorkdayRemindDate") ?? "").Trim();
                p.LastFestivalGreetKey = ((string)root.Attribute("lastFestivalGreetKey") ?? "").Trim();
                p.Cat = ReadStyle(root, "catStyle", p.Cat);
                if (p.Cat == CatStyle.Black) p.Cat = CatStyle.Wednesday;
                p.CustomSkinId = ((string)root.Attribute("customSkinId") ?? "").Trim();
                p.SeenWorkshopV2Notice = (bool?)root.Attribute("seenWorkshopV2Notice") ?? false;
                p.Keyboard = ReadStyle(root, "keyboard", p.Keyboard);
                p.Mouse = ReadStyle(root, "mouse", p.Mouse);
                p.Gamepad = ReadStyle(root, "gamepad", p.Gamepad);
                p.Mode = ReadStyle(root, "gamepadMode", p.Mode);
            }
        }
        catch (Exception) { return new Preferences(); }
        return p;
    }
    public static string NormalizeTime(string raw, string fallback)
    {
        int h, m;
        if (TryParseHourMinute(raw, out h, out m))
            return string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}", h, m);
        return fallback;
    }
    public static bool TryParseHourMinute(string raw, out int hour, out int minute)
    {
        hour = 0; minute = 0;
        if (string.IsNullOrEmpty(raw)) return false;
        string[] parts = raw.Trim().Split(':');
        if (parts.Length != 2) return false;
        if (!int.TryParse(parts[0], out hour) || !int.TryParse(parts[1], out minute)) return false;
        return hour >= 0 && hour <= 23 && minute >= 0 && minute <= 59;
    }
    public static bool Finite(double number) { return !double.IsInfinity(number) && !double.IsNaN(number); }
    private static T ReadStyle<T>(XElement settings, string attribute, T fallback) where T : struct
    {
        T value;
        return Enum.TryParse((string)settings.Attribute(attribute), out value) && Enum.IsDefined(typeof(T), value)
            ? value : fallback;
    }
    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FileName));
            var settings = new XElement("cat", new XAttribute("x", X), new XAttribute("y", Y),
                new XAttribute("scale", Scale), new XAttribute("labels", Labels),
                new XAttribute("clickThrough", ClickThrough), new XAttribute("onTop", OnTop),
                new XAttribute("passwordMode", PasswordMode), new XAttribute("autoCheckUpdate", AutoCheckUpdate),
                new XAttribute("autoHideFullscreen", AutoHideFullscreen),
                new XAttribute("idleMinutes", IdleMinutes),
                new XAttribute("statsDate", StatsDate ?? ""),
                new XAttribute("todayKeyCount", TodayKeyCount),
                new XAttribute("todayBurstCount", TodayBurstCount),
                new XAttribute("contextInteraction", ContextInteraction),
                new XAttribute("musicInteraction", MusicInteraction),
                new XAttribute("videoInteraction", VideoInteraction),
                new XAttribute("appInteraction", AppInteraction),
                new XAttribute("mealReminder", MealReminder),
                new XAttribute("lunchTime", LunchTime ?? "11:45"),
                new XAttribute("dinnerTime", DinnerTime ?? "17:45"),
                new XAttribute("customMealText", CustomMealText ?? ""),
                new XAttribute("lastLunchDate", LastLunchDate ?? ""),
                new XAttribute("lastDinnerDate", LastDinnerDate ?? ""),
                new XAttribute("breakReminderMinutes", BreakReminderMinutes),
                new XAttribute("lastSeenReleaseNotesVersion", LastSeenReleaseNotesVersion ?? ""),
                new XAttribute("lastHolidayRemindKey", LastHolidayRemindKey ?? ""),
                new XAttribute("lastWorkdayRemindDate", LastWorkdayRemindDate ?? ""),
                new XAttribute("lastFestivalGreetKey", LastFestivalGreetKey ?? ""),
                new XAttribute("catStyle", Cat), new XAttribute("customSkinId", CustomSkinId ?? ""),
                new XAttribute("seenWorkshopV2Notice", SeenWorkshopV2Notice),
                new XAttribute("keyboard", Keyboard), new XAttribute("mouse", Mouse),
                new XAttribute("gamepad", Gamepad), new XAttribute("gamepadMode", Mode));
            string tmp = FileName + ".tmp";
            settings.Save(tmp);
            if (File.Exists(FileName)) File.Replace(tmp, FileName, null);
            else File.Move(tmp, FileName);
        }
        catch (UnauthorizedAccessException) { }
        catch (IOException) { }
    }
}
