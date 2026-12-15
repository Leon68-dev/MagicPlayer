using RetroPlayer.Elements.Models;
using RetroPlayer.Elements.Rendering.Widgets;
using SkiaSharp;

namespace RetroPlayer.Nota203.Widgets;

/// <summary>
/// Nota-203 reel-to-reel widget rendering recessed conical turntables when empty and translucent Mayak-205 sized spools with tape ribbon when loaded.
/// </summary>
public class NotaReelElement : ReelToReelElement
{
    public float TurntableRadius { get; init; } = 118.0f;
    public SKPoint TapeGuidePoint { get; init; } = new SKPoint(374.0f, 675.0f);
    public bool ShowTapeRibbon { get; init; } = true;

    /// <summary>
    /// Renders the conical turntable when idle, or the tape ribbon, tape pack, translucent 3-window flange, and center lock when a track is loaded.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        float cx = Bounds.MidX;
        float cy = Bounds.MidY;
        float reelRadius = MathF.Min(Bounds.Width, Bounds.Height) * 0.5f;
        float turntableR = MathF.Min(TurntableRadius, reelRadius * 0.60f);

        RenderNotaTurntable(canvas, cx, cy, turntableR, state.ReelAngle);

        if (!state.HasTrack)
        {
            if (IsHovered)
            {
                using SKPaint hoverPaint = new() { Color = AccentColor.WithAlpha(185), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true };
                canvas.DrawCircle(cx, cy, turntableR + 2.0f, hoverPaint);
            }
            return;
        }

        float hubRadius = reelRadius * 0.26f;
        float progress = Math.Clamp(state.TapeProgress, 0.0f, 1.0f);
        float fillRatio = IsTakeUpReel ? (0.36f + progress * 0.52f) : (0.88f - progress * 0.52f);
        float tapeRadius = reelRadius * fillRatio;

        if (ShowTapeRibbon)
        {
            RenderTapeRibbon(canvas, cx, cy, tapeRadius);
        }

        if (ShowTapePack)
        {
            RenderTapePack(canvas, cx, cy, hubRadius, tapeRadius);
        }

        float angleDeg = IsTakeUpReel ? state.ReelAngle * 1.04f : state.ReelAngle;
        RenderThreeWindowFlange(canvas, cx, cy, reelRadius, hubRadius, angleDeg);
        RenderClearHubRing(canvas, cx, cy, hubRadius);
        RenderSpindleLock(canvas, cx, cy, hubRadius * 0.44f, angleDeg);

        if (IsHovered)
        {
            using SKPaint hoverPaint = new() { Color = AccentColor.WithAlpha(185), Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true };
            canvas.DrawCircle(cx, cy, reelRadius - 1.5f, hoverPaint);
        }
    }

    private static void RenderNotaTurntable(SKCanvas canvas, float cx, float cy, float radius, float angleDeg)
    {
        // Outer recessed cabinet pocket
        using (SKPaint pocketPaint = new() { Color = new SKColor(14, 15, 18), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius + 4.0f, pocketPaint);
        }

        using (SKPaint pocketRim = new() { Color = new SKColor(68, 72, 78), Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius + 4.0f, pocketRim);
        }

        // Conical dark turntable skirt with radial shading
        using (SKShader coneShader = SKShader.CreateRadialGradient(new SKPoint(cx - radius * 0.22f, cy - radius * 0.22f), radius * 1.15f, new[] { new SKColor(76, 80, 86), new SKColor(34, 36, 40), new SKColor(18, 20, 22) }, new[] { 0.0f, 0.55f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint conePaint = new() { Shader = coneShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, conePaint);
        }

        // Fine concentric stepped grooves on the cone
        using (SKPaint groovePaint = new() { Color = new SKColor(16, 18, 20, 140), Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true })
        {
            for (float r = radius * 0.46f; r <= radius * 0.92f; r += 5.0f)
            {
                canvas.DrawCircle(cx, cy, r, groovePaint);
            }
        }

        // Elevated inner boss
        float bossR = radius * 0.42f;
        using (SKShader bossShader = SKShader.CreateLinearGradient(new SKPoint(cx - bossR, cy - bossR), new SKPoint(cx + bossR, cy + bossR), new[] { new SKColor(82, 86, 92), new SKColor(26, 28, 32) }, SKShaderTileMode.Clamp))
        using (SKPaint bossPaint = new() { Shader = bossShader, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, bossR, bossPaint);
        }

        // Gleaming silver ring around the center spindle
        float silverR = radius * 0.25f;
        using (SKPaint silverRing = new() { Color = new SKColor(224, 228, 234), Style = SKPaintStyle.Stroke, StrokeWidth = 4.2f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, silverR, silverRing);
        }

        // Dark center cavity and slotted metallic screw
        using (SKPaint centerWell = new() { Color = new SKColor(20, 22, 26), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, silverR - 3.0f, centerWell);
        }

        float screwR = MathF.Max(6.0f, radius * 0.12f);
        using (SKPaint screwPaint = new() { Color = new SKColor(182, 186, 194), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, screwR, screwPaint);
        }

        float rad = (angleDeg + 25.0f) * (MathF.PI / 180.0f);
        using SKPaint slotPaint = new() { Color = new SKColor(28, 30, 34), StrokeWidth = 2.0f, IsAntialias = true };
        canvas.DrawLine(cx - MathF.Cos(rad) * (screwR * 0.78f), cy - MathF.Sin(rad) * (screwR * 0.78f), cx + MathF.Cos(rad) * (screwR * 0.78f), cy + MathF.Sin(rad) * (screwR * 0.78f), slotPaint);
    }

    private void RenderTapeRibbon(SKCanvas canvas, float cx, float cy, float tapeRadius)
    {
        float sideSign = IsTakeUpReel ? 1.0f : -1.0f;
        float exitX = cx + sideSign * tapeRadius * 0.72f;
        float exitY = cy + tapeRadius * 0.69f;

        using SKPaint ribbonShadow = new() { Color = new SKColor(0, 0, 0, 95), StrokeWidth = 3.8f, IsAntialias = true };
        canvas.DrawLine(exitX, exitY + 1.5f, TapeGuidePoint.X, TapeGuidePoint.Y + 1.5f, ribbonShadow);

        using SKPaint ribbonPaint = new() { Color = new SKColor(82, 48, 28), StrokeWidth = 2.6f, IsAntialias = true };
        canvas.DrawLine(exitX, exitY, TapeGuidePoint.X, TapeGuidePoint.Y, ribbonPaint);
    }

    private void RenderTapePack(SKCanvas canvas, float cx, float cy, float hubRadius, float tapeRadius)
    {
        using (SKPaint tapePaint = new() { Color = TapeColor, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, tapeRadius, tapePaint);
        }

        using SKPaint ringPaint = new() { Color = new SKColor(96, 66, 42, 75), Style = SKPaintStyle.Stroke, StrokeWidth = 1.1f, IsAntialias = true };
        for (float r = hubRadius + 10.0f; r < tapeRadius - 4.0f; r += 8.0f)
        {
            canvas.DrawCircle(cx, cy, r, ringPaint);
        }
    }

    private void RenderThreeWindowFlange(SKCanvas canvas, float cx, float cy, float reelRadius, float hubRadius, float angleDeg)
    {
        float innerWindowR = hubRadius + 10.0f;
        float outerWindowR = reelRadius - MathF.Max(16.0f, reelRadius * 0.11f);
        const float sectorStep = 120.0f;
        const float windowSweep = 66.0f;

        using SKPath discPath = new() { FillType = SKPathFillType.EvenOdd };
        discPath.AddCircle(cx, cy, reelRadius);

        SKRect outerArcRect = new(cx - outerWindowR, cy - outerWindowR, cx + outerWindowR, cy + outerWindowR);
        SKRect innerArcRect = new(cx - innerWindowR, cy - innerWindowR, cx + innerWindowR, cy + innerWindowR);

        for (int i = 0; i < 3; i++)
        {
            float startDeg = angleDeg + i * sectorStep;
            float endDeg = startDeg + windowSweep;
            float startRad = startDeg * (MathF.PI / 180.0f);
            float endRad = endDeg * (MathF.PI / 180.0f);

            using SKPath cutout = new();
            cutout.MoveTo(cx + MathF.Cos(startRad) * innerWindowR, cy + MathF.Sin(startRad) * innerWindowR);
            cutout.LineTo(cx + MathF.Cos(startRad) * outerWindowR, cy + MathF.Sin(startRad) * outerWindowR);
            cutout.ArcTo(outerArcRect, startDeg, windowSweep, false);
            cutout.LineTo(cx + MathF.Cos(endRad) * innerWindowR, cy + MathF.Sin(endRad) * innerWindowR);
            cutout.ArcTo(innerArcRect, endDeg, -windowSweep, false);
            cutout.Close();

            discPath.AddPath(cutout);
        }

        using (SKPaint shadowPaint = new() { Color = new SKColor(0, 0, 0, 70), IsAntialias = true })
        {
            canvas.Save();
            canvas.Translate(2.0f, 4.0f);
            canvas.DrawPath(discPath, shadowPaint);
            canvas.Restore();
        }

        using (SKShader glareShader = SKShader.CreateLinearGradient(new SKPoint(cx - reelRadius, cy - reelRadius), new SKPoint(cx + reelRadius, cy + reelRadius), new[] { FlangeColor.WithAlpha((byte)Math.Min(255, FlangeColor.Alpha + 35)), FlangeColor, FlangeColor.WithAlpha((byte)Math.Max(20, FlangeColor.Alpha - 25)) }, new[] { 0.0f, 0.5f, 1.0f }, SKShaderTileMode.Clamp))
        using (SKPaint flangePaint = new() { Shader = glareShader, IsAntialias = true })
        {
            canvas.DrawPath(discPath, flangePaint);
        }

        using SKPaint rimPaint = new() { Color = FlangeRimColor, Style = SKPaintStyle.Stroke, StrokeWidth = 2.0f, IsAntialias = true };
        canvas.DrawCircle(cx, cy, reelRadius - 1.0f, rimPaint);
    }

    private static void RenderClearHubRing(SKCanvas canvas, float cx, float cy, float hubRadius)
    {
        using (SKPaint hubFill = new() { Color = new SKColor(220, 224, 232, 70), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, hubRadius, hubFill);
        }

        using (SKPaint outerRing = new() { Color = new SKColor(235, 240, 246, 175), Style = SKPaintStyle.Stroke, StrokeWidth = 1.6f, IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, hubRadius, outerRing);
            canvas.DrawCircle(cx, cy, hubRadius * 0.58f, outerRing);
        }
    }

    private static void RenderSpindleLock(SKCanvas canvas, float cx, float cy, float radius, float angleDeg)
    {
        using (SKPaint collarPaint = new() { Color = new SKColor(34, 36, 40), IsAntialias = true })
        {
            canvas.DrawCircle(cx, cy, radius, collarPaint);
        }

        using (SKPaint prongPaint = new() { Color = new SKColor(200, 205, 212), StrokeWidth = 3.2f, StrokeCap = SKStrokeCap.Round, IsAntialias = true })
        {
            for (int i = 0; i < 3; i++)
            {
                float rad = (angleDeg + i * 120.0f) * (MathF.PI / 180.0f);
                canvas.DrawLine(cx, cy, cx + MathF.Cos(rad) * (radius * 0.92f), cy + MathF.Sin(rad) * (radius * 0.92f), prongPaint);
            }
        }

        using SKPaint pinPaint = new() { Color = new SKColor(16, 18, 20), IsAntialias = true };
        canvas.DrawCircle(cx, cy, MathF.Max(4.0f, radius * 0.34f), pinPaint);
    }
}