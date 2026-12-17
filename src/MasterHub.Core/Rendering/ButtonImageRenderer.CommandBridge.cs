using System;
using System.Globalization;
using MasterHub.Core.StarCitizen;
using SkiaSharp;

namespace MasterHub.Core.Rendering;

public static partial class ButtonImageRenderer
{
    private static readonly SKColor BridgeBackground = new(7, 13, 24);
    private static readonly SKColor BridgeText = new(231, 242, 250);
    private static readonly SKColor BridgeMuted = new(117, 147, 169);
    private static readonly SKColor BridgeAccent = new(52, 190, 213);
    private static readonly SKColor BridgeGreen = new(65, 213, 160);
    private static readonly SKColor BridgeAmber = new(240, 174, 77);
    private static readonly SKColor BridgeRed = new(255, 76, 91);

    /// <summary>Renders the real, read-only Star Citizen snapshot on the 240 px Command Bridge dial.</summary>
    public static byte[] RenderCommandBridgeDial(StarCitizenTelemetrySnapshot s, string mode, string? roleLabel = null, string? stationLabel = null, string? accentHex = null)
    {
        using var surface = SKSurface.Create(new SKImageInfo(DialWidth, DialHeight, SKColorType.Rgba8888, SKAlphaType.Premul));
        var c = surface.Canvas;
        c.Clear(BridgeBackground);
        // The hardware dial is a small circular LCD. Clip every HUD element to its round active area.
        var screenMaskBuilder = new SKPathBuilder();
        screenMaskBuilder.AddCircle(DialWidth / 2f, DialHeight / 2f, Math.Min(DialWidth, DialHeight) / 2f - 2f);
        using var screenMask = screenMaskBuilder.Detach();
        c.ClipPath(screenMask, SKClipOperation.Intersect, antialias: true);
        var accentColor = ParseRoleAccent(accentHex);
        using var thin = new SKPaint { IsAntialias = true, Color = new SKColor(39, 66, 91), Style = SKPaintStyle.Stroke, StrokeWidth = 1 };
        using var accent = new SKPaint { IsAntialias = true, Color = accentColor, Style = SKPaintStyle.Stroke, StrokeWidth = 4, StrokeCap = SKStrokeCap.Round };
        using var liveDot = new SKPaint { IsAntialias = true, Color = s.Status == StarCitizenTelemetryStatus.Live ? BridgeGreen : BridgeAmber };
        c.DrawCircle(120, 120, 115, thin);
        c.DrawCircle(120, 120, 108, thin);
        c.DrawArc(new SKRect(17, 17, 223, 223), 135, 270, false, accent);
        DrawSystemRing(c, s);
        DrawText(c, "MASTERHUB / STAR CITIZEN", 120, 31, 10, BridgeText, bold: true);
        string contextLine = (mode ?? "FLIGHT").ToUpperInvariant();
        if (!string.IsNullOrWhiteSpace(roleLabel))
        {
            contextLine += " • " + Short(roleLabel, 16);
            if (!string.IsNullOrWhiteSpace(stationLabel))
                contextLine += " • " + Short(stationLabel, 16);
        }
        DrawText(c, Short(contextLine, 48).ToUpperInvariant(), 120, 48, 7, accentColor, bold: true);
        c.DrawCircle(205, 31, 3.5f, liveDot);
        DrawSystemLegend(c, s);

        bool live = s.Status == StarCitizenTelemetryStatus.Live;
        if (!live)
        {
            DrawText(c, s.Status == StarCitizenTelemetryStatus.Connected ? "STANDBY" : "NO TELEMETRY", 120, 105, 22, BridgeText, bold: true);
            DrawText(c, s.Status == StarCitizenTelemetryStatus.Connected ? "WAITING FOR PLAYER DATA" : "LOCAL GAME API UNAVAILABLE", 120, 125, 10, BridgeMuted);
            DrawText(c, "NO VALUES ARE BEING ESTIMATED", 120, 143, 9, BridgeMuted);
            return EncodeDial(c, surface);
        }

        string selected = (mode ?? "FLIGHT").ToUpperInvariant();
        if (selected == "COMBAT") DrawCombat(c, s);
        else if (selected == "NAVIGATION") DrawNavigation(c, s);
        else if (selected == "GROUND") DrawGround(c, s);
        else if (selected == "ENGINEERING") DrawEngineering(c, s);
        else if (selected == "TACTICAL") DrawTactical(c, s);
        else DrawFlight(c, s);

        return EncodeDial(c, surface);
    }

    /// <summary>Previews a selectable Star Citizen profile on the circular rotary display.</summary>
    public static byte[] RenderProfileSelectorDial(string profileName, string profileId, int index, int total, string? accentHex = null)
    {
        using var surface = SKSurface.Create(new SKImageInfo(DialWidth, DialHeight, SKColorType.Rgba8888, SKAlphaType.Premul));
        var c = surface.Canvas;
        c.Clear(BridgeBackground);
        var maskBuilder = new SKPathBuilder();
        maskBuilder.AddCircle(DialWidth / 2f, DialHeight / 2f, Math.Min(DialWidth, DialHeight) / 2f - 2f);
        using var mask = maskBuilder.Detach();
        c.ClipPath(mask, SKClipOperation.Intersect, antialias: true);
        var accentColor = ParseRoleAccent(accentHex);
        using var ring = new SKPaint { IsAntialias = true, Color = accentColor, Style = SKPaintStyle.Stroke, StrokeWidth = 3 };
        using var track = new SKPaint { IsAntialias = true, Color = new SKColor(39, 66, 91), Style = SKPaintStyle.Stroke, StrokeWidth = 1 };
        c.DrawCircle(120, 120, 108, track);
        c.DrawArc(new SKRect(17, 17, 223, 223), -90, 360f * (index + 1) / Math.Max(1, total), false, ring);
        DrawText(c, "MASTER CONTROL", 120, 43, 11, BridgeText, bold: true);
        DrawText(c, "PROFILE PREVIEW", 120, 63, 9, BridgeMuted);
        string symbol = profileId switch
        {
            "star-citizen-cockpit" => "SHIP",
            "personal-controls" => "ON FOOT",
            "ground-rover" => "ROVER",
            "speeder-bike" => "BIKE",
            "racing-vehicle" => "RACE",
            "industrial-mining" => "MINING",
            "cargo-logistics" => "CARGO",
            "ground-combat" => "COMBAT",
            "medical-ground" => "MEDICAL",
            "power-suit" => "POWER SUIT",
            _ => "PROFILE"
        };
        DrawText(c, symbol, 120, 116, 24, BridgeText, bold: true);
        DrawText(c, Short(profileName.Replace("Star Citizen - ", "", StringComparison.OrdinalIgnoreCase), 23), 120, 145, 11, accentColor, bold: true);
        DrawText(c, "TURN  •  BROWSE", 120, 185, 9, BridgeMuted);
        DrawText(c, "PRESS  •  SELECT", 120, 201, 9, BridgeGreen, bold: true);
        DrawText(c, $"{index + 1} / {total}", 120, 218, 9, BridgeMuted);
        return EncodeDial(c, surface);
    }

    /// <summary>Shows active and pending job/station selections without replacing the live telemetry service.</summary>
    public static byte[] RenderRoleSelectorDial(
        string selector,
        string activeJob,
        string activeStation,
        string pendingValue,
        int index,
        int total,
        string accentHex,
        bool requiresManualVerification,
        bool confirmed)
    {
        using var surface = SKSurface.Create(new SKImageInfo(DialWidth, DialHeight, SKColorType.Rgba8888, SKAlphaType.Premul));
        var c = surface.Canvas;
        c.Clear(BridgeBackground);
        var maskBuilder = new SKPathBuilder();
        maskBuilder.AddCircle(DialWidth / 2f, DialHeight / 2f, Math.Min(DialWidth, DialHeight) / 2f - 2f);
        using var mask = maskBuilder.Detach();
        c.ClipPath(mask, SKClipOperation.Intersect, antialias: true);

        var accentColor = ParseRoleAccent(accentHex);
        using var track = new SKPaint { IsAntialias = true, Color = new SKColor(39, 66, 91), Style = SKPaintStyle.Stroke, StrokeWidth = 1 };
        using var accent = new SKPaint { IsAntialias = true, Color = accentColor, Style = SKPaintStyle.Stroke, StrokeWidth = 4, StrokeCap = SKStrokeCap.Round };
        c.DrawCircle(120, 120, 108, track);
        c.DrawArc(new SKRect(17, 17, 223, 223), -90, 360f * (index + 1) / Math.Max(1, total), false, accent);

        DrawText(c, "MASTER CONTROL", 120, 34, 11, BridgeText, bold: true);
        DrawText(c, confirmed ? "SELECTION CONFIRMED" : selector.ToUpperInvariant() + " PREVIEW", 120, 52, 9, confirmed ? BridgeGreen : accentColor, bold: true);
        DrawText(c, "ACTIVE JOB  " + Short(activeJob, 18), 120, 76, 8, BridgeMuted);
        DrawText(c, "ACTIVE STATION  " + Short(activeStation, 18), 120, 90, 8, BridgeMuted);
        DrawText(c, confirmed ? "SAVED" : "PENDING SELECTION", 120, 116, 9, confirmed ? BridgeGreen : accentColor, bold: true);
        DrawText(c, Short(pendingValue, 22), 120, 145, 17, BridgeText, bold: true);
        DrawText(c, requiresManualVerification ? "MANUAL • VERIFY STATION" : "PROFILE DEFAULT ROLE", 120, 164, 8, BridgeMuted);
        if (confirmed)
        {
            DrawText(c, "RETURNING TO LIVE DASHBOARD", 120, 197, 8, BridgeGreen, bold: true);
        }
        else
        {
            DrawText(c, "TURN  •  BROWSE", 120, 181, 8, BridgeMuted);
            DrawText(c, "PRESS  •  CONFIRM", 120, 194, 8, BridgeGreen, bold: true);
            DrawText(c, "MAIN DIAL  •  CANCEL", 120, 207, 8, BridgeMuted);
            DrawText(c, $"{index + 1} / {total}", 120, 219, 8, BridgeMuted);
        }
        return EncodeDial(c, surface);
    }

    private static SKColor ParseRoleAccent(string? hex)
    {
        if (!string.IsNullOrWhiteSpace(hex) && hex.Length == 7 && hex[0] == '#' &&
            byte.TryParse(hex.Substring(1, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte r) &&
            byte.TryParse(hex.Substring(3, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte g) &&
            byte.TryParse(hex.Substring(5, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte b))
            return new SKColor(r, g, b);
        return BridgeAccent;
    }

    private static byte[] EncodeDial(SKCanvas canvas, SKSurface surface)
    {
        using var result = surface.Snapshot();
        using var data = JpegEncoding.Encode(result, 92);
        return data.ToArray();
    }

    private static void DrawFlight(SKCanvas c, StarCitizenTelemetrySnapshot s)
    {
        DrawText(c, Value(s.SpeedMps, "0"), 120, 111, 39, BridgeText, bold: true);
        DrawText(c, "m/s  •  VELOCITY", 120, 130, 11, BridgeMuted);
        using var line = new SKPaint { IsAntialias = true, Color = BridgeMuted, StrokeWidth = 1 };
        c.DrawLine(38, 145, 202, 145, line);
        DrawPair(c, "HEADING", Value(s.HeadingDegrees, "0") + "°", "RADAR ALT", Value(s.RadarAltitudeM, "0") + " m", 163);
        DrawPair(c, "VERT SPEED", Value(s.VerticalSpeedMps, "0") + " m/s", "MASTER", s.MasterMode ?? "—", 190);
        DrawText(c, s.ShipName ?? s.ShipClass ?? "SHIP NOT IDENTIFIED", 120, 213, 8, BridgeMuted);
    }

    private static void DrawCombat(SKCanvas c, StarCitizenTelemetrySnapshot s)
    {
        DrawText(c, "COMBAT", 120, 78, 20, BridgeText, bold: true);
        DrawText(c, s.WeaponsReady.HasValue ? $"{s.WeaponsReady}/{s.WeaponsTotal}" : "—", 120, 119, 34, BridgeText, bold: true);
        DrawText(c, "WEAPONS READY", 120, 137, 9, BridgeMuted);
        DrawGaugeRow(c, "SHIELDS", Percent(s.ShieldLevel), s.ShieldLevel, 158);
        DrawGaugeRow(c, "HULL", Percent(s.HullHealth), s.HullHealth, 184);
        DrawPair(c, "DECOYS", Value(s.Decoys), "NOISE", Value(s.Noise), 211);
    }

    private static void DrawTactical(SKCanvas c, StarCitizenTelemetrySnapshot s)
    {
        DrawText(c, "TACTICAL", 120, 80, 20, BridgeText, bold: true);
        DrawStatus(c, "WEAPONS", s.WeaponsOnline, 108);
        DrawStatus(c, "SHIELDS", s.ShieldsOnline, 132);
        DrawGaugeRow(c, "SHIELD LEVEL", Percent(s.ShieldLevel), s.ShieldLevel, 157);
        DrawGaugeRow(c, "HULL", Percent(s.HullHealth), s.HullHealth, 184);
        DrawPair(c, "MASTER", s.MasterMode ?? "—", "OPERATOR", s.OperatorMode ?? "—", 210);
    }

    private static void DrawGround(SKCanvas c, StarCitizenTelemetrySnapshot s)
    {
        DrawText(c, Value(s.SpeedMps, "0"), 120, 111, 36, BridgeText, bold: true);
        DrawText(c, "m/s  •  GROUND SPEED", 120, 130, 10, BridgeMuted);
        using var line = new SKPaint { IsAntialias = true, Color = BridgeMuted, StrokeWidth = 1 };
        c.DrawLine(38, 145, 202, 145, line);
        DrawPair(c, "RADAR ALT", Value(s.RadarAltitudeM, "0") + " m", "VERT SPEED", Value(s.VerticalSpeedMps, "0") + " m/s", 163);
        DrawPair(c, "LANDING GEAR", Deployment(s.GearDeployed), "VTOL", Deployment(s.VtolDeployed), 190);
        DrawText(c, s.ShipName ?? s.ShipClass ?? "VEHICLE NOT IDENTIFIED", 120, 213, 8, BridgeMuted);
    }

    private static void DrawEngineering(SKCanvas c, StarCitizenTelemetrySnapshot s)
    {
        DrawText(c, "ENGINEERING", 120, 83, 20, BridgeText, bold: true);
        DrawStatus(c, "ENGINES", s.EnginesOnline, 104);
        DrawStatus(c, "WEAPONS", s.WeaponsOnline, 128);
        DrawStatus(c, "SHIELDS", s.ShieldsOnline, 152);
        DrawStatus(c, "COOLERS", s.CoolersOnline, 176);
        DrawPair(c, "HYDROGEN", Percent(s.HydrogenFuel), "QUANTUM FUEL", Percent(s.QuantumFuel), 207);
    }

    private static void DrawNavigation(SKCanvas c, StarCitizenTelemetrySnapshot s)
    {
        DrawText(c, "NAVIGATION", 120, 83, 20, BridgeText, bold: true);
        DrawText(c, "MASTER MODE", 120, 106, 9, BridgeMuted);
        DrawText(c, s.MasterMode ?? "—", 120, 128, 18, BridgeText, bold: true);
        DrawText(c, "QUANTUM STATE", 120, 149, 9, BridgeMuted);
        DrawText(c, s.QuantumState ?? "—", 120, 169, 15, BridgeText, bold: true);
        DrawText(c, "DESTINATION", 120, 189, 9, BridgeMuted);
        DrawText(c, Short(s.QuantumDestination ?? "—", 24), 120, 205, 12, BridgeText);
        DrawText(c, s.QuantumEtaSeconds.HasValue ? $"ETA  {s.QuantumEtaSeconds.Value:0}s" : "ETA  —", 120, 220, 8, BridgeMuted);
    }

    private static void DrawSystemRing(SKCanvas c, StarCitizenTelemetrySnapshot s)
    {
        var bounds = new SKRect(9, 9, 231, 231);
        using var track = new SKPaint { IsAntialias = true, Color = new SKColor(28, 47, 64), Style = SKPaintStyle.Stroke, StrokeWidth = 6, StrokeCap = SKStrokeCap.Round };
        using var shield = new SKPaint { IsAntialias = true, Color = LevelColor(s.ShieldLevel, s.ShieldsOnline), Style = SKPaintStyle.Stroke, StrokeWidth = 6, StrokeCap = SKStrokeCap.Round };
        using var engines = new SKPaint { IsAntialias = true, Color = StatusColor(s.EnginesOnline), Style = SKPaintStyle.Stroke, StrokeWidth = 6, StrokeCap = SKStrokeCap.Round };
        using var weapons = new SKPaint { IsAntialias = true, Color = StatusColor(s.WeaponsOnline), Style = SKPaintStyle.Stroke, StrokeWidth = 6, StrokeCap = SKStrokeCap.Round };
        c.DrawArc(bounds, 140, 40, false, track);
        c.DrawArc(bounds, 260, 40, false, track);
        c.DrawArc(bounds, 20, 40, false, track);
        c.DrawArc(bounds, 140, 40, false, shield);
        c.DrawArc(bounds, 260, 40, false, engines);
        c.DrawArc(bounds, 20, 40, false, weapons);
    }

    private static void DrawSystemLegend(SKCanvas c, StarCitizenTelemetrySnapshot s)
    {
        DrawText(c, "SHD", 48, 65, 8, LevelColor(s.ShieldLevel, s.ShieldsOnline), bold: true);
        DrawText(c, "ENG", 120, 65, 8, StatusColor(s.EnginesOnline), bold: true);
        DrawText(c, "WPN", 192, 65, 8, StatusColor(s.WeaponsOnline), bold: true);
    }

    private static SKColor StatusColor(bool? online) => online == true ? BridgeAccent : online == false ? BridgeRed : BridgeAmber;

    private static SKColor LevelColor(float? value, bool? online = null)
    {
        if (online == false) return BridgeRed;
        if (!value.HasValue) return online == true ? BridgeAccent : BridgeAmber;
        float fraction = value.Value > 1f ? value.Value / 100f : value.Value;
        return fraction < 0.15f ? BridgeRed : fraction < 0.40f ? BridgeAmber : BridgeAccent;
    }

    private static void DrawPair(SKCanvas c, string leftLabel, string leftValue, string rightLabel, string rightValue, float y)
    {
        DrawText(c, leftLabel, 70, y, 8, BridgeMuted);
        DrawText(c, rightLabel, 170, y, 8, BridgeMuted);
        DrawText(c, Short(leftValue, 12), 70, y + 13, 13, BridgeText, bold: true);
        DrawText(c, Short(rightValue, 12), 170, y + 13, 13, BridgeText, bold: true);
    }

    private static void DrawStatus(SKCanvas c, string label, bool? value, float y)
    {
        DrawText(c, label, 42, y, 11, BridgeMuted, SKTextAlign.Left);
        DrawText(c, value == true ? "ONLINE" : value == false ? "OFFLINE" : "—", 198, y, 10,
            StatusColor(value), SKTextAlign.Right, bold: true);
    }

    private static void DrawGaugeRow(SKCanvas c, string label, string value, float? raw, float y)
    {
        DrawText(c, label, 38, y, 9, BridgeMuted, SKTextAlign.Left);
        DrawText(c, value, 202, y, 11, BridgeText, SKTextAlign.Right, bold: true);
        float? fraction = raw.HasValue ? (raw.Value > 1f ? raw.Value / 100f : raw.Value) : null;
        using var bg = new SKPaint { IsAntialias = true, Color = new SKColor(36, 54, 72), Style = SKPaintStyle.Stroke, StrokeWidth = 5, StrokeCap = SKStrokeCap.Round };
        using var fg = new SKPaint { IsAntialias = true, Color = LevelColor(raw), Style = SKPaintStyle.Stroke, StrokeWidth = 5, StrokeCap = SKStrokeCap.Round };
        c.DrawLine(39, y + 10, 201, y + 10, bg);
        if (fraction.HasValue) c.DrawLine(39, y + 10, 39 + 162 * Math.Clamp(fraction.Value, 0f, 1f), y + 10, fg);
    }

    private static void DrawText(SKCanvas canvas, string text, float x, float y, float size, SKColor color,
        SKTextAlign align = SKTextAlign.Center, bool bold = false)
    {
        using var font = new SKFont(GetOrCreateTypeface("Arial", bold ? SKFontStyle.Bold : SKFontStyle.Normal), size);
        using var paint = new SKPaint { Color = color, IsAntialias = true };
        canvas.DrawText(text, x, y, align, font, paint);
    }

    private static string Deployment(bool? deployed) => deployed == true ? "DEPLOYED" : deployed == false ? "RETRACTED" : "—";
    private static string Value(float? value, string format = "0.0") => value.HasValue ? value.Value.ToString(format, System.Globalization.CultureInfo.InvariantCulture) : "—";
    private static string Percent(float? value) => value.HasValue ? $"{(value.Value <= 1f ? value.Value * 100f : value.Value):0}%" : "—";
    private static string Short(string value, int max) => value.Length <= max ? value : value[..(max - 1)] + "…";
}
