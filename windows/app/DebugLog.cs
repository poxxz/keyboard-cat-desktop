using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

// Opt-in real-time diagnostic logger toggled from the hidden Developer Debug Console.
// Zero allocation / zero disk I/O when Enabled == false.
internal static class DebugLog
{
    private const int MaxBufferedLines = 400;
    private static readonly object Sync = new object();
    private static readonly Queue<string> Ring = new Queue<string>();
    private static volatile bool enabled;

    public static bool Enabled { get { return enabled; } }

    public static event Action<string> LineAdded;

    public static string LogFilePath
    {
        get
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "KeycatDesktop", "debug.log");
        }
    }

    public static void SetEnabled(bool on)
    {
        if (enabled == on) return;
        if (on)
        {
            enabled = true;
            Write("SYS", "===== 开始实时日志采集 v" + UpdateManager.CurrentDisplayVersion + " =====");
            Write("SYS", "日志文件: " + LogFilePath);
        }
        else
        {
            Write("SYS", "===== 已停止实时日志采集 =====");
            enabled = false;
        }
    }

    public static void Write(string category, string message)
    {
        if (!enabled) return;
        string line = DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture)
            + " [" + (category ?? "LOG") + "] " + (message ?? "");
        lock (Sync)
        {
            Ring.Enqueue(line);
            while (Ring.Count > MaxBufferedLines) Ring.Dequeue();
            try
            {
                string path = LogFilePath;
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.AppendAllText(path, line + Environment.NewLine, new UTF8Encoding(false));
            }
            catch (Exception) { }
        }
        Action<string> handler = LineAdded;
        if (handler != null)
        {
            try { handler(line); } catch (Exception) { }
        }
    }

    public static string GetSnapshot()
    {
        lock (Sync)
        {
            if (Ring.Count == 0) return "";
            StringBuilder sb = new StringBuilder();
            foreach (string line in Ring) sb.AppendLine(line);
            return sb.ToString();
        }
    }

    public static void Clear()
    {
        lock (Sync)
        {
            Ring.Clear();
            try
            {
                string path = LogFilePath;
                if (File.Exists(path)) File.WriteAllText(path, "", new UTF8Encoding(false));
            }
            catch (Exception) { }
        }
    }

    public static void OpenLogFolder()
    {
        try
        {
            string path = LogFilePath;
            string dir = Path.GetDirectoryName(path);
            Directory.CreateDirectory(dir);
            if (File.Exists(path))
                Process.Start("explorer.exe", "/select,\"" + path + "\"");
            else
                Process.Start("explorer.exe", "\"" + dir + "\"");
        }
        catch (Exception) { }
    }
}
