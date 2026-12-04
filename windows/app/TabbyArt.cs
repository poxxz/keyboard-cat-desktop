using System;
using System.Windows;
using System.Windows.Media;

// Silver Classic Tabby Maine Coon. All static markings are assembled and frozen once.
internal static class TabbyArt
{
    internal const double BodyWidth = 1.08;
    internal const double BodyHeight = 1.03;
    internal const double BodyTop = 237 - 119 * BodyHeight;

    // Symmetrical Maine Coon head: tall lynx-tipped ears, lush rounded cheek ruffs, broad lion jawline.
    internal static readonly Geometry Head = Shape(
        "M -43,-22 " +
        "C -47,-38 -47,-56 -42,-67 C -41,-71 -39,-73 -38,-73 C -36,-72 -35,-69 -34,-65 " +
        "C -28,-61 -21,-50 -16,-45 C -5,-48 5,-48 16,-45 " +
        "C 21,-50 28,-61 34,-65 C 35,-69 36,-72 38,-73 C 39,-73 41,-71 42,-67 " +
        "C 47,-56 47,-38 43,-22 " +
        "C 49,-14 53,-4 52,5 C 58,9 59,17 53,22 C 54,28 48,33 39,33 " +
        "C 31,38 19,41 8,41 C 3,42 -3,42 -8,41 C -19,41 -31,38 -39,33 " +
        "C -48,33 -54,28 -53,22 C -59,17 -58,9 -52,5 C -53,-4 -49,-14 -43,-22 Z");

    // Sturdy, broad Maine Coon torso.
    internal static readonly Geometry Body = Shape(
        "M -31,-5 C -41,10 -51,29 -56,50 C -60,69 -61,91 -57,108 " +
        "C -55,116 -49,121 -42,122 C -35,123 -30,120 -26,118 " +
        "C -9,122 9,122 26,118 C 30,120 35,123 42,122 " +
        "C 49,121 55,116 57,108 C 61,91 60,69 56,50 C 51,29 41,10 31,-5 " +
        "C 25,-16 14,-19 0,-19 C -14,-19 -25,-16 -31,-5 Z");

    // Luxurious bottlebrush plume tail in local coordinates rooted at (0,0), sweeping up-right.
    internal static readonly Geometry Tail = Shape(
        "M 0,-6 C 16,-7 28,-12 38,-26 C 46,-39 50,-62 63,-80 " +
        "C 74,-95 92,-100 104,-92 C 116,-84 118,-66 109,-52 " +
        "C 113,-42 106,-28 94,-24 C 93,-13 82,-3 69,0 " +
        "C 62,10 46,17 28,18 C 14,19 3,15 -4,9 Z");

    private static readonly Geometry EarLeft = Shape(
        "M -40,-34 C -43,-46 -42,-58 -38,-62 C -33,-64 -26,-53 -21,-44 C -29,-42 -35,-38 -40,-34 Z");
    private static readonly Geometry EarRight = Shape(
        "M 40,-34 C 43,-46 42,-58 38,-62 C 33,-64 26,-53 21,-44 C 29,-42 35,-38 40,-34 Z");

    private static readonly Geometry ClosedEye = Shape("M -11,0 Q 0,5.2 11,-0.5");
    private static readonly Geometry EyeTopShadeGeo = Shape("M -14,-13 L 14,-13 L 14,-7.5 Q 0,-9.8 -14,-7.5 Z");
    private static readonly Brush StretchStripeInk = Ink("#C64A4F5A");
    private static readonly Brush StretchCreamInk = Ink("#DCF2F4F7");
    private static readonly Pen StretchStripeWide = Stroke("#C64A4F5A", 10.0);
    private static readonly Pen StretchStripeThin = Stroke("#C64A4F5A", 8.4);
    private static readonly Geometry Whiskers = Shape(
        "M 24.8,9.0 Q 40.9,7.7 57.0,4.7 M 24.4,13.9 Q 39.7,13.2 55.0,15.0 M 24.0,18.8 Q 38.1,18.8 52.2,25.3");

    // Signature Maine Coon layered lion's mane ruff.
    internal static readonly Geometry Ruff = Shape(
        "M -45,4 C -28,-5 28,-5 45,4 C 53,13 51,27 42,35 " +
        "C 40,43 31,48 23,47 C 17,56 7,60 0,56 C -7,60 -17,56 -23,47 " +
        "C -31,48 -40,43 -42,35 C -51,27 -53,13 -45,4 Z");
    private static readonly Geometry RuffInner = Shape(
        "M -32,8 C -18,2 18,2 32,8 C 36,15 33,24 26,29 " +
        "C 22,36 13,39 7,37 C 3,42 -3,42 -7,37 C -13,39 -22,36 -26,29 " +
        "C -33,24 -36,15 -32,8 Z");

    // Silver Classic Tabby Maine Coon palette (emerald-green eyes, crisp silver-white mane & paws).
    private static readonly Brush RuffFur = Shade("#F7F9FB", "#DDE3E8");
    private static readonly Brush RuffInnerFur = Shade("#FFFFFF", "#EDF1F5");
    private static readonly Brush RuffShadow = Ink("#3038424D");
    private static readonly Brush InnerEarFur = Shade("#E8B8B2", "#D19790");
    private static readonly Pen WhiskerPen = Stroke("#FFFFFF", 1.0);
    private static readonly Pen EyeEdge = Stroke("#334A38", 1.0);
    private static readonly Pen Lid = Stroke("#3A483E", 2.2);
    private static readonly Brush Iris = ShadeVertical("#8CE082", "#3F9E56");
    private static readonly Brush Pupil = Ink("#26201C");
    private static readonly Brush Glint = Ink("#FFFFFF");
    private static readonly Brush GlintSoft = Ink("#D9FFFFFF");
    private static readonly Brush EyeTopShade = Ink("#2226201C");
    private static readonly Brush LidFur = Ink("#B8BFC6");
    private static readonly Brush PawFur = Ink("#FFFFFF");
    private static readonly Pen Toe = Stroke("#C2C8CE", 0.9);
    private static readonly Brush UpperStripe = Ink("#636B75");
    private static readonly Brush MiddleStripe = Ink("#58606A");
    private static readonly Brush LowerStripe = Ink("#6B737D");
    private static readonly Brush WristStripe = Ink("#7B838D");
    private static readonly Brush StretchBodyFur = Shade("#C8CDD2", "#979FA8");
    private static readonly Brush StretchTailFur = Shade("#ADB4BC", "#747C86");

    private static readonly DrawingGroup HeadCoat = Coat(Head, "#CFD4D8", "#9FA6AD", FaceMarkings);
    private static readonly DrawingGroup BodyCoat = Coat(Body, "#C8CDD2", "#979FA8", ChestMarkings);
    private static readonly DrawingGroup TailCoat = Coat(Tail, "#ADB4BC", "#747C86", TailMarkings);
    private static readonly DrawingGroup Muzzle = MakeMuzzle();

    private static Geometry Shape(string path)
    {
        Geometry geometry = Geometry.Parse(path);
        geometry.Freeze();
        return geometry;
    }

    private static Color ParseColor(string hex) { return (Color)ColorConverter.ConvertFromString(hex); }

    private static Brush Ink(string hex)
    {
        var brush = new SolidColorBrush(ParseColor(hex));
        brush.Freeze();
        return brush;
    }

    private static Brush Shade(string from, string to)
    {
        var brush = new LinearGradientBrush(ParseColor(from), ParseColor(to), new Point(0.25, 0.05), new Point(0.85, 1.0));
        brush.Freeze();
        return brush;
    }

    private static Brush ShadeVertical(string from, string to)
    {
        var brush = new LinearGradientBrush(ParseColor(from), ParseColor(to), new Point(0.5, 0.0), new Point(0.5, 1.0));
        brush.Freeze();
        return brush;
    }

    private static Pen Stroke(string color, double width)
    {
        var pen = new Pen(Ink(color), width)
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round,
            LineJoin = PenLineJoin.Round
        };
        pen.Freeze();
        return pen;
    }

    private static void Wash(DrawingContext dc, string light, string dark, string path)
    {
        dc.DrawGeometry(Shade(light, dark), null, Shape(path));
    }

    private static void WashV(DrawingContext dc, string light, string dark, string path)
    {
        dc.DrawGeometry(ShadeVertical(light, dark), null, Shape(path));
    }

    private static void Fill(DrawingContext dc, string hex, string path) { dc.DrawGeometry(Ink(hex), null, Shape(path)); }
    private static void Line(DrawingContext dc, string hex, double width, string path) { dc.DrawGeometry(null, Stroke(hex, width), Shape(path)); }

    private static DrawingGroup Coat(Geometry outline, string light, string dark, Action<DrawingContext> markings)
    {
        var coat = new DrawingGroup();
        using (DrawingContext dc = coat.Open())
        {
            dc.DrawGeometry(Shade(light, dark), null, outline);
            dc.PushClip(outline);
            markings(dc);
            dc.Pop();
        }
        coat.Freeze();
        return coat;
    }

    private static DrawingGroup MakeMuzzle()
    {
        var drawing = new DrawingGroup();
        using (DrawingContext dc = drawing.Open())
        {
            Line(dc, "#626970", 1.3, "M 0,10.8 L 0,14.5 C -2.0,18.2 -6.8,18.4 -9.2,15.2 M 0,14.5 C 2.0,18.2 6.8,18.4 9.2,15.2");
            dc.DrawGeometry(
                Shade("#E08E8A", "#C4726E"),
                Stroke("#8C5250", 0.6),
                Shape("M -5.8,6.2 Q -4.0,3.8 0,4.8 Q 4.0,3.8 5.8,6.2 Q 5.8,8.2 2.0,10.8 Q 0,11.8 -2.0,10.8 Q -5.8,8.2 -5.8,6.2 Z"));
        }
        drawing.Freeze();
        return drawing;
    }

    private static void Bloom(DrawingContext dc, string center, string mid, string edge,
                              Point origin, double rx, double ry, string path)
    {
        var b = new RadialGradientBrush
        {
            Center = origin,
            GradientOrigin = origin,
            RadiusX = rx,
            RadiusY = ry
        };
        b.GradientStops.Add(new GradientStop(ParseColor(center), 0));
        b.GradientStops.Add(new GradientStop(ParseColor(mid), 0.7));
        b.GradientStops.Add(new GradientStop(ParseColor(edge), 1));
        b.Freeze();
        dc.DrawGeometry(b, null, Shape(path));
    }

    private static void FaceMarkings(DrawingContext d)
    {
        // Soft cool silver crown shading.
        Bloom(d, "#664E565E", "#28687078", "#00687078", new Point(0.5, 0.35), 0.65, 0.75,
            "M -40,-50 Q 0,-60 40,-50 Q 44,-30 28,-16 Q 0,-12 -28,-16 Q -44,-30 -40,-50 Z");

        // Curved dark lynx-tip caps on both ears.
        Fill(d, "#555D66", "M -47,-76 L -32,-76 L -32,-61 Q -39,-66 -47,-58 Z");
        Fill(d, "#555D66", "M 32,-76 L 47,-76 L 47,-58 Q 39,-66 32,-61 Z");

        // Symmetrical classic tabby "M" on forehead + soft brow arcs.
        Fill(d, "#555D66",
            "M -13,-46 C -11,-37 -9,-30 -6.5,-26 C -4.5,-30 -3.5,-37 -2.5,-46 L 2.5,-46 " +
            "C 3.5,-37 4.5,-30 6.5,-26 C 9,-30 11,-37 13,-46 L 19,-45 " +
            "C 16,-35 13,-25 8.5,-21.5 C 5.5,-20.5 2.5,-24 0,-31 " +
            "C -2.5,-24 -5.5,-20.5 -8.5,-21.5 C -13,-25 -16,-35 -19,-45 Z");
        Fill(d, "#6B737D",
            "M -32,-31 Q -23,-35 -15,-30 Q -23,-30 -30,-27 Z " +
            "M 32,-31 Q 23,-35 15,-30 Q 23,-30 30,-27 Z");

        // Clean tapered cheek stripes on both sides.
        Fill(d, "#6B737D",
            "M -56,-2 Q -43,-7 -32,-4 Q -42,-1 -53,5 Z " +
            "M -55,11 Q -43,8 -32,9 Q -42,13 -52,18 Z " +
            "M 56,-2 Q 43,-7 32,-4 Q 42,-1 53,5 Z " +
            "M 55,11 Q 43,8 32,9 Q 42,13 52,18 Z");

        // Broad square-ish Maine Coon lion muzzle pad.
        WashV(d, "#FFFFFF", "#EAEEF2",
            "M -24,11 C -23,4 -16,0 -8,2 C -4,3 -2,5 0,5.5 C 2,5 4,3 8,2 " +
            "C 16,0 23,4 24,11 C 26,18 24,25 18,29 C 13,33 6,35 0,35 " +
            "C -6,35 -13,33 -18,29 C -24,25 -26,18 -24,11 Z");
    }

    private static void ChestMarkings(DrawingContext d)
    {
        // Symmetrical classic silver tabby flank stripes.
        Fill(d, "#6B737D",
            "M -62,38 Q -44,42 -30,50 Q -44,48 -62,47 Z " +
            "M -62,58 Q -44,60 -32,68 Q -45,66 -62,66 Z " +
            "M -62,78 Q -46,80 -34,88 Q -47,86 -62,86 Z " +
            "M 62,38 Q 44,42 30,50 Q 44,48 62,47 Z " +
            "M 62,58 Q 44,60 32,68 Q 45,66 62,66 Z " +
            "M 62,78 Q 46,80 34,88 Q 47,86 62,86 Z");

        // Clean plush silver-white belly flowing down from the ruff.
        WashV(d, "#F8FAFC", "#E3E8ED",
            "M -30,30 C -26,64 -22,102 -26,123 L 26,123 C 22,102 26,64 30,30 Z");
    }

    private static void TailMarkings(DrawingContext d)
    {
        // Broad silver-charcoal tabby rings + soft underside plume highlight (local to tail root).
        Fill(d, "#58606A", "M 16,-16 Q 28,-4 24,22 L 37,20 Q 40,-5 30,-20 Z");
        Fill(d, "#4B525C", "M 38,-37 Q 54,-27 57,10 L 71,4 Q 67,-30 52,-48 Z");
        Fill(d, "#4B525C", "M 56,-70 Q 80,-62 100,-32 L 114,-44 Q 96,-78 67,-84 Z");
        Fill(d, "#3B414A", "M 74,-104 Q 103,-100 120,-66 L 126,-94 Q 102,-108 74,-104 Z");
        Fill(d, "#77FFFFFF", "M 10,10 Q 46,13 76,-10 Q 100,-28 108,-54 Q 90,-38 64,-14 Q 40,4 10,10 Z");
    }

    private static void DrawEye(DrawingContext dc, int side, double gazeX, double gazeY, double blink, double crouch = 0, double happyPet = 0)
    {
        double ex = side * 19.2;
        double ey = -11.5;
        dc.PushTransform(new TranslateTransform(ex, ey));
        dc.PushTransform(new RotateTransform(side * 4.5));
        if (happyPet > 0.32 && blink < 0.85)
        {
            CatArt.DrawHappyEye(dc, 0, 0, 12.2, Lid);
        }
        else if (blink > 0.92)
        {
            dc.DrawGeometry(null, Lid, ClosedEye);
        }
        else
        {
            double rx = 12.6;
            double ry = 11.4 * (1.0 - blink);
            EllipseGeometry irisGeom = new EllipseGeometry(new Point(0, 0), rx, Math.Max(1.0, ry));
            irisGeom.Freeze();
            dc.DrawGeometry(Iris, EyeEdge, irisGeom);
            dc.PushClip(irisGeom);
            double boost = 1.0 + 0.16 * crouch;
            double px = gazeX * 6.5;
            double py = gazeY * 5.0;
            dc.DrawEllipse(Pupil, null, new Point(px, py), (4.6 + Math.Abs(gazeY) * 0.6) * boost, 7.8 * boost);
            dc.DrawEllipse(Glint, null, new Point(px - 1.8, py - 2.8), 2.0, 2.1);
            dc.DrawEllipse(GlintSoft, null, new Point(px + 2.2, py + 2.5), 0.95, 0.95);
            // Subtle regal upper eyelid shadow inside the iris.
            dc.DrawGeometry(EyeTopShade, null, EyeTopShadeGeo);
            dc.Pop();
        }
        dc.Pop();
        dc.Pop();
    }

    private static void DrawHead(DrawingContext dc, double gazeX, double gazeY, double blink,
                                 double anger = 0, double angerBreath = 0.5, double crouch = 0, double happyPet = 0)
    {
        double gx = CatArt.Limit(gazeX, -1, 1);
        double gy = CatArt.Limit(gazeY, -1, 1);

        dc.DrawDrawing(HeadCoat);

        // Tall inner ears.
        dc.DrawGeometry(InnerEarFur, null, EarLeft);
        dc.DrawGeometry(InnerEarFur, null, EarRight);

        DrawEye(dc, -1, gx, gy, blink, crouch, happyPet);
        DrawEye(dc, 1, gx, gy, blink, crouch, happyPet);

        if (anger > 0.01 && blink <= 0.92 && happyPet <= 0.32)
        {
            CatArt.DrawAngryEyelid(dc, -19.2, -11.5, 12.6, 11.4, -1, LidFur, Lid, anger, angerBreath);
            CatArt.DrawAngryEyelid(dc, 19.2, -11.5, 12.6, 11.4, 1, LidFur, Lid, anger, angerBreath);
        }

        dc.PushTransform(new TranslateTransform(gx * 2.2, gy * 0.8));
        dc.DrawDrawing(Muzzle);
        dc.Pop();

        dc.PushTransform(new ScaleTransform(-1, 1));
        dc.DrawGeometry(null, WhiskerPen, Whiskers);
        dc.Pop();
        dc.DrawGeometry(null, WhiskerPen, Whiskers);
    }

    public static void DrawPortrait(DrawingContext dc)
    {
        DrawHead(dc, 0, 0, 0);
    }

    // Rings are placed on the changing foreleg curve, keeping their widths and positions
    // relative to the wrist even when a paw crosses the keyboard or curls towards the chest.
    private struct Foreleg
    {
        private readonly Point shoulder, near, far, paw;
        private readonly int side;

        public Foreleg(Point shoulder, Point paw, int side, double pawRaised)
        {
            this.shoulder = shoulder;
            this.paw = paw;
            this.side = side;
            double bend = pawRaised >= 0 ? pawRaised : Math.Max(0, Math.Min(1, (228 - paw.Y) / 44));
            double high = Math.Max(0, Math.Min(1, (185.0 - paw.Y) / 55.0));
            high = high * high * (3 - 2 * high);
            Vector span = paw - shoulder;
            Point nearLow = new Point(shoulder.X + span.X * 0.18 + side * (3 + 7 * bend), shoulder.Y + 10 + bend * 9);
            Point farLow = new Point(paw.X - span.X * 0.20 + side * (2 + 12 * bend), paw.Y - 16 + 31 * bend);
            Point nearHigh = new Point(shoulder.X + span.X * 0.32 + side * 6, shoulder.Y + span.Y * 0.28 + 12);
            Point farHigh = new Point(shoulder.X + span.X * 0.72 + side * 4, shoulder.Y + span.Y * 0.72 + 8);
            near = new Point(nearLow.X + (nearHigh.X - nearLow.X) * high, nearLow.Y + (nearHigh.Y - nearLow.Y) * high);
            far = new Point(farLow.X + (farHigh.X - farLow.X) * high, farLow.Y + (farHigh.Y - farLow.Y) * high);
        }

        private Point Center(double u)
        {
            double v = 1 - u;
            return new Point(v * v * v * shoulder.X + 3 * v * v * u * near.X + 3 * v * u * u * far.X + u * u * u * paw.X,
                             v * v * v * shoulder.Y + 3 * v * v * u * near.Y + 3 * v * u * u * far.Y + u * u * u * paw.Y);
        }

        private Vector Normal(double u, double minLengthSquared)
        {
            double v = 1 - u;
            Vector tangent = (near - shoulder) * (3 * v * v) + (far - near) * (6 * v * u) + (paw - far) * (3 * u * u);
            if (tangent.LengthSquared < minLengthSquared) tangent = new Vector(0, 1);
            tangent.Normalize();
            return new Vector(-tangent.Y, tangent.X);
        }

        public StreamGeometry Outline()
        {
            const int steps = 24;
            Point[] opposite = new Point[steps + 1];
            var arm = new StreamGeometry { FillRule = FillRule.Nonzero };
            using (StreamGeometryContext path = arm.Open())
            {
                for (int i = 0; i <= steps; i++)
                {
                    double u = i / (double)steps;
                    double baseR = 12.2 * BodyWidth * (1 - u) + 9.4 * u;
                    double k = Math.Min(1, u / 0.14);
                    double dome = 0.22 + 0.78 * Math.Sqrt(Math.Max(0, 1 - (1 - k) * (1 - k)));
                    double radius = baseR * dome;
                    Point center = Center(u);
                    Vector normal = Normal(u, 0.01) * radius;
                    if (i == 0) path.BeginFigure(center + normal, true, true);
                    else path.LineTo(center + normal, true, true);
                    opposite[i] = center - normal;
                }
                for (int i = steps; i >= 0; i--) path.LineTo(opposite[i], true, true);
            }
            arm.Freeze();
            return arm;
        }

        private Point StripePoint(double u, double across)
        {
            return Center(u) + Normal(u, 0.001) * (across * side * (12.2 * BodyWidth * (1 - u) + 9.4 * u));
        }

        public void DrawStripe(DrawingContext dc, double t, double breadth, Brush color)
        {
            var stripe = new StreamGeometry();
            using (StreamGeometryContext path = stripe.Open())
            {
                path.BeginFigure(StripePoint(t - 0.032, -1.35), true, true);
                path.BezierTo(StripePoint(t - 0.035, -0.70), StripePoint(t + 0.024, -0.05), StripePoint(t + 0.010, 0.90), true, false);
                path.BezierTo(StripePoint(t + 0.036, 0.56), StripePoint(t + 0.058, 0.03), StripePoint(t + breadth * 0.52, -0.38), true, false);
                path.QuadraticBezierTo(StripePoint(t + 0.016, -0.82), StripePoint(t + 0.018, -1.30), true, false);
            }
            stripe.Freeze();
            dc.DrawGeometry(color, null, stripe);
        }
    }

    private static void DrawArm(DrawingContext dc, Point shoulder, Point paw, int side, double activity, double pawRaised)
    {
        var leg = new Foreleg(shoulder, paw, side, pawRaised);
        Geometry arm = leg.Outline();
        Brush blendedSleeve = CatArt.ArmGradient(
            Color.FromRgb(191, 197, 203), Color.FromRgb(204, 210, 216), 0.55, Color.FromRgb(220, 225, 230), shoulder, paw);
        dc.DrawGeometry(blendedSleeve, null, arm);
        dc.PushClip(arm);
        leg.DrawStripe(dc, 0.34, 0.092, UpperStripe);
        leg.DrawStripe(dc, side > 0 ? 0.52 : 0.54, 0.098, MiddleStripe);
        leg.DrawStripe(dc, side > 0 ? 0.70 : 0.72, 0.082, LowerStripe);
        dc.Pop();

        // Plush Maine Coon snowshoe white mitten paw.
        double pawRx = 10.6;
        double pawRy = 8.8 * (1.0 - 0.05 * CatArt.Limit(activity, 0, 1));
        dc.DrawEllipse(PawFur, null, paw, pawRx, pawRy);
        if (activity < 0.35)
        {
            dc.DrawLine(Toe, new Point(paw.X - 3.0, paw.Y + 3.4), new Point(paw.X - 3.2, paw.Y + 6.8));
            dc.DrawLine(Toe, new Point(paw.X + 2.8, paw.Y + 3.4), new Point(paw.X + 3.0, paw.Y + 6.8));
        }
    }

    private static double Lean(Point leftPaw)
    {
        double s = Math.Max(0, Math.Min(1, (157 - leftPaw.X) / 50));
        double h = Math.Max(0, Math.Min(1, (195 - leftPaw.Y) / 45));
        double high = h * h * (3 - 2 * h);
        return s * s * (3 - 2 * s) * (1 - high);
    }

    private static Matrix HeadPose(double t, double gazeX, double gazeY, double lean)
    {
        Matrix pose = Matrix.Identity;
        pose.Rotate(2.8 * gazeX - 2.4 * lean);
        pose.Translate(214 - 33.5 * lean + 2.5 * gazeX, BodyTop - 13 + 2 * gazeY + Math.Sin(t * 1.7) * 0.6);
        return pose;
    }

    public static bool ContainsHead(Point pointer, double time, double gazeX, double gazeY, Point leftPaw)
    {
        return ContainsCat(pointer, time, gazeX, gazeY, leftPaw, 0) == PetZone.Head;
    }

    public static PetZone ContainsCat(Point pointer, double time, double gazeX, double gazeY, Point leftPaw, double sleep, double margin = 0)
    {
        double s = Math.Max(0, Math.Min(1, sleep));
        double pad = Math.Max(0, margin);
        double lean = Lean(leftPaw) * (1 - s);
        if (s < 0.3 && pad <= 0.01)
        {
            Matrix pose = HeadPose(time, gazeX, gazeY, lean);
            pose.Invert();
            if (Head.FillContains(pose.Transform(pointer))) return PetZone.Head;
        }
        else
        {
            double hx = 214 - 33.5 * lean + (s < 0.3 ? 2.5 * gazeX : -2.0 * s);
            double hy = BodyTop - 13 + (182 - (BodyTop - 13)) * s + (s < 0.3 ? 2.0 * gazeY : 0);
            if (Math.Pow((pointer.X - hx) / (60.0 + pad), 2) + Math.Pow((pointer.Y - hy) / (54.0 + pad * 0.9), 2) < 1.0)
                return PetZone.Head;
        }
        double bx = 214 - 14.0 * lean;
        double by = 176 + 24.0 * s;
        if (Math.Pow((pointer.X - bx) / (62.0 + pad), 2) + Math.Pow((pointer.Y - by) / ((66.0 - 20.0 * s) + pad * 0.85), 2) < 1.0)
            return PetZone.Body;
        return PetZone.None;
    }

    private static void PushBodyPose(DrawingContext dc, double lean, double sxScale, double syScale, double bodyYShift)
    {
        dc.PushTransform(new MatrixTransform(1, 0, 0.285 * lean, 1, -233 * 0.285 * lean, 0));
        dc.PushTransform(new TranslateTransform(214, BodyTop + bodyYShift));
        dc.PushTransform(new ScaleTransform(BodyWidth * sxScale, BodyHeight * syScale));
    }

    public static void Draw(DrawingContext dc, double time, double gazeX, double gazeY, double blink,
                            Point leftPaw, Point rightPaw, double leftActivity, double rightActivity,
                            Action<DrawingContext> between = null, double pawRaised = -1, CatMood mood = default(CatMood))
    {
        double sleep = Math.Max(0, Math.Min(1, mood.Sleep));
        double lift = Math.Max(0, Math.Min(1, mood.ScruffLift));
        double crouch = Math.Max(0, Math.Min(1, mood.Crouch)) * (1 - lift);
        double happy = Math.Max(0, Math.Min(1, mood.HappyPet)) * (1 - sleep) * (1 - lift);
        double impatient = Math.Max(0, Math.Min(1, mood.Impatient)) * (1 - sleep) * (1 - lift);
        double lean = Lean(leftPaw) * (1 - sleep) * (1 - lift);
        double yawn = CatArt.Limit(mood.Yawn, 0, 1) * (1 - sleep) * (1 - lift);
        double knead = CatArt.Limit(mood.Knead, 0, 1) * (1 - sleep) * (1 - lift);
        double loaf = CatArt.Limit(mood.CatLoaf, 0, 1) * (1 - sleep) * (1 - lift);
        double stretch = CatArt.Limit(mood.Stretch, 0, 1) * (1 - sleep) * (1 - lift);
        double musicActive = Math.Max(mood.MusicHeadphones, mood.MusicSpeaker) * (1 - sleep) * (1 - lift);

        double syScale = 1.0 - 0.45 * sleep - 0.10 * crouch + 0.025 * happy * Math.Sin(time * 5.0) + 0.07 * lift
            + 0.045 * yawn - 0.18 * loaf + 0.025 * knead * Math.Sin(mood.KneadPhase * 2.0);
        double sxScale = 1.0 + 0.04 * sleep + 0.04 * crouch + 0.02 * happy - 0.06 * lift
            + 0.035 * yawn + 0.14 * loaf;
        double bodyYShift = (1.0 - syScale) * (235.0 - BodyTop);
        double angerBreath = 0.5 + 0.5 * Math.Sin(time * 6.8);

        double tailSpeed = 1.8 + mood.Anger * 2.8 + impatient * 3.4 + crouch * 2.2 - sleep * 1.1 + happy * 0.45 + mood.GamingMode * 1.8 + musicActive * 0.85 + stretch * 2.2;
        double tailAmp = 2.6 + mood.Anger * 2.4 + impatient * 3.0 + crouch * 2.6 + happy * 1.1 + mood.GamingMode * 1.8 + musicActive * 1.1;
        if (stretch > 0.02)
        {
            double wave = Math.Sin(time * tailSpeed);
            double tip = Math.Sin(time * tailSpeed - 0.68);
            StreamGeometry stTail = CatArt.BuildStretchTailGeometry(wave, tip, stretch, mood.StretchQuiver);
            dc.DrawGeometry(StretchTailFur, null, stTail);
            CatArt.DrawStretchTailBands(dc, stTail, StretchStripeInk, StretchStripeInk, wave, tip, stretch, mood.StretchQuiver);
        }
        else
        {
            // Plume tail rooted on right hip, sweeping gracefully upward.
            dc.PushTransform(new TranslateTransform(252, 202 + 12 * sleep + 8 * lift));
            dc.PushTransform(new RotateTransform(14 * sleep + 12 * lift + Math.Sin(time * tailSpeed) * tailAmp));
            dc.DrawDrawing(TailCoat);
            dc.Pop();
            dc.Pop();
        }

        double nuzzleLean = -mood.PetNuzzleX * 0.10 * happy;
        double bodyLean = (lean + nuzzleLean - mood.PushLean) * (1.0 - stretch);
        double reachLean = Math.Max(0, bodyLean);

        if (stretch > 0.02)
        {
            Geometry stretchBody = CatArt.BuildStretchTorsoGeometry(stretch, mood.StretchQuiver);
            CatArt.DrawStretchBackHindLeg(dc, StretchBodyFur, stretch, mood.StretchQuiver);
            dc.DrawGeometry(StretchBodyFur, null, stretchBody);
            CatArt.DrawStretchTabbyMarkings(dc, stretchBody, StretchStripeWide, StretchStripeThin, StretchCreamInk, stretch);
        }
        else
        {
            PushBodyPose(dc, bodyLean - 0.42 * lift, sxScale, syScale, bodyYShift);
            dc.DrawDrawing(BodyCoat);
            dc.Pop();
            dc.Pop();
            dc.Pop();
        }
        if (lift > 0.02) CatArt.DrawScruffNape(dc, LidFur, lift);

        if (between != null) between(dc);

        double groom = CatArt.Limit(mood.Groom, 0, 1) * (1 - sleep) * (1 - lift);
        double groomSide = mood.GroomSide < 0 ? -1.0 : 1.0;
        double groomLick = CatArt.Limit(mood.GroomLick, 0, 1) * groom;
        bool groomLeftFront = groom > 0.08 && groomSide < 0;
        bool groomRightFront = groom > 0.08 && groomSide > 0;
        double rSy = BodyTop + bodyYShift + 20.0 * syScale;
        double lSy = BodyTop + bodyYShift + (20.0 - 5.0 * reachLean) * syScale;
        double rShear = (rSy - 233.0) * 0.285 * bodyLean;
        double lShear = (lSy - 233.0) * 0.285 * bodyLean;
        Point rShoulder = new Point(214 + 23.6 * BodyWidth * sxScale + rShear, rSy);
        Point lShoulder = new Point(214 - (23.6 * BodyWidth * sxScale + 2.5 * reachLean) + lShear, lSy);
        if (stretch > 0.01)
        {
            rShoulder = CatArt.StretchShoulderPoint(false, rShoulder, stretch);
            lShoulder = CatArt.StretchShoulderPoint(true, lShoulder, stretch);
        }
        if (!groomRightFront) DrawArm(dc, rShoulder, rightPaw, 1, rightActivity, pawRaised);
        if (!groomLeftFront) DrawArm(dc, lShoulder, leftPaw, -1, leftActivity, pawRaised);

        if (loaf > 0.18)
        {
            dc.PushOpacity(CatArt.Smooth((loaf - 0.18) / 0.45));
            dc.DrawEllipse(StretchBodyFur, null, new Point(214, 212), 52.0, 22.0);
            dc.Pop();
        }

        // Layered Maine Coon lion's mane ruff with soft drop shadow.
        if (stretch < 0.25)
        {
            dc.PushOpacity(1.0 - CatArt.Smooth(stretch / 0.25));
            PushBodyPose(dc, bodyLean - 0.42 * lift, sxScale * (1.0 - 0.20 * sleep), syScale, bodyYShift);
            dc.PushTransform(new TranslateTransform(0, 3.5));
            dc.DrawGeometry(RuffShadow, null, Ruff);
            dc.Pop();
            dc.DrawGeometry(RuffFur, null, Ruff);
            dc.DrawGeometry(RuffInnerFur, null, RuffInner);
            dc.Pop();
            dc.Pop();
            dc.Pop();
            dc.Pop();
        }

        double twitchL = Math.Max(CatArt.Limit(mood.EarTwitchL, 0, 1), 0.36 * yawn) * (1 - sleep) * (1 - lift);
        double twitchR = Math.Max(CatArt.Limit(mood.EarTwitchR, 0, 1), 0.36 * yawn) * (1 - sleep) * (1 - lift);
        double breathFreq = sleep > 0.5 ? 1.15 : 1.7;
        double breathAmp = sleep > 0.5 ? 1.6 : 0.6;
        double nuzzleX = mood.PetNuzzleX * 3.2 * happy;
        double nuzzleY = mood.PetNuzzleY * 1.5 * happy + 1.0 * happy + 2.2 * impatient;
        double shakeX = impatient > 0.02 ? Math.Sin(time * 26.0) * 1.9 * impatient : 0;
        double musicBobY = Math.Sin(time * 7.2) * (1.2 + 2.0 * mood.AudioBeat) * musicActive;
        double musicBobRot = Math.Sin(time * 3.6) * (2.4 + 3.0 * mood.AudioBeat) * musicActive;
        double munchY = Math.Sin(time * 14.0) * 1.3 * mood.PopcornMunch * (1 - sleep) * (1 - lift);
        double stretchS = CatArt.Smooth(stretch);
        double hx = 214 - 33.5 * lean * (1 - stretchS) - 26.0 * stretchS + mood.PushLean * 26.0 + 2.5 * gazeX * (1 - sleep) - 2.0 * sleep + nuzzleX + shakeX - 9.5 * lift + groomSide * 4.2 * groom;
        double hyNorm = BodyTop - 13 + 2 * gazeY + Math.Sin(time * breathFreq) * breathAmp + 12.0 * crouch + nuzzleY + 4.5 * lift
            + (6.5 + 3.2 * groomLick) * groom - Math.Max(mood.EarTwitchL, mood.EarTwitchR) * 1.6
            - 5.5 * yawn + 18.0 * loaf + 82.0 * stretchS + Math.Sin(mood.KneadPhase) * 2.2 * knead + musicBobY + munchY;
        double hy = hyNorm + (182 + Math.Sin(time * 1.15) * 1.8 - hyNorm) * sleep;
        double rot = (2.8 * gazeX - 2.4 * lean + mood.PetNuzzleX * 5.2 * happy + Math.Sin(time * 5.2) * 2.2 * happy + Math.Sin(time * 22.0) * 2.8 * impatient
            + groomSide * (8.5 + 3.5 * groomLick) * groom + (mood.EarTwitchR - mood.EarTwitchL) * 3.8
            + mood.HeadTiltDeg + musicBobRot + Math.Sin(mood.KneadPhase) * 3.6 * knead - 6.5 * yawn - 5.0 * stretchS + mood.PushLean * 12.0) * (1 - sleep) * (1 - lift)
            - 8.5 * sleep - 10.5 * lift - mood.DragSwing * 0.15 * lift;
        double browAnger = Math.Max(mood.Anger, impatient * 0.92) * (1 - lift);
        double eyeBoost = Math.Max(crouch, Math.Max(lift * 0.55, mood.GamingMode * 0.42));
        double happyEyes = Math.Max(happy, Math.Max(yawn * 0.92, Math.Max(knead * 0.85, Math.Max(stretch * 0.85, mood.CelebrateHeart))));

        dc.PushTransform(new TranslateTransform(hx, hy));
        dc.PushTransform(new RotateTransform(rot));
        CatArt.DrawHeadWithEarTwitch(dc, twitchL, twitchR, delegate
        {
            DrawHead(dc, gazeX, gazeY, blink, browAnger, angerBreath, eyeBoost, happyEyes);
        });
        CatArt.DrawContextHeadOverlays(dc, time, mood, false, false);
        if (mood.EarTwitchL > 0.08) CatArt.DrawEarTwitchMark(dc, -1, mood.EarTwitchL);
        if (mood.EarTwitchR > 0.08) CatArt.DrawEarTwitchMark(dc, 1, mood.EarTwitchR);
        double blushAmt = Math.Max(happy, Math.Max(lift * 0.38, Math.Max(groom * 0.45, Math.Max(knead * 0.72, mood.CelebrateHeart))));
        if (blushAmt > 0.05) CatArt.DrawBlush(dc, blushAmt);
        if (mood.Sweat > 0.01) CatArt.DrawSweat(dc, time, mood.Sweat);
        if (mood.Anger > 0.01 && lift < 0.5) CatArt.DrawAnger(dc, time, mood.Anger, CatArt.HasRightBadge(mood));
        if (impatient > 0.05) CatArt.DrawImpatientMark(dc, time, impatient);
        dc.Pop();
        dc.Pop();

        if (groomRightFront) DrawArm(dc, rShoulder, rightPaw, 1, rightActivity, pawRaised);
        if (groomLeftFront) DrawArm(dc, lShoulder, leftPaw, -1, leftActivity, pawRaised);
        if (groomLick > 0.04 && mood.GroomWash < 0.45)
        {
            dc.PushTransform(new TranslateTransform(hx, hy));
            dc.PushTransform(new RotateTransform(rot));
            CatArt.DrawGroomTongue(dc, groomSide, groomLick, groom);
            dc.Pop();
            dc.Pop();
        }
    }
}
