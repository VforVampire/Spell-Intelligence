extern alias UnityCore;

using Unity.Netcode;
using UnityCore::UnityEngine;
using UnityCore::UnityEngine.SceneManagement;

namespace SpellIntelligence;

// This context is passed on the same Unity update and is never retained by a probe.
internal readonly record struct DefenseOwnerContext(DefenseActorKey Key, GameplayPlayerIdentity Identity,
    GameplayPlayer Actor, PlayerHealthContainer Health);

internal static class UnityDefenseAcquisition
{
    internal static DefenseDirect Read(RunManager run, int scene, ref DefenseScan identities, ref DefenseScan actors,
        out GameplayPlayerIdentity? identity, out PlayerHealthContainer? health, out DefenseOwnerContext? context)
    {
        identity = null;
        health = null;
        context = null;
        GameplayPlayerManager? manager = run.gameplayPlayerManager?.TryCast<GameplayPlayerManager>();
        if (manager is null || !manager)
            return new(DefenseReason.ManagerUnavailable);

        var identityList = new OwnerList<GameplayPlayerIdentity>(manager.Identities);
        DefenseReason result = DefenseSelection.Unique<GameplayPlayerIdentity, OwnerList<GameplayPlayerIdentity>>(
            ref identityList, ref identities, out identity);
        if (result != DefenseReason.None)
            return new(result);
        var actorList = new OwnerList<GameplayPlayer>(manager.AlivePlayers);
        result = DefenseSelection.Unique<GameplayPlayer, OwnerList<GameplayPlayer>>(
            ref actorList, ref actors, out var actor);
        if (result != DefenseReason.None)
            return new(result);

        ulong owner = identity!.OwnerClientId;
        if (actor!.OwnerClientId != owner)
            return new(DefenseReason.OwnerMismatch);
        health = actor.HealthContainer;
        if (!Owned(health))
            return new(DefenseReason.LinkUnavailable);
        if (health!.OwnerClientId != owner)
            return new(DefenseReason.OwnerMismatch);
        if (!InScene(actor, scene) || !InScene(health, scene))
            return new(DefenseReason.SceneMismatch);
        if (identityList.Count != identities.Size || actorList.Count != actors.Size)
            return new(DefenseReason.RegistryChanged);

        var key = new DefenseActorKey(identity.GetInstanceID(), actor.GetInstanceID(), health.GetInstanceID(),
            owner, identity.NetworkObjectId, actor.NetworkObjectId, health.NetworkObjectId);
        if (key.Identity == 0 || key.Actor == 0 || key.Health == 0)
            return new(DefenseReason.InvalidIdentity);
        var direct = new DefenseDirect(DefenseReason.None, key, health.CurrentHealth, health.MaxHealth,
            health.IsPlayerInvulnerable, (int)health.DepletionState);
        context = new(key, identity, actor, health);
        return direct;
    }

    internal static DefenseStatGate ReadStats(GameplayPlayerIdentity identity, PlayerHealthContainer health,
        ref DefenseScan scan, ref DefenseValue armor, ref DefenseValue dodge)
    {
        PlayerStats? stats = health.stats?.TryCast<PlayerStats>();
        if (!Owned(stats) || stats!.OwnerClientId != health.OwnerClientId)
            return DefenseStatGate.SourceUnavailable;
        int statsInstance = stats.GetInstanceID();
        if (statsInstance == 0)
            return DefenseStatGate.SourceUnavailable;
        PlayerStats? identityStats = identity.stats;
        if (identityStats is not null &&
            (!Owned(identityStats) || identityStats.OwnerClientId != stats.OwnerClientId ||
                identityStats.GetInstanceID() != statsInstance ||
                identityStats.NetworkObjectId != stats.NetworkObjectId))
            return DefenseStatGate.SourceMismatch;

        var list = new StatList(stats.GetPlayerStats());
        DefenseStatGate gate = DefenseSelection.Presence(ref list, ref scan, out int armorCount, out int dodgeCount);
        if (gate != DefenseStatGate.Complete)
            return gate;
        armor = DefenseSnapshotProvider.StatValue(armorCount, float.NaN, false);
        dodge = DefenseSnapshotProvider.StatValue(dodgeCount, float.NaN, true);
        if (armorCount == 1)
            armor = DefenseSnapshotProvider.StatValue(1, stats.GetCharacterValue(StatType.Armor), false);
        if (dodgeCount == 1)
            dodge = DefenseSnapshotProvider.StatValue(1, stats.GetCharacterValue(StatType.Dodge), true);
        if (list.Count != scan.Size)
        {
            armor = dodge = default;
            return DefenseStatGate.Changed;
        }
        return gate;
    }

    internal static bool Owned(NetworkBehaviour? value)
        => value is not null && value && value.IsSpawned && value.IsOwner;

    internal static bool InScene(Component component, int handle)
    {
        GameObject? owner = component.gameObject;
        if (owner is null || !owner)
            return false;
        Scene scene = owner.scene;
        return scene.handle == handle && scene.IsValid() && scene.isLoaded;
    }

    private readonly struct OwnerList<T> : IDefenseList<T?> where T : NetworkBehaviour
    {
        private readonly Il2CppSystem.Collections.Generic.List<T>? list;
        internal OwnerList(Il2CppSystem.Collections.Generic.List<T>? list) => this.list = list;
        public int? Count => list?.Count;
        public T? At(int index)
        {
            T? value = list![index];
            return Owned(value) ? value : null;
        }
    }

    private readonly struct StatList : IDefenseList<DefenseStatKind>
    {
        private readonly Il2CppSystem.Collections.Generic.List<Stat>? list;
        internal StatList(Il2CppSystem.Collections.Generic.List<Stat>? list) => this.list = list;
        public int? Count => list?.Count;
        public DefenseStatKind At(int index) => list![index]?.StatType switch
        {
            StatType.Armor => DefenseStatKind.Armor,
            StatType.Dodge => DefenseStatKind.Dodge,
            _ => DefenseStatKind.Other
        };
    }
}
