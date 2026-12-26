extern alias UnityCore;
extern alias UnityImgui;
extern alias UnityText;

using System.Diagnostics;
using UnityCore::UnityEngine;
using UnityImgui::UnityEngine;
using FontStyle = UnityText::UnityEngine.FontStyle;

namespace SpellIntelligence;

internal sealed class MissionClockHud
{
    private static readonly Color Identity = new(0.78f, 0.93f, 0.95f, 1f);
    private static readonly Color Foreground = new(0.95f, 0.97f, 1f, 1f);
    private GUIStyle? identityStyle, captionStyle, clockStyle;
    private static readonly Color Backdrop = new(0.04f, 0.07f, 0.12f, 1f);
    private static readonly Color Accent = new(0.45f, 0.86f, 0.95f, 0.9f);
    private GUIStyle? panelStyle;
    private GUIContent? panelContent;
    private string? countedText;
    private int countedLines;
    internal float PanelOpacity { get; set; }
    internal GameSkin? Skin { get; set; }
    private const string SpellUnavailableText = "Spell intelligence\nOwned spell sample unavailable.";
    private const string ElementUnavailableText = "Element intelligence\nOwned spell sample unavailable.";
    private GUIContent? identityLabel, captionLabel, clockLabel;
    private GUIContent[]? detailLabels;
    private GUIContent[]? spellLabels;
    private readonly string?[] lastDetails = new string?[5];
    private readonly string?[] lastSpells = new string?[SpellRosterProvider.Limit + 3];
    private string? lastText;
    private float fontScale;
    internal HudPreset Preset { get; set; }
    internal float UserScale { get; set; } = 1;
    internal HudSections Shown { get; set; } = HudSections.All;
    internal (float X, float Y) Offset { get; set; }
    private GUIContent? combatBlock;
    private string? lastCombat;
    private GUIContent? intelligenceHeading, intelligenceFooter, intelligenceEmpty, intelligencePending;
    private GUIContent? intelligenceBlock, spellBlock, spellFallback, spellUnavailable, elementUnavailable;
    private string? lastIntelligenceBlock, lastSpellBlock, lastSpellFallback;
    private GUIContent[]? observedLabels, estimatedLabels;
    private readonly string?[] lastObservedLabels = new string?[EnemyTypeCatalog.TypeCount];
    private readonly string?[] lastEstimatedLabels = new string?[EnemyTypeCatalog.TypeCount];

    public bool Draw(string text, CombinedHudPresentation sections, SpellHudPresentation? spells,
        UpgradeOfferPresentation? offers, out HudLayout layout, StartupProfiler? profiler = null)
    {
        profiler?.Mark(PaintStep.DrawEntry);
        Rect safe = Screen.safeArea;
        profiler?.Mark(PaintStep.SafeArea);
        if (!HudLayout.TryCreate(safe.x, Screen.height - safe.yMax, safe.width, safe.height, text.Length, out layout, Preset, UserScale,
                Offset.X, Offset.Y))
            return false;

        float scale = layout.Scale;
        if (identityStyle is null)
        {
            identityLabel = new GUIContent("Spell Intelligence");
            captionLabel = new GUIContent("Mission Time");
            clockLabel = new GUIContent();
            profiler?.Mark(PaintStep.Content);
            identityStyle = new GUIStyle();
            captionStyle = new GUIStyle();
            clockStyle = new GUIStyle();
            profiler?.Mark(PaintStep.Styles);
            identityStyle.normal.textColor = Identity;
            captionStyle.normal.textColor = Foreground;
            clockStyle.normal.textColor = Foreground;
            if (PanelOpacity > 0)
            {
                // A label background uses calls this game build keeps; GUI.DrawTexture is stripped.
                panelContent = new GUIContent(string.Empty);
                panelStyle = new GUIStyle();
                panelStyle.normal.background = Texture2D.whiteTexture;
                identityStyle.fontStyle = FontStyle.Bold;
                clockStyle.fontStyle = FontStyle.Bold;
            }
            profiler?.Mark(PaintStep.StyleStates);
        }

        if (fontScale != scale)
        {
            identityStyle.fontSize = (int)Math.Round(14 * scale);
            captionStyle!.fontSize = (int)Math.Round(13 * scale);
            clockStyle!.fontSize = (int)Math.Round(24 * scale);
            fontScale = scale;
        }
        if (!ReferenceEquals(lastText, text))
        {
            clockLabel!.text = text;
            lastText = text;
        }
        profiler?.Mark(PaintStep.FontAndText);

        float width = layout.MissionWidth;
        float x = layout.X;
        float y = layout.Y;
        var heading = new Rect(x + 12 * scale, y + 7 * scale, width - 24 * scale, 20 * scale);
        var caption = new Rect(x + 12 * scale, y + 28 * scale, width - 24 * scale, 18 * scale);
        var clock = new Rect(x + 12 * scale, y + 46 * scale, width - 24 * scale, 34 * scale);
        profiler?.Mark(PaintStep.Geometry);

        Color previous = GUI.color;
        profiler?.Mark(PaintStep.ColorRead);
        try
        {
            DrawPanel(layout, HudLayout.PanelLeft, HudLayout.LeftPanelTop,
                layout.ShowDetails ? HudLayout.LeftPanelWidth : width / scale - HudLayout.PanelLeft,
                HudLayout.LeftPanelBottom(layout.ShowDetails, Shown));
            GUI.color = Color.white;
            profiler?.Mark(PaintStep.ColorSet);
            Label(heading, identityLabel!, "Spell Intelligence", identityStyle, scale);
            profiler?.Mark(PaintStep.IdentityLabel);
            Label(caption, captionLabel!, "Mission Time", captionStyle!, scale);
            profiler?.Mark(PaintStep.CaptionLabel);
            Label(clock, clockLabel!, text, clockStyle!, scale);
            profiler?.Mark(PaintStep.ClockLabel);
            if (layout.ShowDetails)
                DrawSections(layout, sections);
            return layout.ShowSpells && spells is not null && DrawSpells(layout, spells, offers);
        }
        finally
        {
            GUI.color = previous;
            profiler?.Mark(PaintStep.ColorRestore);
        }
    }

    internal void PrepareIntelligence(IntelligenceDetailPresentation details, long now)
    {
        if (!details.Active)
            return;
        if (intelligenceHeading is null)
        {
            intelligenceBlock = new();
            intelligenceHeading = new(IntelligenceDetailPresentation.Heading);
            intelligenceFooter = new(IntelligenceDetailPresentation.Footer);
            intelligenceEmpty = new(IntelligenceDetailPresentation.Empty);
            intelligencePending = new(IntelligenceDetailPresentation.Pending);
            observedLabels = new GUIContent[EnemyTypeCatalog.TypeCount];
            estimatedLabels = new GUIContent[EnemyTypeCatalog.TypeCount];
            for (int i = 0; i < observedLabels.Length; i++)
            {
                observedLabels[i] = new();
                estimatedLabels[i] = new();
            }
        }
        Bind(intelligenceBlock!, ref lastIntelligenceBlock, details.CachedBlock(now));
        for (int i = 0; i < EnemyTypeCatalog.TypeCount; i++)
        {
            Bind(observedLabels![i], ref lastObservedLabels[i], details.Text(i, false));
            Bind(estimatedLabels![i], ref lastEstimatedLabels[i], details.Text(i, true));
        }
    }

    internal void PrepareIntelligence(SpellIntelligenceDetail details)
    {
        if (spellBlock is null)
        {
            spellBlock = new();
            spellFallback = new();
            spellUnavailable = new(SpellUnavailableText);
            elementUnavailable = new(ElementUnavailableText);
        }
        Bind(spellBlock, ref lastSpellBlock, details.Primary);
        Bind(spellFallback!, ref lastSpellFallback, details.Fallback);
    }

    internal void PrepareCombat(string? text) =>
        Bind(combatBlock ??= new(), ref lastCombat, text ?? "Combat summary unavailable.");

    internal void DrawCombat(HudLayout layout)
    {
        Color previous = GUI.color;
        try
        {
            DrawTextPanel(layout, lastCombat);
            DrawIntelligenceBlock(layout, combatBlock!, lastCombat);
        }
        finally
        {
            GUI.color = previous;
        }
    }

    internal void DrawIntelligence(HudLayout layout, SpellIntelligenceDetail details, IntelligenceView view, long now)
    {
        GUIContent label = !details.IsCurrent(now)
            ? view == IntelligenceView.Element ? elementUnavailable! : spellUnavailable!
            : view == IntelligenceView.Spell && details.HasStats(now, SpellHudPresentation.DetailMaxAge)
                ? spellBlock! : spellFallback!;
        Color previous = GUI.color;
        try
        {
            string? block = ReferenceEquals(label, spellBlock) ? lastSpellBlock
                : ReferenceEquals(label, spellFallback) ? lastSpellFallback : null;
            DrawTextPanel(layout, block);
            DrawIntelligenceBlock(layout, label,
                block ?? (ReferenceEquals(label, elementUnavailable) ? ElementUnavailableText : SpellUnavailableText));
        }
        finally
        {
            GUI.color = previous;
        }
    }

    // Two-line fallback when the text is one of the fixed "unavailable" labels.
    private void DrawTextPanel(HudLayout layout, string? text)
    {
        if (panelStyle is null)
            return;
        if (text is not null && !ReferenceEquals(countedText, text))
        {
            countedText = text;
            countedLines = 1;
            foreach (char c in text)
                if (c == '\n')
                    countedLines++;
        }
        DrawPanel(layout, HudLayout.PanelLeft, HudLayout.DetailPanelTop, HudLayout.DetailPanelWidth,
            HudLayout.DetailPanelTop + HudLayout.TextPanelHeight(text is null ? 2 : countedLines));
    }

    // All values are HUD units. Leaves GUI.color white for the text that follows.
    private void DrawPanel(HudLayout layout, float left, float top, float width, float bottom)
    {
        if (panelStyle is null)
            return;
        float scale = layout.Scale;
        float x = layout.X + left * scale, y = layout.Y + top * scale;
        if (Skin is { Ready: true })
        {
            var bounds = new Rect(x, y, width * scale, (bottom - top) * scale);
            if (HudLayout.Docks(x, scale))
                Skin.Dock(bounds, PanelOpacity, scale);
            else
                Skin.Panel(bounds, PanelOpacity, scale);
            return;
        }
        GUI.color = new Color(Backdrop.r, Backdrop.g, Backdrop.b, PanelOpacity);
        GUI.Label(new Rect(x, y, width * scale, (bottom - top) * scale), panelContent!, panelStyle);
        GUI.color = Accent;
        GUI.Label(new Rect(x, y, width * scale, 2 * scale), panelContent!, panelStyle);
        GUI.color = Color.white;
    }

    private void Label(Rect bounds, GUIContent content, string? value, GUIStyle style, float scale, float pad = 24)
    {
        if (Skin is { Ready: true })
        {
            TextRole role = ReferenceEquals(style, captionStyle) ? TextRole.Body
                : ReferenceEquals(style, clockStyle) ? TextRole.Clock : TextRole.Heading;
            float size = role == TextRole.Body ? 13 : role == TextRole.Clock ? 24 : 14;
            // Text columns reach the panel's right edge; keep the same padding as on the left.
            var inner = new Rect(bounds.x, bounds.y, bounds.width - pad * scale, bounds.height);
            Skin.Text(inner, value ?? string.Empty, role, size * scale);
            return;
        }
        GUI.Label(bounds, content, style);
    }

    private void DrawIntelligenceBlock(HudLayout layout, GUIContent label, string? value)
        => DrawIntelligenceLabel(layout, label, value, captionStyle!, HudLayout.IntelligenceTop,
            HudLayout.IntelligenceBottom - HudLayout.IntelligenceTop);

    private static void Bind(GUIContent label, ref string? current, string? text)
    {
        if (ReferenceEquals(current, text))
            return;
        label.text = text ?? string.Empty;
        current = text;
    }

    internal void DrawIntelligence(HudLayout layout, IntelligenceDetailPresentation details, long now)
    {
        Color previous = GUI.color;
        try
        {
            GUI.color = Color.white;
            if (details.CachedBlock(now) is not null)
            {
                DrawTextPanel(layout, lastIntelligenceBlock);
                DrawIntelligenceBlock(layout, intelligenceBlock!, lastIntelligenceBlock);
                return;
            }
            // Update prepares a new block later; respect individual deadlines in the interim.
            float top = HudLayout.IntelligenceTop;
            if (panelStyle is not null)
            {
                int rows = 0;
                for (int i = 0; i < EnemyTypeCatalog.TypeCount; i++)
                    if (details.HasRow(i, now))
                        rows++;
                DrawPanel(layout, HudLayout.PanelLeft, HudLayout.DetailPanelTop, HudLayout.DetailPanelWidth,
                    HudLayout.DetailPanelTop + 72 + Math.Max(20, rows * HudLayout.IntelligenceRowHeight));
            }
            DrawIntelligenceLabel(layout, intelligenceHeading!, IntelligenceDetailPresentation.Heading, identityStyle!, top, 18);
            top += 20;
            for (int i = 0; i < EnemyTypeCatalog.TypeCount; i++)
            {
                if (!details.HasRow(i, now))
                    continue;
                GUIContent label = details.HasEstimate(i, now) ? estimatedLabels![i] : observedLabels![i];
                DrawIntelligenceLabel(layout, label, details.HasEstimate(i, now) ? lastEstimatedLabels[i] : lastObservedLabels[i],
                    captionStyle!, top, HudLayout.IntelligenceRowHeight);
                top += HudLayout.IntelligenceRowHeight;
            }
            if (top == HudLayout.IntelligenceTop + 20)
            {
                GUIContent missing = details.Placeholder == IntelligenceDetailPresentation.Empty
                    ? intelligenceEmpty! : intelligencePending!;
                DrawIntelligenceLabel(layout, missing, details.Placeholder == IntelligenceDetailPresentation.Empty
                    ? IntelligenceDetailPresentation.Empty : IntelligenceDetailPresentation.Pending, captionStyle!, top, 18);
                top += 20;
            }
            DrawIntelligenceLabel(layout, intelligenceFooter!, IntelligenceDetailPresentation.Footer, captionStyle!, top, 48);
        }
        finally
        {
            GUI.color = previous;
        }
    }

    private void DrawIntelligenceLabel(HudLayout layout, GUIContent label, string? value, GUIStyle style, float top, int height)
    {
        float scale = layout.Scale;
        var bounds = new Rect(layout.X + 12 * scale, layout.Y + top * scale, HudLayout.DetailWidth * scale, height * scale);
        Label(bounds, label, value, style, scale);
    }

    private void DrawSections(HudLayout layout, CombinedHudPresentation sections)
    {
        detailLabels ??= new GUIContent[]
        {
            new("Enemies seen"), new(), new(), new("Defense"), new()
        };
        lastDetails[0] ??= "Enemies seen";
        lastDetails[3] ??= "Defense";
        long now = Stopwatch.GetTimestamp();
        var (firstEnemy, secondEnemy) = sections.EnemyText(now);
        SetLabel(1, firstEnemy);
        SetLabel(2, secondEnemy);
        SetLabel(4, sections.DefenseText);

        if ((Shown & HudSections.Enemy) != 0)
        {
            DrawRow(0, 84, layout, identityStyle!, 18);
            DrawRow(1, 102, layout, captionStyle!, 32);
            if (secondEnemy.Length != 0)
                DrawRow(2, 134, layout, captionStyle!, 32);
        }
        if ((Shown & HudSections.Defense) != 0)
        {
            DrawRow(3, 166, layout, identityStyle!, 18);
            DrawRow(4, 184, layout, captionStyle!, 64);
        }
    }

    private bool DrawSpells(HudLayout layout, SpellHudPresentation spells, UpgradeOfferPresentation? offers)
    {
        if (spellLabels is null)
        {
            spellLabels = new GUIContent[lastSpells.Length];
            for (int i = 0; i < spellLabels.Length; i++)
                spellLabels[i] = new GUIContent();
        }
        long now = Stopwatch.GetTimestamp();
        if (offers is not null && offers.IsFresh(now, Stopwatch.Frequency * 3 / 4))
        {
            // The cards carry the values, so no panel is drawn; the frame still counts as an offer frame.
            if (offers.OnCards)
                return true;
            var (offerText, lines) = offers.Display(now);
            DrawSpellPanel(layout, layout.OfferOffset, HudLayout.OfferPanelBottom(lines));
            DrawSpellRow(0, 26, "Offers | Raw input / if chosen", layout, identityStyle!, column: layout.OfferOffset);
            DrawSpellRow(1, HudLayout.SpellRowsTop, offerText, layout, captionStyle!, HudLayout.OfferLineHeight * lines, layout.OfferOffset);
            return true;
        }
        if ((Shown & HudSections.Spells) == 0)
            return false;
        bool fresh = spells.IsFresh(now, Stopwatch.Frequency + Stopwatch.Frequency / 2);
        DrawSpellPanel(layout, HudLayout.SpellOffset, HudLayout.SpellPanelBottom(fresh ? spells.Count : 0,
            spells.Configuration.Length != 0, layout.ShowRate && spells.Rate is { Text: not null } shownRate ? shownRate.Lines : 0));
        DrawSpellRow(0, 26, spells.Header(now), layout, identityStyle!);
        if (!fresh)
        {
            DrawSpellRow(1, 45, "Spell roster unavailable", layout, captionStyle!);
            return false;
        }
        if (spells.Count == 0)
        {
            DrawSpellRow(1, 45, spells.Empty, layout, captionStyle!);
            return false;
        }
        if (spells.CachedRows(now) is string block)
            DrawSpellRow(1, HudLayout.SpellRowsTop, block, layout, captionStyle!, HudLayout.SpellRowHeight * spells.Count);
        else
            for (int i = 0; i < spells.Count; i++)
                DrawSpellRow(i + 1, HudLayout.SpellRowsTop + HudLayout.SpellRowHeight * i,
                    spells.Row(i, now, SpellHudPresentation.DetailMaxAge), layout, captionStyle!, HudLayout.SpellRowHeight);
        if (spells.Configuration.Length != 0)
            DrawSpellRow(SpellRosterProvider.Limit + 1, HudLayout.SpellRowsTop + 2 + HudLayout.SpellRowHeight * spells.Count,
                spells.Configuration, layout, captionStyle!);
        if (layout.ShowRate && spells.Rate is { Text: string rate } observed)
            DrawSpellRow(SpellRosterProvider.Limit + 2, HudLayout.SpellRowsTop + 22 + HudLayout.SpellRowHeight * spells.Count,
                rate, layout, captionStyle!, HudLayout.OfferLineHeight * observed.Lines + 4);
        return false;
    }

    private void DrawSpellPanel(HudLayout layout, float column, float bottom) =>
        DrawPanel(layout, column - 8, HudLayout.SpellPanelTop, HudLayout.SpellPanelWidth, bottom);

    private void DrawSpellRow(int index, float offset, string value, HudLayout layout, GUIStyle style, int height = 18,
        float column = HudLayout.SpellOffset)
    {
        if (!ReferenceEquals(lastSpells[index], value))
        {
            spellLabels![index].text = value;
            lastSpells[index] = value;
        }
        float scale = layout.Scale;
        var bounds = new Rect(layout.X + column * scale, layout.Y + offset * scale,
            HudLayout.SpellWidth * scale, height * scale);
        Label(bounds, spellLabels![index], value, style, scale, 8);
    }

    private void SetLabel(int index, string text)
    {
        if (ReferenceEquals(lastDetails[index], text))
            return;
        detailLabels![index].text = text;
        lastDetails[index] = text;
    }

    private void DrawRow(int index, float offset, HudLayout layout, GUIStyle style, int height)
    {
        float scale = layout.Scale;
        var bounds = new Rect(layout.X + 12 * scale, layout.Y + offset * scale,
            HudLayout.DetailWidth * scale, height * scale);
        Label(bounds, detailLabels![index], lastDetails[index], style, scale);
    }
}
