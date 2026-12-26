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
        internal bool Active, Docked;
    }

    private readonly Action<string> log;
    private readonly List<Slot> texts = new(), panels = new(), docks = new();
    private TMP_FontAsset? titleFont, bodyFont;
    private Material? titleMaterial, bodyMaterial;
    private Color titleColor, bodyColor, frameColor;
    private Sprite? frame, dock;
    private Color dockColor;
    private Image.Type frameType;
    private float framePixels = 1, lineSpacing, halo, headingFit = 1, bodyFit = 1;
    private GameObject? canvas;
    private Transform? panelRoot, textRoot;
    private int textCount, panelCount, dockCount;
    private long nextAttempt;
    private bool shown, failed;
    private readonly HashSet<string> reported = new();

    internal GameSkin(Action<string> log) => this.log = log;

    internal bool Ready { get; private set; }

    internal void Begin()
    {
        textCount = panelCount = dockCount = 0;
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
            Trim(docks, dockCount);
            Show(textCount + panelCount + dockCount != 0);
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

    // A panel against the left screen edge: the game's stats frame, open side outwards.
    internal void Dock(Rect bounds, float alpha, float scale)
    {
        if (!Ready)
            return;
        if (dock is null)
        {
            Panel(bounds, alpha, scale);
            return;
        }
        try
        {
            Slot slot = Next(docks, ref dockCount, panelRoot!, false, dock);
            (float top, float width, float height) = HudLayout.Dock(bounds.x, bounds.y, bounds.width, bounds.height, scale);
            var outer = new Rect(0, top, width, height);
            if (!Same(slot.Bounds, outer))
            {
                slot.Image!.pixelsPerUnitMultiplier = HudLayout.DockMultiplier(scale);
                Position(slot, outer);
            }
            if (slot.Alpha != alpha)
            {
                slot.Image!.color = new Color(dockColor.r, dockColor.g, dockColor.b, alpha);
                slot.Alpha = alpha;
            }
        }
        catch (Exception error)
        {
            Fail(error);
        }
    }

    internal void Panel(Rect bounds, float alpha, float scale)
    {
        if (!Ready)
            return;
        try
        {
            Slot slot = Next(panels, ref panelCount, panelRoot!, false);
            // The glow lies outside the requested bounds, so the visible frame lands on them.
            (float side, float multiplier) = HudLayout.Frame(halo, framePixels, scale);
            var outer = new Rect(bounds.x - side, bounds.y - side - (halo > 0 ? 2 * scale : 0),
                bounds.width + 2 * side, bounds.height + 2 * side + (halo > 0 ? 4 * scale : 0));
            if (!Same(slot.Bounds, outer))
            {
                // Bounds change with the HUD scale, and the glow width follows it.
                slot.Image!.pixelsPerUnitMultiplier = multiplier;
                Position(slot, outer);
            }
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
            size *= role == TextRole.Body ? bodyFit : role == TextRole.Heading ? headingFit : 1;
            if (slot.Role != role || slot.Size != size)
            {
                bool body = role == TextRole.Body;
                label.font = body ? bodyFont : titleFont;
                label.fontSharedMaterial = body ? bodyMaterial : titleMaterial;
                label.color = body ? bodyColor : titleColor;
                // Auto sizing only guards against a line longer than the measured samples.
                label.fontSizeMax = size;
                label.fontSizeMin = size * 0.6f;
                label.lineSpacing = body ? lineSpacing : 0;
                slot.Role = role;
                slot.Size = size;
            }
            // Spare height, so auto sizing reacts to width only.
            var tall = new Rect(bounds.x, bounds.y, bounds.width, bounds.height * 2);
            if (!Same(slot.Bounds, tall))
                Position(slot, tall);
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
            if (panel is null || !panel)
                return;
            // The offer prefab first, then the live cards, which card text already reads in game.
            GameObject? prefab = panel.characterImprovementCard;
            Transform? parent = panel.cardParent;
            StoreCard? card = null;
            TMP_Text? body = null;
            if (prefab is not null && prefab)
                (card, body) = FindCard(prefab);
            if (card is null && parent is not null && parent)
                (card, body) = FindCard(parent.gameObject);
            if (card is null || body is null)
            {
                Missing(prefab is null || !prefab ? "card prefab" : "card with a description");
                return;
            }
            TMP_Text title = Text(card.TryCast<CharacterImprovementCard>()?.localizedTitle?.gameObject) ?? body;
            GameObject? tooltip = card.tooltipShower?.tooltipPrefab;
            if (tooltip is null || !tooltip || !FindFrame(tooltip))
            {
                Missing("tooltip frame");
                if (!FindFrame(card.gameObject))
                {
                    // A plain tinted quad on the same canvas; an IMGUI panel would cover the game text.
                    Missing("card frame");
                    frameColor = new Color(0.04f, 0.06f, 0.09f, 1);
                    frameType = Image.Type.Simple;
                }
            }
            titleFont = title.font;
            titleMaterial = title.fontSharedMaterial;
            titleColor = title.color;
            bodyFont = body.font;
            bodyMaterial = body.fontSharedMaterial;
            bodyColor = body.color;
            // shortcut: glow width measured on the 0.37.1 screenshot, re-measure if the game changes this sprite.
            halo = frame is not null && frame.name == "ui_store_tooltip" ? 20 : 0;
            Build();
            FindDock(panel.transform);
            Ready = true;
            log($"Spell Intelligence game style: title {titleFont.name}, body {bodyFont.name}, frame {(frame is null ? "plain" : frame.name)} ({frameType}), " +
                $"pixel multiplier {framePixels}, border {Border()}, heading {14 * headingFit:0.#}, body {13 * bodyFit:0.#}, line spacing {lineSpacing:0.#}, left frame {(dock is null ? "same" : "ui_panel_stats")}.");
        }
        catch (Exception error)
        {
            Fail(error);
        }
    }

    // One size per role that fits the longest usual line, measured on a throwaway label:
    // the FontEngine module that declares the face metrics is not generated.
    private void Measure()
    {
        headingFit = bodyFit = 1;
        lineSpacing = -15; // shortcut: conservative pitch used only when measuring fails.
        GameObject? probe = null;
        try
        {
            probe = new GameObject("Probe");
            probe.transform.SetParent(canvas!.transform, false);
            TextMeshProUGUI label = probe.AddComponent(Il2CppType.Of<TextMeshProUGUI>()).Cast<TextMeshProUGUI>();
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.font = titleFont;
            label.fontSize = 14;
            label.text = "Spells | Base Dmg / Rate / Size | Share n/a";
            headingFit = HudLayout.Fit(label.preferredWidth);
            label.font = bodyFont;
            label.fontSize = 13;
            label.text = "  888.8k / 8.88 / 8.88 | Recorded dmg 888.8k (~88.8%)";
            bodyFit = HudLayout.Fit(label.preferredWidth);
            label.text = "A";
            float one = label.preferredHeight;
            label.text = "A\nA";
            lineSpacing = HudLayout.LineSpacing(label.preferredHeight - one, 13 * bodyFit);
        }
        catch (Exception error)
        {
            log($"Spell Intelligence game style: text metrics unavailable ({error.GetType().Name}).");
        }
        finally
        {
            if (probe is not null)
                UnityCore::UnityEngine.Object.Destroy(probe);
        }
    }

    private string Border()
    {
        try
        {
            return frame is null ? "none" : frame.border.ToString();
        }
        catch (Exception)
        {
            return "unavailable";
        }
    }

    private static (StoreCard?, TMP_Text?) FindCard(GameObject root)
    {
        // The Type overload: a generic instantiation may not exist in the IL2CPP build.
        foreach (Component component in root.GetComponentsInChildren(Il2CppType.Of<StoreCard>(), true))
        {
            StoreCard? card = component.TryCast<StoreCard>();
            if (card is not null && UnityCardText.Description(card) is TMP_Text description && description)
                return (card, description);
        }
        return (null, null);
    }

    private static TMP_Text? Text(GameObject? holder) =>
        holder is not null && holder ? holder.GetComponent(Il2CppType.Of<TMP_Text>())?.TryCast<TMP_Text>() : null;

    // Only a sliced sprite stretches without distortion; an icon or shadow must not become the frame.
    private bool FindFrame(GameObject root)
    {
        foreach (Component component in root.GetComponentsInChildren(Il2CppType.Of<Image>(), true))
        {
            Image? image = component.TryCast<Image>();
            if (image is null || image.type != Image.Type.Sliced || image.sprite is not Sprite sprite)
                continue;
            frame = sprite;
            frameType = image.type;
            frameColor = image.color;
            framePixels = image.pixelsPerUnitMultiplier;
            return true;
        }
        return false;
    }

    // The stats screen mirrors an unsliced half frame; the same texture is sliced here so it can shrink.
    // Failing only keeps the tooltip frame.
    private void FindDock(Transform store)
    {
        try
        {
            // The store and the stats screen share a root; GameObject.Find is stripped from this build.
            Transform? background = store.root.Find("GameplayStatsCanvas/Background");
            Image? image = background is not null && background
                ? background.GetComponent(Il2CppType.Of<Image>())?.TryCast<Image>() : null;
            if (image is null || image.sprite is not Sprite source || source.name != "ui_panel_stats")
            {
                Missing("stats frame");
                return;
            }
            // Border is left, bottom, right, top in texture pixels, measured on build 27205166.
            dock = Sprite.Create(source.texture, source.textureRect, new Vector2(0.5f, 0.5f), source.pixelsPerUnit,
                0, SpriteMeshType.FullRect, new Vector4(420, 260, 0, 260));
            dock.hideFlags = HideFlags.HideAndDontSave;
            dockColor = image.color;
        }
        catch (Exception error)
        {
            dock = null;
            log($"Spell Intelligence game style: stats frame unavailable ({error.GetType().Name}: {error.Message}).");
        }
    }

    private void Missing(string part)
    {
        if (!reported.Add(part))
            return;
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
        Measure();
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

    private Slot Next(List<Slot> pool, ref int count, Transform parent, bool text, Sprite? docked = null)
    {
        if (count == pool.Count)
        {
            var slot = new Slot { Holder = new GameObject(text ? "Text" : "Panel"), Active = true, Size = -1, Alpha = -1 };
            if (text)
            {
                slot.Label = slot.Holder.AddComponent(Il2CppType.Of<TextMeshProUGUI>()).Cast<TextMeshProUGUI>();
                slot.Label.raycastTarget = false;
                slot.Label.richText = true;
                slot.Label.alignment = TextAlignmentOptions.TopLeft;
                slot.Label.textWrappingMode = TextWrappingModes.NoWrap;
                slot.Label.enableAutoSizing = true;
            }
            else
            {
                slot.Image = slot.Holder.AddComponent(Il2CppType.Of<Image>()).Cast<Image>();
                slot.Image.raycastTarget = false;
                slot.Docked = docked is not null;
                slot.Image.sprite = docked ?? frame;
                slot.Image.type = docked is null ? frameType : Image.Type.Sliced;
            }
            slot.Rect = slot.Holder.transform.Cast<RectTransform>();
            slot.Rect.SetParent(parent, false);
            slot.Rect.anchorMin = slot.Rect.anchorMax = slot.Rect.pivot = new Vector2(0, 1);
            if (slot.Docked)
                slot.Rect.localScale = new Vector3(-1, 1, 1);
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
        slot.Rect.anchoredPosition = new Vector2(slot.Docked ? bounds.x + bounds.width : bounds.x, -bounds.y);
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
