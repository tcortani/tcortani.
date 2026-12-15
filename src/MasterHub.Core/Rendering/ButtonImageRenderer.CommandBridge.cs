using System;
using MasterHub.Core.StarCitizen;
using SkiaSharp;

namespace MasterHub.Core.Rendering;

public static partial class ButtonImageRenderer
{
    /// <summary>Renders the real, read-only Star Citizen snapshot on the 240 px Command Bridge dial.</summary>
    public static byte[] RenderCommandBridgeDial(StarCitizenTelemetrySnapshot s, string mode)
    {
        using var surface = SKSurface.Create(new SKImageInfo(DialWidth, DialHeight, SKColorType.Rgba8888, SKAlphaType.Premul));
        var c = surface.Canvas;
        c.Clear(new SKColor(7, 13, 24));
        using var thin = new SKPaint { IsAntialias = true, Color = new SKColor(39, 66, 91), Style = SKPaintStyle.Stroke, StrokeWidth = 1 };
        using var accent = new SKPaint { IsAntialias = true, Color = new SKColor(52, 190, 213), Style = SKPaintStyle.Stroke, StrokeWidth = 4, StrokeCap = SKStrokeCap.Round };
        using var white = new SKPaint { IsAntialias = true, Color = new SKColor(231, 242, 250), TextAlign = SKTextAlign.Center, Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold) };
        using var muted = new SKPaint { IsAntialias = true, Color = new SKColor(117, 147, 169), TextAlign = SKTextAlign.Center, Typeface = SKTypeface.FromFamilyName("Arial") };
        using var green = new SKPaint { IsAntialias = true, Color = new SKColor(65, 213, 160), Style = SKPaintStyle.Fill };
        using var amber = new SKPaint { IsAntialias = true, Color = new SKColor(240, 174, 77), Style = SKPaintStyle.Fill };

        c.DrawCircle(120, 120, 115, thin);
        c.DrawCircle(120, 120, 108, thin);
        c.DrawArc(new SKRect(17, 17, 223, 223), 135, 270, false, accent);
        white.TextSize = 10; c.DrawText("MASTERHUB  /  STAR CITIZEN", 120, 31, white);
        muted.TextSize = 9; c.DrawText((mode ?? "FLIGHT").ToUpperInvariant(), 120, 48, muted);

        bool live = s.Status == StarCitizenTelemetryStatus.Live;
        c.DrawCircle(205, 31, 3.5f, live ? green : amber);

        if (!live)
        {
            white.TextSize = 22; c.DrawText(s.Status == StarCitizenTelemetryStatus.Connected ? "STANDBY" : "NO TELEMETRY", 120, 105, white);
            muted.TextSize = 10;
            c.DrawText(s.Status == StarCitizenTelemetryStatus.Connected ? "WAITING FOR PLAYER DATA" : "LOCAL GAME API UNAVAILABLE", 120, 125, muted);
            c.DrawText("NO VALUES ARE BEING ESTIMATED", 120, 143, muted);
            using var image = surface.Snapshot();
            using var jpeg = JpegEncoding.Encode(image, 92);
            return jpeg.ToArray();
        }

        string selected = (mode ?? "FLIGHT").ToUpperInvariant();
        if (selected == "TACTICAL") DrawTactical(c, s, white, muted, green, amber);
        else if (selected == "ENGINEERING") DrawEngineering(c, s, white, muted, green, amber);
        else if (selected == "NAVIGATION") DrawNavigation(c, s, white, muted, green, amber);
        else DrawFlight(c, s, white, muted, accent);

        using var result = surface.Snapshot();
        using var data = JpegEncoding.Encode(result, 92);
        return data.ToArray();
    }

    private static void DrawFlight(SKCanvas c, StarCitizenTelemetrySnapshot s, SKPaint white, SKPaint muted, SKPaint accent)
    {
        white.TextSize = 39; c.DrawText(Value(s.SpeedMps, "0"), 120, 111, white);
        muted.TextSize = 11; c.DrawText("m/s  •  VELOCITY", 120, 130, muted);
        c.DrawLine(38, 145, 202, 145, muted);
        DrawPair(c, "HEADING", Value(s.HeadingDegrees, "0") + "°", "RADAR ALT", Value(s.RadarAltitudeM, "0") + " m", 163, white, muted);
        DrawPair(c, "VERT SPEED", Value(s.VerticalSpeedMps, "0") + " m/s", "MASTER", s.MasterMode ?? "—", 190, white, muted);
        muted.TextSize = 8; c.DrawText(s.ShipName ?? s.ShipClass ?? "SHIP NOT IDENTIFIED", 120, 213, muted);
    }

    private static void DrawTactical(SKCanvas c, StarCitizenTelemetrySnapshot s, SKPaint white, SKPaint muted, SKPaint green, SKPaint amber)
    {
        white.TextSize = 20; c.DrawText("TACTICAL", 120, 83, white);
        DrawGaugeRow(c, "SHIELDS", Percent(s.ShieldLevel), s.ShieldLevel, 108, white, muted, green, amber);
        DrawGaugeRow(c, "HULL", Percent(s.HullHealth), s.HullHealth, 139, white, muted, green, amber);
        DrawPair(c, "WEAPONS READY", s.WeaponsReady.HasValue ? $"{s.WeaponsReady}/{s.WeaponsTotal}" : "—", "MASTER MODE", s.MasterMode ?? "—", 178, white, muted);
        DrawPair(c, "DECOYS", Value(s.Decoys), "NOISE", Value(s.Noise), 205, white, muted);
    }

    private static void DrawEngineering(SKCanvas c, StarCitizenTelemetrySnapshot s, SKPaint white, SKPaint muted, SKPaint green, SKPaint amber)
    {
        white.TextSize = 20; c.DrawText("ENGINEERING", 120, 83, white);
        DrawStatus(c, "ENGINES", s.EnginesOnline, 104, white, muted, green, amber);
        DrawStatus(c, "WEAPONS", s.WeaponsOnline, 128, white, muted, green, amber);
        DrawStatus(c, "SHIELDS", s.ShieldsOnline, 152, white, muted, green, amber);
        DrawStatus(c, "COOLERS", s.CoolersOnline, 176, white, muted, green, amber);
        DrawPair(c, "HYDROGEN", Percent(s.HydrogenFuel), "QUANTUM FUEL", Percent(s.QuantumFuel), 207, white, muted);
    }

    private static void DrawNavigation(SKCanvas c, StarCitizenTelemetrySnapshot s, SKPaint white, SKPaint muted, SKPaint green, SKPaint amber)
    {
        white.TextSize = 20; c.DrawText("NAVIGATION", 120, 83, white);
        muted.TextSize = 9; c.DrawText("MASTER MODE", 120, 106, muted);
        white.TextSize = 18; c.DrawText(s.MasterMode ?? "—", 120, 128, white);
        muted.TextSize = 9; c.DrawText("QUANTUM STATE", 120, 149, muted);
        white.TextSize = 15; c.DrawText(s.QuantumState ?? "—", 120, 169, white);
        muted.TextSize = 9; c.DrawText("DESTINATION", 120, 189, muted);
        white.TextSize = 12; c.DrawText(Short(s.QuantumDestination ?? "—", 24), 120, 205, white);
        muted.TextSize = 8; c.DrawText(s.QuantumEtaSeconds.HasValue ? $"ETA  {s.QuantumEtaSeconds.Value:0}s" : "ETA  —", 120, 220, muted);
    }

    private static void DrawPair(SKCanvas c, string leftLabel, string leftValue, string rightLabel, string rightValue, float y, SKPaint white, SKPaint muted)
    {
        muted.TextSize = 8; c.DrawText(leftLabel, 70, y, muted); c.DrawText(rightLabel, 170, y, muted);
        white.TextSize = 13; c.DrawText(Short(leftValue, 12), 70, y + 13, white); c.DrawText(Short(rightValue, 12), 170, y + 13, white);
    }

    private static void DrawStatus(SKCanvas c, string label, bool? value, float y, SKPaint white, SKPaint muted, SKPaint green, SKPaint amber)
    {
        muted.TextSize = 11; muted.TextAlign = SKTextAlign.Left; c.DrawText(label, 42, y, muted); muted.TextAlign = SKTextAlign.Center;
        using var status = new SKPaint { IsAntialias = true, Color = value == true ? green.Color : value == false ? amber.Color : new SKColor(90, 108, 126) };
        status.TextSize = 10; status.TextAlign = SKTextAlign.Right;
        c.DrawText(value == true ? "ONLINE" : value == false ? "OFFLINE" : "—", 198, y, status);
    }

    private static void DrawGaugeRow(SKCanvas c, string label, string value, float? raw, float y, SKPaint white, SKPaint muted, SKPaint green, SKPaint amber)
    {
        muted.TextAlign = SKTextAlign.Left; muted.TextSize = 9; c.DrawText(label, 38, y, muted);
        white.TextAlign = SKTextAlign.Right; white.TextSize = 11; c.DrawText(value, 202, y, white);
        float? fraction = raw.HasValue ? (raw.Value > 1f ? raw.Value / 100f : raw.Value) : null;
        using var bg = new SKPaint { IsAntialias = true, Color = new SKColor(36, 54, 72), Style = SKPaintStyle.Stroke, StrokeWidth = 5, StrokeCap = SKStrokeCap.Round };
        using var fg = new SKPaint { IsAntialias = true, Color = fraction.HasValue && fraction.Value < 0.25f ? amber.Color : green.Color, Style = SKPaintStyle.Stroke, StrokeWidth = 5, StrokeCap = SKStrokeCap.Round };
        c.DrawLine(39, y + 10, 201, y + 10, bg);
        if (fraction.HasValue) c.DrawLine(39, y + 10, 39 + 162 * Math.Clamp(fraction.Value, 0f, 1f), y + 10, fg);
        muted.TextAlign = SKTextAlign.Center; white.TextAlign = SKTextAlign.Center;
    }

    private static string Value(float? value, string format = "0.0") => value.HasValue ? value.Value.ToString(format, System.Globalization.CultureInfo.InvariantCulture) : "—";
    private static string Percent(float? value) => value.HasValue ? $"{(value.Value <= 1f ? value.Value * 100f : value.Value):0}%" : "—";
    private static string Short(string value, int max) => value.Length <= max ? value : value[..(max - 1)] + "…";
}
