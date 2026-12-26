extern alias UnityCore;

using System.Diagnostics;
using Il2CppInterop.Runtime;
using TMPro;
using UnityCore::UnityEngine;
using Canvas = UnityEngine.Canvas;
using RenderMode = UnityEngine.RenderMode;
using UnityEngine.UI;

namespace SpellIntelligence;

internal enum TextRole { Heading, Body, Clock }

// Draws the HUD on a plugin-owned canvas with the game's card fonts and tooltip frame, borrowed
// by reference from the loaded store prefabs. Any failure hands drawing back to IMGUI.
internal sealed class GameSkin
{
    private sealed class Slot
    {
        internal GameObject Holder = null!;
        internal RectTransform Rect = null!;
        internal TextMeshProUGUI? Label;
        internal Image? Image;
        internal Rect Bounds;
        internal string? Value;
        internal TextRole Role;
        internal float Size, Alpha;
        internal bool Active;
    }

    private readonly Action<string> log;
    private readonly List<Slot> texts = new(), panels = new();
    private TMP_FontAsset? titleFont, bodyFont;
    private Material? titleMaterial, bodyMaterial;
    private Color titleColor, bodyColor, frameColor;
    private Sprite? frame;
    private Image.Type frameType;
    private float framePixels = 1;
    private GameObject? canvas;
    private Transform? panelRoot, textRoot;
    private int textCount, panelCount;
    private long nextAttempt;
    private bool shown, failed, missingReported;

    internal GameSkin(Action<string> log) => this.log = log;

    internal bool Ready { get; private set; }

    internal void Begin()
    {
        textCount = panelCount = 0;
        if (!Ready && !failed)
            Resolve();
    }

    internal void End()
    {
        if (!Ready)
            return;
        try
        {
            Trim(texts, textCount);
            Trim(panels, panelCount);
            Show(textCount + panelCount != 0);
        }
        catch (Exception error)
        {
            Fail(error);
        }
    }

    internal void Hide()
    {
        if (!shown)
            return;
        try
        {
            Show(false);
        }
        catch (Exception error)
        {
            Fail(error);
        }
    }

    internal void Panel(Rect bounds, float alpha)
    {
        if (!Ready)
            return;
        try
        {
            Slot slot = Next(panels, ref panelCount, panelRoot!, false);
            if (!Same(slot.Bounds, bounds))
                Position(slot, bounds);
            if (slot.Alpha != alpha)
            {
                slot.Image!.color = new Color(frameColor.r, frameColor.g, frameColor.b, alpha);
                slot.Alpha = alpha;
            }
        }
        catch (Exception error)
        {
            Fail(error);
        }
    }

    internal void Text(Rect bounds, string value, TextRole role, float size)
    {
        if (!Ready)
            return;
        try
        {
            Slot slot = Next(texts, ref textCount, textRoot!, true);
            TextMeshProUGUI label = slot.Label!;
            if (slot.Role != role || slot.Size != size)
            {
                bool body = role == TextRole.Body;
                label.font = body ? bodyFont : titleFont;
                label.fontSharedMaterial = body ? bodyMaterial : titleMaterial;
                label.color = body ? bodyColor : titleColor;
                // Auto sizing keeps a wider game font inside the row the layout reserved.
                label.fontSizeMax = size;
                label.fontSizeMin = size * 0.6f;
                slot.Role = role;
                slot.Size = size;
            }
            if (!Same(slot.Bounds, bounds))
                Position(slot, bounds);
            if (!ReferenceEquals(slot.Value, value))
            {
                // The game's font atlas may lack these two glyphs.
                label.text = value.Replace("\u2192", "->").Replace('\u2013', '-');
                slot.Value = value;
            }
        }
        catch (Exception error)
        {
            Fail(error);
        }
    }

    private void Resolve()
    {
        long now = Stopwatch.GetTimestamp();
        if (now < nextAttempt)
            return;
        nextAttempt = now + Stopwatch.Frequency;
        try
        {
            StoreManager? manager = NetworkSingleton<StoreManager>.Instance;
            StorePanel? panel = manager is not null && manager ? manager.storePanel : null;
            GameObject? prefab = panel is not null && panel ? panel.characterImprovementCard : null;
            CharacterImprovementCard? card = prefab is not null && prefab
                ? prefab.GetComponent(Il2CppType.Of<CharacterImprovementCard>())?.TryCast<CharacterImprovementCard>() : null;
            if (panel is null || !panel)
                return;
            if (card is null)
            {
                Missing("card component");
                return;
            }
            TMP_Text? title = card.localizedTitle?.GetComponent(Il2CppType.Of<TMP_Text>())?.TryCast<TMP_Text>();
            TMP_Text? body = card.localizedDescription?.GetComponent(Il2CppType.Of<TMP_Text>())?.TryCast<TMP_Text>();
            GameObject? tooltip = card.tooltipShower?.tooltipPrefab;
            if (title is null || body is null || tooltip is null)
            {
                Missing(title is null ? "title text" : body is null ? "description text" : "tooltip prefab");
                return;
            }
            foreach (Component component in tooltip.GetComponentsInChildren(Il2CppType.Of<Image>(), true))
            {
                Image? image = component.TryCast<Image>();
                if (image is null || image.sprite is not Sprite sprite || (frame is not null && image.type != Image.Type.Sliced))
                    continue;
                frame = sprite;
                frameType = image.type;
                frameColor = image.color;
                framePixels = image.pixelsPerUnitMultiplier;
                // A sliced sprite stretches without distortion, so it wins over an earlier icon or shadow.
                if (frameType == Image.Type.Sliced)
                    break;
            }
            if (frame is null)
            {
                Missing("frame sprite");
                return;
            }
            titleFont = title.font;
            titleMaterial = title.fontSharedMaterial;
            titleColor = title.color;
            bodyFont = body.font;
            bodyMaterial = body.fontSharedMaterial;
            bodyColor = body.color;
            Build();
            Ready = true;
            log($"Spell Intelligence game style: title {titleFont.name}, body {bodyFont.name}, frame {frame.name} ({frameType}).");
        }
        catch (Exception error)
        {
            Fail(error);
        }
    }

    private void Missing(string part)
    {
        if (missingReported)
            return;
        missingReported = true;
        log($"Spell Intelligence game style waiting: {part} not found.");
    }

    private void Build()
    {
        canvas = new GameObject("SpellIntelligenceHud");
        canvas.hideFlags = HideFlags.HideAndDontSave;
        Canvas root = canvas.AddComponent(Il2CppType.Of<Canvas>()).Cast<Canvas>();
        root.renderMode = RenderMode.ScreenSpaceOverlay;
        root.sortingOrder = 500;
        UnityCore::UnityEngine.Object.DontDestroyOnLoad(canvas);
        panelRoot = Child("Panels");
        textRoot = Child("Texts");
        canvas.SetActive(false);
    }

    // A full-screen container, so slot positions are plain screen pixels from the top left.
    private Transform Child(string name)
    {
        var holder = new GameObject(name);
        RectTransform rect = holder.AddComponent(Il2CppType.Of<RectTransform>()).Cast<RectTransform>();
        rect.SetParent(canvas!.transform, false);
        rect.anchorMin = new Vector2(0, 0);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(0, 0);
        rect.sizeDelta = new Vector2(0, 0);
        return rect;
    }

    private Slot Next(List<Slot> pool, ref int count, Transform parent, bool text)
    {
        if (count == pool.Count)
        {
            var slot = new Slot { Holder = new GameObject(text ? "Text" : "Panel"), Active = true, Size = -1, Alpha = -1 };
            if (text)
            {
                slot.Label = slot.Holder.AddComponent(Il2CppType.Of<TextMeshProUGUI>()).Cast<TextMeshProUGUI>();
                slot.Label.raycastTarget = false;
                slot.Label.richText = false;
                slot.Label.alignment = TextAlignmentOptions.TopLeft;
                slot.Label.textWrappingMode = TextWrappingModes.NoWrap;
                slot.Label.enableAutoSizing = true;
            }
            else
            {
                slot.Image = slot.Holder.AddComponent(Il2CppType.Of<Image>()).Cast<Image>();
                slot.Image.raycastTarget = false;
                slot.Image.sprite = frame;
                slot.Image.type = frameType;
                slot.Image.pixelsPerUnitMultiplier = framePixels;
            }
            slot.Rect = slot.Holder.transform.Cast<RectTransform>();
            slot.Rect.SetParent(parent, false);
            slot.Rect.anchorMin = slot.Rect.anchorMax = slot.Rect.pivot = new Vector2(0, 1);
            pool.Add(slot);
        }
        Slot next = pool[count++];
        if (!next.Active)
        {
            next.Holder.SetActive(true);
            next.Active = true;
        }
        return next;
    }

    private static void Position(Slot slot, Rect bounds)
    {
        slot.Rect.anchoredPosition = new Vector2(bounds.x, -bounds.y);
        slot.Rect.sizeDelta = new Vector2(bounds.width, bounds.height);
        slot.Bounds = bounds;
    }

    private static bool Same(Rect a, Rect b) => a.x == b.x && a.y == b.y && a.width == b.width && a.height == b.height;

    private static void Trim(List<Slot> pool, int used)
    {
        for (int i = used; i < pool.Count; i++)
            if (pool[i].Active)
            {
                pool[i].Holder.SetActive(false);
                pool[i].Active = false;
            }
    }

    private void Show(bool value)
    {
        if (shown == value)
            return;
        canvas!.SetActive(value);
        shown = value;
    }

    private void Fail(Exception error)
    {
        failed = true;
        Ready = false;
        log($"Spell Intelligence game style disabled ({error.GetType().Name}: {error.Message}).");
        try
        {
            if (canvas is not null && canvas)
                canvas.SetActive(false);
            shown = false;
        }
        catch (Exception)
        {
        }
    }
}
