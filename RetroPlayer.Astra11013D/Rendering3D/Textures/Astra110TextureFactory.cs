using System.Windows.Media.Media3D;
using RetroPlayer.Astra11013D.Rendering3D.Core;
using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Core;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Astra11013D.Rendering3D.Textures;

/// <summary>
/// Generates procedural SkiaSharp textures and 3D materials for the Astra-110-1 cabinet, ventilated sides, rear panel, head-block badge, and reel flanges.
/// </summary>
public static class Astra110TextureFactory
{
    private static readonly SKColor CharcoalBase = new(54, 56, 60);
    private static readonly SKColor CharcoalDeep = new(24, 26, 28);
    private static readonly SKColor AluminumBase = new(204, 207, 211);
    private static readonly SKColor SilkWhite = new(230, 232, 235);

    /// <summary>
    /// Creates the dark molded charcoal plastic material for the outer cabinet frame and stepped shoulders.
    /// </summary>
    public static Material CreateCharcoalCabinetMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(256, 256, DrawCharcoalPlastic, 18.0, 38);
    }

    /// <summary>
    /// Creates the brushed silver aluminum material for recessed trims and brackets.
    /// </summary>
    public static Material CreateBrushedAluminumMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(256, 128, DrawBrushedAluminum, 34.0, 82);
    }

    /// <summary>
    /// Creates the top cover texture featuring dual angled louver blocks and the central recessed slot.
    /// </summary>
    public static Material CreateTopCoverMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(1024, 384, DrawTopCover, 20.0, 40);
    }

    /// <summary>
    /// Creates the left (-X) side panel texture with carry recess, horizontal louvers, and output socket bay (passport Fig. 2).
    /// </summary>
    public static Material CreateLeftSideMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(460, 1024, DrawLeftSidePanel, 18.0, 36);
    }

    /// <summary>
    /// Creates the right (+X) side panel texture with carry recess, horizontal louvers, and input socket bay (passport Fig. 1).
    /// </summary>
    public static Material CreateRightSideMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(460, 1024, DrawRightSidePanel, 18.0, 36);
    }

    /// <summary>
    /// Creates the rear cover texture matching real photos: dual louver strips, side grille, 8-hole motor vent, fuse/cord bay, and molded nameplate.
    /// </summary>
    public static Material CreateBackCoverMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(1024, 900, DrawBackCover, 14.0, 26);
    }

    /// <summary>
    /// Creates the brushed aluminum front nameplate for the head block featuring the factory emblem and model script.
    /// </summary>
    public static Material CreateHeadBlockBadgeMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(680, 132, DrawHeadBlockBadge, 36.0, 90);
    }

    /// <summary>
    /// Creates a semi-transparent reel flange material without additive specular glare over transparent cutouts.
    /// </summary>
    public static Material CreateReelFlangeMaterial(ReelStyle style)
    {
        return SkiaTextureHelper.CreateTexturedMaterial(512, 512, canvas =>
        {
            const float reelRadius = 248.0f;
            float hubRadius = reelRadius * 0.26f;
            ReelFlangeLibrary.RenderFlange(canvas, style, 256.0f, 256.0f, reelRadius, hubRadius, 0.0f);
        }, 0.0, 0);
    }

    /// <summary>
    /// Creates a polished specular-streak chrome material for the 9/19 speed switch and 5-position transport lever.
    /// </summary>
    public static Material CreatePolishedChromeMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(256, 256, DrawPolishedChrome, 88.0, 115);
    }

    /// <summary>
    /// Creates a calm satin chrome material for the 5-position transport handle body so thin edge chamfers stand out cleanly.
    /// </summary>
    public static Material CreateTransportHandleMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(256, 256, DrawTransportHandle, 76.0, 105);
    }

    /// <summary>
    /// Creates a calm recessed satin chrome floor material for the bottom of the 5-position transport dial cup without radial stripes.
    /// </summary>
    public static Material CreateChromeCupFloorMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(512, 512, DrawChromeCupFloor, 48.0, 68);
    }

    private static void DrawChromeCup(SKCanvas canvas)
    {
        // Gentle satin chrome wrap around the cup wall without harsh dark-to-white zebra banding.
        using SKPaint sweep = new()
        {
            Shader = SKShader.CreateLinearGradient(
                new SKPoint(0, 0),
                new SKPoint(512, 0),
                [
                    new SKColor(172, 176, 182),
                    new SKColor(208, 212, 218),
                    new SKColor(156, 160, 168),
                    new SKColor(192, 196, 202),
                    new SKColor(212, 216, 222),
                    new SKColor(160, 164, 172),
                    new SKColor(184, 188, 195),
                    new SKColor(172, 176, 182)
                ],
                [0.0f, 0.14f, 0.28f, 0.44f, 0.58f, 0.74f, 0.88f, 1.0f],
                SKShaderTileMode.Repeat)
        };
        canvas.DrawRect(0, 0, 512, 256, sweep);

        // Subtle lathe concentric rings along the radial v-axis.
        using SKPaint ring = new() { StrokeWidth = 1.0f, IsAntialias = false };
        for (int y = 0; y < 256; y += 2)
        {
            ring.Color = (y % 4 == 0) ? new SKColor(255, 255, 255, 8) : new SKColor(24, 28, 34, 7);
            canvas.DrawLine(0, y, 512, y, ring);
        }
    }

    private static void DrawChromeCupFloor(SKCanvas canvas)
    {
        // Radial satin steel-chrome shading with soft perimeter darkening inside the recessed cup.
        using SKPaint bg = new()
        {
            Shader = SKShader.CreateRadialGradient(
                new SKPoint(224, 220),
                290.0f,
                [
                    new SKColor(168, 172, 178),
                    new SKColor(144, 148, 154),
                    new SKColor(112, 116, 122)
                ],
                [0.0f, 0.62f, 1.0f],
                SKShaderTileMode.Clamp)
        };
        canvas.DrawRect(0, 0, 512, 512, bg);

        using SKPaint latheRing = new() { Style = SKPaintStyle.Stroke, StrokeWidth = 1.0f, IsAntialias = true };
        for (float r = 12.0f; r < 252.0f; r += 3.0f)
        {
            latheRing.Color = ((int)r % 2 == 0) ? new SKColor(255, 255, 255, 10) : new SKColor(16, 18, 22, 10);
            canvas.DrawCircle(256, 256, r, latheRing);
        }
    }

    private static void DrawPolishedChrome(SKCanvas canvas)
    {
        using SKPaint grad = new()
        {
            Shader = SKShader.CreateLinearGradient(
                new SKPoint(0, 0),
                new SKPoint(256, 256),
                [
                    new SKColor(196, 200, 206),
                    new SKColor(216, 220, 225),
                    new SKColor(186, 190, 197),
                    new SKColor(208, 212, 218),
                    new SKColor(194, 198, 204)
                ],
                [0.0f, 0.24f, 0.52f, 0.76f, 1.0f],
                SKShaderTileMode.Clamp)
        };
        canvas.DrawRect(0, 0, 256, 256, grad);

        using SKPaint brush = new() { StrokeWidth = 1.0f, IsAntialias = false };
        for (int y = 0; y < 256; y += 2)
        {
            brush.Color = (y % 4 == 0) ? new SKColor(255, 255, 255, 7) : new SKColor(30, 34, 40, 6);
            canvas.DrawLine(0, y, 256, y, brush);
        }
    }

    private static void DrawTransportHandle(SKCanvas canvas)
    {
        using SKPaint grad = new()
        {
            Shader = SKShader.CreateLinearGradient(
                new SKPoint(0, 0),
                new SKPoint(256, 0),
                [
                    new SKColor(174, 178, 185),
                    new SKColor(198, 202, 208),
                    new SKColor(178, 182, 188),
                    new SKColor(168, 172, 178)
                ],
                [0.0f, 0.35f, 0.70f, 1.0f],
                SKShaderTileMode.Clamp)
        };
        canvas.DrawRect(0, 0, 256, 256, grad);

        using SKPaint grain = new() { StrokeWidth = 1.0f, IsAntialias = false };
        for (int y = 0; y < 256; y += 2)
        {
            grain.Color = (y % 4 == 0) ? new SKColor(255, 255, 255, 6) : new SKColor(22, 26, 30, 6);
            canvas.DrawLine(0, y, 256, y, grain);
        }
    }

    /// <summary>
    /// Creates the textured magnetic tape pancake roll displayed between the two transparent reel flanges.
    /// </summary>
    public static Material CreateTapeRollMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(512, 512, DrawTapeRoll, 22.0, 46);
    }

    /// <summary>
    /// Creates the radial brushed dark ribbed turntable pad material.
    /// </summary>
    public static Material CreateTurntableMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(384, 384, DrawTurntablePad, 26.0, 64);
    }

    private static void DrawCharcoalPlastic(SKCanvas canvas)
    {
        canvas.Clear(CharcoalBase);
        Random rng = new(1101);
        using SKPaint grain = new() { IsAntialias = false };
        for (int i = 0; i < 6000; i++)
        {
            int x = rng.Next(256);
            int y = rng.Next(256);
            int d = rng.Next(-6, 7);
            grain.Color = new SKColor(
                (byte)Math.Clamp(CharcoalBase.Red + d, 0, 255),
                (byte)Math.Clamp(CharcoalBase.Green + d, 0, 255),
                (byte)Math.Clamp(CharcoalBase.Blue + d, 0, 255));
            canvas.DrawPoint(x, y, grain);
        }
    }

    private static void DrawBrushedAluminum(SKCanvas canvas)
    {
        using SKPaint grad = new()
        {
            Shader = SKShader.CreateLinearGradient(
                new SKPoint(0, 0),
                new SKPoint(0, 128),
                [new SKColor(194, 198, 203), AluminumBase, new SKColor(162, 166, 171)],
                [0.0f, 0.5f, 1.0f],
                SKShaderTileMode.Clamp)
        };
        canvas.DrawRect(0, 0, 256, 128, grad);

        Random rng = new(1102);
        using SKPaint line = new() { StrokeWidth = 1.0f, IsAntialias = false };
        for (int y = 0; y < 128; y += 2)
        {
            byte alpha = (byte)rng.Next(10, 26);
            line.Color = rng.Next(2) == 0 ? new SKColor(255, 255, 255, alpha) : new SKColor(40, 44, 50, alpha);
            canvas.DrawLine(0, y, 256, y, line);
        }
    }

    private static void DrawTopCover(SKCanvas canvas)
    {
        DrawCharcoalPlastic(canvas);
        using SKPaint border = new() { Color = new SKColor(28, 30, 32), Style = SKPaintStyle.Stroke, StrokeWidth = 6.0f };
        canvas.DrawRect(3, 3, 1018, 378, border);

        // Recessed central slot near the front edge.
        SKRect slot = new(372, 165, 652, 230);
        using SKPaint slotFill = new() { Color = new SKColor(20, 22, 24) };
        using SKPaint slotBevel = new() { Color = new SKColor(78, 82, 86), Style = SKPaintStyle.Stroke, StrokeWidth = 3.0f };
        canvas.DrawRoundRect(slot, 6, 6, slotFill);
        canvas.DrawRoundRect(slot, 6, 6, slotBevel);

        // Small latch button in the center of the slot.
        using SKPaint latch = new() { Color = new SKColor(38, 40, 44) };
        canvas.DrawRoundRect(new SKRect(492, 160, 532, 182), 3, 3, latch);

        // Left and right tilted louver banks matching the top view photo of Astra-110-1.
        DrawTopLouverBank(canvas, 56, 308, 128, 286, 14);
        DrawTopLouverBank(canvas, 716, 968, 128, 286, 14);

        // Subtle rear seam line.
        using SKPaint seam = new() { Color = new SKColor(18, 20, 22), StrokeWidth = 3.0f };
        canvas.DrawLine(12, 84, 1012, 84, seam);
    }

    private static void DrawTopLouverBank(SKCanvas canvas, float startX, float endX, float topY, float bottomY, int count)
    {
        float step = (endX - startX) / count;
        float slotW = step * 0.56f;
        using SKPaint darkSlot = new() { Color = new SKColor(12, 13, 15), IsAntialias = true };
        using SKPaint ribHi = new() { Color = new SKColor(82, 86, 90), StrokeWidth = 2.0f, IsAntialias = true };

        for (int i = 0; i < count; i++)
        {
            float x = startX + i * step;
            using SKPath p = new();
            p.MoveTo(x + 8, topY);
            p.LineTo(x + 8 + slotW, topY);
            p.LineTo(x + slotW, bottomY);
            p.LineTo(x, bottomY);
            p.Close();
            canvas.DrawPath(p, darkSlot);
            canvas.DrawLine(x + 8 + slotW + 2, topY + 2, x + slotW + 2, bottomY - 2, ribHi);
        }
    }

    private static void DrawLeftSidePanel(SKCanvas canvas)
    {
        canvas.Clear(CharcoalBase);
        DrawSideFrameAndCommonDetails(canvas, isLeftSide: true);

        // Horizontal output socket bay aligned parallel to the speaker louvers near the front edge.
        SKRect bay = new(104, 754, 356, 930);
        DrawRecessedSocketBay(canvas, bay);

        canvas.Save();
        canvas.Translate(bay.MidX, bay.MidY);

        // Passport Fig. 2 layout upright inside the horizontal bay:
        // Left side: 6.3 mm headphone jack & DIN-5 line output.
        DrawHexHeadphoneJack(canvas, -76, -38, 19);
        DrawHeadphoneIcon(canvas, -42, -38, 9);
        DrawDin5Socket(canvas, -76, 38, 20);
        DrawCircleOutArrowIcon(canvas, -40, 38, 9);

        // Center: DIN-2 speaker outputs (Left / Right) + speaker icon.
        DrawDin2Socket(canvas, 2, -38, 20);
        DrawDin2Socket(canvas, 2, 38, 20);
        DrawSpeakerIcon(canvas, 36, 0, 12);
        DrawSideLabel(canvas, 2, -68, "I");
        DrawSideLabel(canvas, 2, 74, "II");

        // Right side: dummy plug 'A' cap + square-arrow glyph.
        DrawBlankPlug(canvas, 78, 16, 20);
        DrawSquareArrowIcon(canvas, 78, -32, 9);

        canvas.Restore();
    }

    private static void DrawRightSidePanel(SKCanvas canvas)
    {
        canvas.Clear(CharcoalBase);
        DrawSideFrameAndCommonDetails(canvas, isLeftSide: false);

        // Horizontal input socket bay aligned parallel to the speaker louvers near the front edge.
        SKRect bay = new(104, 754, 356, 930);
        DrawRecessedSocketBay(canvas, bay);

        canvas.Save();
        canvas.Translate(bay.MidX, bay.MidY);

        // Passport Fig. 1 layout upright inside the horizontal bay:
        // Left side: DIN-3 microphone inputs (Left / Right) + microphone icon.
        DrawDin3Socket(canvas, -58, -38, 21);
        DrawDin3Socket(canvas, -58, 38, 21);
        DrawMicrophoneIcon(canvas, -94, 0, 9);
        DrawSideLabel(canvas, -58, -68, "I");
        DrawSideLabel(canvas, -58, 74, "II");

        // Right side: DIN-5 phono and radio inputs + icons.
        DrawDin5Socket(canvas, 58, -38, 21);
        DrawPhonoIcon(canvas, 6, -38, 10);
        DrawDin5Socket(canvas, 58, 38, 21);
        DrawRadioIcon(canvas, 6, 38, 10);

        canvas.Restore();
    }

    private static void DrawSideFrameAndCommonDetails(SKCanvas canvas, bool isLeftSide)
    {
        Random rng = new(isLeftSide ? 1103 : 1104);
        using SKPaint grain = new() { IsAntialias = false };
        for (int i = 0; i < 6500; i++)
        {
            int x = rng.Next(460);
            int y = rng.Next(1024);
            int d = rng.Next(-6, 7);
            grain.Color = new SKColor(
                (byte)Math.Clamp(CharcoalBase.Red + d, 0, 255),
                (byte)Math.Clamp(CharcoalBase.Green + d, 0, 255),
                (byte)Math.Clamp(CharcoalBase.Blue + d, 0, 255));
            canvas.DrawPoint(x, y, grain);
        }

        // Perimeter molded seam line.
        using SKPaint seam = new() { Color = CharcoalDeep, Style = SKPaintStyle.Stroke, StrokeWidth = 6.0f };
        canvas.DrawRect(4, 4, 452, 1016, seam);

        // Top carry finger recess matching real side photos.
        SKRect handleRecess = new(78, 66, 382, 154);
        using SKPaint recessBg = new() { Color = new SKColor(18, 20, 22) };
        using SKPaint recessHi = new() { Color = new SKColor(78, 82, 88), Style = SKPaintStyle.Stroke, StrokeWidth = 3.0f };
        canvas.DrawRoundRect(handleRecess, 8, 8, recessBg);
        using SKPaint innerShadow = new()
        {
            Shader = SKShader.CreateLinearGradient(new SKPoint(0, 66), new SKPoint(0, 154), [new SKColor(10, 11, 13), new SKColor(42, 45, 49)], SKShaderTileMode.Clamp)
        };
        canvas.DrawRoundRect(new SKRect(86, 74, 374, 146), 5, 5, innerShadow);
        canvas.DrawRoundRect(handleRecess, 8, 8, recessHi);

        // Large central horizontal louver grille over the internal speaker cone shadow.
        SKRect grilleArea = new(56, 206, 404, 650);
        using SKPaint speakerGlow = new() { Color = new SKColor(14, 15, 17, 150), IsAntialias = true };
        canvas.DrawOval(new SKRect(86, 256, 374, 598), speakerGlow);

        int slotCount = 24;
        float stepY = grilleArea.Height / slotCount;
        using SKPaint slotDark = new() { Color = new SKColor(10, 11, 12) };
        using SKPaint ribTop = new() { Color = new SKColor(76, 80, 86), StrokeWidth = 1.6f };
        for (int i = 0; i < slotCount; i++)
        {
            float y = grilleArea.Top + i * stepY;
            canvas.DrawRect(grilleArea.Left, y + 3, grilleArea.Width, stepY * 0.50f, slotDark);
            canvas.DrawLine(grilleArea.Left, y + 2, grilleArea.Right, y + 2, ribTop);
        }
    }

    private static void DrawRecessedSocketBay(SKCanvas canvas, SKRect bay)
    {
        using SKPaint bezel = new() { Color = new SKColor(68, 71, 76), Style = SKPaintStyle.Stroke, StrokeWidth = 4.0f };
        using SKPaint well = new() { Color = new SKColor(16, 17, 19) };
        canvas.DrawRoundRect(bay, 6, 6, well);
        canvas.DrawRoundRect(bay, 6, 6, bezel);
    }

    private static void DrawBackCover(SKCanvas canvas)
    {
        canvas.Clear(new SKColor(40, 42, 45));
        Random rng = new(1105);
        using SKPaint grain = new() { IsAntialias = false };
        for (int i = 0; i < 12000; i++)
        {
            int x = rng.Next(1024);
            int y = rng.Next(900);
            int d = rng.Next(-6, 7);
            grain.Color = new SKColor(
                (byte)Math.Clamp(40 + d, 0, 255),
                (byte)Math.Clamp(42 + d, 0, 255),
                (byte)Math.Clamp(45 + d, 0, 255));
            canvas.DrawPoint(x, y, grain);
        }

        // Raised perimeter rim.
        using SKPaint rim = new() { Color = new SKColor(22, 23, 25), Style = SKPaintStyle.Stroke, StrokeWidth = 10.0f };
        canvas.DrawRect(8, 8, 1008, 884, rim);

        // Top and bottom full-width horizontal ventilation slot strips.
        DrawRearVerticalSlotRow(canvas, 96, 928, 78, 134, 48);
        DrawRearVerticalSlotRow(canvas, 96, 928, 694, 750, 48);

        // Left double vertical column of horizontal louvers.
        DrawRearHorizontalLouverColumn(canvas, 58, 118, 224, 594, 24);
        DrawRearHorizontalLouverColumn(canvas, 126, 186, 224, 594, 24);

        // Four corner screw standoffs matching rear photo.
        DrawRearCornerStandoff(canvas, 52, 106);
        DrawRearCornerStandoff(canvas, 972, 106);
        DrawRearCornerStandoff(canvas, 52, 722);
        DrawRearCornerStandoff(canvas, 972, 722);

        // Top and bottom center mounting screws.
        DrawSlottedScrew(canvas, 512, 46, 10);
        DrawSlottedScrew(canvas, 512, 856, 10);

        // Molded rear specification nameplate.
        SKRect plate = new(346, 198, 726, 300);
        using SKPaint plateBorder = new() { Color = new SKColor(68, 71, 76), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f };
        using SKPaint plateBg = new() { Color = new SKColor(46, 48, 52) };
        canvas.DrawRoundRect(plate, 4, 4, plateBg);
        canvas.DrawRoundRect(plate, 4, 4, plateBorder);
        DrawFactoryEmblem(canvas, 384, 249, 20, new SKColor(168, 172, 176));

        SKColor specInk = new(170, 174, 178);
        SKFont titleFont = DeckFonts.GetSans(15.0f, bold: true);
        SKFont bodyFont = DeckFonts.GetSans(12.0f, bold: false);
        DeckFonts.DrawText(canvas, "МАГНИТОФОН «АСТРА-110-1 СТЕРЕО»", 414, 226, titleFont, specInk, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "ГОСТ 24863-81   ~ 220В  50 Гц", 434, 248, bodyFont, specInk, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "ПОТРЕБЛЯЕМАЯ МОЩНОСТЬ 90 ВА", 430, 268, bodyFont, specInk, SKTextAlign.Left);
        DeckFonts.DrawText(canvas, "СДЕЛАНО В СССР   ЦЕНА 465 РУБ.", 430, 288, bodyFont, specInk, SKTextAlign.Left);

        // Characteristic circular motor ventilation disk with 8 round holes.
        float diskCx = 564;
        float diskCy = 508;
        float diskR = 112;
        using SKPaint diskOuter = new() { Color = new SKColor(28, 30, 32), IsAntialias = true };
        using SKPaint diskFace = new() { Color = new SKColor(48, 50, 54), IsAntialias = true };
        using SKPaint diskEdge = new() { Color = new SKColor(78, 82, 86), Style = SKPaintStyle.Stroke, StrokeWidth = 2.5f, IsAntialias = true };
        canvas.DrawCircle(diskCx + 3, diskCy + 4, diskR + 4, diskOuter);
        canvas.DrawCircle(diskCx, diskCy, diskR, diskFace);
        canvas.DrawCircle(diskCx, diskCy, diskR, diskEdge);

        using SKPaint ventHole = new() { Color = new SKColor(12, 13, 15), IsAntialias = true };
        using SKPaint ventRim = new() { Color = new SKColor(68, 70, 74), Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true };
        for (int i = 0; i < 8; i++)
        {
            double angle = i * (Math.PI * 2.0 / 8.0);
            float hx = diskCx + (float)(Math.Cos(angle) * 86.0);
            float hy = diskCy + (float)(Math.Sin(angle) * 86.0);
            canvas.DrawCircle(hx, hy, 14.5f, ventHole);
            canvas.DrawCircle(hx, hy, 14.5f, ventRim);
        }

        // Right recessed mains cord & fuse bay matching the rear photograph.
        SKRect bay = new(746, 368, 916, 560);
        using SKPaint bayBg = new() { Color = new SKColor(16, 17, 19) };
        using SKPaint bayRim = new() { Color = new SKColor(76, 80, 86), Style = SKPaintStyle.Stroke, StrokeWidth = 3.0f };
        canvas.DrawRoundRect(bay, 6, 6, bayBg);
        canvas.DrawRoundRect(bay, 6, 6, bayRim);

        // Inner aluminum bracket and two black fuse caps.
        using SKPaint bracket = new() { Color = new SKColor(196, 200, 204) };
        canvas.DrawRect(756, 488, 150, 62, bracket);
        using SKPaint upperWell = new() { Color = new SKColor(32, 34, 36) };
        canvas.DrawRect(756, 378, 102, 92, upperWell);

        DrawFuseCap(canvas, 782, 524, 16);
        DrawFuseCap(canvas, 816, 492, 17);

        // Subtle power cord grommet & curled cord tail inside bay edge.
        using SKPaint cordGrommet = new() { Color = new SKColor(135, 138, 142), IsAntialias = true };
        canvas.DrawCircle(886, 502, 8, cordGrommet);
        using SKPaint cord = new() { Color = new SKColor(214, 212, 204), Style = SKPaintStyle.Stroke, StrokeWidth = 5.0f, StrokeCap = SKStrokeCap.Round, IsAntialias = true };
        using SKPath cordPath = new();
        cordPath.MoveTo(886, 502);
        cordPath.CubicTo(912, 530, 898, 560, 914, 594);
        canvas.DrawPath(cordPath, cord);
    }

    private static void DrawRearVerticalSlotRow(SKCanvas canvas, float startX, float endX, float topY, float bottomY, int count)
    {
        float step = (endX - startX) / count;
        using SKPaint slot = new() { Color = new SKColor(12, 13, 15) };
        using SKPaint hi = new() { Color = new SKColor(68, 72, 76), StrokeWidth = 1.2f };
        for (int i = 0; i < count; i++)
        {
            float x = startX + i * step;
            canvas.DrawRect(x + 2, topY, step * 0.56f, bottomY - topY, slot);
            canvas.DrawLine(x + 1, topY, x + 1, bottomY, hi);
        }
    }

    private static void DrawRearHorizontalLouverColumn(SKCanvas canvas, float leftX, float rightX, float topY, float bottomY, int count)
    {
        float step = (bottomY - topY) / count;
        using SKPaint slot = new() { Color = new SKColor(10, 11, 13) };
        for (int i = 0; i < count; i++)
        {
            float y = topY + i * step;
            canvas.DrawRect(leftX, y + 2, rightX - leftX, step * 0.54f, slot);
        }
    }

    private static void DrawRearCornerStandoff(SKCanvas canvas, float cx, float cy)
    {
        SKRect pad = new(cx - 28, cy - 28, cx + 28, cy + 28);
        using SKPaint body = new() { Color = new SKColor(34, 36, 39), IsAntialias = true };
        using SKPaint hi = new() { Color = new SKColor(72, 76, 80), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true };
        canvas.DrawRoundRect(pad, 6, 6, body);
        canvas.DrawRoundRect(pad, 6, 6, hi);
        DrawSlottedScrew(canvas, cx, cy, 11);
    }

    private static void DrawFuseCap(SKCanvas canvas, float cx, float cy, float radius)
    {
        using SKPaint cap = new() { Color = new SKColor(22, 23, 25), IsAntialias = true };
        using SKPaint ring = new() { Color = new SKColor(72, 74, 78), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true };
        using SKPaint slot = new() { Color = new SKColor(12, 12, 14), StrokeWidth = 3.0f };
        canvas.DrawCircle(cx, cy, radius, cap);
        canvas.DrawCircle(cx, cy, radius - 1.5f, ring);
        canvas.DrawLine(cx - radius * 0.65f, cy, cx + radius * 0.65f, cy, slot);
    }

    private static void DrawHeadBlockBadge(SKCanvas canvas)
    {
        using SKPaint bg = new()
        {
            Shader = SKShader.CreateLinearGradient(
                new SKPoint(0, 0),
                new SKPoint(0, 132),
                [new SKColor(216, 219, 223), new SKColor(202, 205, 209), new SKColor(186, 190, 195)],
                [0.0f, 0.55f, 1.0f],
                SKShaderTileMode.Clamp)
        };
        canvas.DrawRect(0, 0, 680, 132, bg);

        Random rng = new(1106);
        using SKPaint streak = new() { StrokeWidth = 1.0f, IsAntialias = false };
        for (int y = 0; y < 132; y += 2)
        {
            byte a = (byte)rng.Next(8, 22);
            streak.Color = rng.Next(2) == 0 ? new SKColor(255, 255, 255, a) : new SKColor(52, 56, 62, a);
            canvas.DrawLine(0, y, 680, y, streak);
        }

        // Top and bottom chamfer hairlines.
        using SKPaint topHi = new() { Color = new SKColor(242, 244, 246), StrokeWidth = 2.0f };
        using SKPaint botSh = new() { Color = new SKColor(88, 92, 98), StrokeWidth = 2.5f };
        canvas.DrawLine(0, 1, 680, 1, topHi);
        canvas.DrawLine(0, 130, 680, 130, botSh);

        // Factory emblem on the left side.
        DrawFactoryEmblem(canvas, 78, 72, 26, new SKColor(30, 32, 36));

        // Model title typography matching real Astra-110-1 badge.
        using SKPaint mainFill = new() { Color = new SKColor(238, 240, 244), IsAntialias = true };
        using SKPaint mainStroke = new() { Color = new SKColor(24, 26, 28), Style = SKPaintStyle.Stroke, StrokeWidth = 3.2f, IsAntialias = true };
        SKFont mainFont = DeckFonts.GetSans(72.0f, bold: true);
        canvas.DrawText("астра•110•1", 162, 102, SKTextAlign.Left, mainFont, mainFill);
        canvas.DrawText("астра•110•1", 162, 102, SKTextAlign.Left, mainFont, mainStroke);
    }

    private static void DrawTapeRoll(SKCanvas canvas)
    {
        using SKPaint fill = new() { Color = new SKColor(44, 26, 16), IsAntialias = true };
        canvas.DrawCircle(256, 256, 254, fill);

        Random rng = new(1107);
        using SKPaint ring = new() { Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, IsAntialias = true };
        for (float r = 72; r <= 252; r += 3.0f)
        {
            int shade = rng.Next(-10, 12);
            ring.Color = new SKColor(
                (byte)Math.Clamp(48 + shade, 18, 92),
                (byte)Math.Clamp(28 + shade / 2, 12, 58),
                (byte)Math.Clamp(18 + shade / 2, 8, 42));
            canvas.DrawCircle(256, 256, r, ring);
        }
    }

    private static void DrawTurntablePad(SKCanvas canvas)
    {
        canvas.Clear(SKColors.Transparent);
        using SKPaint outer = new() { Color = new SKColor(186, 190, 196), IsAntialias = true };
        canvas.DrawCircle(192, 192, 188, outer);
        using SKPaint face = new() { Color = new SKColor(26, 28, 30), IsAntialias = true };
        canvas.DrawCircle(192, 192, 178, face);

        using SKPaint groove = new() { Color = new SKColor(44, 47, 52), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true };
        for (float r = 68; r <= 166; r += 10.0f)
        {
            canvas.DrawCircle(192, 192, r, groove);
        }

        using SKPaint hubRing = new() { Color = new SKColor(92, 96, 102), Style = SKPaintStyle.Stroke, StrokeWidth = 3.0f, IsAntialias = true };
        canvas.DrawCircle(192, 192, 54, hubRing);
    }

    private static void DrawDin5Socket(SKCanvas canvas, float cx, float cy, float r)
    {
        DrawSocketRing(canvas, cx, cy, r);
        using SKPaint pin = new() { Color = new SKColor(6, 7, 8), IsAntialias = true };
        double[] angles = [180, 135, 90, 45, 0];
        foreach (double deg in angles)
        {
            double rad = deg * Math.PI / 180.0;
            canvas.DrawCircle(cx + (float)(Math.Cos(rad) * r * 0.56f), cy + (float)(Math.Sin(rad) * r * 0.56f), 2.8f, pin);
        }
    }

    private static void DrawDin3Socket(SKCanvas canvas, float cx, float cy, float r)
    {
        DrawSocketRing(canvas, cx, cy, r);
        using SKPaint pin = new() { Color = new SKColor(6, 7, 8), IsAntialias = true };
        double[] angles = [180, 90, 0];
        foreach (double deg in angles)
        {
            double rad = deg * Math.PI / 180.0;
            canvas.DrawCircle(cx + (float)(Math.Cos(rad) * r * 0.52f), cy + (float)(Math.Sin(rad) * r * 0.52f), 3.0f, pin);
        }
    }

    private static void DrawDin2Socket(SKCanvas canvas, float cx, float cy, float r)
    {
        DrawSocketRing(canvas, cx, cy, r);
        using SKPaint pin = new() { Color = new SKColor(6, 7, 8), IsAntialias = true };
        canvas.DrawCircle(cx - r * 0.34f, cy, 3.3f, pin);
        canvas.DrawRect(cx + r * 0.14f, cy - r * 0.32f, 4.2f, r * 0.64f, pin);
    }

    private static void DrawSocketRing(SKCanvas canvas, float cx, float cy, float r)
    {
        using SKPaint rim = new() { Color = new SKColor(78, 82, 88), IsAntialias = true };
        using SKPaint cavity = new() { Color = new SKColor(22, 24, 26), IsAntialias = true };
        using SKPaint inner = new() { Color = new SKColor(52, 56, 60), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true };
        canvas.DrawCircle(cx, cy, r, rim);
        canvas.DrawCircle(cx, cy, r - 3.0f, cavity);
        canvas.DrawCircle(cx, cy, r - 6.0f, inner);
    }

    private static void DrawBlankPlug(SKCanvas canvas, float cx, float cy, float r)
    {
        using SKPaint outer = new() { Color = new SKColor(52, 55, 60), IsAntialias = true };
        using SKPaint face = new() { Color = new SKColor(28, 30, 32), IsAntialias = true };
        using SKPaint ring = new() { Color = new SKColor(74, 78, 82), Style = SKPaintStyle.Stroke, StrokeWidth = 1.8f, IsAntialias = true };
        canvas.DrawCircle(cx, cy, r, outer);
        canvas.DrawCircle(cx, cy, r - 4.0f, face);
        canvas.DrawCircle(cx, cy, r - 4.0f, ring);
    }

    private static void DrawHexHeadphoneJack(SKCanvas canvas, float cx, float cy, float r)
    {
        using SKPath hex = new();
        for (int i = 0; i < 6; i++)
        {
            double angle = i * Math.PI / 3.0 + Math.PI / 6.0;
            float x = cx + (float)(Math.Cos(angle) * r);
            float y = cy + (float)(Math.Sin(angle) * r);
            if (i == 0)
                hex.MoveTo(x, y);
            else
                hex.LineTo(x, y);
        }
        hex.Close();

        using SKPaint nut = new() { Color = new SKColor(172, 176, 182), IsAntialias = true };
        using SKPaint edge = new() { Color = new SKColor(82, 86, 92), Style = SKPaintStyle.Stroke, StrokeWidth = 1.8f, IsAntialias = true };
        using SKPaint hole = new() { Color = new SKColor(10, 11, 13), IsAntialias = true };
        canvas.DrawPath(hex, nut);
        canvas.DrawPath(hex, edge);
        canvas.DrawCircle(cx, cy, r * 0.44f, hole);
    }

    private static void DrawSlottedScrew(SKCanvas canvas, float cx, float cy, float r)
    {
        using SKPaint head = new() { Color = new SKColor(142, 146, 152), IsAntialias = true };
        using SKPaint slot = new() { Color = new SKColor(28, 30, 32), StrokeWidth = 2.6f, IsAntialias = true };
        canvas.DrawCircle(cx, cy, r, head);
        canvas.DrawLine(cx - r * 0.72f, cy - r * 0.35f, cx + r * 0.72f, cy + r * 0.35f, slot);
    }

    private static void DrawFactoryEmblem(SKCanvas canvas, float cx, float cy, float r, SKColor color)
    {
        using SKPaint p = new() { Color = color, Style = SKPaintStyle.Stroke, StrokeWidth = 2.4f, IsAntialias = true };
        canvas.DrawCircle(cx, cy, r, p);
        canvas.DrawCircle(cx, cy, r * 0.40f, p);
        for (int i = 0; i < 3; i++)
        {
            double deg = i * 120.0 - 90.0;
            double rad = deg * Math.PI / 180.0;
            canvas.DrawLine(
                cx + (float)(Math.Cos(rad) * r * 0.40f),
                cy + (float)(Math.Sin(rad) * r * 0.40f),
                cx + (float)(Math.Cos(rad) * r),
                cy + (float)(Math.Sin(rad) * r),
                p);
        }
    }

    private static void DrawSpeakerIcon(SKCanvas canvas, float cx, float cy, float s)
    {
        using SKPaint p = new() { Color = SilkWhite, Style = SKPaintStyle.Stroke, StrokeWidth = 1.8f, IsAntialias = true };
        using SKPath path = new();
        path.MoveTo(cx - s * 0.6f, cy - s * 0.4f);
        path.LineTo(cx - s * 0.1f, cy - s * 0.4f);
        path.LineTo(cx + s * 0.55f, cy - s * 0.85f);
        path.LineTo(cx + s * 0.55f, cy + s * 0.85f);
        path.LineTo(cx - s * 0.1f, cy + s * 0.4f);
        path.LineTo(cx - s * 0.6f, cy + s * 0.4f);
        path.Close();
        canvas.DrawPath(path, p);
    }

    private static void DrawMicrophoneIcon(SKCanvas canvas, float cx, float cy, float s)
    {
        using SKPaint p = new() { Color = SilkWhite, Style = SKPaintStyle.Stroke, StrokeWidth = 1.8f, IsAntialias = true };
        canvas.DrawCircle(cx, cy - s * 0.25f, s * 0.55f, p);
        canvas.DrawLine(cx, cy + s * 0.30f, cx, cy + s * 0.90f, p);
        canvas.DrawLine(cx - s * 0.45f, cy + s * 0.90f, cx + s * 0.45f, cy + s * 0.90f, p);
    }

    private static void DrawPhonoIcon(SKCanvas canvas, float cx, float cy, float s)
    {
        using SKPaint p = new() { Color = SilkWhite, Style = SKPaintStyle.Stroke, StrokeWidth = 1.8f, IsAntialias = true };
        canvas.DrawCircle(cx, cy, s * 0.72f, p);
        canvas.DrawLine(cx - s, cy - s * 0.2f, cx + s, cy - s * 0.2f, p);
        canvas.DrawLine(cx - s, cy + s * 0.2f, cx + s, cy + s * 0.2f, p);
    }

    private static void DrawRadioIcon(SKCanvas canvas, float cx, float cy, float s)
    {
        using SKPaint p = new() { Color = SilkWhite, Style = SKPaintStyle.Stroke, StrokeWidth = 1.8f, IsAntialias = true };
        canvas.DrawRect(cx - s * 0.65f, cy - s * 0.2f, s * 1.3f, s * 0.95f, p);
        canvas.DrawLine(cx, cy - s * 0.2f, cx, cy - s * 0.9f, p);
        canvas.DrawLine(cx - s * 0.5f, cy - s * 0.9f, cx, cy - s * 0.45f, p);
        canvas.DrawLine(cx + s * 0.5f, cy - s * 0.9f, cx, cy - s * 0.45f, p);
    }

    private static void DrawHeadphoneIcon(SKCanvas canvas, float cx, float cy, float s)
    {
        using SKPaint p = new() { Color = SilkWhite, Style = SKPaintStyle.Stroke, StrokeWidth = 1.8f, IsAntialias = true };
        canvas.DrawArc(new SKRect(cx - s * 0.75f, cy - s * 0.75f, cx + s * 0.75f, cy + s * 0.65f), 180, 180, false, p);
        canvas.DrawRect(cx - s * 0.85f, cy, s * 0.35f, s * 0.65f, p);
        canvas.DrawRect(cx + s * 0.50f, cy, s * 0.35f, s * 0.65f, p);
    }

    private static void DrawSquareArrowIcon(SKCanvas canvas, float cx, float cy, float s)
    {
        using SKPaint p = new() { Color = SilkWhite, Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, IsAntialias = true };
        canvas.DrawRect(cx - s * 0.7f, cy - s * 0.7f, s * 1.4f, s * 1.4f, p);
        canvas.DrawLine(cx - s * 0.45f, cy + s * 0.45f, cx + s * 0.45f, cy - s * 0.45f, p);
    }

    private static void DrawCircleOutArrowIcon(SKCanvas canvas, float cx, float cy, float s)
    {
        using SKPaint p = new() { Color = SilkWhite, Style = SKPaintStyle.Stroke, StrokeWidth = 1.8f, IsAntialias = true };
        canvas.DrawCircle(cx - s * 0.25f, cy, s * 0.65f, p);
        canvas.DrawLine(cx - s * 0.1f, cy, cx + s * 0.9f, cy, p);
        canvas.DrawLine(cx + s * 0.55f, cy - s * 0.35f, cx + s * 0.9f, cy, p);
        canvas.DrawLine(cx + s * 0.55f, cy + s * 0.35f, cx + s * 0.9f, cy, p);
    }

    private static void DrawSideLabel(SKCanvas canvas, float cx, float cy, string text)
    {
        SKFont font = DeckFonts.GetSans(13.0f, bold: true);
        DeckFonts.DrawText(canvas, text, cx, cy + 5.0f, font, SilkWhite, SKTextAlign.Center);
    }

    /// <summary>
    /// Creates a radial anisotropic chrome reflection material for the recessed 5-position transport dial dish.
    /// </summary>
    public static Material CreateChromeCupMaterial()
    {
        return SkiaTextureHelper.CreateTexturedMaterial(512, 256, DrawChromeCup, 96.0, 130);
    }
}