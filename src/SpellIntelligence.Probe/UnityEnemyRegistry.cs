extern alias UnityCore;

using System.Diagnostics;
using Il2CppInterop.Runtime;
using EnemyList = Il2CppSystem.Collections.Generic.List<Enemy>;
using Unity.Netcode;
using UnityCore::UnityEngine;
using UnityCore::UnityEngine.SceneManagement;

namespace SpellIntelligence;

internal struct UnityEnemyRegistry : IEnemyRegistry, IEnemyDiscoveryRegistry
{
    private readonly EnemyList? enemies;
    private readonly int sceneHandle;
    internal long ScalarTicks { get; private set; }
    public readonly int? Count => enemies?.Count;

    internal UnityEnemyRegistry(EnemyList? enemies, int sceneHandle)
    {
        this.enemies = enemies;
        this.sceneHandle = sceneHandle;
        ScalarTicks = 0;
    }

    internal static bool IsCurrentScene(int expected)
    {
        Scene scene = SceneManager.GetActiveScene();
        return IsScene(scene, expected);
    }

    public EnemyReading Read(int index, EnemyIdentity? selected)
    {
        EnemyReading gate = ReadGates(index, selected, false, out Enemy? enemy, out EnemyHealthContainer? health);
        if (gate.Reason != EnemyReason.None)
            return gate;

        long begin = Stopwatch.GetTimestamp();
        try
        {
            float effectiveMax = health!.MaxHealth;
            float current = health.CurrentHealth;
            float baseMax = health.GetBaseMaxHealth();
            float contact = enemy!.contactDamage;
            float? cached = enemy.DamageInfo?.Damage;
            return gate with { Vitals = new(baseMax, effectiveMax, current, contact, cached) };
        }
        finally
        {
            ScalarTicks += Stopwatch.GetTimestamp() - begin;
        }
    }

    public EnemyDiscoveryReading ReadDiscovery(int index)
    {
        EnemyReading gate = ReadGates(index, null, true, out Enemy? enemy, out EnemyHealthContainer? health);
        if (gate.Reason != EnemyReason.None)
            return EnemyDiscoveryReading.FromTarget(gate);

        float maximum = health!.MaxHealth;
        float current = health.CurrentHealth;
        EnemyDiscoveryReading result = EnemyDiscoveryReading.FromHealth(gate, current, maximum);
        if (!result.EligibleHp)
            return result;
        try
        {
            return result.WithContact(enemy!.DamageInfo?.Damage);
        }
        catch (Exception)
        {
            return result with { ContactState = EnemyContactState.Faulted };
        }
    }

    private EnemyReading ReadGates(int index, EnemyIdentity? selected, bool discovery,
        out Enemy? enemy, out EnemyHealthContainer? health)
    {
        health = null;
        enemy = enemies![index];
        if (enemy is null || !enemy)
            return new(EnemyReason.EnemyMissing, Gate: EnemyGate.EnemyObject);
        EnemyType archetype = enemy.EnemyType;
        int id = (int)archetype;
        if (discovery ? !EnemyDiscovery.Allows(id) : archetype != EnemyType.Crabling)
            return Reject(EnemyReason.DifferentArchetype, EnemyGate.Archetype, id);
        if (!InScene(enemy))
            return Reject(EnemyReason.InvalidScene, EnemyGate.EnemyScene, id);
        if (!enemy.IsSpawned)
            return Reject(EnemyReason.NotSpawned, EnemyGate.EnemySpawn, id);
        if (!enemy.IsOwner)
            return Reject(EnemyReason.NotOwned, EnemyGate.EnemyOwner, id);

        Hitbox? hitbox = enemy.hitbox;
        if (hitbox is null || !hitbox)
            return Reject(EnemyReason.MissingHitbox, EnemyGate.Hitbox, id);
        HealthContainer? linked = hitbox.HealthContainer;
        if (linked is null || !linked)
            return Reject(EnemyReason.MissingHealth, EnemyGate.LinkedHealth, id);
        health = linked.TryCast<EnemyHealthContainer>();
        if (health is null || !health)
            return Reject(EnemyReason.WrongHealthType, EnemyGate.HealthCast, id);
        if (discovery)
        {
            IntPtr expected = Il2CppClassPointerStore<EnemyHealthContainer>.NativeClassPtr;
            if (expected == IntPtr.Zero || IL2CPP.il2cpp_object_get_class(health.Pointer) != expected)
                return Reject(EnemyReason.WrongHealthType, EnemyGate.ExactHealthClass, id);
        }
        if (!InScene(hitbox) || !InScene(health))
            return Reject(EnemyReason.InvalidScene, EnemyGate.LinkedScene, id);
        if (!hitbox.IsSpawned || !health.IsSpawned)
            return Reject(EnemyReason.NotSpawned, EnemyGate.LinkedSpawn, id);
        if (!hitbox.IsOwner || !health.IsOwner)
            return Reject(EnemyReason.NotOwned, EnemyGate.LinkedOwner, id);

        ulong network = enemy.NetworkObjectId;
        if (hitbox.NetworkObjectId != network || health.NetworkObjectId != network)
            return Reject(EnemyReason.NetworkMismatch, EnemyGate.Network, id);
        var identity = new EnemyIdentity(enemy.GetInstanceID(), hitbox.GetInstanceID(),
            health.GetInstanceID(), network, (int)archetype);
        if (identity.Enemy == 0 || identity.Hitbox == 0 || identity.Health == 0)
            return Reject(EnemyReason.InvalidIdentity, EnemyGate.Identity, id);
        if (selected.HasValue && selected.Value != identity)
            return Reject(EnemyReason.DifferentIdentity, EnemyGate.Identity, id);
        if (health.IsBoss)
            return Reject(EnemyReason.Boss, EnemyGate.BossFlag, id);
        return new(EnemyReason.None, identity, ObservedArchetype: id, Gate: EnemyGate.ReceiverValidated);
    }

    private static EnemyReading Reject(EnemyReason reason, EnemyGate gate, int archetype)
        => new(reason, ObservedArchetype: archetype, Gate: gate);

    private readonly bool InScene(Component component)
    {
        GameObject? owner = component.gameObject;
        return owner is not null && owner && IsScene(owner.scene, sceneHandle);
    }

    private static bool IsScene(Scene scene, int expected)
        => scene.handle == expected && scene.IsValid() && scene.isLoaded;
}
