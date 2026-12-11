using System;
using System.Windows;
using System.Windows.Media;

// Internal provenance: 17 seasonal Easter egg outfits (headwear, scarves, 2.5D desk props & ambient particles).
// Kept undisclosed in public release notes; see docs/EASTER_EGGS.md for trigger calendar & design records.
public enum HolidayOutfitKind
{
    None,
    SpringFestival,
    MidAutumn,
    Halloween,
    Christmas,
    NewYear,
    DragonBoat,
    Valentines,
    ChildrensDay,
    WinterSolstice,
    LanternFestival,
    Laba,
    AprilFools,
    LaborDay,
    CatDay,
    DoubleNinth,
    NationalDay,
    ProgrammerDay
}

public static partial class CatArt
{
    // --- Shared soft highlights & shadows ---
    private static readonly Brush HolSoftWhite = AlphaBrush(175, 255, 255, 255);
    private static readonly Brush HolGroundShadow = BuildRadial(Color.FromArgb(88, 44, 32, 22), Color.FromArgb(0, 44, 32, 22));

    // --- 1. Spring Festival (春节：醒狮红金帽 + 喜庆红围巾 + 发光红灯笼 + 飘落金元宝/红花瓣) ---
    private static readonly Brush SfRed = Wash(new byte[] { 236, 56, 48 }, new byte[] { 176, 22, 24 }, new Point(0.2, 0.05), new Point(0.85, 0.95));
    private static readonly Brush SfDarkRed = Ink(138, 18, 22);
    private static readonly Brush SfGold = Wash(new byte[] { 255, 228, 114 }, new byte[] { 224, 162, 34 }, new Point(0.2, 0), new Point(0.8, 1));
    private static readonly Brush SfCream = Ink(255, 246, 228);
    private static readonly Pen SfEdge = Stroke(Ink(122, 22, 20), 1.15);
    private static readonly Pen SfGoldPen = Stroke(Ink(246, 198, 72), 1.4);
    private static readonly Brush SfLanternGlow = BuildRadial(Color.FromArgb(145, 255, 196, 84), Color.FromArgb(0, 255, 130, 46));
    private static readonly Geometry SfHatDome = Shape("M -24,-43 C -26,-59 -13,-67 0,-67 C 13,-67 26,-59 24,-43 Q 0,-38 -24,-43 Z");
    private static readonly Geometry SfScarfBody = Shape("M -30,29 Q 0,38 30,29 L 27,38 Q 0,46 -27,38 Z");
    private static readonly Geometry SfScarfTail = Shape("M 10,36 L 22,35 L 26,53 L 13,54 Z");
    private static readonly Geometry SfIngotBase = Shape("M -6.5,-0.5 L 6.5,-0.5 L 4.5,4.2 Q 0,5.6 -4.5,4.2 Z");

    // --- 2. Mid-Autumn (中秋：软萌白兔耳发箍 + 广式月饼 + 飘落桂花) ---
    private static readonly Brush MaBand = Wash(new byte[] { 255, 224, 152 }, new byte[] { 232, 178, 86 }, new Point(0, 0), new Point(1, 0));
    private static readonly Pen MaBandPen = Stroke(MaBand, 3.0);
    private static readonly Brush MaEarWhite = Wash(new byte[] { 255, 253, 248 }, new byte[] { 236, 228, 218 }, new Point(0.2, 0), new Point(0.8, 1));
    private static readonly Brush MaEarPink = Wash(new byte[] { 255, 188, 198 }, new byte[] { 242, 146, 164 }, new Point(0.5, 0), new Point(0.5, 1));
    private static readonly Pen MaEarEdge = Stroke(Ink(172, 154, 142), 1.15);
    private static readonly Brush MaPlate = Wash(new byte[] { 252, 250, 244 }, new byte[] { 222, 214, 202 }, new Point(0.2, 0), new Point(0.85, 1));
    private static readonly Brush MaCakeTop = Wash(new byte[] { 238, 172, 82 }, new byte[] { 192, 114, 42 }, new Point(0.2, 0.1), new Point(0.85, 0.95));
    private static readonly Brush MaCakeSide = Ink(168, 96, 36);
    private static readonly Pen MaCakeEdge = Stroke(Ink(126, 68, 24), 1.1);
    private static readonly Pen MaStampPen = Stroke(Ink(138, 76, 28), 1.0);
    private static readonly Brush MaOsmanthus = Ink(250, 206, 86);
    private static readonly Geometry MaEarL = Shape("M -14,-44 C -23,-58 -22,-75 -13,-76 C -5,-76 -4,-60 -7,-45 Z");
    private static readonly Geometry MaEarLIn = Shape("M -13,-49 C -18,-59 -18,-70 -13,-71 C -9,-71 -8,-60 -10,-49 Z");
    private static readonly Geometry MaEarR = Shape("M 14,-44 C 23,-58 22,-75 13,-76 C 5,-76 4,-60 7,-45 Z");
    private static readonly Geometry MaEarRIn = Shape("M 13,-49 C 18,-59 18,-70 13,-71 C 9,-71 8,-60 10,-49 Z");

    // --- 3. Halloween (万圣节：紫色巫师尖帽 + 发光南瓜灯 + 飞舞小蝙蝠) ---
    private static readonly Brush HwPurple = Wash(new byte[] { 110, 68, 166 }, new byte[] { 58, 30, 98 }, new Point(0.2, 0.1), new Point(0.85, 0.95));
    private static readonly Brush HwBrim = Wash(new byte[] { 86, 50, 134 }, new byte[] { 48, 26, 82 }, new Point(0, 0), new Point(1, 0.8));
    private static readonly Pen HwEdge = Stroke(Ink(34, 18, 60), 1.2);
    private static readonly Brush HwBand = Ink(244, 148, 36);
    private static readonly Brush HwPumpkin = Wash(new byte[] { 255, 154, 48 }, new byte[] { 212, 92, 22 }, new Point(0.25, 0.1), new Point(0.8, 0.95));
    private static readonly Brush HwPumpStem = Ink(76, 122, 54);
    private static readonly Pen HwPumpEdge = Stroke(Ink(142, 62, 18), 1.1);
    private static readonly Brush HwGlow = BuildRadial(Color.FromArgb(145, 255, 198, 66), Color.FromArgb(0, 255, 132, 24));
    private static readonly Brush HwCarve = Ink(255, 232, 114);
    private static readonly Pen HwCarvePen = Stroke(HwCarve, 2.2);
    private static readonly Brush HwBatFill = Ink(54, 34, 78);
    private static readonly Geometry HwBrimGeo = Shape("M -35,-43 Q 0,-34 35,-43 Q 19,-51 0,-51 Q -19,-51 -35,-43 Z");
    private static readonly Geometry HwConeGeo = Shape("M -21,-44 C -17,-59 -7,-70 6,-76 C 14,-73 14,-66 9,-63 C 13,-56 19,-49 21,-44 Q 0,-38 -21,-44 Z");
    private static readonly Geometry HwBandGeo = Shape("M -20,-46 Q 0,-41 20,-46 L 19,-41 Q 0,-36 -19,-41 Z");
    private static readonly Geometry HwBatGeo = Shape("M 0,0 C -3,-4 -8,-4 -10,-1 C -7,0 -6,2 -5,3 C -3,1 -1,2 0,3 C 1,2 3,1 5,3 C 6,2 7,0 10,-1 C 8,-4 3,-4 0,0 Z");

    // --- 4. Christmas (圣诞节：红白毛球圣诞帽 + 红绿小铃铛围巾 + 飘落小雪花) ---
    private static readonly Brush XmRed = Wash(new byte[] { 234, 58, 58 }, new byte[] { 172, 26, 32 }, new Point(0.2, 0.1), new Point(0.85, 0.95));
    private static readonly Brush XmFluff = Wash(new byte[] { 255, 254, 250 }, new byte[] { 232, 226, 218 }, new Point(0.3, 0), new Point(0.8, 1));
    private static readonly Pen XmFluffEdge = Stroke(Ink(192, 182, 170), 1.0);
    private static readonly Brush XmGreen = Ink(46, 134, 78);
    private static readonly Pen XmRedEdge = Stroke(Ink(128, 24, 28), 1.15);
    private static readonly Pen XmSnowPen = Stroke(AlphaBrush(220, 255, 255, 255), 1.45);
    private static readonly Geometry XmConeGeo = Shape("M -23,-44 C -18,-64 -2,-75 16,-71 C 28,-68 33,-57 31,-48 C 24,-53 18,-54 13,-51 C 16,-48 21,-46 22,-44 Q 0,-38 -23,-44 Z");

    // --- 5. New Year (元旦/跨年：香槟金派对帽 + 缤纷彩带) ---
    private static readonly Brush NyGold = Wash(new byte[] { 255, 228, 128 }, new byte[] { 222, 162, 44 }, new Point(0.2, 0), new Point(0.85, 1));
    private static readonly Pen NyEdge = Stroke(Ink(158, 108, 28), 1.15);
    private static readonly Brush NyCoral = Ink(246, 102, 118);
    private static readonly Brush NySky = Ink(78, 178, 246);
    private static readonly Brush NyMint = Ink(86, 204, 152);
    private static readonly Geometry NyHatGeo = Shape("M -15,-43 L 0,-73 L 15,-43 Q 0,-38 -15,-43 Z");

    // --- 6. Dragon Boat (端午：翠绿小粽子发卡 + 2.5D 箬叶粽子 + 飘落竹叶) ---
    private static readonly Brush DbLeaf = Wash(new byte[] { 98, 178, 92 }, new byte[] { 52, 118, 56 }, new Point(0.2, 0.1), new Point(0.85, 0.95));
    private static readonly Brush DbLeafLight = Wash(new byte[] { 132, 206, 116 }, new byte[] { 78, 148, 72 }, new Point(0.15, 0), new Point(0.85, 1));
    private static readonly Pen DbEdge = Stroke(Ink(38, 86, 42), 1.15);
    private static readonly Pen DbStringPen = Stroke(Ink(224, 72, 62), 1.35);
    private static readonly Pen DbVeinPen = Stroke(DbLeafLight, 2.0);
    private static readonly Geometry DbZongziMini = Shape("M 0,-11 C 4,-11 11,1 9,6 C 7,10 -7,10 -9,6 C -11,1 -4,-11 0,-11 Z");
    private static readonly Geometry DbZongziDesk = Shape("M 0,-16 C 6,-16 18,2 15,10 C 12,15 -12,15 -15,10 C -18,2 -6,-16 0,-16 Z");
    private static readonly Geometry DbBambooLeaf = Shape("M -8,0 Q 0,-4.5 8,0 Q 0,4.5 -8,0 Z");

    // --- 7. Valentines / Qixi (七夕/情人节：粉红双爱心头箍 + 玫瑰小花瓶 + 飘舞爱心) ---
    private static readonly Brush VlPink = Wash(new byte[] { 255, 142, 174 }, new byte[] { 232, 82, 124 }, new Point(0.2, 0), new Point(0.85, 1));
    private static readonly Brush VlRose = Wash(new byte[] { 244, 68, 94 }, new byte[] { 176, 26, 54 }, new Point(0.2, 0.1), new Point(0.85, 0.95));
    private static readonly Pen VlWirePen = Stroke(Ink(232, 112, 142), 1.65);
    private static readonly Pen VlRoseEdge = Stroke(Ink(134, 24, 48), 1.05);
    private static readonly Brush VlVase = Wash(new byte[] { 246, 250, 255 }, new byte[] { 202, 222, 242 }, new Point(0.15, 0), new Point(0.85, 1));
    private static readonly Pen VlVaseEdge = Stroke(Ink(142, 168, 196), 1.1);
    private static readonly Pen VlStemPen = Stroke(DbLeaf, 2.2);
    private static readonly Geometry VlHeartGeo = Shape("M 0,5.2 C -6.5,0.2 -7.2,-5.4 -3.2,-6.6 C -1.0,-7.2 0,-4.8 0,-3.6 C 0,-4.8 1.0,-7.2 3.2,-6.6 C 7.2,-5.4 6.5,0.2 0,5.2 Z");

    // --- 8. Children's Day (儿童节：明黄小渔夫帽 + 旋转竹蜻蜓 + 七彩小泡泡) ---
    private static readonly Brush CdYellow = Wash(new byte[] { 255, 232, 92 }, new byte[] { 242, 184, 34 }, new Point(0.2, 0.1), new Point(0.85, 0.95));
    private static readonly Brush CdBrim = Wash(new byte[] { 255, 214, 68 }, new byte[] { 224, 158, 22 }, new Point(0, 0), new Point(1, 0.9));
    private static readonly Pen CdEdge = Stroke(Ink(168, 114, 20), 1.15);
    private static readonly Brush CdProp = Wash(new byte[] { 104, 202, 246 }, new byte[] { 52, 144, 214 }, new Point(0, 0), new Point(1, 0));
    private static readonly Brush CdStem = Ink(246, 134, 72);
    private static readonly Brush CdBubbleFill = AlphaBrush(68, 186, 234, 255);
    private static readonly Pen CdBubbleRim = Stroke(AlphaBrush(175, 132, 206, 255), 1.15);
    private static readonly Geometry CdDomeGeo = Shape("M -21,-44 C -22,-58 -12,-64 0,-64 C 12,-64 22,-58 21,-44 Q 0,-39 -21,-44 Z");
    private static readonly Geometry CdBrimGeo = Shape("M -30,-41 Q 0,-34 30,-41 C 27,-47 18,-48 0,-48 C -18,-48 -27,-47 -30,-41 Z");

    // --- 9. Winter Solstice (冬至：奶油杏护耳暖帽 + 焦糖格纹围巾 + 青花瓷饺子暖碗 + 飘落冬梅) ---
    private static readonly Brush WsCap = Wash(new byte[] { 248, 224, 186 }, new byte[] { 222, 182, 132 }, new Point(0.2, 0.05), new Point(0.85, 0.95));
    private static readonly Brush WsScarf = Wash(new byte[] { 206, 136, 74 }, new byte[] { 154, 88, 42 }, new Point(0.2, 0), new Point(0.85, 1));
    private static readonly Pen WsEdge = Stroke(Ink(126, 76, 38), 1.15);
    private static readonly Pen WsPlaidPen = Stroke(Ink(246, 224, 192), 1.25);
    private static readonly Brush WsPlum = Ink(240, 128, 152);
    private static readonly Brush WsBowlBlue = Ink(58, 108, 174);
    private static readonly Pen WsBowlBluePen = Stroke(WsBowlBlue, 1.3);
    private static readonly Brush WsDumpling = Wash(new byte[] { 255, 250, 236 }, new byte[] { 236, 220, 188 }, new Point(0.2, 0.1), new Point(0.8, 0.95));
    private static readonly Pen WsDumpEdge = Stroke(Ink(172, 142, 102), 1.15);
    private static readonly Pen WsSteamPen = Stroke(AlphaBrush(195, 222, 212, 198), 1.65);
    private static readonly Geometry WsCapDome = Shape("M -23,-43 C -24,-59 -13,-66 0,-66 C 13,-66 24,-59 23,-43 Q 0,-38 -23,-43 Z");
    private static readonly Geometry WsFlapL = Shape("M -17,-44 C -24,-46 -29,-54 -27,-61 C -25,-64 -19,-61 -16,-52 Z");
    private static readonly Geometry WsFlapR = Shape("M 17,-44 C 24,-46 29,-54 27,-61 C 25,-64 19,-61 16,-52 Z");
    private static readonly Geometry WsFlapFurL = Shape("M -18.5,-46 C -23,-48 -26.5,-54 -25,-59 C -23.5,-61 -19.5,-58.5 -17.5,-52 Z");
    private static readonly Geometry WsFlapFurR = Shape("M 18.5,-46 C 23,-48 26.5,-54 25,-59 C 23.5,-61 19.5,-58.5 17.5,-52 Z");
    private static readonly Geometry WsDumplingGeo = Shape("M -8.2,2.5 C -8.6,-4.2 -3.6,-6.8 0,-6.8 C 3.6,-6.8 8.6,-4.2 8.2,2.5 Q 0,5.2 -8.2,2.5 Z");

    // --- 10. Lantern Festival (元宵：红金双宫灯发箍 + 青瓷热汤圆碗 + 升空孔明灯) ---
    private static readonly Brush LfCeladon = Wash(new byte[] { 196, 226, 206 }, new byte[] { 142, 184, 158 }, new Point(0.2, 0), new Point(0.85, 1));
    private static readonly Pen LfCeladonEdge = Stroke(Ink(92, 132, 108), 1.1);
    private static readonly Brush LfBroth = Ink(248, 228, 178);
    private static readonly Brush LfSkyGlow = BuildRadial(Color.FromArgb(145, 255, 206, 98), Color.FromArgb(0, 255, 142, 54));
    private static readonly Brush LfSkyLantern = Wash(new byte[] { 255, 212, 102 }, new byte[] { 236, 114, 42 }, new Point(0.2, 0.1), new Point(0.8, 0.95));
    private static readonly Geometry LfSkyGeo = Shape("M -4.2,-5.0 Q 0,-6.6 4.2,-5.0 L 3.0,3.8 L -3.0,3.8 Z");

    // --- 11. Laba (腊八：枣红罗纹毛线帽 + 暖陶腊八粥碗 + 飘落谷粒) ---
    private static readonly Brush LbKnitRed = Wash(new byte[] { 196, 66, 64 }, new byte[] { 134, 34, 38 }, new Point(0.2, 0.05), new Point(0.85, 0.95));
    private static readonly Pen LbKnitEdge = Stroke(Ink(102, 24, 28), 1.15);
    private static readonly Pen LbRibPen = Stroke(AlphaBrush(120, 248, 186, 172), 1.05);
    private static readonly Brush LbClayBowl = Wash(new byte[] { 188, 122, 78 }, new byte[] { 132, 76, 44 }, new Point(0.2, 0), new Point(0.85, 1));
    private static readonly Pen LbClayEdge = Stroke(Ink(96, 54, 30), 1.15);
    private static readonly Brush LbPorridge = Ink(156, 92, 48);
    private static readonly Brush LbJujube = Ink(198, 46, 42);
    private static readonly Brush LbLotus = Ink(250, 238, 206);
    private static readonly Geometry LbBeanieDome = Shape("M -22,-44 C -22,-59 -12,-66 0,-66 C 12,-66 22,-59 22,-44 Z");
    private static readonly Geometry LbGrainGeo = Shape("M 0,-3.4 Q 2.4,0 0,3.4 Q -2.4,0 0,-3.4 Z");

    // --- 12. April Fools (愚人节：三叉彩球小丑帽 + 惊喜弹簧礼盒 + 飘浮彩色问号) ---
    private static readonly Brush AfViolet = Wash(new byte[] { 142, 102, 224 }, new byte[] { 98, 64, 178 }, new Point(0.2, 0), new Point(0.85, 1));
    private static readonly Pen AfEdge = Stroke(Ink(72, 46, 118), 1.15);
    private static readonly Pen AfSpringPen = Stroke(Ink(142, 148, 158), 1.9);
    private static readonly Pen AfQMarkPen = Stroke(Ink(132, 86, 212), 1.85);
    private static readonly Pen AfQMarkGold = Stroke(Ink(234, 154, 38), 1.85);
    private static readonly Brush AfNoseRed = Wash(new byte[] { 255, 92, 92 }, new byte[] { 206, 22, 34 }, new Point(0.25, 0.15), new Point(0.85, 0.95));
    private static readonly Pen AfNoseEdge = Stroke(Ink(136, 18, 26), 1.15);
    private static readonly Geometry AfHornL = Shape("M -22,-43 C -28,-52 -31,-62 -25,-66 C -19,-68 -13,-57 -9,-44 Z");
    private static readonly Geometry AfHornC = Shape("M -9,-44 C -8,-60 -5,-70 0,-71 C 5,-70 8,-60 9,-44 Z");
    private static readonly Geometry AfHornR = Shape("M 22,-43 C 28,-52 31,-62 25,-66 C 19,-68 13,-57 9,-44 Z");

    // --- 13. Labor Day (劳动节：模范小红花发饰 + 金色小奖杯 + 飘落红花星光) ---
    private static readonly Pen LdRibbonPen = Stroke(Ink(228, 56, 48), 2.5);
    private static readonly Pen LdEdge = Stroke(Ink(148, 34, 32), 1.05);
    private static readonly Geometry LdFourStar = Shape("M 0,-4.4 L 1.2,-1.2 L 4.4,0 L 1.2,1.2 L 0,4.4 L -1.2,1.2 L -4.4,0 L -1.2,-1.2 Z");
    private static readonly Geometry LdTrophyCup = Shape("M -9,-12 L 9,-12 L 7,-1 C 6,5 -6,5 -7,-1 Z");

    // --- 14. Cat Day (猫咪日：小鱼干金皇冠 + 豪华开盖猫罐头 + 飘落小肉垫/小鱼) ---
    private static readonly Pen CtCrownEdge = Stroke(Ink(148, 96, 24), 1.15);
    private static readonly Brush CtTin = Wash(new byte[] { 112, 192, 238 }, new byte[] { 62, 138, 198 }, new Point(0.15, 0), new Point(0.85, 1));
    private static readonly Pen CtTinEdge = Stroke(Ink(46, 98, 146), 1.1);
    private static readonly Brush CtLidSilver = Wash(new byte[] { 236, 242, 248 }, new byte[] { 184, 192, 202 }, new Point(0, 0), new Point(1, 1));
    private static readonly Brush CtTuna = Wash(new byte[] { 244, 168, 142 }, new byte[] { 208, 118, 92 }, new Point(0.2, 0), new Point(0.8, 1));
    private static readonly Geometry CtCrownGeo = Shape("M -18,-43 L -20,-61 L -9,-52 L 0,-64 L 9,-52 L 20,-61 L 18,-43 Q 0,-39 -18,-43 Z");
    private static readonly Geometry CtFishGeo = Shape("M -4.2,0 Q -0.5,-3.0 2.6,0 Q -0.5,3.0 -4.2,0 Z M 2.4,0 L 5.0,-2.2 L 5.0,2.2 Z");

    // --- 15. Double Ninth (重阳：秋日金菊发卡 + 热菊花茶壶与小茶杯 + 飘落红枫银杏) ---
    private static readonly Brush DnAmber = Wash(new byte[] { 255, 214, 92 }, new byte[] { 226, 142, 34 }, new Point(0.2, 0), new Point(0.85, 1));
    private static readonly Brush DnTeapot = Wash(new byte[] { 188, 102, 62 }, new byte[] { 132, 64, 38 }, new Point(0.2, 0.1), new Point(0.85, 0.95));
    private static readonly Pen DnPotEdge = Stroke(Ink(92, 42, 24), 1.15);
    private static readonly Pen DnSpoutPen = Stroke(Ink(92, 42, 24), 4.0);
    private static readonly Brush DnMaple = Ink(222, 84, 48);
    private static readonly Geometry DnMapleGeo = Shape("M 0,-4.5 L 1.6,-1.6 L 4.5,-2.0 L 2.2,0.8 L 3.4,3.8 L 0,2.2 L -3.4,3.8 L -2.2,0.8 L -4.5,-2.0 L -1.6,-1.6 Z");

    // --- 16. National Day (国庆：红金五角星小贝雷帽 + 双层庆典蛋糕 + 绚丽烟花) ---
    private static readonly Brush NdBeret = Wash(new byte[] { 238, 58, 52 }, new byte[] { 172, 22, 28 }, new Point(0.2, 0.05), new Point(0.85, 0.95));
    private static readonly Brush NdCake = Wash(new byte[] { 255, 248, 232 }, new byte[] { 236, 220, 194 }, new Point(0.2, 0), new Point(0.85, 1));
    private static readonly Geometry NdBeretGeo = Shape("M -24,-43 C -27,-56 -14,-66 2,-66 C 18,-66 27,-55 24,-43 Q 0,-38 -24,-43 Z");
    private static readonly Geometry NdStarGeo = Shape("M 0,-5.4 L 1.5,-1.8 L 5.2,-1.6 L 2.3,0.7 L 3.2,4.4 L 0,2.3 L -3.2,4.4 L -2.3,0.7 L -5.2,-1.6 L -1.5,-1.8 Z");

    // --- 17. Programmer Day (1024 程序员节：额前推起式发光像素护目镜 + Debug 小黄鸭 + 0/1 粒子) ---
    private static readonly Brush PgFrame = Ink(42, 48, 58);
    private static readonly Pen PgFrameEdge = Stroke(Ink(24, 28, 36), 1.15);
    private static readonly Brush PgScreen = Wash(new byte[] { 24, 74, 88 }, new byte[] { 14, 42, 56 }, new Point(0, 0), new Point(1, 1));
    private static readonly Brush PgCyan = Ink(54, 236, 198);
    private static readonly Pen PgCyanPen = Stroke(PgCyan, 1.45);
    private static readonly Brush PgDuckYellow = Wash(new byte[] { 255, 226, 72 }, new byte[] { 236, 174, 24 }, new Point(0.25, 0.1), new Point(0.85, 0.95));
    private static readonly Pen PgDuckEdge = Stroke(Ink(168, 114, 18), 1.1);
    private static readonly Brush PgBeakOrange = Ink(244, 118, 38);

    // --- Head & scarf holiday overlay (automatically yields to headphones/beret/hard-hat/visor) ---
    internal static void DrawHolidayHeadOverlay(DrawingContext dc, double t, HolidayOutfitKind kind, bool hatBlocked, bool hasNeckAcc)
    {
        if (kind == HolidayOutfitKind.None) return;

        switch (kind)
        {
            case HolidayOutfitKind.SpringFestival:
                if (!hasNeckAcc) DrawSpringScarf(dc);
                if (!hatBlocked) DrawSpringHat(dc, t);
                break;
            case HolidayOutfitKind.MidAutumn:
                if (!hatBlocked) DrawMidAutumnEars(dc, t);
                break;
            case HolidayOutfitKind.Halloween:
                if (!hatBlocked) DrawHalloweenWizardHat(dc, t);
                break;
            case HolidayOutfitKind.Christmas:
                if (!hasNeckAcc) DrawChristmasScarf(dc, t);
                if (!hatBlocked) DrawChristmasHat(dc, t);
                break;
            case HolidayOutfitKind.NewYear:
                if (!hatBlocked) DrawNewYearPartyHat(dc, t);
                break;
            case HolidayOutfitKind.DragonBoat:
                if (!hatBlocked) DrawDragonBoatClip(dc, t);
                break;
            case HolidayOutfitKind.Valentines:
                if (!hatBlocked) DrawValentinesHeadband(dc, t);
                break;
            case HolidayOutfitKind.ChildrensDay:
                if (!hatBlocked) DrawChildrensDayHat(dc, t);
                break;
            case HolidayOutfitKind.WinterSolstice:
                if (!hasNeckAcc) DrawWinterSolsticeScarf(dc);
                if (!hatBlocked) DrawWinterSolsticeHat(dc, t);
                break;
            case HolidayOutfitKind.LanternFestival:
                if (!hatBlocked) DrawLanternHeadband(dc, t);
                break;
            case HolidayOutfitKind.Laba:
                if (!hatBlocked) DrawLabaBeanie(dc, t);
                break;
            case HolidayOutfitKind.AprilFools:
                if (!hatBlocked) DrawAprilFoolsHat(dc, t);
                DrawAprilFoolsNose(dc, t);
                break;
            case HolidayOutfitKind.LaborDay:
                if (!hatBlocked) DrawLaborDayFlower(dc, t);
                break;
            case HolidayOutfitKind.CatDay:
                if (!hatBlocked) DrawCatDayCrown(dc, t);
                break;
            case HolidayOutfitKind.DoubleNinth:
                if (!hatBlocked) DrawDoubleNinthFlower(dc, t);
                break;
            case HolidayOutfitKind.NationalDay:
                if (!hatBlocked) DrawNationalDayBeret(dc, t);
                break;
            case HolidayOutfitKind.ProgrammerDay:
                if (!hatBlocked) DrawProgrammerGoggles(dc, t);
                break;
        }
    }

    private static void DrawSpringHat(DrawingContext dc, double t)
    {
        dc.PushTransform(new RotateTransform(Math.Sin(t * 1.8) * 1.2, 0, -45));
        dc.DrawGeometry(SfRed, SfEdge, SfHatDome);
        for (int i = -2; i <= 2; ++i)
            dc.DrawEllipse(SfCream, XmFluffEdge, new Point(i * 9.5, -43.5), 6.5, 4.4);
        dc.DrawEllipse(SfGold, SfEdge, new Point(-17.5, -61.5), 5.2, 4.8);
        dc.DrawEllipse(SfGold, SfEdge, new Point(17.5, -61.5), 5.2, 4.8);
        dc.DrawEllipse(SfRed, null, new Point(-17.5, -61.5), 2.5, 2.3);
        dc.DrawEllipse(SfRed, null, new Point(17.5, -61.5), 2.5, 2.3);
        dc.DrawEllipse(SfGold, SfEdge, new Point(0, -55.0), 6.2, 5.6);
        dc.DrawEllipse(SfRed, null, new Point(0, -55.0), 3.4, 3.0);
        dc.DrawEllipse(SfGold, null, new Point(0, -55.0), 1.5, 1.4);
        dc.Pop();
    }

    private static void DrawSpringScarf(DrawingContext dc)
    {
        dc.DrawGeometry(SfRed, SfEdge, SfScarfTail);
        dc.DrawLine(SfGoldPen, new Point(15.5, 53.5), new Point(15.5, 57.5));
        dc.DrawLine(SfGoldPen, new Point(19.5, 53.5), new Point(19.5, 57.5));
        dc.DrawLine(SfGoldPen, new Point(23.5, 53.0), new Point(23.5, 57.0));
        dc.DrawGeometry(SfRed, SfEdge, SfScarfBody);
        dc.DrawLine(SfGoldPen, new Point(-18, 34.5), new Point(18, 34.5));
    }

    private static void DrawMidAutumnEars(DrawingContext dc, double t)
    {
        double sway = Math.Sin(t * 2.2) * 2.4;
        DrawArcLine(dc, -24, -42, 0, -50, 24, -42, MaBandPen);
        dc.PushTransform(new RotateTransform(-4.0 + sway, -12, -45));
        dc.DrawGeometry(MaEarWhite, MaEarEdge, MaEarL);
        dc.DrawGeometry(MaEarPink, null, MaEarLIn);
        dc.Pop();
        dc.PushTransform(new RotateTransform(4.0 - sway, 12, -45));
        dc.DrawGeometry(MaEarWhite, MaEarEdge, MaEarR);
        dc.DrawGeometry(MaEarPink, null, MaEarRIn);
        dc.Pop();
        dc.DrawEllipse(SfGold, MaCakeEdge, new Point(0, -47.0), 4.0, 4.0);
    }

    private static void DrawHalloweenWizardHat(DrawingContext dc, double t)
    {
        dc.PushTransform(new RotateTransform(-4.0 + Math.Sin(t * 1.9) * 1.4, 0, -45));
        dc.DrawGeometry(HwBrim, HwEdge, HwBrimGeo);
        dc.DrawGeometry(HwPurple, HwEdge, HwConeGeo);
        dc.DrawGeometry(HwBand, HwEdge, HwBandGeo);
        dc.DrawRoundedRectangle(SfGold, HwEdge, new Rect(-4.8, -47.5, 9.6, 6.2), 1.4, 1.4);
        dc.DrawRoundedRectangle(HwPurple, null, new Rect(-2.4, -45.8, 4.8, 2.8), 0.7, 0.7);
        dc.DrawEllipse(SfGold, null, new Point(-4.0, -61.0), 2.1, 2.1);
        dc.Pop();
    }

    private static void DrawChristmasHat(DrawingContext dc, double t)
    {
        double bob = Math.Sin(t * 2.4) * 1.6;
        dc.PushTransform(new RotateTransform(3.0 + Math.Sin(t * 1.8) * 1.2, 0, -45));
        dc.DrawGeometry(XmRed, XmRedEdge, XmConeGeo);
        dc.DrawEllipse(HolSoftWhite, null, new Point(-6.5, -59.0), 5.5, 2.4);
        for (int i = -2; i <= 2; ++i)
            dc.DrawEllipse(XmFluff, XmFluffEdge, new Point(i * 9.8, -43.5), 6.8, 4.6);
        dc.DrawEllipse(XmFluff, XmFluffEdge, new Point(31.5, -48.0 + bob), 6.6, 6.6);
        dc.Pop();
    }

    private static void DrawChristmasScarf(DrawingContext dc, double t)
    {
        dc.DrawGeometry(XmRed, XmRedEdge, SfScarfTail);
        dc.DrawRectangle(XmGreen, null, new Rect(13.0, 42.0, 11.5, 3.2));
        dc.DrawGeometry(XmRed, XmRedEdge, SfScarfBody);
        dc.DrawRectangle(XmGreen, null, new Rect(-10.0, 32.5, 5.2, 7.6));
        dc.DrawRectangle(XmGreen, null, new Rect(5.0, 32.5, 5.2, 7.6));
        double jingle = Math.Sin(t * 5.0) * 0.9;
        dc.DrawEllipse(SfGold, SfEdge, new Point(jingle, 41.2), 4.4, 4.4);
        dc.DrawEllipse(HolSoftWhite, null, new Point(-1.4 + jingle, 39.6), 1.3, 1.1);
    }

    private static void DrawNewYearPartyHat(DrawingContext dc, double t)
    {
        dc.PushTransform(new RotateTransform(5.0 + Math.Sin(t * 2.4) * 1.6, 0, -45));
        dc.DrawGeometry(NyGold, NyEdge, NyHatGeo);
        dc.DrawEllipse(NyCoral, null, new Point(-4.2, -52.5), 2.3, 2.3);
        dc.DrawEllipse(NySky, null, new Point(4.8, -51.0), 2.1, 2.1);
        dc.DrawEllipse(NyMint, null, new Point(0.5, -61.5), 2.1, 2.1);
        dc.DrawEllipse(NyCoral, NyEdge, new Point(0, -73.8), 4.2, 4.2);
        dc.DrawEllipse(HolSoftWhite, null, new Point(-1.3, -75.0), 1.4, 1.2);
        dc.Pop();
    }

    private static void DrawDragonBoatClip(DrawingContext dc, double t)
    {
        double rock = Math.Sin(t * 2.4) * 3.0;
        dc.PushTransform(new TranslateTransform(18.0, -49.0));
        dc.PushTransform(new RotateTransform(14.0 + rock));
        dc.DrawGeometry(DbLeaf, DbEdge, DbZongziMini);
        dc.DrawLine(DbStringPen, new Point(-6.2, 0.5), new Point(6.4, 2.4));
        dc.DrawLine(DbStringPen, new Point(-1.0, -9.0), new Point(1.2, 8.2));
        dc.DrawEllipse(SfRed, null, new Point(0.5, 1.2), 2.2, 1.8);
        dc.Pop();
        dc.Pop();
    }

    private static void DrawValentinesHeadband(DrawingContext dc, double t)
    {
        double bounce = Math.Sin(t * 3.4) * 1.5;
        DrawArcLine(dc, -24, -42, 0, -50, 24, -42, VlWirePen);
        dc.DrawLine(VlWirePen, new Point(-12, -46), new Point(-16, -61 + bounce));
        dc.DrawLine(VlWirePen, new Point(12, -46), new Point(16, -61 - bounce));
        dc.PushTransform(new TranslateTransform(-16.5, -65.0 + bounce));
        dc.PushTransform(new RotateTransform(-10));
        dc.DrawGeometry(VlPink, VlRoseEdge, VlHeartGeo);
        dc.Pop();
        dc.Pop();
        dc.PushTransform(new TranslateTransform(16.5, -65.0 - bounce));
        dc.PushTransform(new RotateTransform(10));
        dc.DrawGeometry(VlPink, VlRoseEdge, VlHeartGeo);
        dc.Pop();
        dc.Pop();
    }

    private static void DrawChildrensDayHat(DrawingContext dc, double t)
    {
        dc.PushTransform(new RotateTransform(Math.Sin(t * 2.0) * 1.5, 0, -45));
        dc.DrawGeometry(CdBrim, CdEdge, CdBrimGeo);
        dc.DrawGeometry(CdYellow, CdEdge, CdDomeGeo);
        dc.DrawRoundedRectangle(NyCoral, null, new Rect(-20.5, -48.5, 41.0, 3.6), 1.6, 1.6);
        dc.DrawRoundedRectangle(CdStem, CdEdge, new Rect(-1.6, -74.0, 3.2, 11.0), 1.2, 1.2);
        double spinRx = 4.0 + 13.5 * Math.Abs(Math.Cos(t * 14.0));
        dc.DrawEllipse(CdProp, CdEdge, new Point(0, -74.0), spinRx, 2.7);
        dc.DrawEllipse(CdStem, null, new Point(0, -74.0), 2.3, 2.3);
        dc.Pop();
    }

    private static void DrawWinterSolsticeHat(DrawingContext dc, double t)
    {
        dc.PushTransform(new RotateTransform(Math.Sin(t * 1.7) * 1.1, 0, -45));
        dc.DrawGeometry(WsCap, WsEdge, WsCapDome);
        dc.DrawGeometry(WsCap, WsEdge, WsFlapL);
        dc.DrawGeometry(WsCap, WsEdge, WsFlapR);
        dc.DrawGeometry(XmFluff, XmFluffEdge, WsFlapFurL);
        dc.DrawGeometry(XmFluff, XmFluffEdge, WsFlapFurR);
        dc.DrawEllipse(WsScarf, WsEdge, new Point(-23.2, -57.2), 1.6, 1.6);
        dc.DrawEllipse(WsScarf, WsEdge, new Point(23.2, -57.2), 1.6, 1.6);
        dc.DrawEllipse(XmFluff, XmFluffEdge, new Point(0, -67.5), 5.6, 5.2);
        for (int i = -2; i <= 2; ++i)
            dc.DrawEllipse(XmFluff, XmFluffEdge, new Point(i * 9.0, -43.2), 6.2, 4.1);
        dc.Pop();
    }

    private static void DrawWinterSolsticeScarf(DrawingContext dc)
    {
        dc.DrawGeometry(WsScarf, WsEdge, SfScarfTail);
        dc.DrawLine(WsPlaidPen, new Point(15.5, 53.5), new Point(15.5, 57.5));
        dc.DrawLine(WsPlaidPen, new Point(19.5, 53.5), new Point(19.5, 57.5));
        dc.DrawLine(WsPlaidPen, new Point(23.5, 53.0), new Point(23.5, 57.0));
        dc.DrawGeometry(WsScarf, WsEdge, SfScarfBody);
        dc.DrawLine(WsPlaidPen, new Point(-18, 34.5), new Point(18, 34.5));
        dc.DrawLine(WsPlaidPen, new Point(-8, 32.0), new Point(-8, 40.5));
        dc.DrawLine(WsPlaidPen, new Point(8, 32.0), new Point(8, 40.5));
    }

    private static void DrawLanternHeadband(DrawingContext dc, double t)
    {
        double sway = Math.Sin(t * 2.6) * 3.5;
        DrawArcLine(dc, -24, -42, 0, -50, 24, -42, MaBandPen);
        dc.DrawEllipse(SfGold, SfEdge, new Point(0, -46.8), 2.8, 2.8);
        for (int s = -1; s <= 1; s += 2)
        {
            double lx = s * 19.0;
            dc.DrawLine(SfGoldPen, new Point(lx, -45.5), new Point(lx, -51.5));
            dc.PushTransform(new RotateTransform(sway * s, lx, -51.5));
            dc.DrawEllipse(SfLanternGlow, null, new Point(lx, -58.0), 10.5, 9.5);
            dc.DrawEllipse(SfRed, SfEdge, new Point(lx, -58.5), 6.6, 5.8);
            dc.DrawEllipse(null, SfGoldPen, new Point(lx, -58.5), 3.4, 5.6);
            dc.DrawRoundedRectangle(SfGold, SfEdge, new Rect(lx - 3.6, -65.2, 7.2, 2.2), 0.8, 0.8);
            dc.DrawRoundedRectangle(SfGold, SfEdge, new Rect(lx - 3.6, -53.2, 7.2, 2.2), 0.8, 0.8);
            dc.DrawLine(SfGoldPen, new Point(lx, -65.2), new Point(lx, -69.0));
            dc.Pop();
        }
    }

    private static void DrawLabaBeanie(DrawingContext dc, double t)
    {
        dc.PushTransform(new RotateTransform(Math.Sin(t * 1.6) * 1.0, 0, -45));
        dc.DrawGeometry(LbKnitRed, LbKnitEdge, LbBeanieDome);
        DrawArcLine(dc, -10, -45, -7, -56, 0, -65, LbRibPen);
        DrawArcLine(dc, 10, -45, 7, -56, 0, -65, LbRibPen);
        dc.DrawLine(LbRibPen, new Point(0, -45), new Point(0, -65));
        dc.DrawRoundedRectangle(XmFluff, WsEdge, new Rect(-23.5, -45.8, 47.0, 6.2), 3.0, 3.0);
        dc.DrawEllipse(XmFluff, WsEdge, new Point(0, -67.2), 5.6, 5.2);
        dc.DrawEllipse(HolSoftWhite, null, new Point(-1.6, -68.8), 1.8, 1.4);
        dc.Pop();
    }

    private static void DrawAprilFoolsHat(DrawingContext dc, double t)
    {
        double j1 = Math.Sin(t * 3.8) * 1.5;
        double j2 = Math.Sin(t * 3.8 + 1.4) * 1.5;
        double j3 = Math.Sin(t * 3.8 + 2.8) * 1.5;
        dc.PushTransform(new RotateTransform(Math.Sin(t * 2.1) * 1.6, 0, -45));
        dc.DrawGeometry(NyCoral, AfEdge, AfHornL);
        dc.DrawGeometry(NyMint, AfEdge, AfHornR);
        dc.DrawGeometry(AfViolet, AfEdge, AfHornC);
        dc.DrawRoundedRectangle(SfGold, AfEdge, new Rect(-23.0, -45.5, 46.0, 4.6), 2.2, 2.2);
        dc.DrawEllipse(SfGold, AfEdge, new Point(-26.5, -66.5 + j1), 3.8, 3.8);
        dc.DrawEllipse(SfGold, AfEdge, new Point(0, -72.5 + j2), 4.2, 4.2);
        dc.DrawEllipse(SfGold, AfEdge, new Point(26.5, -66.5 + j3), 3.8, 3.8);
        dc.DrawEllipse(HolSoftWhite, null, new Point(-1.2, -73.8 + j2), 1.3, 1.1);
        dc.Pop();
    }

    private static void DrawAprilFoolsNose(DrawingContext dc, double t)
    {
        double s = 1.0 + 0.04 * Math.Sin(t * 4.2);
        dc.DrawEllipse(HolGroundShadow, null, new Point(0.4, 8.6), 6.2, 4.6);
        dc.DrawEllipse(AfNoseRed, AfNoseEdge, new Point(0, 6.8), 6.2 * s, 5.8 * s);
        dc.DrawEllipse(HolSoftWhite, null, new Point(-2.0, 4.8), 2.0, 1.35);
        dc.DrawEllipse(HolSoftWhite, null, new Point(-0.2, 3.8), 0.7, 0.6);
    }

    private static void DrawLaborDayFlower(DrawingContext dc, double t)
    {
        double rock = Math.Sin(t * 2.2) * 2.5;
        dc.PushTransform(new TranslateTransform(18.0, -49.0));
        dc.PushTransform(new RotateTransform(14.0 + rock));
        dc.DrawLine(LdRibbonPen, new Point(-2.2, 2.0), new Point(-6.2, 13.0));
        dc.DrawLine(LdRibbonPen, new Point(2.2, 2.0), new Point(7.2, 12.2));
        for (int p = 0; p < 5; ++p)
        {
            double ang = p * 72.0 * Math.PI / 180.0;
            dc.DrawEllipse(SfRed, LdEdge, new Point(Math.Sin(ang) * 5.2, -Math.Cos(ang) * 5.2), 4.0, 4.0);
        }
        dc.DrawEllipse(SfGold, LdEdge, new Point(0, 0), 3.2, 3.2);
        dc.DrawEllipse(HolSoftWhite, null, new Point(-1.0, -1.0), 1.0, 0.9);
        dc.Pop();
        dc.Pop();
    }

    private static void DrawCatDayCrown(DrawingContext dc, double t)
    {
        dc.PushTransform(new RotateTransform(Math.Sin(t * 1.9) * 1.4, 0, -44));
        dc.DrawGeometry(SfGold, CtCrownEdge, CtCrownGeo);
        dc.DrawEllipse(SfGold, CtCrownEdge, new Point(-20.0, -61.8), 2.7, 2.7);
        dc.DrawEllipse(SfGold, CtCrownEdge, new Point(0, -64.8), 3.2, 3.2);
        dc.DrawEllipse(SfGold, CtCrownEdge, new Point(20.0, -61.8), 2.7, 2.7);
        dc.DrawEllipse(VlPink, null, new Point(-9.2, -49.5), 2.0, 2.0);
        dc.DrawEllipse(NySky, null, new Point(9.2, -49.5), 2.0, 2.0);
        dc.PushTransform(new TranslateTransform(0, -50.2));
        dc.PushTransform(new ScaleTransform(0.9, 0.9));
        dc.DrawGeometry(NyCoral, CtCrownEdge, CtFishGeo);
        dc.Pop();
        dc.Pop();
        dc.Pop();
    }

    private static void DrawDoubleNinthFlower(DrawingContext dc, double t)
    {
        double rock = Math.Sin(t * 2.0) * 2.2;
        dc.PushTransform(new TranslateTransform(18.0, -49.0));
        dc.PushTransform(new RotateTransform(14.0 + rock));
        dc.DrawEllipse(DbLeaf, DbEdge, new Point(-7.5, 4.5), 4.8, 2.3);
        dc.DrawEllipse(DbLeaf, DbEdge, new Point(6.5, 5.2), 4.5, 2.2);
        for (int p = 0; p < 8; ++p)
        {
            double ang = p * 45.0;
            dc.PushTransform(new RotateTransform(ang));
            dc.DrawEllipse(DnAmber, CdEdge, new Point(0, -5.8), 2.4, 5.0);
            dc.Pop();
        }
        dc.DrawEllipse(SfGold, CdEdge, new Point(0, 0), 3.6, 3.6);
        dc.DrawEllipse(HwBand, null, new Point(0, 0), 1.8, 1.8);
        dc.Pop();
        dc.Pop();
    }

    private static void DrawNationalDayBeret(DrawingContext dc, double t)
    {
        dc.PushTransform(new RotateTransform(6.0 + Math.Sin(t * 1.9) * 1.2, 0, -45));
        dc.DrawGeometry(NdBeret, SfEdge, NdBeretGeo);
        dc.DrawLine(SfEdge, new Point(0, -66), new Point(2.2, -70));
        dc.DrawRoundedRectangle(SfGold, SfEdge, new Rect(-23.5, -45.2, 47.0, 3.8), 1.8, 1.8);
        dc.DrawEllipse(HolSoftWhite, null, new Point(-8.0, -58.5), 6.2, 2.4);
        dc.PushTransform(new TranslateTransform(0, -53.2));
        dc.PushTransform(new ScaleTransform(1.22, 1.22));
        dc.DrawGeometry(SfGold, SfEdge, NdStarGeo);
        dc.Pop();
        dc.Pop();
        dc.Pop();
    }

    private static void DrawProgrammerGoggles(DrawingContext dc, double t)
    {
        double pulse = 0.55 + 0.45 * Math.Sin(t * 5.0);
        dc.DrawRoundedRectangle(PgFrame, PgFrameEdge, new Rect(-23.0, -48.5, 46.0, 4.5), 2.0, 2.0);
        for (int s = -1; s <= 1; s += 2)
        {
            double gx = s * 11.2;
            dc.DrawRoundedRectangle(PgFrame, PgFrameEdge, new Rect(gx - 9.4, -60.5, 18.8, 13.0), 3.6, 3.6);
            dc.DrawRoundedRectangle(PgScreen, null, new Rect(gx - 7.4, -58.5, 14.8, 9.0), 2.2, 2.2);
            dc.DrawRoundedRectangle(PgCyan, null, new Rect(gx - 5.2, -55.8, 5.2, 1.9), 0.7, 0.7);
            dc.PushOpacity(pulse);
            dc.DrawRoundedRectangle(PgCyan, null, new Rect(gx + 1.4, -53.2, 3.8, 1.9), 0.6, 0.6);
            dc.Pop();
            dc.DrawEllipse(HolSoftWhite, null, new Point(gx - 5.2, -57.2), 2.2, 1.0);
        }
        dc.DrawRoundedRectangle(PgFrame, PgFrameEdge, new Rect(-2.6, -55.5, 5.2, 3.2), 1.0, 1.0);
    }

    // --- Ambient falling / floating festival particles around the cat ---
    public static void DrawHolidayAmbientParticles(DrawingContext dc, double t, HolidayOutfitKind kind)
    {
        if (kind == HolidayOutfitKind.None) return;

        double[] laneX = new double[] { 108.0, 146.0, 294.0, 336.0, 128.0, 316.0 };
        for (int i = 0; i < laneX.Length; ++i)
        {
            double speed = (kind == HolidayOutfitKind.Halloween) ? 0.24 : 0.19;
            double p = (t * speed + i * 0.173) % 1.0;
            double alpha = Smooth(p / 0.16) * (1.0 - Smooth((p - 0.78) / 0.22));
            if (alpha <= 0.02) continue;

            bool rise = kind == HolidayOutfitKind.ChildrensDay
                || kind == HolidayOutfitKind.LanternFestival
                || kind == HolidayOutfitKind.AprilFools
                || kind == HolidayOutfitKind.NationalDay;
            double x = laneX[i] + Math.Sin(p * Math.PI * 2.0 + i * 1.7) * 9.0;
            double y = rise ? (212.0 - p * 176.0) : (26.0 + p * 184.0);
            double rot = Math.Sin(t * 2.2 + i * 1.3) * 24.0;

            dc.PushOpacity(alpha * 0.88);
            dc.PushTransform(new TranslateTransform(x, y));

            switch (kind)
            {
                case HolidayOutfitKind.SpringFestival:
                    if (i % 2 == 0)
                    {
                        dc.PushTransform(new RotateTransform(rot * 0.6));
                        dc.DrawEllipse(SfGold, SfEdge, new Point(0, -1.5), 3.4, 2.2);
                        dc.DrawGeometry(SfGold, SfEdge, SfIngotBase);
                        dc.Pop();
                    }
                    else
                    {
                        dc.PushTransform(new RotateTransform(rot));
                        dc.DrawEllipse(SfRed, null, new Point(0, 0), 4.0, 2.3);
                        dc.DrawEllipse(SfGold, null, new Point(0, 0), 1.4, 1.4);
                        dc.Pop();
                    }
                    break;

                case HolidayOutfitKind.MidAutumn:
                    dc.PushTransform(new RotateTransform(rot * 1.2));
                    dc.DrawEllipse(MaOsmanthus, null, new Point(-2.2, 0), 2.0, 1.4);
                    dc.DrawEllipse(MaOsmanthus, null, new Point(2.2, 0), 2.0, 1.4);
                    dc.DrawEllipse(MaOsmanthus, null, new Point(0, -2.2), 1.4, 2.0);
                    dc.DrawEllipse(MaOsmanthus, null, new Point(0, 2.2), 1.4, 2.0);
                    dc.DrawEllipse(SfCream, null, new Point(0, 0), 1.0, 1.0);
                    dc.Pop();
                    break;

                case HolidayOutfitKind.Halloween:
                    if (i % 2 == 0)
                    {
                        double flap = 0.72 + 0.28 * Math.Sin(t * 12.0 + i * 2.0);
                        dc.PushTransform(new ScaleTransform(0.75, 0.75 * flap));
                        dc.DrawGeometry(HwBatFill, null, HwBatGeo);
                        dc.Pop();
                    }
                    else
                    {
                        dc.DrawEllipse(HwBand, null, new Point(0, 0), 2.4, 2.4);
                        dc.DrawEllipse(HwCarve, null, new Point(0, 0), 1.2, 1.2);
                    }
                    break;

                case HolidayOutfitKind.Christmas:
                    dc.PushTransform(new RotateTransform(p * 90.0 + i * 25.0));
                    dc.DrawLine(XmSnowPen, new Point(-4.6, 0), new Point(4.6, 0));
                    dc.DrawLine(XmSnowPen, new Point(-2.3, -4.0), new Point(2.3, 4.0));
                    dc.DrawLine(XmSnowPen, new Point(-2.3, 4.0), new Point(2.3, -4.0));
                    dc.Pop();
                    break;

                case HolidayOutfitKind.NewYear:
                {
                    Brush[] cols = new Brush[] { NyCoral, NySky, NyMint, SfGold };
                    dc.PushTransform(new RotateTransform(p * 180.0 + i * 50.0));
                    dc.DrawRoundedRectangle(cols[i % 4], null, new Rect(-3.2, -1.6, 6.4, 3.2), 1.0, 1.0);
                    dc.Pop();
                    break;
                }

                case HolidayOutfitKind.DragonBoat:
                    dc.PushTransform(new RotateTransform(rot * 1.4));
                    dc.DrawGeometry(DbLeafLight, DbEdge, DbBambooLeaf);
                    dc.Pop();
                    break;

                case HolidayOutfitKind.Valentines:
                    dc.PushTransform(new RotateTransform(rot * 0.7));
                    dc.PushTransform(new ScaleTransform(0.65, 0.65));
                    dc.DrawGeometry(i % 2 == 0 ? VlPink : VlRose, null, VlHeartGeo);
                    dc.Pop();
                    dc.Pop();
                    break;

                case HolidayOutfitKind.ChildrensDay:
                    double r = 3.8 + (i % 3) * 1.5;
                    dc.DrawEllipse(CdBubbleFill, CdBubbleRim, new Point(0, 0), r, r);
                    dc.DrawEllipse(HolSoftWhite, null, new Point(-r * 0.35, -r * 0.35), r * 0.28, r * 0.22);
                    break;

                case HolidayOutfitKind.WinterSolstice:
                    dc.PushTransform(new RotateTransform(rot * 1.1));
                    for (int k = 0; k < 5; ++k)
                    {
                        double a = k * 72.0 * Math.PI / 180.0;
                        dc.DrawEllipse(WsPlum, null, new Point(Math.Sin(a) * 2.5, -Math.Cos(a) * 2.5), 1.8, 1.8);
                    }
                    dc.DrawEllipse(SfGold, null, new Point(0, 0), 1.1, 1.1);
                    dc.Pop();
                    break;

                case HolidayOutfitKind.LanternFestival:
                    dc.DrawEllipse(LfSkyGlow, null, new Point(0, 0), 7.5, 7.5);
                    dc.DrawGeometry(LfSkyLantern, WsEdge, LfSkyGeo);
                    dc.DrawEllipse(SfCream, null, new Point(0, 2.2), 1.4, 1.4);
                    break;

                case HolidayOutfitKind.Laba:
                    dc.PushTransform(new RotateTransform(rot * 1.3));
                    dc.DrawGeometry(i % 2 == 0 ? SfGold : LbJujube, null, LbGrainGeo);
                    dc.Pop();
                    break;

                case HolidayOutfitKind.AprilFools:
                    if (i % 2 == 0)
                    {
                        dc.PushTransform(new RotateTransform(rot * 0.5));
                        Pen qPen = i == 0 ? AfQMarkPen : AfQMarkGold;
                        DrawArcLine(dc, -2.5, -3.5, 0.5, -5.5, 2.6, -2.6, qPen);
                        dc.DrawLine(qPen, new Point(2.4, -2.4), new Point(0, 1.2));
                        dc.DrawEllipse(i == 0 ? AfViolet : HwBand, null, new Point(0, 4.2), 1.25, 1.25);
                        dc.Pop();
                    }
                    else
                    {
                        dc.PushTransform(new RotateTransform(p * 150.0));
                        dc.DrawGeometry(NyMint, null, LdFourStar);
                        dc.Pop();
                    }
                    break;

                case HolidayOutfitKind.LaborDay:
                    dc.PushTransform(new RotateTransform(rot * 1.2));
                    if (i % 2 == 0)
                    {
                        dc.DrawEllipse(SfRed, null, new Point(0, 0), 3.6, 2.3);
                        dc.DrawEllipse(SfGold, null, new Point(0, 0), 1.2, 1.2);
                    }
                    else
                    {
                        dc.DrawGeometry(SfGold, null, LdFourStar);
                    }
                    dc.Pop();
                    break;

                case HolidayOutfitKind.CatDay:
                    dc.PushTransform(new RotateTransform(rot * 0.8));
                    if (i % 2 == 0)
                    {
                        dc.DrawEllipse(VlPink, null, new Point(0, 1.2), 2.6, 2.1);
                        dc.DrawEllipse(VlPink, null, new Point(-2.4, -1.6), 0.95, 1.1);
                        dc.DrawEllipse(VlPink, null, new Point(0, -2.4), 0.95, 1.15);
                        dc.DrawEllipse(VlPink, null, new Point(2.4, -1.6), 0.95, 1.1);
                    }
                    else
                    {
                        dc.DrawGeometry(SfGold, CtCrownEdge, CtFishGeo);
                    }
                    dc.Pop();
                    break;

                case HolidayOutfitKind.DoubleNinth:
                    dc.PushTransform(new RotateTransform(rot * 1.5));
                    dc.DrawGeometry(i % 2 == 0 ? DnMaple : DnAmber, null, DnMapleGeo);
                    dc.Pop();
                    break;

                case HolidayOutfitKind.NationalDay:
                {
                    double burst = 0.65 + 0.55 * Math.Sin(p * Math.PI);
                    dc.PushTransform(new RotateTransform(rot * 0.8));
                    dc.PushTransform(new ScaleTransform(burst, burst));
                    dc.DrawGeometry(i % 2 == 0 ? SfGold : NyCoral, null, NdStarGeo);
                    dc.Pop();
                    dc.Pop();
                    break;
                }

                case HolidayOutfitKind.ProgrammerDay:
                    if (i % 2 == 0)
                        dc.DrawEllipse(null, PgCyanPen, new Point(0, 0), 2.4, 3.6);
                    else
                        dc.DrawLine(PgCyanPen, new Point(0, -3.6), new Point(0, 3.6));
                    break;
            }

            dc.Pop();
            dc.Pop();
        }
    }

    // --- 2.5D Desk-edge holiday prop (drawn on the right desk edge at ~322, 222 when free) ---
    public static void DrawHolidayDeskProp(DrawingContext dc, double t, HolidayOutfitKind kind)
    {
        if (kind == HolidayOutfitKind.None || kind == HolidayOutfitKind.Christmas || kind == HolidayOutfitKind.NewYear || kind == HolidayOutfitKind.ChildrensDay)
            return;

        dc.PushTransform(new TranslateTransform(322.0, 222.0));

        switch (kind)
        {
            case HolidayOutfitKind.SpringFestival:
            {
                double pulse = 0.72 + 0.28 * Math.Sin(t * 3.4);
                dc.DrawEllipse(HolGroundShadow, null, new Point(0, 18.0), 17.0, 4.6);
                dc.PushOpacity(pulse);
                dc.DrawEllipse(SfLanternGlow, null, new Point(0, -1.0), 25.0, 24.0);
                dc.Pop();
                dc.DrawEllipse(SfRed, SfEdge, new Point(0, 0), 14.5, 13.5);
                dc.DrawEllipse(null, SfGoldPen, new Point(0, 0), 8.2, 13.2);
                dc.DrawEllipse(HolSoftWhite, null, new Point(-5.5, -4.5), 3.0, 5.2);
                dc.DrawRoundedRectangle(SfGold, SfEdge, new Rect(-6.5, -15.5, 13.0, 3.6), 1.4, 1.4);
                dc.DrawRoundedRectangle(SfGold, SfEdge, new Rect(-6.5, 11.8, 13.0, 3.6), 1.4, 1.4);
                dc.PushTransform(new RotateTransform(45));
                dc.DrawRoundedRectangle(SfGold, SfEdge, new Rect(-4.4, -4.4, 8.8, 8.8), 1.0, 1.0);
                dc.Pop();
                dc.DrawEllipse(SfDarkRed, null, new Point(0, 0), 2.4, 2.4);
                break;
            }
            case HolidayOutfitKind.MidAutumn:
            {
                dc.DrawEllipse(HolGroundShadow, null, new Point(0, 15.0), 21.0, 5.2);
                dc.DrawEllipse(MaPlate, MaEarEdge, new Point(0, 10.5), 20.5, 6.2);
                dc.DrawEllipse(null, MaEarEdge, new Point(0, 10.2), 14.2, 3.8);
                dc.DrawRoundedRectangle(MaCakeSide, MaCakeEdge, new Rect(-11.8, -1.5, 23.6, 12.2), 5.0, 4.0);
                dc.DrawEllipse(MaCakeTop, MaCakeEdge, new Point(0, -1.2), 12.0, 6.4);
                dc.DrawEllipse(null, MaStampPen, new Point(0, -1.2), 8.2, 4.2);
                dc.DrawLine(MaStampPen, new Point(-4.2, -1.2), new Point(4.2, -1.2));
                dc.DrawLine(MaStampPen, new Point(0, -3.5), new Point(0, 1.1));
                break;
            }
            case HolidayOutfitKind.Halloween:
            {
                double flicker = 0.72 + 0.28 * Math.Sin(t * 7.2);
                dc.DrawEllipse(HolGroundShadow, null, new Point(0, 16.0), 19.0, 5.0);
                dc.PushOpacity(flicker);
                dc.DrawEllipse(HwGlow, null, new Point(0, 2.0), 24.0, 20.0);
                dc.Pop();
                dc.DrawRoundedRectangle(HwPumpStem, HwPumpEdge, new Rect(-2.5, -16.5, 5.2, 7.5), 2.0, 2.0);
                dc.DrawEllipse(HwPumpkin, HwPumpEdge, new Point(-7.2, 2.5), 9.6, 12.0);
                dc.DrawEllipse(HwPumpkin, HwPumpEdge, new Point(7.2, 2.5), 9.6, 12.0);
                dc.DrawEllipse(HwPumpkin, HwPumpEdge, new Point(0, 2.8), 9.0, 12.6);
                dc.PushOpacity(0.85 + 0.15 * flicker);
                dc.DrawEllipse(HwCarve, null, new Point(-5.2, 0.2), 2.6, 2.2);
                dc.DrawEllipse(HwCarve, null, new Point(5.2, 0.2), 2.6, 2.2);
                DrawArcLine(dc, -6.4, 6.4, 0, 10.6, 6.4, 6.4, HwCarvePen);
                dc.Pop();
                break;
            }
            case HolidayOutfitKind.DragonBoat:
            {
                dc.DrawEllipse(HolGroundShadow, null, new Point(0, 16.0), 19.0, 4.8);
                dc.DrawEllipse(MaPlate, MaEarEdge, new Point(0, 12.0), 18.5, 5.2);
                dc.DrawGeometry(DbLeaf, DbEdge, DbZongziDesk);
                dc.DrawLine(DbVeinPen, new Point(-7.0, 3.0), new Point(2.0, -9.0));
                dc.DrawLine(DbStringPen, new Point(-11.5, 2.0), new Point(11.5, 4.8));
                dc.DrawLine(DbStringPen, new Point(-1.5, -13.5), new Point(2.2, 12.5));
                dc.DrawEllipse(SfRed, null, new Point(0.6, 3.4), 2.4, 2.0);
                break;
            }
            case HolidayOutfitKind.Valentines:
            {
                double sway = Math.Sin(t * 2.2) * 2.2;
                dc.DrawEllipse(HolGroundShadow, null, new Point(0, 16.5), 14.0, 4.0);
                dc.PushTransform(new RotateTransform(sway, 0, 10));
                dc.DrawLine(VlStemPen, new Point(0, 8.0), new Point(0, -14.0));
                dc.DrawEllipse(DbLeaf, DbEdge, new Point(5.8, -4.5), 4.6, 2.2);
                dc.DrawEllipse(VlRose, VlRoseEdge, new Point(0, -16.5), 7.6, 6.6);
                dc.DrawEllipse(VlPink, null, new Point(-1.6, -18.0), 3.6, 2.4);
                dc.DrawEllipse(VlRose, VlRoseEdge, new Point(0.6, -16.8), 3.2, 2.6);
                dc.Pop();
                dc.DrawEllipse(VlVase, VlVaseEdge, new Point(0, 8.0), 9.4, 8.8);
                dc.DrawRoundedRectangle(VlVase, VlVaseEdge, new Rect(-4.4, -4.0, 8.8, 7.2), 2.2, 2.2);
                dc.DrawEllipse(HolSoftWhite, null, new Point(-3.4, 7.5), 2.0, 4.2);
                break;
            }
            case HolidayOutfitKind.WinterSolstice:
            {
                DrawHolidayBowlSteam(dc, t, -11.0);
                dc.DrawEllipse(HolGroundShadow, null, new Point(0, 16.5), 19.5, 4.8);
                dc.DrawEllipse(MaPlate, WsBowlBluePen, new Point(0, 8.0), 17.5, 9.2);
                dc.DrawEllipse(LfBroth, WsBowlBluePen, new Point(0, 2.5), 16.2, 5.2);
                dc.PushTransform(new TranslateTransform(-5.2, -1.0));
                dc.PushTransform(new ScaleTransform(0.86, 0.86));
                dc.DrawGeometry(WsDumpling, WsDumpEdge, WsDumplingGeo);
                dc.Pop();
                dc.Pop();
                dc.PushTransform(new TranslateTransform(-7.0, 2.2));
                dc.PushTransform(new ScaleTransform(0.82, 0.82));
                dc.DrawGeometry(WsDumpling, WsDumpEdge, WsDumplingGeo);
                dc.Pop();
                dc.Pop();
                dc.DrawEllipse(MaEarWhite, MaEarEdge, new Point(4.6, -0.3), 4.0, 3.5);
                dc.DrawEllipse(MaEarPink, MaEarEdge, new Point(8.2, 2.5), 3.9, 3.4);
                dc.DrawEllipse(HolSoftWhite, null, new Point(3.5, -1.4), 1.1, 0.85);
                dc.DrawEllipse(HolSoftWhite, null, new Point(7.1, 1.4), 1.05, 0.8);
                dc.DrawEllipse(MaOsmanthus, null, new Point(2.2, 2.6), 1.1, 1.1);
                dc.DrawEllipse(MaOsmanthus, null, new Point(6.6, -1.8), 1.0, 1.0);
                DrawArcLine(dc, -10.5, 11.5, 0, 14.5, 10.5, 11.5, WsBowlBluePen);
                dc.DrawEllipse(WsBowlBlue, null, new Point(-5.5, 10.6), 1.05, 1.05);
                dc.DrawEllipse(WsBowlBlue, null, new Point(0, 11.6), 1.15, 1.15);
                dc.DrawEllipse(WsBowlBlue, null, new Point(5.5, 10.6), 1.05, 1.05);
                break;
            }
            case HolidayOutfitKind.LanternFestival:
            {
                DrawHolidayBowlSteam(dc, t, -11.0);
                dc.DrawEllipse(HolGroundShadow, null, new Point(0, 16.5), 19.0, 4.8);
                dc.DrawEllipse(LfCeladon, LfCeladonEdge, new Point(0, 8.0), 17.2, 9.0);
                dc.DrawEllipse(LfBroth, LfCeladonEdge, new Point(0, 2.5), 15.8, 5.2);
                dc.DrawEllipse(MaEarWhite, MaEarEdge, new Point(-5.6, 2.2), 4.2, 3.6);
                dc.DrawEllipse(MaEarPink, MaEarEdge, new Point(5.6, 2.0), 4.2, 3.6);
                dc.DrawEllipse(SfCream, MaEarEdge, new Point(0, 0.4), 4.4, 3.8);
                dc.DrawEllipse(MaOsmanthus, null, new Point(-2.2, 1.5), 1.3, 1.3);
                dc.DrawEllipse(MaOsmanthus, null, new Point(3.4, -0.5), 1.2, 1.2);
                dc.DrawEllipse(HolSoftWhite, null, new Point(-1.2, -0.8), 1.3, 1.0);
                DrawArcLine(dc, -10.0, 11.0, 0, 13.8, 10.0, 11.0, LfCeladonEdge);
                break;
            }
            case HolidayOutfitKind.Laba:
            {
                DrawHolidayBowlSteam(dc, t, -11.0);
                dc.DrawEllipse(HolGroundShadow, null, new Point(0, 16.5), 19.0, 4.8);
                dc.DrawEllipse(LbClayBowl, LbClayEdge, new Point(0, 8.0), 17.5, 9.2);
                dc.DrawEllipse(LbPorridge, LbClayEdge, new Point(0, 2.4), 16.0, 5.2);
                dc.DrawEllipse(LbJujube, null, new Point(-4.6, 2.0), 3.4, 2.2);
                dc.DrawEllipse(LbJujube, null, new Point(5.0, 2.6), 3.0, 2.0);
                dc.DrawEllipse(LbLotus, null, new Point(0.4, 0.6), 2.6, 2.1);
                dc.DrawEllipse(SfGold, null, new Point(-1.2, 3.8), 1.6, 1.4);
                dc.DrawEllipse(DbLeafLight, null, new Point(4.2, 0.4), 1.5, 1.3);
                DrawArcLine(dc, -9.5, 11.5, 0, 14.0, 9.5, 11.5, LbClayEdge);
                break;
            }
            case HolidayOutfitKind.AprilFools:
            {
                double bob = Math.Sin(t * 5.0) * 1.6;
                dc.DrawEllipse(HolGroundShadow, null, new Point(0, 17.0), 18.0, 4.6);
                dc.DrawRoundedRectangle(NyMint, AfEdge, new Rect(-13.0, 1.0, 26.0, 15.0), 3.0, 3.0);
                dc.DrawRectangle(SfRed, null, new Rect(-2.5, 1.0, 5.0, 15.0));
                dc.PushTransform(new TranslateTransform(-11.0, 1.0));
                dc.PushTransform(new RotateTransform(-26.0));
                dc.DrawRoundedRectangle(NyMint, AfEdge, new Rect(-2.0, -5.0, 24.0, 4.8), 1.8, 1.8);
                dc.Pop();
                dc.Pop();
                dc.DrawLine(AfSpringPen, new Point(0, 1.0), new Point(-3.5, -5.0));
                dc.DrawLine(AfSpringPen, new Point(-3.5, -5.0), new Point(3.5, -9.5));
                dc.DrawLine(AfSpringPen, new Point(3.5, -9.5), new Point(0, -14.5 + bob));
                dc.DrawEllipse(SfGold, AfEdge, new Point(0, -17.5 + bob), 6.2, 6.2);
                dc.DrawEllipse(SfCream, null, new Point(-2.0, -19.5 + bob), 1.8, 1.5);
                break;
            }
            case HolidayOutfitKind.LaborDay:
            {
                dc.DrawEllipse(HolGroundShadow, null, new Point(0, 17.0), 15.5, 4.2);
                dc.DrawRoundedRectangle(LbClayBowl, DnPotEdge, new Rect(-9.0, 10.5, 18.0, 5.8), 1.6, 1.6);
                dc.DrawRoundedRectangle(SfGold, LdEdge, new Rect(-2.8, 3.0, 5.6, 8.2), 1.2, 1.2);
                DrawArcLine(dc, -8.5, -10.0, -14.5, -5.0, -6.5, 0.5, SfGoldPen);
                DrawArcLine(dc, 8.5, -10.0, 14.5, -5.0, 6.5, 0.5, SfGoldPen);
                dc.DrawGeometry(SfGold, LdEdge, LdTrophyCup);
                dc.DrawEllipse(HolSoftWhite, null, new Point(-4.0, -7.2), 2.0, 4.2);
                dc.PushTransform(new TranslateTransform(0, -5.5));
                dc.PushTransform(new ScaleTransform(0.75, 0.75));
                dc.DrawGeometry(SfRed, null, NdStarGeo);
                dc.Pop();
                dc.Pop();
                break;
            }
            case HolidayOutfitKind.CatDay:
            {
                dc.DrawEllipse(HolGroundShadow, null, new Point(0, 17.0), 17.5, 4.6);
                dc.DrawEllipse(CtTin, CtTinEdge, new Point(0, 12.2), 14.5, 4.8);
                dc.DrawRectangle(CtTin, CtTinEdge, new Rect(-14.5, 0.5, 29.0, 11.7));
                dc.DrawEllipse(CtTuna, CtTinEdge, new Point(0, 0.5), 14.5, 4.8);
                dc.PushTransform(new TranslateTransform(11.0, -2.5));
                dc.PushTransform(new RotateTransform(-22.0));
                dc.DrawEllipse(CtLidSilver, CtTinEdge, new Point(0, -4.5), 9.0, 4.0);
                dc.Pop();
                dc.Pop();
                dc.PushTransform(new TranslateTransform(0, 10.2));
                dc.DrawGeometry(SfGold, CtCrownEdge, CtFishGeo);
                dc.Pop();
                break;
            }
            case HolidayOutfitKind.DoubleNinth:
            {
                DrawHolidayBowlSteam(dc, t, -14.0);
                dc.DrawEllipse(HolGroundShadow, null, new Point(0, 16.5), 21.0, 5.0);
                DrawArcLine(dc, 6.0, -3.5, 16.5, -6.0, 10.5, 6.5, DnPotEdge);
                dc.DrawLine(DnSpoutPen, new Point(-11.0, 5.0), new Point(-19.5, -2.5));
                dc.DrawEllipse(DnTeapot, DnPotEdge, new Point(-2.0, 5.5), 12.2, 9.6);
                dc.DrawEllipse(DnTeapot, DnPotEdge, new Point(-2.0, -4.0), 7.2, 3.0);
                dc.DrawEllipse(SfGold, DnPotEdge, new Point(-2.0, -7.2), 2.5, 2.2);
                dc.DrawRoundedRectangle(LfCeladon, LfCeladonEdge, new Rect(10.0, 7.2, 10.5, 8.2), 3.6, 3.6);
                dc.DrawEllipse(LfBroth, LfCeladonEdge, new Point(15.2, 7.6), 5.2, 2.0);
                break;
            }
            case HolidayOutfitKind.NationalDay:
            {
                dc.DrawEllipse(HolGroundShadow, null, new Point(0, 16.5), 19.5, 4.8);
                dc.DrawEllipse(MaPlate, MaEarEdge, new Point(0, 12.0), 18.5, 5.4);
                dc.DrawRoundedRectangle(NdCake, LdEdge, new Rect(-13.5, 2.5, 27.0, 10.0), 4.0, 3.2);
                dc.DrawRoundedRectangle(NdCake, LdEdge, new Rect(-9.5, -5.5, 19.0, 9.0), 3.2, 2.8);
                dc.DrawEllipse(SfRed, LdEdge, new Point(0, -5.5), 9.4, 3.2);
                dc.DrawEllipse(SfRed, null, new Point(-4.2, 3.8), 2.4, 2.2);
                dc.DrawEllipse(SfRed, null, new Point(4.6, 3.5), 2.4, 2.2);
                dc.PushTransform(new TranslateTransform(0, -11.5));
                dc.PushTransform(new ScaleTransform(1.05, 1.05));
                dc.DrawGeometry(SfGold, SfEdge, NdStarGeo);
                dc.Pop();
                dc.Pop();
                break;
            }
            case HolidayOutfitKind.ProgrammerDay:
            {
                double glow = 0.55 + 0.45 * Math.Sin(t * 3.6);
                dc.DrawEllipse(HolGroundShadow, null, new Point(0, 16.5), 15.5, 4.2);
                dc.DrawEllipse(PgDuckYellow, PgDuckEdge, new Point(0, 6.5), 12.2, 9.0);
                dc.DrawEllipse(PgDuckYellow, PgDuckEdge, new Point(-3.5, -6.5), 7.8, 7.2);
                dc.DrawEllipse(PgDuckYellow, PgDuckEdge, new Point(3.0, 6.2), 6.2, 3.8);
                dc.DrawEllipse(PgBeakOrange, PgDuckEdge, new Point(-11.2, -5.5), 4.2, 2.3);
                dc.DrawEllipse(PgFrame, null, new Point(-6.2, -8.5), 1.5, 1.5);
                dc.DrawEllipse(HolSoftWhite, null, new Point(-6.7, -9.0), 0.55, 0.55);
                dc.PushOpacity(glow);
                dc.PushTransform(new TranslateTransform(9.0, -13.0));
                dc.DrawGeometry(PgCyan, null, LdFourStar);
                dc.Pop();
                dc.Pop();
                break;
            }
        }

        dc.Pop();
    }

    private static void DrawHolidayBowlSteam(DrawingContext dc, double t, double topY)
    {
        for (int s = -1; s <= 1; s += 2)
        {
            double drift = Math.Sin(t * 2.2 + s * 1.4) * 2.2;
            DrawArcLine(dc, s * 4.5, topY + 6.0, s * 4.5 + drift, topY, s * 4.5 - drift * 0.5, topY - 7.5, WsSteamPen);
        }
    }
}
