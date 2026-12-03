namespace SpellIntelligence;

internal readonly record struct HudTelemetry(bool Hud, bool Hidden, bool Enemy, bool Defense, bool Startup)
{
    internal static HudTelemetry Read(Func<string, bool> exists)
    {
        bool hud = exists("si-t006-hud-diagnostics");
        return new(hud, hud && exists("si-t006-hud-hidden"), exists("si-t009-enemy-diagnostics"),
            exists("si-t011-defense-diagnostics"), exists("si-t012-startup-diagnostics"));
    }
}
