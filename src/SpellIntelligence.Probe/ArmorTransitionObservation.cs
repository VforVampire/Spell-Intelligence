using System.Diagnostics;

namespace SpellIntelligence;

internal enum OfferObservationState { Unavailable, Offers, NotOpen }

internal sealed class ArmorTransitionObservation
{
    internal const int Capacity = 128;
    private const int ArmorIdentifier = 14;
    private readonly DiagnosticBuffer<Transition> evidence = new(Capacity);
    private readonly UpgradeOffer[] offers = new UpgradeOffer[UpgradeOfferPresentation.Limit];
    private readonly long maxAge;
    private readonly long postWindow;
    private OwnerContext? context;
    private int offerCount;
    private long firstOfferTick, lastOfferTick;
    private long? firstNotOpenTick;
    private Reading? before;
    private long windowsWithBaseline;

    internal ArmorTransitionObservation(long frequency)
    {
        maxAge = frequency + frequency / 4;
        postWindow = 2 * frequency + frequency / 2;
    }

    internal void Clear()
    {
        context = null;
        offerCount = 0;
        before = null;
        firstNotOpenTick = null;
    }

    internal void Observe(in SpellRosterSnapshot roster, in DefenseSnapshot defense, OfferObservationState state,
        ReadOnlySpan<UpgradeOffer> observed)
    {
        // Only an Armor offer or an existing baseline can produce a transition.
        if (state == OfferObservationState.Unavailable ||
            (state == OfferObservationState.Offers && (observed.Length > offers.Length || !ContainsArmor(observed))) ||
            (state == OfferObservationState.NotOpen && before is null) ||
            roster.Status != SpellReadStatus.Available ||
            roster.SceneRun is not RunIdentity scene || roster.Owner is not SpellOwnerKey owner ||
            Read(roster.Tick, roster.Run, owner, defense) is not Reading reading)
        {
            Clear();
            return;
        }

        var current = new OwnerContext(roster.Run, scene, owner, defense.Lifecycle!.Value);
        if (current != context || roster.Tick < lastOfferTick || roster.Tick - lastOfferTick > postWindow)
            Clear();

        if (state == OfferObservationState.Offers)
        {
            bool changed = context is null || firstNotOpenTick.HasValue || observed.Length != offerCount;
            for (int i = 0; !changed && i < offerCount; i++)
                changed = observed[i] != offers[i];
            if (changed)
            {
                Clear();
                context = current;
                observed.CopyTo(offers);
                offerCount = observed.Length;
                firstOfferTick = roster.Tick;
            }
            lastOfferTick = roster.Tick;
            if (reading.Tick >= firstOfferTick)
            {
                if (!before.HasValue)
                    windowsWithBaseline++;
                before = reading;
            }
            return;
        }

        if (before is not Reading baseline || lastOfferTick - baseline.Tick > maxAge)
        {
            Clear();
            return;
        }
        firstNotOpenTick ??= roster.Tick;
        if (reading.Tick < firstNotOpenTick.Value || reading.Tick <= baseline.Tick || reading.Armor == baseline.Armor)
            return;

        for (int i = 0; i < offerCount; i++)
            if (IsArmor(offers[i]))
                evidence.Add(new(current, i, offers[i], firstOfferTick, lastOfferTick, firstNotOpenTick.Value,
                    baseline, reading));
        Clear();
    }

    private Reading? Read(long now, long run, SpellOwnerKey owner, in DefenseSnapshot sample)
    {
        if (sample.Run != run || sample.Lifecycle is null || sample.Key != new DefenseActorKey(owner.Identity,
            owner.Actor, owner.Health, owner.Owner, owner.IdentityNetwork, owner.ActorNetwork, owner.HealthNetwork) ||
            sample.Tick > now || now - sample.Tick > maxAge || sample.Reason != DefenseReason.None ||
            sample.Depletion != DefenseDepletion.Active || sample.StatGate != DefenseStatGate.Complete ||
            sample.Armor is not { Status: DefenseStatStatus.Valid, Value: float armor } ||
            sample.Current is not float hp || sample.Maximum is not float maximum || hp <= 0 ||
            sample.Invulnerable is not bool invulnerable ||
            sample.Derived is not { CurrentEhp: float ehp, FullEhp: float full })
            return null;
        return new(sample.Tick, armor, hp, maximum, invulnerable, sample.Derived.Value.Reduction, ehp, full);
    }

    private static bool ContainsArmor(ReadOnlySpan<UpgradeOffer> rows)
    {
        foreach (UpgradeOffer row in rows)
            if (IsArmor(row))
                return true;
        return false;
    }

    private static bool IsArmor(UpgradeOffer row) => row is
        { Kind: UpgradeOfferKind.CharacterStat, Spell: -1, Identifier: ArmorIdentifier, Amount: > 0 } &&
        float.IsFinite(row.Amount);

    internal void WriteTo(TextWriter writer)
    {
        writer.WriteLine(FormattableString.Invariant($"# ticks_per_second={Stopwatch.Frequency},candidate_rows={evidence.Total},overwritten={evidence.Overwritten},windows_with_baseline={windowsWithBaseline}"));
        writer.WriteLine("classification,run,scene,run_instance,defense_lifecycle,identity,actor,health,owner,identity_net,actor_net,health_net,stats,stats_net,offer_slot,kind,target_spell,stat,raw_amount,first_offer_tick,last_offer_tick,first_not_open_tick,before_tick,after_tick,armor_before,armor_after,armor_delta,armor_relative_delta,hp_before,hp_after,max_hp_before,max_hp_after,invulnerable_before,invulnerable_after,reduction_before,reduction_after,reduction_delta,current_ehp_before,current_ehp_after,current_ehp_delta,full_ehp_before,full_ehp_after,full_ehp_delta");
        for (int i = 0; i < evidence.Count; i++)
        {
            Transition row = evidence.GetRetained(i);
            OwnerContext c = row.Context;
            SpellOwnerKey o = c.Owner;
            Reading b = row.Before, a = row.After;
            double delta = (double)a.Armor - b.Armor;
            double? relative = b.Armor > 0 ? delta / b.Armor : null;
            writer.WriteLine(FormattableString.Invariant($"Unassociated,{c.Run},{c.Scene.Scene},{c.Scene.Instance},{c.DefenseLifecycle},{o.Identity},{o.Actor},{o.Health},{o.Owner},{o.IdentityNetwork},{o.ActorNetwork},{o.HealthNetwork},{o.Stats},{o.StatsNetwork},{row.Slot},{row.Offer.Kind},{row.Offer.Spell},{row.Offer.Identifier},{row.Offer.Amount:R},{row.FirstOffer},{row.LastOffer},{row.FirstNotOpen},{b.Tick},{a.Tick},{b.Armor:R},{a.Armor:R},{delta:R},{relative:R},{b.Hp:R},{a.Hp:R},{b.Maximum:R},{a.Maximum:R},{b.Invulnerable},{a.Invulnerable},{b.Reduction:R},{a.Reduction:R},{(double)a.Reduction - b.Reduction:R},{b.Ehp:R},{a.Ehp:R},{(double)a.Ehp - b.Ehp:R},{b.FullEhp:R},{a.FullEhp:R},{(double)a.FullEhp - b.FullEhp:R}"));
        }
    }

    private readonly record struct OwnerContext(long Run, RunIdentity Scene, SpellOwnerKey Owner, long DefenseLifecycle);
    private readonly record struct Reading(long Tick, float Armor, float Hp, float Maximum, bool Invulnerable,
        float Reduction, float Ehp, float FullEhp);
    private readonly record struct Transition(OwnerContext Context, int Slot, UpgradeOffer Offer,
        long FirstOffer, long LastOffer, long FirstNotOpen, Reading Before, Reading After);
}
