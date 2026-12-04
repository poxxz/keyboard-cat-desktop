using System;
using System.Windows;
using System.Windows.Media;

// Official built-in American Shorthair (美短) silver classic tabby cat.
// Uses a single lazily-compiled, frozen CompiledSkin instance for zero per-frame allocations.
internal static class AmericanShorthairArt
{
    private static readonly CompiledSkin Skin = BuildSkin();

    private static CompiledSkin BuildSkin()
    {
        CatSkinData d = CatSkinData.FromPreset("amshort");
        d.Id = "builtin_amshort";
        d.Name = "美短";
        return new CompiledSkin(d);
    }

    public static void Draw(DrawingContext dc, double t, double gazeX, double gazeY, double blink,
                            Point leftPaw, Point rightPaw, double leftActivity, double rightActivity,
                            Action<DrawingContext> between = null, double pawRaised = -1, CatMood mood = default(CatMood))
    {
        CustomSkinArt.Draw(dc, Skin, t, gazeX, gazeY, blink, leftPaw, rightPaw, leftActivity, rightActivity, pawRaised, between, mood);
    }

    public static void DrawPortrait(DrawingContext dc)
    {
        CustomSkinArt.DrawPortrait(dc, Skin);
    }

    public static PetZone ContainsCat(Point pointer, double time, double gazeX, double gazeY, Point leftPaw, double sleep, double margin = 0)
    {
        return CustomSkinArt.ContainsCat(Skin, pointer, time, gazeX, gazeY, leftPaw, sleep, margin);
    }
}
