using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

// Pre-compiled, fully frozen brushes/pens for Workshop 2.0 (zero per-frame allocations in Draw).
public sealed class CompiledSkinV2
{
    public readonly CatSkinV2Data Data;
    public readonly Brush BodyFur;
    public readonly Brush HeadFur;
    public readonly Brush TailFur;
    public readonly Brush EarLeftFur;
    public readonly Brush EarRightFur;
    public readonly Brush LidFur;
    public readonly Brush AccentBrush;
    public readonly Brush AccentSoftBrush;
    public readonly Brush MuzzleBrush;
    public readonly Brush RuffBrush;
    public readonly Brush BellyBrush;
    public readonly Brush PawBrush;
    public readonly Brush InnerEarBrush;
    public readonly Brush NoseBrush;
    public readonly Brush LeftIrisBrush;
    public readonly Brush RightIrisBrush;
    public readonly Brush CalicoDarkBrush;
    public readonly Brush CalicoTailFur;
    public readonly Brush CalicoRightInnerEarBrush;
    public readonly Pen CalicoTailStripePen;
    public readonly Brush CoffeeMaskFeatherBrush;
    public readonly Brush SiameseEarWash;
    public readonly Brush SiameseMaskWash;
    public readonly Brush SiameseMaskLowerWash;
    public readonly Brush SiameseChestWash;
    public readonly Brush SiameseStretchWash;
    public readonly Brush NeckAccBrush;
    public readonly Brush HeadAccBrush;
    public readonly Brush BackAccBrush;
    public readonly Pen NeckAccPen;
    public readonly Pen HeadAccPen;
    public readonly Pen BackAccPen;
    public readonly Pen HaloPen;
    public readonly Pen HaloGlowPen;
    public readonly Pen LidPen;
    public readonly Pen EyeEdgePen;
    public readonly Pen WhiskerPen;
    public readonly Pen WhiskerRootPen;
    public readonly Pen LipPen;
    public readonly Pen FoldCreasePen;
    public readonly Pen StretchStripeWide;
    public readonly Pen StretchStripeThin;
    public readonly Color FurLightColor;
    public readonly Color FurDarkColor;
    public readonly Color AccentColor;
    public readonly Color PawColor;
    public DrawingGroup HeadOverlay;
    public DrawingGroup BodyOverlay;
    public DrawingGroup TailOverlay;

    public CompiledSkinV2(CatSkinV2Data data)
    {
        Data = data != null ? data.Clone() : CatSkinV2Data.FromOfficial(CatStyle.PhotoTabby);
        Data.Adjust.ClampAll();

        Color fur = CatSkinData.ParseHex(Data.FurColor, Color.FromRgb(180, 186, 194));
        Color accent = CatSkinData.ParseHex(Data.AccentColor, Color.FromRgb(76, 81, 90));
        Color belly = CatSkinData.ParseHex(Data.BellyColor, Color.FromRgb(239, 241, 244));
        Color muzzle = CatSkinData.ParseHex(Data.MuzzleColor, belly);
        Color ruff = CatSkinData.ParseHex(Data.RuffColor, belly);
        Color paw = CatSkinData.ParseHex(Data.PawColor, Color.FromRgb(239, 241, 244));
        Color innerEar = CatSkinData.ParseHex(Data.InnerEarColor, Color.FromRgb(228, 168, 170));
        Color nose = CatSkinData.ParseHex(Data.NoseColor, Color.FromRgb(214, 122, 130));
        Color whisker = CatSkinData.ParseHex(Data.WhiskerColor, Color.FromRgb(245, 247, 250));
        Color leftEye = CatSkinData.ParseHex(Data.LeftEyeColor, Color.FromRgb(114, 198, 90));
        Color rightEye = Data.Heterochromia ? CatSkinData.ParseHex(Data.RightEyeColor, leftEye) : leftEye;
        Color earL = Data.HeteroEars ? CatSkinData.ParseHex(Data.EarLeftColor, fur) : fur;
        Color earR = Data.HeteroEars ? CatSkinData.ParseHex(Data.EarRightColor, fur) : fur;
        Color neckC = CatSkinData.ParseHex(Data.NeckAccColor, Color.FromRgb(226, 84, 100));
        Color headC = CatSkinData.ParseHex(Data.HeadAccColor, Color.FromRgb(194, 70, 84));
        Color backC = CatSkinData.ParseHex(Data.BackAccColor, Color.FromRgb(255, 247, 236));

        // Siamese has a slightly warmer/deeper fawn torso compared to its cream head (SiameseArt.cs).
        Color bodyBase = Data.FacePattern == SkinFacePattern.SiamesePoint ? LerpColor(fur, accent, 0.28) : fur;
        FurLightColor = AdjustColor(bodyBase, 1.08, 6);
        FurDarkColor = AdjustColor(bodyBase, 0.82, -5);
        AccentColor = accent;
        PawColor = paw;

        BodyFur = AbsWash(FurLightColor, FurDarkColor, new Point(175, 102), new Point(255, 239));
        HeadFur = RelWash(AdjustColor(fur, 1.07, 5), AdjustColor(fur, 0.86, -4), new Point(0.24, 0.05), new Point(0.84, 0.94));
        TailFur = RelWash(AdjustColor(fur, 1.04, 3), AdjustColor(fur, 0.80, -5), new Point(0.2, 0), new Point(0.85, 1));
        EarLeftFur = RelWash(AdjustColor(earL, 1.06, 5), AdjustColor(earL, 0.84, -4), new Point(0.2, 0), new Point(0.8, 1));
        EarRightFur = RelWash(AdjustColor(earR, 1.06, 5), AdjustColor(earR, 0.84, -4), new Point(0.2, 0), new Point(0.8, 1));
        LidFur = Solid(AdjustColor(fur, 0.94, 0));
        AccentBrush = Solid(accent);
        AccentSoftBrush = Solid(Color.FromArgb(196, accent.R, accent.G, accent.B));
        MuzzleBrush = RelWash(AdjustColor(muzzle, 1.03, 3), AdjustColor(muzzle, 0.92, -4), new Point(0.25, 0), new Point(0.75, 1));
        RuffBrush = RelWash(AdjustColor(ruff, 1.03, 3), AdjustColor(ruff, 0.92, -4), new Point(0.25, 0), new Point(0.75, 1));
        BellyBrush = RelWash(AdjustColor(belly, 1.03, 3), AdjustColor(belly, 0.92, -4), new Point(0.25, 0), new Point(0.75, 1));
        PawBrush = Solid(paw);
        InnerEarBrush = RelWash(AdjustColor(innerEar, 0.94, -3), AdjustColor(innerEar, 1.07, 8), new Point(0.2, 0), new Point(0.8, 1));
        NoseBrush = RelWash(AdjustColor(nose, 1.08, 6), AdjustColor(nose, 0.84, -4), new Point(0.3, 0), new Point(0.7, 1));
        LeftIrisBrush = RelWash(AdjustColor(leftEye, 1.12, 10), AdjustColor(leftEye, 0.82, -6), new Point(0.2, 0), new Point(0.83, 1));
        RightIrisBrush = RelWash(AdjustColor(rightEye, 1.12, 10), AdjustColor(rightEye, 0.82, -6), new Point(0.2, 0), new Point(0.83, 1));

        bool darkFur = (fur.R * 0.299 + fur.G * 0.587 + fur.B * 0.114) < 88;
        Color calicoDark = darkFur ? Color.FromRgb(242, 230, 212) : Color.FromRgb(58, 53, 60);
        CalicoDarkBrush = RelWash(AdjustColor(calicoDark, 1.14, 6), AdjustColor(calicoDark, 0.82, -4), new Point(0.24, 0), new Point(0.78, 1));
        CalicoTailFur = RelWash(AdjustColor(accent, 0.90, -6), LerpColor(accent, fur, 0.48), new Point(0.30, 0.1), new Point(0.85, 1.0));
        CalicoRightInnerEarBrush = RelWash(LerpColor(innerEar, calicoDark, 0.34), LerpColor(innerEar, calicoDark, 0.16), new Point(0.2, 0), new Point(0.8, 1));
        CalicoTailStripePen = MakePen(AdjustColor(accent, 1.08, 8), 1.35);
        CoffeeMaskFeatherBrush = Solid(LerpColor(fur, muzzle, 0.48));
        SiameseEarWash = BuildSiameseEar(accent);
        SiameseMaskWash = BuildRadialFade(accent, 245, 210);
        SiameseMaskLowerWash = BuildRadialFade(accent, 235, 190);
        SiameseChestWash = BuildSiameseChest(belly);
        SiameseStretchWash = Solid(Color.FromArgb(62, accent.R, accent.G, accent.B));

        NeckAccBrush = RelWash(AdjustColor(neckC, 1.10, 8), AdjustColor(neckC, 0.82, -6), new Point(0.2, 0), new Point(0.8, 1));
        HeadAccBrush = RelWash(AdjustColor(headC, 1.10, 8), AdjustColor(headC, 0.82, -6), new Point(0.2, 0), new Point(0.8, 1));
        BackAccBrush = RelWash(AdjustColor(backC, 1.08, 6), AdjustColor(backC, 0.86, -5), new Point(0.2, 0), new Point(0.8, 1));
        NeckAccPen = MakePen(AdjustColor(neckC, 0.56, -10), 1.15);
        HeadAccPen = MakePen(AdjustColor(headC, 0.56, -10), 1.15);
        BackAccPen = MakePen(AdjustColor(backC, 0.62, -10), 1.2);
        HaloPen = MakePen(AdjustColor(headC, 1.08, 10), 2.8);
        HaloGlowPen = MakePen(Color.FromArgb(95, headC.R, headC.G, headC.B), 5.6);

        Color lidColor = darkFur ? AdjustColor(leftEye, 0.94, 0) : AdjustColor(fur, 0.48, -14);
        LidPen = MakePen(lidColor, 2.15);
        EyeEdgePen = MakePen(darkFur ? Color.FromArgb(140, 20, 20, 22) : AdjustColor(fur, 0.42, -16), 1.0);
        WhiskerPen = MakePen(whisker, 0.92);
        WhiskerRootPen = MakePen(AdjustColor(whisker, 0.88, 0), 0.92);
        LipPen = MakePen(Color.FromRgb(110, 82, 72), 1.25);
        FoldCreasePen = MakePen(AdjustColor(fur, 0.62, -14), 1.45);
        StretchStripeWide = MakePen(Color.FromArgb(196, accent.R, accent.G, accent.B), 10.0);
        StretchStripeThin = MakePen(Color.FromArgb(196, accent.R, accent.G, accent.B), 8.2);

        HeadOverlay = SkinV2Renderer.BuildZoneOverlay(Data, SkinV2Zone.Head);
        BodyOverlay = SkinV2Renderer.BuildZoneOverlay(Data, SkinV2Zone.Body);
        TailOverlay = SkinV2Renderer.BuildZoneOverlay(Data, SkinV2Zone.Tail);
    }

    // Fast UI-thread overlay rebuild for a single zone (avoids reallocating all brushes/pens during patch dragging).
    public void RefreshZoneOverlay(CatSkinV2Data latest, SkinV2Zone zone)
    {
        if (latest == null) return;
        DrawingGroup rebuilt = SkinV2Renderer.BuildZoneOverlay(latest, zone);
        if (zone == SkinV2Zone.Head) HeadOverlay = rebuilt;
        else if (zone == SkinV2Zone.Body) BodyOverlay = rebuilt;
        else TailOverlay = rebuilt;
    }

    // Fast UI-thread slider sync (zero brush/pen/overlay allocations while dragging the 12 adjust sliders).
    public void SyncAdjustFrom(CatSkinV2Data latest)
    {
        if (latest == null || latest.Adjust == null) return;
        Data.Adjust = latest.Adjust.Clone();
        Data.Adjust.ClampAll();
    }

    private static Color AdjustColor(Color c, double mul, int add)
    {
        return Color.FromRgb(ClampByte(c.R * mul + add), ClampByte(c.G * mul + add), ClampByte(c.B * mul + add));
    }

    private static Color LerpColor(Color a, Color b, double t)
    {
        return Color.FromRgb(
            ClampByte(a.R + (b.R - a.R) * t),
            ClampByte(a.G + (b.G - a.G) * t),
            ClampByte(a.B + (b.B - a.B) * t));
    }

    private static byte ClampByte(double v)
    {
        if (v < 0) return 0;
        if (v > 255) return 255;
        return (byte)Math.Round(v);
    }

    private static SolidColorBrush Solid(Color c)
    {
        SolidColorBrush b = new SolidColorBrush(c); b.Freeze(); return b;
    }

    private static LinearGradientBrush RelWash(Color a, Color b, Point p0, Point p1)
    {
        LinearGradientBrush g = new LinearGradientBrush(a, b, p0, p1); g.Freeze(); return g;
    }

    private static LinearGradientBrush AbsWash(Color a, Color b, Point p0, Point p1)
    {
        LinearGradientBrush g = new LinearGradientBrush(a, b, p0, p1) { MappingMode = BrushMappingMode.Absolute };
        g.Freeze();
        return g;
    }

    private static Pen MakePen(Color c, double w)
    {
        Pen p = new Pen(Solid(c), w) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
        p.Freeze();
        return p;
    }

    private static Brush BuildSiameseEar(Color c)
    {
        LinearGradientBrush g = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(0, 1) };
        g.GradientStops.Add(new GradientStop(Color.FromArgb(255, c.R, c.G, c.B), 0.0));
        g.GradientStops.Add(new GradientStop(Color.FromArgb(255, c.R, c.G, c.B), 0.66));
        g.GradientStops.Add(new GradientStop(Color.FromArgb(0, c.R, c.G, c.B), 1.0));
        g.Freeze();
        return g;
    }

    private static Brush BuildSiameseChest(Color c)
    {
        RadialGradientBrush g = new RadialGradientBrush();
        g.GradientStops.Add(new GradientStop(Color.FromArgb(255, c.R, c.G, c.B), 0.0));
        g.GradientStops.Add(new GradientStop(Color.FromArgb(255, c.R, c.G, c.B), 0.62));
        g.GradientStops.Add(new GradientStop(Color.FromArgb(0, c.R, c.G, c.B), 1.0));
        g.Freeze();
        return g;
    }

    private static Brush BuildRadialFade(Color c, byte centerAlpha, byte midAlpha)
    {
        RadialGradientBrush g = new RadialGradientBrush();
        g.GradientStops.Add(new GradientStop(Color.FromArgb(centerAlpha, c.R, c.G, c.B), 0.0));
        g.GradientStops.Add(new GradientStop(Color.FromArgb(midAlpha, c.R, c.G, c.B), 0.55));
        g.GradientStops.Add(new GradientStop(Color.FromArgb(0, c.R, c.G, c.B), 1.0));
        g.Freeze();
        return g;
    }
}

// Workshop 2.0 real-time renderer: supports Official Recolor + Decoupled Build + 7 Pupils + 12 Adjust Sliders + 3-Slot Accessories.
internal static class SkinV2Renderer
{
    private static Geometry G(string data) { Geometry g = Geometry.Parse(data); g.Freeze(); return g; }
    private static Brush Solid(byte r, byte g, byte b, byte a = 255) { SolidColorBrush br = new SolidColorBrush(Color.FromArgb(a, r, g, b)); br.Freeze(); return br; }
    private static Pen Stroke(Color c, double w)
    {
        Pen p = new Pen(Solid(c.R, c.G, c.B, c.A), w) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
        p.Freeze(); return p;
    }
    private static Brush Grad(Color a, Color b) { LinearGradientBrush g = new LinearGradientBrush(a, b, new Point(0.2, 0), new Point(0.8, 1)); g.Freeze(); return g; }

    // Decoupled skulls (zero baked ears -> independent left/right ear placement with zero seam!)
    private static readonly Geometry SkullStandard = G(
        "M -46,-16 C -46,-36 -26,-47 0,-47 C 26,-47 46,-36 46,-16 C 50,-4 49,12 40,23 C 30,33 14,36 0,36 C -14,36 -30,33 -40,23 C -49,12 -50,-4 -46,-16 Z");
    private static readonly Geometry SkullChubby = G(
        "M -50,-14 C -50,-36 -28,-46 0,-46 C 28,-46 50,-36 50,-14 C 55,0 53,16 42,27 C 31,37 15,40 0,40 C -15,40 -31,37 -42,27 C -53,16 -55,0 -50,-14 Z");
    private static readonly Geometry SkullMaineCoon = G(
        "M -44,-18 C -45,-38 -25,-48 0,-48 C 25,-48 45,-38 44,-18 C 52,-8 58,10 52,22 C 53,29 45,35 35,36 C 24,41 10,43 0,43 C -10,43 -24,41 -35,36 C -45,35 -53,29 -52,22 C -58,10 -52,-8 -44,-18 Z");

    // Independent Left Ear shapes inserted 9px deep into the skull (y=-16..-18) so EarSpread in [-6, +6] NEVER gaps!
    private static readonly Geometry EarPointL = G("M -43,-16 C -45,-36 -42,-57 -36,-63 C -31,-65 -20,-50 -14,-38 L -18,-18 Z");
    private static readonly Geometry EarPointInL = G("M -38,-26 C -39,-41 -37,-52 -34,-56 C -30,-56 -23,-46 -19,-37 Z");
    private static readonly Geometry EarPointTipL = G("M -42,-52 C -40,-58 -38,-62 -35,-63 C -32,-63 -28,-57 -25,-52 Q -34,-50 -42,-52 Z");

    private static readonly Geometry EarLynxL = G("M -44,-16 C -47,-38 -46,-59 -40,-70 C -39,-73 -37,-74 -35,-72 C -32,-68 -22,-51 -14,-39 L -18,-18 Z");
    private static readonly Geometry EarLynxInL = G("M -39,-28 C -41,-44 -40,-58 -36,-62 C -32,-63 -24,-51 -19,-40 Z");
    private static readonly Geometry EarLynxTipL = G("M -43,-60 L -38,-74 L -32,-60 Q -38,-58 -43,-60 Z");

    private static readonly Geometry EarFoldL = G("M -44,-16 C -48,-30 -44,-46 -32,-47 C -24,-48 -17,-41 -15,-34 L -19,-18 Z");
    private static readonly Geometry EarFoldInL = G("M -41,-24 C -43,-32 -40,-39 -34,-40 C -29,-40 -24,-35 -22,-30 Z");
    private static readonly Geometry EarFoldCreaseL = G("M -43,-24 Q -33,-38 -20,-34");

    private static readonly Geometry EarRoundL = G("M -43,-16 C -46,-34 -42,-50 -31,-53 C -22,-55 -15,-45 -13,-35 L -18,-18 Z");
    private static readonly Geometry EarRoundInL = G("M -38,-25 C -40,-37 -37,-46 -30,-47 C -24,-48 -19,-41 -18,-34 Z");

    // Preserved legacy fluffy body & tail for SkinV2BodyShape.FluffyLong
    private const double FluffyBodyWidth = 1.07;
    private const double FluffyBodyHeight = 1.025;
    private const double FluffyBodyTop = 237 - 119 * FluffyBodyHeight;
    private static readonly Geometry FluffyBody = G(
        "M -27,-3 C -34,9 -41,21 -46,34 Q -49,39 -50,46 L -48,45 Q -54,59 -55,72 " +
        "C -56,91 -53,105 -48,113 Q -49,120 -42,122 Q -35,123 -30,117 C -11,121 13,122 32,117 " +
        "Q 37,123 45,120 Q 50,118 49,112 C 55,103 56,92 55,78 Q 54,62 49,48 L 51,50 Q 48,36 44,29 " +
        "Q 38,12 27,-3 C 23,-15 13,-18 0,-18 C -13,-18 -23,-15 -27,-3 Z");
    private static readonly Geometry FluffyRuff = G(
        "M -42,8 Q -18,-3 0,2 Q 22,-3 41,7 C 43,15 40,23 38,26 Q 39,28 41,28 Q 37,33 28,35 Q 25,41 18,44 Q 20,42 20,40 " +
        "Q 13,45 8,49 Q 5,51 1,52 Q 1,50 0,49 Q -6,54 -11,51 Q -8,51 -8,48 Q -18,47 -24,42 Q -22,42 -20,40 " +
        "Q -29,40 -35,35 Q -32,35 -31,33 C -37,33 -42,30 -44,27 Q -40,27 -39,24 Q -44,19 -42,8 Z");

    // Face & body pattern geometries
    private static readonly Geometry ForeheadM = G(
        "M -17,-30 C -16,-36 -14,-43 -12,-48 L -6,-48 Q -3,-42 0,-39 Q 3,-42 6,-48 L 12,-48 Q 16,-40 15,-30 Q 11,-33 8,-41 Q 3,-36 0,-32 Q -4,-36 -9,-41 Q -12,-33 -17,-30 Z");
    private static readonly Geometry CheekLines = G(
        "M -51,-7 C -45,-8 -39,-7 -34,-4 Q -41,-3 -50,-3 Z M -50,2 Q -43,0 -37,3 Q -42,5 -49,7 Z " +
        "M 51,-7 C 45,-8 39,-7 34,-4 Q 41,-3 50,-3 Z M 50,2 Q 43,0 37,3 Q 42,5 49,7 Z");
    private static readonly Geometry MuzzleOval = G(
        "M -26,10 C -24,3 -17,-1 -9,.6 C -5,.9 -2,3 0,4 C 5,1 11,-1 18,1 C 26,3 29,10 25,17 C 21,24 12,29 1,30 C -10,31 -21,28 -25,21 Q -29,16 -26,10 Z");
    // Coffee (简州猫) exact native paths from CoffeeArt.cs (3-stroke 川字纹 + 2 cheek bars + low open-face white mask + scalloped bib)
    private static readonly Geometry CoffeeForeheadGeo = G(
        "M -2.2,-46.5 Q 0,-47.5 2.2,-46.5 Q 1.5,-39.5 0,-34.5 Q -1.5,-39.5 -2.2,-46.5 Z " +
        "M -11.5,-45.5 Q -9.0,-46.5 -6.8,-44.8 Q -7.2,-38.5 -10.5,-33.8 Q -11.8,-39.5 -11.5,-45.5 Z " +
        "M 11.5,-45.5 Q 9.0,-46.5 6.8,-44.8 Q 7.2,-38.5 10.5,-33.8 Q 11.8,-39.5 11.5,-45.5 Z");
    private static readonly Geometry CoffeeCheeksGeo = G(
        "M -47.5,-9.5 Q -41.5,-10.2 -35.5,-8.0 Q -41.5,-6.6 -47.8,-6.2 Z " +
        "M -46.8,0.5 Q -40.8,-0.2 -34.8,2.2 Q -40.8,3.6 -46.5,3.8 Z " +
        "M 47.5,-9.5 Q 41.5,-10.2 35.5,-8.0 Q 41.5,-6.6 47.8,-6.2 Z " +
        "M 46.8,0.5 Q 40.8,-0.2 34.8,2.2 Q 40.8,3.6 46.5,3.8 Z");
    private static readonly Geometry CoffeeWhiteRimGeo = G(
        "M 0,-18.8 C 2.0,-11.5 4.8,-3.5 9.2,2.6 C 13.5,8.2 19.5,12.4 26.8,14.5 " +
        "Q 33.8,16.2 40.5,14.6 Q 46.2,13.2 51.5,9.5 L 52.5,38.0 L -52.5,38.0 L -51.5,9.5 " +
        "Q -46.2,13.2 -40.5,14.6 Q -33.8,16.2 -26.8,14.5 C -19.5,12.4 -13.5,8.2 -9.2,2.6 C -4.8,-3.5 -2.0,-11.5 0,-18.8 Z");
    private static readonly Geometry CoffeeMaskWhite = G(
        "M 0,-17.0 C 1.6,-10.2 4.0,-2.6 8.2,3.4 C 12.4,9.2 18.2,13.8 25.5,16.0 " +
        "Q 29.8,17.3 34.4,17.2 Q 39.2,17.0 43.8,15.2 Q 48.0,13.4 51.5,10.8 " +
        "L 52.5,38.0 L -52.5,38.0 L -51.5,10.8 Q -48.0,13.4 -43.8,15.2 Q -39.2,17.0 -34.4,17.2 Q -29.8,17.3 -25.5,16.0 " +
        "C -18.2,13.8 -12.4,9.2 -8.2,3.4 C -4.0,-2.6 -1.6,-10.2 0,-17.0 Z");
    private static readonly Geometry CoffeeBibShort = G(
        "M 182,102 C 189,112 205,110 214,111 C 225,110 240,111 244,102 " +
        "Q 250.8,108 245.6,114 Q 238.5,120.8 247.4,127.5 Q 257.1,133.2 248.9,139 Q 241.5,146 250.1,153 " +
        "Q 259.6,159.2 251.2,165.5 Q 243.7,172 252.6,178.5 Q 262.5,184.5 254.5,190.5 Q 247.6,197.2 256.5,204 " +
        "Q 264.1,209.8 257.8,215.5 Q 252.8,220.8 259,226 C 260,233 259,238 254,239 L 178,239 C 172,238 167,233 166,226 " +
        "Q 172,220.8 166.8,215.5 Q 160.2,209.8 167.7,204 Q 176.2,197.2 168.8,190.5 Q 160.2,184.5 169.7,178.5 " +
        "Q 178.4,172 171.4,165.5 Q 163.2,159.2 173.1,153 Q 182.1,146 175.2,139 Q 167.2,133.2 177.3,127.5 " +
        "Q 186.5,120.8 179.8,114 Q 174.9,108 182,102 Z");

    private static readonly Geometry RagdollBlaze = G(
        "M 0,-40 C -5,-26 -13,-14 -24,-2 C -34,9 -44,18 -49,29 L -46,42 L 46,42 L 49,29 C 44,18 34,9 24,-2 C 13,-14 5,-26 0,-40 Z");
    private static readonly Geometry TuxedoMask = G(
        "M 0,-8 C -10,-6 -24,2 -36,12 C -46,20 -50,28 -48,38 L 48,38 C 50,28 46,20 36,12 C 24,2 10,-6 0,-8 Z");

    // Japanese Bobtail (短尾三花) exact native paths from BobtailArt.cs
    private static readonly Geometry CalicoPatchL = G(
        "M -54,-78 L -13,-74 L -4,-46 Q -6,-35 -11,-30 L -10,-34 Q -14,-24 -8,-18 Q -5,-13 -8,-6 Q -12,0 -19,-1 Q -24,-4 -34,0 L -46,5 L -54,-22 Z");
    private static readonly Geometry CalicoPatchR = G(
        "M 2,-48 Q 9,-47 19,-50 L 51,-77 L 57,-25 L 53,15 Q 40,22 30,16 L 31,13 Q 22,14 19,6 Q 16,3 11,4 Q 8,-1 8,-9 Q 8,-21 13,-28 L 10,-26 Q 12,-35 7,-39 L 5,-31 Q 3,-40 2,-48 Z");
    private static readonly Geometry CalicoBrowL = G(
        "M -30,-33 Q -23,-37 -16,-39 Q -21,-35 -22,-31 Z M -32,-28 Q -26,-32 -21,-31 L -27,-27 Z");
    private static readonly Geometry CalicoBrowR = G(
        "M 29,-31 Q 37,-35 43,-35 L 40,-31 Q 32,-30 29,-27 Z");
    private static readonly Geometry CalicoMuzzle = G(
        "M -20,8 Q -12,4 -5,6 L 0,8 L 5,6 Q 14,3 22,11 Q 19,19 10,21 Q 4,27 -1,26 Q -14,24 -20,17 Z");
    private static readonly Geometry CalicoBodyDarkR = G("M 23,-10 Q 44,-8 53,18 L 58,66 Q 36,64 29,51 Q 22,37 26,25 Q 31,13 23,-10 Z");
    private static readonly Geometry CalicoBodyAccentR = G("M 29,32 Q 41,29 53,40 L 58,72 Q 53,78 44,75 Q 32,68 29,63 Q 32,54 27,50 Q 24,39 29,32 Z");
    private static readonly Geometry CalicoBodyAccentL = G("M -55,72 Q -43,66 -37,71 Q -28,77 -31,83 Q -26,94 -35,99 Q -41,104 -52,99 Z");
    private static readonly Geometry CalicoBodyDarkL = G("M -54,95 Q -43,90 -36,96 Q -26,104 -34,115 L -56,117 Z");
    private static readonly Geometry CalicoBodyChest = G("M -21,-4 Q -3,4 16,-4 Q 19,11 13,24 Q 10,25 7,31 Q -4,42 -3,44 Q -8,34 -15,31 Q -23,20 -21,-4 Z");
    private static readonly Geometry CowSpotLeft = G("M -52,-56 L -4,-56 C -8,-36 -18,-18 -34,-8 C -42,-4 -48,-1 -54,2 Z");

    private static readonly Geometry FlanksShort = G(
        "M 155,168 C 167,166 174,170 181,176 Q 169,173 157,176 Z M 156,180 Q 171,178 179,186 Q 169,183 156,188 Z " +
        "M 272,164 Q 257,164 249,173 Q 261,169 272,173 Z M 271,178 Q 258,177 250,186 Q 262,182 272,185 Z");
    private static readonly Geometry SwirlShort = G(
        "M 155,146 C 174,144 188,154 186,168 C 184,180 172,184 166,178 C 161,173 166,164 174,165 C 178,166 178,172 173,173 " +
        "C 170,174 169,170 171,168 C 164,167 160,178 168,186 C 178,195 196,184 195,166 C 194,146 176,136 155,139 Z " +
        "M 272,146 C 253,144 239,154 241,168 C 243,180 255,184 261,178 C 266,173 261,164 253,165 C 249,166 249,172 254,173 " +
        "C 257,174 258,170 256,168 C 263,167 267,178 259,186 C 249,195 231,184 232,166 C 233,146 251,136 272,139 Z");
    private static readonly Geometry BibShort = G(
        "M 182,102 C 189,112 205,110 214,111 C 225,110 240,111 246,101 Q 248,124 236,145 L 235,138 Q 230,153 220,163 L 219,156 Q 216,162 210,167 Q 205,158 199,153 L 198,157 Q 183,141 181,124 Z");
    private static readonly Geometry FullBellyShort = G(
        "M 182,102 C 190,108 200,106 214,107 C 228,106 238,108 244,102 C 250,112 252,130 250,150 C 248,175 246,205 252,226 C 254,234 252,239 246,239 L 180,239 C 174,239 172,234 174,226 C 180,205 178,175 176,150 C 174,130 176,112 182,102 Z");
    private static readonly Geometry HeartChestShort = G(
        "M 214,132 C 209,122 194,122 194,136 C 194,150 214,162 214,164 C 214,162 234,150 234,136 C 234,122 219,122 214,132 Z");

    private static readonly Geometry FrontSock = G(
        "M -9.2,1 C -10,-4 -9.9,-9 -7.3,-10.7 Q -5,-12 -2,-10.8 Q 1,-9.3 3.2,-10.7 Q 6.1,-12.5 8.3,-10.4 Q 10.3,-7 9.2,1 Q 7.2,8 0,9 Q -7.7,7.9 -9.2,1 Z");
    private static readonly Geometry WristBracelets = G(
        "M -15,-28 C -7,-29 -2,-26 2,-24.5 Q -6,-25 -15,-22 Z M -15,-19 C -7,-20 -2,-17 2,-15.5 Q -6,-16 -15,-13 Z");
    private static readonly Geometry TailBand = G("M -3,-13 Q .7,-11 4,-13 Q 1,0 4,13 Q -.2,11 -3,13 Q -4.4,0 -3,-13 Z");
    private static readonly Geometry BobtailPomShape = G(
        "M -4,3 C -9,-7 -3,-16 5,-17 Q 7,-25 13,-22 Q 19,-27 20,-22 C 33,-25 37,-12 32,-8 Q 36,-2 30,0 Q 28,7 20,7 Q 8,12 -4,3 Z");
    private static readonly Geometry BobtailCalicoDarkGeo = G(
        "M -11,-13 Q -6,-17 1,-15 Q 8,-13 12,-7 L 10,-8 Q 13,-3 22,1 L 19,2 L 24,7 L 10,12 L -14,10 Z");
    private static readonly Geometry BobtailCalicoStripesGeo = G(
        "M 14,-18 Q 18,-18 20,-15 M 22,-17 Q 26,-16 28,-13");

    // Nose, mouth, pupil special geometries (all frozen once!)
    private static readonly Geometry NoseShape = G("M -4.8,5.0 Q -3.6,3.0 0,4.0 Q 3.6,3.0 4.8,5.0 Q 5.0,6.6 1.6,9.2 Q 0,10.2 -1.6,9.2 Q -5.0,6.6 -4.8,5.0 Z");
    private static readonly Geometry SiameseNoseShape = G("M -4.2,13.2 Q 0,10.8 4.2,13.2 Q 2.4,18 0,18.6 Q -2.4,18 -4.2,13.2 Z");
    private static readonly Geometry SmileShape = G("M 0,9.2 L 0,12.2 C -1.6,15.5 -5.4,15.8 -7.6,12.8 M 0,12.2 C 1.8,15.4 5.4,15.6 7.6,12.8");
    private static readonly Geometry SlitPupilGeo = G("M 0,-10.2 C 2.4,-4.5 2.4,4.5 0,10.2 C -2.4,4.5 -2.4,-4.5 0,-10.2 Z");
    private static readonly Geometry StarPupilGeo = G("M 0,-5.4 L 1.4,-1.5 L 5.4,0 L 1.4,1.5 L 0,5.4 L -1.4,1.5 L -5.4,0 L -1.4,-1.5 Z");
    private static readonly Geometry HeartPupilGeo = G("M 0,4.5 C -4.8,1.5 -5.2,-2.8 -2.6,-4.0 C -1.0,-4.7 0,-3.2 0,-2.2 C 0,-3.2 1.0,-4.7 2.6,-4.0 C 5.2,-2.8 4.8,1.5 0,4.5 Z");
    private static readonly Geometry CrescentPupilGeo = G("M 1.4,-5.0 A 5.2,5.2 0 1,0 1.4,5.0 A 3.9,4.4 0 1,1 1.4,-5.0 Z");

    // 3-Slot Non-Exclusive Accessories (EXACT CustomSkinArt.cs snug skull-crown & neck coordinates!)
    private static readonly Geometry CollarBand = G("M -33,27 Q 0,38 33,27 L 31,34 Q 0,44 -31,34 Z");
    private static readonly Geometry BowLeft = G("M -1,35 C -8,28 -18,28 -17,36 C -16,43 -7,42 -1,37 Z");
    private static readonly Geometry BowRight = G("M 1,35 C 8,28 18,28 17,36 C 16,43 7,42 1,37 Z");
    private static readonly Geometry ScarfWrap = G("M -36,24 Q 0,38 36,24 Q 34,37 0,46 Q -34,37 -36,24 Z");
    private static readonly Geometry ScarfTail = G("M 10,36 L 23,38 L 27,60 L 12,57 Z");
    private static readonly Geometry TieBlade = G("M -4.5,35 L 4.5,35 L 7.5,58 L 0,65 L -7.5,58 Z");

    private static readonly Geometry BeretGeo = G("M -25,-43 C -25,-59 17,-63 28,-45 C 19,-39 -14,-38 -25,-43 Z");
    private static readonly Geometry CrownGeo = G("M -18,-44 L -22,-65 L -10,-54 L 0,-70 L 10,-54 L 22,-65 L 18,-44 Q 0,-40 -18,-44 Z");
    private static readonly Geometry WizardBrim = G("M -39,-43 Q 0,-34 39,-43 Q 43,-47 32,-50 Q 0,-42 -32,-50 Q -43,-47 -39,-43 Z");
    private static readonly Geometry WizardCone = G("M -24,-45 C -20,-62 -10,-76 3,-80 C 12,-82 22,-76 26,-68 C 16,-70 10,-66 13,-58 C 18,-52 21,-48 24,-45 Q 0,-39 -24,-45 Z");
    private static readonly Geometry WizardBand = G("M -22.5,-46.5 Q 0,-40 22.5,-46.5 L 20.5,-52.5 Q 0,-46 -20.5,-52.5 Z");
    private static readonly Geometry WizardStar = G("M 0,-54.5 L 1.6,-50.6 L 5.6,-49.6 L 2.2,-47.3 L 3.2,-43.4 L 0,-45.7 L -3.2,-43.4 L -2.2,-47.3 L -5.6,-49.6 L -1.6,-50.6 Z");
    private static readonly Geometry RibbonLeft = G("M 0,0 C -7,-6 -16,-5 -14,2 C -12,8 -5,7 0,2 Z");
    private static readonly Geometry RibbonRight = G("M 0,0 C 7,-6 16,-5 14,2 C 12,8 5,7 0,2 Z");
    private static readonly Geometry OrangeLeaf = G("M 1,-9 C 5,-14 11,-13 11,-8 C 8,-6 4,-6 1,-9 Z");
    private static readonly Geometry AhogeGeo = G("M -2,-44 C -9,-58 -2,-70 9,-66 C 1,-64 1,-54 4,-44 Z");
    private static readonly Geometry DevilHornLeft = G("M -18,-44 C -23,-53 -23,-63 -14,-66 C -15,-59 -12,-52 -8,-45 Z");
    private static readonly Geometry DevilHornRight = G("M 18,-44 C 23,-53 23,-63 14,-66 C 15,-59 12,-52 8,-45 Z");

    private static readonly Geometry AngelWingLeft = G("M 0,0 C -18,-26 -46,-36 -58,-22 C -64,-15 -56,-4 -44,0 C -58,4 -60,16 -46,20 C -52,26 -46,36 -30,32 C -18,30 -6,22 0,14 Z");
    private static readonly Geometry AngelFeather = G("M -12,-6 Q -32,-14 -46,-10 M -12,4 Q -30,4 -42,10");
    private static readonly Geometry DevilWingLeft = G("M 0,2 C -16,-22 -42,-34 -56,-22 C -46,-14 -44,-4 -52,4 C -40,2 -32,10 -36,20 C -24,14 -14,20 -14,28 C -6,20 -2,16 0,14 Z");
    private static readonly Geometry DevilRib = G("M -4,4 Q -24,-10 -44,-14 M -4,9 Q -22,4 -36,6");
    private static readonly Geometry CapeGeo = G("M 172,126 C 146,154 136,196 144,226 C 176,236 250,236 284,226 C 292,196 282,154 256,126 Z");

    private static readonly Brush PupilMatte = Solid(22, 24, 16); // Exact CatArt.cs Wednesday matte pupil!
    private static readonly Brush GlintWhite = Solid(255, 255, 255, 242);
    private static readonly Brush GlintSoft = Solid(255, 255, 255, 178);
    private static readonly Brush StarGold = Solid(255, 244, 184, 242);
    private static readonly Brush HeartPink = Solid(255, 178, 202, 238);
    private static readonly Brush EyeTopShade = Solid(28, 32, 24, 48);
    private static readonly Brush BellGold = Grad(Color.FromRgb(255, 226, 108), Color.FromRgb(226, 158, 28));
    private static readonly Pen BellEdge = Stroke(Color.FromRgb(142, 92, 16), 1.05);
    private static readonly Pen CapeTrim = Stroke(Color.FromRgb(236, 198, 108), 1.6);
    private static readonly Brush LeafGreen = Grad(Color.FromRgb(124, 198, 88), Color.FromRgb(68, 144, 52));
    private static readonly Pen LeafEdge = Stroke(Color.FromRgb(46, 102, 36), 0.9);
    private static readonly Brush GlassLens = Solid(224, 244, 255, 48);
    private static readonly Pen GlassGlint = Stroke(Color.FromArgb(185, 255, 255, 255), 1.15);
    private static readonly Brush GemRuby = Solid(234, 88, 104);
    private static readonly Brush GemAqua = Solid(112, 206, 244);

    public static PetZone ContainsCat(CompiledSkinV2 skin, Point pointer, double time, double gazeX, double gazeY, Point leftPaw, double sleep, double margin = 0)
    {
        if (skin != null && (skin.Data.BodyShape == SkinV2BodyShape.MaineCoon || skin.Data.BodyShape == SkinV2BodyShape.FluffyLong))
            return TabbyArt.ContainsCat(pointer, time, gazeX, gazeY, leftPaw, sleep, margin);
        return CatArt.ContainsCat(CatStyle.Wednesday, pointer, time, gazeX, gazeY, leftPaw, sleep, margin);
    }

    public static void DrawPortrait(DrawingContext dc, CompiledSkinV2 skin)
    {
        if (skin == null) return;
        DrawHead(dc, skin, 0, 0, 0, 0, 0.5, 0, 0, default(CatMood), false, false, false);
    }

    public static void Draw(DrawingContext dc, CompiledSkinV2 skin, double t, double gazeX, double gazeY,
                            double blink, Point leftPaw, Point rightPaw, double leftActivity, double rightActivity,
                            double pawRaised = -1, Action<DrawingContext> between = null, CatMood mood = default(CatMood))
    {
        if (skin == null) return;
        CatSkinV2Data d = skin.Data;
        SkinV2Adjust adj = d.Adjust;
        bool maine = d.BodyShape == SkinV2BodyShape.MaineCoon;
        bool fluffy = d.BodyShape == SkinV2BodyShape.FluffyLong;
        bool longHair = maine || fluffy;
        bool chubby = d.BodyShape == SkinV2BodyShape.Chubby;

        double gx = CatArt.Limit(gazeX, -1, 1);
        double gy = CatArt.Limit(gazeY, -1, 1);
        double sleep = CatArt.Limit(mood.Sleep, 0, 1);
        double lift = CatArt.Limit(mood.ScruffLift, 0, 1);
        double crouch = CatArt.Limit(mood.Crouch, 0, 1) * (1 - lift);
        double happy = CatArt.Limit(mood.HappyPet, 0, 1) * (1 - sleep) * (1 - lift);
        double impatient = CatArt.Limit(mood.Impatient, 0, 1) * (1 - sleep) * (1 - lift);
        double highLeft = CatArt.Smooth((195 - leftPaw.Y) / 45);
        double lean = CatArt.Smooth((157 - leftPaw.X) / 50) * (1 - sleep) * (1 - highLeft) * (1 - lift);
        double breath = Math.Sin(t * (sleep > 0.5 ? 1.15 : 1.7)) * (sleep > 0.5 ? 1.7 : 0.72);
        double angerBreath = 0.5 + 0.5 * Math.Sin(t * 6.8);

        double yawn = CatArt.Limit(mood.Yawn, 0, 1) * (1 - sleep) * (1 - lift);
        double knead = CatArt.Limit(mood.Knead, 0, 1) * (1 - sleep) * (1 - lift);
        double loaf = CatArt.Limit(mood.CatLoaf, 0, 1) * (1 - sleep) * (1 - lift);
        double stretch = CatArt.Limit(mood.Stretch, 0, 1) * (1 - sleep) * (1 - lift);
        double musicActive = Math.Max(mood.MusicHeadphones, mood.MusicSpeaker) * (1 - sleep) * (1 - lift);

        double baseWidth = (chubby ? 1.07 : 1.0) * adj.BodyWidth;
        double syScale = (1.0 - 0.45 * sleep - 0.10 * crouch + 0.025 * happy * Math.Sin(t * 5.0) + 0.07 * lift
            + 0.045 * yawn - 0.18 * loaf + 0.025 * knead * Math.Sin(mood.KneadPhase * 2.0)) * adj.BodyHeight;
        double sxScale = (1.0 + 0.04 * sleep + 0.04 * crouch + 0.02 * happy - 0.06 * lift
            + 0.035 * yawn + 0.14 * loaf) * baseWidth;

        double nuzzleLean = -mood.PetNuzzleX * 0.10 * happy;
        double bodyLean = (lean + nuzzleLean - mood.PushLean) * (1.0 - stretch);
        double torsoShear = bodyLean * 0.282 - lift * 0.13;
        double torsoOffset = -233 * bodyLean * 0.282 + 108 * lift * 0.13;

        // 1. Back Accessory Slot (Wings / Cape / Backpack) + Tail
        if (d.BackAcc != SkinV2BackAcc.None && stretch < 0.35)
        {
            dc.PushOpacity(1.0 - CatArt.Smooth(stretch / 0.35));
            DrawBackAccessory(dc, skin, t, bodyLean, torsoShear, torsoOffset, sxScale, syScale, sleep, crouch, lift, loaf, baseWidth, happy + mood.GamingMode * 0.5);
            dc.Pop();
        }
        DrawTail(dc, skin, t, mood, happy, impatient, sleep, crouch, lift, stretch);

        // 2. Torso
        if (stretch > 0.02)
        {
            Geometry stretchBody = CatArt.BuildStretchTorsoGeometry(stretch, mood.StretchQuiver);
            dc.PushTransform(new MatrixTransform(1, 0, torsoShear, 1, torsoOffset, 0));
            dc.PushTransform(new TranslateTransform(214, 235));
            dc.PushTransform(new ScaleTransform(sxScale, syScale));
            dc.PushTransform(new TranslateTransform(-214, -235));
            CatArt.DrawStretchBackHindLeg(dc, longHair ? skin.HeadFur : skin.BodyFur, stretch, mood.StretchQuiver);
            dc.DrawGeometry(longHair ? skin.HeadFur : skin.BodyFur, null, stretchBody);
            double frontAlpha = 1.0 - CatArt.Smooth(CatArt.Limit(stretch / 0.36, 0, 1));
            if (frontAlpha > 0.02)
            {
                dc.PushOpacity(frontAlpha);
                DrawBodyMarkingsShort(dc, skin, stretchBody);
                dc.Pop();
            }
            if (stretch > 0.12) DrawStretchMarkings(dc, skin, stretchBody, stretch);
            dc.Pop(); dc.Pop(); dc.Pop(); dc.Pop();
        }
        else if (longHair)
        {
            double bTop = maine ? TabbyArt.BodyTop : FluffyBodyTop;
            double bW = maine ? TabbyArt.BodyWidth : FluffyBodyWidth;
            double bH = maine ? TabbyArt.BodyHeight : FluffyBodyHeight;
            Geometry bGeo = maine ? TabbyArt.Body : FluffyBody;
            double bodyYShift = (1.0 - syScale) * (235.0 - bTop);
            dc.PushTransform(new MatrixTransform(1, 0, torsoShear, 1, torsoOffset, 0));
            dc.PushTransform(new TranslateTransform(214, bTop + bodyYShift));
            dc.PushTransform(new ScaleTransform(bW * sxScale, bH * syScale));
            dc.DrawGeometry(skin.HeadFur, null, bGeo);
            DrawBodyMarkingsLong(dc, skin, bGeo);
            dc.Pop(); dc.Pop(); dc.Pop();
        }
        else
        {
            dc.PushTransform(new MatrixTransform(1, 0, torsoShear, 1, torsoOffset, 0));
            dc.PushTransform(new TranslateTransform(214, 235));
            dc.PushTransform(new ScaleTransform(sxScale, syScale));
            dc.PushTransform(new TranslateTransform(-214, -235));
            dc.DrawGeometry(skin.BodyFur, null, CatArt.Body);
            DrawBodyMarkingsShort(dc, skin, CatArt.Body);
            dc.Pop(); dc.Pop(); dc.Pop(); dc.Pop();
            if (sleep > 0.1)
            {
                dc.PushOpacity(CatArt.Smooth((sleep - 0.1) / 0.5));
                dc.DrawEllipse(skin.BodyFur, null, new Point(214, 198), 53.0 * baseWidth, 36.0);
                dc.Pop();
            }
        }
        if (lift > 0.02) CatArt.DrawScruffNape(dc, longHair ? skin.HeadFur : skin.BodyFur, lift);

        // 3. Mid-layer (keyboard & mouse / gamepad)
        if (between != null) between(dc);

        // 4. Arms
        double groom = CatArt.Limit(mood.Groom, 0, 1) * (1 - sleep) * (1 - lift);
        double groomSide = mood.GroomSide < 0 ? -1.0 : 1.0;
        double groomLick = CatArt.Limit(mood.GroomLick, 0, 1) * groom;
        bool groomLeftFront = groom > 0.08 && groomSide < 0;
        bool groomRightFront = groom > 0.08 && groomSide > 0;
        if (!groomRightFront) DrawArm(dc, skin, false, rightPaw, bodyLean, rightActivity, pawRaised, sxScale, syScale, stretch);
        if (!groomLeftFront) DrawArm(dc, skin, true, leftPaw, bodyLean, leftActivity, pawRaised, sxScale, syScale, stretch);

        if (loaf > 0.18)
        {
            dc.PushOpacity(CatArt.Smooth((loaf - 0.18) / 0.45));
            dc.DrawEllipse(longHair ? skin.HeadFur : skin.BodyFur, null, new Point(214, 212), 48.0 * baseWidth, 22.0);
            dc.Pop();
        }

        // Chest ruff (Maine Coon or FluffyLong) with RuffScale slider
        if (d.ShowRuff && stretch < 0.25)
        {
            double bTop = maine ? TabbyArt.BodyTop : (fluffy ? FluffyBodyTop : 114.0);
            double bW = (maine ? TabbyArt.BodyWidth : FluffyBodyWidth) * adj.RuffScale;
            double bH = (maine ? TabbyArt.BodyHeight : FluffyBodyHeight) * adj.RuffScale;
            Geometry rGeo = maine ? TabbyArt.Ruff : FluffyRuff;
            double bodyYShift = (1.0 - syScale) * (235.0 - bTop);
            dc.PushOpacity(1.0 - CatArt.Smooth(stretch / 0.25));
            dc.PushTransform(new MatrixTransform(1, 0, torsoShear, 1, torsoOffset, 0));
            dc.PushTransform(new TranslateTransform(214, bTop + bodyYShift));
            dc.PushTransform(new ScaleTransform(bW * sxScale * (1.0 - 0.22 * sleep), bH * syScale));
            dc.DrawGeometry(skin.RuffBrush, null, rGeo);
            dc.Pop(); dc.Pop(); dc.Pop(); dc.Pop();
        }

        // 5. Head + Neck Slot + Head Slot + Context & Holiday Overlays
        double twitchL = Math.Max(CatArt.Limit(mood.EarTwitchL, 0, 1), 0.36 * yawn) * (1 - sleep) * (1 - lift);
        double twitchR = Math.Max(CatArt.Limit(mood.EarTwitchR, 0, 1), 0.36 * yawn) * (1 - sleep) * (1 - lift);
        double nuzzleX = mood.PetNuzzleX * 3.2 * happy;
        double nuzzleY = mood.PetNuzzleY * 1.5 * happy + 1.0 * happy + 2.2 * impatient;
        double shakeX = impatient > 0.02 ? Math.Sin(t * 26.0) * 1.9 * impatient : 0;
        double musicBobY = Math.Sin(t * 7.2) * (1.2 + 2.0 * mood.AudioBeat) * musicActive;
        double musicBobRot = Math.Sin(t * 3.6) * (2.4 + 3.0 * mood.AudioBeat) * musicActive;
        double munchY = Math.Sin(t * 14.0) * 1.3 * mood.PopcornMunch * (1 - sleep) * (1 - lift);
        double stretchS = CatArt.Smooth(stretch);
        double hx = 214 - (longHair ? 33.5 : 36.8) * lean * (1 - stretchS) - 26.0 * stretchS + mood.PushLean * 26.0
            + gx * 3.2 * (1 - sleep) - 2.0 * sleep + nuzzleX + shakeX - 9.5 * lift + groomSide * 4.2 * groom;
        double headRestY = ComputeIdleHeadY(d);
        double hyNorm = headRestY + breath + gy * 2.0 + lean * 1.4 + 12.0 * crouch + nuzzleY + 5.0 * lift
            + (6.5 + 3.2 * groomLick) * groom - Math.Max(mood.EarTwitchL, mood.EarTwitchR) * 1.6
            - 5.5 * yawn + 18.0 * loaf + 86.0 * stretchS + Math.Sin(mood.KneadPhase) * 2.2 * knead + musicBobY + munchY;
        // Strict top-edge headroom guard: ensure ears & hats never clip at y < 0 even when BodyHeight/FaceHeight/EarScale are maxed!
        double minSafeHy = 6.0 - ComputeHeadTopLocal(d) * adj.FaceHeight;
        if (hyNorm < minSafeHy) hyNorm = minSafeHy;
        double hy = hyNorm + ((maine ? 182 : (fluffy ? 186 : 180)) + breath - hyNorm) * sleep;
        double hrot = (gx * 2.8 - lean * 2.4 + mood.PetNuzzleX * 5.2 * happy + Math.Sin(t * 5.2) * 2.2 * happy + Math.Sin(t * 22.0) * 2.8 * impatient
            + groomSide * (8.5 + 3.5 * groomLick) * groom + (mood.EarTwitchR - mood.EarTwitchL) * 3.8
            + mood.HeadTiltDeg + musicBobRot + Math.Sin(mood.KneadPhase) * 3.6 * knead - 6.5 * yawn - 5.0 * stretchS + mood.PushLean * 12.0) * (1 - sleep) * (1 - lift)
            - 8.5 * sleep - 10.5 * lift - mood.DragSwing * 0.15 * lift;

        double browAnger = Math.Max(mood.Anger, impatient * 0.92) * (1 - lift);
        double eyeBoost = Math.Max(crouch, Math.Max(lift * 0.55, mood.GamingMode * 0.42));
        double happyEyes = Math.Max(happy, Math.Max(yawn * 0.92, Math.Max(knead * 0.85, Math.Max(stretch * 0.85, mood.CelebrateHeart))));

        bool hasGlasses = d.HeadAcc == SkinV2HeadAcc.Glasses;
        bool hasNeck = d.NeckAcc != SkinV2NeckAcc.None && stretch < 0.25 && sleep < 0.6;
        bool hasHeadHat = d.HeadAcc != SkinV2HeadAcc.None && d.HeadAcc != SkinV2HeadAcc.Glasses;
        // Auto-yield Head slot to Holiday hats or Headphones so accessories never awkwardly collide!
        bool yieldHead = mood.HolidayOutfit != HolidayOutfitKind.None || mood.MusicHeadphones > 0.25;

        dc.PushTransform(new TranslateTransform(hx, hy));
        dc.PushTransform(new RotateTransform(hrot));
        dc.PushTransform(new ScaleTransform(adj.FaceWidth, adj.FaceHeight));
        CatArt.DrawHeadWithEarTwitch(dc, twitchL, twitchR, delegate
        {
            DrawHead(dc, skin, gx, gy, blink, browAnger, angerBreath, eyeBoost, happyEyes, mood, hasNeck, hasHeadHat && !yieldHead, hasGlasses);
        });
        CatArt.DrawContextHeadOverlays(dc, t, mood, hasGlasses, hasNeck, hasHeadHat && !yieldHead);
        if (mood.EarTwitchL > 0.08) CatArt.DrawEarTwitchMark(dc, -1, mood.EarTwitchL);
        if (mood.EarTwitchR > 0.08) CatArt.DrawEarTwitchMark(dc, 1, mood.EarTwitchR);
        double blushAmt = Math.Max(happy, Math.Max(lift * 0.38, Math.Max(groom * 0.45, Math.Max(knead * 0.72, mood.CelebrateHeart))));
        if (blushAmt > 0.05) CatArt.DrawBlush(dc, blushAmt);
        if (mood.Sweat > 0.01) CatArt.DrawSweat(dc, t, mood.Sweat);
        if (mood.Anger > 0.01 && lift < 0.5) CatArt.DrawAnger(dc, t, mood.Anger, CatArt.HasRightBadge(mood));
        if (impatient > 0.05) CatArt.DrawImpatientMark(dc, t, impatient);
        dc.Pop(); dc.Pop(); dc.Pop();

        if (groomRightFront) DrawArm(dc, skin, false, rightPaw, bodyLean, rightActivity, pawRaised, sxScale, syScale, stretch);
        if (groomLeftFront) DrawArm(dc, skin, true, leftPaw, bodyLean, leftActivity, pawRaised, sxScale, syScale, stretch);
        if (groomLick > 0.04 && mood.GroomWash < 0.45)
        {
            dc.PushTransform(new TranslateTransform(hx, hy));
            dc.PushTransform(new RotateTransform(hrot));
            dc.PushTransform(new ScaleTransform(adj.FaceWidth, adj.FaceHeight));
            CatArt.DrawGroomTongue(dc, groomSide, groomLick, groom);
            dc.Pop(); dc.Pop(); dc.Pop();
        }
    }

    private static void DrawTail(DrawingContext dc, CompiledSkinV2 skin, double t, CatMood mood,
                                 double happy, double impatient, double sleep, double crouch, double lift, double stretch)
    {
        CatSkinV2Data d = skin.Data;
        SkinV2Adjust adj = d.Adjust;
        double music = Math.Max(mood.MusicHeadphones, mood.MusicSpeaker);

        if (d.TailShape == SkinV2TailShape.BobtailPom)
        {
            double stretchS = CatArt.Smooth(stretch);
            double pomSpeed = 2.0 + mood.Anger * 2.8 + impatient * 3.4 + happy * 0.6 + mood.GamingMode * 1.8 + music * 0.8 + stretch * 2.6;
            double pomAmp = 3.2 + mood.Anger * 2.6 + impatient * 3.0 + happy * 1.1 + mood.GamingMode * 1.8 + music * 0.9;
            double px = 254.0 + 8.0 * stretchS;
            double py = 206.0 + 8.0 * sleep + 6.0 * lift - 118.0 * stretchS + mood.StretchQuiver * stretchS;
            dc.PushTransform(new TranslateTransform(px, py));
            dc.PushTransform(new RotateTransform(Math.Sin(t * pomSpeed) * pomAmp - 12.0 * stretchS));
            dc.PushTransform(new ScaleTransform(adj.TailThick, adj.TailThick));
            bool calicoPom = d.FacePattern == SkinFacePattern.Calico || d.BodyPattern == SkinBodyPattern.Patches;
            dc.DrawGeometry(calicoPom ? skin.CalicoTailFur : skin.TailFur, null, BobtailPomShape);
            dc.PushClip(BobtailPomShape);
            if (calicoPom)
            {
                dc.DrawGeometry(skin.CalicoDarkBrush, null, BobtailCalicoDarkGeo);
                dc.DrawGeometry(null, skin.CalicoTailStripePen, BobtailCalicoStripesGeo);
            }
            else if (d.TailPattern != SkinTailStyle.Solid)
            {
                dc.PushOpacity(0.65);
                dc.DrawEllipse(skin.AccentBrush, null, new Point(16, -8), 12, 10);
                dc.Pop();
            }
            if (skin.TailOverlay != null) dc.DrawDrawing(skin.TailOverlay);
            dc.Pop(); dc.Pop(); dc.Pop(); dc.Pop();
            return;
        }

        if (d.TailShape == SkinV2TailShape.Plume && stretch <= 0.02)
        {
            double tailSpeed = 1.8 + mood.Anger * 2.8 + impatient * 3.4 + crouch * 2.2 - sleep * 1.1 + happy * 0.45 + mood.GamingMode * 1.8 + music * 0.85;
            double tailAmp = 2.6 + mood.Anger * 2.4 + impatient * 3.0 + crouch * 2.6 + happy * 1.1 + mood.GamingMode * 1.8 + music * 1.1;
            dc.PushTransform(new TranslateTransform(250, 202 + 12 * sleep + 8 * lift));
            dc.PushTransform(new RotateTransform(14 * sleep + 12 * lift + Math.Sin(t * tailSpeed) * tailAmp));
            dc.PushTransform(new ScaleTransform(0.95 * adj.TailLength, 0.95 * adj.TailThick));
            dc.DrawGeometry(skin.TailFur, null, TabbyArt.Tail);
            if (d.TailPattern == SkinTailStyle.TabbyRings)
            {
                dc.PushClip(TabbyArt.Tail);
                dc.PushOpacity(0.68);
                dc.DrawEllipse(skin.AccentBrush, null, new Point(38, -22), 12, 26);
                dc.DrawEllipse(skin.AccentBrush, null, new Point(64, -50), 14, 28);
                dc.DrawEllipse(skin.AccentBrush, null, new Point(90, -72), 15, 26);
                dc.Pop(); dc.Pop();
            }
            else if (d.TailPattern == SkinTailStyle.LightTip || d.TailPattern == SkinTailStyle.DarkTip)
            {
                dc.PushClip(TabbyArt.Tail);
                dc.DrawEllipse(d.TailPattern == SkinTailStyle.LightTip ? skin.BellyBrush : skin.AccentBrush, null, new Point(92, -74), 24, 26);
                dc.Pop();
            }
            if (skin.TailOverlay != null)
            {
                dc.PushClip(TabbyArt.Tail);
                dc.DrawDrawing(skin.TailOverlay);
                dc.Pop();
            }
            dc.Pop(); dc.Pop(); dc.Pop();
            return;
        }

        double freq = 1.9 + mood.Anger * 3.0 + impatient * 3.4 + crouch * 2.4 - sleep * 1.2 + happy * 0.45 + mood.GamingMode * 1.8 + music * 0.85 + stretch * 2.2;
        double amp = 1.0 + mood.Anger * 0.65 + impatient * 0.72 + crouch * 0.75 - sleep * 0.65 + happy * 0.25 + mood.GamingMode * 0.45 + music * 0.30;
        double wave = Math.Sin(t * freq) * amp;
        double tip = Math.Sin(t * freq - 0.68) * amp;
        double droop = sleep * 24.0 + lift * 16.0;
        StreamGeometry tail = stretch > 0.02
            ? CatArt.BuildStretchTailGeometry(wave, tip, stretch, mood.StretchQuiver)
            : CatArt.BuildTailGeometry(wave, tip, droop);

        bool scaleTail = stretch <= 0.02 && (Math.Abs(adj.TailLength - 1.0) > 0.005 || Math.Abs(adj.TailThick - 1.0) > 0.005 || d.TailShape == SkinV2TailShape.ThickPlush);
        if (scaleTail)
        {
            double th = adj.TailThick * (d.TailShape == SkinV2TailShape.ThickPlush ? 1.25 : 1.0);
            dc.PushTransform(new TranslateTransform(251, 206));
            dc.PushTransform(new ScaleTransform(adj.TailLength, th));
            dc.PushTransform(new TranslateTransform(-251, -206));
        }

        Brush tBrush = d.FacePattern == SkinFacePattern.SiamesePoint ? skin.AccentBrush : skin.TailFur;
        dc.DrawGeometry(tBrush, null, tail);
        if (d.TailPattern == SkinTailStyle.TabbyRings)
        {
            if (stretch > 0.02)
            {
                CatArt.DrawStretchTailBands(dc, tail, skin.AccentSoftBrush, skin.AccentSoftBrush, wave, tip, stretch, mood.StretchQuiver);
            }
            else
            {
                dc.PushClip(tail);
                TailMark(dc, skin.AccentSoftBrush, 275, 208 + wave * 0.7 + droop * 0.15, -7);
                TailMark(dc, skin.AccentSoftBrush, 289.5, 203 + wave * 1.7 + droop * 0.45, -43 + wave * 3);
                TailMark(dc, skin.AccentSoftBrush, 304, 183 + wave * 2.5 + droop * 0.75, -48 + tip * 4);
                TailMark(dc, skin.AccentSoftBrush, 320, 174 + tip * 5 + droop * 0.95, -13 + tip * 8);
                dc.Pop();
            }
        }
        else if (d.TailPattern == SkinTailStyle.LightTip || d.TailPattern == SkinTailStyle.DarkTip)
        {
            Brush tipBr = d.TailPattern == SkinTailStyle.LightTip ? skin.BellyBrush : skin.AccentBrush;
            if (stretch > 0.02)
                CatArt.DrawStretchTailBands(dc, tail, null, tipBr, wave, tip, stretch, mood.StretchQuiver);
            else
            {
                dc.PushClip(tail);
                dc.DrawEllipse(tipBr, null, new Point(322, 174 + tip * 5 + droop * 0.95), 14, 14);
                dc.Pop();
            }
        }
        if (skin.TailOverlay != null && stretch <= 0.02)
        {
            dc.PushClip(tail);
            dc.PushTransform(new TranslateTransform(251, 206 + droop * 0.35));
            dc.DrawDrawing(skin.TailOverlay);
            dc.Pop(); dc.Pop();
        }

        if (scaleTail) { dc.Pop(); dc.Pop(); dc.Pop(); }
    }

    private static void TailMark(DrawingContext dc, Brush color, double x, double y, double angle)
    {
        dc.PushTransform(new TranslateTransform(x, y));
        dc.PushTransform(new RotateTransform(angle));
        dc.DrawGeometry(color, null, TailBand);
        dc.Pop(); dc.Pop();
    }

    private static void DrawBodyMarkingsShort(DrawingContext dc, CompiledSkinV2 skin, Geometry clipBody)
    {
        CatSkinV2Data d = skin.Data;
        dc.PushClip(clipBody);
        if (d.BodyPattern == SkinBodyPattern.FlankStripes || d.BodyPattern == SkinBodyPattern.Mackerel)
        {
            dc.PushOpacity(0.72);
            dc.DrawGeometry(skin.AccentBrush, null, FlanksShort);
            dc.Pop();
        }
        else if (d.BodyPattern == SkinBodyPattern.ClassicSwirl)
        {
            dc.PushOpacity(0.78);
            dc.DrawGeometry(skin.AccentBrush, null, SwirlShort);
            dc.Pop();
        }
        else if (d.BodyPattern == SkinBodyPattern.Patches)
        {
            dc.PushTransform(new TranslateTransform(214, 118));
            dc.DrawGeometry(skin.CalicoDarkBrush, null, CalicoBodyDarkR);
            dc.DrawGeometry(skin.AccentBrush, null, CalicoBodyAccentR);
            dc.DrawGeometry(skin.AccentBrush, null, CalicoBodyAccentL);
            dc.DrawGeometry(skin.CalicoDarkBrush, null, CalicoBodyDarkL);
            dc.Pop();
        }
        else if (d.BodyPattern == SkinBodyPattern.CowMottled || d.BodyPattern == SkinBodyPattern.TortieMottle)
        {
            dc.DrawEllipse(skin.AccentBrush, null, new Point(180, 152), 24, 26);
            dc.DrawEllipse(skin.CalicoDarkBrush, null, new Point(248, 178), 24, 28);
            dc.DrawEllipse(skin.AccentBrush, null, new Point(240, 126), 18, 18);
        }
        else if (d.BodyPattern == SkinBodyPattern.BackSaddle || d.BodyPattern == SkinBodyPattern.ShoulderCape)
        {
            dc.PushOpacity(0.82);
            dc.DrawEllipse(skin.AccentBrush, null, new Point(214, 124), 48, 32);
            dc.Pop();
        }
        else if (d.BodyPattern == SkinBodyPattern.Spotted)
        {
            dc.PushOpacity(0.74);
            dc.DrawEllipse(skin.AccentBrush, null, new Point(178, 152), 8, 6);
            dc.DrawEllipse(skin.AccentBrush, null, new Point(250, 156), 8, 6);
            dc.DrawEllipse(skin.AccentBrush, null, new Point(174, 184), 9, 7);
            dc.DrawEllipse(skin.AccentBrush, null, new Point(252, 188), 9, 7);
            dc.Pop();
        }

        if (d.FacePattern == SkinFacePattern.SiamesePoint && d.BellyStyle != SkinBellyStyle.None)
        {
            // Exact SiameseArt.cs soft radial-gradient cream chest fading smoothly into fawn sides.
            dc.DrawEllipse(skin.SiameseChestWash, null, new Point(214, 150), 36, 56);
        }
        else if (d.BodyPattern == SkinBodyPattern.Patches && d.BellyStyle == SkinBellyStyle.Bib)
        {
            dc.PushTransform(new TranslateTransform(214, 118));
            dc.DrawGeometry(skin.BellyBrush, null, CalicoBodyChest);
            dc.Pop();
        }
        else if (d.BellyStyle == SkinBellyStyle.Bib)
        {
            dc.DrawGeometry(skin.BellyBrush, null, BibShort);
        }
        else if (d.BellyStyle == SkinBellyStyle.FullBelly || d.BellyStyle == SkinBellyStyle.TabbyBelly || d.BellyStyle == SkinBellyStyle.TuxedoV)
        {
            dc.DrawGeometry(skin.BellyBrush, null, d.FacePattern == SkinFacePattern.CoffeeMask ? CoffeeBibShort : FullBellyShort);
        }
        else if (d.BellyStyle == SkinBellyStyle.HeartChest)
        {
            dc.DrawGeometry(skin.BellyBrush, null, HeartChestShort);
        }
        if (skin.BodyOverlay != null)
        {
            dc.PushTransform(new TranslateTransform(214, 175));
            dc.DrawDrawing(skin.BodyOverlay);
            dc.Pop();
        }
        dc.Pop();
    }

    private static void DrawBodyMarkingsLong(DrawingContext dc, CompiledSkinV2 skin, Geometry clipBody)
    {
        CatSkinV2Data d = skin.Data;
        dc.PushClip(clipBody);
        if (d.BodyPattern == SkinBodyPattern.FlankStripes || d.BodyPattern == SkinBodyPattern.ClassicSwirl || d.BodyPattern == SkinBodyPattern.Mackerel)
        {
            dc.PushOpacity(0.78);
            dc.DrawEllipse(skin.AccentBrush, null, new Point(-38, 48), 18, 6.5);
            dc.DrawEllipse(skin.AccentBrush, null, new Point(38, 48), 18, 6.5);
            dc.DrawEllipse(skin.AccentBrush, null, new Point(-42, 72), 20, 7);
            dc.DrawEllipse(skin.AccentBrush, null, new Point(42, 72), 20, 7);
            dc.DrawEllipse(skin.AccentBrush, null, new Point(-40, 96), 18, 6.5);
            dc.DrawEllipse(skin.AccentBrush, null, new Point(40, 96), 18, 6.5);
            dc.Pop();
        }
        else if (d.BodyPattern == SkinBodyPattern.Patches)
        {
            dc.DrawGeometry(skin.CalicoDarkBrush, null, CalicoBodyDarkR);
            dc.DrawGeometry(skin.AccentBrush, null, CalicoBodyAccentR);
            dc.DrawGeometry(skin.AccentBrush, null, CalicoBodyAccentL);
            dc.DrawGeometry(skin.CalicoDarkBrush, null, CalicoBodyDarkL);
        }
        else if (d.BodyPattern == SkinBodyPattern.CowMottled || d.BodyPattern == SkinBodyPattern.TortieMottle)
        {
            dc.DrawEllipse(skin.AccentBrush, null, new Point(-34, 56), 24, 26);
            dc.DrawEllipse(skin.CalicoDarkBrush, null, new Point(34, 80), 24, 28);
        }
        else if (d.BodyPattern == SkinBodyPattern.BackSaddle || d.BodyPattern == SkinBodyPattern.ShoulderCape)
        {
            dc.PushOpacity(0.75);
            dc.DrawEllipse(skin.AccentBrush, null, new Point(0, 22), 48, 32);
            dc.Pop();
        }
        if (d.FacePattern == SkinFacePattern.SiamesePoint && d.BellyStyle != SkinBellyStyle.None)
        {
            dc.DrawEllipse(skin.SiameseChestWash, null, new Point(0, 48), 34, 52);
        }
        else if (d.BodyPattern == SkinBodyPattern.Patches && d.BellyStyle == SkinBellyStyle.Bib)
        {
            dc.DrawGeometry(skin.BellyBrush, null, CalicoBodyChest);
        }
        else if (d.BellyStyle != SkinBellyStyle.None)
        {
            dc.DrawEllipse(skin.BellyBrush, null, new Point(0, 76), 23, 44);
        }
        if (skin.BodyOverlay != null)
        {
            dc.PushTransform(new TranslateTransform(0, 62));
            dc.DrawDrawing(skin.BodyOverlay);
            dc.Pop();
        }
        dc.Pop();
    }

    private static void DrawStretchMarkings(DrawingContext dc, CompiledSkinV2 skin, Geometry stretchBody, double stretch)
    {
        CatSkinV2Data d = skin.Data;
        Brush cream = d.BellyStyle != SkinBellyStyle.None ? skin.BellyBrush : null;
        if (d.BodyPattern == SkinBodyPattern.FlankStripes || d.BodyPattern == SkinBodyPattern.ClassicSwirl
            || d.BodyPattern == SkinBodyPattern.Mackerel || d.BodyPattern == SkinBodyPattern.Spotted)
        {
            CatArt.DrawStretchTabbyMarkings(dc, stretchBody, skin.StretchStripeWide, skin.StretchStripeThin, cream, stretch);
        }
        else if (d.BodyPattern == SkinBodyPattern.Patches || d.BodyPattern == SkinBodyPattern.CowMottled
            || d.BodyPattern == SkinBodyPattern.TortieMottle || d.BodyPattern == SkinBodyPattern.BackSaddle)
        {
            CatArt.DrawStretchCalicoMarkings(dc, stretchBody, skin.AccentBrush, skin.CalicoDarkBrush, stretch);
        }
        else if (d.FacePattern == SkinFacePattern.SiamesePoint || d.FacePattern == SkinFacePattern.RagdollMask)
        {
            CatArt.DrawStretchSiameseMarkings(dc, stretchBody, skin.SiameseStretchWash, skin.AccentSoftBrush, stretch);
        }
    }

    private static void DrawArm(DrawingContext dc, CompiledSkinV2 skin, bool left, Point paw, double lean, double activity,
                                double pawRaised, double sxScale, double syScale, double stretch)
    {
        double side = left ? -1 : 1;
        double raised = pawRaised >= 0 ? pawRaised : CatArt.Smooth((221 - paw.Y) / 32);
        Point a = CatArt.ShoulderPoint(left, lean, sxScale, syScale);
        if (stretch > 0.01) a = CatArt.StretchShoulderPoint(left, a, stretch);
        Point b, c;
        CatArt.ComputeArmControls(a, paw, side, raised, out b, out c, stretch);
        double pawRadius = 8.4 + CatArt.Limit(activity, 0, 1) * 1.0;
        StreamGeometry limb = CatArt.BuildArmGeometry(a, b, c, paw, pawRadius);

        Brush armBrush = (skin.Data.FacePattern == SkinFacePattern.CoffeeMask && skin.Data.BellyStyle == SkinBellyStyle.FullBelly)
            ? skin.BellyBrush : skin.BodyFur;
        dc.DrawGeometry(armBrush, null, limb);
        Vector dir = paw - c;
        if (dir.LengthSquared < 0.001) dir = new Vector(0, 1);
        dir.Normalize();

        SkinPawStyle ps = skin.Data.PawStyle;
        if (ps == SkinPawStyle.Socks || ps == SkinPawStyle.HighBoots)
        {
            dc.PushClip(limb);
            dc.PushTransform(new MatrixTransform(dir.Y, -dir.X, dir.X, dir.Y, paw.X, paw.Y));
            dc.DrawGeometry(skin.PawBrush, null, FrontSock);
            dc.Pop(); dc.Pop();
            dc.DrawEllipse(skin.PawBrush, null, paw, pawRadius + 0.35, pawRadius * (0.94 - 0.06 * activity));
        }
        else if (ps == SkinPawStyle.TabbyBracelets)
        {
            dc.PushClip(limb);
            dc.PushTransform(new MatrixTransform(dir.Y, -dir.X, dir.X, dir.Y, paw.X, paw.Y));
            dc.DrawGeometry(skin.AccentSoftBrush, null, WristBracelets);
            dc.Pop(); dc.Pop();
            dc.DrawEllipse(skin.PawBrush, null, paw, pawRadius + 0.35, pawRadius * (0.94 - 0.06 * activity));
        }
        else if (ps == SkinPawStyle.DarkPoints)
        {
            dc.DrawEllipse(skin.AccentBrush, null, paw, pawRadius + 0.35, pawRadius * (0.94 - 0.06 * activity));
        }
        else
        {
            dc.DrawEllipse(skin.BodyFur, null, paw, pawRadius + 0.35, pawRadius * (0.94 - 0.06 * activity));
        }
    }

    private static void DrawHead(DrawingContext dc, CompiledSkinV2 skin, double gx, double gy, double blink,
                                 double anger, double angerBreath, double crouch, double happyPet,
                                 CatMood mood, bool drawNeckSlot, bool drawHeadSlot, bool drawGlasses)
    {
        CatSkinV2Data d = skin.Data;
        SkinV2Adjust adj = d.Adjust;
        bool useDecoupled = d.Mode == SkinV2Mode.Build
            || Math.Abs(adj.EarSpread) > 0.05
            || Math.Abs(adj.EarScale - 1.0) > 0.01
            || d.EarLeft != d.EarRight
            || d.HeteroEars
            || d.EarLeft == SkinV2EarShape.Fold
            || d.EarLeft == SkinV2EarShape.Rounded;

        bool bakedStandard = !useDecoupled && d.HeadShape == SkinV2HeadShape.Standard;
        Geometry skullClip;
        if (!useDecoupled && d.HeadShape == SkinV2HeadShape.MaineCoon)
        {
            skullClip = TabbyArt.Head;
            dc.DrawGeometry(skin.HeadFur, null, TabbyArt.Head);
            dc.DrawGeometry(skin.InnerEarBrush, null, EarLynxInL);
            dc.PushTransform(new ScaleTransform(-1, 1));
            dc.DrawGeometry(skin.InnerEarBrush, null, EarLynxInL);
            dc.Pop();
            if (d.DarkEarTips)
            {
                dc.DrawGeometry(skin.AccentBrush, null, EarLynxTipL);
                dc.PushTransform(new ScaleTransform(-1, 1));
                dc.DrawGeometry(skin.AccentBrush, null, EarLynxTipL);
                dc.Pop();
            }
        }
        else if (bakedStandard)
        {
            skullClip = CatArt.Head;
            dc.DrawGeometry(skin.HeadFur, null, CatArt.Head);
        }
        else
        {
            // Decoupled ears rooted 9px deep inside skull -> EarSpread [-6,+6] NEVER shows a seam!
            skullClip = d.HeadShape == SkinV2HeadShape.MaineCoon ? SkullMaineCoon
                : (d.HeadShape == SkinV2HeadShape.Chubby ? SkullChubby : SkullStandard);
            DrawIndependentEar(dc, skin, -1, d.EarLeft, adj.EarScale, adj.EarSpread);
            DrawIndependentEar(dc, skin, 1, d.EarRight, adj.EarScale, adj.EarSpread);
            dc.DrawGeometry(skin.HeadFur, null, skullClip);
        }

        // Face pattern + inner ears (on baked standard head, drawn ABOVE Calico/Siamese ear masks!) + P3/P4 Head patches
        dc.PushClip(skullClip);
        DrawFacePattern(dc, skin, bakedStandard);
        if (bakedStandard)
        {
            dc.DrawGeometry(skin.InnerEarBrush, null, CatArt.EarLeft);
            dc.DrawGeometry(d.FacePattern == SkinFacePattern.Calico ? skin.CalicoRightInnerEarBrush : skin.InnerEarBrush, null, CatArt.EarRight);
            if (d.DarkEarTips)
            {
                dc.DrawGeometry(skin.AccentBrush, null, EarPointTipL);
                dc.PushTransform(new ScaleTransform(-1, 1));
                dc.DrawGeometry(skin.AccentBrush, null, EarPointTipL);
                dc.Pop();
            }
        }
        if (skin.HeadOverlay != null) dc.DrawDrawing(skin.HeadOverlay);
        dc.Pop();

        // Eyes (7 pupil styles, strict CatArt.cs Wednesday bead formula!)
        DrawEye(dc, skin, -1, gx, gy, blink, anger, angerBreath, crouch, happyPet);
        DrawEye(dc, skin, 1, gx, gy, blink, anger, angerBreath, crouch, happyPet);

        // Nose, mouth & whiskers (hidden only on solid Bead-eye black cats like Wednesday)
        bool showMuzzleDetail = d.FacePattern != SkinFacePattern.None || d.PupilStyle != SkinV2PupilStyle.Bead || d.HeadShape == SkinV2HeadShape.MaineCoon;
        if (showMuzzleDetail)
        {
            if (d.FacePattern == SkinFacePattern.SiamesePoint)
            {
                dc.DrawGeometry(skin.NoseBrush, null, SiameseNoseShape);
            }
            else
            {
                dc.DrawGeometry(null, skin.LipPen, SmileShape);
                dc.DrawGeometry(skin.NoseBrush, null, NoseShape);
            }
        }
        DrawWhiskers(dc, skin, -1, gx);
        DrawWhiskers(dc, skin, 1, gx);

        // Neck & Head Accessory Slots (exact CustomSkinArt.cs snug skull-crown & neck coordinates!)
        if (drawNeckSlot) DrawNeckAccessory(dc, skin);
        if (drawGlasses) DrawGlasses(dc, skin);
        if (drawHeadSlot) DrawHeadAccessory(dc, skin);
    }

    private static void DrawIndependentEar(DrawingContext dc, CompiledSkinV2 skin, double side, SkinV2EarShape kind, double scale, double spread)
    {
        Geometry outer = kind == SkinV2EarShape.Lynx ? EarLynxL
            : (kind == SkinV2EarShape.Fold ? EarFoldL : (kind == SkinV2EarShape.Rounded ? EarRoundL : EarPointL));
        Geometry inner = kind == SkinV2EarShape.Lynx ? EarLynxInL
            : (kind == SkinV2EarShape.Fold ? EarFoldInL : (kind == SkinV2EarShape.Rounded ? EarRoundInL : EarPointInL));

        Brush outerBrush = side < 0 ? skin.EarLeftFur : skin.EarRightFur;
        Brush innerBrush = skin.InnerEarBrush;
        if (skin.Data.FacePattern == SkinFacePattern.SiamesePoint || skin.Data.FacePattern == SkinFacePattern.RagdollMask)
        {
            outerBrush = skin.AccentBrush;
        }
        else if (skin.Data.FacePattern == SkinFacePattern.Calico && !skin.Data.HeteroEars)
        {
            outerBrush = side < 0 ? skin.AccentBrush : skin.CalicoDarkBrush;
            if (side > 0) innerBrush = skin.CalicoRightInnerEarBrush;
        }

        double sx = 1.0 + (scale - 1.0) * 0.45;
        dc.PushTransform(new ScaleTransform(-side, 1.0));
        dc.PushTransform(new TranslateTransform(-spread, 0));
        dc.PushTransform(new TranslateTransform(-28, -22));
        dc.PushTransform(new ScaleTransform(sx, scale));
        dc.PushTransform(new TranslateTransform(28, 22));

        dc.DrawGeometry(outerBrush, null, outer);
        dc.DrawGeometry(innerBrush, null, inner);
        if (skin.Data.DarkEarTips && (kind == SkinV2EarShape.Lynx || kind == SkinV2EarShape.Pointed))
        {
            dc.DrawGeometry(skin.AccentBrush, null, kind == SkinV2EarShape.Lynx ? EarLynxTipL : EarPointTipL);
        }
        if (kind == SkinV2EarShape.Fold)
        {
            dc.DrawGeometry(null, skin.FoldCreasePen, EarFoldCreaseL);
        }
        dc.Pop(); dc.Pop(); dc.Pop(); dc.Pop(); dc.Pop();
    }

    private static void DrawFacePattern(DrawingContext dc, CompiledSkinV2 skin, bool bakedEars)
    {
        SkinFacePattern fp = skin.Data.FacePattern;
        if (fp == SkinFacePattern.TabbyM || fp == SkinFacePattern.AmericanShorthair)
        {
            dc.DrawGeometry(skin.AccentBrush, null, ForeheadM);
            dc.PushOpacity(0.78);
            dc.DrawGeometry(skin.AccentBrush, null, CheekLines);
            dc.Pop();
            dc.DrawGeometry(skin.MuzzleBrush, null, MuzzleOval);
        }
        else if (fp == SkinFacePattern.CoffeeMask)
        {
            // Exact CoffeeArt.cs: 3-stroke 川字纹 + 2 short cheek strokes + feathered low inverted-V white open face.
            dc.PushOpacity(0.86);
            dc.DrawGeometry(skin.AccentBrush, null, CoffeeForeheadGeo);
            dc.Pop();
            dc.PushOpacity(0.76);
            dc.DrawGeometry(skin.AccentBrush, null, CoffeeCheeksGeo);
            dc.Pop();
            dc.PushOpacity(0.72);
            dc.DrawGeometry(skin.CoffeeMaskFeatherBrush, null, CoffeeWhiteRimGeo);
            dc.Pop();
            dc.DrawGeometry(skin.MuzzleBrush, null, CoffeeMaskWhite);
        }
        else if (fp == SkinFacePattern.SiamesePoint)
        {
            // Exact SiameseArt.cs: top-down gradient dark seal ears + dual soft radial eye/muzzle mask.
            if (bakedEars)
            {
                dc.DrawRectangle(skin.SiameseEarWash, null, new Rect(-48, -66, 40, 30));
                dc.DrawRectangle(skin.SiameseEarWash, null, new Rect(14, -66, 34, 30));
            }
            dc.DrawEllipse(skin.SiameseMaskWash, null, new Point(0, -5), 33, 27);
            dc.DrawEllipse(skin.SiameseMaskLowerWash, null, new Point(0, 9), 14, 17);
        }
        else if (fp == SkinFacePattern.RagdollMask)
        {
            if (bakedEars)
            {
                dc.DrawEllipse(skin.AccentBrush, null, new Point(-34, -46), 24, 28);
                dc.DrawEllipse(skin.AccentBrush, null, new Point(34, -46), 24, 28);
            }
            dc.DrawEllipse(skin.SiameseMaskWash, null, new Point(0, -14), 38, 22);
            dc.DrawGeometry(skin.MuzzleBrush, null, RagdollBlaze);
        }
        else if (fp == SkinFacePattern.Tuxedo || fp == SkinFacePattern.BlueBicolor)
        {
            dc.DrawGeometry(skin.MuzzleBrush, null, TuxedoMask);
        }
        else if (fp == SkinFacePattern.Calico || fp == SkinFacePattern.Tortie)
        {
            // Exact BobtailArt.cs: jagged apricot left mask + charcoal right mask + subtle brows + cream muzzle.
            dc.DrawGeometry(skin.AccentBrush, null, CalicoPatchL);
            dc.DrawGeometry(skin.CalicoDarkBrush, null, CalicoPatchR);
            dc.PushOpacity(0.35);
            dc.DrawGeometry(skin.CalicoDarkBrush, null, CalicoBrowL);
            dc.DrawGeometry(skin.MuzzleBrush, null, CalicoBrowR);
            dc.Pop();
            dc.DrawGeometry(skin.MuzzleBrush, null, CalicoMuzzle);
        }
        else if (fp == SkinFacePattern.CowSpots)
        {
            dc.DrawGeometry(skin.AccentBrush, null, CowSpotLeft);
            dc.DrawEllipse(skin.AccentBrush, null, new Point(32, -32), 20, 18);
        }
    }

    private static void DrawEye(DrawingContext dc, CompiledSkinV2 skin, double side, double gx, double gy, double blink,
                                double anger, double angerBreath, double crouch, double happyPet)
    {
        SkinV2Adjust adj = skin.Data.Adjust;
        SkinV2PupilStyle ps = skin.Data.PupilStyle;
        bool isBead = ps == SkinV2PupilStyle.Bead;
        double angle = side * (3.0 + adj.EyeTilt) + gx * 4.0;
        double x = side * (19.1 + adj.EyeSpread) + gx * 2.6;
        double y = (skin.Data.HeadShape == SkinV2HeadShape.MaineCoon ? -12.2 : -15.8) + gy * 1.7 - side * gx * 1.1;
        double width = 13.0 * adj.EyeSize * (1 - Math.Max(0, side * gx) * 0.095);
        double height = 12.5 * adj.EyeSize * (1 - blink);

        dc.PushTransform(new RotateTransform(angle, x, y));
        if (happyPet > 0.32 && blink < 0.85)
        {
            CatArt.DrawHappyEye(dc, x, y, width, skin.LidPen);
        }
        else if (height < 1.6)
        {
            StreamGeometry slit = new StreamGeometry();
            using (StreamGeometryContext g = slit.Open())
            {
                g.BeginFigure(new Point(x - width * 0.86, y), false, false);
                g.QuadraticBezierTo(new Point(x, y + 3.0), new Point(x + width * 0.86, y - 0.2), true, true);
            }
            slit.Freeze();
            dc.DrawGeometry(null, skin.LidPen, slit);
        }
        else
        {
            Brush irisBrush = side < 0 ? skin.LeftIrisBrush : skin.RightIrisBrush;
            EllipseGeometry iris = new EllipseGeometry(new Point(x, y), width, height);
            iris.Freeze();
            // STRICT RED LINE: Bead (豆豆眼) has NO outer stroke & NO fake highlight, matching CatArt.cs line 618 verbatim!
            dc.DrawGeometry(irisBrush, isBead ? null : skin.EyeEdgePen, iris);
            dc.PushClip(iris);
            double boost = (1.0 + 0.16 * crouch) * adj.EyeSize;
            if (isBead)
            {
                dc.DrawEllipse(PupilMatte, null, new Point(x + gx * 7.8, y + gy * 6.7), (4.3 + Math.Abs(gy) * 0.8) * boost, 8.1 * boost);
            }
            else
            {
                dc.DrawEllipse(EyeTopShade, null, new Point(x, y - height * 0.84), width * 1.12, height * 0.48);
                double px = x + gx * 5.2;
                double py = y + gy * 4.4;
                if (ps == SkinV2PupilStyle.Oval)
                {
                    dc.DrawEllipse(PupilMatte, null, new Point(px, py), 4.5 * boost, 8.2 * boost);
                    dc.DrawEllipse(GlintWhite, null, new Point(px - 3.3 * adj.EyeSize, py - 4.1 * adj.EyeSize), 2.2 * adj.EyeSize, 1.8 * adj.EyeSize);
                    dc.DrawEllipse(GlintSoft, null, new Point(px + 3.0 * adj.EyeSize, py + 3.8 * adj.EyeSize), 1.0 * adj.EyeSize, 1.0 * adj.EyeSize);
                }
                else if (ps == SkinV2PupilStyle.Round)
                {
                    dc.DrawEllipse(PupilMatte, null, new Point(px, py), 7.5 * boost, 7.6 * boost);
                    dc.DrawEllipse(GlintWhite, null, new Point(px - 3.5 * adj.EyeSize, py - 3.5 * adj.EyeSize), 2.6 * adj.EyeSize, 2.3 * adj.EyeSize);
                    dc.DrawEllipse(GlintSoft, null, new Point(px + 3.2 * adj.EyeSize, py + 3.5 * adj.EyeSize), 1.2 * adj.EyeSize, 1.2 * adj.EyeSize);
                }
                else if (ps == SkinV2PupilStyle.Slit)
                {
                    dc.PushTransform(new TranslateTransform(px, py));
                    dc.PushTransform(new ScaleTransform(boost, boost));
                    dc.DrawGeometry(PupilMatte, null, SlitPupilGeo);
                    dc.Pop(); dc.Pop();
                    dc.DrawEllipse(GlintWhite, null, new Point(px - 3.2 * adj.EyeSize, py - 4.1 * adj.EyeSize), 1.9 * adj.EyeSize, 1.6 * adj.EyeSize);
                }
                else if (ps == SkinV2PupilStyle.Star)
                {
                    dc.DrawEllipse(PupilMatte, null, new Point(px, py), 7.4 * boost, 7.4 * boost);
                    dc.PushTransform(new TranslateTransform(px - 0.4, py - 0.5));
                    dc.PushTransform(new ScaleTransform(adj.EyeSize, adj.EyeSize));
                    dc.DrawGeometry(StarGold, null, StarPupilGeo);
                    dc.Pop(); dc.Pop();
                    dc.DrawEllipse(GlintWhite, null, new Point(px + 3.4 * adj.EyeSize, py + 3.6 * adj.EyeSize), 1.05 * adj.EyeSize, 1.05 * adj.EyeSize);
                }
                else if (ps == SkinV2PupilStyle.Heart)
                {
                    dc.DrawEllipse(PupilMatte, null, new Point(px, py), 7.4 * boost, 7.4 * boost);
                    dc.PushTransform(new TranslateTransform(px, py + 0.3));
                    dc.PushTransform(new ScaleTransform(adj.EyeSize, adj.EyeSize));
                    dc.DrawGeometry(HeartPink, null, HeartPupilGeo);
                    dc.Pop(); dc.Pop();
                    dc.DrawEllipse(GlintWhite, null, new Point(px - 3.3 * adj.EyeSize, py - 4.0 * adj.EyeSize), 1.7 * adj.EyeSize, 1.4 * adj.EyeSize);
                }
                else // Crescent
                {
                    dc.DrawEllipse(PupilMatte, null, new Point(px, py), 7.4 * boost, 7.4 * boost);
                    dc.PushTransform(new TranslateTransform(px - 0.4, py));
                    dc.PushTransform(new ScaleTransform(adj.EyeSize, adj.EyeSize));
                    dc.DrawGeometry(StarGold, null, CrescentPupilGeo);
                    dc.Pop(); dc.Pop();
                    dc.DrawEllipse(GlintWhite, null, new Point(px - 3.6 * adj.EyeSize, py - 3.8 * adj.EyeSize), 1.5 * adj.EyeSize, 1.3 * adj.EyeSize);
                }
            }
            dc.Pop();
            if (anger > 0.01)
                CatArt.DrawAngryEyelid(dc, x, y, width, height, side, skin.LidFur, skin.LidPen, anger, angerBreath);
        }
        dc.Pop();
    }

    private static void DrawWhiskers(DrawingContext dc, CompiledSkinV2 skin, double side, double gx)
    {
        double cheek = side * 26 + gx * 3;
        for (int k = 0; k < 3; ++k)
        {
            Point start = new Point(cheek + side * (0.8 - k * 0.4), 6 + k * 5.0);
            Point end = new Point(cheek + side * (29 - k * 2.4), start.Y + (k - 0.8) * 5.6);
            StreamGeometry w = new StreamGeometry();
            using (StreamGeometryContext g = w.Open())
            {
                g.BeginFigure(start, false, false);
                g.QuadraticBezierTo(new Point((start.X + end.X) / 2, start.Y - 1.1 + k * 0.65), end, true, true);
            }
            w.Freeze();
            dc.DrawGeometry(null, skin.WhiskerPen, w);
            dc.DrawLine(skin.WhiskerRootPen, start, new Point(start.X + side * (6.2 - k * 0.9), start.Y - 0.45 + k * 0.65));
        }
    }

    private static void DrawBackAccessory(DrawingContext dc, CompiledSkinV2 skin, double t, double bodyLean,
                                          double torsoShear, double torsoOffset, double sxScale, double syScale,
                                          double sleep, double crouch, double lift, double loaf, double scale, double excited)
    {
        SkinV2BackAcc b = skin.Data.BackAcc;
        if (b == SkinV2BackAcc.AngelWings || b == SkinV2BackAcc.DevilWings)
        {
            Geometry wGeo = b == SkinV2BackAcc.AngelWings ? AngelWingLeft : DevilWingLeft;
            Geometry dGeo = b == SkinV2BackAcc.AngelWings ? AngelFeather : DevilRib;
            double flap = Math.Sin(t * (3.8 + excited * 3.6)) * (5.5 + excited * 4.5);
            double cx = 214.0 - 16.0 * bodyLean - 4.0 * lift;
            double cy = 154.0 + 28.0 * sleep + 8.0 * crouch + 4.0 * lift + 8.0 * loaf;
            double sp = 36.0 * sxScale;
            double sc = scale * (1.0 - 0.14 * sleep);
            for (int side = -1; side <= 1; side += 2)
            {
                dc.PushTransform(new TranslateTransform(cx + side * sp, cy));
                dc.PushTransform(new ScaleTransform(side < 0 ? sc : -sc, sc));
                dc.PushTransform(new RotateTransform(flap));
                dc.DrawGeometry(skin.BackAccBrush, skin.BackAccPen, wGeo);
                dc.PushOpacity(0.55);
                dc.DrawGeometry(null, skin.BackAccPen, dGeo);
                dc.Pop(); dc.Pop(); dc.Pop(); dc.Pop();
            }
        }
        else if (b == SkinV2BackAcc.Cape || b == SkinV2BackAcc.Backpack)
        {
            // Lock Cape and Backpack 1:1 to the exact torso shear/lean/sleep/crouch/loaf/lift/width/height transform.
            dc.PushTransform(new MatrixTransform(1, 0, torsoShear, 1, torsoOffset, 0));
            dc.PushTransform(new TranslateTransform(214, 235));
            dc.PushTransform(new ScaleTransform(sxScale, syScale));
            dc.PushTransform(new TranslateTransform(-214, -235));
            if (b == SkinV2BackAcc.Cape)
            {
                dc.DrawGeometry(skin.BackAccBrush, CapeTrim, CapeGeo);
            }
            else
            {
                dc.DrawRoundedRectangle(skin.BackAccBrush, skin.BackAccPen, new Rect(150, 140, 24, 44), 10, 10);
                dc.DrawRoundedRectangle(skin.BackAccBrush, skin.BackAccPen, new Rect(254, 140, 24, 44), 10, 10);
            }
            dc.Pop(); dc.Pop(); dc.Pop(); dc.Pop();
        }
    }

    private static void DrawNeckAccessory(DrawingContext dc, CompiledSkinV2 skin)
    {
        SkinV2NeckAcc n = skin.Data.NeckAcc;
        double yOff = skin.Data.HeadShape == SkinV2HeadShape.MaineCoon ? 5.0 : 0.0;
        if (yOff > 0) dc.PushTransform(new TranslateTransform(0, yOff));
        if (n == SkinV2NeckAcc.BowTie)
        {
            dc.DrawGeometry(skin.NeckAccBrush, skin.NeckAccPen, CollarBand);
            dc.DrawGeometry(skin.NeckAccBrush, skin.NeckAccPen, BowLeft);
            dc.DrawGeometry(skin.NeckAccBrush, skin.NeckAccPen, BowRight);
            dc.DrawEllipse(skin.NeckAccBrush, skin.NeckAccPen, new Point(0, 36.2), 3.6, 3.4);
        }
        else if (n == SkinV2NeckAcc.CollarBell)
        {
            dc.DrawGeometry(skin.NeckAccBrush, skin.NeckAccPen, CollarBand);
            dc.DrawEllipse(BellGold, BellEdge, new Point(0, 39.5), 5.6, 5.6);
            dc.DrawLine(BellEdge, new Point(-3.5, 40.5), new Point(3.5, 40.5));
            dc.DrawEllipse(GlintSoft, null, new Point(-1.8, 37.6), 1.5, 1.1);
        }
        else if (n == SkinV2NeckAcc.Scarf)
        {
            dc.DrawGeometry(skin.NeckAccBrush, skin.NeckAccPen, ScarfWrap);
            dc.DrawGeometry(skin.NeckAccBrush, skin.NeckAccPen, ScarfTail);
        }
        else if (n == SkinV2NeckAcc.Tie)
        {
            dc.DrawGeometry(skin.NeckAccBrush, skin.NeckAccPen, CollarBand);
            dc.DrawGeometry(skin.NeckAccBrush, skin.NeckAccPen, TieBlade);
        }
        if (yOff > 0) dc.Pop();
    }

    private static void DrawGlasses(DrawingContext dc, CompiledSkinV2 skin)
    {
        double ey = skin.Data.HeadShape == SkinV2HeadShape.MaineCoon ? -12.2 : -15.5;
        dc.DrawEllipse(GlassLens, skin.HeadAccPen, new Point(-19.5, ey), 14.5, 13.8);
        dc.DrawEllipse(GlassLens, skin.HeadAccPen, new Point(19.5, ey), 14.5, 13.8);
        dc.DrawLine(skin.HeadAccPen, new Point(-5.0, ey - 0.5), new Point(5.0, ey - 0.5));
        dc.DrawLine(skin.HeadAccPen, new Point(-34.0, ey - 1.0), new Point(-45.5, ey - 4.0));
        dc.DrawLine(skin.HeadAccPen, new Point(34.0, ey - 1.0), new Point(45.5, ey - 4.0));
        dc.DrawLine(GlassGlint, new Point(-26.0, ey - 6.0), new Point(-22.0, ey - 8.5));
        dc.DrawLine(GlassGlint, new Point(13.0, ey - 6.0), new Point(17.0, ey - 8.5));
    }

    // Snug skull-crown head accessories anchored to y = -43..-45 (NEVER ear tip -73!)
    private static void DrawHeadAccessory(DrawingContext dc, CompiledSkinV2 skin)
    {
        SkinV2HeadAcc h = skin.Data.HeadAcc;
        if (h == SkinV2HeadAcc.Beret)
        {
            dc.PushTransform(new RotateTransform(-4.0, 0, -44.0));
            dc.DrawGeometry(skin.HeadAccBrush, skin.HeadAccPen, BeretGeo);
            dc.DrawLine(skin.HeadAccPen, new Point(1, -57), new Point(5, -64));
            dc.Pop();
        }
        else if (h == SkinV2HeadAcc.Crown)
        {
            dc.DrawGeometry(skin.HeadAccBrush, skin.HeadAccPen, CrownGeo);
            dc.DrawEllipse(GemRuby, null, new Point(0, -50), 2.7, 2.7);
            dc.DrawEllipse(GemAqua, null, new Point(-11, -48), 2.0, 2.0);
            dc.DrawEllipse(GemAqua, null, new Point(11, -48), 2.0, 2.0);
        }
        else if (h == SkinV2HeadAcc.WizardHat)
        {
            dc.PushTransform(new RotateTransform(-5.0, 0, -45.0));
            dc.DrawGeometry(skin.HeadAccBrush, skin.HeadAccPen, WizardBrim);
            dc.DrawGeometry(skin.HeadAccBrush, skin.HeadAccPen, WizardCone);
            dc.DrawGeometry(BellGold, BellEdge, WizardBand);
            dc.DrawGeometry(BellGold, BellEdge, WizardStar);
            dc.Pop();
        }
        else if (h == SkinV2HeadAcc.HeadRibbon)
        {
            dc.PushTransform(new TranslateTransform(26.0, -42.0));
            dc.PushTransform(new RotateTransform(22.0));
            dc.DrawGeometry(skin.HeadAccBrush, skin.HeadAccPen, RibbonLeft);
            dc.DrawGeometry(skin.HeadAccBrush, skin.HeadAccPen, RibbonRight);
            dc.DrawEllipse(skin.HeadAccBrush, skin.HeadAccPen, new Point(0, 0.5), 3.4, 3.2);
            dc.Pop(); dc.Pop();
        }
        else if (h == SkinV2HeadAcc.HeadOrange)
        {
            dc.PushTransform(new TranslateTransform(0, -54.0));
            dc.DrawEllipse(skin.HeadAccBrush, skin.HeadAccPen, new Point(0, 0), 12.2, 10.6);
            dc.DrawEllipse(GlintSoft, null, new Point(-4.0, -3.6), 3.0, 1.8);
            dc.DrawGeometry(LeafGreen, LeafEdge, OrangeLeaf);
            dc.Pop();
        }
        else if (h == SkinV2HeadAcc.Halo)
        {
            dc.DrawEllipse(null, skin.HaloGlowPen, new Point(0, -64.0), 23.0, 6.2);
            dc.DrawEllipse(null, skin.HaloPen, new Point(0, -64.0), 23.0, 6.2);
        }
        else if (h == SkinV2HeadAcc.DevilHorns)
        {
            dc.DrawGeometry(skin.HeadAccBrush, skin.HeadAccPen, DevilHornLeft);
            dc.DrawGeometry(skin.HeadAccBrush, skin.HeadAccPen, DevilHornRight);
        }
        else if (h == SkinV2HeadAcc.Ahoge)
        {
            dc.DrawGeometry(skin.HeadFur, skin.EyeEdgePen, AhogeGeo);
        }
    }

    // --- Headroom guard & exact Zone coordinate transforms (for P3 Patch drag & P4 Brush drawing) ---
    public static double ComputeHeadTopLocal(CatSkinV2Data d)
    {
        if (d == null) return -64.0;
        double eL = EarBaseTopY(d.EarLeft);
        double eR = EarBaseTopY(d.EarRight);
        double minEarBase = Math.Min(eL, eR);
        double earTop = -22.0 + (minEarBase + 22.0) * d.Adjust.EarScale;
        double accTop = -48.0;
        switch (d.HeadAcc)
        {
            case SkinV2HeadAcc.WizardHat: accTop = -79.0; break;
            case SkinV2HeadAcc.Halo: accTop = -74.0; break;
            case SkinV2HeadAcc.Crown: accTop = -67.0; break;
            case SkinV2HeadAcc.HeadOrange: accTop = -68.0; break;
            case SkinV2HeadAcc.DevilHorns: accTop = -64.0; break;
            case SkinV2HeadAcc.Ahoge: accTop = -66.0; break;
            case SkinV2HeadAcc.Beret: accTop = -62.0; break;
            case SkinV2HeadAcc.HeadRibbon: accTop = -56.0; break;
        }
        return Math.Min(earTop, accTop);
    }

    private static double EarBaseTopY(SkinV2EarShape ear)
    {
        if (ear == SkinV2EarShape.Lynx) return -74.0;
        if (ear == SkinV2EarShape.Pointed) return -63.0;
        if (ear == SkinV2EarShape.Rounded) return -53.0;
        return -47.0;
    }

    public static double ComputeIdleHeadY(CatSkinV2Data d)
    {
        if (d == null) return 86.0;
        bool maine = d.BodyShape == SkinV2BodyShape.MaineCoon;
        bool fluffy = d.BodyShape == SkinV2BodyShape.FluffyLong;
        double rest = maine ? (TabbyArt.BodyTop - 13.0) : (fluffy ? (FluffyBodyTop - 2.0) : 86.0);
        // Slightly lift/lower head with BodyHeight while preserving headroom
        rest -= (d.Adjust.BodyHeight - 1.0) * 32.0;
        double minSafe = 6.0 - ComputeHeadTopLocal(d) * d.Adjust.FaceHeight;
        return rest < minSafe ? minSafe : rest;
    }

    public static Matrix GetZoneMatrix(CompiledSkinV2 skin, SkinV2Zone zone)
    {
        Matrix m = Matrix.Identity;
        if (skin == null) return m;
        CatSkinV2Data d = skin.Data;
        SkinV2Adjust adj = d.Adjust;
        bool maine = d.BodyShape == SkinV2BodyShape.MaineCoon;
        bool fluffy = d.BodyShape == SkinV2BodyShape.FluffyLong;
        bool chubby = d.BodyShape == SkinV2BodyShape.Chubby;
        double baseWidth = (chubby ? 1.10 : 1.0) * adj.BodyWidth;

        if (zone == SkinV2Zone.Head)
        {
            m.Scale(adj.FaceWidth, adj.FaceHeight);
            m.Translate(214.0, ComputeIdleHeadY(d));
            return m;
        }
        if (zone == SkinV2Zone.Body)
        {
            if (maine || fluffy)
            {
                double bTop = maine ? TabbyArt.BodyTop : FluffyBodyTop;
                double bW = maine ? TabbyArt.BodyWidth : FluffyBodyWidth;
                double bH = maine ? TabbyArt.BodyHeight : FluffyBodyHeight;
                double bodyYShift = (1.0 - adj.BodyHeight) * (235.0 - bTop);
                m.Translate(0, 62.0);
                m.Scale(bW * baseWidth, bH * adj.BodyHeight);
                m.Translate(214.0, bTop + bodyYShift);
            }
            else
            {
                m.Translate(0, 175.0 - 235.0);
                m.Scale(baseWidth, adj.BodyHeight);
                m.Translate(214.0, 235.0);
            }
            return m;
        }
        // Tail zone
        if (d.TailShape == SkinV2TailShape.Plume)
        {
            m.Scale(0.95 * adj.TailLength, 0.95 * adj.TailThick);
            m.Translate(250.0, 202.0);
        }
        else if (d.TailShape == SkinV2TailShape.BobtailPom)
        {
            m.Scale(adj.TailThick, adj.TailThick);
            m.Translate(254.0, 206.0);
        }
        else
        {
            double th = adj.TailThick * (d.TailShape == SkinV2TailShape.ThickPlush ? 1.25 : 1.0);
            m.Scale(adj.TailLength, th);
            m.Translate(251.0, 206.0);
        }
        return m;
    }

    private static readonly Geometry IdleTailHitGeo = CatArt.BuildTailGeometry(0, 0, 0);
    private static readonly Pen TailHitPen = Stroke(Colors.Black, 12.0);

    // Pixel-exact zone hit test matching the exact Head/Body/Tail clip geometries used by Draw().
    // Used when dragging a free patch across body parts so it seamlessly switches clip zone without jumping.
    public static SkinV2Zone HitTestBodyZone(CompiledSkinV2 skin, Point canvasPt, SkinV2Zone fallback)
    {
        if (skin == null) return fallback;
        CatSkinV2Data d = skin.Data;

        // 1. Head first (head overlaps upper chest/neck)
        Matrix mh = GetZoneMatrix(skin, SkinV2Zone.Head);
        if (mh.HasInverse)
        {
            mh.Invert();
            Point hp = mh.Transform(canvasPt);
            Geometry skull = d.HeadShape == SkinV2HeadShape.MaineCoon ? SkullMaineCoon
                : (d.HeadShape == SkinV2HeadShape.Chubby ? SkullChubby : SkullStandard);
            if (skull.FillContains(hp)) return SkinV2Zone.Head;
            // Ear region upper-left/right of skull
            if (hp.Y >= -74 && hp.Y <= -14 && Math.Abs(hp.X) >= 10 && Math.Abs(hp.X) <= 50)
                return SkinV2Zone.Head;
        }

        // 2. Body silhouette
        Matrix mb = GetZoneMatrix(skin, SkinV2Zone.Body);
        if (mb.HasInverse)
        {
            mb.Invert();
            Point bp = mb.Transform(canvasPt);
            bool maine = d.BodyShape == SkinV2BodyShape.MaineCoon;
            bool fluffy = d.BodyShape == SkinV2BodyShape.FluffyLong;
            if (maine || fluffy)
            {
                Geometry clip = maine ? TabbyArt.Body : FluffyBody;
                if (clip.FillContains(new Point(bp.X, bp.Y + 62.0))) return SkinV2Zone.Body;
            }
            else
            {
                if (CatArt.Body.FillContains(new Point(bp.X + 214.0, bp.Y + 175.0))) return SkinV2Zone.Body;
            }
        }

        // 3. Tail silhouette (with slight tolerance for thin tails)
        Matrix mt = GetZoneMatrix(skin, SkinV2Zone.Tail);
        if (mt.HasInverse)
        {
            mt.Invert();
            Point tp = mt.Transform(canvasPt);
            if (d.TailShape == SkinV2TailShape.BobtailPom)
            {
                if (BobtailPomShape.FillContains(tp) || BobtailPomShape.StrokeContains(TailHitPen, tp))
                    return SkinV2Zone.Tail;
            }
            else if (d.TailShape == SkinV2TailShape.Plume)
            {
                if (TabbyArt.Tail.FillContains(tp) || TabbyArt.Tail.StrokeContains(TailHitPen, tp))
                    return SkinV2Zone.Tail;
            }
            else
            {
                Point rawT = new Point(tp.X + 251.0, tp.Y + 206.0);
                if (IdleTailHitGeo.FillContains(rawT) || IdleTailHitGeo.StrokeContains(TailHitPen, rawT))
                    return SkinV2Zone.Tail;
            }
        }

        return fallback;
    }

    // --- P3: 25 Frozen Patch Geometries (centered at 0,0; organic fur-flow contours) ---
    private static readonly Geometry PatchSpotGeo = G("M -14,-4 C -16,-13 -5,-18 6,-15 C 16,-12 18,-1 13,8 C 8,16 -6,17 -13,10 C -17,6 -13,1 -14,-4 Z");
    private static readonly Geometry PatchTabbyMGeo = G("M -18,8 C -17,0 -15,-7 -12,-12 L -6,-12 Q -3,-5 0,-2 Q 3,-5 6,-12 L 12,-12 Q 16,-4 16,8 Q 11,4 8,-4 Q 3,1 0,6 Q -4,1 -9,-4 Q -13,4 -18,8 Z");
    private static readonly Geometry PatchSaddleGeo = G("M -28,-10 C -14,-18 14,-18 28,-10 C 34,2 24,14 0,16 C -24,14 -34,2 -28,-10 Z");
    private static readonly Geometry PatchTuxedoVGeo = G("M -22,-14 Q 0,-6 22,-14 L 14,6 L 0,20 L -14,6 Z");
    private static readonly Geometry PatchTailRingGeo = G("M -8,-18 Q 2,-20 8,-16 C 12,-4 10,8 6,18 Q -2,20 -8,16 C -11,5 -11,-6 -8,-18 Z");
    private static readonly Geometry PatchBlushGeo = G("M -13,0 C -13,-6 -7,-9 0,-9 C 7,-9 13,-6 13,0 C 13,6 7,9 0,9 C -7,9 -13,6 -13,0 Z");
    private static readonly Geometry PatchHeartGeo = G("M 0,-6 C -5,-15 -17,-13 -17,-3 C -17,6 -6,12 0,17 C 6,12 17,6 17,-3 C 17,-13 5,-15 0,-6 Z");
    private static readonly Geometry PatchStarGeo = G("M 0,-16 L 4.6,-5.4 L 16,-4.4 L 7.4,3.2 L 9.8,14.4 L 0,8.6 L -9.8,14.4 L -7.4,3.2 L -16,-4.4 L -4.6,-5.4 Z");

    // Realistic Facial Coat Markings (+9)
    // 1. 简州/狸花川字纹：自然毛尖收尾、沿额骨弧度舒展的三道竖纹
    private static readonly Geometry PatchChuanMarkGeo = G(
        "M -9.2,-15 C -11.4,-8 -13.2,2 -15.4,13.5 C -14.2,14.2 -12.6,12.5 -10.8,8.5 C -9.2,4.5 -8,-2.5 -7.4,-11.5 C -7.2,-14 -8.2,-15.8 -9.2,-15 Z " +
        "M -1.8,-16.5 C -2.5,-7 -2.1,5 -0.8,15 C -0.2,16.5 0.5,16.5 1.0,15 C 2.1,5 2.5,-7 1.8,-16.5 C 0.9,-17.8 -0.9,-17.8 -1.8,-16.5 Z " +
        "M 9.2,-15 C 8.2,-15.8 7.2,-14 7.4,-11.5 C 8,-2.5 9.2,4.5 10.8,8.5 C 12.6,12.5 14.2,14.2 15.4,13.5 C 13.2,2 11.4,-8 9.2,-15 Z");
    // 2. 通天鼻白线：眉心自然毛尖起笔，顺鼻梁柔和舒展至鼻头上方
    private static readonly Geometry PatchNoseBlazeGeo = G(
        "M 0,-22 C 2.2,-15 4.4,-6 6.2,4 C 7.6,11 9.4,16 7.5,20 C 5.2,22.2 -5.2,22.2 -7.5,20 C -9.4,16 -7.6,11 -6.2,4 C -4.4,-6 -2.2,-15 0,-22 Z");
    // 3. 柔边倒V开脸：布偶/蓝白自然弧形毛边开脸（非硬直三角形）
    private static readonly Geometry PatchSoftBlazeVGeo = G(
        "M 0,-19 C 3,-12 9,-5 16,2 C 22,7 28,12 29,17 C 24,19 16,18 9,19 C 3,19.5 -3,19.5 -9,19 C -16,18 -24,19 -29,17 C -28,12 -22,7 -16,2 C -9,-5 -3,-12 0,-19 Z");
    // 4. 双侧额头花帽：奶牛/三花/简州猫头顶双瓣自然盖毛，中间留柔和毛缝与绒边
    private static readonly Geometry PatchForeheadCapGeo = G(
        "M 0,-16 C -15,-18 -32,-12 -36,3 C -37,9 -33,14 -27,13 C -22,12 -18,8 -13,5 C -9,2 -5,-1 -2,-5 Q 0,-7.5 2,-5 C 5,-1 9,2 13,5 C 18,8 22,12 27,13 C 33,14 37,9 36,3 C 32,-12 15,-18 0,-16 Z");
    // 5. 偏分额斑：头顶一侧斜向覆盖额角的自然毛色块（带柔和毛流波折）
    private static readonly Geometry PatchSideCapGeo = G(
        "M -32,10 C -35,-4 -24,-17 -4,-17 C 11,-17 25,-10 33,0 C 31,5 25,5 19,3 C 11,0 3,-1 -6,2 C -12,4 -17,8 -22,12 C -27,15 -31,14 -32,10 Z");
    // 6. 虎斑颊纹：两道主颊纹 + 一道细辅纹，顺颧骨外展收尖
    private static readonly Geometry PatchCheekTabbyGeo = G(
        "M -19,-7 C -9,-10.5 4,-10 18,-6.5 C 12,-4.5 2,-4.8 -12,-3.8 C -16,-3.6 -20,-5.2 -19,-7 Z " +
        "M -21,1.5 C -9,-1.5 6,-1 20,2.5 C 14,4.5 3,4 -13,4.8 C -17.5,5 -22,3.5 -21,1.5 Z " +
        "M -15,9.5 C -5,7.5 5,8 15,10.5 C 10,12 1,11.5 -10,12 C -13.5,12.2 -16.5,10.8 -15,9.5 Z");
    // 7. 猫眼线纹：狸花/阿比西尼亚外眼角标志性细长延伸眼线（一粗一细双尾）
    private static readonly Geometry PatchEyeLinerGeo = G(
        "M -16,-6 C -8,-7.5 2,-4.5 14,1.5 C 16.5,2.8 18,4.2 15.5,4.6 C 8,3.2 -2,0.2 -12,-1.5 C -16,-2.2 -18.5,-5.2 -16,-6 Z " +
        "M -8,1.5 C -1,2 6,4.5 13,8.5 C 11,9.5 6,8.2 -1,6 C -6,4.4 -10,2.2 -8,1.5 Z");
    // 8. 眼周花斑：三花/奶牛包覆眼周的不规则自然有机色块
    private static readonly Geometry PatchEyePatchGeo = G(
        "M -21,-4 C -22,-14 -12,-20 1,-18 C 8,-17 14,-14 19,-8 C 23,-2 22,7 16,13 C 10,18 1,18 -6,15 C -12,13 -16,14 -20,9 C -23,5 -21,1 -21,-4 Z");
    // 9. 嘴角/下巴小斑：真猫下巴或鼻侧常见的自然扁弧毛斑（与圆斑明显区分）
    private static readonly Geometry PatchChinSpotGeo = G(
        "M -15,-3 C -12,-9 -4,-10 5,-8 C 12,-6 17,-2 15,4 C 13,9 5,11 -4,9 C -11,8 -17,3 -15,-3 Z");

    // Realistic Body & Tail Coat Markings (+8)
    // 10. 鱼骨肋纹：狸花/橘猫侧腹三道自然弧形收尖肋条纹
    private static readonly Geometry PatchMackerelRibsGeo = G(
        "M -22,-11 C -10,-16.5 8,-15 22,-8 C 17,-5 6,-7.5 -10,-7.5 C -17,-7.5 -24,-8.5 -22,-11 Z " +
        "M -24,0.5 C -10,-4.5 10,-3 24,4 C 18,7 7,4.5 -11,4.2 C -18.5,4 -26,3 -24,0.5 Z " +
        "M -19,12 C -7,8 7,9 19,14.5 C 14,17 4,15 -9,14.8 C -15,14.8 -21,14 -19,12 Z");
    // 11. 胸前项链纹：狸花/美短胸口标志性的双层断开式弧形项链条纹
    private static readonly Geometry PatchChestNecklaceGeo = G(
        "M -26,-9 C -16,-1 -4,2 0,2 C 4,2 16,-1 26,-9 C 27,-7 25,-4 21,-1 C 13,5 5,7 0,7 C -5,7 -13,5 -21,-1 C -25,-4 -27,-7 -26,-9 Z " +
        "M -19,4 C -11,10 -4,12 0,12 C 4,12 11,10 19,4 C 20,6 18,8.5 14,11 C 8,14.5 3,16 0,16 C -3,16 -8,14.5 -14,11 C -18,8.5 -20,6 -19,4 Z");
    // 12. 背脊鳗鱼线：从后颈延伸到脊背的宽窄自然变化深色背线
    private static readonly Geometry PatchSpineStripeGeo = G(
        "M 0,-25 C 3.5,-17 5.8,-6 5.2,6 C 4.6,15 2.8,21 0,25.5 C -2.8,21 -4.6,15 -5.2,6 C -5.8,-6 -3.5,-17 0,-25 Z");
    // 13. 美短牛眼斑：经典虎斑侧腹真实同心弧形牛眼斑（外弧+中心实心毛斑）
    private static readonly Geometry PatchBullseyeMarkGeo = G(
        "M -21,-8 C -15,-19 4,-22 17,-14 C 22,-10 21,-5 17,-5 C 11,-11 -2,-14 -11,-9 C -16,-6 -18,1 -16,7 C -14,10 -19,11 -21,7 C -24,2 -24,-3 -21,-8 Z " +
        "M 22,-1 C 25,8 17,18 3,20 C -7,21 -16,17 -19,11 C -16,9 -12,11 -8,13 C 1,15 11,12 15,5 C 17,1 18,-3 22,-1 Z " +
        "M -7,0 C -8,-6 -1,-9 5,-7 C 10,-5 11,2 7,6 C 2,9 -6,6 -7,0 Z");
    // 14. 豹猫玫瑰斑：孟加拉豹猫粗细错落的开放式双弧环斑
    private static readonly Geometry PatchLeopardRosetteGeo = G(
        "M -15,-10 C -8,-18 7,-19 15,-11 C 18,-7 16,-2 12,-3 C 9,-5 7,-9 2,-10 C -4,-11 -9,-8 -12,-4 C -15,-2 -17,-6 -15,-10 Z " +
        "M 16,3 C 17,12 8,19 -4,18 C -14,17 -20,8 -17,-1 C -15,-4 -11,-3 -11,1 C -10,7 -4,12 3,11 C 9,10 11,6 12,2 C 13,0 16,0 16,3 Z " +
        "M -4,-1 C -4,-4 1,-5 4,-3 C 6,-1 4,4 0,3 C -3,3 -4,1 -4,-1 Z");
    // 15. 三花/奶牛大花斑：自然多瓣有机大斑块（边缘带柔和毛流转折）
    private static readonly Geometry PatchCalicoPatchGeo = G(
        "M -25,-5 C -27,-15 -15,-22 -4,-17 C 2,-14 8,-20 17,-17 C 26,-13 28,-2 22,7 C 19,12 20,19 11,21 C 2,22 -2,16 -10,18 C -20,20 -28,12 -24,3 C -23,0 -24,-2 -25,-5 Z");
    // 16. 碎斑点簇：玳瑁/三花/点状虎斑的大小错落自然散点毛簇（非对称排布）
    private static readonly Geometry PatchTortieSpecklesGeo = G(
        "M -19,-6 C -20,-13 -11,-17 -4,-13 C 0,-10 -2,-2 -9,-1 C -15,0 -19,-2 -19,-6 Z " +
        "M 7,-13 C 9,-17 17,-16 19,-11 C 21,-7 16,-2 11,-4 C 7,-5 5,-9 7,-13 Z " +
        "M -10,8 C -11,4 -5,3 -2,6 C 1,9 -2,14 -6,13 C -10,13 -10,10 -10,8 Z " +
        "M 5,5 C 6,0 15,-1 19,4 C 22,8 17,15 11,14 C 5,13 4,9 5,5 Z");
    // 17. 胸口毛簇：黑猫/蓝猫/纯色猫胸口那一撮真实毛绒小白毛（下方 3 撮自然毛尖）
    private static readonly Geometry PatchChestTuftGeo = G(
        "M 0,-16 C 9,-16 16,-9 16,0 C 16,6 13,11 9,14 C 8,11 7,9 6,8 C 5,12 3,17 0,19 C -3,17 -5,12 -6,8 C -7,9 -8,11 -9,14 C -13,11 -16,6 -16,0 C -16,-9 -9,-16 0,-16 Z");

    public static Geometry GetPatchGeometry(SkinV2PatchKind kind)
    {
        switch (kind)
        {
            case SkinV2PatchKind.TabbyM: return PatchTabbyMGeo;
            case SkinV2PatchKind.Saddle: return PatchSaddleGeo;
            case SkinV2PatchKind.TuxedoV: return PatchTuxedoVGeo;
            case SkinV2PatchKind.TailRing: return PatchTailRingGeo;
            case SkinV2PatchKind.Blush: return PatchBlushGeo;
            case SkinV2PatchKind.Heart: return PatchHeartGeo;
            case SkinV2PatchKind.Star: return PatchStarGeo;
            case SkinV2PatchKind.ChuanMark: return PatchChuanMarkGeo;
            case SkinV2PatchKind.NoseBlaze: return PatchNoseBlazeGeo;
            case SkinV2PatchKind.SoftBlazeV: return PatchSoftBlazeVGeo;
            case SkinV2PatchKind.ForeheadCap: return PatchForeheadCapGeo;
            case SkinV2PatchKind.SideCap: return PatchSideCapGeo;
            case SkinV2PatchKind.CheekTabby: return PatchCheekTabbyGeo;
            case SkinV2PatchKind.EyeLiner: return PatchEyeLinerGeo;
            case SkinV2PatchKind.EyePatch: return PatchEyePatchGeo;
            case SkinV2PatchKind.ChinSpot: return PatchChinSpotGeo;
            case SkinV2PatchKind.MackerelRibs: return PatchMackerelRibsGeo;
            case SkinV2PatchKind.ChestNecklace: return PatchChestNecklaceGeo;
            case SkinV2PatchKind.SpineStripe: return PatchSpineStripeGeo;
            case SkinV2PatchKind.BullseyeMark: return PatchBullseyeMarkGeo;
            case SkinV2PatchKind.LeopardRosette: return PatchLeopardRosetteGeo;
            case SkinV2PatchKind.CalicoPatch: return PatchCalicoPatchGeo;
            case SkinV2PatchKind.TortieSpeckles: return PatchTortieSpecklesGeo;
            case SkinV2PatchKind.ChestTuft: return PatchChestTuftGeo;
            default: return PatchSpotGeo;
        }
    }

    // Quadratic Bezier midpoint smoothing for silky P4 freehand strokes
    public static Geometry BuildSmoothStrokeGeometry(IList<Point> pts)
    {
        if (pts == null || pts.Count == 0) return null;
        if (pts.Count == 1)
        {
            EllipseGeometry dot = new EllipseGeometry(pts[0], 0.5, 0.5);
            dot.Freeze();
            return dot;
        }
        StreamGeometry sg = new StreamGeometry();
        using (StreamGeometryContext ctx = sg.Open())
        {
            ctx.BeginFigure(pts[0], false, false);
            if (pts.Count == 2)
            {
                ctx.LineTo(pts[1], true, true);
            }
            else
            {
                for (int i = 1; i < pts.Count - 1; ++i)
                {
                    Point mid = new Point((pts[i].X + pts[i + 1].X) * 0.5, (pts[i].Y + pts[i + 1].Y) * 0.5);
                    ctx.QuadraticBezierTo(pts[i], mid, true, true);
                }
                ctx.LineTo(pts[pts.Count - 1], true, true);
            }
        }
        sg.Freeze();
        return sg;
    }

    // Precompiles all P3 Patches + P4 Strokes for a single Zone into one frozen DrawingGroup (0 per-frame allocations!).
    public static DrawingGroup BuildZoneOverlay(CatSkinV2Data data, SkinV2Zone zone)
    {
        if (data == null) return null;
        bool hasAny = false;
        if (data.Patches != null)
            for (int i = 0; i < data.Patches.Count; ++i)
                if (data.Patches[i] != null && data.Patches[i].Zone == zone) { hasAny = true; break; }
        if (!hasAny && data.Strokes != null)
            for (int i = 0; i < data.Strokes.Count; ++i)
                if (data.Strokes[i] != null && data.Strokes[i].Zone == zone && data.Strokes[i].Points != null && data.Strokes[i].Points.Count > 0) { hasAny = true; break; }
        if (!hasAny) return null;

        DrawingGroup dg = new DrawingGroup();
        using (DrawingContext dc = dg.Open())
        {
            if (data.Patches != null)
            {
                int pLim = Math.Min(data.Patches.Count, CatSkinV2Data.MaxPatches);
                for (int i = 0; i < pLim; ++i)
                {
                    SkinV2Patch p = data.Patches[i];
                    if (p == null || p.Zone != zone) continue;
                    Color c = CatSkinData.ParseHex(p.Color, Color.FromRgb(76, 81, 90));
                    byte a = (byte)Math.Max(15, Math.Min(255, (int)Math.Round(p.Opacity * 255.0)));
                    SolidColorBrush br = new SolidColorBrush(Color.FromArgb(a, c.R, c.G, c.B));
                    br.Freeze();
                    dc.PushTransform(new TranslateTransform(p.X, p.Y));
                    dc.PushTransform(new RotateTransform(p.Rotation));
                    dc.PushTransform(new ScaleTransform(p.FlipX ? -p.Scale : p.Scale, p.Scale));
                    dc.DrawGeometry(br, null, GetPatchGeometry(p.Kind));
                    dc.Pop(); dc.Pop(); dc.Pop();
                }
            }
            if (data.Strokes != null)
            {
                int sLim = Math.Min(data.Strokes.Count, CatSkinV2Data.MaxStrokes);
                for (int i = 0; i < sLim; ++i)
                {
                    SkinV2Stroke st = data.Strokes[i];
                    if (st == null || st.Zone != zone || st.Points == null || st.Points.Count == 0) continue;
                    Color c = CatSkinData.ParseHex(st.Color, Color.FromRgb(76, 81, 90));
                    byte a = (byte)Math.Max(15, Math.Min(255, (int)Math.Round(st.Opacity * 255.0)));
                    SolidColorBrush br = new SolidColorBrush(Color.FromArgb(a, c.R, c.G, c.B));
                    br.Freeze();
                    if (st.Points.Count == 1)
                    {
                        dc.DrawEllipse(br, null, st.Points[0], st.Width * 0.5, st.Width * 0.5);
                    }
                    else
                    {
                        Geometry geo = BuildSmoothStrokeGeometry(st.Points);
                        Pen pen = new Pen(br, st.Width)
                        {
                            StartLineCap = PenLineCap.Round,
                            EndLineCap = PenLineCap.Round,
                            LineJoin = PenLineJoin.Round
                        };
                        pen.Freeze();
                        dc.DrawGeometry(null, pen, geo);
                    }
                }
            }
        }
        dg.Freeze();
        return dg;
    }
}
