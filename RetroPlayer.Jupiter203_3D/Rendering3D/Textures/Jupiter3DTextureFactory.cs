using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using RetroPlayer.Jupiter203_3D.Rendering3D.Core;
using SkiaSharp;

namespace RetroPlayer.Jupiter203_3D.Rendering3D.Textures;

/// <summary>
/// Generates authentic procedural SkiaSharp textures for the 3D Jupiter-203 Stereo cabinet, side cheeks, rear cover, head block, and controls.
/// </summary>
public static class Jupiter3DTextureFactory
{
    /// <summary>
    /// Creates a lacquered mahogany/walnut wood material with horizontal or vertical grain.
    /// </summary>
    public static Material CreateWoodMaterial(bool verticalGrain)
    {
        return SkiaTextureHelper.CreateTexturedMaterial(256, 512, (canvas, w, h) => DrawWoodGrain(canvas, w, h, verticalGrain), isGlossy: true, specularPower: 52.0, specularAlpha: 95);
    }

    /// <summary>
    /// Creates the authentic left cheek panel texture: mahogany wood with upper perforated speaker grille and plain wood below.
    /// </summary>
    public static Material CreateLeftSidePanelMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(512, 1024, (canvas, w, h) => DrawSideCheek(canvas, w, h, isLeftCheek: true), isGlossy: true, specularPower: 42.0, specularAlpha: 65);
    }

    /// <summary>
    /// Creates the authentic right cheek panel texture: mahogany wood with matching upper grille and lower recessed 5-socket DIN-5 niche.
    /// </summary>
    public static Material CreateRightSidePanelMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(512, 1024, (canvas, w, h) => DrawSideCheek(canvas, w, h, isLeftCheek: false), isGlossy: true, specularPower: 42.0, specularAlpha: 65);
    }

    /// <summary>
    /// Creates the authentic Jupiter-203 rear cover texture with top slots, diamond fuse cover, cord compartment, rating plates, and speaker outputs.
    /// </summary>
    public static Material CreateBackPanelMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(1024, 1024, DrawBackCover, isGlossy: false);
    }

    /// <summary>
    /// Creates the upper head block front plate texture with ЮПИТЕР lettering and the Kommunist plant bird emblem.
    /// </summary>
    public static Material CreateHeadBlockUpperMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(512, 160, DrawHeadBlockUpperPlate, isGlossy: true, specularPower: 38.0, specularAlpha: 45);
    }

    /// <summary>
    /// Creates the lower head block cover texture with СТЕРЕО 203 lettering.
    /// </summary>
    public static Material CreateHeadBlockLowerMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(512, 160, DrawHeadBlockLowerPlate, isGlossy: true, specularPower: 38.0, specularAlpha: 45);
    }

    /// <summary>
    /// Creates the front cap texture for fluted knobs with silver chamfer ring and top white pointer line.
    /// </summary>
    public static Material CreateKnobFrontCapMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(256, 256, DrawKnobFrontCap, isGlossy: true, specularPower: 64.0, specularAlpha: 110);
    }

    /// <summary>
    /// Creates the front face texture for the rectangular Record key with its red dot.
    /// </summary>
    public static Material CreateRecordKeyMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(128, 128, DrawRecordKeyFace, isGlossy: false);
    }

    /// <summary>
    /// Renders a translucent reel flange texture for the given ReelStyle using the shared ReelFlangeLibrary.
    /// </summary>
    public static BitmapSource CreateReelFlangeBitmap(ReelStyle style)
    {
        return SkiaTextureHelper.CreateFrozenBitmap(512, 512, (canvas, w, h) =>
        {
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float reelR = w * 0.495f;
            float hubR = reelR * 0.26f;

            ReelFlangeLibrary.RenderFlange(canvas, style, cx, cy, reelR, hubR, angleDeg: 0.0f);

            using SKPaint hubRing = new() { Color = new SKColor(235, 240, 246, 175), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true };
            canvas.DrawCircle(cx, cy, hubR, hubRing);
            canvas.DrawCircle(cx, cy, hubR * 0.58f, hubRing);
        });
    }

    private static void DrawWoodGrain(SKCanvas canvas, int w, int h, bool verticalGrain)
    {
        using (SKShader baseShader = SKShader.CreateLinearGradient(new SKPoint(0, 0), verticalGrain ? new SKPoint(w, 0) : new SKPoint(0, h), new[] { new SKColor(124, 50, 24), new SKColor(98, 38, 18), new SKColor(80, 30, 14), new SKColor(112, 44, 22) }, new[] { 0.0f, 0.35f, 0.70f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint basePaint = new() { Shader = baseShader })
        {
            canvas.DrawRect(0, 0, w, h, basePaint);
        }

        using SKPaint streakDark = new() { Color = new SKColor(34, 10, 4, 68), StrokeWidth = 2.2f, IsAntialias = true };
        using SKPaint streakLight = new() { Color = new SKColor(162, 76, 38, 36), StrokeWidth = 1.6f, IsAntialias = true };

        int count = verticalGrain ? w : h;
        for (int i = 0; i < count; i += 4)
        {
            float jitter = MathF.Sin(i * 0.13f) * 3.0f;
            SKPaint p = (i / 4) % 3 == 0 ? streakLight : streakDark;
            if (verticalGrain)
            {
                canvas.DrawLine(i, 0, i + jitter, h, p);
            }
            else
            {
                canvas.DrawLine(0, i, w, i + jitter, p);
            }
        }
    }

    private static void DrawSideCheek(SKCanvas canvas, int w, int h, bool isLeftCheek)
    {
        DrawWoodGrain(canvas, w, h, verticalGrain: true);

        // Upper perforated speaker grille identical in size and position on both left and right cheeks
        float padX = w * 0.14f;
        SKRect grilleRect = new(padX, h * 0.065f, w - padX, h * 0.565f);
        DrawPerforatedSpeakerGrille(canvas, grilleRect);

        if (isLeftCheek)
        {
            return;
        }

        // Right cheek lower recessed niche with 5 DIN-5 sockets per Jupiter-203 manual (Fig. 2)
        SKRect nicheRect = new(padX, h * 0.675f, w - padX, h * 0.915f);
        DrawRightFiveSocketNiche(canvas, nicheRect);
    }

    private static void DrawPerforatedSpeakerGrille(SKCanvas canvas, SKRect rect)
    {
        using (SKPaint dropShadow = new() { Color = new SKColor(14, 6, 4, 145), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(rect.Left + 3.0f, rect.Top + 4.0f, rect.Right + 5.0f, rect.Bottom + 5.0f), 10.0f, 10.0f, dropShadow);
        }

        using (SKShader frameShader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Right, rect.Bottom), new[] { new SKColor(46, 48, 52), new SKColor(22, 23, 26), new SKColor(14, 15, 18) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint framePaint = new() { Shader = frameShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, 8.0f, 8.0f, framePaint);
        }

        using (SKPaint outerRim = new() { Color = new SKColor(92, 96, 104, 150), Style = SKPaintStyle.Stroke, StrokeWidth = 2.4f, IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, 8.0f, 8.0f, outerRim);
        }

        SKRect innerField = new(rect.Left + 18.0f, rect.Top + 18.0f, rect.Right - 18.0f, rect.Bottom - 18.0f);
        using (SKPaint fieldPaint = new() { Color = new SKColor(28, 30, 34), IsAntialias = true })
        {
            canvas.DrawRoundRect(innerField, 4.0f, 4.0f, fieldPaint);
        }

        const int cols = 5;
        const int rows = 14;
        float cellW = innerField.Width / cols;
        float cellH = innerField.Height / rows;
        float holeR = MathF.Min(cellW, cellH) * 0.34f;

        using SKPaint holeRim = new() { Color = new SKColor(72, 76, 82), Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, IsAntialias = true };
        using SKPaint holeVoid = new() { Color = new SKColor(7, 8, 10), IsAntialias = true };
        using SKPaint holeShade = new() { Color = new SKColor(16, 18, 20), IsAntialias = true };

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                float cx = innerField.Left + (c + 0.5f) * cellW;
                float cy = innerField.Top + (r + 0.5f) * cellH;
                canvas.DrawCircle(cx, cy, holeR + 1.0f, holeShade);
                canvas.DrawCircle(cx, cy, holeR, holeVoid);
                canvas.DrawCircle(cx, cy, holeR, holeRim);
            }
        }
    }

    private static void DrawRightFiveSocketNiche(SKCanvas canvas, SKRect rect)
    {
        // Outer black beveled collar frame
        using (SKPaint outerShadow = new() { Color = new SKColor(12, 6, 4, 155), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(rect.Left + 3.0f, rect.Top + 4.0f, rect.Right + 5.0f, rect.Bottom + 5.0f), 10.0f, 10.0f, outerShadow);
        }

        using (SKPaint bezelPaint = new() { Color = new SKColor(22, 23, 26), IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, 8.0f, 8.0f, bezelPaint);
        }

        using (SKPaint bezelRim = new() { Color = new SKColor(88, 92, 98), Style = SKPaintStyle.Stroke, StrokeWidth = 2.4f, IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, 8.0f, 8.0f, bezelRim);
        }

        // Deep recessed dark cavity walls
        SKRect cavity = new(rect.Left + 14.0f, rect.Top + 14.0f, rect.Right - 14.0f, rect.Bottom - 14.0f);
        using (SKPaint cavityPaint = new() { Color = new SKColor(14, 15, 18), IsAntialias = true })
        {
            canvas.DrawRoundRect(cavity, 4.0f, 4.0f, cavityPaint);
        }

        // Recessed light warm-silver connector plate (left = front, right = back)
        SKRect plate = new(cavity.Left + 16.0f, cavity.Top + 18.0f, cavity.Right - 8.0f, cavity.Bottom - 12.0f);
        using (SKShader plateShader = SKShader.CreateLinearGradient(new SKPoint(plate.Left, plate.Top), new SKPoint(plate.Right, plate.Bottom), new[] { new SKColor(198, 195, 186), new SKColor(178, 175, 166), new SKColor(156, 154, 146) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint platePaint = new() { Shader = plateShader })
        {
            canvas.DrawRect(plate, platePaint);
        }

        using SKPaint ink = new() { Color = new SKColor(22, 24, 26), Style = SKPaintStyle.Stroke, StrokeWidth = 2.2f, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };
        SKFont romanFont = DeckFonts.GetSans(16.0f, true);
        const float dinR = 20.5f;

        // Top row (2 sockets): 2 = Mic I, 4 = Mic II
        float topY = plate.Top + plate.Height * 0.36f;
        float mic1X = plate.Left + plate.Width * 0.34f;
        float mic2X = plate.Left + plate.Width * 0.67f;

        DrawDin5Socket(canvas, mic1X, topY, dinR);
        DrawDin5Socket(canvas, mic2X, topY, dinR);

        float topLabelY = topY - dinR - 14.0f;
        DeckFonts.DrawText(canvas, "I", mic1X - 18.0f, topLabelY + 5.0f, romanFont, new SKColor(22, 24, 26), SKTextAlign.Center);
        DrawMicrophoneSymbol(canvas, (mic1X + mic2X) * 0.5f, topLabelY, ink);
        DeckFonts.DrawText(canvas, "II", mic2X + 18.0f, topLabelY + 5.0f, romanFont, new SKColor(22, 24, 26), SKTextAlign.Center);

        // Bottom row (3 sockets): 1 = Amplifier in, 3 = Radio/Line out, 5 = Turntable/Line rec
        float botY = plate.Top + plate.Height * 0.74f;
        float ampX = plate.Left + plate.Width * 0.19f;
        float radioX = plate.Left + plate.Width * 0.50f;
        float phonoX = plate.Left + plate.Width * 0.81f;

        DrawDin5Socket(canvas, ampX, botY, dinR);
        DrawDin5Socket(canvas, radioX, botY, dinR);
        DrawDin5Socket(canvas, phonoX, botY, dinR);

        float botIconY = botY - dinR - 14.0f;
        DrawAmplifierInSymbol(canvas, ampX, botIconY, ink);
        DrawRadioUniversalSymbol(canvas, radioX, botIconY, ink);
        DrawPhonoCircleSymbol(canvas, phonoX, botIconY, ink);
    }

    private static void DrawDin5Socket(SKCanvas canvas, float cx, float cy, float radius)
    {
        using (SKPaint housing = new() { Color = new SKColor(20, 21, 24), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, housing);
        }

        using (SKPaint rim = new() { Color = new SKColor(72, 76, 82), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, rim);
        }

        using (SKPaint well = new() { Color = new SKColor(9, 10, 12), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius * 0.72f, well);
        }

        using SKPaint pinHole = new() { Color = new SKColor(156, 136, 94), IsAntialias = true };
        float pinOrbit = radius * 0.44f;
        for (int i = 0; i < 5; i++)
        {
            float rad = (-180.0f + i * 45.0f) * (MathF.PI / 180.0f);
            canvas.DrawCircle(cx + MathF.Cos(rad) * pinOrbit, cy + MathF.Sin(rad) * pinOrbit, 2.2f, pinHole);
        }
    }

    private static void DrawDin2SpeakerSocket(SKCanvas canvas, float cx, float cy, float radius)
    {
        using (SKPaint wellShadow = new() { Color = new SKColor(10, 11, 13), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius + 4.0f, wellShadow);
        }

        using (SKPaint housing = new() { Color = new SKColor(28, 30, 34), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, housing);
        }

        using (SKPaint rim = new() { Color = new SKColor(88, 92, 98), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, rim);
        }

        using SKPaint slot = new() { Color = new SKColor(6, 7, 8), IsAntialias = true };
        canvas.DrawRect(cx - radius * 0.44f, cy - 2.6f, radius * 0.44f, 5.2f, slot);
        canvas.DrawCircle(cx + radius * 0.28f, cy, 3.6f, slot);
    }

    private static void DrawMicrophoneSymbol(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        canvas.DrawCircle(cx, cy - 2.0f, 6.5f, paint);
        canvas.DrawLine(cx, cy + 4.5f, cx, cy + 12.0f, paint);
        canvas.DrawLine(cx - 5.0f, cy + 12.0f, cx + 5.0f, cy + 12.0f, paint);
    }

    private static void DrawAmplifierInSymbol(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        canvas.DrawCircle(cx + 5.0f, cy, 7.0f, paint);
        canvas.DrawLine(cx - 11.0f, cy, cx + 1.0f, cy, paint);
        canvas.DrawLine(cx - 3.0f, cy - 4.0f, cx + 1.0f, cy, paint);
        canvas.DrawLine(cx - 3.0f, cy + 4.0f, cx + 1.0f, cy, paint);
    }

    private static void DrawRadioUniversalSymbol(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        canvas.DrawCircle(cx - 8.0f, cy, 6.0f, paint);
        canvas.DrawLine(cx - 2.0f, cy, cx + 4.0f, cy, paint);
        canvas.DrawRect(cx + 5.0f, cy - 5.5f, 11.0f, 11.0f, paint);
        canvas.DrawLine(cx + 10.5f, cy - 5.5f, cx + 10.5f, cy - 11.5f, paint);
    }

    private static void DrawPhonoCircleSymbol(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        canvas.DrawCircle(cx, cy, 7.5f, paint);
    }

    private static void DrawSpeakerSymbol(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        using SKPath path = new();
        path.MoveTo(cx - 9.0f, cy - 4.5f);
        path.LineTo(cx - 2.0f, cy - 4.5f);
        path.LineTo(cx + 7.5f, cy - 11.0f);
        path.LineTo(cx + 7.5f, cy + 11.0f);
        path.LineTo(cx - 2.0f, cy + 4.5f);
        path.LineTo(cx - 9.0f, cy + 4.5f);
        path.Close();
        canvas.DrawPath(path, paint);
    }

    private static void DrawBackCover(SKCanvas canvas, int w, int h)
    {
        using (SKShader bgShader = SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(w, h), new[] { new SKColor(40, 42, 46), new SKColor(30, 32, 35), new SKColor(24, 26, 29) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bgPaint = new() { Shader = bgShader })
        {
            canvas.DrawRect(0, 0, w, h, bgPaint);
        }

        using (SKPaint rimPaint = new() { Color = new SKColor(68, 72, 78), Style = SKPaintStyle.Stroke, StrokeWidth = 4.0f })
        {
            canvas.DrawRect(4.0f, 4.0f, w - 8.0f, h - 8.0f, rimPaint);
        }

        // 4 slotted mounting screws at corners
        DrawSlottedScrew(canvas, 54.0f, 108.0f, 11.0f);
        DrawSlottedScrew(canvas, w - 54.0f, 108.0f, 11.0f);
        DrawSlottedScrew(canvas, 54.0f, h - 180.0f, 11.0f);
        DrawSlottedScrew(canvas, w - 54.0f, h - 180.0f, 11.0f);

        // Top ventilation row across left half + top-right 4 slots
        DrawVentSlotGrid(canvas, 28.0f, 24.0f, rows: 1, cols: 16, slotW: 13.0f, slotH: 88.0f, gapX: 30.0f, gapY: 96.0f, warmBackplateHint: true);
        DrawVentSlotGrid(canvas, 848.0f, 24.0f, rows: 1, cols: 4, slotW: 13.0f, slotH: 88.0f, gapX: 30.0f, gapY: 96.0f, warmBackplateHint: false);

        // Diamond-shaped fuse cover (1А 220В)
        DrawDiamondFuseCover(canvas, 676.0f, 112.0f);

        // Left 3x3 slots & right 3x12 upper + 2x12 lower slot banks
        DrawVentSlotGrid(canvas, 34.0f, 260.0f, rows: 3, cols: 3, slotW: 11.0f, slotH: 72.0f, gapX: 20.0f, gapY: 96.0f, warmBackplateHint: false);
        DrawVentSlotGrid(canvas, 554.0f, 250.0f, rows: 3, cols: 12, slotW: 13.0f, slotH: 76.0f, gapX: 33.0f, gapY: 98.0f, warmBackplateHint: false);
        DrawVentSlotGrid(canvas, 554.0f, 640.0f, rows: 2, cols: 12, slotW: 13.0f, slotH: 76.0f, gapX: 33.0f, gapY: 98.0f, warmBackplateHint: false);

        // Upper-left cable compartment lid with alignment dots
        DrawCordCompartmentLid(canvas, new SKRect(146.0f, 184.0f, 494.0f, 628.0f));

        // Soviet State Quality Mark + specification plate + warning plate
        DrawStateQualityMark(canvas, 174.0f, 756.0f, 24.0f);
        DrawSpecificationPlate(canvas, new SKRect(240.0f, 668.0f, 480.0f, 788.0f));
        DrawWarningPlate(canvas, new SKRect(240.0f, 810.0f, 480.0f, 946.0f));

        // Bottom-right dual speaker DIN-2 outputs (II [speaker] I)
        DrawRearSpeakerOutputs(canvas, new SKRect(692.0f, 870.0f, 944.0f, 982.0f));
    }

    private static void DrawSlottedScrew(SKCanvas canvas, float cx, float cy, float radius)
    {
        using (SKPaint recess = new() { Color = new SKColor(12, 13, 15), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius + 3.0f, recess);
        }

        using (SKPaint head = new() { Color = new SKColor(174, 172, 160), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, head);
        }

        using SKPaint slot = new() { Color = new SKColor(28, 30, 32), StrokeWidth = 2.6f, IsAntialias = true };
        canvas.DrawLine(cx - radius * 0.7f, cy - 2.0f, cx + radius * 0.7f, cy + 2.0f, slot);
    }

    private static void DrawDiamondFuseCover(SKCanvas canvas, float cx, float cy)
    {
        SKColor ink = new(226, 228, 232);
        using (SKPaint iconPaint = new() { Color = ink, Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true })
        {
            canvas.DrawRect(cx - 86.0f, cy - 92.0f, 26.0f, 12.0f, iconPaint);
            canvas.DrawLine(cx - 94.0f, cy - 86.0f, cx - 52.0f, cy - 86.0f, iconPaint);
            canvas.DrawLine(cx - 94.0f, cy - 72.0f, cx + 82.0f, cy - 72.0f, iconPaint);
        }

        SKFont font = DeckFonts.GetSans(16.0f, true);
        DeckFonts.DrawText(canvas, "1А  220В", cx + 24.0f, cy - 80.0f, font, ink, SKTextAlign.Center);

        // Circular recessed pocket with diamond-shaped screw-mounted plastic cap
        using (SKPaint well = new() { Color = new SKColor(18, 19, 22), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 56.0f, well);
        }

        using SKPath diamond = new();
        diamond.MoveTo(cx - 88.0f, cy);
        diamond.QuadTo(cx - 34.0f, cy - 52.0f, cx, cy - 52.0f);
        diamond.QuadTo(cx + 34.0f, cy - 52.0f, cx + 88.0f, cy);
        diamond.QuadTo(cx + 34.0f, cy + 52.0f, cx, cy + 52.0f);
        diamond.QuadTo(cx - 34.0f, cy + 52.0f, cx - 88.0f, cy);
        diamond.Close();

        using (SKShader capShader = SKShader.CreateLinearGradient(new SKPoint(cx - 60.0f, cy - 50.0f), new SKPoint(cx + 60.0f, cy + 50.0f), new[] { new SKColor(58, 62, 68), new SKColor(28, 30, 34) }, SKShaderTileMode.Clamp))
        using (SKPaint capPaint = new() { Shader = capShader, IsAntialias = true })
        {
            canvas.DrawPath(diamond, capPaint);
        }

        using (SKPaint capRim = new() { Color = new SKColor(96, 100, 108), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true })
        {
            canvas.DrawPath(diamond, capRim);
        }

        DrawSlottedScrew(canvas, cx - 68.0f, cy, 6.5f);
        DrawSlottedScrew(canvas, cx + 68.0f, cy, 6.5f);
    }

    private static void DrawVentSlotGrid(SKCanvas canvas, float startX, float startY, int rows, int cols, float slotW, float slotH, float gapX, float gapY, bool warmBackplateHint)
    {
        using SKPaint darkVoid = new() { Color = new SKColor(10, 11, 13), IsAntialias = true };
        using SKPaint innerMetal = new() { Color = new SKColor(92, 96, 102, 130), IsAntialias = true };
        using SKPaint tanHint = new() { Color = new SKColor(168, 128, 92, 135), IsAntialias = true };
        using SKPaint greenHint = new() { Color = new SKColor(72, 126, 68, 135), IsAntialias = true };
        using SKPaint slotRim = new() { Color = new SKColor(64, 68, 74), Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true };

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                float x = startX + c * gapX;
                float y = startY + r * gapY;
                SKRect slot = new(x, y, x + slotW, y + slotH);
                float cr = slotW * 0.48f;

                canvas.DrawRoundRect(slot, cr, cr, darkVoid);

                canvas.Save();
                using (SKRoundRect clip = new(slot, cr, cr))
                {
                    canvas.ClipRoundRect(clip);
                }

                if (warmBackplateHint)
                {
                    if (cols > 6 && c > 4 && c < 13)
                    {
                        canvas.DrawRect(x, y + slotH * 0.14f, slotW, slotH * 0.78f, tanHint);
                    }
                    else if (cols == 4 && (c == 1 || c == 2))
                    {
                        canvas.DrawRect(x, y + slotH * 0.14f, slotW, slotH * 0.78f, greenHint);
                    }
                    else
                    {
                        canvas.DrawRect(x, y + slotH * 0.22f, slotW, slotH * 0.56f, innerMetal);
                    }
                }
                else if ((r + c) % 3 == 0)
                {
                    canvas.DrawRect(x, y + slotH * 0.22f, slotW, slotH * 0.48f, innerMetal);
                }

                canvas.Restore();
                canvas.DrawRoundRect(slot, cr, cr, slotRim);
            }
        }
    }

    private static void DrawCordCompartmentLid(SKCanvas canvas, SKRect rect)
    {
        using (SKPaint recess = new() { Color = new SKColor(16, 17, 19), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(rect.Left - 5.0f, rect.Top - 5.0f, rect.Right + 5.0f, rect.Bottom + 5.0f), 8.0f, 8.0f, recess);
        }

        using (SKShader lidShader = SKShader.CreateLinearGradient(new SKPoint(rect.Left, rect.Top), new SKPoint(rect.Right, rect.Bottom), new[] { new SKColor(46, 48, 54), new SKColor(34, 36, 40) }, SKShaderTileMode.Clamp))
        using (SKPaint lidPaint = new() { Shader = lidShader, IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, 6.0f, 6.0f, lidPaint);
        }

        using (SKPaint rim = new() { Color = new SKColor(78, 82, 88), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(rect, 6.0f, 6.0f, rim);
        }

        using (SKPaint latchPaint = new() { Color = new SKColor(22, 23, 26), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(rect.MidX - 108.0f, rect.Top + 10.0f, rect.MidX - 40.0f, rect.Top + 26.0f), 3.0f, 3.0f, latchPaint);
            canvas.DrawRoundRect(new SKRect(rect.MidX + 40.0f, rect.Top + 10.0f, rect.MidX + 108.0f, rect.Top + 26.0f), 3.0f, 3.0f, latchPaint);
        }

        DrawSlottedScrew(canvas, rect.MidX, rect.Top + 22.0f, 11.0f);

        using (SKPaint notch = new() { Color = new SKColor(12, 13, 15), IsAntialias = true })
        {
            canvas.DrawCircle(rect.MidX + 78.0f, rect.Bottom - 2.0f, 14.0f, notch);
        }

        // White alignment pin dots framing the compartment lid
        using SKPaint dotPaint = new() { Color = new SKColor(216, 220, 226), IsAntialias = true };
        canvas.DrawCircle(rect.MidX, rect.Top - 16.0f, 4.5f, dotPaint);
        canvas.DrawCircle(rect.MidX, rect.Bottom + 16.0f, 4.5f, dotPaint);
        canvas.DrawCircle(rect.Left - 16.0f, rect.Top + 88.0f, 4.5f, dotPaint);
        canvas.DrawCircle(rect.Left - 16.0f, rect.Bottom - 88.0f, 4.5f, dotPaint);
        canvas.DrawCircle(rect.Right + 16.0f, rect.Top + 88.0f, 4.5f, dotPaint);
        canvas.DrawCircle(rect.Right + 16.0f, rect.Bottom - 88.0f, 4.5f, dotPaint);
    }

    private static void DrawStateQualityMark(SKCanvas canvas, float cx, float cy, float r)
    {
        using SKPaint stroke = new() { Color = new SKColor(220, 224, 230), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true };
        using SKPath pentagon = new();
        for (int i = 0; i < 5; i++)
        {
            float rad = (-90.0f + i * 72.0f) * (MathF.PI / 180.0f);
            float px = cx + MathF.Cos(rad) * r;
            float py = cy + MathF.Sin(rad) * r;
            if (i == 0)
            {
                pentagon.MoveTo(px, py);
            }
            else
            {
                pentagon.LineTo(px, py);
            }
        }
        pentagon.Close();
        canvas.DrawPath(pentagon, stroke);

        canvas.DrawCircle(cx, cy, r * 0.62f, stroke);
        canvas.DrawLine(cx - r * 0.42f, cy, cx + r * 0.42f, cy, stroke);
        canvas.DrawLine(cx, cy - r * 0.42f, cx, cy + r * 0.42f, stroke);
    }

    private static void DrawSpecificationPlate(SKCanvas canvas, SKRect rect)
    {
        DrawFramedPlateBox(canvas, rect);

        SKFont font = DeckFonts.GetSans(12.5f, true);
        SKColor ink = new(226, 228, 232);
        float x = rect.Left + 14.0f;
        float y = rect.Top + 24.0f;

        DeckFonts.DrawText(canvas, "магнитофон юпитер 203 стерео", x, y, font, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "тип УСМ-24 гост 12392-71", x, y + 20.0f, font, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "~ 220В  50 Гц", x, y + 40.0f, font, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "дата выпуска   1983г.", x, y + 62.0f, font, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "цена: 480 р.", x, y + 84.0f, font, ink, SKTextAlign.Left);
    }

    private static void DrawWarningPlate(SKCanvas canvas, SKRect rect)
    {
        DrawFramedPlateBox(canvas, rect);

        SKFont bold = DeckFonts.GetSans(12.5f, true);
        SKFont small = DeckFonts.GetSans(11.5f, false);
        SKColor ink = new(226, 228, 232);
        float x = rect.Left + 14.0f;
        float y = rect.Top + 24.0f;

        DeckFonts.DrawText(canvas, "ВНИМАНИЕ!", x, y, bold, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "ОПАСНОЕ НАПРЯЖЕНИЕ!", x, y + 20.0f, bold, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "Запрещается включать в", x, y + 46.0f, small, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "сеть со снятой задней стен-", x, y + 64.0f, small, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "кой.", x, y + 82.0f, small, ink, SKTextAlign.Left);

        SKRect boltBox = new(rect.Right - 52.0f, rect.Top + 12.0f, rect.Right - 14.0f, rect.Top + 56.0f);
        using (SKPaint boxFill = new() { Color = ink, IsAntialias = true })
        {
            canvas.DrawRect(boltBox, boxFill);
        }

        using SKPath bolt = new();
        float bx = boltBox.MidX;
        float by = boltBox.Top + 5.0f;
        bolt.MoveTo(bx + 4.0f, by);
        bolt.LineTo(bx - 6.0f, by + 16.0f);
        bolt.LineTo(bx + 1.0f, by + 16.0f);
        bolt.LineTo(bx - 3.0f, by + 34.0f);
        bolt.LineTo(bx + 9.0f, by + 13.0f);
        bolt.LineTo(bx + 2.0f, by + 13.0f);
        bolt.Close();

        using SKPaint boltPaint = new() { Color = new SKColor(22, 23, 26), IsAntialias = true };
        canvas.DrawPath(bolt, boltPaint);
    }

    private static void DrawFramedPlateBox(SKCanvas canvas, SKRect rect)
    {
        using (SKPaint fill = new() { Color = new SKColor(22, 23, 26) })
        {
            canvas.DrawRect(rect, fill);
        }

        using SKPaint border = new() { Color = new SKColor(210, 214, 220), Style = SKPaintStyle.Stroke, StrokeWidth = 2.4f };
        canvas.DrawRect(rect, border);
    }

    private static void DrawRearSpeakerOutputs(SKCanvas canvas, SKRect rect)
    {
        DrawFramedPlateBox(canvas, rect);

        SKColor ink = new(226, 228, 232);
        SKFont romanFont = DeckFonts.GetSans(18.0f, true);
        using SKPaint speakerPaint = new() { Color = ink, Style = SKPaintStyle.Stroke, StrokeWidth = 2.2f, IsAntialias = true };

        float labelY = rect.Top + 26.0f;
        float leftX = rect.Left + rect.Width * 0.27f;
        float rightX = rect.Left + rect.Width * 0.73f;
        float socketY = rect.Top + rect.Height * 0.65f;

        DeckFonts.DrawText(canvas, "II", leftX, labelY, romanFont, ink, SKTextAlign.Center);
        DrawSpeakerSymbol(canvas, rect.MidX, labelY - 6.0f, speakerPaint);
        DeckFonts.DrawText(canvas, "I", rightX, labelY, romanFont, ink, SKTextAlign.Center);

        DrawDin2SpeakerSocket(canvas, leftX, socketY, 24.0f);
        DrawDin2SpeakerSocket(canvas, rightX, socketY, 24.0f);
    }

    private static void DrawHeadBlockUpperPlate(SKCanvas canvas, int w, int h)
    {
        using (SKShader bg = SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(0, h), new[] { new SKColor(38, 40, 44), new SKColor(24, 25, 28) }, SKShaderTileMode.Clamp))
        using (SKPaint bgPaint = new() { Shader = bg })
        {
            canvas.DrawRect(0, 0, w, h, bgPaint);
        }

        using (SKPaint rim = new() { Color = new SKColor(125, 130, 138, 130), Style = SKPaintStyle.Stroke, StrokeWidth = 2.2f })
        {
            canvas.DrawRoundRect(new SKRect(4, 4, w - 4, h - 4), 8.0f, 8.0f, rim);
        }

        using SKTypeface serifBold = SKTypeface.FromFamilyName("Georgia", SKFontStyle.Bold);
        using SKFont brandFont = new(serifBold, 36.0f) { Subpixel = true };
        SKFontMetrics metrics = brandFont.Metrics;
        float baselineY = h * 0.5f - (metrics.Ascent + metrics.Descent) * 0.5f + 2.0f;

        using (SKPaint textPaint = new() { Color = new SKColor(238, 240, 244), IsAntialias = true })
        {
            float x = 42.0f;
            foreach (char ch in "ЮПИТЕР")
            {
                string s = ch.ToString();
                canvas.DrawText(s, x, baselineY, SKTextAlign.Left, brandFont, textPaint);
                x += brandFont.MeasureText(s) + 10.0f;
            }
        }

        DrawKommunistBirdEmblem(canvas, w - 74.0f, h * 0.5f, 54.0f);
    }

    private static void DrawKommunistBirdEmblem(SKCanvas canvas, float cx, float cy, float size)
    {
        float half = size * 0.5f;
        SKRect frame = new(cx - half, cy - half, cx + half, cy + half);

        using (SKPaint border = new() { Color = new SKColor(234, 236, 240), Style = SKPaintStyle.Stroke, StrokeWidth = 2.6f, IsAntialias = true })
        {
            canvas.DrawRoundRect(frame, 4.0f, 4.0f, border);
        }

        using SKPath bird = new();
        bird.MoveTo(cx - half * 0.52f, cy - half * 0.62f);
        bird.QuadTo(cx - half * 0.16f, cy - half * 0.66f, cx - half * 0.12f, cy - half * 0.36f);
        bird.QuadTo(cx + half * 0.08f, cy + half * 0.04f, cx + half * 0.56f, cy - half * 0.16f);
        bird.QuadTo(cx + half * 0.44f, cy + half * 0.48f, cx - half * 0.06f, cy + half * 0.48f);
        bird.QuadTo(cx - half * 0.44f, cy + half * 0.46f, cx - half * 0.48f, cy - half * 0.04f);
        bird.LineTo(cx - half * 0.56f, cy - half * 0.34f);
        bird.Close();

        using SKPaint birdFill = new() { Color = new SKColor(235, 238, 242), IsAntialias = true };
        canvas.DrawPath(bird, birdFill);

        using SKPaint eyeCut = new() { Color = new SKColor(26, 27, 30), IsAntialias = true };
        canvas.DrawCircle(cx - half * 0.28f, cy - half * 0.38f, 3.0f, eyeCut);
    }

    private static void DrawHeadBlockLowerPlate(SKCanvas canvas, int w, int h)
    {
        using (SKShader bg = SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(0, h), new[] { new SKColor(38, 40, 44), new SKColor(20, 21, 24) }, SKShaderTileMode.Clamp))
        using (SKPaint bgPaint = new() { Shader = bg })
        {
            canvas.DrawRect(0, 0, w, h, bgPaint);
        }

        using (SKPaint rim = new() { Color = new SKColor(125, 130, 138, 130), Style = SKPaintStyle.Stroke, StrokeWidth = 2.2f })
        {
            canvas.DrawRoundRect(new SKRect(4, 4, w - 4, h - 4), 8.0f, 8.0f, rim);
        }

        SKFont font = DeckFonts.GetSans(28.0f, true);
        float baselineY = h - 30.0f;
        SKColor ink = new(236, 238, 242);

        using (SKPaint paint = new() { Color = ink, IsAntialias = true })
        {
            float x = 38.0f;
            foreach (char ch in "СТЕРЕО")
            {
                string s = ch.ToString();
                canvas.DrawText(s, x, baselineY, SKTextAlign.Left, font, paint);
                x += font.MeasureText(s) + 3.5f;
            }
        }

        DeckFonts.DrawText(canvas, "203", w - 38.0f, baselineY, font, ink, SKTextAlign.Right);
    }

    private static void DrawKnobFrontCap(SKCanvas canvas, int w, int h)
    {
        float cx = w * 0.5f;
        float cy = h * 0.5f;
        float outerR = w * 0.49f;

        using (SKShader chrome = SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(w, h), new[] { new SKColor(242, 245, 250), new SKColor(120, 126, 134), new SKColor(232, 236, 242) }, new[] { 0.0f, 0.52f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint chromePaint = new() { Shader = chrome, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, outerR, chromePaint);
        }

        float capR = outerR * 0.85f;
        using (SKShader cap = SKShader.CreateLinearGradient(new SKPoint(cx, cy - capR), new SKPoint(cx, cy + capR), new[] { new SKColor(48, 50, 56), new SKColor(18, 19, 22) }, SKShaderTileMode.Clamp))
        using (SKPaint capPaint = new() { Shader = cap, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, capR, capPaint);
        }

        // Top-pointing white index mark (rotated via RotateTransform3D in 3D scene)
        using SKPaint pointer = new() { Color = new SKColor(244, 246, 250), StrokeWidth = 11.0f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        canvas.DrawLine(cx, cy - capR * 0.45f, cx, cy - outerR * 0.96f, pointer);
    }

    private static void DrawRecordKeyFace(SKCanvas canvas, int w, int h)
    {
        using (SKShader bg = SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(0, h), new[] { new SKColor(42, 44, 50), new SKColor(20, 21, 24) }, SKShaderTileMode.Clamp))
        using (SKPaint bgPaint = new() { Shader = bg })
        {
            canvas.DrawRect(0, 0, w, h, bgPaint);
        }

        using (SKPaint rim = new() { Color = new SKColor(92, 96, 104), Style = SKPaintStyle.Stroke, StrokeWidth = 4.0f })
        {
            canvas.DrawRect(2, 2, w - 4, h - 4, rim);
        }

        using SKPaint redDot = new() { Color = new SKColor(225, 38, 32), IsAntialias = true };
        canvas.DrawCircle(w * 0.5f, h * 0.5f, w * 0.22f, redDot);
    }
}