using MagicPlayer.Elements.Models;
using SkiaSharp;

namespace MagicPlayer.Elements.Rendering.Widgets;

/// <summary>
/// Supported vector symbol kinds for transport legend strips on tape decks.
/// </summary>
public enum TransportIconKind
{
    MusicalNote,
    DownTriangleOverBar,
    DoubleLeftArrows,
    CircleDownTriangle,
    Eject,
    DoubleRightArrows,
    CircleTapeHead,
    Play,
    Pause,
    Stop,
    Record
}

/// <summary>
/// Brushed legend plate inheriting PanelPlateElement that draws crisp vector transport icons above mechanical keys.
/// </summary>
public class TransportLegendPlateElement : PanelPlateElement
{
    public IReadOnlyList<TransportIconKind> Icons { get; init; } = Array.Empty<TransportIconKind>();
    public float IconSize { get; init; } = 11.5f;
    public float IconStrokeWidth { get; init; } = 1.25f;
    public float EdgeInset { get; init; } = 16.5f;

    /// <summary>
    /// Renders the base plate surface and draws centered vector transport icons along the strip.
    /// </summary>
    protected override void RenderCore(SKCanvas canvas, DeckRenderState state)
    {
        base.RenderCore(canvas, state);

        if (Icons.Count == 0)
        {
            return;
        }

        using SKPaint strokePaint = new() { Color = InkColor, Style = SKPaintStyle.Stroke, StrokeWidth = IconStrokeWidth, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round, IsAntialias = true };
        using SKPaint fillPaint = new() { Color = InkColor, Style = SKPaintStyle.Fill, IsAntialias = true };

        float startX = Bounds.Left + EdgeInset;
        float endX = Bounds.Right - EdgeInset;
        float cy = Bounds.MidY;

        for (int i = 0; i < Icons.Count; i++)
        {
            float cx = Icons.Count == 1 ? Bounds.MidX : startX + (endX - startX) * i / (Icons.Count - 1);
            RenderIcon(canvas, Icons[i], cx, cy, IconSize, strokePaint, fillPaint);
        }
    }

    private static void RenderIcon(SKCanvas canvas, TransportIconKind kind, float cx, float cy, float size, SKPaint strokePaint, SKPaint fillPaint)
    {
        switch (kind)
        {
            case TransportIconKind.MusicalNote:
                DrawMusicalNote(canvas, cx, cy, size, strokePaint);
                break;

            case TransportIconKind.DownTriangleOverBar:
                DrawDownTriangleOverBar(canvas, cx, cy, size, strokePaint);
                break;

            case TransportIconKind.DoubleLeftArrows:
                DrawDoubleArrows(canvas, cx, cy, size, pointingRight: false, strokePaint);
                break;

            case TransportIconKind.CircleDownTriangle:
                DrawCircleDownTriangle(canvas, cx, cy, size, strokePaint);
                break;

            case TransportIconKind.Eject:
                DrawEject(canvas, cx, cy, size, strokePaint);
                break;

            case TransportIconKind.DoubleRightArrows:
                DrawDoubleArrows(canvas, cx, cy, size, pointingRight: true, strokePaint);
                break;

            case TransportIconKind.CircleTapeHead:
                DrawCircleTapeHead(canvas, cx, cy, size, strokePaint);
                break;

            case TransportIconKind.Play:
                DrawSingleTriangle(canvas, cx, cy, size, pointingRight: true, strokePaint);
                break;

            case TransportIconKind.Pause:
                DrawPauseBars(canvas, cx, cy, size, strokePaint);
                break;

            case TransportIconKind.Stop:
                DrawStopSquare(canvas, cx, cy, size, strokePaint);
                break;

            case TransportIconKind.Record:
                canvas.DrawCircle(cx, cy, size * 0.34f, fillPaint);
                break;
        }
    }

    private static void DrawMusicalNote(SKCanvas canvas, float cx, float cy, float size, SKPaint strokePaint)
    {
        float noteRadius = size * 0.16f;
        float headX = cx - size * 0.22f;
        float headY = cy + size * 0.26f;
        canvas.DrawCircle(headX, headY, noteRadius, strokePaint);

        float stemBottomX = headX + noteRadius * 0.9f;
        float stemBottomY = headY - noteRadius * 0.2f;
        float stemTopX = cx + size * 0.14f;
        float stemTopY = cy - size * 0.42f;

        using SKPath path = new();
        path.MoveTo(stemBottomX, stemBottomY);
        path.LineTo(stemTopX, stemTopY);
        path.QuadTo(cx + size * 0.38f, cy - size * 0.22f, cx + size * 0.26f, cy - size * 0.02f);
        canvas.DrawPath(path, strokePaint);
    }

    private static void DrawDownTriangleOverBar(SKCanvas canvas, float cx, float cy, float size, SKPaint strokePaint)
    {
        float halfW = size * 0.32f;
        float topY = cy - size * 0.38f;
        float tipY = cy + size * 0.16f;
        float barY = cy + size * 0.38f;

        using SKPath path = new();
        path.MoveTo(cx - halfW, topY);
        path.LineTo(cx + halfW, topY);
        path.LineTo(cx, tipY);
        path.Close();
        canvas.DrawPath(path, strokePaint);
        canvas.DrawLine(cx - size * 0.42f, barY, cx + size * 0.42f, barY, strokePaint);
    }

    private static void DrawDoubleArrows(SKCanvas canvas, float cx, float cy, float size, bool pointingRight, SKPaint strokePaint)
    {
        float halfH = size * 0.30f;
        float width = size * 0.44f;

        using SKPath path = new();
        if (pointingRight)
        {
            float leftBase = cx - width;
            float midX = cx;
            float rightTip = cx + width;

            path.MoveTo(leftBase, cy - halfH);
            path.LineTo(midX, cy);
            path.LineTo(leftBase, cy + halfH);
            path.Close();

            path.MoveTo(midX, cy - halfH);
            path.LineTo(rightTip, cy);
            path.LineTo(midX, cy + halfH);
            path.Close();
        }
        else
        {
            float leftTip = cx - width;
            float midX = cx;
            float rightBase = cx + width;

            path.MoveTo(leftTip, cy);
            path.LineTo(midX, cy - halfH);
            path.LineTo(midX, cy + halfH);
            path.Close();

            path.MoveTo(midX, cy);
            path.LineTo(rightBase, cy - halfH);
            path.LineTo(rightBase, cy + halfH);
            path.Close();
        }

        canvas.DrawPath(path, strokePaint);
    }

    private static void DrawCircleDownTriangle(SKCanvas canvas, float cx, float cy, float size, SKPaint strokePaint)
    {
        float r = size * 0.44f;
        canvas.DrawCircle(cx, cy, r, strokePaint);

        using SKPath path = new();
        path.MoveTo(cx - r * 0.85f, cy - r * 0.46f);
        path.LineTo(cx + r * 0.85f, cy - r * 0.46f);
        path.LineTo(cx, cy + r * 0.96f);
        path.Close();
        canvas.DrawPath(path, strokePaint);
    }

    private static void DrawEject(SKCanvas canvas, float cx, float cy, float size, SKPaint strokePaint)
    {
        float halfW = size * 0.32f;
        float tipY = cy - size * 0.38f;
        float baseY = cy + size * 0.16f;
        float barY = cy + size * 0.38f;

        using SKPath path = new();
        path.MoveTo(cx, tipY);
        path.LineTo(cx + halfW, baseY);
        path.LineTo(cx - halfW, baseY);
        path.Close();
        canvas.DrawPath(path, strokePaint);
        canvas.DrawLine(cx - size * 0.42f, barY, cx + size * 0.42f, barY, strokePaint);
    }

    private static void DrawCircleTapeHead(SKCanvas canvas, float cx, float cy, float size, SKPaint strokePaint)
    {
        float r = size * 0.44f;
        canvas.DrawCircle(cx, cy, r, strokePaint);

        using SKPath path = new();
        path.MoveTo(cx - r * 0.36f, cy - r * 0.90f);
        path.QuadTo(cx, cy - r * 0.32f, cx + r * 0.36f, cy - r * 0.90f);

        path.MoveTo(cx - r * 0.74f, cy + r * 0.62f);
        path.QuadTo(cx, cy - r * 0.25f, cx + r * 0.74f, cy + r * 0.62f);
        canvas.DrawPath(path, strokePaint);
    }

    private static void DrawSingleTriangle(SKCanvas canvas, float cx, float cy, float size, bool pointingRight, SKPaint strokePaint)
    {
        float halfH = size * 0.36f;
        float halfW = size * 0.32f;

        using SKPath path = new();
        if (pointingRight)
        {
            path.MoveTo(cx - halfW, cy - halfH);
            path.LineTo(cx + halfW, cy);
            path.LineTo(cx - halfW, cy + halfH);
        }
        else
        {
            path.MoveTo(cx + halfW, cy - halfH);
            path.LineTo(cx - halfW, cy);
            path.LineTo(cx + halfW, cy + halfH);
        }

        path.Close();
        canvas.DrawPath(path, strokePaint);
    }

    private static void DrawPauseBars(SKCanvas canvas, float cx, float cy, float size, SKPaint strokePaint)
    {
        float halfH = size * 0.34f;
        float offsetX = size * 0.18f;
        canvas.DrawLine(cx - offsetX, cy - halfH, cx - offsetX, cy + halfH, strokePaint);
        canvas.DrawLine(cx + offsetX, cy - halfH, cx + offsetX, cy + halfH, strokePaint);
    }

    private static void DrawStopSquare(SKCanvas canvas, float cx, float cy, float size, SKPaint strokePaint)
    {
        float half = size * 0.32f;
        canvas.DrawRect(cx - half, cy - half, half * 2.0f, half * 2.0f, strokePaint);
    }
}