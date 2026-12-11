extern alias UnityCore;

using Unity.Netcode;
using Il2CppInterop.Runtime;
using UnityCore::UnityEngine.SceneManagement;

namespace SpellIntelligence;

internal struct UnitySpellAcquisition : ISpellRosterReader, ISpellStatReader
{
    private readonly DefenseOwnerContext owner;
    private readonly int scene;
    private readonly PlayerStats? stats;
    private readonly Il2CppSystem.Collections.Generic.List<SpellType>? roster;
    private Il2CppSystem.Collections.Generic.Dictionary<SpellType, SpellAttributes>? dictionary;
    private SpellAttributes? attributes;
    private Il2CppSystem.Collections.Generic.List<Stat>? statList;

    internal UnitySpellAcquisition(DefenseOwnerContext owner, int scene, out SpellOwnerKey? key)
    {
        this = default;
        this.owner = owner;
        this.scene = scene;
        key = TryResolveStats(out stats);
        roster = key.HasValue ? stats!.GetEquippedSpells() : null;
    }

    public readonly int? Count => roster?.Count;
    public readonly int TypeAt(int index) => (int)roster![index];
    public readonly int Level(int type) => stats!.GetLevel((SpellType)type);
    public readonly int Element(int type) => (int)stats!.GetElement((SpellType)type);

    public readonly bool IsCurrent(SpellOwnerKey expected)
    {
        Scene active = SceneManager.GetActiveScene();
        if (active.handle != scene || !active.IsValid() || !active.isLoaded ||
            !Matches(owner.Identity, expected.Identity, expected.IdentityNetwork, expected.Owner) ||
            !Matches(owner.Actor, expected.Actor, expected.ActorNetwork, expected.Owner) ||
            !Matches(owner.Health, expected.Health, expected.HealthNetwork, expected.Owner) ||
            owner.Actor.HealthContainer?.Pointer != owner.Health.Pointer ||
            !UnityDefenseAcquisition.InScene(owner.Actor, scene) || !UnityDefenseAcquisition.InScene(owner.Health, scene))
            return false;
        return TryResolveStats(out var current) == expected && current!.Pointer == stats!.Pointer &&
            current.GetEquippedSpells()?.Pointer == roster!.Pointer;
    }

    private readonly SpellOwnerKey? TryResolveStats(out PlayerStats? resolved)
    {
        resolved = owner.Health.stats?.TryCast<PlayerStats>();
        PlayerStats? identityStats = owner.Identity.stats;
        DefenseActorKey key = owner.Key;
        if (!UnityDefenseAcquisition.Owned(resolved) || resolved!.OwnerClientId != key.Owner ||
            !UnityDefenseAcquisition.Owned(identityStats) || identityStats!.Pointer != resolved.Pointer)
            return null;
        int id = resolved.GetInstanceID();
        return id == 0 ? null : new(key.Identity, key.Actor, key.Health, key.Owner, key.IdentityNetwork,
            key.ActorNetwork, key.HealthNetwork, id, resolved.NetworkObjectId);
    }

    private static bool Matches(NetworkBehaviour value, int instance, ulong network, ulong ownerId) =>
        UnityDefenseAcquisition.Owned(value) && value.GetInstanceID() == instance &&
        value.NetworkObjectId == network && value.OwnerClientId == ownerId;

    public int? StatCount => statList?.Count;

    public bool SelectStats(int type)
    {
        dictionary = stats!.attributeForSpells;
        if (dictionary is null || !dictionary.TryGetValue((SpellType)type, out attributes) || attributes is null)
            return false;
        statList = attributes.Stats;
        return statList is not null;
    }

    public readonly SpellStatDatum StatAt(int index)
    {
        Stat? stat = statList![index];
        if (stat is null)
            return default;
        IntPtr expected = Il2CppClassPointerStore<Stat>.NativeClassPtr;
        if (expected == IntPtr.Zero || IL2CPP.il2cpp_object_get_class(stat.Pointer) != expected)
            return new(null, UnsupportedReceiver: true);
        int id = (int)stat.StatType;
        return SpellStoredStats.IsKnownIdentifier(id) ? new(id, stat.BaseValue, (int)stat.StatCalculationType) : new(id);
    }

    public readonly float? ReadRecordedDamage()
    {
        if (attributes is not { } receiver)
            return null;
        IntPtr expected = Il2CppClassPointerStore<SpellAttributes>.NativeClassPtr;
        return expected != IntPtr.Zero && IL2CPP.il2cpp_object_get_class(receiver.Pointer) == expected
            ? receiver.TotalPerformedDamage : null;
    }

    public readonly bool StatsStillCurrent(SpellRosterSnapshot snapshot, int slot, int type)
    {
        if (snapshot.Owner is not SpellOwnerKey key || !IsCurrent(key) || Count != snapshot.Count ||
            (uint)slot >= (uint)snapshot.Count || TypeAt(slot) != type || Count != snapshot.Count)
            return false;
        var current = stats!.attributeForSpells;
        return current is not null && current.Pointer == dictionary!.Pointer &&
            current.TryGetValue((SpellType)type, out var value) && value is not null && value.Pointer == attributes!.Pointer &&
            value.Stats?.Pointer == statList!.Pointer;
    }
}
