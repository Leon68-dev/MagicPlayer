using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using RetroPlayer.Jupiter203_3D.Rendering3D.Core;
using SkiaSharp;

namespace RetroPlayer.Jupiter203_3D.Rendering3D.Textures;

/// <summary>
/// Generates authentic procedural SkiaSharp textures for the 3D Jupiter-203 Stereo cabinet, side panels, rear cover, head block, and controls.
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
    /// Creates the authentic left cheek panel texture: mahogany frame, ribbed horizontal louvers, and silver niche with speaker I/II + headphone sockets.
    /// </summary>
    public static Material CreateLeftSidePanelMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(512, 1024, (canvas, w, h) => DrawSideCheek(canvas, w, h, isLeftCheek: true), isGlossy: true, specularPower: 42.0, specularAlpha: 65);
    }

    /// <summary>
    /// Creates the authentic right cheek panel texture: mahogany frame, ribbed horizontal louvers, and silver niche with 4 DIN-5 sockets.
    /// </summary>
    public static Material CreateRightSidePanelMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(512, 1024, (canvas, w, h) => DrawSideCheek(canvas, w, h, isLeftCheek: false), isGlossy: true, specularPower: 42.0, specularAlpha: 65);
    }

    /// <summary>
    /// Creates the authentic rear cover texture with screws, cord compartment, fuse/voltage dial, ventilation slots, rating plates, and output switch.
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
        using (SKShader baseShader = SKShader.CreateLinearGradient(new SKPoint(0, 0), verticalGrain ? new SKPoint(w, 0) : new SKPoint(0, h), new[] { new SKColor(118, 46, 24), new SKColor(96, 36, 18), new SKColor(78, 28, 14), new SKColor(108, 42, 22) }, new[] { 0.0f, 0.35f, 0.70f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint basePaint = new() { Shader = baseShader })
        {
            canvas.DrawRect(0, 0, w, h, basePaint);
        }

        using SKPaint streakDark = new() { Color = new SKColor(34, 10, 4, 72), StrokeWidth = 2.2f, IsAntialias = true };
        using SKPaint streakLight = new() { Color = new SKColor(156, 72, 38, 36), StrokeWidth = 1.6f, IsAntialias = true };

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

        // Wooden frame border around the recessed side panel inset
        float padX = w * 0.14f;
        float padTop = h * 0.055f;
        float padBot = h * 0.060f;
        SKRect inset = new(padX, padTop, w - padX, h - padBot);

        using (SKPaint frameShadow = new() { Color = new SKColor(14, 6, 4, 210), Style = SKPaintStyle.Stroke, StrokeWidth = 6.0f, IsAntialias = true })
        {
            canvas.DrawRoundRect(inset, 6.0f, 6.0f, frameShadow);
        }

        // Split inset: top ~75% ribbed horizontal louvers, bottom ~25% recessed silver socket niche
        float splitY = inset.Top + inset.Height * 0.745f;
        SKRect louverRect = new(inset.Left + 4.0f, inset.Top + 4.0f, inset.Right - 4.0f, splitY - 4.0f);
        SKRect nicheRect = new(inset.Left + 4.0f, splitY + 4.0f, inset.Right - 4.0f, inset.Bottom - 4.0f);

        using (SKPaint insetBack = new() { Color = new SKColor(22, 23, 26), IsAntialias = true })
        {
            canvas.DrawRoundRect(inset, 4.0f, 4.0f, insetBack);
        }

        DrawHorizontalLouvers(canvas, louverRect);
        DrawConnectorNiche(canvas, nicheRect, isLeftCheek);
    }

    private static void DrawHorizontalLouvers(SKCanvas canvas, SKRect rect)
    {
        using (SKPaint cavity = new() { Color = new SKColor(16, 17, 19) })
        {
            canvas.DrawRect(rect, cavity);
        }

        const float pitch = 13.5f;
        using SKPaint ribTop = new() { Color = new SKColor(82, 86, 92), StrokeWidth = 3.2f };
        using SKPaint ribMid = new() { Color = new SKColor(46, 48, 52), StrokeWidth = 4.6f };
        using SKPaint ribSlot = new() { Color = new SKColor(8, 9, 10), StrokeWidth = 4.2f };

        for (float y = rect.Top + 8.0f; y < rect.Bottom - 6.0f; y += pitch)
        {
            canvas.DrawLine(rect.Left + 6.0f, y, rect.Right - 6.0f, y, ribTop);
            canvas.DrawLine(rect.Left + 6.0f, y + 3.8f, rect.Right - 6.0f, y + 3.8f, ribMid);
            canvas.DrawLine(rect.Left + 6.0f, y + 8.2f, rect.Right - 6.0f, y + 8.2f, ribSlot);
        }

        using SKPaint border = new() { Color = new SKColor(68, 72, 78), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f };
        canvas.DrawRect(rect, border);
    }

    private static void DrawConnectorNiche(SKCanvas canvas, SKRect nicheRect, bool isLeftCheek)
    {
        // Deep shadow walls of the recessed connector pocket
        using (SKPaint pocketBg = new() { Color = new SKColor(28, 30, 34) })
        {
            canvas.DrawRect(nicheRect, pocketBg);
        }

        float wallLeft = nicheRect.Width * 0.10f;
        float wallBot = nicheRect.Height * 0.24f;
        SKRect silverPlate = new(nicheRect.Left + wallLeft, nicheRect.Top + 8.0f, nicheRect.Right - 8.0f, nicheRect.Bottom - wallBot);

        using (SKShader silverShader = SKShader.CreateLinearGradient(new SKPoint(silverPlate.Left, silverPlate.Top), new SKPoint(silverPlate.Right, silverPlate.Bottom), new[] { new SKColor(214, 218, 222), new SKColor(186, 190, 194), new SKColor(162, 166, 172) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint platePaint = new() { Shader = silverShader })
        {
            canvas.DrawRect(silverPlate, platePaint);
        }

        // Inner bevel shadow on bottom and left pocket walls
        using (SKPaint bottomWall = new() { Color = new SKColor(18, 19, 22) })
        {
            canvas.DrawRect(new SKRect(nicheRect.Left, silverPlate.Bottom, nicheRect.Right, nicheRect.Bottom), bottomWall);
            canvas.DrawRect(new SKRect(nicheRect.Left, nicheRect.Top, silverPlate.Left, nicheRect.Bottom), bottomWall);
        }

        using SKPaint ink = new() { Color = new SKColor(20, 22, 24), Style = SKPaintStyle.Stroke, StrokeWidth = 2.4f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        SKFont labelFont = DeckFonts.GetSans(18.0f, true);

        if (isLeftCheek)
        {
            // Left cheek: vertical pair of DIN-2 speaker sockets (I / II) + one DIN-5 headphone socket (Ω)
            float spkX = silverPlate.Left + silverPlate.Width * 0.24f;
            float spkTopY = silverPlate.Top + silverPlate.Height * 0.30f;
            float spkBotY = silverPlate.Top + silverPlate.Height * 0.72f;
            float spkR = 23.0f;

            DrawDin2SpeakerSocket(canvas, spkX, spkTopY, spkR);
            DrawDin2SpeakerSocket(canvas, spkX, spkBotY, spkR);

            float iconX = spkX + spkR + 22.0f;
            DeckFonts.DrawText(canvas, "I", iconX, spkTopY + 6.0f, labelFont, new SKColor(20, 22, 24), SKTextAlign.Center);
            DeckFonts.DrawText(canvas, "II", iconX, spkBotY + 6.0f, labelFont, new SKColor(20, 22, 24), SKTextAlign.Center);
            DrawSpeakerSymbol(canvas, iconX, (spkTopY + spkBotY) * 0.5f, ink);

            float hpX = silverPlate.Left + silverPlate.Width * 0.70f;
            float hpY = silverPlate.Top + silverPlate.Height * 0.62f;
            DrawDin5Socket(canvas, hpX, hpY, 25.0f);
            DrawHeadphoneSymbol(canvas, hpX, hpY - 40.0f, ink);
            return;
        }

        // Right cheek: vertical pair of DIN-5 microphone sockets (I / II) + universal DIN-5 + phono DIN-5
        float micX = silverPlate.Left + silverPlate.Width * 0.21f;
        float micTopY = silverPlate.Top + silverPlate.Height * 0.30f;
        float micBotY = silverPlate.Top + silverPlate.Height * 0.72f;
        float dinR = 21.0f;

        DrawDin5Socket(canvas, micX, micTopY, dinR);
        DrawDin5Socket(canvas, micX, micBotY, dinR);

        float micLabelX = micX + dinR + 20.0f;
        DeckFonts.DrawText(canvas, "I", micLabelX, micTopY + 6.0f, labelFont, new SKColor(20, 22, 24), SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "II", micLabelX, micBotY + 6.0f, labelFont, new SKColor(20, 22, 24), SKTextAlign.Center);
        DrawMicrophoneSymbol(canvas, micLabelX, (micTopY + micBotY) * 0.5f, ink);

        float univX = silverPlate.Left + silverPlate.Width * 0.56f;
        float botRowY = silverPlate.Top + silverPlate.Height * 0.70f;
        DrawDin5Socket(canvas, univX, botRowY, dinR);
        DrawUniversalRadioSymbol(canvas, univX, botRowY - 42.0f, ink);

        float phonoX = silverPlate.Left + silverPlate.Width * 0.84f;
        DrawDin5Socket(canvas, phonoX, botRowY, dinR);
        DrawPhonoSymbol(canvas, phonoX, botRowY - 42.0f, ink);
    }

    private static void DrawDin2SpeakerSocket(SKCanvas canvas, float cx, float cy, float radius)
    {
        using (SKPaint housing = new() { Color = new SKColor(22, 23, 25), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, housing);
        }

        using (SKPaint rim = new() { Color = new SKColor(72, 76, 82), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, rim);
        }

        using SKPaint slot = new() { Color = new SKColor(6, 7, 8), IsAntialias = true };
        canvas.DrawRect(cx - radius * 0.42f, cy - 2.4f, radius * 0.42f, 4.8f, slot);
        canvas.DrawCircle(cx + radius * 0.28f, cy, 3.2f, slot);
    }

    private static void DrawDin5Socket(SKCanvas canvas, float cx, float cy, float radius)
    {
        using (SKPaint housing = new() { Color = new SKColor(22, 23, 25), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, housing);
        }

        using (SKPaint rim = new() { Color = new SKColor(72, 76, 82), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, rim);
        }

        using (SKPaint well = new() { Color = new SKColor(10, 11, 13), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius * 0.72f, well);
        }

        using SKPaint pinHole = new() { Color = new SKColor(156, 136, 94), IsAntialias = true };
        float pinOrbit = radius * 0.44f;
        for (int i = 0; i < 5; i++)
        {
            float rad = (-180.0f + i * 45.0f) * (MathF.PI / 180.0f);
            canvas.DrawCircle(cx + MathF.Cos(rad) * pinOrbit, cy + MathF.Sin(rad) * pinOrbit, 2.3f, pinHole);
        }
    }

    private static void DrawSpeakerSymbol(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        using SKPath path = new();
        path.MoveTo(cx - 8.0f, cy - 4.0f);
        path.LineTo(cx - 2.0f, cy - 4.0f);
        path.LineTo(cx + 6.0f, cy - 10.0f);
        path.LineTo(cx + 6.0f, cy + 10.0f);
        path.LineTo(cx - 2.0f, cy + 4.0f);
        path.LineTo(cx - 8.0f, cy + 4.0f);
        path.Close();
        canvas.DrawPath(path, paint);
    }

    private static void DrawHeadphoneSymbol(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        SKRect arc = new(cx - 10.0f, cy - 10.0f, cx + 10.0f, cy + 10.0f);
        canvas.DrawArc(arc, 150.0f, 240.0f, false, paint);
        canvas.DrawLine(cx - 8.5f, cy + 5.0f, cx - 5.5f, cy + 9.0f, paint);
        canvas.DrawLine(cx + 8.5f, cy + 5.0f, cx + 5.5f, cy + 9.0f, paint);
    }

    private static void DrawMicrophoneSymbol(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        canvas.DrawCircle(cx, cy - 2.0f, 6.5f, paint);
        canvas.DrawLine(cx, cy + 4.5f, cx, cy + 12.0f, paint);
    }

    private static void DrawUniversalRadioSymbol(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        canvas.DrawRect(cx - 8.0f, cy - 4.0f, 16.0f, 12.0f, paint);
        canvas.DrawLine(cx, cy - 4.0f, cx, cy - 14.0f, paint);
        canvas.DrawLine(cx - 4.0f, cy - 10.0f, cx, cy - 14.0f, paint);
        canvas.DrawLine(cx + 4.0f, cy - 10.0f, cx, cy - 14.0f, paint);
    }

    private static void DrawPhonoSymbol(SKCanvas canvas, float cx, float cy, SKPaint paint)
    {
        canvas.DrawCircle(cx, cy, 8.0f, paint);
        canvas.DrawLine(cx + 6.0f, cy - 6.0f, cx - 3.0f, cy + 3.0f, paint);
    }

    private static void DrawBackCover(SKCanvas canvas, int w, int h)
    {
        using (SKShader bgShader = SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(w, h), new[] { new SKColor(38, 40, 44), new SKColor(28, 30, 33), new SKColor(24, 26, 29) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint bgPaint = new() { Shader = bgShader })
        {
            canvas.DrawRect(0, 0, w, h, bgPaint);
        }

        using (SKPaint rimPaint = new() { Color = new SKColor(68, 72, 78), Style = SKPaintStyle.Stroke, StrokeWidth = 4.0f })
        {
            canvas.DrawRect(4.0f, 4.0f, w - 8.0f, h - 8.0f, rimPaint);
        }

        // 4 slotted mounting screws at corners
        DrawSlottedScrew(canvas, 54.0f, 96.0f, 11.0f);
        DrawSlottedScrew(canvas, w - 54.0f, 96.0f, 11.0f);
        DrawSlottedScrew(canvas, 54.0f, h - 184.0f, 11.0f);
        DrawSlottedScrew(canvas, w - 54.0f, h - 184.0f, 11.0f);

        // Upper-right fuse / voltage selector recess (ПР. 0,5А 127, 220В)
        DrawFuseVoltageBlock(canvas, w * 0.64f, h * 0.105f);

        // Left & right ventilation slot banks with dark internal chassis hint behind them
        DrawVentSlotGrid(canvas, 112.0f, 268.0f, rows: 3, cols: 3, slotW: 11.0f, slotH: 72.0f, gapX: 20.0f, gapY: 96.0f);
        DrawVentSlotGrid(canvas, 548.0f, 260.0f, rows: 3, cols: 12, slotW: 12.0f, slotH: 72.0f, gapX: 26.0f, gapY: 96.0f);
        DrawVentSlotGrid(canvas, 548.0f, 646.0f, rows: 2, cols: 12, slotW: 12.0f, slotH: 72.0f, gapX: 26.0f, gapY: 96.0f);

        // Upper-left cable storage compartment lid with 2 latches and cord exit
        DrawCordCompartmentLid(canvas, new SKRect(204.0f, 168.0f, 504.0f, 624.0f));

        // Bottom-left rating plate & high-voltage warning plate
        DrawSpecificationPlate(canvas, new SKRect(236.0f, 668.0f, 476.0f, 820.0f));
        DrawWarningPlate(canvas, new SKRect(236.0f, 838.0f, 476.0f, 976.0f));

        // Bottom-right speaker / headphone slide switch
        DrawRearOutputSwitch(canvas, new SKRect(654.0f, 896.0f, 820.0f, 972.0f));
    }

    private static void DrawSlottedScrew(SKCanvas canvas, float cx, float cy, float radius)
    {
        using (SKPaint recess = new() { Color = new SKColor(12, 13, 15), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius + 3.0f, recess);
        }

        using (SKPaint head = new() { Color = new SKColor(168, 162, 140), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, head);
        }

        using SKPaint slot = new() { Color = new SKColor(28, 30, 32), StrokeWidth = 2.6f, IsAntialias = true };
        canvas.DrawLine(cx - radius * 0.7f, cy - 2.0f, cx + radius * 0.7f, cy + 2.0f, slot);
    }

    private static void DrawFuseVoltageBlock(SKCanvas canvas, float cx, float cy)
    {
        SKFont font = DeckFonts.GetSans(16.0f, true);
        SKColor ink = new(226, 228, 232);
        DeckFonts.DrawText(canvas, "ПР. 0,5А  127, 220В", cx, cy - 66.0f, font, ink, SKTextAlign.Center);

        using (SKPaint line = new() { Color = ink, StrokeWidth = 2.0f })
        {
            canvas.DrawLine(cx - 88.0f, cy - 58.0f, cx + 88.0f, cy - 58.0f, line);
        }

        using (SKPaint well = new() { Color = new SKColor(16, 17, 19), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 48.0f, well);
        }

        using (SKPaint dial = new() { Color = new SKColor(28, 30, 34), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 30.0f, dial);
        }

        using (SKPaint dialRim = new() { Color = new SKColor(82, 86, 92), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, 30.0f, dialRim);
        }

        SKFont smallFont = DeckFonts.GetSans(10.5f, true);
        DeckFonts.DrawText(canvas, "220", cx, cy - 8.0f, smallFont, ink, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "127", cx - 10.0f, cy + 14.0f, smallFont, ink, SKTextAlign.Center);
        DeckFonts.DrawText(canvas, "110", cx + 12.0f, cy + 10.0f, smallFont, ink, SKTextAlign.Center);
    }

    private static void DrawVentSlotGrid(SKCanvas canvas, float startX, float startY, int rows, int cols, float slotW, float slotH, float gapX, float gapY)
    {
        using SKPaint darkVoid = new() { Color = new SKColor(10, 11, 13), IsAntialias = true };
        using SKPaint innerMetal = new() { Color = new SKColor(78, 82, 88, 120), IsAntialias = true };
        using SKPaint copperHint = new() { Color = new SKColor(138, 84, 48, 95), IsAntialias = true };
        using SKPaint slotRim = new() { Color = new SKColor(62, 66, 72), Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true };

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

                if ((r + c) % 3 == 0)
                {
                    canvas.DrawRect(x, y + slotH * 0.25f, slotW, slotH * 0.42f, innerMetal);
                }
                else if (r == 1 && c > 2 && c < 8)
                {
                    canvas.DrawRect(x, y + slotH * 0.30f, slotW, slotH * 0.35f, copperHint);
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

        // Top latches and center latch screw
        using (SKPaint latchPaint = new() { Color = new SKColor(22, 23, 26), IsAntialias = true })
        {
            canvas.DrawRoundRect(new SKRect(rect.MidX - 88.0f, rect.Top + 10.0f, rect.MidX - 28.0f, rect.Top + 26.0f), 3.0f, 3.0f, latchPaint);
            canvas.DrawRoundRect(new SKRect(rect.MidX + 28.0f, rect.Top + 10.0f, rect.MidX + 88.0f, rect.Top + 26.0f), 3.0f, 3.0f, latchPaint);
        }

        DrawSlottedScrew(canvas, rect.MidX, rect.Top + 22.0f, 10.0f);

        // Cord exit notch at the bottom of the compartment lid
        using (SKPaint notch = new() { Color = new SKColor(12, 13, 15), IsAntialias = true })
        {
            canvas.DrawCircle(rect.MidX + 34.0f, rect.Bottom - 2.0f, 14.0f, notch);
        }

        using SKPaint cordStub = new() { Color = new SKColor(196, 178, 148), StrokeWidth = 10.0f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        canvas.DrawLine(rect.MidX + 34.0f, rect.Bottom - 4.0f, rect.Left - 24.0f, rect.Bottom + 56.0f, cordStub);
    }

    private static void DrawSpecificationPlate(SKCanvas canvas, SKRect rect)
    {
        DrawFramedPlateBox(canvas, rect);

        SKFont font = DeckFonts.GetSans(13.0f, true);
        SKColor ink = new(226, 228, 232);
        float x = rect.Left + 14.0f;
        float y = rect.Top + 26.0f;

        DeckFonts.DrawText(canvas, "магнитофон юпитер 203 стерео", x, y, font, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "тип упм-24 гост 12392-71", x, y + 22.0f, font, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "127, 220В  50 Гц", x, y + 44.0f, font, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "дата выпуска  1977 г", x, y + 68.0f, font, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "цена:", x, y + 90.0f, font, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "с акуст. системами  490 р", x, y + 110.0f, font, ink, SKTextAlign.Left);
    }

    private static void DrawWarningPlate(SKCanvas canvas, SKRect rect)
    {
        DrawFramedPlateBox(canvas, rect);

        SKFont bold = DeckFonts.GetSans(13.0f, true);
        SKFont small = DeckFonts.GetSans(11.5f, false);
        SKColor ink = new(226, 228, 232);
        float x = rect.Left + 14.0f;
        float y = rect.Top + 24.0f;

        DeckFonts.DrawText(canvas, "ВНИМАНИЕ!", x, y, bold, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "Высокое напряжение!", x, y + 18.0f, bold, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "Включать в сеть только с закры-", x, y + 44.0f, small, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "той задней стенкой.", x, y + 60.0f, small, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "После снятия стенки прикосно-", x, y + 78.0f, small, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "вение к деталям не ранее чем", x, y + 94.0f, small, ink, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "через 5 секунд.", x, y + 110.0f, small, ink, SKTextAlign.Left);

        // High-voltage lightning bolt icon on top right of warning plate
        using SKPath bolt = new();
        float bx = rect.Right - 38.0f;
        float by = rect.Top + 16.0f;
        bolt.MoveTo(bx + 6.0f, by);
        bolt.LineTo(bx - 6.0f, by + 20.0f);
        bolt.LineTo(bx + 2.0f, by + 20.0f);
        bolt.LineTo(bx - 4.0f, by + 40.0f);
        bolt.LineTo(bx + 12.0f, by + 16.0f);
        bolt.LineTo(bx + 4.0f, by + 16.0f);
        bolt.Close();

        using SKPaint boltPaint = new() { Color = ink, IsAntialias = true };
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

    private static void DrawRearOutputSwitch(SKCanvas canvas, SKRect rect)
    {
        DrawFramedPlateBox(canvas, rect);

        using SKPaint ink = new() { Color = new SKColor(226, 228, 232), Style = SKPaintStyle.Stroke, StrokeWidth = 2.2f, IsAntialias = true };
        DrawHeadphoneSymbol(canvas, rect.Left + 68.0f, rect.Top + 22.0f, ink);
        DrawSpeakerSymbol(canvas, rect.Left + 68.0f, rect.Bottom - 20.0f, ink);

        SKRect switchWell = new(rect.Right - 66.0f, rect.Top + 14.0f, rect.Right - 14.0f, rect.Bottom - 14.0f);
        using (SKPaint wellPaint = new() { Color = new SKColor(10, 11, 13) })
        {
            canvas.DrawRect(switchWell, wellPaint);
        }

        SKRect slider = new(switchWell.Left + 6.0f, switchWell.MidY - 4.0f, switchWell.Right - 6.0f, switchWell.Bottom - 6.0f);
        using SKPaint sliderPaint = new() { Color = new SKColor(58, 62, 68) };
        canvas.DrawRect(slider, sliderPaint);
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