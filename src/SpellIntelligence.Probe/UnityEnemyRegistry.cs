extern alias UnityCore;

using System.Diagnostics;
using EnemyList = Il2CppSystem.Collections.Generic.List<Enemy>;
using Unity.Netcode;
using UnityCore::UnityEngine;
using UnityCore::UnityEngine.SceneManagement;

namespace SpellIntelligence;

internal struct UnityEnemyRegistry : IEnemyRegistry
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
        Enemy? enemy = enemies![index];
        if (enemy is null || !enemy)
            return new(EnemyReason.EnemyMissing);
        EnemyType archetype = enemy.EnemyType;
        if (archetype != EnemyType.Crabling)
            return new(EnemyReason.DifferentArchetype);
        if (!InScene(enemy))
            return new(EnemyReason.InvalidScene);
        if (!enemy.IsSpawned)
            return new(EnemyReason.NotSpawned);
        if (!enemy.IsOwner)
            return new(EnemyReason.NotOwned);

        Hitbox? hitbox = enemy.hitbox;
        if (hitbox is null || !hitbox)
            return new(EnemyReason.MissingHitbox);
        HealthContainer? linked = hitbox.HealthContainer;
        if (linked is null || !linked)
            return new(EnemyReason.MissingHealth);
        EnemyHealthContainer? health = linked.TryCast<EnemyHealthContainer>();
        if (health is null || !health)
            return new(EnemyReason.WrongHealthType);
        if (!InScene(hitbox) || !InScene(health))
            return new(EnemyReason.InvalidScene);
        if (!hitbox.IsSpawned || !health.IsSpawned)
            return new(EnemyReason.NotSpawned);
        if (!hitbox.IsOwner || !health.IsOwner)
            return new(EnemyReason.NotOwned);

        ulong network = enemy.NetworkObjectId;
        if (hitbox.NetworkObjectId != network || health.NetworkObjectId != network)
            return new(EnemyReason.NetworkMismatch);
        var identity = new EnemyIdentity(enemy.GetInstanceID(), hitbox.GetInstanceID(),
            health.GetInstanceID(), network, (int)archetype);
        if (identity.Enemy == 0 || identity.Hitbox == 0 || identity.Health == 0)
            return new(EnemyReason.InvalidIdentity);
        if (selected.HasValue && selected.Value != identity)
            return new(EnemyReason.DifferentIdentity);
        if (health.IsBoss)
            return new(EnemyReason.Boss);

        long begin = Stopwatch.GetTimestamp();
        try
        {
            float effectiveMax = health.MaxHealth;
            float current = health.CurrentHealth;
            float baseMax = health.GetBaseMaxHealth();
            float contact = enemy.contactDamage;
            float? cached = enemy.DamageInfo?.Damage;
            return new(EnemyReason.None, identity, new(baseMax, effectiveMax, current, contact, cached));
        }
        finally
        {
            ScalarTicks += Stopwatch.GetTimestamp() - begin;
        }
    }

    private readonly bool InScene(Component component)
    {
        GameObject? owner = component.gameObject;
        return owner is not null && owner && IsScene(owner.scene, sceneHandle);
    }

    private static bool IsScene(Scene scene, int expected)
        => scene.handle == expected && scene.IsValid() && scene.isLoaded;
}
