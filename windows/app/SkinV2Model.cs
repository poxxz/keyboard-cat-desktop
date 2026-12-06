using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Media;
using System.Xml.Linq;

public enum SkinV2Mode { Recolor, Build }
public enum SkinV2HeadShape { Standard, Chubby, MaineCoon }
public enum SkinV2EarShape { Pointed, Lynx, Fold, Rounded }
public enum SkinV2BodyShape { Standard, Chubby, MaineCoon, FluffyLong }
public enum SkinV2TailShape { Sleek, Plume, ThickPlush, BobtailPom }
public enum SkinV2PupilStyle { Oval, Round, Bead, Slit, Star, Heart, Crescent }

public enum SkinV2NeckAcc { None, BowTie, CollarBell, Scarf, Tie }
public enum SkinV2HeadAcc { None, Beret, Crown, WizardHat, HeadRibbon, HeadOrange, Halo, DevilHorns, Ahoge, Glasses }
public enum SkinV2BackAcc { None, AngelWings, DevilWings, Cape, Backpack }

public sealed class SkinV2Adjust
{
    public double FaceWidth = 1.0;    // [0.88, 1.16]
    public double FaceHeight = 1.0;   // [0.88, 1.14]
    public double EarScale = 1.0;     // [0.80, 1.24]
    public double EarSpread = 0.0;    // [-6.0, +6.0]
    public double EyeSize = 1.0;      // [0.82, 1.18]
    public double EyeSpread = 0.0;    // [-3.5, +3.5]
    public double EyeTilt = 0.0;      // [-10.0, +10.0]
    public double BodyWidth = 1.0;    // [0.88, 1.18]
    public double BodyHeight = 1.0;   // [0.90, 1.12]
    public double TailLength = 1.0;   // [0.78, 1.24]
    public double TailThick = 1.0;    // [0.78, 1.28]
    public double RuffScale = 1.0;    // [0.75, 1.28]

    public void ClampAll()
    {
        FaceWidth = Clamp(FaceWidth, 0.88, 1.16);
        FaceHeight = Clamp(FaceHeight, 0.88, 1.14);
        EarScale = Clamp(EarScale, 0.80, 1.24);
        EarSpread = Clamp(EarSpread, -6.0, 6.0);
        EyeSize = Clamp(EyeSize, 0.82, 1.18);
        EyeSpread = Clamp(EyeSpread, -3.5, 3.5);
        EyeTilt = Clamp(EyeTilt, -10.0, 10.0);
        BodyWidth = Clamp(BodyWidth, 0.88, 1.18);
        BodyHeight = Clamp(BodyHeight, 0.90, 1.12);
        TailLength = Clamp(TailLength, 0.78, 1.24);
        TailThick = Clamp(TailThick, 0.78, 1.28);
        RuffScale = Clamp(RuffScale, 0.75, 1.28);
    }

    public void Reset()
    {
        FaceWidth = 1.0; FaceHeight = 1.0; EarScale = 1.0; EarSpread = 0.0;
        EyeSize = 1.0; EyeSpread = 0.0; EyeTilt = 0.0;
        BodyWidth = 1.0; BodyHeight = 1.0; TailLength = 1.0; TailThick = 1.0; RuffScale = 1.0;
    }

    public SkinV2Adjust Clone()
    {
        return (SkinV2Adjust)MemberwiseClone();
    }

    private static double Clamp(double v, double lo, double hi)
    {
        if (double.IsNaN(v) || double.IsInfinity(v)) return (lo + hi) * 0.5;
        return v < lo ? lo : (v > hi ? hi : v);
    }
}

public sealed class CatSkinV2Data
{
    public const int CurrentFormat = 2;
    public const string MinSupportedVersion = "2.0.0";

    public string Id = "";
    public string Name = "我的小猫";
    public SkinV2Mode Mode = SkinV2Mode.Recolor;
    public CatStyle BaseCat = CatStyle.PhotoTabby;

    // Decoupled build parts
    public SkinV2HeadShape HeadShape = SkinV2HeadShape.MaineCoon;
    public SkinV2EarShape EarLeft = SkinV2EarShape.Lynx;
    public SkinV2EarShape EarRight = SkinV2EarShape.Lynx;
    public SkinV2BodyShape BodyShape = SkinV2BodyShape.MaineCoon;
    public SkinV2TailShape TailShape = SkinV2TailShape.Plume;
    public SkinFacePattern FacePattern = SkinFacePattern.TabbyM;
    public SkinBodyPattern BodyPattern = SkinBodyPattern.ClassicSwirl;
    public SkinBellyStyle BellyStyle = SkinBellyStyle.Ruff;
    public SkinPawStyle PawStyle = SkinPawStyle.TabbyBracelets;
    public SkinTailStyle TailPattern = SkinTailStyle.TabbyRings;
    public bool ShowRuff = true;
    public bool DarkEarTips = true;

    // Palette
    public string FurColor = "#B4BAC2";
    public string AccentColor = "#4C515A";
    public string MuzzleColor = "#EFF1F4";
    public string RuffColor = "#EFF1F4";
    public string BellyColor = "#EFF1F4";
    public string PawColor = "#EFF1F4";
    public string InnerEarColor = "#E4A8AA";
    public string NoseColor = "#D67A82";
    public string WhiskerColor = "#F5F7FA";
    public string LeftEyeColor = "#72C65A";
    public string RightEyeColor = "#72C65A";
    public bool Heterochromia;
    public bool HeteroEars;
    public string EarLeftColor = "#B4BAC2";
    public string EarRightColor = "#B4BAC2";
    public SkinV2PupilStyle PupilStyle = SkinV2PupilStyle.Oval;

    // 12 Adjust sliders
    public SkinV2Adjust Adjust = new SkinV2Adjust();

    // 3 non-exclusive accessory slots
    public SkinV2NeckAcc NeckAcc = SkinV2NeckAcc.None;
    public string NeckAccColor = "#E25464";
    public SkinV2HeadAcc HeadAcc = SkinV2HeadAcc.None;
    public string HeadAccColor = "#C24654";
    public SkinV2BackAcc BackAcc = SkinV2BackAcc.None;
    public string BackAccColor = "#FFF7EC";

    public CatSkinV2Data Clone()
    {
        CatSkinV2Data c = (CatSkinV2Data)MemberwiseClone();
        c.Adjust = Adjust != null ? Adjust.Clone() : new SkinV2Adjust();
        return c;
    }

    public static string NewId()
    {
        return "skin2_" + Guid.NewGuid().ToString("N").Substring(0, 10);
    }

    public static CatSkinV2Data FromOfficial(CatStyle style, string customName = null)
    {
        if (style == CatStyle.Black) style = CatStyle.Wednesday;
        CatSkinV2Data d = new CatSkinV2Data
        {
            Id = NewId(),
            Mode = SkinV2Mode.Recolor,
            BaseCat = style
        };
        switch (style)
        {
            case CatStyle.Wednesday:
                d.Name = customName ?? "星期三 · 换色版";
                d.HeadShape = SkinV2HeadShape.Standard; d.EarLeft = SkinV2EarShape.Pointed; d.EarRight = SkinV2EarShape.Pointed;
                d.BodyShape = SkinV2BodyShape.Standard; d.TailShape = SkinV2TailShape.Sleek;
                d.FacePattern = SkinFacePattern.None; d.BodyPattern = SkinBodyPattern.None;
                d.BellyStyle = SkinBellyStyle.None; d.PawStyle = SkinPawStyle.BodyColor; d.TailPattern = SkinTailStyle.Solid;
                d.ShowRuff = false; d.DarkEarTips = false;
                d.FurColor = "#1E1D20"; d.AccentColor = "#2A282D"; d.BellyColor = "#242226"; d.PawColor = "#1E1D20";
                d.InnerEarColor = "#262226"; d.NoseColor = "#1E1D20"; d.WhiskerColor = "#3A383A";
                d.LeftEyeColor = "#EBB838"; d.RightEyeColor = "#EBB838"; d.PupilStyle = SkinV2PupilStyle.Bead;
                break;

            case CatStyle.Ginger:
                d.Name = customName ?? "奶油橘猫 · 换色版";
                d.HeadShape = SkinV2HeadShape.Standard; d.EarLeft = SkinV2EarShape.Pointed; d.EarRight = SkinV2EarShape.Pointed;
                d.BodyShape = SkinV2BodyShape.Standard; d.TailShape = SkinV2TailShape.Sleek;
                d.FacePattern = SkinFacePattern.TabbyM; d.BodyPattern = SkinBodyPattern.FlankStripes;
                d.BellyStyle = SkinBellyStyle.Bib; d.PawStyle = SkinPawStyle.Socks; d.TailPattern = SkinTailStyle.TabbyRings;
                d.ShowRuff = false; d.DarkEarTips = false;
                d.FurColor = "#EA9F52"; d.AccentColor = "#BE6628"; d.BellyColor = "#FDE8C8"; d.PawColor = "#FDE8C8";
                d.InnerEarColor = "#EE9A8F"; d.NoseColor = "#DF8480"; d.WhiskerColor = "#926B4D";
                d.LeftEyeColor = "#C8AF68"; d.RightEyeColor = "#C8AF68"; d.PupilStyle = SkinV2PupilStyle.Oval;
                break;

            case CatStyle.JapaneseBobtail:
                d.Name = customName ?? "短尾三花 · 换色版";
                d.HeadShape = SkinV2HeadShape.Standard; d.EarLeft = SkinV2EarShape.Pointed; d.EarRight = SkinV2EarShape.Pointed;
                d.BodyShape = SkinV2BodyShape.Standard; d.TailShape = SkinV2TailShape.BobtailPom;
                d.FacePattern = SkinFacePattern.Calico; d.BodyPattern = SkinBodyPattern.Patches;
                d.BellyStyle = SkinBellyStyle.FullBelly; d.PawStyle = SkinPawStyle.Socks; d.TailPattern = SkinTailStyle.BobtailPom;
                d.ShowRuff = false; d.DarkEarTips = false;
                d.FurColor = "#FAF4E8"; d.AccentColor = "#DF863C"; d.BellyColor = "#FFFDF8"; d.PawColor = "#FFFDF8";
                d.InnerEarColor = "#EFA9A0"; d.NoseColor = "#E58D90"; d.WhiskerColor = "#9A8B7C";
                d.LeftEyeColor = "#D49B46"; d.RightEyeColor = "#D49B46"; d.PupilStyle = SkinV2PupilStyle.Oval;
                break;

            case CatStyle.Coffee:
                d.Name = customName ?? "简州猫 · 换色版";
                d.HeadShape = SkinV2HeadShape.Standard; d.EarLeft = SkinV2EarShape.Pointed; d.EarRight = SkinV2EarShape.Pointed;
                d.BodyShape = SkinV2BodyShape.Standard; d.TailShape = SkinV2TailShape.Sleek;
                d.FacePattern = SkinFacePattern.CoffeeMask; d.BodyPattern = SkinBodyPattern.FlankStripes;
                d.BellyStyle = SkinBellyStyle.FullBelly; d.PawStyle = SkinPawStyle.Socks; d.TailPattern = SkinTailStyle.TabbyRings;
                d.ShowRuff = false; d.DarkEarTips = true;
                d.FurColor = "#BD8952"; d.AccentColor = "#634328"; d.BellyColor = "#FFFDF9"; d.PawColor = "#FFFDF9";
                d.InnerEarColor = "#ECC8A4"; d.NoseColor = "#EC989B"; d.WhiskerColor = "#FCF8F2";
                d.LeftEyeColor = "#F2B528"; d.RightEyeColor = "#F2B528"; d.PupilStyle = SkinV2PupilStyle.Oval;
                break;

            case CatStyle.SilverShaded:
                d.Name = customName ?? "银渐层 · 换色版";
                d.HeadShape = SkinV2HeadShape.Chubby; d.EarLeft = SkinV2EarShape.Pointed; d.EarRight = SkinV2EarShape.Pointed;
                d.BodyShape = SkinV2BodyShape.Chubby; d.TailShape = SkinV2TailShape.Sleek;
                d.FacePattern = SkinFacePattern.None; d.BodyPattern = SkinBodyPattern.FlankStripes;
                d.BellyStyle = SkinBellyStyle.FullBelly; d.PawStyle = SkinPawStyle.Socks; d.TailPattern = SkinTailStyle.DarkTip;
                d.ShowRuff = false; d.DarkEarTips = false;
                d.FurColor = "#E4E7EA"; d.AccentColor = "#9AA0A8"; d.BellyColor = "#F7F8FA"; d.PawColor = "#F7F8FA";
                d.InnerEarColor = "#E6B4AE"; d.NoseColor = "#DF928A"; d.WhiskerColor = "#9CA2A8";
                d.LeftEyeColor = "#6CC07B"; d.RightEyeColor = "#6CC07B"; d.PupilStyle = SkinV2PupilStyle.Round;
                break;

            case CatStyle.Siamese:
                d.Name = customName ?? "暹罗猫 · 换色版";
                d.HeadShape = SkinV2HeadShape.Standard; d.EarLeft = SkinV2EarShape.Pointed; d.EarRight = SkinV2EarShape.Pointed;
                d.BodyShape = SkinV2BodyShape.Standard; d.TailShape = SkinV2TailShape.Sleek;
                d.FacePattern = SkinFacePattern.SiamesePoint; d.BodyPattern = SkinBodyPattern.None;
                d.BellyStyle = SkinBellyStyle.Bib; d.PawStyle = SkinPawStyle.DarkPoints; d.TailPattern = SkinTailStyle.DarkTip;
                d.ShowRuff = false; d.DarkEarTips = true;
                d.FurColor = "#E7D9C6"; d.AccentColor = "#4C3530"; d.BellyColor = "#F3EADF"; d.PawColor = "#523B35";
                d.InnerEarColor = "#85605A"; d.NoseColor = "#3B2727"; d.WhiskerColor = "#9E8A7E";
                d.LeftEyeColor = "#8DC0E6"; d.RightEyeColor = "#8DC0E6"; d.PupilStyle = SkinV2PupilStyle.Oval;
                break;

            case CatStyle.AmericanShorthair:
                d.Name = customName ?? "美短 · 换色版";
                d.HeadShape = SkinV2HeadShape.Standard; d.EarLeft = SkinV2EarShape.Pointed; d.EarRight = SkinV2EarShape.Pointed;
                d.BodyShape = SkinV2BodyShape.Standard; d.TailShape = SkinV2TailShape.Sleek;
                d.FacePattern = SkinFacePattern.AmericanShorthair; d.BodyPattern = SkinBodyPattern.ClassicSwirl;
                d.BellyStyle = SkinBellyStyle.TabbyBelly; d.PawStyle = SkinPawStyle.TabbyBracelets; d.TailPattern = SkinTailStyle.TabbyRings;
                d.ShowRuff = false; d.DarkEarTips = true;
                d.FurColor = "#CFD4DA"; d.AccentColor = "#3B4048"; d.BellyColor = "#F3F5F7"; d.PawColor = "#EAEDF0";
                d.InnerEarColor = "#E0A8A4"; d.NoseColor = "#D48482"; d.WhiskerColor = "#F5F7FA";
                d.LeftEyeColor = "#74C47C"; d.RightEyeColor = "#74C47C"; d.PupilStyle = SkinV2PupilStyle.Oval;
                break;

            case CatStyle.PhotoTabby:
            default:
                d.BaseCat = CatStyle.PhotoTabby;
                d.Name = customName ?? "银虎斑缅因 · 换色版";
                d.HeadShape = SkinV2HeadShape.MaineCoon; d.EarLeft = SkinV2EarShape.Lynx; d.EarRight = SkinV2EarShape.Lynx;
                d.BodyShape = SkinV2BodyShape.MaineCoon; d.TailShape = SkinV2TailShape.Plume;
                d.FacePattern = SkinFacePattern.TabbyM; d.BodyPattern = SkinBodyPattern.ClassicSwirl;
                d.BellyStyle = SkinBellyStyle.Ruff; d.PawStyle = SkinPawStyle.TabbyBracelets; d.TailPattern = SkinTailStyle.TabbyRings;
                d.ShowRuff = true; d.DarkEarTips = true;
                d.FurColor = "#B4BAC2"; d.AccentColor = "#4C515A"; d.BellyColor = "#EFF1F4"; d.PawColor = "#EFF1F4";
                d.InnerEarColor = "#E4A8AA"; d.NoseColor = "#D67A82"; d.WhiskerColor = "#F5F7FA";
                d.LeftEyeColor = "#72C65A"; d.RightEyeColor = "#72C65A"; d.PupilStyle = SkinV2PupilStyle.Oval;
                break;
        }
        d.MuzzleColor = d.BellyColor;
        d.RuffColor = d.BellyColor;
        d.EarLeftColor = d.FurColor;
        d.EarRightColor = d.FurColor;
        return d;
    }

    public static CatSkinV2Data FromPreset(string key)
    {
        CatSkinV2Data d;
        switch ((key ?? "").ToLowerInvariant())
        {
            case "cream_wednesday":
                d = FromOfficial(CatStyle.Wednesday, "奶油蓝眼星期三");
                d.FurColor = "#EFE0C6"; d.AccentColor = "#D2BC98"; d.BellyColor = "#FAF2E4"; d.PawColor = "#EFE0C6";
                d.InnerEarColor = "#E8B6B4"; d.NoseColor = "#D89490"; d.WhiskerColor = "#B8A58C";
                d.LeftEyeColor = "#64B4F2"; d.RightEyeColor = "#64B4F2"; d.PupilStyle = SkinV2PupilStyle.Bead;
                d.NeckAcc = SkinV2NeckAcc.BowTie; d.NeckAccColor = "#DF5866";
                d.HeadAcc = SkinV2HeadAcc.Beret; d.HeadAccColor = "#B84452";
                d.EarLeftColor = d.FurColor; d.EarRightColor = d.FurColor;
                break;
            case "sakura_siamese":
                d = FromOfficial(CatStyle.Siamese, "樱花粉重点暹罗");
                d.FurColor = "#FCF0F2"; d.AccentColor = "#C6647E"; d.BellyColor = "#FFF8F9"; d.PawColor = "#C6647E";
                d.InnerEarColor = "#D88298"; d.NoseColor = "#A44C64";
                d.LeftEyeColor = "#7AB8F8"; d.RightEyeColor = "#7AB8F8"; d.PupilStyle = SkinV2PupilStyle.Round;
                d.HeadAcc = SkinV2HeadAcc.Crown; d.HeadAccColor = "#F4C244";
                d.BackAcc = SkinV2BackAcc.AngelWings; d.BackAccColor = "#FFF7F4";
                d.EarLeftColor = d.FurColor; d.EarRightColor = d.FurColor;
                break;
            case "ginger_mainecoon":
                d = FromOfficial(CatStyle.PhotoTabby, "红金经典缅因");
                d.FurColor = "#DF8B42"; d.AccentColor = "#923E14"; d.BellyColor = "#FBE5C4"; d.PawColor = "#FBE5C4";
                d.InnerEarColor = "#EDAE9A"; d.NoseColor = "#C86858";
                d.LeftEyeColor = "#E8BC44"; d.RightEyeColor = "#E8BC44"; d.PupilStyle = SkinV2PupilStyle.Slit;
                d.NeckAcc = SkinV2NeckAcc.Scarf; d.NeckAccColor = "#C83E38";
                d.HeadAcc = SkinV2HeadAcc.WizardHat; d.HeadAccColor = "#4A4E8C";
                d.BackAcc = SkinV2BackAcc.Cape; d.BackAccColor = "#B83430";
                d.EarLeftColor = d.FurColor; d.EarRightColor = d.FurColor;
                break;
            case "star_ragdoll":
                d = FromOfficial(CatStyle.PhotoTabby, "星夜异瞳布偶");
                d.Mode = SkinV2Mode.Build;
                d.HeadShape = SkinV2HeadShape.Standard; d.BodyShape = SkinV2BodyShape.FluffyLong;
                d.EarLeft = SkinV2EarShape.Pointed; d.EarRight = SkinV2EarShape.Pointed; d.TailShape = SkinV2TailShape.Plume;
                d.FacePattern = SkinFacePattern.RagdollMask; d.BodyPattern = SkinBodyPattern.BackSaddle;
                d.BellyStyle = SkinBellyStyle.Ruff; d.ShowRuff = true; d.PawStyle = SkinPawStyle.Socks; d.TailPattern = SkinTailStyle.DarkTip;
                d.FurColor = "#F5F3F0"; d.AccentColor = "#4C5874"; d.BellyColor = "#FFFFFF"; d.PawColor = "#FFFFFF";
                d.InnerEarColor = "#E8B8BE"; d.NoseColor = "#DF9298";
                d.LeftEyeColor = "#68B8F4"; d.RightEyeColor = "#F4C048"; d.Heterochromia = true; d.PupilStyle = SkinV2PupilStyle.Star;
                d.NeckAcc = SkinV2NeckAcc.CollarBell; d.NeckAccColor = "#4A6BA8";
                d.HeadAcc = SkinV2HeadAcc.Halo; d.HeadAccColor = "#F8D258";
                d.BackAcc = SkinV2BackAcc.AngelWings; d.BackAccColor = "#F6F8FF";
                d.EarLeftColor = d.AccentColor; d.EarRightColor = d.AccentColor; d.HeteroEars = false;
                break;
            case "peach_fold":
                d = FromOfficial(CatStyle.SilverShaded, "甜心桃桃折耳");
                d.Mode = SkinV2Mode.Build;
                d.HeadShape = SkinV2HeadShape.Chubby; d.EarLeft = SkinV2EarShape.Fold; d.EarRight = SkinV2EarShape.Fold;
                d.BodyShape = SkinV2BodyShape.Chubby; d.TailShape = SkinV2TailShape.ThickPlush;
                d.FacePattern = SkinFacePattern.None; d.BodyPattern = SkinBodyPattern.FlankStripes; d.BellyStyle = SkinBellyStyle.HeartChest;
                d.FurColor = "#F8D8DC"; d.AccentColor = "#DF8EA0"; d.BellyColor = "#FFF6F8"; d.PawColor = "#FFF6F8";
                d.InnerEarColor = "#F2A8B8"; d.NoseColor = "#D86C84";
                d.LeftEyeColor = "#E86C96"; d.RightEyeColor = "#E86C96"; d.PupilStyle = SkinV2PupilStyle.Heart;
                d.NeckAcc = SkinV2NeckAcc.BowTie; d.NeckAccColor = "#E86A8C";
                d.HeadAcc = SkinV2HeadAcc.HeadRibbon; d.HeadAccColor = "#E86A8C";
                d.EarLeftColor = d.FurColor; d.EarRightColor = d.FurColor;
                break;
            case "night_moon":
                d = FromOfficial(CatStyle.Wednesday, "暗夜月神猫");
                d.FurColor = "#242230"; d.AccentColor = "#54487C"; d.BellyColor = "#343046"; d.PawColor = "#242230";
                d.InnerEarColor = "#4A3E68"; d.NoseColor = "#3A344C";
                d.LeftEyeColor = "#A484F4"; d.RightEyeColor = "#F4CE58"; d.Heterochromia = true; d.PupilStyle = SkinV2PupilStyle.Crescent;
                d.NeckAcc = SkinV2NeckAcc.Tie; d.NeckAccColor = "#6A50B8";
                d.HeadAcc = SkinV2HeadAcc.Crown; d.HeadAccColor = "#ECC248";
                d.BackAcc = SkinV2BackAcc.DevilWings; d.BackAccColor = "#423274";
                d.EarLeftColor = d.FurColor; d.EarRightColor = d.FurColor;
                break;
            default:
                d = FromOfficial(CatStyle.PhotoTabby, "银虎斑缅因");
                break;
        }
        d.MuzzleColor = d.BellyColor;
        d.RuffColor = d.BellyColor;
        return d;
    }

    public void RandomizeZoned(Random rng)
    {
        if (rng == null) rng = new Random();
        string[][] palettes = new string[][]
        {
            new[] { "#DF8B42", "#9A4216", "#FBE9CC", "#7CC864", "#EDAE9A", "#C86858" },
            new[] { "#C5CCD6", "#464D5A", "#F6F7FA", "#EBB844", "#E4A8AA", "#D67A82" },
            new[] { "#F2E6D8", "#503C32", "#FFF8F0", "#66B4F0", "#D8A59A", "#8A5648" },
            new[] { "#282630", "#584E72", "#EAE8F2", "#D6F04A", "#463E58", "#3E384E" },
            new[] { "#F4D4DA", "#C4627C", "#FFF6F8", "#74B8F6", "#F2A8B8", "#D86C84" },
            new[] { "#D8C2A4", "#7C5A3E", "#F8F0E4", "#66C28E", "#E6B8A8", "#C88278" },
            new[] { "#FAF6EE", "#DF8438", "#FFFDF8", "#98BE4A", "#EFA9A0", "#DF8E8E" },
            new[] { "#8090A6", "#4C5A70", "#F4F6FA", "#F2BE42", "#D6A8A8", "#9E7878" }
        };
        string[] p = palettes[rng.Next(palettes.Length)];
        FurColor = p[0]; AccentColor = p[1]; BellyColor = p[2]; MuzzleColor = p[2]; RuffColor = p[2]; PawColor = p[2];
        LeftEyeColor = p[3]; RightEyeColor = rng.Next(4) == 0 ? "#F2BE42" : p[3];
        Heterochromia = LeftEyeColor != RightEyeColor;
        InnerEarColor = p[4]; NoseColor = p[5];
        EarLeftColor = FurColor; EarRightColor = FurColor; HeteroEars = false;

        Array pupils = Enum.GetValues(typeof(SkinV2PupilStyle));
        PupilStyle = (SkinV2PupilStyle)pupils.GetValue(rng.Next(pupils.Length));

        Array necks = Enum.GetValues(typeof(SkinV2NeckAcc));
        Array heads = Enum.GetValues(typeof(SkinV2HeadAcc));
        Array backs = Enum.GetValues(typeof(SkinV2BackAcc));
        NeckAcc = rng.Next(3) == 0 ? SkinV2NeckAcc.None : (SkinV2NeckAcc)necks.GetValue(rng.Next(necks.Length));
        HeadAcc = rng.Next(3) == 0 ? SkinV2HeadAcc.None : (SkinV2HeadAcc)heads.GetValue(rng.Next(heads.Length));
        BackAcc = rng.Next(2) == 0 ? SkinV2BackAcc.None : (SkinV2BackAcc)backs.GetValue(rng.Next(backs.Length));
    }

    public XElement ToXml()
    {
        if (Adjust == null) Adjust = new SkinV2Adjust();
        Adjust.ClampAll();
        return new XElement("CatSkin",
            new XAttribute("format", CurrentFormat),
            new XAttribute("minAppVersion", MinSupportedVersion),
            new XAttribute("id", string.IsNullOrEmpty(Id) ? NewId() : Id),
            new XAttribute("mode", Mode),
            new XAttribute("baseCat", BaseCat),
            new XElement("Meta",
                new XAttribute("name", string.IsNullOrWhiteSpace(Name) ? "自定义小猫" : Name.Trim())),
            new XElement("Parts",
                new XAttribute("head", HeadShape),
                new XAttribute("earLeft", EarLeft),
                new XAttribute("earRight", EarRight),
                new XAttribute("body", BodyShape),
                new XAttribute("tail", TailShape),
                new XAttribute("facePattern", FacePattern),
                new XAttribute("bodyPattern", BodyPattern),
                new XAttribute("bellyStyle", BellyStyle),
                new XAttribute("pawStyle", PawStyle),
                new XAttribute("tailPattern", TailPattern),
                new XAttribute("ruff", ShowRuff),
                new XAttribute("darkEarTips", DarkEarTips)),
            new XElement("Palette",
                new XAttribute("fur", CatSkinData.NormalizeHex(FurColor, "#B4BAC2")),
                new XAttribute("accent", CatSkinData.NormalizeHex(AccentColor, "#4C515A")),
                new XAttribute("muzzle", CatSkinData.NormalizeHex(MuzzleColor, BellyColor)),
                new XAttribute("ruff", CatSkinData.NormalizeHex(RuffColor, BellyColor)),
                new XAttribute("belly", CatSkinData.NormalizeHex(BellyColor, "#EFF1F4")),
                new XAttribute("paw", CatSkinData.NormalizeHex(PawColor, "#EFF1F4")),
                new XAttribute("earInner", CatSkinData.NormalizeHex(InnerEarColor, "#E4A8AA")),
                new XAttribute("nose", CatSkinData.NormalizeHex(NoseColor, "#D67A82")),
                new XAttribute("whisker", CatSkinData.NormalizeHex(WhiskerColor, "#F5F7FA")),
                new XAttribute("eyeLeft", CatSkinData.NormalizeHex(LeftEyeColor, "#72C65A")),
                new XAttribute("eyeRight", CatSkinData.NormalizeHex(RightEyeColor, "#72C65A")),
                new XAttribute("heterochromia", Heterochromia),
                new XAttribute("heteroEars", HeteroEars),
                new XAttribute("earLeftColor", CatSkinData.NormalizeHex(EarLeftColor, FurColor)),
                new XAttribute("earRightColor", CatSkinData.NormalizeHex(EarRightColor, FurColor)),
                new XAttribute("pupil", PupilStyle)),
            new XElement("Adjust",
                new XAttribute("faceWidth", F(Adjust.FaceWidth)),
                new XAttribute("faceHeight", F(Adjust.FaceHeight)),
                new XAttribute("earScale", F(Adjust.EarScale)),
                new XAttribute("earSpread", F(Adjust.EarSpread)),
                new XAttribute("eyeSize", F(Adjust.EyeSize)),
                new XAttribute("eyeSpread", F(Adjust.EyeSpread)),
                new XAttribute("eyeTilt", F(Adjust.EyeTilt)),
                new XAttribute("bodyWidth", F(Adjust.BodyWidth)),
                new XAttribute("bodyHeight", F(Adjust.BodyHeight)),
                new XAttribute("tailLength", F(Adjust.TailLength)),
                new XAttribute("tailThick", F(Adjust.TailThick)),
                new XAttribute("ruffScale", F(Adjust.RuffScale))),
            new XElement("Accessories",
                new XElement("Neck", new XAttribute("kind", NeckAcc), new XAttribute("color", CatSkinData.NormalizeHex(NeckAccColor, "#E25464"))),
                new XElement("Head", new XAttribute("kind", HeadAcc), new XAttribute("color", CatSkinData.NormalizeHex(HeadAccColor, "#C24654"))),
                new XElement("Back", new XAttribute("kind", BackAcc), new XAttribute("color", CatSkinData.NormalizeHex(BackAccColor, "#FFF7EC")))));
    }

    public static CatSkinV2Data FromXml(XElement root, out bool formatTooNew, out string error)
    {
        formatTooNew = false;
        error = null;
        if (root == null || !string.Equals(root.Name.LocalName, "CatSkin", StringComparison.OrdinalIgnoreCase))
        {
            error = "不是有效的 .catskin2 文件。";
            return null;
        }
        int fmt = ReadInt(root, "format", 2);
        if (fmt > CurrentFormat)
        {
            formatTooNew = true;
            error = "该皮肤由更新版本的工坊导出（格式 v" + fmt + "），请先升级程序后再导入。";
            return null;
        }
        string minVer = (string)root.Attribute("minAppVersion") ?? "";
        if (!string.IsNullOrWhiteSpace(minVer))
        {
            Version req;
            if (Version.TryParse(minVer.Trim(), out req) && req > new Version(2, 0, 99))
            {
                formatTooNew = true;
                error = "该皮肤需要 v" + minVer + " 及以上版本，请升级后再导入。";
                return null;
            }
        }

        CatStyle baseCat = ReadEnum(root, "baseCat", CatStyle.PhotoTabby);
        if (baseCat == CatStyle.Black) baseCat = CatStyle.Wednesday;
        CatSkinV2Data d = FromOfficial(baseCat);
        string id = ((string)root.Attribute("id") ?? "").Trim();
        d.Id = string.IsNullOrEmpty(id) ? NewId() : id;
        d.Mode = ReadEnum(root, "mode", SkinV2Mode.Recolor);

        XElement meta = root.Element("Meta");
        if (meta != null)
        {
            string nm = ((string)meta.Attribute("name") ?? "").Trim();
            if (!string.IsNullOrEmpty(nm)) d.Name = nm.Length > 24 ? nm.Substring(0, 24) : nm;
        }

        XElement parts = root.Element("Parts");
        if (parts != null)
        {
            d.HeadShape = ReadEnum(parts, "head", d.HeadShape);
            d.EarLeft = ReadEnum(parts, "earLeft", d.EarLeft);
            d.EarRight = ReadEnum(parts, "earRight", d.EarRight);
            d.BodyShape = ReadEnum(parts, "body", d.BodyShape);
            d.TailShape = ReadEnum(parts, "tail", d.TailShape);
            d.FacePattern = ReadEnum(parts, "facePattern", d.FacePattern);
            d.BodyPattern = ReadEnum(parts, "bodyPattern", d.BodyPattern);
            d.BellyStyle = ReadEnum(parts, "bellyStyle", d.BellyStyle);
            d.PawStyle = ReadEnum(parts, "pawStyle", d.PawStyle);
            d.TailPattern = ReadEnum(parts, "tailPattern", d.TailPattern);
            d.ShowRuff = ReadBool(parts, "ruff", d.ShowRuff);
            d.DarkEarTips = ReadBool(parts, "darkEarTips", d.DarkEarTips);
        }

        XElement pal = root.Element("Palette");
        if (pal != null)
        {
            d.FurColor = CatSkinData.NormalizeHex((string)pal.Attribute("fur"), d.FurColor);
            d.AccentColor = CatSkinData.NormalizeHex((string)pal.Attribute("accent"), d.AccentColor);
            d.BellyColor = CatSkinData.NormalizeHex((string)pal.Attribute("belly"), d.BellyColor);
            d.MuzzleColor = CatSkinData.NormalizeHex((string)pal.Attribute("muzzle"), d.BellyColor);
            d.RuffColor = CatSkinData.NormalizeHex((string)pal.Attribute("ruff"), d.BellyColor);
            d.PawColor = CatSkinData.NormalizeHex((string)pal.Attribute("paw"), d.PawColor);
            d.InnerEarColor = CatSkinData.NormalizeHex((string)pal.Attribute("earInner"), d.InnerEarColor);
            d.NoseColor = CatSkinData.NormalizeHex((string)pal.Attribute("nose"), d.NoseColor);
            d.WhiskerColor = CatSkinData.NormalizeHex((string)pal.Attribute("whisker"), d.WhiskerColor);
            d.LeftEyeColor = CatSkinData.NormalizeHex((string)pal.Attribute("eyeLeft"), d.LeftEyeColor);
            d.RightEyeColor = CatSkinData.NormalizeHex((string)pal.Attribute("eyeRight"), d.LeftEyeColor);
            d.Heterochromia = ReadBool(pal, "heterochromia", false);
            d.HeteroEars = ReadBool(pal, "heteroEars", false);
            d.EarLeftColor = CatSkinData.NormalizeHex((string)pal.Attribute("earLeftColor"), d.FurColor);
            d.EarRightColor = CatSkinData.NormalizeHex((string)pal.Attribute("earRightColor"), d.FurColor);
            d.PupilStyle = ReadEnum(pal, "pupil", d.PupilStyle);
        }

        XElement adj = root.Element("Adjust");
        if (adj != null)
        {
            d.Adjust.FaceWidth = ReadDouble(adj, "faceWidth", 1.0);
            d.Adjust.FaceHeight = ReadDouble(adj, "faceHeight", 1.0);
            d.Adjust.EarScale = ReadDouble(adj, "earScale", 1.0);
            d.Adjust.EarSpread = ReadDouble(adj, "earSpread", 0.0);
            d.Adjust.EyeSize = ReadDouble(adj, "eyeSize", 1.0);
            d.Adjust.EyeSpread = ReadDouble(adj, "eyeSpread", 0.0);
            d.Adjust.EyeTilt = ReadDouble(adj, "eyeTilt", 0.0);
            d.Adjust.BodyWidth = ReadDouble(adj, "bodyWidth", 1.0);
            d.Adjust.BodyHeight = ReadDouble(adj, "bodyHeight", 1.0);
            d.Adjust.TailLength = ReadDouble(adj, "tailLength", 1.0);
            d.Adjust.TailThick = ReadDouble(adj, "tailThick", 1.0);
            d.Adjust.RuffScale = ReadDouble(adj, "ruffScale", 1.0);
            d.Adjust.ClampAll();
        }

        XElement acc = root.Element("Accessories");
        if (acc != null)
        {
            XElement neck = acc.Element("Neck");
            if (neck != null)
            {
                d.NeckAcc = ReadEnum(neck, "kind", SkinV2NeckAcc.None);
                d.NeckAccColor = CatSkinData.NormalizeHex((string)neck.Attribute("color"), d.NeckAccColor);
            }
            XElement head = acc.Element("Head");
            if (head != null)
            {
                d.HeadAcc = ReadEnum(head, "kind", SkinV2HeadAcc.None);
                d.HeadAccColor = CatSkinData.NormalizeHex((string)head.Attribute("color"), d.HeadAccColor);
            }
            XElement back = acc.Element("Back");
            if (back != null)
            {
                d.BackAcc = ReadEnum(back, "kind", SkinV2BackAcc.None);
                d.BackAccColor = CatSkinData.NormalizeHex((string)back.Attribute("color"), d.BackAccColor);
            }
        }
        return d;
    }

    private static string F(double v) { return v.ToString("0.###", CultureInfo.InvariantCulture); }
    private static int ReadInt(XElement e, string a, int def)
    {
        int v; return int.TryParse((string)e.Attribute(a), NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? v : def;
    }
    private static double ReadDouble(XElement e, string a, double def)
    {
        double v; return double.TryParse((string)e.Attribute(a), NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : def;
    }
    private static bool ReadBool(XElement e, string a, bool def)
    {
        bool v; return bool.TryParse((string)e.Attribute(a), out v) ? v : def;
    }
    private static T ReadEnum<T>(XElement e, string a, T def) where T : struct
    {
        string raw = (string)e.Attribute(a);
        if (string.IsNullOrEmpty(raw)) return def;
        T v; return Enum.TryParse(raw, true, out v) ? v : def;
    }
}
