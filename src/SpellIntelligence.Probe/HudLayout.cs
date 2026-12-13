namespace SpellIntelligence;

internal readonly record struct HudLayout(float X, float Y, float Scale, float MissionWidth, bool ShowDetails,
    bool ShowSpells, float OfferOffset, bool ShowIntelligence)
{
    internal const float DetailWidth = 320f;
    internal const float DetailBottom = 250f;
    internal const int IntelligenceTop = 254;
    internal const int IntelligenceRowHeight = 47;
    internal const int IntelligenceBottom = IntelligenceTop + 20 + 4 * IntelligenceRowHeight + 48;
    internal const float SpellOffset = 336f;
    internal const float SpellWidth = 272f;
    internal const float SpellBottom = 334f;
    internal const int SpellRowsTop = 45;
    internal const int SpellRowHeight = 32;
    internal const int OfferLineHeight = 16;

    internal static bool TryCreate(float safeX, float safeTop, float width, float height, int clockCharacters,
        out HudLayout layout)
    {
        layout = default;
        if (!float.IsFinite(safeX) || !float.IsFinite(safeTop) ||
            !float.IsFinite(width) || !float.IsFinite(height) || width < 180 || height < 100)
            return false;
        float scale = Math.Clamp(Math.Min(width / 1920f, height / 1080f), 0.7f, 1.5f);
        float mission = Math.Min(width - 24 * scale, Math.Max(218f, 140f + clockCharacters * 15f) * scale);
        bool showDetails = width >= (DetailWidth + 48) * scale && height >= (58 + DetailBottom + 12) * scale;
        bool showSpells = showDetails && width >= (SpellOffset + SpellWidth + 24) * scale &&
            height >= (58 + SpellBottom + 12) * scale;
        layout = new(safeX + 12 * scale, safeTop + 58 * scale, scale, mission, showDetails, showSpells,
            width / scale - SpellWidth - 24,
            showDetails && height >= (58 + IntelligenceBottom + 12) * scale);
        return true;
    }
}
