namespace SpellIntelligence;

internal enum HudPreset { Classic, Right }

[Flags]
internal enum HudSections { None = 0, Enemy = 1, Defense = 2, Spells = 4, All = 7 }

internal readonly record struct HudLayout(float X, float Y, float Scale, float MissionWidth, bool ShowDetails,
    bool ShowSpells, float OfferOffset, bool ShowIntelligence, bool ShowRate)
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
    internal const int RateBottom = 490; // Eight spells plus the observed-rate block.

    // Backdrop edges in HUD units, 8 units of padding around the text columns.
    internal const float PanelLeft = 4f;
    internal const float LeftPanelWidth = 320f;
    internal const float DetailPanelWidth = 324f;
    internal const float LeftPanelTop = 2f;
    internal const float SpellPanelTop = 18f;
    internal const float SpellPanelWidth = 280f;
    internal const float DetailPanelTop = IntelligenceTop - 2;

    internal static float LeftPanelBottom(bool details, HudSections shown) =>
        details && (shown & HudSections.Defense) != 0 ? DetailBottom
        : details && (shown & HudSections.Enemy) != 0 ? 170 : 84;

    internal static float SpellPanelBottom(int rows, bool configuration, int rateLines) =>
        rows == 0 ? 67
        : SpellRowsTop + SpellRowHeight * rows + 4 +
          (rateLines > 0 ? 22 + OfferLineHeight * rateLines + 4 : configuration ? 20 : 0);

    internal static float OfferPanelBottom(int lines) => SpellRowsTop + OfferLineHeight * lines + 6;

    internal static float TextPanelHeight(int lines) =>
        Math.Min(lines * OfferLineHeight + 10, IntelligenceBottom - DetailPanelTop);

    internal static bool TryCreate(float safeX, float safeTop, float width, float height, int clockCharacters,
        out HudLayout layout, HudPreset preset = HudPreset.Classic,
        float userScale = 1, float offsetX = 0, float offsetY = 0)
    {
        layout = default;
        if (!float.IsFinite(safeX) || !float.IsFinite(safeTop) ||
            !float.IsFinite(width) || !float.IsFinite(height) || width < 180 || height < 100)
            return false;
        float scale = Math.Clamp(Math.Min(width / 1920f, height / 1080f), 0.7f, 1.5f) *
            (float.IsFinite(userScale) ? Math.Clamp(userScale, 0.5f, 1.5f) : 1);
        float mission = Math.Min(width - 24 * scale, Math.Max(218f, 140f + clockCharacters * 15f) * scale);
        bool right = preset == HudPreset.Right;
        // Right starts lower to clear the native objective bar along the top edge.
        float top = right ? 100 : 58;
        bool showDetails = width >= (DetailWidth + 48) * scale && height >= (top + DetailBottom + 12) * scale;
        bool showSpells = showDetails && width >= (SpellOffset + SpellWidth + 24) * scale &&
            height >= (top + SpellBottom + 12) * scale;
        float group = showSpells ? (SpellOffset + SpellWidth) * scale
            : showDetails ? (DetailWidth + 12) * scale : mission;
        float x = right ? safeX + width - 12 * scale - group : safeX + 12 * scale;
        // Offsets are in HUD units and never push the group off screen. Zero keeps the preset position exactly.
        float dx = 0, dy = 0;
        if (float.IsFinite(offsetX) && offsetX != 0)
            dx = Math.Max(safeX, Math.Min(x + offsetX * scale, safeX + width - group)) - x;
        if (float.IsFinite(offsetY) && offsetY != 0)
        {
            dy = Math.Max(0, Math.Min((top + offsetY) * scale, height - 80 * scale)) - top * scale;
            // Sections that no longer fit below the new top are not drawn.
            showDetails &= height >= (top + DetailBottom + 12) * scale + dy;
            showSpells &= showDetails && height >= (top + SpellBottom + 12) * scale + dy;
        }
        // Classic keeps offers at the right screen edge, but never left of the spell column.
        float offers = width / scale - SpellWidth - 24;
        if (dx != 0)
            offers = Math.Max(SpellOffset, offers - dx / scale);
        layout = new(x + dx, safeTop + top * scale + dy,
            scale, mission, showDetails, showSpells,
            // Offsets are relative to X. Right keeps offers in the spell column, which never draws beside them.
            right ? SpellOffset : offers,
            showDetails && height >= (top + IntelligenceBottom + 12) * scale + dy,
            showSpells && height >= (top + RateBottom + 12) * scale + dy);
        return true;
    }
}
