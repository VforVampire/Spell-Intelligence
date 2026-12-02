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

    public void Draw(string text)
    {
        Rect safe = Screen.safeArea;
        if (safe.width < 180 || safe.height < 100)
            return;

        float scale = Math.Clamp(Math.Min(safe.width / 1920f, safe.height / 1080f), 0.7f, 1.5f);
        if (identityStyle is null)
        {
            identityLabel = new GUIContent("Spell Intelligence");
            captionLabel = new GUIContent("Mission Time");
            clockLabel = new GUIContent();
            identityStyle = new GUIStyle();
            captionStyle = new GUIStyle();
            clockStyle = new GUIStyle();
            identityStyle.normal.textColor = Identity;
            captionStyle.normal.textColor = Foreground;
            clockStyle.normal.textColor = Foreground;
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

        float width = Math.Min(safe.width - 24 * scale, Math.Max(218f, 140f + text.Length * 15f) * scale);
        float x = safe.x + 12 * scale;
        float y = Screen.height - safe.yMax + 58 * scale;
        var heading = new Rect(x + 12 * scale, y + 7 * scale, width - 24 * scale, 20 * scale);
        var caption = new Rect(x + 12 * scale, y + 28 * scale, width - 24 * scale, 18 * scale);
        var clock = new Rect(x + 12 * scale, y + 46 * scale, width - 24 * scale, 34 * scale);

        Color previous = GUI.color;
        try
        {
            GUI.color = Color.white;
            GUI.Label(heading, identityLabel!, identityStyle);
            GUI.Label(caption, captionLabel!, captionStyle!);
            GUI.Label(clock, clockLabel!, clockStyle!);
        }
        finally
        {
            GUI.color = previous;
        }
    }
}
