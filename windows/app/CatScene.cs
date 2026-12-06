using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

public enum ContextPreviewKind
{
    None,
    Meal,
    Hydrate,
    Headphones,
    Speaker,
    Popcorn,
    Ai,
    Gaming,
    Design,
    Cad,
    RandomIdle
}

// All positions are expressed on a 480 x 320 drawing surface.
internal sealed class CatScene : FrameworkElement
{
    private sealed class Cap
    {
        public string Label;
        public Point Start;
        public double Time, Angle;
    }

    private sealed class PetParticle
    {
        public bool IsHeart;
        public double X, Y, Vx, Vy, Born, Life, Scale, Rot, Phase;
    }

    private enum IdleAction
    {
        None,
        Sleep,
        HuntBug,
        Groom,
        EarTwitch,
        Yawn,
        SlowBlink,
        StareSpace,
        Knead,
        CatLoaf,
        Stretch,
        PlayYarn,
        PushThing
    }

    private static readonly Point IdleLeft = new Point(192, 233);
    private static readonly Point IdleRight = new Point(229, 233);
    private readonly List<Cap> caps = new List<Cap>();
    private readonly List<PetParticle> petParticles = new List<PetParticle>();
    private readonly Dictionary<int, double> strikes = new Dictionary<int, double>();
    private readonly Dictionary<int, double> highlights = new Dictionary<int, double>();
    private readonly List<int> expired = new List<int>();
    private readonly Queue<double> fastInputs = new Queue<double>();
    private readonly Random random = new Random();
    private Point left = IdleLeft, freeLeft = IdleLeft, right = IdleRight, leftKey, rightKey;
    private Point pointer, lastPointer;
    private Vector mouseOffset, localTravel, monitorPosition;
    private double grip;
    private bool pointerKnown, leftDown, rightDown, clockInitialized;
    private PetZone petZone = PetZone.None;
    private double time, lastKey = -10, leftAt = -10, rightAt = -10;
    private double lastMove = -10, leftClickAt = -10, rightClickAt = -10, lastPet = -10, nextBlink = 2.7;
    private double lastActivity, idleActionStart, idleActionDuration;
    private double nextMicroIdleDelay = 30.0;
    private bool microIdleActive;
    private double gazeX, gazeY, blink, leftActivity, rightActivity;
    private double fastDuration, fastCoolDelay, sweatBlend, angerBlend;
    private double passwordBlend, sleepBlend, crouchBlend;
    private double groomBlend, groomLick, groomWash, groomSide = -1.0, activeGroomSide = -1.0;
    private double earTwitchL, earTwitchR;
    // Extended natural idle blends & animation variables
    private double yawnBlend, slowBlinkBlend, kneadBlend, kneadPhase, loafBlend, stretchBlend, stretchQuiver, pushLeanBlend, headTiltDeg;
    private double dustX = 214, dustY = 58, dustBlend;
    private double yarnX = 160, yarnY = 232, yarnRot, yarnBlend;
    private Point yarnLeftTarget = IdleLeft, yarnRightTarget = IdleRight;
    private double pushCupX = 276, pushCupTilt, pushClink, pushCupBlend;
    private Point pushRightTarget = IdleRight;
    private double kneadPressL, kneadPressR;
    // Real-time PC context & wellness reminder state
    private ActivitySnapshot activitySnap = ActivitySnapshot.Empty;
    private bool musicInteractEnabled = true, videoInteractEnabled = true, appInteractEnabled = true;
    private double musicHeadphonesBlend, musicSpeakerBlend, audioBeatLevel;
    private double videoPopcornBlend, popcornMunchBlend, meetingNotepadBlend;
    private double claudeBlend, workBuddyBlend, aiBlend, codingBlend, meetingBlend, gamingBlend;
    private double creativeDesignBlend, engineeringCadBlend, officeBlend;
    private double mealReminderBlend, hydrateReminderBlend, celebrateBlend;
    private bool mealReminderActive, hydrateReminderActive, breakStretchActive;
    private double reminderUntil = -10, celebrateUntil = -10;
    private Point popcornCarryPaw = IdleRight;
    private bool popcornCarrying;
    private ContextPreviewKind previewKind = ContextPreviewKind.None;
    private AiToolKind activeAiTool = AiToolKind.None, previewAiTool = AiToolKind.Claude;
    private CodingEditorKind activeCodingEditor = CodingEditorKind.None;
    private OfficeAppKind activeOfficeApp = OfficeAppKind.None;
    public HolidayOutfitKind ActiveHolidayOutfit = HolidayOutfitKind.None;
    private double previewUntil = -10;
    private double petSpeed, petVelX, petHandPhase, petRubHold, fastRubDuration, impatientHold;
    private double happyPetBlend, impatientBlend, petNuzzleX, petNuzzleY, nextPetParticleAt;
    private bool allowPetHand = true, dragActive;
    private double dragHoldProgress, dragLiftBlend, dragSwingDeg, dragSwingVel, dragTargetSwing;
    private bool passwordFocused;
    private IdleAction idleAction = IdleAction.None;
    private double bugX = 148, bugY = 82, bugHeading = -1, swatFlash;
    private Point huntLeftTarget = new Point(186, 212), huntRightTarget = new Point(240, 212);
    private Point groomLeftTarget = IdleLeft, groomRightTarget = IdleRight;
    private int huntSwatSide;
    public bool LabelsEnabled = true;
    public bool PasswordModeEnabled = true;
    public int IdleMinutes = 5;
    public int TodayKeyCount, TodayBurstCount;
    private bool inBurstEpisode;
    public CatStyle Cat = CatStyle.Wednesday;
    public CompiledSkin CustomSkin;
    public CompiledSkinV2 CustomSkinV2;
    public KeyboardStyle Keyboard = KeyboardStyle.Classic;
    public MouseStyle Mouse = MouseStyle.Classic;
    public GamepadStyle Gamepad = GamepadStyle.Xbox;
    public GamepadMode GamepadMode = GamepadMode.Auto;
    public const double CanvasWidth = 480, CanvasHeight = 320;
    private const double PetHysteresisMargin = 38.0;
    private static readonly Brush PetHitShieldBrush = CreatePetHitShieldBrush();
    private static Brush CreatePetHitShieldBrush()
    {
        SolidColorBrush b = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0));
        b.Freeze();
        return b;
    }

    public PetZone CurrentPetZone { get { return petZone; } }
    public double LastActivityTime { get { return lastActivity; } }
    public bool IsReminderActive { get { return mealReminderActive || hydrateReminderActive || breakStretchActive; } }
    public bool IsPetHandVisible
    {
        get
        {
            return (dragActive || dragLiftBlend > 0.03) ||
                (allowPetHand && pointerKnown &&
                 (dragHoldProgress > 0.03 || (petZone != PetZone.None && !InPasswordMode)));
        }
    }

    // Returns true when active input, petting, dragging, particles, or lively idle animations benefit from 60fps.
    // Returns false during calm idle sitting/loafing/sleeping so PetWindow can step down to ~28fps and save CPU.
    public bool NeedsHighFrameRate(double now)
    {
        if (dragActive || dragLiftBlend > 0.01 || dragHoldProgress > 0.01) return true;
        if (petZone != PetZone.None || petParticles.Count > 0 || happyPetBlend > 0.02 || impatientBlend > 0.02) return true;
        if (caps.Count > 0 || strikes.Count > 0 || leftActivity > 0.02 || rightActivity > 0.02) return true;
        if (leftDown || rightDown || fastDuration > 0.05 || sweatBlend > 0.02 || angerBlend > 0.02) return true;
        if (now - lastKey < 1.5 || now - lastMove < 1.2 || now - leftClickAt < 0.8 || now - rightClickAt < 0.8 || now - lastPadActivity < 1.5) return true;
        if (idleAction == IdleAction.HuntBug || idleAction == IdleAction.Groom || idleAction == IdleAction.PlayYarn
            || idleAction == IdleAction.PushThing || idleAction == IdleAction.Stretch || idleAction == IdleAction.Knead
            || idleAction == IdleAction.Yawn || idleAction == IdleAction.EarTwitch) return true;
        if (previewKind != ContextPreviewKind.None && now < previewUntil) return true;
        if (IsReminderActive || celebrateBlend > 0.02 || popcornMunchBlend > 0.02 || audioBeatLevel > 0.08) return true;
        return false;
    }

    public void SetDragVisual(bool allowVisualHand, double holdProgress, bool isDragging)
    {
        allowPetHand = allowVisualHand;
        dragHoldProgress = Clamp(holdProgress, 0, 1);
        dragActive = isDragging;
        if (!allowVisualHand && !isDragging)
        {
            petZone = PetZone.None;
            petSpeed = 0;
            fastRubDuration = 0;
        }
    }

    // Feeds horizontal window drag velocity into the scruff-held pendulum sway.
    public void NotifyDragMove(double deltaDipX)
    {
        if (!dragActive) return;
        dragTargetSwing = Clamp(dragTargetSwing - deltaDipX * 0.42, -13.0, 13.0);
    }

    // Triggered by a quick left-click pat on the cat (shorter than long-press drag).
    public void QuickPat(double now)
    {
        if (InPasswordMode || !allowPetHand) return;
        WakeFromIdle(now);
        lastPet = now;
        petRubHold = Math.Max(petRubHold, 0.85);
        impatientHold = 0;
        fastRubDuration = 0;
        Point origin = pointerKnown ? pointer : new Point(214, 92);
        SpawnPetParticle(origin, now, true);
        SpawnPetParticle(new Point(origin.X + random.Next(-18, 19), origin.Y - 8), now, false);
    }

    private void SpawnPetParticle(Point origin, double now, bool forceHeart)
    {
        if (petParticles.Count >= 16) petParticles.RemoveAt(0);
        petParticles.Add(new PetParticle
        {
            IsHeart = forceHeart,
            X = Clamp(origin.X + random.Next(-22, 23), 130, 305),
            Y = Clamp(origin.Y - 10 + random.Next(-14, 10), 28, 210),
            Vx = (random.NextDouble() - 0.5) * 20.0,
            Vy = -(36.0 + random.NextDouble() * 24.0),
            Born = now,
            Life = 0.95 + random.NextDouble() * 0.45,
            Scale = 0.72 + random.NextDouble() * 0.36,
            Rot = (random.NextDouble() - 0.5) * 26.0,
            Phase = random.NextDouble() * Math.PI * 2.0
        });
    }

    // Gamepad mode: the pad state drives the drawing (GamepadArt), the paws
    // grip the controller, and the gaze follows the last pressed button.
    private readonly GamepadState pad = new GamepadState();
    private readonly Dictionary<GamepadButton, double> padDown = new Dictionary<GamepadButton, double>();
    private readonly Dictionary<GamepadButton, double> padUp = new Dictionary<GamepadButton, double>();
    private readonly List<GamepadButton> padExpired = new List<GamepadButton>();
    private static readonly Point PadLeftBase = new Point(190.68, 175.49);
    private static readonly Point PadRightBase = new Point(237.32, 175.49);
    private Point lastPadKey = new Point(214, 200);
    private double lastPadActivity = -10, lastModeSwitch = -10;
    private bool showingGamepad;
    private bool debugForceAnger, debugForceSweat, debugForcePassword;
    private bool debugContextActive;
    private AppContextKind debugContextKind = AppContextKind.None;
    private AiToolKind debugAiTool = AiToolKind.None;
    private CodingEditorKind debugCodingEditor = CodingEditorKind.None;
    private OfficeAppKind debugOfficeApp = OfficeAppKind.None;
    private bool debugForceHeadphones, debugForceSpeaker, debugForcePopcorn;

    private bool InPasswordMode { get { return debugForcePassword || (PasswordModeEnabled && passwordFocused); } }

    public void SetDebugContext(AppContextKind ctx, AiToolKind ai = AiToolKind.None,
                                CodingEditorKind coding = CodingEditorKind.None,
                                OfficeAppKind office = OfficeAppKind.None,
                                bool headphones = false, bool speaker = false, bool popcorn = false)
    {
        debugContextActive = ctx != AppContextKind.None || headphones || speaker || popcorn;
        debugContextKind = ctx;
        debugAiTool = ai;
        debugCodingEditor = coding;
        debugOfficeApp = office;
        debugForceHeadphones = headphones;
        debugForceSpeaker = speaker;
        debugForcePopcorn = popcorn;
        previewKind = ContextPreviewKind.None;
        idleAction = IdleAction.None;
        microIdleActive = false;
        InvalidateVisual();
    }

    public void SetDebugEmotions(bool forceAnger, bool forceSweat, bool forcePassword)
    {
        debugForceAnger = forceAnger;
        debugForceSweat = forceSweat;
        debugForcePassword = forcePassword;
        if (forcePassword)
        {
            caps.Clear();
            strikes.Clear();
            highlights.Clear();
            idleAction = IdleAction.None;
        }
        InvalidateVisual();
    }

    public void ClearDebugOverrides()
    {
        debugContextActive = false;
        debugContextKind = AppContextKind.None;
        debugAiTool = AiToolKind.None;
        debugCodingEditor = CodingEditorKind.None;
        debugOfficeApp = OfficeAppKind.None;
        debugForceHeadphones = false;
        debugForceSpeaker = false;
        debugForcePopcorn = false;
        debugForceAnger = false;
        debugForceSweat = false;
        debugForcePassword = false;
        previewKind = ContextPreviewKind.None;
        ClearReminderPose();
        InvalidateVisual();
    }

    public void ClearLabels() { caps.Clear(); InvalidateVisual(); }

    public void SetPasswordFocused(bool focused)
    {
        if (passwordFocused == focused) return;
        passwordFocused = focused;
        if (InPasswordMode)
        {
            caps.Clear();
            strikes.Clear();
            highlights.Clear();
            idleAction = IdleAction.None;
            fastDuration = 0;
            fastInputs.Clear();
        }
    }

    public void ApplyActivitySnapshot(ActivitySnapshot snap, bool musicOn, bool videoOn, bool appOn)
    {
        activitySnap = snap ?? ActivitySnapshot.Empty;
        musicInteractEnabled = musicOn;
        videoInteractEnabled = videoOn;
        appInteractEnabled = appOn;
    }

    public void TriggerMealReminder(double now, double durationSeconds)
    {
        if (InPasswordMode) return;
        idleAction = IdleAction.None;
        microIdleActive = false;
        hydrateReminderActive = false;
        breakStretchActive = false;
        mealReminderActive = true;
        reminderUntil = now + Math.Max(4.0, durationSeconds);
    }

    public void TriggerBreakReminder(bool drinkWater, double now, double durationSeconds)
    {
        if (InPasswordMode) return;
        idleAction = IdleAction.None;
        microIdleActive = false;
        mealReminderActive = false;
        hydrateReminderActive = drinkWater;
        breakStretchActive = !drinkWater;
        reminderUntil = now + Math.Max(4.0, durationSeconds);
    }

    public void ClearReminderPose()
    {
        mealReminderActive = false;
        hydrateReminderActive = false;
        breakStretchActive = false;
        reminderUntil = -10;
    }

    public void CelebrateReminderAccepted(double now)
    {
        ClearReminderPose();
        celebrateUntil = now + 2.6;
        for (int i = 0; i < 4; ++i)
        {
            SpawnPetParticle(new Point(194 + i * 14, 72 - (i % 2) * 10), now, i % 2 == 0);
        }
    }

    public void StartPreview(ContextPreviewKind kind, double now, AiToolKind aiTool = AiToolKind.Claude)
    {
        previewKind = kind;
        previewAiTool = aiTool;
        previewUntil = now + 8.5;
        if (kind == ContextPreviewKind.RandomIdle)
        {
            ClearReminderPose();
            IdleAction[] showcase = new IdleAction[]
            {
                IdleAction.Yawn, IdleAction.Knead, IdleAction.CatLoaf, IdleAction.Stretch,
                IdleAction.StareSpace, IdleAction.PlayYarn, IdleAction.PushThing, IdleAction.Groom
            };
            IdleAction picked = showcase[random.Next(showcase.Length)];
            if (picked == idleAction) picked = showcase[(Array.IndexOf(showcase, picked) + 1) % showcase.Length];
            idleAction = picked;
            microIdleActive = false;
            idleActionStart = now;
            idleActionDuration = 8.5;
            if (picked == IdleAction.Groom) groomSide = random.Next(2) == 0 ? -1.0 : 1.0;
        }
        else if (kind == ContextPreviewKind.Meal)
        {
            TriggerMealReminder(now, 8.5);
        }
        else if (kind == ContextPreviewKind.Hydrate)
        {
            TriggerBreakReminder(true, now, 8.5);
        }
        else
        {
            ClearReminderPose();
            idleAction = IdleAction.None;
            microIdleActive = false;
        }
    }

    public Point GetHeadCanvasPoint()
    {
        double s = Clamp(sleepBlend, 0, 1);
        double highLeft = Smooth((195 - left.Y) / 45);
        double lean = Smooth((157 - left.X) / 50) * (1 - s) * (1 - highLeft);
        double hx = 214.0 - 36.8 * lean + Clamp(gazeX, -1, 1) * 3.2 * (1 - s) - 2.0 * s;
        double hy = 86.0 + (180.0 - 86.0) * s;
        return new Point(hx, hy - 76.0 * (1 - s) - 42.0 * s);
    }

    private void WakeFromIdle(double now)
    {
        lastActivity = now;
        microIdleActive = false;
        nextMicroIdleDelay = 25.0 + random.NextDouble() * 20.0;
        if (idleAction != IdleAction.None && previewKind != ContextPreviewKind.RandomIdle)
            idleAction = IdleAction.None;
    }

    private void RecordFastInput(double now)
    {
        if (InPasswordMode) return;
        fastInputs.Enqueue(now);
        while (fastInputs.Count > 64) fastInputs.Dequeue();
    }

    public void StartStretchShowcase(double now)
    {
        ClearReminderPose();
        previewKind = ContextPreviewKind.RandomIdle;
        previewUntil = now + 7.2;
        idleAction = IdleAction.Stretch;
        microIdleActive = false;
        idleActionStart = now;
        idleActionDuration = 6.2;
    }

    public void Strike(int vk, double now)
    {
        TodayKeyCount++;
        WakeFromIdle(now);
        if (InPasswordMode)
        {
            if (GamepadMode == GamepadMode.Auto && showingGamepad)
            {
                showingGamepad = false;
                lastModeSwitch = now;
            }
            return;
        }
        if (GamepadMode == GamepadMode.Gamepad) return;
        if (showingGamepad)
        {
            // Auto mode: a key press after 5 s of pad idleness switches back,
            // once the 1.5 s dwell after the last switch has passed.
            if (GamepadMode == GamepadMode.Auto && now - lastPadActivity > 5
                && now - lastModeSwitch > 1.5)
            {
                showingGamepad = false;
                lastModeSwitch = now;
            }
            else return;
        }
        RecordFastInput(now);
        Point target = DeskArt.KeyPoint(vk);
        lastKey = now;
        strikes[vk] = now;
        if (!UsingMouse(now) && (target.X < 218 || (vk == 32 && rightAt > leftAt)))
        {
            leftAt = now;
            leftKey = target;
        }
        else
        {
            rightAt = now;
            rightKey = target;
        }
        if (!LabelsEnabled) return;
        string label = KeyLabels.Get(vk);
        if (label == null) return;
        if (caps.Count >= 9) caps.RemoveAt(0);
        caps.Add(new Cap { Label = label, Time = now,
            Start = new Point(target.X + random.Next(-5, 6), target.Y - 14),
            Angle = random.Next(-7, 8) });
    }

    public void SetGamepadMode(GamepadMode mode)
    {
        GamepadMode = mode;
        if (mode == GamepadMode.Gamepad) showingGamepad = true;
        else if (mode == GamepadMode.Keyboard) showingGamepad = false;
        InvalidateVisual();
    }

    public void GamepadPress(GamepadButton button, double now)
    {
        WakeFromIdle(now);
        lastPadActivity = now;
        if (GamepadMode == GamepadMode.Keyboard) return;
        RecordFastInput(now);
        padDown[button] = now;
        padUp.Remove(button);
        lastPadKey = GamepadArt.ButtonPoint(Gamepad, button);
        if (LabelsEnabled && !InPasswordMode)
        {
            string label = GamepadArt.Label(Gamepad, button);
            if (label != null)
            {
                if (caps.Count >= 9) caps.RemoveAt(0);
                caps.Add(new Cap { Label = label, Time = now,
                    Start = new Point(lastPadKey.X + random.Next(-5, 6), lastPadKey.Y - 14),
                    Angle = random.Next(-7, 8) });
            }
        }
        if (GamepadMode == GamepadMode.Auto && !showingGamepad && now - lastModeSwitch > 1.5)
        {
            showingGamepad = true;
            lastModeSwitch = now;
        }
    }

    public void GamepadRelease(GamepadButton button, double now)
    {
        WakeFromIdle(now);
        lastPadActivity = now;
        if (padDown.ContainsKey(button)) padUp[button] = now;
    }

    public void GamepadStick(bool left, Vector tilt, double now)
    {
        if (tilt.LengthSquared > 0.04) WakeFromIdle(now);
        lastPadActivity = now;
        if (GamepadMode == GamepadMode.Keyboard) return;
        if (tilt.LengthSquared > 1) tilt.Normalize();
        if (left) pad.LeftStick = tilt; else pad.RightStick = tilt;
        if (GamepadMode == GamepadMode.Auto && !showingGamepad && now - lastModeSwitch > 1.5)
        {
            showingGamepad = true;
            lastModeSwitch = now;
        }
    }

    public void GamepadTrigger(bool left, double value, double now)
    {
        if (GamepadMode == GamepadMode.Keyboard) return;
        value = Math.Max(0, Math.Min(1, value));
        if (left) pad.LeftTrigger = value; else pad.RightTrigger = value;
        // The trigger is analog: below the 30/255 threshold it only moves
        // the visual, it does not count as pad activity (spec section 8).
        if (value * 255 < 30) return;
        WakeFromIdle(now);
        lastPadActivity = now;
        if (value > 0 && GamepadMode == GamepadMode.Auto && !showingGamepad
            && now - lastModeSwitch > 1.5)
        {
            showingGamepad = true;
            lastModeSwitch = now;
        }
    }

    private double PadIntensity(GamepadButton button, double now)
    {
        double down;
        if (!padDown.TryGetValue(button, out down)) return 0;
        double up;
        if (padUp.TryGetValue(button, out up))
        {
            double age = now - up;
            if (age >= 0.33) return 0;
            return 1 - Smooth(age / 0.33);
        }
        return Math.Min(1, (now - down) / 0.05);
    }

    private static bool IsLeftPadButton(GamepadStyle style, GamepadButton button)
    {
        return GamepadArt.ButtonPoint(style, button).X < 214;
    }

    public void Pointer(Point p, bool buttonDown, double now)
    {
        Pointer(p, buttonDown, false, now, new Vector(Math.Tanh((p.X - 214) / 600), Math.Tanh((p.Y - 150) / 400)));
    }

    public void Pointer(Point p, bool buttonDown, double now, Vector positionOnMonitor)
    {
        Pointer(p, buttonDown, false, now, positionOnMonitor);
    }

    public void Pointer(Point p, bool physicalLeft, bool physicalRight, double now, Vector positionOnMonitor)
    {
        Vector delta = p - lastPointer;
        double sampleDt = Math.Max(0.012, Math.Min(0.1, now - time));
        if (pointerKnown && delta.LengthSquared > .000001)
        {
            localTravel.X = Clamp(localTravel.X + delta.X * .13, -5.5, 5.5);
            localTravel.Y = Clamp(localTravel.Y + delta.Y * .13, -6, 6);
            MarkMouseActivity(now);
        }
        monitorPosition = positionOnMonitor;

        double hitMargin = (petZone != PetZone.None && !InPasswordMode && !dragActive) ? PetHysteresisMargin : 0.0;
        PetZone zone = allowPetHand
            ? (CustomSkinV2 != null
                ? SkinV2Renderer.ContainsCat(CustomSkinV2, p, time, gazeX, gazeY, left, sleepBlend, hitMargin)
                : (CustomSkin != null
                    ? CustomSkinArt.ContainsCat(CustomSkin, p, time, gazeX, gazeY, left, sleepBlend, hitMargin)
                    : CatArt.ContainsCat(Cat, p, time, gazeX, gazeY, left, sleepBlend, hitMargin)))
            : PetZone.None;

        if (zone != PetZone.None && !InPasswordMode && !dragActive)
        {
            if (petZone == PetZone.None)
            {
                lastPet = now;
                WakeFromIdle(now);
            }
            if (pointerKnown)
            {
                double instSpeed = delta.Length / sampleDt;
                petSpeed = petSpeed * 0.58 + instSpeed * 0.42;
                petVelX = petVelX * 0.55 + (delta.X / sampleDt) * 0.45;
                if (delta.Length > 1.1)
                {
                    petRubHold = 0.48;
                    WakeFromIdle(now);
                }
            }
        }
        else
        {
            petSpeed *= 0.65;
            petVelX *= 0.65;
        }
        petZone = zone;
        pointerKnown = true;
        pointer = lastPointer = p;
        MouseButton(1, physicalLeft, now);
        MouseButton(2, physicalRight, now);
    }

    public void MouseButton(int virtualKey, bool down, double now)
    {
        if (down) WakeFromIdle(now);
        if (GamepadMode == GamepadMode.Gamepad) return;
        if (showingGamepad && down)
        {
            if (GamepadMode == GamepadMode.Auto && now - lastPadActivity > 5
                && now - lastModeSwitch > 1.5)
            {
                showingGamepad = false;
                lastModeSwitch = now;
            }
            else return;
        }
        if (virtualKey == 1)
        {
            if (leftDown == down) return;
            MarkMouseActivity(now);
            leftDown = down;
            if (down) leftClickAt = now;
        }
        else if (virtualKey == 2)
        {
            if (rightDown == down) return;
            MarkMouseActivity(now);
            rightDown = down;
            if (down) rightClickAt = now;
        }
    }

    private void UpdatePetMood(double now, double dt)
    {
        bool activeHover = allowPetHand && petZone != PetZone.None && !InPasswordMode && !dragActive;
        if (!activeHover)
        {
            petSpeed *= Math.Exp(-dt * 9.0);
            petVelX *= Math.Exp(-dt * 9.0);
        }
        petRubHold = Math.Max(0, petRubHold - dt);
        impatientHold = Math.Max(0, impatientHold - dt);

        if (activeHover && petSpeed > 490.0)
        {
            fastRubDuration = Math.Min(3.5, fastRubDuration + dt);
            if (fastRubDuration >= 0.80) impatientHold = 1.65;
        }
        else
        {
            fastRubDuration = Math.Max(0, fastRubDuration - dt * 1.45);
        }

        bool isImpatient = impatientHold > 0.01 && !InPasswordMode;
        bool isRubbing = activeHover && petRubHold > 0.01 && !isImpatient;
        bool isHappy = !InPasswordMode && !isImpatient && (isRubbing || (petRubHold > 0.05 && happyPetBlend > 0.25));

        double targetImpatient = isImpatient ? 1.0 : 0.0;
        double targetHappy = isHappy ? 1.0 : 0.0;
        double moodRate = 1 - Math.Exp(-dt * 7.5);
        impatientBlend += (targetImpatient - impatientBlend) * moodRate;
        happyPetBlend += (targetHappy - happyPetBlend) * moodRate;
        if (impatientBlend < .004 && targetImpatient == 0) impatientBlend = 0;
        if (happyPetBlend < .004 && targetHappy == 0) happyPetBlend = 0;

        double targetNx = isHappy && pointerKnown ? Clamp((pointer.X - 214.0) / 55.0, -1, 1) : 0;
        double targetNy = isHappy && pointerKnown ? Clamp((pointer.Y - 105.0) / 65.0, -1, 1) : 0;
        double nuzzleEase = 1 - Math.Exp(-dt * 10.0);
        petNuzzleX += (targetNx - petNuzzleX) * nuzzleEase;
        petNuzzleY += (targetNy - petNuzzleY) * nuzzleEase;

        double handRate = isImpatient ? 18.0 : (isRubbing ? 11.0 : 3.2);
        petHandPhase += dt * handRate;

        // Spawn floating hearts & stars during happy petting.
        if (isHappy && happyPetBlend > 0.28 && now >= nextPetParticleAt)
        {
            Point spawnOrigin = pointerKnown && petZone != PetZone.None
                ? pointer
                : new Point(214 + random.Next(-26, 27), 86);
            SpawnPetParticle(spawnOrigin, now, random.Next(2) == 0);
            nextPetParticleAt = now + 0.24 + random.NextDouble() * 0.18;
        }

        // Advance floating particles.
        for (int i = petParticles.Count - 1; i >= 0; --i)
        {
            PetParticle pt = petParticles[i];
            if (now - pt.Born >= pt.Life)
            {
                petParticles.RemoveAt(i);
                continue;
            }
            pt.X += (pt.Vx + Math.Sin((now - pt.Born) * 5.5 + pt.Phase) * 14.0) * dt;
            pt.Y += pt.Vy * dt;
            pt.Vy *= Math.Exp(-dt * 0.85);
        }
    }

    private void MarkMouseActivity(double now)
    {
        WakeFromIdle(now);
        // A key-down can arrive just before the next cursor sample.
        if (!UsingMouse(now) && leftAt > rightAt && now - leftAt < .24)
        {
            rightKey = leftKey; rightAt = leftAt; leftAt = -10;
        }
        lastMove = now;
    }

    private bool UsingMouse(double now) { return leftDown || rightDown || now - lastMove < .83; }
    private double ClickGlow(bool down, double onset)
    {
        // A tap that starts and ends between animation frames still gets a visible press.
        return down ? 1 : 1 - Smooth((time - onset - .10) / .14);
    }
    private static double Clamp(double value, double low, double high) { return Math.Max(low, Math.Min(high, value)); }

    private void UpdateFastMood(double now, double dt)
    {
        while (fastInputs.Count > 0 && now - fastInputs.Peek() > 1.5) fastInputs.Dequeue();
        if (InPasswordMode || idleAction != IdleAction.None)
        {
            fastDuration = Math.Max(0, fastDuration - dt * 4.0);
        }
        else if (fastInputs.Count >= 7)
        {
            fastDuration = Math.Min(7.0, fastDuration + dt);
            fastCoolDelay = 0;
        }
        else
        {
            fastCoolDelay += dt;
            if (fastCoolDelay > 0.75) fastDuration = Math.Max(0, fastDuration - dt * 1.8);
        }
        double targetSweat = debugForceSweat ? 1.0 : ((fastDuration >= 1.6 && fastDuration < 4.5) ? 1.0 : 0.0);
        double targetAnger = debugForceAnger ? 1.0 : (fastDuration >= 4.5 ? 1.0 : 0.0);
        if (fastDuration >= 4.5 && !inBurstEpisode)
        {
            inBurstEpisode = true;
            TodayBurstCount++;
        }
        else if (fastDuration < 0.8)
        {
            inBurstEpisode = false;
        }
        double rate = 1 - Math.Exp(-dt * 7.5);
        sweatBlend += (targetSweat - sweatBlend) * rate;
        angerBlend += (targetAnger - angerBlend) * rate;
    }

    private void UpdateIdleState(double now, double dt)
    {
        if (previewKind != ContextPreviewKind.None && now >= previewUntil)
        {
            previewKind = ContextPreviewKind.None;
            if (idleAction != IdleAction.None && now - lastActivity < IdleMinutes * 60.0)
                idleAction = IdleAction.None;
        }
        if (IsReminderActive && now >= reminderUntil)
        {
            ClearReminderPose();
        }

        bool previewIdle = previewKind == ContextPreviewKind.RandomIdle && now < previewUntil;
        bool blockIdle = InPasswordMode || dragActive || IsReminderActive || videoPopcornBlend > 0.25;
        if (blockIdle && !previewIdle)
        {
            idleAction = IdleAction.None;
            microIdleActive = false;
        }
        else if (!previewIdle)
        {
            double idleFor = Math.Max(0, now - lastActivity);
            if (IdleMinutes <= 0)
            {
                idleAction = IdleAction.None;
                microIdleActive = false;
            }
            else if (idleFor >= IdleMinutes * 60.0)
            {
                microIdleActive = false;
                if (idleAction == IdleAction.None || now - idleActionStart >= idleActionDuration)
                {
                    if (showingGamepad && GamepadMode == GamepadMode.Auto)
                    {
                        showingGamepad = false;
                        lastModeSwitch = now;
                    }
                    PickNextDeepIdleAction(now);
                }
            }
            else if (idleFor >= nextMicroIdleDelay && !showingGamepad)
            {
                if (!microIdleActive)
                {
                    IdleAction[] microPool = new IdleAction[]
                    {
                        IdleAction.Yawn, IdleAction.EarTwitch, IdleAction.SlowBlink, IdleAction.StareSpace
                    };
                    idleAction = microPool[random.Next(microPool.Length)];
                    idleActionStart = now;
                    if (idleAction == IdleAction.Yawn) idleActionDuration = 4.6;
                    else if (idleAction == IdleAction.SlowBlink) idleActionDuration = 4.4;
                    else if (idleAction == IdleAction.StareSpace) idleActionDuration = 6.2;
                    else idleActionDuration = 4.8;
                    microIdleActive = true;
                }
                else if (now - idleActionStart >= idleActionDuration)
                {
                    idleAction = IdleAction.None;
                    microIdleActive = false;
                    nextMicroIdleDelay = idleFor + 25.0 + random.NextDouble() * 22.0;
                }
            }
            else if (!microIdleActive)
            {
                idleAction = IdleAction.None;
            }
        }

        double targetSleep = idleAction == IdleAction.Sleep ? 1.0 : 0.0;
        double sleepRate = targetSleep > sleepBlend ? 1 - Math.Exp(-dt * 2.4) : 1 - Math.Exp(-dt * 9.0);
        sleepBlend += (targetSleep - sleepBlend) * sleepRate;
        if (sleepBlend < .002 && targetSleep == 0) sleepBlend = 0;

        double targetCrouch = 0.0;
        double targetGroom = 0.0;
        double targetGroomLick = 0.0;
        double targetGroomWash = 0.0;
        double targetTwitchL = 0.0;
        double targetTwitchR = 0.0;
        double targetYawn = 0.0;
        double targetSlowBlink = 0.0;
        double targetKnead = 0.0;
        double targetLoaf = 0.0;
        double targetStretch = breakStretchActive ? 1.0 : 0.0;
        double targetQuiver = breakStretchActive ? Math.Sin(now * 28.0) * 2.2 : 0.0;
        double targetPushLean = 0.0;
        double targetTilt = 0.0;
        double targetDust = 0.0;
        double targetYarn = 0.0;
        double targetPushCup = 0.0;
        swatFlash = 0.0;
        huntSwatSide = 0;
        kneadPressL = 0.0;
        kneadPressR = 0.0;
        pushClink = 0.0;

        if (idleAction == IdleAction.HuntBug)
        {
            double phase = (now - idleActionStart) % 3.6;
            if (phase < 0.70)
            {
                double p = phase / 0.70;
                bugX = 148.0 - 26.0 * Smooth(p) + Math.Sin(now * 7.0) * 5.0;
                bugY = 82.0 + Math.Sin(now * 6.0) * 10.0;
                bugHeading = -1.0;
                huntLeftTarget = Mix(new Point(186, 212), new Point(144, 152), Smooth(p));
                huntRightTarget = new Point(240, 216);
                targetCrouch = 0.85;
            }
            else if (phase < 1.50)
            {
                double p = (phase - 0.70) / 0.80;
                huntSwatSide = -1;
                if (p < 0.32)
                {
                    double k = Smooth(p / 0.32);
                    huntLeftTarget = Mix(new Point(144, 152), new Point(122, 74), k);
                    bugX = 122.0; bugY = 74.0; bugHeading = -1.0;
                    swatFlash = k;
                }
                else if (p < 0.65)
                {
                    double k = Smooth((p - 0.32) / 0.33);
                    huntLeftTarget = Mix(new Point(122, 74), new Point(178, 112), k);
                    bugX = 122.0 + (304.0 - 122.0) * k;
                    bugY = 74.0 + (62.0 - 74.0) * k - Math.Sin(k * Math.PI) * 24.0;
                    bugHeading = 1.0;
                    swatFlash = 1.0 - 0.3 * k;
                }
                else
                {
                    double k = Smooth((p - 0.65) / 0.35);
                    huntLeftTarget = Mix(new Point(178, 112), new Point(186, 212), k);
                    bugX = 304.0 + Math.Sin(k * 4.0) * 6.0;
                    bugY = 70.0 + k * 14.0;
                    bugHeading = 1.0;
                    swatFlash = (1.0 - k) * 0.7;
                }
                huntRightTarget = new Point(240, 216);
                targetCrouch = 0.30;
            }
            else if (phase < 2.20)
            {
                double p = (phase - 1.50) / 0.70;
                bugX = 300.0 + 18.0 * Smooth(p) + Math.Sin(now * 7.0) * 5.0;
                bugY = 82.0 + Math.Sin(now * 6.0) * 10.0;
                bugHeading = 1.0;
                huntLeftTarget = new Point(186, 216);
                huntRightTarget = Mix(new Point(240, 212), new Point(284, 150), Smooth(p));
                targetCrouch = 0.85;
            }
            else if (phase < 3.00)
            {
                double p = (phase - 2.20) / 0.80;
                huntSwatSide = 1;
                if (p < 0.32)
                {
                    double k = Smooth(p / 0.32);
                    huntRightTarget = Mix(new Point(284, 150), new Point(310, 74), k);
                    bugX = 310.0; bugY = 74.0; bugHeading = 1.0;
                    swatFlash = k;
                }
                else if (p < 0.65)
                {
                    double k = Smooth((p - 0.32) / 0.33);
                    huntRightTarget = Mix(new Point(310, 74), new Point(252, 112), k);
                    bugX = 310.0 + (148.0 - 310.0) * k;
                    bugY = 74.0 + (62.0 - 74.0) * k - Math.Sin(k * Math.PI) * 24.0;
                    bugHeading = -1.0;
                    swatFlash = 1.0 - 0.3 * k;
                }
                else
                {
                    double k = Smooth((p - 0.65) / 0.35);
                    huntRightTarget = Mix(new Point(252, 112), new Point(240, 212), k);
                    bugX = 148.0;
                    bugY = 70.0 + k * 12.0;
                    bugHeading = -1.0;
                    swatFlash = (1.0 - k) * 0.7;
                }
                huntLeftTarget = new Point(186, 216);
                targetCrouch = 0.30;
            }
            else
            {
                double p = (phase - 3.00) / 0.60;
                bugX = 148.0;
                bugY = 82.0 + Math.Sin(p * Math.PI) * 8.0;
                bugHeading = -1.0;
                huntLeftTarget = new Point(186, 212);
                huntRightTarget = new Point(240, 212);
                targetCrouch = 0.80;
            }
        }
        else if (idleAction == IdleAction.Groom)
        {
            // Upgraded authentic cat grooming: lick paw twice, then sweep paw across cheek to wash face!
            double elapsed = Math.Max(0, now - idleActionStart);
            int sideFlip = ((int)(elapsed / 9.2)) % 2;
            activeGroomSide = sideFlip == 0 ? groomSide : -groomSide;
            double phase = elapsed % 4.6;
            targetGroom = 1.0;
            Point raisedPaw;
            if (phase < 0.38)
            {
                double k = Smooth(phase / 0.38);
                raisedPaw = Mix(new Point(214.0 + activeGroomSide * 24.0, 210.0), new Point(214.0 + activeGroomSide * 16.0, 120.0), k);
            }
            else if (phase < 2.05)
            {
                // Lick paw phase
                double lickPhase = ((phase - 0.38) % 0.56) / 0.56;
                targetGroomLick = Math.Sin(lickPhase * Math.PI);
                raisedPaw = new Point(
                    214.0 + activeGroomSide * (16.5 - 2.2 * targetGroomLick),
                    121.0 - 5.5 * targetGroomLick);
            }
            else if (phase < 3.95)
            {
                // Face-wash sweep across cheek & ear!
                targetGroomWash = 1.0;
                double washCycle = ((phase - 2.05) % 0.95) / 0.95;
                double arc = Math.Sin(washCycle * Math.PI);
                double wx = 214.0 + activeGroomSide * (14.0 + 18.0 * arc);
                double wy = 114.0 - 26.0 * arc + Math.Sin(washCycle * Math.PI * 2.0) * 4.0;
                raisedPaw = new Point(wx, wy);
                targetTilt = activeGroomSide * (6.5 * arc);
            }
            else
            {
                double k = Smooth((phase - 3.95) / 0.65);
                raisedPaw = Mix(new Point(214.0 + activeGroomSide * 16.5, 118.0), new Point(214.0 + activeGroomSide * 20.0, 140.0), k);
            }
            if (activeGroomSide < 0)
            {
                groomLeftTarget = raisedPaw;
                groomRightTarget = new Point(236.0, 226.0);
            }
            else
            {
                groomLeftTarget = new Point(190.0, 226.0);
                groomRightTarget = raisedPaw;
            }
        }
        else if (idleAction == IdleAction.EarTwitch)
        {
            double elapsed = Math.Max(0, now - idleActionStart);
            int cycle = (int)(elapsed / 2.1);
            double cp = elapsed % 2.1;
            double flick = 0.0;
            if (cp >= 0.18 && cp < 0.34)
                flick = Math.Sin(((cp - 0.18) / 0.16) * Math.PI);
            else if (cp >= 0.40 && cp < 0.56)
                flick = Math.Sin(((cp - 0.40) / 0.16) * Math.PI);
            else if (cp >= 1.15 && cp < 1.32)
                flick = 0.72 * Math.Sin(((cp - 1.15) / 0.17) * Math.PI);

            int mode = cycle % 3;
            if (mode == 0) targetTwitchL = flick;
            else if (mode == 1) targetTwitchR = flick;
            else { targetTwitchL = flick; targetTwitchR = flick; }
        }
        else if (idleAction == IdleAction.Yawn)
        {
            double elapsed = Math.Max(0, now - idleActionStart);
            double p = Clamp(elapsed / Math.Max(1.0, idleActionDuration), 0, 1);
            if (p < 0.28) targetYawn = Smooth(p / 0.28);
            else if (p < 0.70) targetYawn = 1.0 - 0.06 * Math.Sin((p - 0.28) * 14.0);
            else targetYawn = 1.0 - Smooth((p - 0.70) / 0.30);
        }
        else if (idleAction == IdleAction.SlowBlink)
        {
            double elapsed = Math.Max(0, now - idleActionStart);
            double cp = elapsed % 2.2;
            if (cp >= 0.25 && cp < 1.65)
                targetSlowBlink = Math.Sin(((cp - 0.25) / 1.40) * Math.PI);
            targetTilt = Math.Sin(elapsed * 0.9) * 3.5;
        }
        else if (idleAction == IdleAction.StareSpace)
        {
            double elapsed = Math.Max(0, now - idleActionStart);
            targetDust = 1.0;
            dustX = 214.0 + Math.Sin(elapsed * 0.72) * 72.0;
            dustY = 54.0 + Math.Cos(elapsed * 1.15) * 18.0;
            targetTilt = Math.Sin(elapsed * 0.72) * 12.5;
            double cp = elapsed % 2.8;
            if (cp > 1.0 && cp < 1.18)
            {
                if (dustX < 214) targetTwitchL = Math.Sin(((cp - 1.0) / 0.18) * Math.PI);
                else targetTwitchR = Math.Sin(((cp - 1.0) / 0.18) * Math.PI);
            }
        }
        else if (idleAction == IdleAction.Knead)
        {
            double elapsed = Math.Max(0, now - idleActionStart);
            targetKnead = 1.0;
            kneadPhase = elapsed * 3.6;
            kneadPressL = Math.Max(0.0, Math.Sin(kneadPhase));
            kneadPressR = Math.Max(0.0, Math.Sin(kneadPhase + Math.PI));
        }
        else if (idleAction == IdleAction.CatLoaf)
        {
            double elapsed = Math.Max(0, now - idleActionStart);
            targetLoaf = 1.0;
            double cp = elapsed % 4.6;
            if (cp >= 1.2 && cp < 2.8)
                targetSlowBlink = Math.Sin(((cp - 1.2) / 1.6) * Math.PI);
        }
        else if (idleAction == IdleAction.Stretch)
        {
            // Soft, fluid 3/4 plush cat stretch + gentle rump/tail shiver + cute finishing mini-yawn
            double elapsed = Math.Max(0, now - idleActionStart);
            double p = Clamp(elapsed / Math.Max(1.0, idleActionDuration), 0, 1);
            if (p < 0.28) targetStretch = Smooth(p / 0.28);
            else if (p < 0.68) targetStretch = 1.0;
            else
            {
                targetStretch = 1.0 - Smooth((p - 0.68) / 0.28);
            }
            if (p >= 0.54 && p <= 0.78)
            {
                double env = Math.Sin(((p - 0.54) / 0.24) * Math.PI);
                targetQuiver = Math.Sin(elapsed * 28.0) * 2.4 * env;
            }
            if (p >= 0.72 && p <= 0.96)
            {
                targetYawn = 0.76 * Math.Sin(((p - 0.72) / 0.24) * Math.PI);
            }
        }
        else if (idleAction == IdleAction.PlayYarn)
        {
            double elapsed = Math.Max(0, now - idleActionStart);
            targetYarn = 1.0;
            double cycle = elapsed % 3.2;
            if (cycle < 1.6)
            {
                double k = Smooth(cycle / 1.6);
                yarnX = 148.0 + (282.0 - 148.0) * k;
                yarnY = 230.0 - Math.Sin(k * Math.PI) * 14.0;
                yarnRot = k * 340.0;
                double bat = cycle < 0.45 ? Math.Sin((cycle / 0.45) * Math.PI) : 0.0;
                yarnLeftTarget = Mix(new Point(186, 224), new Point(156, 226), bat);
                yarnRightTarget = new Point(242, 224);
            }
            else
            {
                double k = Smooth((cycle - 1.6) / 1.6);
                yarnX = 282.0 - (282.0 - 148.0) * k;
                yarnY = 230.0 - Math.Sin(k * Math.PI) * 14.0;
                yarnRot = 340.0 - k * 340.0;
                double bat = (cycle - 1.6) < 0.45 ? Math.Sin(((cycle - 1.6) / 0.45) * Math.PI) : 0.0;
                yarnLeftTarget = new Point(186, 224);
                yarnRightTarget = Mix(new Point(242, 224), new Point(274, 226), bat);
            }
        }
        else if (idleAction == IdleAction.PushThing)
        {
            // Authentic cat mischief: deadpan stare at user while leaning right & nudging a cup to the desk edge!
            double elapsed = Math.Max(0, now - idleActionStart);
            targetPushCup = 1.0;
            pushCupTilt = 0.0;
            if (elapsed < 1.8)
            {
                pushCupX = 274.0;
                pushRightTarget = new Point(236.0, 226.0);
                targetPushLean = 0.04;
            }
            else if (elapsed < 3.4)
            {
                double k = Smooth((elapsed - 1.8) / 1.6);
                pushCupX = 274.0 + 16.0 * k;
                pushRightTarget = Mix(new Point(246, 224), new Point(278, 222), Math.Sin(k * Math.PI * 0.5));
                pushCupTilt = Math.Sin(k * Math.PI) * 6.5;
                targetPushLean = 0.06 + 0.06 * k;
            }
            else if (elapsed < 5.0)
            {
                // Pause mid-crime and stare innocently at user
                pushCupX = 290.0;
                pushRightTarget = new Point(270.0, 224.0);
                targetTilt = -4.5;
                targetPushLean = 0.11;
            }
            else if (elapsed < 6.6)
            {
                double k = Smooth((elapsed - 5.0) / 1.6);
                pushCupX = 290.0 + 15.0 * k;
                pushRightTarget = Mix(new Point(270, 224), new Point(294, 222), k);
                pushCupTilt = Math.Sin(k * Math.PI) * 9.5;
                targetPushLean = 0.11 + 0.05 * k;
            }
            else if (elapsed < 8.0)
            {
                pushCupX = 305.0;
                pushRightTarget = new Point(290.0, 224.0);
                targetTilt = 4.0;
                targetPushLean = 0.15;
            }
            else if (elapsed < 9.5)
            {
                // Final mischievous tip & clink!
                double k = Smooth((elapsed - 8.0) / 1.5);
                pushCupX = 305.0 + 11.0 * k;
                pushRightTarget = Mix(new Point(290, 224), new Point(306, 220), k);
                pushCupTilt = Math.Sin(k * Math.PI) * 26.0;
                pushClink = Math.Sin(k * Math.PI);
                targetPushLean = 0.18;
            }
            else
            {
                // Pull paw back and give an innocent slow blink
                double k = Smooth(Clamp((elapsed - 9.5) / 0.8, 0, 1));
                pushCupX = 316.0;
                pushCupTilt = Math.Sin((elapsed - 9.5) * 9.0) * Math.Exp(-(elapsed - 9.5) * 2.2) * 11.0;
                pushRightTarget = Mix(new Point(306, 220), new Point(236, 228), k);
                targetPushLean = 0.18 * (1.0 - k);
                if (elapsed > 10.1 && elapsed < 11.7)
                    targetSlowBlink = Math.Sin(((elapsed - 10.1) / 1.6) * Math.PI);
            }
        }

        double fastRate = 1 - Math.Exp(-dt * 8.0);
        crouchBlend += (targetCrouch - crouchBlend) * (1 - Math.Exp(-dt * 6.0));
        if (crouchBlend < .002 && targetCrouch == 0) crouchBlend = 0;

        groomBlend += (targetGroom - groomBlend) * fastRate;
        if (groomBlend < .002 && targetGroom == 0) groomBlend = 0;
        groomLick += (targetGroomLick - groomLick) * (1 - Math.Exp(-dt * 24.0));
        if (groomLick < .002 && targetGroomLick == 0) groomLick = 0;
        groomWash += (targetGroomWash - groomWash) * (1 - Math.Exp(-dt * 12.0));
        if (groomWash < .002 && targetGroomWash == 0) groomWash = 0;

        double twitchRate = 1 - Math.Exp(-dt * 38.0);
        earTwitchL += (targetTwitchL - earTwitchL) * twitchRate;
        earTwitchR += (targetTwitchR - earTwitchR) * twitchRate;
        if (earTwitchL < .004 && targetTwitchL == 0) earTwitchL = 0;
        if (earTwitchR < .004 && targetTwitchR == 0) earTwitchR = 0;

        yawnBlend += (targetYawn - yawnBlend) * fastRate;
        if (yawnBlend < .002 && targetYawn == 0) yawnBlend = 0;
        slowBlinkBlend += (targetSlowBlink - slowBlinkBlend) * (1 - Math.Exp(-dt * 10.0));
        if (slowBlinkBlend < .002 && targetSlowBlink == 0) slowBlinkBlend = 0;
        kneadBlend += (targetKnead - kneadBlend) * fastRate;
        if (kneadBlend < .002 && targetKnead == 0) kneadBlend = 0;
        loafBlend += (targetLoaf - loafBlend) * (1 - Math.Exp(-dt * 5.0));
        if (loafBlend < .002 && targetLoaf == 0) loafBlend = 0;
        stretchBlend += (targetStretch - stretchBlend) * (1 - Math.Exp(-dt * 6.0));
        if (stretchBlend < .002 && targetStretch == 0) stretchBlend = 0;
        stretchQuiver += (targetQuiver - stretchQuiver) * (1 - Math.Exp(-dt * 26.0));
        if (Math.Abs(stretchQuiver) < .002 && targetQuiver == 0) stretchQuiver = 0;
        pushLeanBlend += (targetPushLean - pushLeanBlend) * (1 - Math.Exp(-dt * 8.0));
        if (pushLeanBlend < .002 && targetPushLean == 0) pushLeanBlend = 0;
        dustBlend += (targetDust - dustBlend) * (1 - Math.Exp(-dt * 5.0));
        if (dustBlend < .002 && targetDust == 0) dustBlend = 0;
        yarnBlend += (targetYarn - yarnBlend) * fastRate;
        if (yarnBlend < .002 && targetYarn == 0) yarnBlend = 0;
        pushCupBlend += (targetPushCup - pushCupBlend) * fastRate;
        if (pushCupBlend < .002 && targetPushCup == 0) pushCupBlend = 0;

        // Add subtle thinking/inspecting head tilt when hands rest in Claude / AI / CreativeDesign / EngineeringCad mode
        bool aiThinkingTilt = (claudeBlend > 0.4 || aiBlend > 0.4 || creativeDesignBlend > 0.4 || engineeringCadBlend > 0.4)
            && idleAction == IdleAction.None
            && (now - lastKey > 2.0 && now - lastMove > 2.0) && !IsReminderActive;
        if (aiThinkingTilt) targetTilt = 7.2 * Math.Sin(now * 0.65);
        headTiltDeg += (targetTilt - headTiltDeg) * (1 - Math.Exp(-dt * 6.0));
    }

    private void PickNextDeepIdleAction(double now)
    {
        IdleAction prev = idleAction;
        if (showingGamepad)
        {
            idleAction = prev == IdleAction.Sleep ? IdleAction.EarTwitch : IdleAction.Sleep;
            idleActionDuration = idleAction == IdleAction.Sleep ? 50.0 : 12.0;
            idleActionStart = now;
            return;
        }

        // Authentic cat transition: waking from Sleep has 55% chance to chain into Stretch or Yawn!
        if (prev == IdleAction.Sleep)
        {
            double roll = random.NextDouble();
            if (roll < 0.32)
            {
                idleAction = IdleAction.Stretch;
                idleActionDuration = 7.6 + random.NextDouble() * 1.4;
                idleActionStart = now;
                return;
            }
            if (roll < 0.55)
            {
                idleAction = IdleAction.Yawn;
                idleActionDuration = 4.8 + random.NextDouble() * 0.9;
                idleActionStart = now;
                return;
            }
        }

        IdleAction[] pool;
        if (meetingBlend > 0.4)
        {
            // Stay calm and respectful during online meetings
            pool = new IdleAction[] { IdleAction.CatLoaf, IdleAction.SlowBlink, IdleAction.EarTwitch, IdleAction.Yawn, IdleAction.Groom };
        }
        else
        {
            pool = new IdleAction[]
            {
                IdleAction.Sleep, IdleAction.HuntBug, IdleAction.Groom, IdleAction.EarTwitch,
                IdleAction.Yawn, IdleAction.SlowBlink, IdleAction.StareSpace, IdleAction.Knead,
                IdleAction.CatLoaf, IdleAction.Stretch, IdleAction.PlayYarn, IdleAction.PushThing
            };
        }

        IdleAction picked = pool[random.Next(pool.Length)];
        if (picked == prev && pool.Length > 1)
            picked = pool[(Array.IndexOf(pool, picked) + 1 + random.Next(pool.Length - 1)) % pool.Length];

        idleAction = picked;
        idleActionStart = now;
        switch (picked)
        {
            case IdleAction.Sleep: idleActionDuration = 42.0 + random.NextDouble() * 28.0; break;
            case IdleAction.HuntBug: idleActionDuration = 22.0 + random.NextDouble() * 12.0; break;
            case IdleAction.Groom:
                groomSide = random.Next(2) == 0 ? -1.0 : 1.0;
                idleActionDuration = 18.0 + random.NextDouble() * 7.0;
                break;
            case IdleAction.EarTwitch: idleActionDuration = 8.0 + random.NextDouble() * 4.5; break;
            case IdleAction.Yawn: idleActionDuration = 4.8 + random.NextDouble() * 0.8; break;
            case IdleAction.SlowBlink: idleActionDuration = 4.6 + random.NextDouble() * 1.2; break;
            case IdleAction.StareSpace: idleActionDuration = 7.5 + random.NextDouble() * 3.5; break;
            case IdleAction.Knead: idleActionDuration = 14.0 + random.NextDouble() * 6.0; break;
            case IdleAction.CatLoaf: idleActionDuration = 20.0 + random.NextDouble() * 12.0; break;
            case IdleAction.Stretch: idleActionDuration = 7.6 + random.NextDouble() * 1.4; break;
            case IdleAction.PlayYarn: idleActionDuration = 16.0 + random.NextDouble() * 8.0; break;
            case IdleAction.PushThing: idleActionDuration = 12.6; break;
            default: idleActionDuration = 10.0; break;
        }
    }

    private void UpdateContextState(double now, double dt)
    {
        bool suppress = InPasswordMode || dragActive || sleepBlend > 0.35;
        bool activePreview = previewKind != ContextPreviewKind.None && now < previewUntil;

        bool wantHeadphones = false;
        bool wantSpeaker = false;
        bool wantPopcorn = false;
        bool wantClaude = false;
        bool wantWorkBuddy = false;
        bool wantAi = false;
        bool wantCoding = false;
        bool wantMeeting = false;
        bool wantGaming = false;
        bool wantDesign = false;
        bool wantCad = false;
        bool wantOffice = false;
        double targetBeat = 0.0;

        if (!suppress)
        {
            if (debugContextActive)
            {
                wantHeadphones = debugForceHeadphones;
                wantSpeaker = debugForceSpeaker;
                wantPopcorn = debugForcePopcorn;
                if (wantHeadphones || wantSpeaker) targetBeat = 0.65;
                wantClaude = debugContextKind == AppContextKind.Claude;
                wantWorkBuddy = debugContextKind == AppContextKind.WorkBuddy;
                wantAi = debugContextKind == AppContextKind.AiAssistant;
                wantCoding = debugContextKind == AppContextKind.Coding;
                wantMeeting = debugContextKind == AppContextKind.Meeting;
                wantGaming = debugContextKind == AppContextKind.Gaming;
                wantDesign = debugContextKind == AppContextKind.CreativeDesign;
                wantCad = debugContextKind == AppContextKind.EngineeringCad;
                wantOffice = debugContextKind == AppContextKind.Office;
                if (wantClaude || wantAi)
                    activeAiTool = debugAiTool != AiToolKind.None ? debugAiTool : (wantClaude ? AiToolKind.Claude : AiToolKind.None);
                if (wantCoding)
                    activeCodingEditor = debugCodingEditor != CodingEditorKind.None ? debugCodingEditor : CodingEditorKind.VsCode;
                if (wantOffice)
                    activeOfficeApp = debugOfficeApp != OfficeAppKind.None ? debugOfficeApp : OfficeAppKind.Word;
            }
            else if (activePreview && previewKind != ContextPreviewKind.RandomIdle && previewKind != ContextPreviewKind.Meal && previewKind != ContextPreviewKind.Hydrate)
            {
                if (previewKind == ContextPreviewKind.Headphones) { wantHeadphones = true; targetBeat = 0.72; }
                else if (previewKind == ContextPreviewKind.Speaker) { wantSpeaker = true; targetBeat = 0.72; }
                else if (previewKind == ContextPreviewKind.Popcorn) { wantPopcorn = true; wantHeadphones = activitySnap.IsUsingHeadphones; wantSpeaker = !activitySnap.IsUsingHeadphones; targetBeat = 0.35; }
                else if (previewKind == ContextPreviewKind.Ai)
                {
                    if (previewAiTool == AiToolKind.Claude) wantClaude = true;
                    else wantAi = true;
                    activeAiTool = previewAiTool == AiToolKind.None ? AiToolKind.Claude : previewAiTool;
                }
                else if (previewKind == ContextPreviewKind.Gaming) { wantGaming = true; }
                else if (previewKind == ContextPreviewKind.Design) { wantDesign = true; }
                else if (previewKind == ContextPreviewKind.Cad) { wantCad = true; }
            }
            else
            {
                AppContextKind ctx = activitySnap.Context;
                if (appInteractEnabled)
                {
                    wantClaude = ctx == AppContextKind.Claude;
                    wantWorkBuddy = ctx == AppContextKind.WorkBuddy;
                    wantAi = ctx == AppContextKind.AiAssistant;
                    wantCoding = ctx == AppContextKind.Coding;
                    wantMeeting = ctx == AppContextKind.Meeting;
                    wantGaming = ctx == AppContextKind.Gaming;
                    wantDesign = ctx == AppContextKind.CreativeDesign;
                    wantCad = ctx == AppContextKind.EngineeringCad;
                    wantOffice = ctx == AppContextKind.Office;
                    if (wantClaude || wantAi)
                        activeAiTool = activitySnap.AiTool != AiToolKind.None ? activitySnap.AiTool : (wantClaude ? AiToolKind.Claude : AiToolKind.None);
                    if (wantCoding)
                        activeCodingEditor = activitySnap.CodingEditor != CodingEditorKind.None ? activitySnap.CodingEditor : CodingEditorKind.Other;
                    if (wantOffice)
                        activeOfficeApp = activitySnap.OfficeApp != OfficeAppKind.None ? activitySnap.OfficeApp : OfficeAppKind.Doc;
                }

                bool handsIdleForVideo = (now - lastKey > 2.0) && (now - lastMove > 2.0) && !IsReminderActive && !showingGamepad;
                if (videoInteractEnabled && ctx == AppContextKind.Video)
                {
                    if (handsIdleForVideo) wantPopcorn = true;
                    // Match active video audio output: Headphones -> wear headphones; Speakers -> 2.5D retro speaker!
                    if (activitySnap.IsVideoAudioActive)
                    {
                        if (activitySnap.IsUsingHeadphones) wantHeadphones = true;
                        else wantSpeaker = true;
                        targetBeat = Math.Max(0.25, activitySnap.AudioLevel);
                    }
                }
                else if (musicInteractEnabled && activitySnap.IsListeningMusic && !wantMeeting && !wantGaming)
                {
                    if (activitySnap.IsUsingHeadphones) wantHeadphones = true;
                    else wantSpeaker = true;
                    targetBeat = Math.Max(0.32, activitySnap.AudioLevel);
                }
            }
        }

        bool wantMeetingPad = wantMeeting && (now - lastKey > 1.8) && (now - lastMove > 1.8) && !IsReminderActive && idleAction == IdleAction.None && !showingGamepad;
        double rate = 1 - Math.Exp(-dt * 7.0);
        double fastPopRate = wantPopcorn ? (1 - Math.Exp(-dt * 6.5)) : (1 - Math.Exp(-dt * 14.0));

        musicHeadphonesBlend += ((wantHeadphones ? 1.0 : 0.0) - musicHeadphonesBlend) * rate;
        musicSpeakerBlend += ((wantSpeaker ? 1.0 : 0.0) - musicSpeakerBlend) * rate;
        audioBeatLevel += (targetBeat - audioBeatLevel) * (1 - Math.Exp(-dt * 6.0));
        videoPopcornBlend += ((wantPopcorn ? 1.0 : 0.0) - videoPopcornBlend) * fastPopRate;
        claudeBlend += ((wantClaude ? 1.0 : 0.0) - claudeBlend) * rate;
        workBuddyBlend += ((wantWorkBuddy ? 1.0 : 0.0) - workBuddyBlend) * rate;
        aiBlend += ((wantAi ? 1.0 : 0.0) - aiBlend) * rate;
        codingBlend += ((wantCoding ? 1.0 : 0.0) - codingBlend) * rate;
        meetingBlend += ((wantMeeting ? 1.0 : 0.0) - meetingBlend) * rate;
        meetingNotepadBlend += ((wantMeetingPad ? 1.0 : 0.0) - meetingNotepadBlend) * rate;
        gamingBlend += ((wantGaming ? 1.0 : 0.0) - gamingBlend) * rate;
        creativeDesignBlend += ((wantDesign ? 1.0 : 0.0) - creativeDesignBlend) * rate;
        engineeringCadBlend += ((wantCad ? 1.0 : 0.0) - engineeringCadBlend) * rate;
        officeBlend += ((wantOffice ? 1.0 : 0.0) - officeBlend) * rate;

        double targetMeal = (!InPasswordMode && !dragActive && mealReminderActive) ? 1.0 : 0.0;
        double targetHydrate = (!InPasswordMode && !dragActive && hydrateReminderActive) ? 1.0 : 0.0;
        double targetCelebrate = (!InPasswordMode && now < celebrateUntil) ? 1.0 : 0.0;
        mealReminderBlend += (targetMeal - mealReminderBlend) * rate;
        hydrateReminderBlend += (targetHydrate - hydrateReminderBlend) * rate;
        celebrateBlend += (targetCelebrate - celebrateBlend) * (1 - Math.Exp(-dt * 8.0));

        if (musicHeadphonesBlend < 0.003 && !wantHeadphones) musicHeadphonesBlend = 0;
        if (musicSpeakerBlend < 0.003 && !wantSpeaker) musicSpeakerBlend = 0;
        if (videoPopcornBlend < 0.003 && !wantPopcorn) videoPopcornBlend = 0;
        if (claudeBlend < 0.003 && !wantClaude) claudeBlend = 0;
        if (workBuddyBlend < 0.003 && !wantWorkBuddy) workBuddyBlend = 0;
        if (aiBlend < 0.003 && !wantAi) aiBlend = 0;
        if (codingBlend < 0.003 && !wantCoding) codingBlend = 0;
        if (meetingBlend < 0.003 && !wantMeeting) meetingBlend = 0;
        if (meetingNotepadBlend < 0.003 && !wantMeetingPad) meetingNotepadBlend = 0;
        if (gamingBlend < 0.003 && !wantGaming) gamingBlend = 0;
        if (creativeDesignBlend < 0.003 && !wantDesign) creativeDesignBlend = 0;
        if (engineeringCadBlend < 0.003 && !wantCad) engineeringCadBlend = 0;
        if (officeBlend < 0.003 && !wantOffice) officeBlend = 0;
        if (mealReminderBlend < 0.003 && targetMeal == 0) mealReminderBlend = 0;
        if (hydrateReminderBlend < 0.003 && targetHydrate == 0) hydrateReminderBlend = 0;
        if (celebrateBlend < 0.003 && targetCelebrate == 0) celebrateBlend = 0;

        // Munch cycle while eating popcorn
        double targetMunch = 0.0;
        popcornCarrying = false;
        if (videoPopcornBlend > 0.35)
        {
            double cyc = now % 2.4;
            if (cyc >= 0.55 && cyc < 1.15) popcornCarrying = true;
            if (cyc >= 1.15 && cyc < 1.85) targetMunch = 1.0;
        }
        popcornMunchBlend += (targetMunch - popcornMunchBlend) * (1 - Math.Exp(-dt * 12.0));
        if (popcornMunchBlend < 0.003 && targetMunch == 0) popcornMunchBlend = 0;
    }

    public void Advance(double now)
    {
        if (!clockInitialized)
        {
            clockInitialized = true;
            time = now;
            lastActivity = now;
        }
        double dt = Math.Max(0.001, Math.Min(0.1, now - time));
        time = now;

        double targetPassword = InPasswordMode ? 1.0 : 0.0;
        passwordBlend += (targetPassword - passwordBlend) * (1 - Math.Exp(-dt * 9.0));
        if (passwordBlend < .002 && targetPassword == 0) passwordBlend = 0;

        if (dragActive) WakeFromIdle(now);
        double targetLift = dragActive ? 1.0 : 0.0;
        double liftRate = dragActive ? 1 - Math.Exp(-dt * 14.0) : 1 - Math.Exp(-dt * 11.0);
        dragLiftBlend += (targetLift - dragLiftBlend) * liftRate;
        if (dragLiftBlend < 0.002 && !dragActive) dragLiftBlend = 0;

        dragTargetSwing *= Math.Exp(-dt * 7.5);
        double idleDangle = dragActive ? Math.Sin(now * 3.4) * 2.2 : 0.0;
        double swingGoal = (dragTargetSwing + idleDangle) * dragLiftBlend;
        double swingAcc = (swingGoal - dragSwingDeg) * 92.0 - dragSwingVel * 11.0;
        dragSwingVel += swingAcc * dt;
        dragSwingDeg = Clamp(dragSwingDeg + dragSwingVel * dt, -15.0, 15.0);
        if (dragLiftBlend == 0 && Math.Abs(dragSwingDeg) < 0.05 && Math.Abs(dragSwingVel) < 0.05)
        {
            dragSwingDeg = 0;
            dragSwingVel = 0;
        }

        UpdateContextState(now, dt);
        UpdateIdleState(now, dt);
        UpdateFastMood(now, dt);
        UpdatePetMood(now, dt);

        if (now > nextBlink + 0.30) nextBlink = now + 2.6 + random.NextDouble() * 3.7;
        blink = Math.Max(Pulse(now - nextBlink, .23), Pulse(now - lastPet, .36));
        blink = Math.Max(blink, passwordBlend);
        blink = Math.Max(blink, slowBlinkBlend);
        if (sleepBlend > .15) blink = Math.Max(blink, Smooth((sleepBlend - .15) / .45));
        if (groomBlend > .20) blink = Math.Max(blink, 0.88 * Smooth((groomBlend - .20) / .50));

        if (showingGamepad) AdvanceGamepad(now, dt);
        else AdvanceKeyboardMouse(now, dt);

        if (dragLiftBlend > 0.01)
        {
            double hug = Smooth(dragLiftBlend);
            if (showingGamepad)
            {
                left = Mix(left, new Point(176, 168), hug);
                right = Mix(right, new Point(234, 170), hug);
            }
            else
            {
                // Side-turned hug: left paw clutches tucked mouse & left edge of keyboard; right paw wraps across keyboard.
                left = Mix(left, new Point(156, 194), hug);
                right = Mix(right, new Point(242, 204), hug);
            }
            leftActivity = Math.Max(leftActivity, 0.30 * hug);
            rightActivity = Math.Max(rightActivity, 0.30 * hug);
            double liftGazeX = Clamp(-0.68 - dragSwingDeg / 26.0, -0.88, -0.35);
            gazeX += (liftGazeX - gazeX) * Math.Min(1, hug * 0.72);
            gazeY += (-0.22 - gazeY) * Math.Min(1, hug * 0.72);
        }

        for (int i = caps.Count - 1; i >= 0; i--)
        {
            // The newest key drifts over to the tail and lingers like the reference.
            double lifetime = i == caps.Count - 1 ? 5.8 : .89;
            if (now - caps[i].Time > lifetime) caps.RemoveAt(i);
        }
        highlights.Clear();
        expired.Clear();
        foreach (var pair in strikes)
        {
            double age = now - pair.Value;
            if (age > .43) expired.Add(pair.Key);
            else highlights[pair.Key] = 1 - Smooth(age / .43);
        }
        foreach (int key in expired) strikes.Remove(key);
        InvalidateVisual();
    }

    private void AdvanceKeyboardMouse(double now, double dt)
    {
        double armEase = 1 - Math.Exp(-dt * 46);
        double eyeEase = 1 - Math.Exp(-dt * 14);
        if (InPasswordMode)
        {
            // Completely freeze both paws and release the mouse while focused in a password box.
            grip += Clamp(-grip, -dt * 12, dt * 12);
            localTravel *= Math.Exp(-dt * 10);
            mouseOffset += (-mouseOffset) * (1 - Math.Exp(-dt * 14));
            double pwdArmEase = 1 - Math.Exp(-dt * 14);
            freeLeft = Mix(freeLeft, new Point(188, 226), pwdArmEase);
            left = Mix(freeLeft, MouseArt.PawTarget + mouseOffset, grip);
            right = Mix(right, new Point(238, 226), pwdArmEase);
            leftActivity = rightActivity = 0;
            gazeX += (0 - gazeX) * eyeEase;
            gazeY += (0.15 - gazeY) * eyeEase;
            return;
        }

        // Health reminders (meal bowl / water cup / lead stretch)
        if (mealReminderBlend > 0.35 || hydrateReminderBlend > 0.35)
        {
            grip += Clamp(-grip, -dt * 10, dt * 12);
            mouseOffset += (-mouseOffset) * (1 - Math.Exp(-dt * 14));
            double remEase = 1 - Math.Exp(-dt * 12);
            double bob = Math.Sin(now * 4.8) * 2.5;
            left = freeLeft = Mix(left, new Point(191, 196 + bob), remEase);
            right = Mix(right, new Point(237, 196 + bob), remEase);
            leftActivity = rightActivity = 0.25;
            gazeX += (0 - gazeX) * eyeEase;
            gazeY += (-0.18 - gazeY) * eyeEase;
            return;
        }
        if (breakStretchActive || idleAction == IdleAction.Stretch || stretchBlend > 0.01)
        {
            grip += Clamp(-grip, -dt * 10, dt * 12);
            mouseOffset += (-mouseOffset) * (1 - Math.Exp(-dt * 14));
            double s = Smooth(stretchBlend);
            double stEase = 1 - Math.Exp(-dt * 18);
            Point targetL = Mix(IdleLeft, new Point(132, 242), s);
            Point targetR = Mix(IdleRight, new Point(178, 246), s);
            left = freeLeft = Mix(left, targetL, stEase);
            right = Mix(right, targetR, stEase);
            leftActivity = rightActivity = 0.22 * s;
            gazeX += (-0.32 * s - gazeX) * eyeEase;
            gazeY += (0.24 * s - gazeY) * eyeEase;
            return;
        }
        // Video popcorn munching when hands are idle
        if (videoPopcornBlend > 0.35)
        {
            grip += Clamp(-grip, -dt * 10, dt * 12);
            mouseOffset += (-mouseOffset) * (1 - Math.Exp(-dt * 14));
            double popEase = 1 - Math.Exp(-dt * 14);
            double cyc = now % 2.4;
            Point targetR;
            if (cyc < 0.55)
            {
                double k = Smooth(cyc / 0.55);
                targetR = Mix(new Point(236, 204), new Point(222, 186), k);
            }
            else if (cyc < 1.15)
            {
                double k = Smooth((cyc - 0.55) / 0.60);
                targetR = Mix(new Point(222, 186), new Point(222, 118), k);
            }
            else if (cyc < 1.85)
            {
                targetR = new Point(224, 130 + Math.Sin(now * 14.0) * 3.0);
            }
            else
            {
                double k = Smooth((cyc - 1.85) / 0.55);
                targetR = Mix(new Point(224, 130), new Point(236, 204), k);
            }
            left = freeLeft = Mix(left, new Point(190, 202), popEase);
            right = Mix(right, targetR, popEase);
            popcornCarryPaw = right;
            leftActivity = 0.22;
            rightActivity = 0.32;
            gazeX += (Math.Sin(now * 0.8) * 0.22 - gazeX) * eyeEase;
            gazeY += (-0.18 - gazeY) * eyeEase;
            return;
        }
        if (idleAction == IdleAction.Sleep)
        {
            grip += Clamp(-grip, -dt * 10, dt * 12);
            mouseOffset += (-mouseOffset) * (1 - Math.Exp(-dt * 14));
            double sleepArmEase = 1 - Math.Exp(-dt * 8);
            left = freeLeft = Mix(left, new Point(186, 230), sleepArmEase);
            right = Mix(right, new Point(240, 230), sleepArmEase);
            leftActivity = rightActivity = 0;
            gazeX += (0 - gazeX) * eyeEase;
            gazeY += (0 - gazeY) * eyeEase;
            return;
        }
        if (idleAction == IdleAction.HuntBug)
        {
            grip += Clamp(-grip, -dt * 10, dt * 12);
            mouseOffset += (-mouseOffset) * (1 - Math.Exp(-dt * 14));
            double huntArmEase = 1 - Math.Exp(-dt * 28);
            left = freeLeft = Mix(left, huntLeftTarget, huntArmEase);
            right = Mix(right, huntRightTarget, huntArmEase);
            leftActivity = huntSwatSide < 0 ? Math.Max(0.35, swatFlash) : 0.25;
            rightActivity = huntSwatSide > 0 ? Math.Max(0.35, swatFlash) : 0.25;
            double btx = Clamp((bugX - 214.0) / 95.0, -1, 1);
            double bty = Clamp((bugY - 105.0) / 75.0, -1, 1);
            gazeX += (btx - gazeX) * eyeEase;
            gazeY += (bty - gazeY) * eyeEase;
            return;
        }
        if (idleAction == IdleAction.Groom)
        {
            grip += Clamp(-grip, -dt * 10, dt * 12);
            mouseOffset += (-mouseOffset) * (1 - Math.Exp(-dt * 14));
            double groomArmEase = 1 - Math.Exp(-dt * 16);
            left = freeLeft = Mix(left, groomLeftTarget, groomArmEase);
            right = Mix(right, groomRightTarget, groomArmEase);
            leftActivity = activeGroomSide < 0 ? 0.28 : 0.0;
            rightActivity = activeGroomSide > 0 ? 0.28 : 0.0;
            gazeX += (activeGroomSide * 0.42 - gazeX) * eyeEase;
            gazeY += (0.55 - gazeY) * eyeEase;
            return;
        }
        if (idleAction == IdleAction.EarTwitch)
        {
            grip += Clamp(-grip, -dt * 10, dt * 12);
            mouseOffset += (-mouseOffset) * (1 - Math.Exp(-dt * 14));
            double calmArmEase = 1 - Math.Exp(-dt * 10);
            left = freeLeft = Mix(left, new Point(190, 228), calmArmEase);
            right = Mix(right, new Point(236, 228), calmArmEase);
            leftActivity = rightActivity = 0;
            double curiousX = (earTwitchR - earTwitchL) * 0.55;
            double curiousY = -0.22 * Math.Max(earTwitchL, earTwitchR);
            gazeX += (curiousX - gazeX) * eyeEase;
            gazeY += (curiousY - gazeY) * eyeEase;
            return;
        }
        if (idleAction == IdleAction.Yawn || idleAction == IdleAction.SlowBlink)
        {
            grip += Clamp(-grip, -dt * 10, dt * 12);
            mouseOffset += (-mouseOffset) * (1 - Math.Exp(-dt * 14));
            double calmEase = 1 - Math.Exp(-dt * 10);
            left = freeLeft = Mix(left, new Point(190, 230), calmEase);
            right = Mix(right, new Point(236, 230), calmEase);
            leftActivity = rightActivity = 0;
            gazeX += (0 - gazeX) * eyeEase;
            gazeY += (-0.12 - gazeY) * eyeEase;
            return;
        }
        if (idleAction == IdleAction.StareSpace)
        {
            grip += Clamp(-grip, -dt * 10, dt * 12);
            mouseOffset += (-mouseOffset) * (1 - Math.Exp(-dt * 14));
            double calmEase = 1 - Math.Exp(-dt * 10);
            left = freeLeft = Mix(left, new Point(190, 228), calmEase);
            right = Mix(right, new Point(236, 228), calmEase);
            leftActivity = rightActivity = 0;
            double dtx = Clamp((dustX - 214.0) / 80.0, -1, 1);
            double dty = Clamp((dustY - 92.0) / 65.0, -1, 1);
            gazeX += (dtx - gazeX) * eyeEase;
            gazeY += (dty - gazeY) * eyeEase;
            return;
        }
        if (idleAction == IdleAction.Knead)
        {
            grip += Clamp(-grip, -dt * 10, dt * 12);
            mouseOffset += (-mouseOffset) * (1 - Math.Exp(-dt * 14));
            double knEase = 1 - Math.Exp(-dt * 16);
            left = freeLeft = Mix(left, new Point(190, 220 + kneadPressL * 11.0), knEase);
            right = Mix(right, new Point(236, 220 + kneadPressR * 11.0), knEase);
            leftActivity = kneadPressL * 0.45;
            rightActivity = kneadPressR * 0.45;
            gazeX += (Math.Sin(kneadPhase) * 0.16 - gazeX) * eyeEase;
            gazeY += (0.35 - gazeY) * eyeEase;
            return;
        }
        if (idleAction == IdleAction.CatLoaf)
        {
            grip += Clamp(-grip, -dt * 10, dt * 12);
            mouseOffset += (-mouseOffset) * (1 - Math.Exp(-dt * 14));
            double loafEase = 1 - Math.Exp(-dt * 8);
            left = freeLeft = Mix(left, new Point(203, 214), loafEase);
            right = Mix(right, new Point(225, 214), loafEase);
            leftActivity = rightActivity = 0;
            gazeX += (0 - gazeX) * eyeEase;
            gazeY += (0.05 - gazeY) * eyeEase;
            return;
        }
        if (idleAction == IdleAction.PlayYarn)
        {
            grip += Clamp(-grip, -dt * 10, dt * 12);
            mouseOffset += (-mouseOffset) * (1 - Math.Exp(-dt * 14));
            double yEase = 1 - Math.Exp(-dt * 20);
            left = freeLeft = Mix(left, yarnLeftTarget, yEase);
            right = Mix(right, yarnRightTarget, yEase);
            leftActivity = 0.25;
            rightActivity = 0.25;
            double ytx = Clamp((yarnX - 214.0) / 90.0, -1, 1);
            gazeX += (ytx - gazeX) * eyeEase;
            gazeY += (0.72 - gazeY) * eyeEase;
            return;
        }
        if (idleAction == IdleAction.PushThing)
        {
            grip += Clamp(-grip, -dt * 10, dt * 12);
            mouseOffset += (-mouseOffset) * (1 - Math.Exp(-dt * 14));
            double pEase = 1 - Math.Exp(-dt * 14);
            left = freeLeft = Mix(left, new Point(190, 228), pEase);
            right = Mix(right, pushRightTarget, pEase);
            leftActivity = 0;
            rightActivity = 0.28;
            // Deadpan eye contact straight at the user while pushing the cup!
            gazeX += (0 - gazeX) * eyeEase;
            gazeY += (-0.12 - gazeY) * eyeEase;
            return;
        }
        if (meetingNotepadBlend > 0.35)
        {
            grip += Clamp(-grip, -dt * 10, dt * 12);
            mouseOffset += (-mouseOffset) * (1 - Math.Exp(-dt * 14));
            double mEase = 1 - Math.Exp(-dt * 12);
            left = freeLeft = Mix(left, new Point(192, 212), mEase);
            right = Mix(right, new Point(224 + Math.Sin(now * 6.5) * 6.0, 208), mEase);
            leftActivity = 0.1;
            rightActivity = 0.22;
            gazeX += (0.05 - gazeX) * eyeEase;
            gazeY += (0.48 - gazeY) * eyeEase;
            return;
        }

        bool beingPetted = allowPetHand && (petZone != PetZone.None || dragActive || dragHoldProgress > 0.03);
        double typing = 1 - Smooth((now - lastKey - .95) / .48);
        double hold = beingPetted ? 0 : (leftDown || rightDown ? 1 : 1 - Smooth((now - lastMove - .55) / .28));
        grip += Clamp(hold - grip, -dt * 10, dt * 12);
        if (hold == 0) localTravel *= Math.Exp(-dt * 8);
        // Slow sweeps follow the position on the monitor; small reversals also
        // move the miniature mouse without requiring a sweep across the screen.
        Vector travel = new Vector(monitorPosition.X * 5 + localTravel.X, monitorPosition.Y * 5 + localTravel.Y);
        mouseOffset += (travel * grip - mouseOffset) * (1 - Math.Exp(-dt * 32));
        Point leftRest = Mix(IdleLeft, new Point(188, 189), typing);
        Point rightRest = Mix(IdleRight, new Point(233, 193), typing);
        // Subtle chin-prop thinking/inspecting pose when hands pause in Claude / AI / CreativeDesign / EngineeringCad mode
        if ((claudeBlend > 0.4 || aiBlend > 0.4 || creativeDesignBlend > 0.4 || engineeringCadBlend > 0.4)
            && typing < 0.05 && grip < 0.05 && (now - lastKey > 2.0) && (now - lastMove > 2.0) && !beingPetted)
        {
            rightRest = new Point(246, 114);
        }
        double la = Beat(now - leftAt);
        double ra = Beat(now - rightAt);
        leftRest = Mix(leftRest, leftKey, la);
        rightRest = Mix(rightRest, rightKey, ra);
        Point mousePaw = MouseArt.PawTarget + mouseOffset;
        double leftClick = ClickGlow(leftDown, leftClickAt), rightClick = ClickGlow(rightDown, rightClickAt);
        mousePaw.X += (leftClick - rightClick) * 1.6;
        mousePaw.Y += 2.6 * Math.Max(leftClick, rightClick);
        freeLeft = Mix(freeLeft, leftRest, armEase);
        left = Mix(freeLeft, mousePaw, grip);
        right = Mix(right, rightRest, armEase);
        leftActivity = Math.Max(typing, grip);
        rightActivity = typing;

        // Keep eyes tracking the cursor smoothly even while rapidly typing (sweat / anger expressions).
        double tx = pointerKnown ? Math.Tanh((pointer.X - 214) / 155) : 0;
        double ty = pointerKnown ? Math.Tanh((pointer.Y - 85) / 155) : 0;
        if (!pointerKnown && typing > 0)
        {
            double currentKeyX = leftAt >= rightAt ? leftKey.X : rightKey.X;
            tx = Math.Tanh((currentKeyX - 214) / 130) * typing;
            ty = typing;
        }
        gazeX += (tx - gazeX) * eyeEase;
        gazeY += (ty - gazeY) * eyeEase;
    }

    private void AdvanceGamepad(double now, double dt)
    {
        double eyeEase = 1 - Math.Exp(-dt * 14);
        if (idleAction == IdleAction.Sleep)
        {
            double sleepArmEase = 1 - Math.Exp(-dt * 8);
            left = Mix(left, new Point(192, 218), sleepArmEase);
            right = Mix(right, new Point(236, 218), sleepArmEase);
            leftActivity = rightActivity = 0;
            gazeX += (0 - gazeX) * eyeEase;
            gazeY += (0 - gazeY) * eyeEase;
            return;
        }
        // Button intensities: 0.05 s up, hold while down, 0.33 s decay.
        padExpired.Clear();
        foreach (var pair in padDown)
        {
            double intensity = PadIntensity(pair.Key, now);
            pad.Set(pair.Key, intensity);
            if (intensity <= 0 && padUp.ContainsKey(pair.Key)) padExpired.Add(pair.Key);
        }
        foreach (GamepadButton button in padExpired)
        {
            padDown.Remove(button);
            padUp.Remove(button);
        }
        // Paws: each paw works the buttons on its side of the screen, and
        // follows its stick's cap displacement.
        Point newLeft = PadPaw(true, now);
        Point newRight = PadPaw(false, now);
        double armEase = 1 - Math.Exp(-dt * 46);
        left = Mix(left, newLeft, armEase);
        right = Mix(right, newRight, armEase);
        double leftStick = Math.Min(1, pad.RightStick.Length);
        double rightStick = Math.Min(1, pad.LeftStick.Length);
        leftActivity = Math.Max(PadPawActivity(true, now), 0.75 * leftStick);
        rightActivity = Math.Max(PadPawActivity(false, now), 0.75 * rightStick);
        // Gaze: follow cursor when cursor moved recently, otherwise look down at the active gamepad button.
        bool cursorRecent = pointerKnown && now - lastMove < 3.0;
        double tx = cursorRecent ? Math.Tanh((pointer.X - 214) / 155) : Math.Tanh((lastPadKey.X - 214) / 130);
        double ty = cursorRecent ? Math.Tanh((pointer.Y - 85) / 155) : 0.9;
        gazeX += (tx - gazeX) * eyeEase;
        gazeY += (ty - gazeY) * eyeEase;
    }

    private Point PadPaw(bool leftScreen, double now)
    {
        Point basePaw = leftScreen ? PadLeftBase : PadRightBase;
        Point paw = basePaw;
        foreach (var pair in padDown)
        {
            if (IsLeftPadButton(Gamepad, pair.Key) != leftScreen) continue;
            double beat = Beat(now - pair.Value);
            if (beat <= 0) continue;
            Point target = GamepadArt.ButtonPoint(Gamepad, pair.Key);
            paw += (target - basePaw) * 0.24 * beat;
            paw.Y += 1.4 * beat;
        }
        // The paw follows its stick: the screen-left paw works the right
        // stick, the screen-right paw the left stick.
        Vector tilt = leftScreen ? pad.RightStick : pad.LeftStick;
        if (tilt.LengthSquared > 0)
        {
            Vector offset = GamepadArt.StickCapOffset(Gamepad, !leftScreen, tilt);
            paw += offset * 1.2;
        }
        return paw;
    }

    private double PadPawActivity(bool leftScreen, double now)
    {
        double activity = 0;
        foreach (var pair in padDown)
        {
            if (IsLeftPadButton(Gamepad, pair.Key) != leftScreen) continue;
            activity = Math.Max(activity, Beat(now - pair.Value));
        }
        return activity;
    }

    private static double Beat(double age)
    {
        if (age < 0 || age > .24) return 0;
        return age < .065 ? 1 : 1 - Smooth((age - .065) / .175);
    }
    private static double Pulse(double age, double duration)
    {
        if (age < 0 || age > duration) return 0;
        return Math.Min(1, Math.Sin(Math.PI * age / duration) * 1.4);
    }
    private static double Smooth(double a)
    {
        a = Math.Max(0, Math.Min(1, a));
        return a * a * (3 - 2 * a);
    }
    private static Point Mix(Point a, Point b, double k) { return a + (b - a) * k; }

    private void DrawActiveCat(DrawingContext dc, double pawRaised, Action<DrawingContext> between, CatMood mood)
    {
        if (CustomSkinV2 != null)
            SkinV2Renderer.Draw(dc, CustomSkinV2, time, gazeX, gazeY, blink, left, right, leftActivity, rightActivity, pawRaised, between, mood);
        else if (CustomSkin != null)
            CustomSkinArt.Draw(dc, CustomSkin, time, gazeX, gazeY, blink, left, right, leftActivity, rightActivity, pawRaised, between, mood);
        else
            CatArt.DrawStyled(dc, Cat, time, gazeX, gazeY, blink, left, right, leftActivity, rightActivity, pawRaised, between, mood);
    }

    protected override void OnRender(DrawingContext dc)
    {
        dc.PushTransform(new ScaleTransform(ActualWidth / CanvasWidth, ActualHeight / CanvasHeight));

        // While actively petting, paint an invisible (alpha=1) hit-test halo matching the expanded
        // hysteresis zone so transparent margins around the ears/cheeks stay hoverable without
        // flickering back to the OS arrow cursor; once the user moves away, the shield vanishes.
        if (allowPetHand && petZone != PetZone.None && !InPasswordMode && !dragActive)
        {
            double s = Clamp(sleepBlend, 0, 1);
            double highLeft = Smooth((195 - left.Y) / 45);
            double lean = Smooth((157 - left.X) / 50) * (1 - s) * (1 - highLeft);
            double shieldPad = PetHysteresisMargin + 6.0;
            double hx = 214 - 36.8 * lean + Clamp(gazeX, -1, 1) * 3.2 * (1 - s) - 2.0 * s;
            double hy = 86 + (180 - 86) * s;
            dc.DrawEllipse(PetHitShieldBrush, null, new Point(hx, hy), 60.0 + shieldPad, 52.0 + shieldPad * 0.9);
            double bx = 214 - 16.0 * lean;
            double by = 172 + 26.0 * s;
            dc.DrawEllipse(PetHitShieldBrush, null, new Point(bx, by), 60.0 + shieldPad, (66.0 - 20.0 * s) + shieldPad * 0.85);
        }

        double lift = Smooth(dragLiftBlend);
        CatMood mood = new CatMood
        {
            Sweat = sweatBlend,
            Anger = angerBlend,
            Sleep = sleepBlend,
            Crouch = crouchBlend,
            HappyPet = happyPetBlend,
            Impatient = impatientBlend,
            PetNuzzleX = petNuzzleX,
            PetNuzzleY = petNuzzleY,
            ScruffLift = lift,
            DragSwing = dragSwingDeg,
            Groom = groomBlend,
            GroomLick = groomLick,
            GroomSide = activeGroomSide,
            GroomWash = groomWash,
            EarTwitchL = earTwitchL,
            EarTwitchR = earTwitchR,
            Yawn = yawnBlend,
            SlowBlink = slowBlinkBlend,
            Knead = kneadBlend,
            KneadPhase = kneadPhase,
            CatLoaf = loafBlend,
            Stretch = stretchBlend,
            StretchQuiver = stretchQuiver,
            PushLean = pushLeanBlend,
            HeadTiltDeg = headTiltDeg,
            MusicHeadphones = musicHeadphonesBlend,
            MusicSpeaker = musicSpeakerBlend,
            AudioBeat = audioBeatLevel,
            VideoPopcorn = videoPopcornBlend,
            PopcornMunch = popcornMunchBlend,
            ClaudeMode = claudeBlend,
            WorkBuddyMode = workBuddyBlend,
            AiMode = aiBlend,
            AiTool = activeAiTool,
            CodingMode = codingBlend,
            CodingEditor = activeCodingEditor,
            MeetingMode = meetingBlend,
            GamingMode = gamingBlend,
            CreativeDesignMode = creativeDesignBlend,
            EngineeringCadMode = engineeringCadBlend,
            OfficeMode = officeBlend,
            OfficeApp = activeOfficeApp,
            HolidayOutfit = ActiveHolidayOutfit,
            MealReminder = mealReminderBlend,
            HydrateReminder = hydrateReminderBlend,
            CelebrateHeart = celebrateBlend
        };

        bool lifted = lift > 0.005;
        if (lifted)
        {
            dc.PushTransform(new TranslateTransform(0, -6.0 * lift));
            dc.PushTransform(new RotateTransform(dragSwingDeg, 246, 102));
        }

        if (showingGamepad)
        {
            double padDrop = 26.0 * sleepBlend * (1 - lift) - 20.0 * lift;
            DrawActiveCat(dc, lifted ? 0.45 : 0.25,
                delegate(DrawingContext g)
                {
                    if (Math.Abs(padDrop) > .01 || lifted)
                    {
                        g.PushTransform(new TranslateTransform(-9.0 * lift, padDrop));
                        if (lifted) g.PushTransform(new RotateTransform(-8.0 * lift, 214, 175));
                    }
                    GamepadArt.Draw(g, Gamepad, pad);
                    if (Math.Abs(padDrop) > .01 || lifted)
                    {
                        if (lifted) g.Pop();
                        g.Pop();
                    }
                }, mood);
        }
        else
        {
            double lGlow = InPasswordMode ? 0 : ClickGlow(leftDown, leftClickAt);
            double rGlow = InPasswordMode ? 0 : ClickGlow(rightDown, rightClickAt);
            if (!lifted)
            {
                DeskArt.DrawDesk(dc, InPasswordMode ? null : highlights, lGlow, rGlow,
                    Keyboard, Mouse, mouseOffset);
                if (musicSpeakerBlend > 0.02)
                    CatArt.DrawRetroSpeaker(dc, time, musicSpeakerBlend, audioBeatLevel);
                if (pushCupBlend < 0.05)
                {
                    bool rightDeskOccupied = false;
                    if (workBuddyBlend > 0.02) { CatArt.DrawCoffeeMug(dc, time, workBuddyBlend); rightDeskOccupied = true; }
                    if (creativeDesignBlend > 0.02) { CatArt.DrawDesignPalette(dc, time, creativeDesignBlend); rightDeskOccupied = true; }
                    if (engineeringCadBlend > 0.02) { CatArt.DrawCadBlueprint(dc, time, engineeringCadBlend); rightDeskOccupied = true; }
                    if (officeBlend > 0.02 && !rightDeskOccupied) { CatArt.DrawOfficeDeskProp(dc, time, officeBlend); rightDeskOccupied = true; }
                    if (!rightDeskOccupied && ActiveHolidayOutfit != HolidayOutfitKind.None)
                        CatArt.DrawHolidayDeskProp(dc, time, ActiveHolidayOutfit);
                }
                if (codingBlend > 0.02)
                    CatArt.DrawCodingMotes(dc, time, codingBlend);
                DrawActiveCat(dc, -1, null, mood);
                if (ActiveHolidayOutfit != HolidayOutfitKind.None)
                    CatArt.DrawHolidayAmbientParticles(dc, time, ActiveHolidayOutfit);
                if (passwordBlend > .005) DeskArt.DrawPasswordCover(dc, passwordBlend);
            }
            else
            {
                // While lifted by the side-turned nape, draw keyboard & mouse in the `between` layer
                // (in front of the torso, behind the forelegs) so both paws visibly hug them!
                DrawActiveCat(dc, 0.55 * lift,
                    delegate(DrawingContext g)
                    {
                        // Hugged keyboard nestled into the 3/4 side-turned tummy
                        g.PushTransform(new TranslateTransform(-18.0 * lift, -60.0 * lift));
                        g.PushTransform(new RotateTransform(-10.0 * lift, 228, 262));
                        g.PushTransform(new ScaleTransform(1.0 - 0.24 * lift, 1.0 - 0.14 * lift, 228, 262));
                        DeskArt.DrawKeyboard(g, Keyboard, InPasswordMode ? null : highlights);
                        g.Pop();
                        g.Pop();
                        g.Pop();

                        // Hugged mouse pulled inward under the cat's left arm next to the keyboard
                        g.PushTransform(new TranslateTransform(42.0 * lift + mouseOffset.X * (1 - lift), -83.0 * lift + mouseOffset.Y * (1 - lift)));
                        g.PushTransform(new RotateTransform(14.0 * lift, MouseArt.Center.X, MouseArt.Center.Y));
                        g.PushTransform(new ScaleTransform(1.0 - 0.08 * lift, 1.0 - 0.08 * lift, MouseArt.Center.X, MouseArt.Center.Y));
                        MouseArt.Draw(g, Mouse, lGlow, rGlow);
                        g.Pop();
                        g.Pop();
                        g.Pop();
                    }, mood);
            }
        }

        if (lifted)
        {
            CatArt.DrawDangleLines(dc, lift, dragSwingDeg, time);
            dc.Pop();
            dc.Pop();
        }

        if (!lifted && !showingGamepad)
        {
            if (kneadBlend > 0.02)
            {
                CatArt.DrawKneadRipples(dc, left.X, left.Y, kneadPressL, kneadBlend);
                CatArt.DrawKneadRipples(dc, right.X, right.Y, kneadPressR, kneadBlend);
            }
            if (dustBlend > 0.02)
                CatArt.DrawDustMotes(dc, time, dustX, dustY, dustBlend);
            if (yarnBlend > 0.02)
                CatArt.DrawYarnBall(dc, yarnX, yarnY, yarnRot, yarnBlend);
            if (pushCupBlend > 0.02)
                CatArt.DrawPushCup(dc, pushCupX, 224.0, pushCupTilt, pushClink, pushCupBlend);
            if (meetingNotepadBlend > 0.02)
                CatArt.DrawMeetingNotepad(dc, time, meetingNotepadBlend);
            if (videoPopcornBlend > 0.02)
                CatArt.DrawPopcornBucket(dc, time, videoPopcornBlend, popcornMunchBlend, popcornCarryPaw, popcornCarrying);
            if (mealReminderBlend > 0.02)
                CatArt.DrawMealBowl(dc, time, mealReminderBlend);
            if (hydrateReminderBlend > 0.02)
                CatArt.DrawWaterCup(dc, time, hydrateReminderBlend);
        }

        if (sleepBlend > .35 && !lifted)
        {
            CatArt.DrawZzz(dc, time, 258, 144, Smooth((sleepBlend - .35) / .5));
        }
        if (idleAction == IdleAction.HuntBug && !showingGamepad && !lifted)
        {
            if (huntSwatSide < 0) CatArt.DrawSwatTrail(dc, left.X, left.Y, -1, swatFlash);
            else if (huntSwatSide > 0) CatArt.DrawSwatTrail(dc, right.X, right.Y, 1, swatFlash);
            CatArt.DrawBug(dc, bugX, bugY, time, bugHeading, swatFlash);
        }
        for (int i = 0; i < petParticles.Count; ++i)
        {
            PetParticle pt = petParticles[i];
            double p = Clamp((time - pt.Born) / pt.Life, 0, 1);
            double fadeIn = Smooth(p / 0.16);
            double fadeOut = 1.0 - Smooth((p - 0.65) / 0.35);
            double sc = pt.Scale * (0.65 + 0.45 * fadeIn);
            CatArt.DrawPetParticle(dc, pt.IsHeart, pt.X, pt.Y, sc, pt.Rot + Math.Sin(p * Math.PI * 2.0) * 8.0, fadeIn * fadeOut);
        }
        for (int i = 0; i < caps.Count; i++)
        {
            Cap cap = caps[i];
            double age = Math.Max(0, time - cap.Time);
            double progress = age / .89;
            double travel = 1 - Math.Pow(1 - Math.Min(1, Math.Max(0, progress)), 2);
            Point center = new Point(cap.Start.X + cap.Angle * travel, cap.Start.Y - 53 * travel);
            bool newest = i == caps.Count - 1;
            double settle = newest ? Smooth((age - .60) / .42) : 0;
            center = Mix(center, new Point(298, 214), settle);
            double opacity = newest ? 1 - Smooth((age - 5.4) / .4) : 1 - Smooth((progress - .55) / .45);
            DeskArt.DrawCap(dc, cap.Label, center, opacity, cap.Angle * travel * (1 - settle));
        }
        if (IsPetHandVisible)
        {
            bool rubbing = petRubHold > 0.01 && petZone != PetZone.None && !dragActive && !lifted;
            Point napeAnchor = new Point(252, 96 - 6.0 * lift);
            Point handPos = lifted
                ? Mix(pointerKnown ? pointer : napeAnchor, napeAnchor, lift)
                : pointer;
            CatArt.DrawPettingHand(dc, handPos, petVelX, petHandPhase, dragHoldProgress, dragActive || lift > 0.35, rubbing);
        }
        dc.Pop();
    }
}

internal static class KeyLabels
{
    public static string Get(int vk)
    {
        if ((vk >= 48 && vk <= 57) || (vk >= 65 && vk <= 90)) return ((char)vk).ToString();
        if (vk >= 96 && vk <= 105) return (vk - 96).ToString();
        if (vk >= 112 && vk <= 135) return "F" + (vk - 111);
        switch (vk)
        {
            case 8: return "⌫"; case 9: return "Tab"; case 13: return "↵";
            case 16: case 160: case 161: return "⇧";
            case 17: case 162: case 163: return "Ctrl";
            case 18: case 164: case 165: return "Alt";
            case 19: return "Pause"; case 20: return "Caps"; case 27: return "Esc";
            case 32: return "␣"; case 33: return "PgUp"; case 34: return "PgDn";
            case 35: return "End"; case 36: return "Home"; case 37: return "←";
            case 38: return "↑"; case 39: return "→"; case 40: return "↓";
            case 44: return "Prt"; case 45: return "Ins"; case 46: return "Del";
            case 91: case 92: return "Win"; case 93: return "Menu";
            case 106: return "×"; case 107: return "+"; case 109: return "−";
            case 110: case 190: return "."; case 111: case 191: return "/";
            case 144: return "Num"; case 145: return "Scr";
            case 186: return ";"; case 187: return "="; case 188: return ",";
            case 189: return "−"; case 192: return "`"; case 219: return "[";
            case 220: case 226: return "\\"; case 221: return "]"; case 222: return "'";
            default: return null;
        }
    }
}
