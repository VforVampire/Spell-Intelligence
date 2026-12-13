extern alias UnityCore;
extern alias UnityImgui;

using System.Diagnostics;
using UnityCore::UnityEngine;
using UnityImgui::UnityEngine;

namespace SpellIntelligence;

internal sealed class MissionClockHud
{
    private static readonly Color Identity = new(0.78f, 0.93f, 0.95f, 1f);
    private static readonly Color Foreground = new(0.95f, 0.97f, 1f, 1f);
    private GUIStyle? identityStyle, captionStyle, clockStyle;
    private GUIContent? identityLabel, captionLabel, clockLabel;
    private GUIContent[]? detailLabels;
    private GUIContent[]? spellLabels;
    private readonly string?[] lastDetails = new string?[5];
    private readonly string?[] lastSpells = new string?[SpellRosterProvider.Limit + 2];
    private string? lastText;
    private float fontScale;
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
        if (!HudLayout.TryCreate(safe.x, Screen.height - safe.yMax, safe.width, safe.height, text.Length, out layout))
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
            GUI.color = Color.white;
            profiler?.Mark(PaintStep.ColorSet);
            GUI.Label(heading, identityLabel!, identityStyle);
            profiler?.Mark(PaintStep.IdentityLabel);
            GUI.Label(caption, captionLabel!, captionStyle!);
            profiler?.Mark(PaintStep.CaptionLabel);
            GUI.Label(clock, clockLabel!, clockStyle!);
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
            spellUnavailable = new("Spell intelligence\nOwned spell sample unavailable.");
            elementUnavailable = new("Element intelligence\nOwned spell sample unavailable.");
        }
        Bind(spellBlock, ref lastSpellBlock, details.Primary);
        Bind(spellFallback!, ref lastSpellFallback, details.Fallback);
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
            GUI.color = Color.white;
            DrawIntelligenceBlock(layout, label);
        }
        finally
        {
            GUI.color = previous;
        }
    }

    private void DrawIntelligenceBlock(HudLayout layout, GUIContent label)
        => DrawIntelligenceLabel(layout, label, captionStyle!, HudLayout.IntelligenceTop,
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
                DrawIntelligenceBlock(layout, intelligenceBlock!);
                return;
            }
            // Update prepares a new block later; respect individual deadlines in the interim.
            float top = HudLayout.IntelligenceTop;
            DrawIntelligenceLabel(layout, intelligenceHeading!, identityStyle!, top, 18);
            top += 20;
            for (int i = 0; i < EnemyTypeCatalog.TypeCount; i++)
            {
                if (!details.HasRow(i, now))
                    continue;
                GUIContent label = details.HasEstimate(i, now) ? estimatedLabels![i] : observedLabels![i];
                DrawIntelligenceLabel(layout, label, captionStyle!, top, HudLayout.IntelligenceRowHeight);
                top += HudLayout.IntelligenceRowHeight;
            }
            if (top == HudLayout.IntelligenceTop + 20)
            {
                GUIContent missing = details.Placeholder == IntelligenceDetailPresentation.Empty
                    ? intelligenceEmpty! : intelligencePending!;
                DrawIntelligenceLabel(layout, missing, captionStyle!, top, 18);
                top += 20;
            }
            DrawIntelligenceLabel(layout, intelligenceFooter!, captionStyle!, top, 48);
        }
        finally
        {
            GUI.color = previous;
        }
    }

    private static void DrawIntelligenceLabel(HudLayout layout, GUIContent label, GUIStyle style, float top, int height)
    {
        float scale = layout.Scale;
        var bounds = new Rect(layout.X + 12 * scale, layout.Y + top * scale, HudLayout.DetailWidth * scale, height * scale);
        GUI.Label(bounds, label, style);
    }

    private void DrawSections(HudLayout layout, CombinedHudPresentation sections)
    {
        detailLabels ??= new GUIContent[]
        {
            new("Enemy types (observed)"), new(), new(), new("Defense"), new()
        };
        long now = Stopwatch.GetTimestamp();
        var (firstEnemy, secondEnemy) = sections.EnemyText(now);
        SetLabel(1, firstEnemy);
        SetLabel(2, secondEnemy);
        SetLabel(4, sections.DefenseText);

        DrawRow(0, 84, layout, identityStyle!, 18);
        DrawRow(1, 102, layout, captionStyle!, 32);
        if (secondEnemy.Length != 0)
            DrawRow(2, 134, layout, captionStyle!, 32);
        DrawRow(3, 166, layout, identityStyle!, 18);
        DrawRow(4, 184, layout, captionStyle!, 64);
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
            DrawSpellRow(0, 26, "Offers | Raw input / if chosen", layout, identityStyle!, column: layout.OfferOffset);
            var (offerText, lines) = offers.Display(now);
            DrawSpellRow(1, HudLayout.SpellRowsTop, offerText, layout, captionStyle!, HudLayout.OfferLineHeight * lines, layout.OfferOffset);
            return true;
        }
        DrawSpellRow(0, 26, spells.Header(now), layout, identityStyle!);
        if (!spells.IsFresh(now, Stopwatch.Frequency + Stopwatch.Frequency / 2))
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
        return false;
    }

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
        GUI.Label(bounds, spellLabels![index], style);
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
        GUI.Label(bounds, detailLabels![index], style);
    }
}
