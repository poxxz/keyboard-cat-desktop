using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

// Studio-grade 2.5D Cream-style vector props, side-view stretch geometry, and head overlays
// for natural idle behaviors and real-time PC interactions.
// Every static brush, pen, and geometry is frozen once for zero-GC 40 FPS rendering.
public static partial class CatArt
{
    private static readonly Brush SoftGroundShadow = AlphaBrush(44, 72, 56, 40);
    private static readonly Brush DeepGroundShadow = AlphaBrush(68, 56, 42, 30);
    private static readonly Brush SpecularWhite = AlphaBrush(175, 255, 255, 255);
    private static readonly Brush SoftRimWhite = AlphaBrush(115, 255, 253, 246);

    // --- Yawn mouth ---
    private static readonly Brush YawnInterior = Wash(new byte[] { 142, 42, 58 }, new byte[] { 206, 82, 96 }, new Point(.5, 0), new Point(.5, 1));
    private static readonly Brush YawnTongue = Wash(new byte[] { 255, 174, 186 }, new byte[] { 232, 108, 128 }, new Point(.5, 0), new Point(.5, 1));
    private static readonly Pen YawnOutline = Stroke(Ink(106, 36, 48), 1.25);
    private static readonly Brush FangWhite = Ink(255, 253, 248);
    private static readonly Geometry FangLeft = Shape("M -6.2,-4.6 L -4.4,0.8 L -2.6,-4.6 Z");
    private static readonly Geometry FangRight = Shape("M 2.6,-4.6 L 4.4,0.8 L 6.2,-4.6 Z");

    // --- Cream retro headphones ---
    private static readonly Pen HeadbandOuter = Stroke(Ink(104, 80, 58), 6.4);
    private static readonly Pen HeadbandInner = Stroke(Ink(250, 240, 220), 3.7);
    private static readonly Brush CupShell = Wash(new byte[] { 255, 248, 232 }, new byte[] { 218, 198, 168 }, new Point(.18, 0), new Point(.85, 1));
    private static readonly Brush CupAccent = Wash(new byte[] { 244, 176, 78 }, new byte[] { 198, 124, 38 }, new Point(.2, 0), new Point(.85, 1));
    private static readonly Brush CupPad = Wash(new byte[] { 112, 90, 72 }, new byte[] { 72, 56, 44 }, new Point(0, 0), new Point(1, 1));
    private static readonly Pen CupEdge = Stroke(Ink(116, 92, 68), 1.25);
    private static readonly Geometry HeadbandArc = Shape("M -47,-18 C -48,-46 -26,-52 0,-52 C 26,-52 48,-46 47,-18");
    private static readonly Brush NoteFill1 = Ink(242, 164, 48);
    private static readonly Brush NoteFill2 = Ink(234, 118, 136);
    private static readonly Pen NoteStem1 = Stroke(Ink(242, 164, 48), 1.8);
    private static readonly Pen NoteStem2 = Stroke(Ink(234, 118, 136), 1.8);
    private static readonly Pen NoteWhiteHalo = Stroke(Ink(255, 253, 246), 3.6);

    // --- Meeting single-ear headset & 2.5D spiral notepad ---
    private static readonly Pen MicBand = Stroke(Ink(82, 88, 98), 2.8);
    private static readonly Brush MicCup = Wash(new byte[] { 116, 122, 134 }, new byte[] { 62, 66, 76 }, new Point(.2, 0), new Point(.85, 1));
    private static readonly Pen MicBoom = Stroke(Ink(72, 76, 86), 1.9);
    private static readonly Brush MicLiveGreen = Ink(86, 206, 132);
    private static readonly Brush PadCover = Wash(new byte[] { 192, 152, 108 }, new byte[] { 148, 112, 74 }, new Point(.1, 0), new Point(.9, 1));
    private static readonly Brush PadPageEdge = Ink(226, 214, 194);
    private static readonly Brush PadPaperL = Wash(new byte[] { 255, 253, 246 }, new byte[] { 244, 236, 220 }, new Point(0, .5), new Point(1, .5));
    private static readonly Brush PadPaperR = Wash(new byte[] { 246, 238, 224 }, new byte[] { 255, 253, 246 }, new Point(0, .5), new Point(1, .5));
    private static readonly Pen PadLinePen = Stroke(Ink(210, 198, 178), 0.85);
    private static readonly Pen PadNotePen = Stroke(Ink(126, 110, 94), 0.95);
    private static readonly Pen SpiralRingPen = Stroke(Ink(124, 128, 136), 1.65);
    private static readonly Brush PencilYellow = Wash(new byte[] { 252, 208, 92 }, new byte[] { 222, 162, 42 }, new Point(0, 0), new Point(1, 0));
    private static readonly Brush PencilWood = Ink(236, 204, 164);
    private static readonly Brush PencilFerrule = Wash(new byte[] { 220, 224, 230 }, new byte[] { 156, 162, 172 }, new Point(0, 0), new Point(1, 0));
    private static readonly Brush PencilEraser = Ink(238, 146, 152);
    private static readonly Brush PencilTip = Ink(64, 56, 50);
    private static readonly Geometry PencilConeGeo = Shape("M -2.5,-1 L 2.5,-1 L 0,4.8 Z");
    private static readonly Geometry PencilLeadGeo = Shape("M -1.0,2.5 L 1.0,2.5 L 0,4.8 Z");

    // --- Gaming visor ---
    private static readonly Brush VisorGlass = Wash(new byte[] { 104, 236, 255 }, new byte[] { 46, 156, 228 }, new Point(.2, 0), new Point(.8, 1));
    private static readonly Brush VisorSheen = AlphaBrush(175, 236, 253, 255);
    private static readonly Pen VisorFrame = Stroke(Ink(38, 56, 80), 2.1);
    private static readonly Pen VisorGlow = Stroke(AlphaBrush(145, 72, 225, 255), 4.4);
    private static readonly Brush VisorLed = Ink(92, 238, 255);
    private static readonly Geometry VisorShape = Shape("M -42,-25 Q 0,-30 42,-25 L 40,-10 Q 20,-4 6,-11 L 0,-13 L -6,-11 Q -20,-4 -40,-10 Z");
    private static readonly Geometry VisorSheenGeo = Shape("M -34,-22 L -20,-23 L -26,-11 L -36,-12 Z M 10,-22 L 22,-22 L 16,-11 L 6,-11 Z");

    // --- Claude & Per-AI-Tool Brand Badges + Scholar Glasses ---
    private static readonly Brush ClaudeOrange = Ink(217, 119, 87);
    private static readonly Brush ClaudeAura = BuildRadial(Color.FromArgb(140, 228, 134, 96), Color.FromArgb(0, 228, 134, 96));
    private static readonly Brush AiViolet = Wash(new byte[] { 116, 136, 246 }, new byte[] { 86, 198, 232 }, new Point(0, 0), new Point(1, 1));
    private static readonly Brush AiAura = BuildRadial(Color.FromArgb(135, 118, 152, 248), Color.FromArgb(0, 118, 152, 248));
    private static readonly Brush OpenAiGreen = Ink(16, 163, 127);
    private static readonly Brush OpenAiAura = BuildRadial(Color.FromArgb(135, 16, 163, 127), Color.FromArgb(0, 16, 163, 127));
    private static readonly Brush AgyGrad = Wash(new byte[] { 66, 133, 244 }, new byte[] { 123, 97, 255 }, new Point(0, 0), new Point(1, 1));
    private static readonly Brush AgyAura = BuildRadial(Color.FromArgb(145, 92, 130, 252), Color.FromArgb(0, 92, 130, 252));
    private static readonly Brush CursorDark = Ink(30, 34, 43);
    private static readonly Brush CursorMid = Ink(168, 178, 196);
    private static readonly Brush CursorAura = BuildRadial(Color.FromArgb(120, 96, 108, 134), Color.FromArgb(0, 96, 108, 134));
    private static readonly Brush WindsurfTeal = Ink(9, 182, 162);
    private static readonly Brush WindsurfAura = BuildRadial(Color.FromArgb(135, 9, 182, 162), Color.FromArgb(0, 9, 182, 162));
    private static readonly Brush TraeCoral = Ink(255, 59, 92);
    private static readonly Brush TraeAura = BuildRadial(Color.FromArgb(135, 255, 59, 92), Color.FromArgb(0, 255, 59, 92));
    private static readonly Brush QoderBlue = Ink(35, 150, 243);
    private static readonly Brush QoderAura = BuildRadial(Color.FromArgb(135, 35, 150, 243), Color.FromArgb(0, 35, 150, 243));
    private static readonly Brush GeminiGrad = Wash(new byte[] { 78, 134, 245 }, new byte[] { 164, 102, 255 }, new Point(0, 0), new Point(1, 1));
    private static readonly Brush DeepSeekBlue = Ink(77, 107, 254);
    private static readonly Brush DeepSeekAura = BuildRadial(Color.FromArgb(140, 77, 107, 254), Color.FromArgb(0, 77, 107, 254));
    private static readonly Brush KimiNavy = Ink(28, 35, 58);
    private static readonly Brush KimiCyan = Ink(56, 189, 248);
    private static readonly Brush KimiAura = BuildRadial(Color.FromArgb(135, 56, 189, 248), Color.FromArgb(0, 56, 189, 248));
    private static readonly Brush DoubaoSky = Wash(new byte[] { 214, 232, 255 }, new byte[] { 186, 214, 250 }, new Point(0.2, 0), new Point(0.85, 1));
    private static readonly Brush DoubaoAura = BuildRadial(Color.FromArgb(145, 138, 186, 252), Color.FromArgb(0, 138, 186, 252));
    private static readonly Brush DoubaoHair = Wash(new byte[] { 82, 56, 46 }, new byte[] { 46, 30, 26 }, new Point(0.3, 0), new Point(0.7, 1));
    private static readonly Brush DoubaoSkin = Wash(new byte[] { 255, 234, 220 }, new byte[] { 244, 206, 186 }, new Point(0.4, 0.1), new Point(0.6, 0.95));
    private static readonly Brush DoubaoScarf = Wash(new byte[] { 218, 48, 42 }, new byte[] { 166, 26, 24 }, new Point(0.2, 0), new Point(0.85, 1));
    private static readonly Brush DoubaoBlush = AlphaBrush(105, 242, 134, 128);
    private static readonly Pen DoubaoSmilePen = Stroke(Ink(198, 108, 92), 1.05);
    private static readonly Geometry DoubaoBobHair = Shape("M -8.6,5.8 C -9.6,1.2 -9.4,-6.8 -3.8,-9.2 C 0.8,-10.8 6.8,-9.2 8.8,-4.2 C 9.8,-0.8 9.2,4.4 7.6,6.2 L 5.6,4.8 C 6.8,1.2 6.8,-3.6 3.8,-5.2 C 0.6,-6.8 -3.2,-5.6 -5.0,-2.6 C -6.4,-0.2 -6.2,3.4 -5.8,5.8 Z");
    private static readonly Geometry DoubaoScarfGeo = Shape("M -6.8,6.6 Q 0,9.4 6.8,6.6 L 5.4,10.8 Q 0,12.2 -5.4,10.8 Z");
    private static readonly Brush CopilotBlue = Wash(new byte[] { 46, 168, 230 }, new byte[] { 110, 86, 207 }, new Point(0, 0), new Point(1, 1));
    private static readonly Brush CopilotMint = Ink(132, 242, 214);
    private static readonly Brush WorkBuddyGrad = Wash(new byte[] { 14, 200, 169 }, new byte[] { 1, 200, 134 }, new Point(0.5, 0), new Point(0.5, 1));
    private static readonly Brush WorkBuddyAura = BuildRadial(Color.FromArgb(148, 14, 200, 169), Color.FromArgb(0, 14, 200, 169));
    private static readonly Brush WorkBuddyDot = Ink(12, 190, 150);
    private static readonly Brush WorkBuddyVisor = Wash(new byte[] { 16, 206, 170 }, new byte[] { 2, 186, 128 }, new Point(0.2, 0), new Point(0.8, 1));
    private static readonly Geometry WorkBuddyHeadGeo = Shape(
        "M -7.6,-2.4 L -8.6,-7.8 C -8.7,-8.6 -8.0,-9.0 -7.2,-8.6 L -2.6,-6.2 " +
        "Q 0.4,-7.0 3.4,-6.0 L 7.6,-8.6 C 8.4,-9.0 9.1,-8.4 8.9,-7.6 L 7.8,-2.2 " +
        "C 9.4,-0.2 9.4,3.8 7.0,6.2 C 4.4,8.6 -4.4,8.6 -7.0,6.2 C -9.4,3.8 -9.4,-0.2 -7.6,-2.4 Z");
    private static readonly Brush BadgeWhite = Ink(255, 255, 255);
    private static readonly Pen BadgeWhitePen = Stroke(BadgeWhite, 1.85);
    private static readonly Pen BadgeThinWhitePen = Stroke(BadgeWhite, 1.35);
    private static readonly Pen AgyOrbitPen = Stroke(AlphaBrush(215, 255, 255, 255), 1.35);
    private static readonly Pen BadgeRimPen = Stroke(AlphaBrush(160, 255, 255, 255), 1.0);

    // --- Office / WPS / XMind / Mail / Doc brand badges & 2.5D folder prop ---
    private static readonly Brush OfficeWordBlue = Ink(43, 87, 154);
    private static readonly Brush OfficeWordAura = BuildRadial(Color.FromArgb(142, 43, 87, 154), Color.FromArgb(0, 43, 87, 154));
    private static readonly Brush OfficeExcelGreen = Ink(33, 115, 70);
    private static readonly Brush OfficeExcelAura = BuildRadial(Color.FromArgb(142, 33, 115, 70), Color.FromArgb(0, 33, 115, 70));
    private static readonly Brush OfficePptOrange = Ink(210, 71, 38);
    private static readonly Brush OfficePptAura = BuildRadial(Color.FromArgb(142, 210, 71, 38), Color.FromArgb(0, 210, 71, 38));
    private static readonly Brush OfficeWpsRed = Ink(234, 58, 56);
    private static readonly Brush OfficeWpsBlue = Ink(42, 124, 232);
    private static readonly Pen OfficeWpsRedPen = Stroke(OfficeWpsRed, 2.2);
    private static readonly Pen OfficeWpsBluePen = Stroke(OfficeWpsBlue, 2.2);
    private static readonly Brush OfficeXMindCoral = Wash(new byte[] { 246, 84, 68 }, new byte[] { 222, 44, 52 }, new Point(0.15, 0), new Point(0.85, 1));
    private static readonly Brush OfficeXMindAura = BuildRadial(Color.FromArgb(142, 240, 68, 56), Color.FromArgb(0, 240, 68, 56));
    private static readonly Brush OfficeMailBlue = Wash(new byte[] { 58, 154, 246 }, new byte[] { 34, 112, 224 }, new Point(0.1, 0), new Point(0.9, 1));
    private static readonly Brush OfficeMailAura = BuildRadial(Color.FromArgb(142, 46, 134, 238), Color.FromArgb(0, 46, 134, 238));
    private static readonly Pen GoldSpecRim = Stroke(Ink(194, 150, 72), 1.45);
    private static readonly Brush OfficeFolderBack = Ink(216, 166, 78);
    private static readonly Brush OfficeFolderFront = Wash(new byte[] { 250, 212, 124 }, new byte[] { 226, 174, 78 }, new Point(0.15, 0), new Point(0.85, 1));
    private static readonly Pen OfficeFolderEdge = Stroke(Ink(154, 112, 46), 1.1);
    private static readonly Brush OfficePaper = Ink(255, 253, 248);
    private static readonly Brush OfficeTieNavy = Wash(new byte[] { 66, 102, 168 }, new byte[] { 42, 66, 118 }, new Point(0.2, 0), new Point(0.8, 1));
    private static readonly Pen OfficeTieEdge = Stroke(Ink(30, 48, 86), 1.0);
    private static readonly Pen OfficeTieStripe = Stroke(AlphaBrush(170, 255, 216, 128), 1.15);

    private static readonly Geometry ClaudeStar = Shape(
        "M 0,-12 L 2.2,-3.4 L 9.5,-8.2 L 3.8,-1.2 L 12,0 L 3.8,1.2 L 9.5,8.2 L 2.2,3.4 " +
        "L 0,12 L -2.2,3.4 L -9.5,8.2 L -3.8,1.2 L -12,0 L -3.8,-1.2 L -9.5,-8.2 L -2.2,-3.4 Z");
    private static readonly Geometry AiStar4 = Shape(
        "M 0,-12.5 Q 1.6,-1.6 12.5,0 Q 1.6,1.6 0,12.5 Q -1.6,1.6 -12.5,0 Q -1.6,-1.6 0,-12.5 Z");
    private static readonly Geometry MiniStar4 = Shape(
        "M 0,-4.5 Q 0.7,-0.7 4.5,0 Q 0.7,0.7 0,4.5 Q -0.7,0.7 -4.5,0 Q -0.7,-0.7 0,-4.5 Z");
    private static readonly Geometry AgyChevron = Shape(
        "M 0,-8.2 L 7.4,6.4 L 3.6,6.4 L 0,-1.0 L -3.6,6.4 L -7.4,6.4 Z");
    private static readonly Geometry CursorTopFace = Shape("M 0,-8.5 L 7.6,-4.0 L 0,0.5 L -7.6,-4.0 Z");
    private static readonly Geometry CursorRightFace = Shape("M 0,0.5 L 7.6,-4.0 L 7.6,4.2 L 0,8.5 Z");
    private static readonly Geometry CursorLeftFace = Shape("M 0,0.5 L -7.6,-4.0 L -7.6,4.2 L 0,8.5 Z");
    private static readonly Geometry DeepSeekWhale = Shape(
        "M -7.8,2.2 C -7.4,-3.8 -2.4,-6.8 3.2,-5.6 C 6.6,-4.8 8.4,-1.8 7.8,2.0 C 7.2,5.6 3.2,7.2 -1.8,6.8 C -5.6,6.5 -8.0,4.6 -7.8,2.2 Z");
    private static readonly Geometry DeepSeekTail = Shape("M -6.8,1.2 L -10.2,-2.4 L -8.6,2.2 L -10.4,5.4 L -6.4,3.8 Z");
    private static readonly Geometry KimiMoon = Shape(
        "M 2.5,-7.6 C -3.6,-7.6 -7.6,-3.2 -7.6,1.2 C -7.6,5.8 -3.4,8.6 1.8,8.2 C 4.4,8.0 6.5,6.8 7.6,5.0 C 5.2,5.6 2.6,4.8 1.2,2.6 C -0.4,0.0 0.2,-4.4 2.5,-7.6 Z");
    private static readonly Brush SpecLens = AlphaBrush(52, 255, 250, 238);
    private static readonly Pen SpecRim = Stroke(Ink(122, 92, 64), 1.45);
    private static readonly Pen SpecGlint = Stroke(AlphaBrush(190, 255, 255, 255), 1.15);

    // --- Coding editor badges (VS Code / Visual Studio / JetBrains / Terminal / Generic) ---
    private static readonly Brush VsCodeAura = BuildRadial(Color.FromArgb(148, 0, 122, 204), Color.FromArgb(0, 0, 122, 204));
    private static readonly Brush VsCodeBg = Ink(246, 250, 255);
    private static readonly Brush VsCodeDark = Ink(0, 101, 169);
    private static readonly Brush VsCodeMid = Ink(0, 122, 204);
    private static readonly Brush VsCodeBright = Ink(31, 156, 240);
    private static readonly Pen VsCodeRimPen = Stroke(AlphaBrush(165, 0, 122, 204), 1.1);
    private static readonly Brush VsPurpleAura = BuildRadial(Color.FromArgb(145, 138, 75, 184), Color.FromArgb(0, 138, 75, 184));
    private static readonly Brush VsPurpleBg = Ink(250, 246, 255);
    private static readonly Brush VsPurpleDark = Ink(104, 33, 122);
    private static readonly Brush VsPurpleMid = Ink(143, 75, 184);
    private static readonly Brush VsPurpleBright = Ink(196, 142, 227);
    private static readonly Pen VsPurpleRimPen = Stroke(AlphaBrush(165, 138, 75, 184), 1.1);
    private static readonly Brush JetBrainsBg = Ink(30, 31, 36);
    private static readonly Brush JetBrainsBar = Wash(new byte[] { 255, 49, 140 }, new byte[] { 254, 148, 28 }, new Point(0, 0), new Point(1, 0));
    private static readonly Brush JetBrainsAura = BuildRadial(Color.FromArgb(135, 254, 108, 78), Color.FromArgb(0, 254, 108, 78));
    private static readonly Brush TermBg = Ink(27, 35, 43);
    private static readonly Brush TermGreen = Ink(54, 211, 153);
    private static readonly Pen TermGreenPen = Stroke(TermGreen, 1.85);
    private static readonly Brush TermAura = BuildRadial(Color.FromArgb(135, 46, 196, 134), Color.FromArgb(0, 46, 196, 134));
    private static readonly Brush CodeBadgeBlue = Wash(new byte[] { 59, 130, 246 }, new byte[] { 79, 70, 229 }, new Point(0, 0), new Point(1, 1));
    private static readonly Geometry VsRibbonDiagDown = Shape("M -6.6,-3.2 L -4.8,-4.6 L 5.6,4.0 L 3.0,7.2 Z");
    private static readonly Geometry VsRibbonDiagUp = Shape("M -6.6,3.2 L 3.0,-7.2 L 5.6,-4.0 L -4.8,4.6 Z");
    private static readonly Geometry VsRibbonSpine = Shape("M 2.6,-7.4 L 6.4,-5.6 L 6.4,5.6 L 2.6,7.4 Z");

    // --- WorkBuddy tie & 2.5D espresso mug + saucer ---
    private static readonly Brush TieFill = Wash(new byte[] { 236, 114, 92 }, new byte[] { 188, 68, 52 }, new Point(.25, 0), new Point(.8, 1));
    private static readonly Pen TieEdge = Stroke(Ink(134, 52, 42), 1.0);
    private static readonly Geometry TieKnot = Shape("M -4.2,31.5 L 4.2,31.5 L 3.0,36.8 L -3.0,36.8 Z");
    private static readonly Geometry TieBlade = Shape("M -2.8,36.4 L 2.8,36.4 L 5.4,47.5 L 0,52.2 L -5.4,47.5 Z");
    private static readonly Brush MugBody = Wash(new byte[] { 255, 253, 246 }, new byte[] { 222, 208, 186 }, new Point(.12, .1), new Point(.92, .9));
    private static readonly Brush MugSaucer = Wash(new byte[] { 252, 246, 234 }, new byte[] { 216, 202, 180 }, new Point(.2, 0), new Point(.8, 1));
    private static readonly Brush MugCoffee = Wash(new byte[] { 142, 92, 54 }, new byte[] { 86, 52, 30 }, new Point(.2, 0), new Point(.85, 1));
    private static readonly Brush MugBand = Wash(new byte[] { 244, 178, 76 }, new byte[] { 214, 142, 46 }, new Point(0, 0), new Point(1, 0));
    private static readonly Pen MugEdge = Stroke(Ink(146, 126, 102), 1.15);
    private static readonly Pen MugHandlePen = Stroke(Ink(234, 222, 202), 3.4);
    private static readonly Pen MugHandleEdge = Stroke(Ink(146, 126, 102), 5.2);
    private static readonly Pen SteamPen = Stroke(AlphaBrush(170, 255, 252, 244), 1.9);
    private static readonly Geometry LatteHeart = Shape("M 0,1.6 C -2.8,-0.8 -2.8,-2.4 -1.2,-2.4 C -0.4,-2.4 0,-1.8 0,-1.4 C 0,-1.8 0.4,-2.4 1.2,-2.4 C 2.8,-2.4 2.8,-0.8 0,1.6 Z");

    // --- 2.5D Retro cream mini speaker (left desk) ---
    private static readonly Brush SpeakerTop = Wash(new byte[] { 255, 249, 234 }, new byte[] { 236, 224, 200 }, new Point(0, 0), new Point(1, 1));
    private static readonly Brush SpeakerSide = Wash(new byte[] { 208, 188, 158 }, new byte[] { 174, 152, 124 }, new Point(0, 0), new Point(1, 1));
    private static readonly Brush SpeakerBox = Wash(new byte[] { 252, 244, 226 }, new byte[] { 226, 210, 184 }, new Point(.15, 0), new Point(.88, 1));
    private static readonly Brush SpeakerFace = Wash(new byte[] { 112, 90, 72 }, new byte[] { 78, 62, 50 }, new Point(.2, 0), new Point(.8, 1));
    private static readonly Brush SpeakerRing = Wash(new byte[] { 246, 198, 106 }, new byte[] { 196, 142, 54 }, new Point(.1, .1), new Point(.9, .9));
    private static readonly Brush SpeakerCone = Wash(new byte[] { 98, 82, 68 }, new byte[] { 56, 46, 38 }, new Point(.2, .2), new Point(.85, .85));
    private static readonly Brush SpeakerCap = Wash(new byte[] { 236, 182, 92 }, new byte[] { 176, 122, 44 }, new Point(.2, .2), new Point(.8, .8));
    private static readonly Pen SpeakerEdge = Stroke(Ink(134, 112, 88), 1.2);
    private static readonly Geometry SpeakerSideGeo = Shape("M 17,-20 L 23,-25 L 23,19 L 17,24 Z");
    private static readonly Geometry SpeakerTopGeo = Shape("M -17,-20 L -11,-25 L 23,-25 L 17,-20 Z");

    // --- 2.5D Popcorn bucket ---
    private static readonly Brush BucketCream = Wash(new byte[] { 255, 252, 242 }, new byte[] { 234, 222, 202 }, new Point(0, .5), new Point(1, .5));
    private static readonly Brush BucketRed = Wash(new byte[] { 236, 92, 78 }, new byte[] { 194, 56, 48 }, new Point(0, .5), new Point(1, .5));
    private static readonly Brush BucketShade = BuildHorizontalShade();
    private static readonly Brush BucketRim = Wash(new byte[] { 255, 250, 234 }, new byte[] { 224, 206, 178 }, new Point(0, 0), new Point(0, 1));
    private static readonly Pen BucketEdge = Stroke(Ink(140, 62, 52), 1.15);
    private static readonly Brush KernelLight = Wash(new byte[] { 255, 250, 218 }, new byte[] { 246, 222, 142 }, new Point(.2, .1), new Point(.85, .9));
    private static readonly Brush KernelButter = Wash(new byte[] { 252, 220, 118 }, new byte[] { 222, 168, 56 }, new Point(.2, .1), new Point(.85, .9));
    private static readonly Pen KernelEdge = Stroke(Ink(192, 146, 58), 0.72);
    private static readonly Geometry BucketShape = Shape("M -21,-11 L 21,-11 L 15.5,25 Q 0,28.5 -15.5,25 Z");

    // --- 2.5D Steaming rice bowl with grilled dried fish ---
    private static readonly Brush BowlFill = Wash(new byte[] { 255, 253, 246 }, new byte[] { 222, 206, 182 }, new Point(.12, .1), new Point(.9, .9));
    private static readonly Brush BowlFoot = Ink(208, 192, 168);
    private static readonly Brush BowlBand = Wash(new byte[] { 236, 134, 96 }, new byte[] { 196, 92, 62 }, new Point(0, 0), new Point(1, 0));
    private static readonly Brush BowlAccent = Ink(240, 166, 56);
    private static readonly Pen BowlEdge = Stroke(Ink(142, 120, 96), 1.2);
    private static readonly Brush RiceMoundFill = Wash(new byte[] { 255, 255, 252 }, new byte[] { 238, 234, 224 }, new Point(.3, 0), new Point(.7, 1));
    private static readonly Pen RiceOutline = Stroke(Ink(206, 198, 184), 0.9);
    private static readonly Brush FishGrilled = Wash(new byte[] { 246, 196, 112 }, new byte[] { 196, 128, 52 }, new Point(.2, 0), new Point(.8, 1));
    private static readonly Pen FishEdge = Stroke(Ink(138, 86, 36), 0.95);
    private static readonly Pen ChopstickWood = Stroke(Ink(178, 122, 68), 2.3);
    private static readonly Pen ChopstickTip = Stroke(Ink(112, 74, 40), 1.7);
    private static readonly Geometry BowlBody = Shape("M -24,-5 L 24,-5 C 23,13 14,21 0,21 C -14,21 -23,13 -24,-5 Z");
    private static readonly Geometry BowlFootGeo = Shape("M -11,19 L 11,19 L 9.5,23 Q 0,24.5 -9.5,23 Z");
    private static readonly Geometry RiceMoundGeo = Shape("M -20,-6 C -18,-15 -10,-20 0,-21 C 10,-20 18,-15 20,-6 Q 0,-2 -20,-6 Z");
    private static readonly Geometry GrilledFishGeo = Shape("M -12,-14 C -6,-19 3,-19 9,-14 C 3,-9 -6,-9 -12,-14 Z M 8,-14 L 15,-18.5 L 14,-9.5 Z");
    private static readonly Geometry FishEmblem = Shape("M -5.5,7.5 Q 0,3.2 5.5,7.5 Q 0,11.8 -5.5,7.5 Z M 5.5,7.5 L 9,4.8 L 9,10.2 Z");
    private static readonly Geometry MealSparkGeo = Shape("M -30,-18 L -28.5,-13.5 L -24,-12 L -28.5,-10.5 L -30,-6 L -31.5,-10.5 L -36,-12 L -31.5,-13.5 Z");

    // --- 2.5D Translucent frosted glass water cup with ice, lemon & striped straw ---
    private static readonly Brush WaterCupGlass = Wash(new byte[] { 232, 248, 255 }, new byte[] { 188, 228, 248 }, new Point(.1, 0), new Point(.95, 1));
    private static readonly Brush WaterLiquid = Wash(new byte[] { 126, 214, 252 }, new byte[] { 58, 162, 228 }, new Point(.2, 0), new Point(.85, 1));
    private static readonly Brush WaterSurface = AlphaBrush(205, 186, 236, 255);
    private static readonly Brush IceCubeFill = AlphaBrush(165, 245, 252, 255);
    private static readonly Pen IceCubeEdge = Stroke(AlphaBrush(180, 148, 210, 240), 0.85);
    private static readonly Brush LemonFill = Ink(252, 224, 96);
    private static readonly Pen LemonRind = Stroke(Ink(228, 178, 42), 1.3);
    private static readonly Pen WaterCupEdge = Stroke(Ink(86, 146, 184), 1.2);
    private static readonly Pen StrawPen = Stroke(Ink(244, 134, 114), 3.1);
    private static readonly Pen StrawStripe = Stroke(Ink(255, 248, 238), 1.3);
    private static readonly Geometry WaterCupBody = Shape("M -15,-13 L 15,-13 L 11.5,19 Q 0,22.5 -11.5,19 Z");
    private static readonly Geometry WaterFillGeo = Shape("M -13.6,-2 L 13.6,-2 L 10.6,17.5 Q 0,20.5 -10.6,17.5 Z");

    // --- 2.5D Plush layered yarn ball ---
    private static readonly Brush YarnSphere = BuildYarnRadial();
    private static readonly Pen YarnDeepCrevice = Stroke(Ink(146, 56, 30), 2.1);
    private static readonly Pen YarnMidStrand = Stroke(Ink(228, 118, 76), 1.75);
    private static readonly Pen YarnHighStrand = Stroke(Ink(255, 212, 184), 1.35);
    private static readonly Pen YarnTailShadow = Stroke(AlphaBrush(60, 112, 54, 34), 3.4);
    private static readonly Pen YarnTailPen = Stroke(Ink(226, 114, 72), 2.4);
    private static readonly Pen YarnTailHighlight = Stroke(AlphaBrush(170, 255, 214, 186), 0.95);

    // --- 2.5D Naughty push ceramic cup ---
    private static readonly Brush PushCupBody = Wash(new byte[] { 252, 253, 255 }, new byte[] { 206, 216, 228 }, new Point(.12, .1), new Point(.9, .9));
    private static readonly Brush PushCupStripe = Wash(new byte[] { 146, 194, 228 }, new byte[] { 98, 148, 188 }, new Point(0, 0), new Point(1, 0));
    private static readonly Brush PushCupTea = Ink(198, 152, 92);
    private static readonly Pen PushCupEdge = Stroke(Ink(112, 126, 142), 1.15);
    private static readonly Pen ClinkPen = Stroke(Ink(242, 178, 62), 1.75);

    // --- Dust motes, kneading ripples, coding motes ---
    private static readonly Brush DustGlow = BuildRadial(Color.FromArgb(225, 255, 246, 202), Color.FromArgb(0, 255, 238, 160));
    private static readonly Pen KneadRipplePen = Stroke(AlphaBrush(165, 242, 192, 128), 1.65);
    private static readonly Typeface CodeFace = new Typeface(
        new FontFamily("Consolas, Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
    private static readonly Geometry CodeGlyph1 = BuildCodeGlyph("{ }", 11.5);
    private static readonly Geometry CodeGlyph2 = BuildCodeGlyph("</>", 10.5);
    private static readonly Brush CodeMoteFill = AlphaBrush(195, 114, 142, 226);
    private static readonly Pen CodeMoteHalo = Stroke(AlphaBrush(180, 255, 253, 248), 2.2);

    // --- Creative Design (Painter Beret + 2.5D Wooden Palette & Brush) ---
    private static readonly Brush BeretFill = Wash(new byte[] { 222, 108, 96 }, new byte[] { 172, 66, 62 }, new Point(0.22, 0.1), new Point(0.84, 0.95));
    private static readonly Brush BeretBand = Wash(new byte[] { 156, 56, 54 }, new byte[] { 126, 44, 44 }, new Point(0, 0), new Point(1, 0.8));
    private static readonly Pen BeretEdge = Stroke(Ink(106, 42, 42), 1.25);
    private static readonly Geometry BeretBodyGeo = Shape(
        "M -28,-44 C -36,-54 -22,-69 4,-71 C 28,-73 42,-61 36,-49 C 31,-41 18,-41 2,-41 C -14,-41 -23,-40 -28,-44 Z");
    private static readonly Geometry BeretBrimGeo = Shape(
        "M -26,-45 Q 2,-38 30,-47 L 28,-41 Q 2,-33 -24,-40 Z");
    private static readonly Geometry BeretStemGeo = Shape(
        "M 3,-70 C 4,-77 9,-81 13,-78 C 11,-75 8,-73 7,-69 Z");

    private static readonly Brush PaletteWood = Wash(new byte[] { 244, 212, 162 }, new byte[] { 206, 158, 104 }, new Point(0.15, 0.1), new Point(0.85, 0.95));
    private static readonly Brush PaletteSide = Ink(168, 120, 74);
    private static readonly Pen PaletteEdge = Stroke(Ink(122, 82, 48), 1.2);
    private static readonly Geometry PaletteSideGeo = Shape(
        "M -22,1 C -21,-9 -9,-15 6,-14 C 19,-13 25,-5 23,4 C 21,11 13,13 8,10 C 4,8 2,13 -4,15 C -14,17 -23,11 -22,1 Z");
    private static readonly Geometry PaletteGeo = Shape(
        "M -22,-2 C -21,-12 -9,-18 6,-17 C 19,-16 25,-8 23,1 C 21,8 13,10 8,7 C 4,5 2,10 -4,12 C -14,14 -23,8 -22,-2 Z");
    private static readonly Brush PaintCoral = Ink(238, 102, 86);
    private static readonly Brush PaintAmber = Ink(248, 192, 68);
    private static readonly Brush PaintMint = Ink(102, 196, 148);
    private static readonly Brush PaintSky = Ink(92, 174, 236);
    private static readonly Brush PaintLilac = Ink(176, 134, 224);
    private static readonly Brush BrushWood = Wash(new byte[] { 204, 136, 76 }, new byte[] { 148, 92, 48 }, new Point(0, 0), new Point(1, 1));
    private static readonly Brush BrushFerrule = Wash(new byte[] { 232, 238, 244 }, new byte[] { 164, 174, 186 }, new Point(0, 0), new Point(0, 1));
    private static readonly Geometry BrushTipGeo = Shape("M 18,-13 C 23,-17 28,-17 29,-14 C 28,-10 23,-8 18,-10 Z");

    // --- Engineering & CAD (Hard Hat + 2.5D Blueprint Scroll & Set Square) ---
    private static readonly Brush HardHatFill = Wash(new byte[] { 255, 226, 106 }, new byte[] { 232, 166, 36 }, new Point(0.25, 0.08), new Point(0.82, 0.95));
    private static readonly Brush HardHatRidge = Wash(new byte[] { 255, 240, 162 }, new byte[] { 240, 180, 48 }, new Point(0.2, 0), new Point(0.8, 1));
    private static readonly Brush HardHatBrimFill = Wash(new byte[] { 242, 184, 48 }, new byte[] { 204, 138, 24 }, new Point(0, 0), new Point(1, 0.9));
    private static readonly Pen HardHatEdge = Stroke(Ink(138, 92, 24), 1.25);
    private static readonly Geometry HardHatDomeGeo = Shape(
        "M -28,-44 C -29,-64 -16,-74 0,-74 C 16,-74 29,-64 28,-44 Q 0,-39 -28,-44 Z");
    private static readonly Geometry HardHatRidgeGeo = Shape(
        "M -6.5,-73.5 C -4,-76.5 4,-76.5 6.5,-73.5 L 5.5,-44.5 Q 0,-42.5 -5.5,-44.5 Z");
    private static readonly Geometry HardHatBrimGeo = Shape(
        "M -34,-44 Q 0,-35 34,-44 Q 36,-40 28,-38 Q 0,-31 -28,-38 Q -36,-40 -34,-44 Z");
    private static readonly Brush HardHatStripe = AlphaBrush(200, 255, 250, 224);

    private static readonly Brush BlueprintPaper = Wash(new byte[] { 62, 132, 214 }, new byte[] { 38, 92, 168 }, new Point(0.1, 0.1), new Point(0.9, 0.95));
    private static readonly Brush BlueprintBack = Wash(new byte[] { 232, 242, 254 }, new byte[] { 184, 208, 238 }, new Point(0, 0), new Point(1, 1));
    private static readonly Pen BlueprintEdge = Stroke(Ink(30, 68, 128), 1.15);
    private static readonly Pen BlueprintGridPen = Stroke(AlphaBrush(115, 224, 242, 255), 0.7);
    private static readonly Pen BlueprintLinePen = Stroke(AlphaBrush(230, 248, 253, 255), 1.05);
    private static readonly Geometry BlueprintSheetGeo = Shape(
        "M -24,-9 L 15,-14 L 22,10 L -17,15 Z");
    private static readonly Geometry BlueprintRollGeo = Shape(
        "M -26,-9 C -28,-5 -24,13 -18,15 L -14,14 C -19,11 -22,-6 -21,-10 Z");
    private static readonly Brush SetSquareFill = AlphaBrush(195, 252, 206, 86);
    private static readonly Pen SetSquareEdge = Stroke(Ink(164, 114, 28), 1.1);
    private static readonly Geometry SetSquareOuter = Shape("M 2,12 L 24,12 L 2,-10 Z");
    private static readonly Geometry SetSquareInner = Shape("M 6,8.5 L 15.5,8.5 L 6,-1 Z");

    private static Brush BuildRadial(Color center, Color edge)
    {
        RadialGradientBrush b = new RadialGradientBrush();
        b.GradientStops.Add(new GradientStop(center, 0));
        b.GradientStops.Add(new GradientStop(edge, 1));
        b.Freeze();
        return b;
    }

    private static Brush BuildHorizontalShade()
    {
        LinearGradientBrush b = new LinearGradientBrush();
        b.StartPoint = new Point(0, 0.5);
        b.EndPoint = new Point(1, 0.5);
        b.GradientStops.Add(new GradientStop(Color.FromArgb(45, 255, 255, 255), 0));
        b.GradientStops.Add(new GradientStop(Color.FromArgb(0, 255, 255, 255), 0.35));
        b.GradientStops.Add(new GradientStop(Color.FromArgb(52, 96, 36, 28), 1));
        b.Freeze();
        return b;
    }

    private static Brush BuildYarnRadial()
    {
        RadialGradientBrush b = new RadialGradientBrush();
        b.Center = new Point(0.35, 0.30);
        b.GradientOrigin = new Point(0.32, 0.28);
        b.RadiusX = 0.72;
        b.RadiusY = 0.72;
        b.GradientStops.Add(new GradientStop(Color.FromRgb(255, 184, 140), 0));
        b.GradientStops.Add(new GradientStop(Color.FromRgb(234, 126, 82), 0.55));
        b.GradientStops.Add(new GradientStop(Color.FromRgb(176, 72, 42), 1));
        b.Freeze();
        return b;
    }

    private static Geometry BuildCodeGlyph(string text, double size)
    {
        FormattedText ft = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            CodeFace, size, Brushes.White, 1.0);
        Geometry geo = ft.BuildGeometry(new Point(-ft.Width / 2, -ft.Height / 2));
        geo.Freeze();
        return geo;
    }

    // --- 3/4 Side-View Cat Yoga Bow Stretch Geometry (inherits any breed/custom skin fur brush!) ---

    // Smoothly morphs the front-facing sitting torso into a front-3/4 bow stretch (matching real cat posture):
    // low foreground chest behind the lowered head, sleek rising back up to a high rounded rump on the right,
    // trim sloping belly, and a clearly defined planted near (right) hind leg.
    internal static StreamGeometry BuildStretchTorsoGeometry(double stretch, double quiver)
    {
        double s = Smooth(Limit(stretch, 0, 1));
        double sLeg = Smooth(Limit(stretch * 1.25, 0, 1));
        double q = quiver * s;
        StreamGeometry g = new StreamGeometry();
        using (StreamGeometryContext c = g.Open())
        {
            // Low foreground left shoulder wrapping cleanly around the front arm roots at every frame
            Point p0 = LerpPt(179, 106, 174, 176, s);
            c.BeginFigure(p0, true, true);
            // Low foreground chest tucked softly between stretched front arms
            c.BezierTo(
                LerpPt(177, 122, 172, 192, s),
                LerpPt(173, 140, 180, 206, s),
                LerpPt(168, 156, 200, 208, s), true, true);
            // Trim belly sweeping cleanly upward-right into high waist (perspective depth)
            c.BezierTo(
                LerpPt(163, 173, 222, 204, sLeg),
                LerpPt(157, 195, 244, 190, sLeg),
                LerpPt(160, 210, 255, 172 + q * 0.3, sLeg), true, true);
            // Front edge of planted right hind leg descending straight down
            c.BezierTo(
                LerpPt(161, 224, 258, 190, sLeg),
                LerpPt(165, 239, 258, 210, sLeg),
                LerpPt(175, 239, 260, 220, sLeg), true, true);
            // Planted right hind paw (higher Y than foreground paws for authentic 3/4 depth)
            c.BezierTo(
                LerpPt(195, 235, 264, 225, sLeg),
                LerpPt(236, 236, 271, 225, s),
                LerpPt(251, 238, 274, 218, s), true, true);
            // Back of right hind leg rising smoothly up the tall sleek flank
            c.BezierTo(
                LerpPt(262, 232, 276, 200, s),
                LerpPt(269, 201, 281, 158 + q * 0.5, s),
                LerpPt(267, 185, 277, 122 + q * 0.7, s), true, true);
            // High lifted rounded rump crest towering behind and above the lowered head
            c.BezierTo(
                LerpPt(264, 159, 273, 88 + q * 0.8, s),
                LerpPt(253, 130, 254, 71 + q * 0.8, s),
                LerpPt(246, 106, 234, 78 + q * 0.6, s), true, true);
            // Sleek diagonal back sloping smoothly down-left behind the lowered head
            c.BezierTo(
                LerpPt(242, 91, 214, 88 + q * 0.3, s),
                LerpPt(229, 84, 200, 122, s),
                LerpPt(213, 84, 190, 152, s), true, true);
            c.BezierTo(
                LerpPt(197, 84, 182, 162, s),
                LerpPt(183, 91, 177, 170, s),
                p0, true, true);
        }
        g.Freeze();
        return g;
    }

    // Far (left) hind leg standing cleanly separated in depth behind the belly/right hind leg.
    internal static void DrawStretchBackHindLeg(DrawingContext dc, Brush furBrush, double stretch, double quiver)
    {
        if (stretch <= 0.10) return;
        double s = Smooth(Limit((stretch - 0.10) / 0.82, 0, 1));
        double q = quiver * s;
        StreamGeometry leg = new StreamGeometry();
        using (StreamGeometryContext c = leg.Open())
        {
            Point top = LerpPt(214, 192, 232, 174 + q * 0.3, s);
            c.BeginFigure(top, true, true);
            c.BezierTo(
                LerpPt(212, 208, 231, 192, s),
                LerpPt(212, 222, 230, 207, s),
                LerpPt(214, 232, 232, 216, s), true, true);
            c.BezierTo(
                LerpPt(220, 236, 236, 220, s),
                LerpPt(226, 236, 242, 220, s),
                LerpPt(228, 231, 245, 214, s), true, true);
            c.BezierTo(
                LerpPt(229, 218, 246, 200, s),
                LerpPt(229, 202, 247, 186 + q * 0.3, s),
                LerpPt(227, 190, 245, 172 + q * 0.3, s), true, true);
        }
        leg.Freeze();
        dc.DrawGeometry(furBrush, null, leg);
        dc.DrawGeometry(SoftGroundShadow, null, leg);
    }

    // Graceful tail lifting smoothly up from the high front-3/4 rump.
    internal static StreamGeometry BuildStretchTailGeometry(double wave, double tip, double stretch, double quiver)
    {
        double s = Smooth(Limit(stretch, 0, 1));
        double q = quiver * s;
        StreamGeometry tail = new StreamGeometry();
        using (StreamGeometryContext g = tail.Open())
        {
            g.BeginFigure(LerpPt(251, 199, 256, 84 + q, s), true, true);
            g.BezierTo(
                LerpPt(263, 200, 270, 80 + q, s),
                LerpPt(273, 204, 282, 66 + q + wave * 1.4, s),
                LerpPt(281, 201 + wave * 1.3, 290, 54 + q + wave * 1.8, s), true, true);
            g.BezierTo(
                LerpPt(290, 198, 298, 42 + q + tip * 2.5, s),
                LerpPt(307, 169 + tip * 4, 308, 38 + q + tip * 3.5, s),
                LerpPt(325, 166 + tip * 6, 315, 46 + q + tip * 4.0, s), true, true);
            g.BezierTo(
                LerpPt(335, 167 + tip * 6, 318, 55 + q + tip * 4.0, s),
                LerpPt(334, 181 + tip * 6, 309, 62 + q + tip * 3.5, s),
                LerpPt(324, 181 + tip * 6, 301, 59 + q + tip * 3.2, s), true, true);
            g.BezierTo(
                LerpPt(311, 180 + tip * 4, 294, 70 + q + wave * 1.5, s),
                LerpPt(298, 202 + wave * 2, 284, 90 + q, s),
                LerpPt(289, 217 + wave, 272, 100 + q, s), true, true);
            g.BezierTo(
                LerpPt(276, 218, 266, 104 + q, s),
                LerpPt(262, 216, 260, 104 + q, s),
                LerpPt(251, 214, 254, 100 + q, s), true, true);
        }
        tail.Freeze();
        return tail;
    }

    internal static Point StretchShoulderPoint(bool left, Point normalShoulder, double stretch)
    {
        double s = Smooth(Limit(stretch, 0, 1));
        Point target = left ? new Point(188.0, 188.0) : new Point(212.0, 190.0);
        return new Point(
            normalShoulder.X + (target.X - normalShoulder.X) * s,
            normalShoulder.Y + (target.Y - normalShoulder.Y) * s);
    }

    private static Point LerpPt(double x0, double y0, double x1, double y1, double k)
    {
        return new Point(x0 + (x1 - x0) * k, y0 + (y1 - y0) * k);
    }

    // Shared frozen geometries for 3/4 arched-back stretch markings (zero per-frame geometry parsing).
    private static readonly Geometry StretchBackStripe1 = Shape("M 183,152 Q 204,158 214,178");
    private static readonly Geometry StretchBackStripe2 = Shape("M 203,122 Q 226,130 235,154");
    private static readonly Geometry StretchBackStripe3 = Shape("M 224,96 Q 248,106 257,134");
    private static readonly Geometry StretchBackStripe4 = Shape("M 245,80 Q 266,92 271,116");
    private static readonly Geometry StretchHindStripe1 = Shape("M 239,174 Q 254,178 263,184");
    private static readonly Geometry StretchHindStripe2 = Shape("M 238,198 Q 252,202 260,206");

    internal static void DrawStretchTabbyMarkings(DrawingContext dc, Geometry stretchBody, Pen spineWide, Pen spineThin, Brush creamBrush, double stretch)
    {
        double alpha = Smooth(Limit((stretch - 0.14) / 0.36, 0, 1));
        if (alpha <= 0.01) return;
        dc.PushClip(stretchBody);
        dc.PushOpacity(alpha);
        dc.DrawGeometry(null, spineThin, StretchBackStripe1);
        dc.DrawGeometry(null, spineWide, StretchBackStripe2);
        dc.DrawGeometry(null, spineWide, StretchBackStripe3);
        dc.DrawGeometry(null, spineThin, StretchBackStripe4);
        dc.DrawGeometry(null, spineThin, StretchHindStripe1);
        dc.DrawGeometry(null, spineThin, StretchHindStripe2);
        if (creamBrush != null)
        {
            dc.PushTransform(new RotateTransform(-18, 196, 198));
            dc.DrawEllipse(creamBrush, null, new Point(196, 198), 26, 12);
            dc.Pop();
        }
        dc.Pop();
        dc.Pop();
    }

    internal static void DrawStretchCalicoMarkings(DrawingContext dc, Geometry stretchBody, Brush warmPatch, Brush darkPatch, double stretch)
    {
        double alpha = Smooth(Limit((stretch - 0.10) / 0.35, 0, 1));
        if (alpha <= 0.01) return;
        dc.PushClip(stretchBody);
        dc.PushOpacity(alpha);
        if (warmPatch != null)
        {
            dc.DrawEllipse(warmPatch, null, new Point(244, 108), 26, 22);
            dc.DrawEllipse(warmPatch, null, new Point(256, 174), 17, 22);
        }
        if (darkPatch != null)
        {
            dc.DrawEllipse(darkPatch, null, new Point(214, 146), 23, 18);
            dc.DrawEllipse(darkPatch, null, new Point(248, 212), 15, 13);
        }
        dc.Pop();
        dc.Pop();
    }

    internal static void DrawStretchSiameseMarkings(DrawingContext dc, Geometry stretchBody, Brush backWash, Brush darkPaw, double stretch)
    {
        double alpha = Smooth(Limit((stretch - 0.12) / 0.36, 0, 1));
        if (alpha <= 0.01) return;
        dc.PushClip(stretchBody);
        dc.PushOpacity(alpha);
        if (backWash != null) dc.DrawEllipse(backWash, null, new Point(246, 106), 34, 26);
        if (darkPaw != null) dc.DrawEllipse(darkPaw, null, new Point(248, 226), 16, 14);
        dc.Pop();
        dc.Pop();
    }

    internal static void DrawStretchTailBands(DrawingContext dc, Geometry stretchTail, Brush bandBrush, Brush tipBrush, double wave, double tip, double stretch, double quiver)
    {
        double s = Smooth(Limit(stretch, 0, 1));
        double q = quiver * s;
        dc.PushClip(stretchTail);
        // Smoothly interpolate ring centers from sitting tail to raised stretch tail so rings never jump or vanish.
        Point p1 = LerpPt(275, 208 + wave * 0.7, 272, 86 + q + wave * 0.6, s);
        Point p2 = LerpPt(289.5, 203 + wave * 1.7, 284, 70 + q + wave * 1.4, s);
        Point p3 = LerpPt(304, 183 + wave * 2.5, 297, 56 + q + tip * 2.4, s);
        Point p4 = LerpPt(322, 174 + tip * 5.0, 310, 50 + q + tip * 3.6, s);
        double a1 = -7 + 34 * s;
        double a2 = (-43 + wave * 3) * (1 - s) + (32 + wave * 2) * s;
        double a3 = (-48 + tip * 4) * (1 - s) + (36 + tip * 3) * s;
        if (bandBrush != null)
        {
            dc.PushTransform(new RotateTransform(a1, p1.X, p1.Y)); dc.DrawEllipse(bandBrush, null, p1, 4.4, 13.5); dc.Pop();
            dc.PushTransform(new RotateTransform(a2, p2.X, p2.Y)); dc.DrawEllipse(bandBrush, null, p2, 4.4, 13.5); dc.Pop();
            dc.PushTransform(new RotateTransform(a3, p3.X, p3.Y)); dc.DrawEllipse(bandBrush, null, p3, 4.4, 13.5); dc.Pop();
        }
        if (tipBrush != null)
        {
            dc.DrawEllipse(tipBrush, null, p4, 10.5, 10.5);
        }
        dc.Pop();
    }

    // --- Unified head-space overlay entry point (shared by all 4 cat renderers) ---

    internal static void DrawContextHeadOverlays(DrawingContext dc, double t, CatMood mood, bool hasGlasses, bool hasNeckAcc, bool hasHeadAcc = false)
    {
        if (mood.Yawn > 0.04) DrawYawnMouth(dc, mood.Yawn);
        if (mood.WorkBuddyMode > 0.04 && !hasNeckAcc) DrawWorkTie(dc, mood.WorkBuddyMode);
        if (mood.MusicHeadphones > 0.04) DrawHeadphones(dc, t, mood.MusicHeadphones, mood.AudioBeat);
        if (mood.MeetingMode > 0.04) DrawMeetingHeadset(dc, t, mood.MeetingMode);
        if (mood.GamingMode > 0.04) DrawGamingVisor(dc, t, mood.GamingMode, hasGlasses);
        if (mood.ClaudeMode > 0.04 || mood.AiMode > 0.04 || mood.WorkBuddyMode > 0.04)
            DrawAiSparkAndSpecs(dc, t, mood.ClaudeMode, Math.Max(mood.AiMode, mood.WorkBuddyMode),
                mood.WorkBuddyMode > 0.04 ? AiToolKind.WorkBuddy : mood.AiTool, hasGlasses);
        else if (mood.CodingMode > 0.04) DrawCodingBadgeAndSpecs(dc, t, mood.CodingMode, mood.CodingEditor, hasGlasses);
        else if (mood.OfficeMode > 0.04) DrawOfficeBadgeAndOutfit(dc, t, mood.OfficeMode, mood.OfficeApp, hasGlasses, hasNeckAcc);
        bool hatBlocked = hasHeadAcc || mood.MusicHeadphones > 0.25 || mood.MeetingMode > 0.25 || mood.GamingMode > 0.25;
        if (!hatBlocked && mood.CreativeDesignMode > 0.04) DrawPainterBeret(dc, t, mood.CreativeDesignMode);
        if (!hatBlocked && mood.EngineeringCadMode > 0.04) DrawHardHat(dc, t, mood.EngineeringCadMode);
        bool holidayHatBlocked = hatBlocked || mood.CreativeDesignMode > 0.15 || mood.EngineeringCadMode > 0.15;
        bool holidayNeckBlocked = hasNeckAcc || mood.WorkBuddyMode > 0.15 || mood.OfficeMode > 0.15;
        if (mood.HolidayOutfit != HolidayOutfitKind.None)
            DrawHolidayHeadOverlay(dc, t, mood.HolidayOutfit, holidayHatBlocked, holidayNeckBlocked);
    }

    private static void DrawPainterBeret(DrawingContext dc, double t, double intensity)
    {
        double op = Limit(intensity, 0, 1);
        double drop = (1.0 - Smooth(op)) * 10.0;
        dc.PushOpacity(op);
        dc.PushTransform(new TranslateTransform(4.0, -drop));
        dc.PushTransform(new RotateTransform(11.0 + Math.Sin(t * 1.9) * 1.1, 0, -45));
        dc.DrawGeometry(BeretFill, BeretEdge, BeretStemGeo);
        dc.DrawGeometry(BeretFill, BeretEdge, BeretBodyGeo);
        dc.DrawGeometry(BeretBand, BeretEdge, BeretBrimGeo);
        // Soft painterly highlight crescent
        dc.DrawEllipse(SoftRimWhite, null, new Point(-6.0, -59.5), 11.0, 3.2);
        dc.Pop();
        dc.Pop();
        dc.Pop();
    }

    private static void DrawHardHat(DrawingContext dc, double t, double intensity)
    {
        double op = Limit(intensity, 0, 1);
        double drop = (1.0 - Smooth(op)) * 10.0;
        dc.PushOpacity(op);
        dc.PushTransform(new TranslateTransform(0, -drop));
        dc.DrawGeometry(HardHatFill, HardHatEdge, HardHatDomeGeo);
        dc.DrawGeometry(HardHatRidge, HardHatEdge, HardHatRidgeGeo);
        dc.DrawGeometry(HardHatBrimFill, HardHatEdge, HardHatBrimGeo);
        // Safety helmet specular highlight & front badge stripe
        dc.DrawEllipse(SpecularWhite, null, new Point(-11.5, -58.5), 5.8, 2.4);
        dc.DrawRoundedRectangle(HardHatStripe, null, new Rect(-18.0, -49.5, 36.0, 2.4), 1.2, 1.2);
        dc.Pop();
        dc.Pop();
    }

    private static void DrawYawnMouth(DrawingContext dc, double intensity)
    {
        double k = Smooth(intensity);
        double rx = 3.8 + 8.0 * k;
        double ry = 2.2 + 11.2 * k;
        dc.PushOpacity(Limit(intensity * 1.4, 0, 1));
        dc.PushTransform(new TranslateTransform(0, 13.5 + 3.2 * k));
        EllipseGeometry mouth = new EllipseGeometry(new Point(0, 0), rx, ry);
        dc.DrawGeometry(YawnInterior, YawnOutline, mouth);
        dc.PushClip(mouth);
        dc.DrawEllipse(YawnTongue, null, new Point(0, ry * 0.46), rx * 0.84, ry * 0.58);
        dc.DrawEllipse(SoftRimWhite, null, new Point(-2.2, ry * 0.25), rx * 0.26, ry * 0.14);
        if (k > 0.35)
        {
            dc.PushTransform(new TranslateTransform(0, -ry + 4.8));
            dc.DrawGeometry(FangWhite, null, FangLeft);
            dc.DrawGeometry(FangWhite, null, FangRight);
            dc.Pop();
        }
        dc.Pop();
        dc.Pop();
        dc.Pop();
    }

    private static void DrawHeadphones(DrawingContext dc, double t, double intensity, double beat)
    {
        double op = Limit(intensity, 0, 1);
        double pulse = 1.0 + 0.045 * beat * Math.Abs(Math.Sin(t * 7.2));
        dc.PushOpacity(op);
        dc.PushTransform(new ScaleTransform(pulse, pulse, 0, -14));

        dc.DrawGeometry(null, HeadbandOuter, HeadbandArc);
        dc.DrawGeometry(null, HeadbandInner, HeadbandArc);

        // Left cushioned cup with specular gleam
        dc.DrawRoundedRectangle(CupPad, null, new Rect(-50.5, -24, 9.5, 25), 4.5, 4.5);
        dc.DrawRoundedRectangle(CupShell, CupEdge, new Rect(-56.5, -25, 11.5, 27), 5.2, 5.2);
        dc.DrawEllipse(CupAccent, null, new Point(-50.8, -11.5), 3.4, 7.2);
        dc.DrawEllipse(SpecularWhite, null, new Point(-52.2, -16.5), 1.3, 3.0);

        // Right cushioned cup with specular gleam
        dc.DrawRoundedRectangle(CupPad, null, new Rect(41.0, -24, 9.5, 25), 4.5, 4.5);
        dc.DrawRoundedRectangle(CupShell, CupEdge, new Rect(45.0, -25, 11.5, 27), 5.2, 5.2);
        dc.DrawEllipse(CupAccent, null, new Point(50.8, -11.5), 3.4, 7.2);
        dc.DrawEllipse(SpecularWhite, null, new Point(49.2, -16.5), 1.3, 3.0);

        dc.Pop();

        DrawFloatingNote(dc, t, 0.0, 56, -24, 1.0, true);
        DrawFloatingNote(dc, t, 0.52, -56, -28, 0.85, false);
        dc.Pop();
    }

    internal static void DrawFloatingNote(DrawingContext dc, double t, double phaseOffset, double startX, double startY, double scale, bool warmColor)
    {
        double p = (t * 0.62 + phaseOffset) % 1.0;
        double alpha = Smooth(p / 0.16) * (1.0 - Smooth((p - 0.72) / 0.28));
        if (alpha <= 0.02) return;
        double x = startX + (startX >= 0 ? 1 : -1) * (p * 14.0) + Math.Sin(p * Math.PI * 2.4) * 3.5;
        double y = startY - p * 28.0;
        double rot = Math.Sin(p * Math.PI * 2.0) * 10.0;

        dc.PushOpacity(alpha);
        dc.PushTransform(new TranslateTransform(x, y));
        dc.PushTransform(new RotateTransform(rot));
        dc.PushTransform(new ScaleTransform(scale, scale));
        Pen stem = warmColor ? NoteStem1 : NoteStem2;
        Brush head = warmColor ? NoteFill1 : NoteFill2;
        dc.DrawLine(NoteWhiteHalo, new Point(2.4, 0), new Point(2.4, -11.5));
        dc.DrawLine(NoteWhiteHalo, new Point(2.4, -11.5), new Point(7.8, -9.2));
        dc.DrawLine(stem, new Point(2.4, 0), new Point(2.4, -11.5));
        dc.DrawLine(stem, new Point(2.4, -11.5), new Point(7.8, -9.2));
        dc.DrawEllipse(head, null, new Point(0, 0.5), 3.4, 2.5);
        dc.Pop();
        dc.Pop();
        dc.Pop();
        dc.Pop();
    }

    private static void DrawMeetingHeadset(DrawingContext dc, double t, double intensity)
    {
        dc.PushOpacity(Limit(intensity, 0, 1));
        StreamGeometry band = new StreamGeometry();
        using (StreamGeometryContext g = band.Open())
        {
            g.BeginFigure(new Point(8, -48), false, false);
            g.BezierTo(new Point(32, -47), new Point(47, -36), new Point(48, -14), true, true);
        }
        dc.DrawGeometry(null, MicBand, band);
        dc.DrawRoundedRectangle(MicCup, CupEdge, new Rect(43.5, -21, 9.5, 20), 4.5, 4.5);
        dc.DrawEllipse(SoftRimWhite, null, new Point(46.5, -16), 1.2, 3.2);

        StreamGeometry boom = new StreamGeometry();
        using (StreamGeometryContext g = boom.Open())
        {
            g.BeginFigure(new Point(47, -4), false, false);
            g.QuadraticBezierTo(new Point(41, 14), new Point(20, 16), true, true);
        }
        dc.DrawGeometry(null, MicBoom, boom);
        dc.DrawEllipse(MicCup, null, new Point(19, 16), 3.4, 2.4);
        double pulse = 0.55 + 0.45 * Math.Sin(t * 3.2);
        dc.PushOpacity(pulse);
        dc.DrawEllipse(MicLiveGreen, null, new Point(48.2, -11), 2.1, 2.1);
        dc.Pop();
        dc.Pop();
    }

    private static void DrawGamingVisor(DrawingContext dc, double t, double intensity, bool hasGlasses)
    {
        double op = Limit(intensity, 0, 1);
        double ledPulse = 0.68 + 0.32 * Math.Sin(t * 6.5);
        dc.PushOpacity(op);
        if (!hasGlasses)
        {
            dc.DrawGeometry(null, VisorGlow, VisorShape);
            dc.PushOpacity(0.72);
            dc.DrawGeometry(VisorGlass, VisorFrame, VisorShape);
            dc.Pop();
            dc.DrawGeometry(null, VisorFrame, VisorShape);
            dc.DrawGeometry(VisorSheen, null, VisorSheenGeo);
        }
        dc.PushOpacity(ledPulse);
        dc.DrawRoundedRectangle(VisorLed, null, new Rect(-47, -21, 4.5, 11), 2, 2);
        dc.DrawRoundedRectangle(VisorLed, null, new Rect(42.5, -21, 4.5, 11), 2, 2);
        dc.Pop();
        dc.Pop();
    }

    private static void DrawAiSparkAndSpecs(DrawingContext dc, double t, double claude, double aiOther, AiToolKind tool, bool hasGlasses)
    {
        if (tool == AiToolKind.None && claude >= aiOther) tool = AiToolKind.Claude;
        double amt = Math.Max(claude, aiOther);
        double op = Limit(amt, 0, 1);
        dc.PushOpacity(op);

        if (!hasGlasses)
        {
            dc.PushOpacity(0.88);
            dc.DrawEllipse(SpecLens, SpecRim, new Point(-19.2, -15.5), 14.0, 13.2);
            dc.DrawEllipse(SpecLens, SpecRim, new Point(19.2, -15.5), 14.0, 13.2);
            dc.DrawLine(SpecRim, new Point(-5.2, -15.8), new Point(5.2, -15.8));
            dc.DrawLine(SpecGlint, new Point(-25.5, -21.0), new Point(-21.5, -23.5));
            dc.DrawLine(SpecGlint, new Point(13.0, -21.0), new Point(17.0, -23.5));
            dc.Pop();
        }

        Brush aura = AiAura;
        Brush dotBrush = AiViolet;
        GetAiPalette(tool, out aura, out dotBrush);

        double bob = Math.Sin(t * 2.8) * 2.4;
        double sc = 0.94 + 0.08 * Math.Sin(t * 3.4);
        dc.PushTransform(new TranslateTransform(50.0, -35.0 + bob));
        dc.DrawEllipse(aura, null, new Point(0, 0), 19.0, 19.0);
        dc.PushTransform(new ScaleTransform(sc, sc));
        DrawAiBrandGlyph(dc, t, tool);
        dc.Pop();
        dc.Pop();

        for (int i = 0; i < 3; ++i)
        {
            double wave = 0.35 + 0.65 * (0.5 + 0.5 * Math.Sin(t * 4.8 - i * 1.1));
            dc.PushOpacity(wave * 0.85);
            dc.DrawEllipse(dotBrush, null, new Point(44 + i * 5.2, -17.5 - i * 2.2), 1.8, 1.8);
            dc.Pop();
        }

        dc.Pop();
    }

    private static void DrawCodingBadgeAndSpecs(DrawingContext dc, double t, double intensity, CodingEditorKind editor, bool hasGlasses)
    {
        double op = Limit(intensity, 0, 1);
        dc.PushOpacity(op);

        if (!hasGlasses)
        {
            dc.PushOpacity(0.88);
            dc.DrawEllipse(SpecLens, SpecRim, new Point(-19.2, -15.5), 14.0, 13.2);
            dc.DrawEllipse(SpecLens, SpecRim, new Point(19.2, -15.5), 14.0, 13.2);
            dc.DrawLine(SpecRim, new Point(-5.2, -15.8), new Point(5.2, -15.8));
            dc.DrawLine(SpecGlint, new Point(-25.5, -21.0), new Point(-21.5, -23.5));
            dc.DrawLine(SpecGlint, new Point(13.0, -21.0), new Point(17.0, -23.5));
            dc.Pop();
        }

        Brush aura = VsCodeAura;
        Brush dotBrush = VsCodeMid;
        switch (editor)
        {
            case CodingEditorKind.VisualStudio: aura = VsPurpleAura; dotBrush = VsPurpleMid; break;
            case CodingEditorKind.JetBrains:    aura = JetBrainsAura; dotBrush = JetBrainsBar; break;
            case CodingEditorKind.Terminal:     aura = TermAura; dotBrush = TermGreen; break;
            case CodingEditorKind.Other:        aura = VsCodeAura; dotBrush = CodeBadgeBlue; break;
            default:                            aura = VsCodeAura; dotBrush = VsCodeMid; break;
        }

        double bob = Math.Sin(t * 2.6) * 2.2;
        double sc = 0.95 + 0.06 * Math.Sin(t * 3.2);
        double gentleRock = Math.Sin(t * 2.0) * 4.5;
        dc.PushTransform(new TranslateTransform(50.0, -35.0 + bob));
        dc.DrawEllipse(aura, null, new Point(0, 0), 19.0, 19.0);
        dc.PushTransform(new ScaleTransform(sc, sc));
        dc.PushTransform(new RotateTransform(gentleRock));

        switch (editor)
        {
            case CodingEditorKind.VsCode:
                dc.DrawEllipse(VsCodeBg, VsCodeRimPen, new Point(0, 0), 12.2, 12.2);
                dc.DrawGeometry(VsCodeDark, null, VsRibbonDiagDown);
                dc.DrawGeometry(VsCodeMid, null, VsRibbonDiagUp);
                dc.DrawGeometry(VsCodeBright, null, VsRibbonSpine);
                break;
            case CodingEditorKind.VisualStudio:
                dc.DrawEllipse(VsPurpleBg, VsPurpleRimPen, new Point(0, 0), 12.2, 12.2);
                dc.DrawGeometry(VsPurpleDark, null, VsRibbonDiagDown);
                dc.DrawGeometry(VsPurpleMid, null, VsRibbonDiagUp);
                dc.DrawGeometry(VsPurpleBright, null, VsRibbonSpine);
                break;
            case CodingEditorKind.JetBrains:
                dc.DrawEllipse(JetBrainsBg, BadgeRimPen, new Point(0, 0), 12.2, 12.2);
                dc.DrawLine(BadgeWhitePen, new Point(-3.0, -3.8), new Point(-6.2, -1.0));
                dc.DrawLine(BadgeWhitePen, new Point(-6.2, -1.0), new Point(-3.0, 1.8));
                dc.DrawLine(BadgeWhitePen, new Point(3.0, -3.8), new Point(6.2, -1.0));
                dc.DrawLine(BadgeWhitePen, new Point(6.2, -1.0), new Point(3.0, 1.8));
                dc.DrawRoundedRectangle(JetBrainsBar, null, new Rect(-5.8, 4.2, 11.6, 2.3), 1.1, 1.1);
                break;
            case CodingEditorKind.Terminal:
                dc.DrawEllipse(TermBg, BadgeRimPen, new Point(0, 0), 12.2, 12.2);
                dc.DrawLine(TermGreenPen, new Point(-5.5, -3.8), new Point(-1.0, 0.0));
                dc.DrawLine(TermGreenPen, new Point(-1.0, 0.0), new Point(-5.5, 3.8));
                dc.DrawLine(TermGreenPen, new Point(0.8, 3.8), new Point(6.0, 3.8));
                break;
            default:
                dc.DrawEllipse(CodeBadgeBlue, BadgeRimPen, new Point(0, 0), 12.2, 12.2);
                dc.DrawLine(BadgeThinWhitePen, new Point(-4.4, -3.4), new Point(-7.2, 0.0));
                dc.DrawLine(BadgeThinWhitePen, new Point(-7.2, 0.0), new Point(-4.4, 3.4));
                dc.DrawLine(BadgeThinWhitePen, new Point(4.4, -3.4), new Point(7.2, 0.0));
                dc.DrawLine(BadgeThinWhitePen, new Point(7.2, 0.0), new Point(4.4, 3.4));
                dc.DrawLine(BadgeThinWhitePen, new Point(1.6, -4.4), new Point(-1.6, 4.4));
                break;
        }

        dc.Pop();
        dc.Pop();
        dc.Pop();

        for (int i = 0; i < 3; ++i)
        {
            double wave = 0.35 + 0.65 * (0.5 + 0.5 * Math.Sin(t * 4.5 - i * 1.1));
            dc.PushOpacity(wave * 0.85);
            dc.DrawEllipse(dotBrush, null, new Point(44 + i * 5.2, -17.5 - i * 2.2), 1.8, 1.8);
            dc.Pop();
        }

        dc.Pop();
    }

    private static void DrawOfficeBadgeAndOutfit(DrawingContext dc, double t, double intensity, OfficeAppKind app, bool hasGlasses, bool hasNeckAcc)
    {
        double op = Limit(intensity, 0, 1);
        dc.PushOpacity(op);

        // Neat striped navy office tie when neck slot is free
        if (!hasNeckAcc)
        {
            dc.DrawGeometry(OfficeTieNavy, OfficeTieEdge, TieBlade);
            dc.DrawLine(OfficeTieStripe, new Point(-2.6, 40.5), new Point(3.4, 42.6));
            dc.DrawLine(OfficeTieStripe, new Point(-3.6, 44.8), new Point(4.0, 47.2));
            dc.DrawGeometry(OfficeTieNavy, OfficeTieEdge, TieKnot);
        }

        // Sleek gold-rim office glasses
        if (!hasGlasses)
        {
            dc.PushOpacity(0.90);
            dc.DrawEllipse(SpecLens, GoldSpecRim, new Point(-19.2, -15.5), 14.0, 13.2);
            dc.DrawEllipse(SpecLens, GoldSpecRim, new Point(19.2, -15.5), 14.0, 13.2);
            dc.DrawLine(GoldSpecRim, new Point(-5.2, -15.8), new Point(5.2, -15.8));
            dc.DrawLine(SpecGlint, new Point(-25.5, -21.0), new Point(-21.5, -23.5));
            dc.DrawLine(SpecGlint, new Point(13.0, -21.0), new Point(17.0, -23.5));
            dc.Pop();
        }

        Brush aura = OfficeWordAura;
        Brush dotBrush = OfficeWordBlue;
        switch (app)
        {
            case OfficeAppKind.Excel:      aura = OfficeExcelAura; dotBrush = OfficeExcelGreen; break;
            case OfficeAppKind.PowerPoint: aura = OfficePptAura;   dotBrush = OfficePptOrange; break;
            case OfficeAppKind.Wps:        aura = OfficeXMindAura; dotBrush = OfficeWpsRed; break;
            case OfficeAppKind.XMind:      aura = OfficeXMindAura; dotBrush = OfficeXMindCoral; break;
            case OfficeAppKind.Mail:       aura = OfficeMailAura;  dotBrush = OfficeMailBlue; break;
            case OfficeAppKind.Doc:        aura = OfficeMailAura;  dotBrush = OfficeMailBlue; break;
            default:                       aura = OfficeWordAura;  dotBrush = OfficeWordBlue; break;
        }

        double bob = Math.Sin(t * 2.5) * 2.2;
        double sc = 0.95 + 0.06 * Math.Sin(t * 3.1);
        double rock = Math.Sin(t * 1.9) * 4.0;
        dc.PushTransform(new TranslateTransform(50.0, -35.0 + bob));
        dc.DrawEllipse(aura, null, new Point(0, 0), 19.0, 19.0);
        dc.PushTransform(new ScaleTransform(sc, sc));
        dc.PushTransform(new RotateTransform(rock));

        switch (app)
        {
            case OfficeAppKind.Word:
                dc.DrawEllipse(OfficeWordBlue, BadgeRimPen, new Point(0, 0), 12.2, 12.2);
                dc.DrawLine(BadgeWhitePen, new Point(-6.2, -4.4), new Point(-3.6, 4.6));
                dc.DrawLine(BadgeWhitePen, new Point(-3.6, 4.6), new Point(0.0, -1.8));
                dc.DrawLine(BadgeWhitePen, new Point(0.0, -1.8), new Point(3.6, 4.6));
                dc.DrawLine(BadgeWhitePen, new Point(3.6, 4.6), new Point(6.2, -4.4));
                break;
            case OfficeAppKind.Excel:
                dc.DrawEllipse(OfficeExcelGreen, BadgeRimPen, new Point(0, 0), 12.2, 12.2);
                dc.DrawLine(BadgeWhitePen, new Point(-4.8, -5.0), new Point(4.8, 5.0));
                dc.DrawLine(BadgeWhitePen, new Point(4.8, -5.0), new Point(-4.8, 5.0));
                break;
            case OfficeAppKind.PowerPoint:
                dc.DrawEllipse(OfficePptOrange, BadgeRimPen, new Point(0, 0), 12.2, 12.2);
                dc.DrawLine(BadgeWhitePen, new Point(-3.6, -5.4), new Point(-3.6, 5.4));
                dc.DrawLine(BadgeWhitePen, new Point(-3.6, -5.4), new Point(1.6, -5.4));
                dc.DrawLine(BadgeWhitePen, new Point(-3.6, 0.4), new Point(1.6, 0.4));
                DrawArcLine(dc, 1.6, -5.4, 5.8, -2.5, 1.6, 0.4, BadgeWhitePen);
                break;
            case OfficeAppKind.Wps:
                dc.DrawEllipse(BadgeWhite, VsCodeRimPen, new Point(0, 0), 12.2, 12.2);
                dc.DrawLine(OfficeWpsRedPen, new Point(-6.4, -4.2), new Point(-3.4, 4.4));
                dc.DrawLine(OfficeWpsRedPen, new Point(-3.4, 4.4), new Point(0.0, -1.8));
                dc.DrawLine(OfficeWpsBluePen, new Point(0.0, -1.8), new Point(3.4, 4.4));
                dc.DrawLine(OfficeWpsBluePen, new Point(3.4, 4.4), new Point(6.4, -4.2));
                break;
            case OfficeAppKind.XMind:
                dc.DrawEllipse(OfficeXMindCoral, BadgeRimPen, new Point(0, 0), 12.2, 12.2);
                DrawArcLine(dc, -5.6, -4.4, 0.0, 0.0, 5.8, 4.6, BadgeWhitePen);
                DrawArcLine(dc, -5.6, 4.4, -0.4, 0.2, 5.6, -4.4, BadgeWhitePen);
                dc.DrawEllipse(BadgeWhite, null, new Point(-5.8, -4.5), 1.6, 1.6);
                dc.DrawEllipse(BadgeWhite, null, new Point(5.8, 4.6), 1.6, 1.6);
                break;
            case OfficeAppKind.Mail:
                dc.DrawEllipse(OfficeMailBlue, BadgeRimPen, new Point(0, 0), 12.2, 12.2);
                dc.DrawRoundedRectangle(null, BadgeThinWhitePen, new Rect(-6.4, -4.4, 12.8, 8.8), 1.6, 1.6);
                dc.DrawLine(BadgeThinWhitePen, new Point(-6.0, -3.8), new Point(0.0, 1.0));
                dc.DrawLine(BadgeThinWhitePen, new Point(6.0, -3.8), new Point(0.0, 1.0));
                break;
            default:
                dc.DrawEllipse(OfficeMailBlue, BadgeRimPen, new Point(0, 0), 12.2, 12.2);
                dc.DrawRoundedRectangle(null, BadgeThinWhitePen, new Rect(-5.0, -6.2, 10.0, 12.4), 1.6, 1.6);
                dc.DrawLine(BadgeThinWhitePen, new Point(-2.6, -2.4), new Point(2.6, -2.4));
                dc.DrawLine(BadgeThinWhitePen, new Point(-2.6, 0.6), new Point(2.6, 0.6));
                dc.DrawLine(BadgeThinWhitePen, new Point(-2.6, 3.4), new Point(1.2, 3.4));
                break;
        }

        dc.Pop();
        dc.Pop();
        dc.Pop();

        for (int i = 0; i < 3; ++i)
        {
            double wave = 0.35 + 0.65 * (0.5 + 0.5 * Math.Sin(t * 4.4 - i * 1.1));
            dc.PushOpacity(wave * 0.85);
            dc.DrawEllipse(dotBrush, null, new Point(44 + i * 5.2, -17.5 - i * 2.2), 1.8, 1.8);
            dc.Pop();
        }

        dc.Pop();
    }

    private static void GetAiPalette(AiToolKind tool, out Brush aura, out Brush dot)
    {
        switch (tool)
        {
            case AiToolKind.Claude:      aura = ClaudeAura;   dot = ClaudeOrange; break;
            case AiToolKind.ChatGPT:
            case AiToolKind.Codex:       aura = OpenAiAura;   dot = OpenAiGreen; break;
            case AiToolKind.Antigravity: aura = AgyAura;      dot = AgyGrad; break;
            case AiToolKind.Cursor:      aura = CursorAura;   dot = CursorMid; break;
            case AiToolKind.Windsurf:    aura = WindsurfAura; dot = WindsurfTeal; break;
            case AiToolKind.Trae:        aura = TraeAura;     dot = TraeCoral; break;
            case AiToolKind.Qoder:       aura = QoderAura;    dot = QoderBlue; break;
            case AiToolKind.Gemini:      aura = AgyAura;      dot = GeminiGrad; break;
            case AiToolKind.DeepSeek:    aura = DeepSeekAura; dot = DeepSeekBlue; break;
            case AiToolKind.Kimi:        aura = KimiAura;     dot = KimiCyan; break;
            case AiToolKind.Doubao:      aura = DoubaoAura;    dot = DoubaoScarf; break;
            case AiToolKind.Copilot:     aura = QoderAura;     dot = CopilotBlue; break;
            case AiToolKind.WorkBuddy:   aura = WorkBuddyAura; dot = WorkBuddyDot; break;
            default:                     aura = AiAura;        dot = AiViolet; break;
        }
    }

    private static void DrawAiBrandGlyph(DrawingContext dc, double t, AiToolKind tool)
    {
        double gentleRock = Math.Sin(t * 2.2) * 5.5;
        switch (tool)
        {
            case AiToolKind.Claude:
            {
                dc.PushTransform(new RotateTransform((t * 26.0) % 360.0));
                dc.DrawGeometry(ClaudeOrange, null, ClaudeStar);
                dc.Pop();
                break;
            }
            case AiToolKind.ChatGPT:
            {
                dc.DrawEllipse(OpenAiGreen, BadgeRimPen, new Point(0, 0), 12.2, 12.2);
                dc.PushTransform(new RotateTransform((t * 16.0) % 360.0));
                for (int i = 0; i < 6; ++i)
                {
                    dc.PushTransform(new RotateTransform(i * 60.0));
                    dc.DrawEllipse(null, BadgeThinWhitePen, new Point(0, -4.1), 4.0, 2.7);
                    dc.Pop();
                }
                dc.DrawEllipse(OpenAiGreen, null, new Point(0, 0), 2.1, 2.1);
                dc.Pop();
                break;
            }
            case AiToolKind.Codex:
            {
                dc.PushTransform(new RotateTransform(gentleRock * 0.6));
                dc.DrawRoundedRectangle(OpenAiGreen, BadgeRimPen, new Rect(-11.8, -11.0, 23.6, 22.0), 6.2, 6.2);
                // Crisp terminal prompt ">_"
                dc.DrawLine(BadgeWhitePen, new Point(-6.2, -3.8), new Point(-1.4, 0.2));
                dc.DrawLine(BadgeWhitePen, new Point(-1.4, 0.2), new Point(-6.2, 4.2));
                dc.DrawLine(BadgeWhitePen, new Point(1.0, 4.4), new Point(6.8, 4.4));
                dc.Pop();
                break;
            }
            case AiToolKind.Antigravity:
            {
                dc.PushTransform(new RotateTransform(gentleRock * 0.5));
                dc.DrawEllipse(AgyGrad, BadgeRimPen, new Point(0, 0), 12.2, 12.2);
                // Tilted anti-gravity orbital halo + upward "A" chevron
                dc.PushTransform(new RotateTransform(-22.0));
                dc.DrawEllipse(null, AgyOrbitPen, new Point(0, 1.5), 10.2, 3.4);
                dc.Pop();
                dc.DrawGeometry(BadgeWhite, null, AgyChevron);
                dc.Pop();
                break;
            }
            case AiToolKind.Cursor:
            {
                dc.PushTransform(new RotateTransform(gentleRock * 0.5));
                dc.DrawRoundedRectangle(CursorDark, BadgeRimPen, new Rect(-11.8, -11.8, 23.6, 23.6), 6.0, 6.0);
                // Iconic Cursor 3D isometric cube
                dc.DrawGeometry(BadgeWhite, null, CursorTopFace);
                dc.DrawGeometry(CursorMid, null, CursorRightFace);
                dc.DrawGeometry(AlphaBrush(160, 96, 108, 128), null, CursorLeftFace);
                dc.Pop();
                break;
            }
            case AiToolKind.Windsurf:
            {
                dc.PushTransform(new RotateTransform(gentleRock * 0.6));
                dc.DrawEllipse(WindsurfTeal, BadgeRimPen, new Point(0, 0), 12.2, 12.2);
                // Triple flowing surf waves
                DrawArcLine(dc, -7.2, -4.0, -1.5, -7.5, 6.8, -3.5, BadgeWhitePen);
                DrawArcLine(dc, -8.2, 0.6, 0.0, -3.0, 7.6, 1.0, BadgeWhitePen);
                DrawArcLine(dc, -6.4, 5.2, 0.5, 2.2, 6.6, 5.2, BadgeThinWhitePen);
                dc.Pop();
                break;
            }
            case AiToolKind.Trae:
            {
                dc.PushTransform(new RotateTransform(gentleRock * 0.5));
                dc.DrawRoundedRectangle(CursorDark, BadgeRimPen, new Rect(-11.8, -11.8, 23.6, 23.6), 6.0, 6.0);
                // Bold crimson geometric T + spark accent
                dc.DrawRoundedRectangle(TraeCoral, null, new Rect(-7.2, -6.4, 14.4, 3.6), 1.5, 1.5);
                dc.DrawRoundedRectangle(TraeCoral, null, new Rect(-1.9, -3.6, 3.8, 10.6), 1.5, 1.5);
                dc.DrawEllipse(BadgeWhite, null, new Point(5.8, 4.4), 2.1, 2.1);
                dc.Pop();
                break;
            }
            case AiToolKind.Qoder:
            {
                dc.PushTransform(new RotateTransform(gentleRock * 0.5));
                dc.DrawRoundedRectangle(QoderBlue, BadgeRimPen, new Rect(-11.8, -11.8, 23.6, 23.6), 6.2, 6.2);
                // Geometric Q ring + diagonal code tail
                dc.DrawEllipse(null, BadgeWhitePen, new Point(-0.6, -0.6), 5.6, 5.6);
                dc.DrawLine(BadgeWhitePen, new Point(2.4, 2.4), new Point(7.2, 7.2));
                dc.Pop();
                break;
            }
            case AiToolKind.Gemini:
            {
                dc.PushTransform(new RotateTransform(gentleRock * 0.7));
                dc.DrawGeometry(GeminiGrad, null, AiStar4);
                dc.PushTransform(new TranslateTransform(8.8, -8.4));
                dc.DrawGeometry(BadgeWhite, null, MiniStar4);
                dc.Pop();
                dc.Pop();
                break;
            }
            case AiToolKind.DeepSeek:
            {
                dc.PushTransform(new RotateTransform(gentleRock * 0.6));
                dc.DrawEllipse(DeepSeekBlue, BadgeRimPen, new Point(0, 0), 12.4, 12.4);
                // Stylized DeepSeek whale silhouette + eye + spout
                dc.DrawGeometry(BadgeWhite, null, DeepSeekTail);
                dc.DrawGeometry(BadgeWhite, null, DeepSeekWhale);
                dc.DrawEllipse(DeepSeekBlue, null, new Point(3.8, -1.0), 1.35, 1.35);
                dc.DrawEllipse(BadgeWhite, null, new Point(1.2, -8.2), 1.2, 1.2);
                dc.DrawEllipse(BadgeWhite, null, new Point(4.0, -7.8), 0.95, 0.95);
                dc.Pop();
                break;
            }
            case AiToolKind.Kimi:
            {
                dc.PushTransform(new RotateTransform(gentleRock * 0.6));
                dc.DrawEllipse(KimiNavy, BadgeRimPen, new Point(0, 0), 12.2, 12.2);
                dc.DrawGeometry(KimiCyan, null, KimiMoon);
                dc.PushTransform(new TranslateTransform(4.6, -3.4));
                dc.DrawGeometry(BadgeWhite, null, MiniStar4);
                dc.Pop();
                dc.Pop();
                break;
            }
            case AiToolKind.Doubao:
            {
                // Official chibi Doubao girl badge (sky-blue circle + dark-brown bob hair + big eyes + red scarf)
                dc.PushTransform(new RotateTransform(gentleRock * 0.45));
                dc.DrawEllipse(DoubaoSky, BadgeRimPen, new Point(0, 0), 12.2, 12.2);
                dc.DrawEllipse(DoubaoSkin, null, new Point(6.4, 2.0), 2.0, 2.2);
                dc.DrawEllipse(DoubaoSkin, null, new Point(0.0, 1.4), 6.2, 6.8);
                dc.DrawEllipse(DoubaoBlush, null, new Point(-3.5, 3.0), 1.6, 1.0);
                dc.DrawEllipse(DoubaoBlush, null, new Point(3.5, 3.0), 1.6, 1.0);
                dc.DrawGeometry(DoubaoHair, null, DoubaoBobHair);
                dc.DrawEllipse(DoubaoHair, null, new Point(-2.4, 0.8), 1.55, 1.75);
                dc.DrawEllipse(DoubaoHair, null, new Point(2.6, 0.8), 1.55, 1.75);
                dc.DrawEllipse(BadgeWhite, null, new Point(-2.9, 0.2), 0.55, 0.55);
                dc.DrawEllipse(BadgeWhite, null, new Point(2.1, 0.2), 0.55, 0.55);
                DrawArcLine(dc, -1.6, 4.4, 0.1, 5.4, 1.8, 4.4, DoubaoSmilePen);
                dc.DrawGeometry(DoubaoScarf, null, DoubaoScarfGeo);
                dc.Pop();
                break;
            }
            case AiToolKind.Copilot:
            {
                dc.PushTransform(new RotateTransform(gentleRock * 0.5));
                dc.DrawEllipse(CopilotBlue, BadgeRimPen, new Point(0, 0), 12.2, 12.2);
                // Iconic aviator goggles visor + twin glowing lenses
                dc.DrawRoundedRectangle(CursorDark, BadgeThinWhitePen, new Rect(-8.4, -3.8, 16.8, 8.2), 4.0, 4.0);
                dc.DrawRoundedRectangle(CopilotMint, null, new Rect(-5.8, -1.6, 4.2, 3.8), 1.6, 1.6);
                dc.DrawRoundedRectangle(CopilotMint, null, new Rect(1.6, -1.6, 4.2, 3.8), 1.6, 1.6);
                dc.Pop();
                break;
            }
            case AiToolKind.WorkBuddy:
            {
                // Official Tencent WorkBuddy badge: emerald-to-mint rounded square + tilted white buddy head + emerald visor + twin pill eyes
                dc.PushTransform(new RotateTransform(gentleRock * 0.5));
                dc.DrawRoundedRectangle(WorkBuddyGrad, BadgeRimPen, new Rect(-11.8, -11.8, 23.6, 23.6), 6.2, 6.2);
                dc.PushTransform(new TranslateTransform(0.4, 1.0));
                dc.PushTransform(new RotateTransform(-16.0));
                dc.DrawGeometry(BadgeWhite, null, WorkBuddyHeadGeo);
                dc.DrawRoundedRectangle(WorkBuddyVisor, null, new Rect(-5.8, -1.6, 11.6, 7.2), 3.4, 3.4);
                dc.DrawRoundedRectangle(BadgeWhite, null, new Rect(-3.6, 0.3, 2.0, 3.5), 1.0, 1.0);
                dc.DrawRoundedRectangle(BadgeWhite, null, new Rect(1.6, 0.3, 2.0, 3.5), 1.0, 1.0);
                dc.Pop();
                dc.Pop();
                dc.Pop();
                break;
            }
            default:
            {
                dc.PushTransform(new RotateTransform((t * 32.0) % 360.0));
                dc.DrawGeometry(AiViolet, null, AiStar4);
                dc.Pop();
                break;
            }
        }
    }

    private static void DrawWorkTie(DrawingContext dc, double intensity)
    {
        dc.PushOpacity(Limit(intensity, 0, 1));
        dc.DrawGeometry(TieFill, TieEdge, TieBlade);
        dc.DrawGeometry(TieFill, TieEdge, TieKnot);
        dc.DrawLine(SpecGlint, new Point(-1.4, 38.0), new Point(-2.2, 46.0));
        dc.Pop();
    }

    // --- 2.5D World-Space Desk & Chest Props (strictly inside visible [75, 381] x [9, 307]) ---

    // 2.5D Retro Cream Mini Speaker with angled cabinet depth, brass knobs & pulsing woofer
    public static void DrawRetroSpeaker(DrawingContext dc, double t, double intensity, double beat)
    {
        if (intensity <= 0.02) return;
        double op = Limit(intensity, 0, 1);
        double bounce = 1.0 + 0.055 * beat * Math.Abs(Math.Sin(t * 8.0));
        double drop = (1.0 - Smooth(op)) * 14.0;
        dc.PushOpacity(op);
        dc.PushTransform(new TranslateTransform(112.0, 206.0 + drop));
        // Soft ground contact shadow
        dc.DrawEllipse(SoftGroundShadow, null, new Point(3.0, 26.0), 22.0, 5.2);
        dc.PushTransform(new ScaleTransform(bounce, 2.0 - bounce));
        // 3D depth side & top bevels
        dc.DrawGeometry(SpeakerSide, SpeakerEdge, SpeakerSideGeo);
        dc.DrawGeometry(SpeakerTop, SpeakerEdge, SpeakerTopGeo);
        // Tiny brass volume knobs on top bezel
        dc.DrawEllipse(SpeakerRing, SpeakerEdge, new Point(-3.0, -23.0), 2.8, 1.4);
        dc.DrawEllipse(SpeakerRing, SpeakerEdge, new Point(6.0, -23.0), 2.8, 1.4);
        // Front cream cabinet
        dc.DrawRoundedRectangle(SpeakerBox, SpeakerEdge, new Rect(-17, -20, 34, 44), 5.5, 5.5);
        dc.DrawRoundedRectangle(SpeakerFace, null, new Rect(-12.5, -15.5, 25, 35), 3.5, 3.5);
        // Tweeter with brass ring
        dc.DrawEllipse(SpeakerRing, null, new Point(0, -8.5), 4.6, 4.6);
        dc.DrawEllipse(SpeakerCone, null, new Point(0, -8.5), 3.0, 3.0);
        // Pulsing concave woofer with golden rim & center dome
        double wr = 9.0 * bounce;
        dc.DrawEllipse(SpeakerRing, null, new Point(0, 7.5), wr + 1.5, wr + 1.5);
        dc.DrawEllipse(SpeakerCone, null, new Point(0, 7.5), wr, wr);
        dc.DrawEllipse(SpeakerCap, null, new Point(0, 7.5), 3.6, 3.6);
        dc.DrawEllipse(SpecularWhite, null, new Point(-1.2, 6.2), 1.2, 1.0);
        dc.Pop();
        DrawFloatingNote(dc, t, 0.15, 108, 174, 0.88, true);
        DrawFloatingNote(dc, t, 0.65, 122, 170, 0.74, false);
        dc.Pop();
    }

    // 2.5D WorkBuddy Porcelain Coffee Mug + Saucer + Latte Heart + Steam
    public static void DrawCoffeeMug(DrawingContext dc, double t, double intensity)
    {
        if (intensity <= 0.02) return;
        double op = Limit(intensity, 0, 1);
        double slide = (1.0 - Smooth(op)) * 12.0;
        dc.PushOpacity(op);
        dc.PushTransform(new TranslateTransform(312.0 + slide, 224.0));
        // Contact shadow & porcelain saucer
        dc.DrawEllipse(SoftGroundShadow, null, new Point(1.0, 16.5), 21.0, 5.5);
        dc.DrawEllipse(MugSaucer, MugEdge, new Point(0, 14.0), 19.5, 5.4);
        dc.DrawEllipse(SoftRimWhite, null, new Point(-4.0, 13.0), 8.0, 1.8);
        // 3D curved handle (outline + cream fill)
        StreamGeometry handle = new StreamGeometry();
        using (StreamGeometryContext g = handle.Open())
        {
            g.BeginFigure(new Point(11.5, -5.5), false, false);
            g.BezierTo(new Point(20.5, -5.5), new Point(20.5, 8.5), new Point(11.0, 8.5), true, true);
        }
        dc.DrawGeometry(null, MugHandleEdge, handle);
        dc.DrawGeometry(null, MugHandlePen, handle);
        // Ceramic mug cylinder
        StreamGeometry mug = new StreamGeometry();
        using (StreamGeometryContext g = mug.Open())
        {
            g.BeginFigure(new Point(-12.5, -10.5), true, true);
            g.LineTo(new Point(12.5, -10.5), true, true);
            g.BezierTo(new Point(12.5, 8.0), new Point(9.5, 14.5), new Point(0, 14.5), true, true);
            g.BezierTo(new Point(-9.5, 14.5), new Point(-12.5, 8.0), new Point(-12.5, -10.5), true, true);
        }
        dc.DrawGeometry(MugBody, MugEdge, mug);
        dc.PushClip(mug);
        dc.DrawRectangle(MugBand, null, new Rect(-13, -1.0, 26, 4.8));
        dc.DrawRoundedRectangle(SpecularWhite, null, new Rect(-9.0, -7.5, 3.2, 16.5), 1.6, 1.6);
        dc.Pop();
        // Thick elliptical rim + rich espresso + latte art heart!
        dc.DrawEllipse(MugBody, MugEdge, new Point(0, -10.5), 12.5, 4.2);
        dc.DrawEllipse(MugCoffee, null, new Point(0, -10.2), 10.6, 3.2);
        dc.PushTransform(new TranslateTransform(0, -10.2));
        dc.DrawGeometry(FangWhite, null, LatteHeart);
        dc.Pop();
        // Rising steam curls
        for (int i = 0; i < 2; ++i)
        {
            double p = (t * 0.55 + i * 0.5) % 1.0;
            double a = Smooth(p / 0.2) * (1.0 - Smooth((p - 0.7) / 0.3));
            double sx = -4.2 + i * 8.4 + Math.Sin(p * Math.PI * 2.0 + i) * 2.6;
            double sy = -16.5 - p * 21.0;
            dc.PushOpacity(a * 0.88);
            StreamGeometry wisp = new StreamGeometry();
            using (StreamGeometryContext g = wisp.Open())
            {
                g.BeginFigure(new Point(sx, sy + 7.5), false, false);
                g.QuadraticBezierTo(new Point(sx + 3.4, sy + 3.8), new Point(sx - 1.2, sy), true, true);
            }
            dc.DrawGeometry(null, SteamPen, wisp);
            dc.Pop();
        }
        dc.Pop();
        dc.Pop();
    }

    // 2.5D Office desk folder + sticky notes on right desk edge
    public static void DrawOfficeDeskProp(DrawingContext dc, double t, double intensity)
    {
        if (intensity <= 0.02) return;
        double op = Limit(intensity, 0, 1);
        double drop = (1.0 - Smooth(op)) * 10.0;
        dc.PushOpacity(op);
        dc.PushTransform(new TranslateTransform(322.0, 224.0 + drop));
        dc.DrawEllipse(DeepGroundShadow, null, new Point(0, 16.0), 22.0, 5.2);
        dc.DrawRoundedRectangle(OfficeFolderBack, OfficeFolderEdge, new Rect(-19.0, -10.5, 14.0, 6.0), 2.0, 2.0);
        dc.DrawRoundedRectangle(OfficeFolderBack, OfficeFolderEdge, new Rect(-19.0, -7.5, 34.0, 22.0), 3.0, 3.0);
        dc.DrawRoundedRectangle(OfficePaper, MugEdge, new Rect(-15.5, -11.0, 27.0, 18.0), 1.5, 1.5);
        dc.DrawLine(PadLinePen, new Point(-12.0, -6.5), new Point(7.5, -6.5));
        dc.DrawLine(PadLinePen, new Point(-12.0, -2.5), new Point(4.0, -2.5));
        dc.DrawRoundedRectangle(OfficeFolderFront, OfficeFolderEdge, new Rect(-18.5, -1.5, 35.0, 17.5), 3.0, 3.0);
        dc.DrawRoundedRectangle(PaintCoral, null, new Rect(11.0, -7.5, 5.5, 4.0), 1.0, 1.0);
        dc.DrawRoundedRectangle(PaintSky, null, new Rect(11.0, -2.0, 5.5, 4.0), 1.0, 1.0);
        dc.Pop();
        dc.Pop();
    }

    // 2.5D Striped Cinema Popcorn Bucket with multi-lobed puffy popcorn clusters
    public static void DrawPopcornBucket(DrawingContext dc, double t, double intensity, double munch, Point carryPaw, bool carrying)
    {
        if (intensity <= 0.02) return;
        double op = Limit(intensity, 0, 1);
        double rise = (1.0 - Smooth(op)) * 22.0;
        dc.PushOpacity(op);
        dc.PushTransform(new TranslateTransform(214.0, 200.0 + rise));
        dc.DrawEllipse(SoftGroundShadow, null, new Point(0, 28.0), 21.0, 4.8);

        // Multi-lobed 3D puffy buttered popcorn heap
        DrawPopcornCluster(dc, -14, -14, 1.00);
        DrawPopcornCluster(dc, -5, -19, 1.12);
        DrawPopcornCluster(dc, 6, -19, 1.08);
        DrawPopcornCluster(dc, 14, -14, 0.98);
        DrawPopcornCluster(dc, -9, -12, 0.96);
        DrawPopcornCluster(dc, 1, -14, 1.08);
        DrawPopcornCluster(dc, 10, -12, 0.94);

        // Cylindrical 2.5D bucket with curved horizontal light-to-shadow shading
        dc.DrawGeometry(BucketCream, BucketEdge, BucketShape);
        dc.PushClip(BucketShape);
        dc.DrawRectangle(BucketRed, null, new Rect(-15, -14, 6.2, 46));
        dc.DrawRectangle(BucketRed, null, new Rect(-3.1, -14, 6.2, 46));
        dc.DrawRectangle(BucketRed, null, new Rect(8.8, -14, 6.2, 46));
        dc.DrawRectangle(BucketShade, null, new Rect(-24, -14, 48, 46));
        dc.Pop();
        dc.DrawGeometry(null, BucketEdge, BucketShape);
        // Thick 3D rim + vintage cream emblem badge
        dc.DrawRoundedRectangle(BucketRim, BucketEdge, new Rect(-22.5, -14.2, 45, 5.6), 2.8, 2.8);
        dc.DrawEllipse(BucketRim, BucketEdge, new Point(0, 8.5), 8.2, 5.4);
        dc.DrawEllipse(BowlAccent, null, new Point(0, 8.5), 3.6, 2.2);
        dc.Pop();

        if (carrying)
        {
            DrawPopcornCluster(dc, carryPaw.X, carryPaw.Y - 4.0, 0.85);
        }

        if (munch > 0.15)
        {
            double mp = (t * 4.5) % 1.0;
            double ma = (1.0 - mp) * munch;
            dc.PushOpacity(ma);
            dc.DrawEllipse(KernelButter, null, new Point(204 - mp * 11, 108 + mp * 8), 2.1, 2.0);
            dc.DrawEllipse(KernelLight, null, new Point(224 + mp * 10, 106 + mp * 9), 1.8, 1.8);
            dc.Pop();
        }
        dc.Pop();
    }

    private static void DrawPopcornCluster(DrawingContext dc, double x, double y, double sc)
    {
        dc.PushTransform(new TranslateTransform(x, y));
        dc.PushTransform(new ScaleTransform(sc, sc));
        dc.DrawEllipse(KernelButter, KernelEdge, new Point(-2.4, 1.2), 4.0, 3.6);
        dc.DrawEllipse(KernelButter, KernelEdge, new Point(2.6, 1.0), 3.8, 3.5);
        dc.DrawEllipse(KernelLight, KernelEdge, new Point(0, -1.6), 4.5, 4.0);
        dc.DrawEllipse(SpecularWhite, null, new Point(-1.4, -2.8), 1.4, 1.0);
        dc.Pop();
        dc.Pop();
    }

    // 2.5D Steaming Rice Bowl with fluffy rice mound, grilled golden fish & two-tone wooden chopsticks
    public static void DrawMealBowl(DrawingContext dc, double t, double intensity)
    {
        if (intensity <= 0.02) return;
        double op = Limit(intensity, 0, 1);
        double bob = Math.Sin(t * 4.8) * 2.2;
        double rise = (1.0 - Smooth(op)) * 20.0;
        dc.PushOpacity(op);
        dc.PushTransform(new TranslateTransform(214.0, 195.0 + rise + bob));
        // Soft shadow + ceramic foot ring
        dc.DrawEllipse(SoftGroundShadow, null, new Point(0, 24.5), 18.0, 4.2);
        dc.DrawGeometry(BowlFoot, BowlEdge, BowlFootGeo);
        // Fluffy steaming white rice mound + grilled golden dried fish!
        dc.DrawGeometry(RiceMoundFill, RiceOutline, RiceMoundGeo);
        dc.DrawEllipse(RiceMoundFill, RiceOutline, new Point(-8, -11), 5.5, 4.2);
        dc.DrawEllipse(RiceMoundFill, RiceOutline, new Point(7, -11.5), 5.8, 4.2);
        dc.DrawEllipse(RiceMoundFill, RiceOutline, new Point(0, -14.5), 6.5, 4.6);
        dc.DrawGeometry(FishGrilled, FishEdge, GrilledFishGeo);
        dc.DrawEllipse(PencilTip, null, new Point(-7.2, -14.2), 1.0, 1.0);
        dc.DrawLine(FishEdge, new Point(-2.5, -16.0), new Point(-1.0, -11.8));
        dc.DrawLine(FishEdge, new Point(1.5, -16.0), new Point(3.0, -11.8));

        // 2.5D ceramic bowl body with terracotta band, fish emblem & glossy highlight
        dc.DrawGeometry(BowlFill, BowlEdge, BowlBody);
        dc.PushClip(BowlBody);
        dc.DrawRectangle(BowlBand, null, new Rect(-26, -3.5, 52, 3.6));
        dc.DrawRoundedRectangle(SpecularWhite, null, new Rect(-16.5, 1.5, 4.5, 13.0), 2.2, 2.2);
        dc.Pop();
        dc.DrawGeometry(null, BowlEdge, BowlBody);
        dc.DrawGeometry(BowlAccent, null, FishEmblem);
        // Curved elliptical front rim lip
        DrawArcLine(dc, -24, -5, 0, -1.5, 24, -5, BowlEdge);

        // Two-tone 3D wooden chopsticks gently tapping
        double tap = Math.Sin(t * 8.0) * 7.5;
        dc.PushTransform(new RotateTransform(-14 + tap, 18, -6));
        dc.DrawLine(ChopstickWood, new Point(14, -18), new Point(35, -31));
        dc.DrawLine(ChopstickTip, new Point(14, -18), new Point(21, -22.2));
        dc.DrawLine(ChopstickWood, new Point(16, -13), new Point(37, -25));
        dc.DrawLine(ChopstickTip, new Point(16, -13), new Point(23, -17.0));
        dc.Pop();

        // Warm steam wisp rising from rice
        double sp = (t * 0.6) % 1.0;
        double sa = Smooth(sp / 0.2) * (1.0 - Smooth((sp - 0.7) / 0.3));
        dc.PushOpacity(sa * 0.85);
        DrawArcLine(dc, -4, -22 - sp * 12, 0, -26 - sp * 12, -3, -30 - sp * 12, SteamPen);
        dc.Pop();

        double sparkle = 0.5 + 0.5 * Math.Sin(t * 6.0);
        dc.PushOpacity(sparkle);
        dc.DrawGeometry(BowlAccent, null, MealSparkGeo);
        dc.Pop();
        dc.Pop();
        dc.Pop();
    }

    // 2.5D Frosted Glass Water Tumbler with ice cubes, lemon slice, fizz bubbles & striped bendy straw
    public static void DrawWaterCup(DrawingContext dc, double t, double intensity)
    {
        if (intensity <= 0.02) return;
        double op = Limit(intensity, 0, 1);
        double bob = Math.Sin(t * 3.8) * 2.2;
        double rise = (1.0 - Smooth(op)) * 20.0;
        dc.PushOpacity(op);
        dc.PushTransform(new TranslateTransform(214.0, 192.0 + rise + bob));
        dc.DrawEllipse(SoftGroundShadow, null, new Point(0, 23.0), 15.0, 4.0);

        // Striped 3D bendy straw
        StreamGeometry straw = new StreamGeometry();
        using (StreamGeometryContext g = straw.Open())
        {
            g.BeginFigure(new Point(2, -10), false, false);
            g.LineTo(new Point(5.5, -26), true, true);
            g.LineTo(new Point(14.5, -29.5), true, true);
        }
        dc.DrawGeometry(null, StrawPen, straw);
        dc.DrawLine(StrawStripe, new Point(3.0, -15), new Point(4.6, -21));
        dc.DrawLine(StrawStripe, new Point(7.5, -26.8), new Point(11.8, -28.4));

        // Translucent frosted glass body
        dc.DrawGeometry(WaterCupGlass, WaterCupEdge, WaterCupBody);
        dc.PushClip(WaterCupBody);
        // Sparkling blue water fill
        dc.DrawGeometry(WaterLiquid, null, WaterFillGeo);
        // Floating lemon slice & translucent ice cubes inside water!
        dc.DrawEllipse(LemonFill, LemonRind, new Point(-5.5, 5.5), 5.2, 4.5);
        dc.PushTransform(new RotateTransform(-14, 4.5, 4.0));
        dc.DrawRoundedRectangle(IceCubeFill, IceCubeEdge, new Rect(0.5, 0.0, 8.0, 7.5), 1.8, 1.8);
        dc.Pop();
        dc.PushTransform(new RotateTransform(18, -1.5, 11.5));
        dc.DrawRoundedRectangle(IceCubeFill, IceCubeEdge, new Rect(-5.0, 8.5, 6.8, 6.4), 1.5, 1.5);
        dc.Pop();
        // Water meniscus surface ellipse
        dc.DrawEllipse(WaterSurface, null, new Point(0, -2.0), 13.6, 3.4);
        // Rising tiny bubbles
        double bp = (t * 0.9) % 1.0;
        dc.DrawEllipse(SpecularWhite, null, new Point(5.0, 14.0 - bp * 13.0), 1.4, 1.4);
        dc.DrawEllipse(SpecularWhite, null, new Point(-2.0, 16.0 - ((bp + 0.5) % 1.0) * 14.0), 1.1, 1.1);
        // Curved vertical glass specular glare strip
        dc.DrawRoundedRectangle(SpecularWhite, null, new Rect(-10.5, -9.5, 3.6, 25.0), 1.8, 1.8);
        dc.Pop();
        dc.DrawGeometry(null, WaterCupEdge, WaterCupBody);
        // Thick 3D elliptical glass rim + base glass refraction
        dc.DrawEllipse(SoftRimWhite, WaterCupEdge, new Point(0, -13.0), 15.0, 3.8);
        dc.DrawEllipse(SoftRimWhite, null, new Point(0, 18.2), 9.5, 2.0);
        dc.Pop();
        dc.Pop();
    }

    // 2.5D Open Spiral Meeting Notepad with metallic rings, stacked pages & detailed 3D pencil
    public static void DrawMeetingNotepad(DrawingContext dc, double t, double intensity)
    {
        if (intensity <= 0.02) return;
        double op = Limit(intensity, 0, 1);
        double rise = (1.0 - Smooth(op)) * 14.0;
        dc.PushOpacity(op);
        dc.PushTransform(new TranslateTransform(214.0, 206.0 + rise));
        // Soft ground shadow
        dc.DrawEllipse(SoftGroundShadow, null, new Point(0, 20.5), 29.0, 5.2);
        // Warm walnut cover board + stacked page thickness edge
        dc.DrawRoundedRectangle(PadCover, MugEdge, new Rect(-26, -13, 52, 32), 4.5, 4.5);
        dc.DrawRoundedRectangle(PadPageEdge, null, new Rect(-23.5, -10.5, 47, 27.5), 2.5, 2.5);
        // Left & right open pages with center crease shading
        dc.DrawRoundedRectangle(PadPaperL, null, new Rect(-23.5, -11.5, 23.5, 25.5), 2.0, 2.0);
        dc.DrawRoundedRectangle(PadPaperR, null, new Rect(0, -11.5, 23.5, 25.5), 2.0, 2.0);
        dc.DrawLine(PadLinePen, new Point(0, -11.5), new Point(0, 14.0));
        // Ruled lines + subtle wavy handwritten notes
        for (int i = 0; i < 3; ++i)
        {
            double ly = -4.5 + i * 6.2;
            dc.DrawLine(PadLinePen, new Point(-19, ly), new Point(-3.5, ly));
            dc.DrawLine(PadLinePen, new Point(3.5, ly), new Point(19, ly));
        }
        DrawArcLine(dc, -18, -5.5, -12, -7.2, -5.5, -5.2, PadNotePen);
        DrawArcLine(dc, -18, 0.8, -11, -0.8, -6.5, 1.0, PadNotePen);
        DrawArcLine(dc, 4.5, -5.5, 11, -7.0, 17, -5.2, PadNotePen);
        // 6 metallic spiral wire rings across top
        for (int i = 0; i < 6; ++i)
        {
            double rx = -19.0 + i * 7.6;
            DrawArcLine(dc, rx - 1.5, -10.5, rx, -16.8, rx + 1.5, -10.5, SpiralRingPen);
        }
        // Detailed 3D yellow pencil with pink eraser, silver ferrule, wood cone & graphite tip
        double px = 4.0 + Math.Sin(t * 6.5) * 7.5;
        double py = 3.5 + Math.Cos(t * 13.0) * 1.4;
        dc.PushTransform(new TranslateTransform(px, py));
        dc.PushTransform(new RotateTransform(-34));
        dc.DrawRoundedRectangle(PencilEraser, MugEdge, new Rect(-2.5, -21.5, 5.0, 4.0), 1.5, 1.5);
        dc.DrawRectangle(PencilFerrule, MugEdge, new Rect(-2.5, -17.8, 5.0, 3.0));
        dc.DrawRectangle(PencilYellow, MugEdge, new Rect(-2.5, -14.8, 5.0, 14.0));
        dc.DrawLine(SpecGlint, new Point(-1.0, -14.0), new Point(-1.0, -1.5));
        dc.DrawGeometry(PencilWood, MugEdge, PencilConeGeo);
        dc.DrawGeometry(PencilTip, null, PencilLeadGeo);
        dc.Pop();
        dc.Pop();
        dc.Pop();
        dc.Pop();
    }

    public static void DrawCodingMotes(DrawingContext dc, double t, double intensity)
    {
        if (intensity <= 0.02) return;
        double op = Limit(intensity, 0, 1) * 0.78;
        dc.PushOpacity(op);
        Geometry[] glyphs = new Geometry[] { CodeGlyph1, CodeGlyph2 };
        double[] anchorsX = new double[] { 126.0, 304.0 };
        for (int i = 0; i < 2; ++i)
        {
            double p = (t * 0.34 + i * 0.52) % 1.0;
            double a = Smooth(p / 0.18) * (1.0 - Smooth((p - 0.74) / 0.26));
            if (a <= 0.02) continue;
            double x = anchorsX[i] + Math.Sin(p * Math.PI * 2.0) * 4.0;
            double y = 176.0 - p * 36.0;
            dc.PushOpacity(a);
            dc.PushTransform(new TranslateTransform(x, y));
            dc.DrawGeometry(null, CodeMoteHalo, glyphs[i]);
            dc.DrawGeometry(CodeMoteFill, null, glyphs[i]);
            dc.Pop();
            dc.Pop();
        }
        dc.Pop();
    }

    // 2.5D Plush Layered Yarn Ball with sphere lighting, overlapping twisted strands & ground shadow
    public static void DrawYarnBall(DrawingContext dc, double x, double y, double rotDeg, double intensity)
    {
        if (intensity <= 0.02) return;
        double op = Limit(intensity, 0, 1);
        dc.PushOpacity(op);

        // Soft ground shadow directly beneath the rolling ball
        double heightLift = Math.Max(0, 232.0 - y);
        double shScale = Math.Max(0.65, 1.0 - heightLift * 0.02);
        dc.DrawEllipse(DeepGroundShadow, null, new Point(x, 241.0), 14.0 * shScale, 4.2 * shScale);

        // Sinuous trailing yarn strand with soft ground shadow + highlight thread
        StreamGeometry tail = new StreamGeometry();
        using (StreamGeometryContext g = tail.Open())
        {
            double dir = x < 214 ? 1.0 : -1.0;
            g.BeginFigure(new Point(x + dir * 10, y + 9), false, false);
            g.BezierTo(
                new Point(x + dir * 24, y + 17),
                new Point(x + dir * 34, y + 3),
                new Point(x + dir * 50, y + 12), true, true);
        }
        dc.DrawGeometry(null, YarnTailShadow, tail);
        dc.DrawGeometry(null, YarnTailPen, tail);
        dc.DrawGeometry(null, YarnTailHighlight, tail);

        dc.PushTransform(new TranslateTransform(x, y));
        dc.PushTransform(new RotateTransform(rotDeg));
        EllipseGeometry ball = new EllipseGeometry(new Point(0, 0), 15.0, 14.5);
        dc.DrawGeometry(YarnSphere, YarnDeepCrevice, ball);
        dc.PushClip(ball);
        // Layered overlapping yarn bundles (crevice shadows -> mid strands -> bright highlights)
        DrawArcLine(dc, -16, -6, 0, -13, 16, -3, YarnDeepCrevice);
        DrawArcLine(dc, -16, -4, 0, -11, 16, -1, YarnHighStrand);
        DrawArcLine(dc, -16, 4, 0, -2, 16, 7, YarnDeepCrevice);
        DrawArcLine(dc, -16, 6, 0, 0, 16, 9, YarnMidStrand);
        DrawArcLine(dc, -10, -16, -2, 0, -12, 16, YarnDeepCrevice);
        DrawArcLine(dc, -8, -16, 0, 0, -10, 16, YarnHighStrand);
        DrawArcLine(dc, 4, -16, 11, 0, 2, 16, YarnDeepCrevice);
        DrawArcLine(dc, 6, -16, 13, 0, 4, 16, YarnHighStrand);
        DrawArcLine(dc, -12, 11, 2, 5, 14, -9, YarnMidStrand);
        dc.DrawEllipse(SoftRimWhite, null, new Point(-4.5, -5.5), 4.5, 2.8);
        dc.Pop();
        dc.DrawGeometry(null, YarnDeepCrevice, ball);
        dc.Pop();
        dc.Pop();
    }

    // 2.5D Artist Wooden Palette + 5 Glossy Paint Dabs + Resting Paintbrush (right desk slot)
    public static void DrawDesignPalette(DrawingContext dc, double t, double intensity)
    {
        if (intensity <= 0.02) return;
        double op = Limit(intensity, 0, 1);
        double slide = (1.0 - Smooth(op)) * 12.0;
        dc.PushOpacity(op);
        dc.PushTransform(new TranslateTransform(314.0 + slide, 224.0));
        // Soft ground contact shadow
        dc.DrawEllipse(SoftGroundShadow, null, new Point(1.0, 12.5), 25.0, 6.2);
        // 3D wooden slab thickness + top face
        dc.DrawGeometry(PaletteSide, PaletteEdge, PaletteSideGeo);
        dc.DrawGeometry(PaletteWood, PaletteEdge, PaletteGeo);
        // Thumb hole
        dc.DrawEllipse(SoftGroundShadow, PaletteEdge, new Point(12.5, 2.5), 3.6, 2.5);
        // 5 glossy 3D paint dabs around the palette rim
        DrawPaintDab(dc, -14.0, -3.5, PaintCoral);
        DrawPaintDab(dc, -8.5, -10.5, PaintAmber);
        DrawPaintDab(dc, 0.5, -12.0, PaintMint);
        DrawPaintDab(dc, 9.5, -10.0, PaintSky);
        DrawPaintDab(dc, -10.5, 4.5, PaintLilac);
        // Resting 2.5D paintbrush diagonally across palette
        double brushWobble = Math.Sin(t * 2.4) * 1.4;
        dc.PushTransform(new RotateTransform(-16.0 + brushWobble, 2, -2));
        dc.DrawRoundedRectangle(BrushWood, PaletteEdge, new Rect(-18.0, -13.0, 29.0, 3.8), 1.8, 1.8);
        dc.DrawRoundedRectangle(BrushFerrule, PaletteEdge, new Rect(10.5, -13.2, 7.5, 4.2), 1.0, 1.0);
        dc.DrawGeometry(PaintCoral, PaletteEdge, BrushTipGeo);
        dc.DrawEllipse(SpecularWhite, null, new Point(23.5, -14.2), 1.6, 0.8);
        dc.Pop();
        dc.Pop();
        dc.Pop();
    }

    private static void DrawPaintDab(DrawingContext dc, double x, double y, Brush fill)
    {
        dc.DrawEllipse(SoftGroundShadow, null, new Point(x + 0.6, y + 1.0), 3.7, 2.6);
        dc.DrawEllipse(fill, null, new Point(x, y), 3.6, 2.5);
        dc.DrawEllipse(SpecularWhite, null, new Point(x - 1.0, y - 0.8), 1.1, 0.7);
    }

    // 2.5D Engineering CAD Blueprint Scroll + Crisp Technical Grid + Translucent Set Square (right desk slot)
    public static void DrawCadBlueprint(DrawingContext dc, double t, double intensity)
    {
        if (intensity <= 0.02) return;
        double op = Limit(intensity, 0, 1);
        double slide = (1.0 - Smooth(op)) * 12.0;
        dc.PushOpacity(op);
        dc.PushTransform(new TranslateTransform(314.0 + slide, 224.0));
        // Soft ground contact shadow
        dc.DrawEllipse(SoftGroundShadow, null, new Point(0, 14.5), 26.0, 6.0);
        // Unrolled blueprint sheet
        dc.DrawGeometry(BlueprintPaper, BlueprintEdge, BlueprintSheetGeo);
        dc.PushClip(BlueprintSheetGeo);
        // Subtle technical grid & mechanical schematic drawing
        for (int i = -18; i <= 16; i += 6)
            dc.DrawLine(BlueprintGridPen, new Point(i, -16), new Point(i + 5, 16));
        for (int j = -8; j <= 10; j += 6)
            dc.DrawLine(BlueprintGridPen, new Point(-24, j), new Point(22, j - 4));
        dc.DrawEllipse(null, BlueprintLinePen, new Point(-2.0, -0.5), 6.2, 5.0);
        dc.DrawEllipse(null, BlueprintLinePen, new Point(-2.0, -0.5), 2.2, 1.8);
        dc.DrawLine(BlueprintLinePen, new Point(-11.0, -0.5), new Point(7.0, -0.5));
        dc.DrawLine(BlueprintLinePen, new Point(-2.0, -7.5), new Point(-2.0, 6.5));
        dc.DrawLine(BlueprintLinePen, new Point(-13.0, 9.5), new Point(12.0, 6.5));
        dc.Pop();
        dc.DrawGeometry(null, BlueprintEdge, BlueprintSheetGeo);
        // Rolled white-backed paper cylinder along left edge
        dc.DrawGeometry(BlueprintBack, BlueprintEdge, BlueprintRollGeo);
        dc.DrawEllipse(BlueprintPaper, BlueprintEdge, new Point(-23.5, -9.5), 2.8, 1.8);
        // Translucent amber drafting set square resting on lower-right corner
        double sqTilt = Math.Sin(t * 2.0) * 0.9;
        dc.PushTransform(new RotateTransform(sqTilt, 10, 10));
        dc.DrawGeometry(SetSquareFill, SetSquareEdge, SetSquareOuter);
        dc.DrawGeometry(BlueprintPaper, SetSquareEdge, SetSquareInner);
        for (int k = 5; k <= 20; k += 3)
            dc.DrawLine(SetSquareEdge, new Point(k, 12.0), new Point(k, 10.2));
        dc.Pop();
        dc.Pop();
        dc.Pop();
    }

    // 2.5D Naughty Push Ceramic Cup with handle, tea interior, specular gleam & dynamic tilt shadow
    public static void DrawPushCup(DrawingContext dc, double x, double y, double tiltDeg, double clinkFlash, double intensity)
    {
        if (intensity <= 0.02) return;
        double op = Limit(intensity, 0, 1);
        dc.PushOpacity(op);
        dc.PushTransform(new TranslateTransform(x, y));
        // Ground contact shadow shifts slightly with tilt
        dc.DrawEllipse(SoftGroundShadow, null, new Point(tiltDeg * 0.25, 15.0), 13.5, 4.0);
        dc.PushTransform(new RotateTransform(tiltDeg, 0, 13));
        // Side ceramic handle
        dc.DrawEllipse(null, PushCupEdge, new Point(10.5, 1.5), 4.8, 6.2);
        // Tapered 2.5D ceramic mug body
        StreamGeometry cup = new StreamGeometry();
        using (StreamGeometryContext g = cup.Open())
        {
            g.BeginFigure(new Point(-10.8, -11), true, true);
            g.LineTo(new Point(10.8, -11), true, true);
            g.LineTo(new Point(9.2, 12.5), true, true);
            g.QuadraticBezierTo(new Point(0, 15.5), new Point(-9.2, 12.5), true, true);
        }
        dc.DrawGeometry(PushCupBody, PushCupEdge, cup);
        dc.PushClip(cup);
        dc.DrawRectangle(PushCupStripe, null, new Rect(-12, -1.5, 24, 5.8));
        dc.DrawRoundedRectangle(SpecularWhite, null, new Rect(-7.8, -8.0, 2.8, 17.0), 1.4, 1.4);
        dc.Pop();
        dc.DrawGeometry(null, PushCupEdge, cup);
        // Thick elliptical rim + warm tea inside
        dc.DrawEllipse(PushCupBody, PushCupEdge, new Point(0, -11), 10.8, 3.4);
        dc.DrawEllipse(PushCupTea, null, new Point(0, -10.8), 8.6, 2.3);
        if (clinkFlash > 0.05)
        {
            dc.PushOpacity(Limit(clinkFlash, 0, 1));
            dc.DrawLine(ClinkPen, new Point(13, -12), new Point(21, -18));
            dc.DrawLine(ClinkPen, new Point(15, -4), new Point(23, -5));
            dc.DrawLine(ClinkPen, new Point(13, 4), new Point(20, 7));
            dc.Pop();
        }
        dc.Pop();
        dc.Pop();
        dc.Pop();
    }

    public static void DrawDustMotes(DrawingContext dc, double t, double focusX, double focusY, double intensity)
    {
        if (intensity <= 0.02) return;
        double op = Limit(intensity, 0, 1);
        dc.PushOpacity(op);
        for (int i = 0; i < 3; ++i)
        {
            double ox = i == 0 ? 0 : (i == 1 ? -22.0 : 18.0);
            double oy = i == 0 ? 0 : (i == 1 ? 12.0 : -9.0);
            double pulse = 0.55 + 0.45 * Math.Sin(t * 2.8 + i * 2.1);
            double r = i == 0 ? 7.5 : 4.8;
            dc.PushOpacity(pulse);
            dc.DrawEllipse(DustGlow, null, new Point(focusX + ox + Math.Sin(t * 1.4 + i) * 3.0, focusY + oy + Math.Cos(t * 1.1 + i) * 2.5), r, r);
            dc.Pop();
        }
        dc.Pop();
    }

    public static void DrawKneadRipples(DrawingContext dc, double x, double y, double press, double intensity)
    {
        if (intensity <= 0.02 || press <= 0.08) return;
        double op = Limit(intensity * press, 0, 1);
        double r = 9.0 + press * 8.5;
        dc.PushOpacity(op * 0.80);
        dc.DrawEllipse(null, KneadRipplePen, new Point(x, y + 4.0), r, r * 0.42);
        dc.Pop();
    }

    private static void DrawArcLine(DrawingContext dc, double x1, double y1, double cx, double cy, double x2, double y2, Pen pen)
    {
        StreamGeometry sg = new StreamGeometry();
        using (StreamGeometryContext g = sg.Open())
        {
            g.BeginFigure(new Point(x1, y1), false, false);
            g.QuadraticBezierTo(new Point(cx, cy), new Point(x2, y2), true, true);
        }
        dc.DrawGeometry(null, pen, sg);
    }
}
