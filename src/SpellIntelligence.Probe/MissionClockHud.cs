extern alias UnityCore;
extern alias UnityImgui;

using UnityCore::UnityEngine;
using UnityImgui::UnityEngine;

namespace SpellIntelligence;

internal sealed class MissionClockHud
{
    private static readonly Color Identity = new(0.65f, 0.83f, 0.84f, 1f);
    private static readonly Color Foreground = new(0.95f, 0.97f, 1f, 1f);
    private GUIStyle? identityStyle, captionStyle, clockStyle;
    private GUIContent? identityLabel, captionLabel, clockLabel;
    private string? lastText;
    private float fontScale;

    public void Draw(string text, StartupProfiler? profiler = null)
    {
        profiler?.Mark(PaintStep.DrawEntry);
        Rect safe = Screen.safeArea;
        profiler?.Mark(PaintStep.SafeArea);
        if (safe.width < 180 || safe.height < 100)
            return;

        float scale = Math.Clamp(Math.Min(safe.width / 1920f, safe.height / 1080f), 0.7f, 1.5f);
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

        float width = Math.Min(safe.width - 24 * scale, Math.Max(218f, 140f + text.Length * 15f) * scale);
        float x = safe.x + 12 * scale;
        float y = Screen.height - safe.yMax + 58 * scale;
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
        }
        finally
        {
            GUI.color = previous;
            profiler?.Mark(PaintStep.ColorRestore);
        }
    }
}
