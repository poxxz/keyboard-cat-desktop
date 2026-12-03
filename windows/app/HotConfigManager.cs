using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

// Background zero-restart JSON hot-config manager.
// Silently refreshes optional lightweight rules (extra non-game apps, extra office apps, holiday overrides)
// from Gitee raw (fallback GitHub raw) with 6-hour local disk caching in %AppData%\KeycatDesktop\hot-config.json.
internal static class HotConfigManager
{
    private const string GiteeRawUrl = "https://gitee.com/poxxz/keyboard-cat-desktop/raw/main/windows/app/hot-config.json";
    private const string GitHubRawUrl = "https://raw.githubusercontent.com/poxxz/keyboard-cat-desktop/main/windows/app/hot-config.json";

    private static readonly object Sync = new object();
    private static HashSet<string> extraNonGameProcs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private static Dictionary<string, string> extraOfficeProcs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    private static bool started;

    private static string CachePath
    {
        get
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "KeycatDesktop");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "hot-config.json");
        }
    }

    public static void Start()
    {
        if (started) return;
        started = true;
        LoadFromDisk();
        ThreadPool.QueueUserWorkItem(delegate
        {
            try
            {
                Thread.Sleep(6000);
                RefreshIfStale();
            }
            catch (Exception) { }
        });
    }

    public static bool IsExtraNonGameProcess(string procLower)
    {
        if (string.IsNullOrEmpty(procLower)) return false;
        lock (Sync) { return extraNonGameProcs.Contains(procLower); }
    }

    public static string MatchExtraOfficeProcess(string procLower)
    {
        if (string.IsNullOrEmpty(procLower)) return "";
        lock (Sync)
        {
            string display;
            return extraOfficeProcs.TryGetValue(procLower, out display) ? display : "";
        }
    }

    private static void LoadFromDisk()
    {
        try
        {
            string path = CachePath;
            if (File.Exists(path))
                ApplyJson(File.ReadAllText(path, Encoding.UTF8));
        }
        catch (Exception) { }
    }

    private static void RefreshIfStale()
    {
        try
        {
            string path = CachePath;
            if (File.Exists(path))
            {
                DateTime mtime = File.GetLastWriteTimeUtc(path);
                if ((DateTime.UtcNow - mtime).TotalHours < 6.0) return;
            }
            string json = DownloadText(GiteeRawUrl);
            if (string.IsNullOrEmpty(json)) json = DownloadText(GitHubRawUrl);
            if (string.IsNullOrEmpty(json) || json.IndexOf('{') < 0) return;
            File.WriteAllText(path, json, Encoding.UTF8);
            ApplyJson(json);
        }
        catch (Exception) { }
    }

    private static void ApplyJson(string json)
    {
        if (string.IsNullOrEmpty(json)) return;
        HashSet<string> nonGame = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        Dictionary<string, string> office = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        Match arrMatch = Regex.Match(json, "\"extraNonGameProcesses\"\\s*:\\s*\\[(.*?)\\]", RegexOptions.Singleline);
        if (arrMatch.Success)
        {
            MatchCollection items = Regex.Matches(arrMatch.Groups[1].Value, "\"([^\"]+)\"");
            for (int i = 0; i < items.Count; ++i)
            {
                string val = items[i].Groups[1].Value.Trim().ToLowerInvariant();
                if (!string.IsNullOrEmpty(val)) nonGame.Add(val);
            }
        }

        Match objMatch = Regex.Match(json, "\"extraOfficeProcesses\"\\s*:\\s*\\{(.*?)\\}", RegexOptions.Singleline);
        if (objMatch.Success)
        {
            MatchCollection pairs = Regex.Matches(objMatch.Groups[1].Value, "\"([^\"]+)\"\\s*:\\s*\"([^\"]+)\"");
            for (int i = 0; i < pairs.Count; ++i)
            {
                string k = pairs[i].Groups[1].Value.Trim().ToLowerInvariant();
                string v = pairs[i].Groups[2].Value.Trim();
                if (!string.IsNullOrEmpty(k) && !string.IsNullOrEmpty(v)) office[k] = v;
            }
        }

        lock (Sync)
        {
            extraNonGameProcs = nonGame;
            extraOfficeProcs = office;
        }
    }

    private static string DownloadText(string url)
    {
        try
        {
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | (SecurityProtocolType)768 | SecurityProtocolType.Tls;
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.UserAgent = "KeycatDesktop/" + UpdateManager.CurrentVersionText;
            req.Timeout = 7000;
            req.ReadWriteTimeout = 7000;
            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
            {
                if (resp.StatusCode != HttpStatusCode.OK) return null;
                using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                    return sr.ReadToEnd();
            }
        }
        catch (Exception) { return null; }
    }
}
