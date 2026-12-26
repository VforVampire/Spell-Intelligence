using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using System.Diagnostics;

namespace SpellIntelligence;

internal sealed class UnityUpgradeObservation
{
    internal const string Marker = "si-t026-upgrade-observation";
    internal UpgradeOfferPresentation Presentation { get; } = new();
    internal UnityCardText? Cards { get; set; }
    internal bool Faulted { get; private set; }
    internal OfferObservationState State { get; private set; }
    internal long ReadEnd { get; private set; }
    internal long ReadEndBytes { get; private set; }

    internal void Observe(SpellRosterSnapshot roster, RunManager? run, ReadOnlySpan<OwnedSpell> owned, bool measure)
    {
        State = OfferObservationState.Unavailable;
        if (Faulted || run is null || roster.Status != SpellReadStatus.Available ||
            roster.SceneRun is not RunIdentity active || roster.Owner is not SpellOwnerKey owner)
        {
            Presentation.Clear();
            Cards?.Clear();
            return;
        }

        try
        {
            StoreManager? manager = NetworkSingleton<StoreManager>.Instance;
            if (manager is null || !manager || !Exact<StoreManager>(manager) ||
                !manager.IsSpawned || !manager.IsOwner || manager.OwnerClientId != owner.Owner ||
                !UnityDefenseAcquisition.InScene(manager, active.Scene))
            {
                Presentation.Clear();
                return;
            }
            if (!IsOpen(manager))
            {
                State = OfferObservationState.NotOpen;
                Presentation.Clear();
                return;
            }

            StorePanel? panel = manager.storePanel;
            IGameplayPlayerManager? players = run.gameplayPlayerManager;
            if (panel is null || !panel || !Exact<StorePanel>(panel) ||
                !UnityDefenseAcquisition.InScene(panel, active.Scene) || players is null ||
                manager.gameplayPlayerManager?.Pointer != players.Pointer || panel.playerManager?.Pointer != players.Pointer ||
                players.TryCast<GameplayPlayerManager>()?.Identities?.Count != 1)
            {
                Presentation.Clear();
                return;
            }
            if (!OpenPanel(panel))
            {
                State = OfferObservationState.NotOpen;
                Presentation.Clear();
                return;
            }

            var items = panel.shopItems;
            if (items is null)
            {
                Presentation.Clear();
                return;
            }

            int count = items.Count;
            if (count is < 1 or > UpgradeOfferPresentation.Limit)
            {
                Presentation.Clear();
                return;
            }
            Span<UpgradeOffer> output = stackalloc UpgradeOffer[count];
            Span<IntPtr> pointers = stackalloc IntPtr[count];
            for (int i = 0; i < count; i++)
            {
                StoreItem? item = items[i];
                IntPtr pointer = item?.Pointer ?? IntPtr.Zero;
                pointers[i] = pointer;
                output[i] = pointer == IntPtr.Zero ? default : ReadExact(pointer, owned);
                GC.KeepAlive(item);
            }

            if (!IsOpen(manager) || !OpenPanel(panel) || manager.storePanel?.Pointer != panel.Pointer ||
                panel.shopItems?.Pointer != items.Pointer || items.Count != count)
            {
                Presentation.Clear();
                return;
            }
            for (int i = 0; i < count; i++)
            {
                if ((items[i]?.Pointer ?? IntPtr.Zero) != pointers[i])
                {
                    Presentation.Clear();
                    return;
                }
            }
            if (measure)
            {
                ReadEnd = Stopwatch.GetTimestamp();
                ReadEndBytes = GC.GetAllocatedBytesForCurrentThread();
            }
            Presentation.Apply(roster.Tick, output, owned);
            State = OfferObservationState.Offers;
            if (Cards is not null)
            {
                // A failed stats lookup only removes the card numbers; the offers stay observed.
                PlayerStats? stats = null;
                try
                {
                    stats = players.TryCast<GameplayPlayerManager>()?.Identities?[0]?.stats;
                    if (stats is not null && (!UnityDefenseAcquisition.Owned(stats) || stats.OwnerClientId != owner.Owner))
                        stats = null;
                }
                catch (Exception)
                {
                    stats = null;
                }
                Presentation.OnCards = Cards.Apply(panel, stats, output, pointers, owned);
            }
        }
        catch (Exception)
        {
            Faulted = true;
            Presentation.Clear();
        }
        finally
        {
            // Every early return above means the cards no longer belong to a current offer set.
            if (State != OfferObservationState.Offers)
                Cards?.Clear();
        }
    }

    private static bool IsOpen(StoreManager manager) => manager.IsShopPanelActive && !manager.IsExitingStore;
    private static bool OpenPanel(StorePanel panel) => panel.isActiveAndEnabled && panel.isOpen && !panel.HasChosenCard;
    private static bool Exact<T>(Il2CppObjectBase item)
    {
        IntPtr expected = Il2CppClassPointerStore<T>.NativeClassPtr;
        return expected != IntPtr.Zero && IL2CPP.il2cpp_object_get_class(item.Pointer) == expected;
    }

    // StoreItem remains rooted by the caller. Exact class equality has already proved
    // assignability in each branch. The pinned IntPtr constructors only wrap the object.
    private static UpgradeOffer ReadExact(IntPtr pointer, ReadOnlySpan<OwnedSpell> owned)
    {
        IntPtr actual = IL2CPP.il2cpp_object_get_class(pointer);
        if (actual == IntPtr.Zero)
            return default;
        if (actual == Il2CppClassPointerStore<SpellImprovementItem>.NativeClassPtr)
        {
            var spell = new SpellImprovementItem(pointer);
            int type = OwnedType(spell.Configuration, owned);
            return type >= 0 ? new(UpgradeOfferKind.SpellStat, type, (int)spell.Stat, spell.Value) : default;
        }
        if (actual == Il2CppClassPointerStore<CharacterImprovementItem>.NativeClassPtr)
        {
            var player = new CharacterImprovementItem(pointer);
            return new(UpgradeOfferKind.CharacterStat, -1, (int)player.Stat, player.Value);
        }
        if (actual == Il2CppClassPointerStore<SpellInfusionItem>.NativeClassPtr)
        {
            var infusion = new SpellInfusionItem(pointer);
            int type = OwnedType(infusion.Configuration, owned), element = (int)infusion.Element;
            return type >= 0 && UpgradeOfferPresentation.IsCore(element)
                ? new(UpgradeOfferKind.Infusion, type, element, 0) : default;
        }
        return default;
    }

    private static int OwnedType(SpellConfiguration? configuration, ReadOnlySpan<OwnedSpell> owned)
    {
        if (configuration is null || !configuration || !Exact<SpellConfiguration>(configuration))
            return -1;
        int type = (int)configuration.SpellType;
        foreach (OwnedSpell entry in owned)
            if (entry.Type == type)
                return type;
        return -1;
    }
}
