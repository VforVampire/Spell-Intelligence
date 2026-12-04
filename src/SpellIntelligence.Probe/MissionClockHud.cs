extern alias UnityCore;
extern alias UnityImgui;

using System.Diagnostics;
using UnityCore::UnityEngine;
using UnityImgui::UnityEngine;

namespace SpellIntelligence;

internal sealed class MissionClockHud
{
    private static readonly Color Identity = new(0.65f, 0.83f, 0.84f, 1f);
    private static readonly Color Foreground = new(0.95f, 0.97f, 1f, 1f);
    private GUIStyle? identityStyle, captionStyle, clockStyle;
    private GUIContent? identityLabel, captionLabel, clockLabel;
    private GUIContent[]? detailLabels;
    private readonly string?[] lastDetails = new string?[10];
    private string? lastText;
    private float fontScale;

    public void Draw(string text, CombinedHudPresentation sections, StartupProfiler? profiler = null)
    {
        profiler?.Mark(PaintStep.DrawEntry);
        Rect safe = Screen.safeArea;
        profiler?.Mark(PaintStep.SafeArea);
        if (!HudLayout.TryCreate(safe.x, Screen.height - safe.yMax, safe.width, safe.height, text.Length, out HudLayout layout))
            return;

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
        }
        finally
        {
            GUI.color = previous;
            profiler?.Mark(PaintStep.ColorRestore);
        }
    }

    private void DrawSections(HudLayout layout, CombinedHudPresentation sections)
    {
        detailLabels ??= new GUIContent[]
        {
            new("Enemy types (observed)"), new(), new(), new(), new(),
            new("Defense"), new(), new(), new(), new()
        };
        long now = Stopwatch.GetTimestamp();
        var crabling = sections.Crabling(now);
        var fleshCrab = sections.FleshCrab(now);
        SetLabel(1, crabling.Health);
        SetLabel(2, crabling.Contact);
        SetLabel(3, fleshCrab.Health);
        SetLabel(4, fleshCrab.Contact);
        SetLabel(6, sections.PlayerHealth);
        SetLabel(7, sections.PlayerStats);
        SetLabel(8, sections.ArmorReduction);
        SetLabel(9, sections.CurrentEhp);

        DrawRow(0, 84, layout, identityStyle!);
        DrawRow(1, 104, layout, captionStyle!);
        if (crabling.Contact.Length != 0)
            DrawRow(2, 122, layout, captionStyle!);
        DrawRow(3, 140, layout, captionStyle!);
        if (fleshCrab.Contact.Length != 0)
            DrawRow(4, 158, layout, captionStyle!);
        DrawRow(5, 182, layout, identityStyle!);
        DrawRow(6, 202, layout, captionStyle!);
        DrawRow(7, 220, layout, captionStyle!);
        DrawRow(8, 238, layout, captionStyle!);
        DrawRow(9, 256, layout, captionStyle!);
    }

    private void SetLabel(int index, string text)
    {
        if (ReferenceEquals(lastDetails[index], text))
            return;
        detailLabels![index].text = text;
        lastDetails[index] = text;
    }

    private void DrawRow(int index, float offset, HudLayout layout, GUIStyle style)
    {
        float scale = layout.Scale;
        var bounds = new Rect(layout.X + 12 * scale, layout.Y + offset * scale,
            HudLayout.DetailWidth * scale, 18 * scale);
        GUI.Label(bounds, detailLabels![index], style);
    }
}
