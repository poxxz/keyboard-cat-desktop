using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Windows.Media;
using System.Xml.Linq;

// Storage for Workshop 2.0 (.catskin2 XML, auto-draft recovery, and .catpack zip backup/restore).
// Strictly ignores legacy v1 *.catskin files without deleting or modifying them.
internal static class SkinV2Store
{
    private const string DraftFileName = "_draft.catskin2";

    public static string SkinsDirectory
    {
        get
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "KeycatDesktop", "skins");
        }
    }

    private static string DraftPath { get { return Path.Combine(SkinsDirectory, DraftFileName); } }

    public static List<CatSkinV2Data> LoadAll()
    {
        List<CatSkinV2Data> list = new List<CatSkinV2Data>();
        try
        {
            if (!Directory.Exists(SkinsDirectory)) return list;
            string[] files = Directory.GetFiles(SkinsDirectory, "*.catskin2");
            Array.Sort(files, delegate(string a, string b)
            {
                return File.GetLastWriteTimeUtc(b).CompareTo(File.GetLastWriteTimeUtc(a));
            });
            for (int i = 0; i < files.Length; ++i)
            {
                string fn = Path.GetFileName(files[i]);
                if (string.Equals(fn, DraftFileName, StringComparison.OrdinalIgnoreCase)) continue;
                bool tooNew;
                string err;
                CatSkinV2Data d = LoadFile(files[i], out tooNew, out err);
                if (d != null) list.Add(d);
            }
        }
        catch { }
        return list;
    }

    public static CatSkinV2Data FindById(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        string path = PathForId(id);
        if (File.Exists(path))
        {
            bool tooNew; string err;
            CatSkinV2Data exact = LoadFile(path, out tooNew, out err);
            if (exact != null) return exact;
        }
        List<CatSkinV2Data> all = LoadAll();
        for (int i = 0; i < all.Count; ++i)
        {
            if (string.Equals(all[i].Id, id, StringComparison.OrdinalIgnoreCase)) return all[i];
        }
        return null;
    }

    public static CatSkinV2Data LoadFile(string path, out bool formatTooNew, out string error)
    {
        formatTooNew = false;
        error = null;
        try
        {
            XDocument doc = XDocument.Load(path);
            return CatSkinV2Data.FromXml(doc.Root, out formatTooNew, out error);
        }
        catch (Exception ex)
        {
            error = "读取皮肤文件失败：" + ex.Message;
            return null;
        }
    }

    public static bool Save(CatSkinV2Data skin)
    {
        if (skin == null) return false;
        try
        {
            Directory.CreateDirectory(SkinsDirectory);
            if (string.IsNullOrWhiteSpace(skin.Id)) skin.Id = CatSkinV2Data.NewId();
            SaveToFile(skin, PathForId(skin.Id));
            return true;
        }
        catch { return false; }
    }

    public static bool Delete(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;
        try
        {
            string p = PathForId(id);
            if (File.Exists(p)) { File.Delete(p); return true; }
        }
        catch { }
        return false;
    }

    public static void SaveToFile(CatSkinV2Data skin, string path)
    {
        string dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        XDocument doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), skin.ToXml());
        using (StreamWriter sw = new StreamWriter(path, false, new UTF8Encoding(false)))
        {
            doc.Save(sw);
        }
    }

    // Auto-draft recovery for Workshop 2.0
    public static bool HasDraft()
    {
        try { return File.Exists(DraftPath); } catch { return false; }
    }

    public static void SaveDraft(CatSkinV2Data skin)
    {
        if (skin == null) return;
        try { SaveToFile(skin, DraftPath); } catch { }
    }

    public static CatSkinV2Data LoadDraft()
    {
        if (!HasDraft()) return null;
        bool tooNew; string err;
        return LoadFile(DraftPath, out tooNew, out err);
    }

    public static void ClearDraft()
    {
        try { if (File.Exists(DraftPath)) File.Delete(DraftPath); } catch { }
    }

    // .catpack zip backup & restore using built-in System.IO.Compression.ZipArchive
    public static int ExportPack(string zipPath, IList<CatSkinV2Data> skins)
    {
        if (skins == null || skins.Count == 0) return 0;
        if (File.Exists(zipPath)) File.Delete(zipPath);
        int count = 0;
        using (ZipArchive archive = ZipFile.Open(zipPath, ZipArchiveMode.Create))
        {
            for (int i = 0; i < skins.Count; ++i)
            {
                CatSkinV2Data sk = skins[i];
                if (sk == null) continue;
                string entryName = SanitizeFileName(string.IsNullOrEmpty(sk.Id) ? ("skin_" + i) : sk.Id) + ".catskin2";
                ZipArchiveEntry entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);
                using (Stream st = entry.Open())
                using (StreamWriter sw = new StreamWriter(st, new UTF8Encoding(false)))
                {
                    new XDocument(new XDeclaration("1.0", "utf-8", "yes"), sk.ToXml()).Save(sw);
                }
                count++;
            }
        }
        return count;
    }

    public static List<CatSkinV2Data> InspectPack(string zipPath, out int skippedTooNew, out string error)
    {
        List<CatSkinV2Data> results = new List<CatSkinV2Data>();
        skippedTooNew = 0;
        error = null;
        try
        {
            using (ZipArchive archive = ZipFile.OpenRead(zipPath))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (!entry.Name.EndsWith(".catskin2", StringComparison.OrdinalIgnoreCase)) continue;
                    if (string.Equals(entry.Name, DraftFileName, StringComparison.OrdinalIgnoreCase)) continue;
                    using (Stream st = entry.Open())
                    {
                        XDocument doc = XDocument.Load(st);
                        bool tooNew; string err;
                        CatSkinV2Data d = CatSkinV2Data.FromXml(doc.Root, out tooNew, out err);
                        if (d != null) results.Add(d);
                        else if (tooNew) skippedTooNew++;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            error = "解析皮肤包失败：" + ex.Message;
        }
        return results;
    }

    public static bool HasConflict(CatSkinV2Data incoming)
    {
        if (incoming == null || string.IsNullOrWhiteSpace(incoming.Id)) return false;
        return FindById(incoming.Id) != null;
    }

    public static bool IsLowContrast(CatSkinV2Data skin)
    {
        if (skin == null) return false;
        if (skin.BodyPattern == SkinBodyPattern.None && skin.FacePattern == SkinFacePattern.None) return false;
        Color a = CatSkinData.ParseHex(skin.FurColor, Colors.Gray);
        Color b = CatSkinData.ParseHex(skin.AccentColor, Colors.DarkGray);
        double dr = (a.R - b.R) * 1.1;
        double dg = (a.G - b.G) * 1.2;
        double db = (a.B - b.B) * 0.9;
        return Math.Sqrt(dr * dr + dg * dg + db * db) < 46.0;
    }

    private static string PathForId(string id)
    {
        return Path.Combine(SkinsDirectory, SanitizeFileName(id) + ".catskin2");
    }

    private static string SanitizeFileName(string raw)
    {
        StringBuilder sb = new StringBuilder();
        string s = string.IsNullOrEmpty(raw) ? "skin2" : raw;
        for (int i = 0; i < s.Length; ++i)
        {
            char c = s[i];
            if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_' || c == '-')
                sb.Append(c);
        }
        return sb.Length > 0 ? sb.ToString() : "skin2";
    }
}
