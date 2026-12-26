using SpellIntelligence;

internal static class SessionFeatureTests
{
    internal static void Run()
    {
        Rate();
        Keys();
        VaryingRate();
        Hits();
        Combat();
        Offsets();
        Panels();
        foreach (HudPreset preset in new[] { HudPreset.Classic, HudPreset.Right })
            foreach (var (width, height) in new[] { (1920f, 1080f), (2560f, 1440f) })
                foreach (float scale in new[] { 0.5f, 1f, 1.5f, 9f, float.NaN })
                {
                    Check(HudLayout.TryCreate(0, 0, width, height, 5, out HudLayout layout, preset, scale) &&
                        layout.ShowRate && layout.ShowIntelligence, "scaled layout keeps every section");
                    float right = layout.X + (HudLayout.SpellOffset + HudLayout.SpellWidth) * layout.Scale;
                    Check(layout.X >= 0 && right <= width &&
                        layout.Y + HudLayout.IntelligenceBottom * layout.Scale <= height, "scaled layout stays on screen");
                }
        Console.WriteLine("PASS: observed damage rate, hotkeys, key/file precedence and scaled layout.");
    }

    private static void Rate()
    {
        var rate = new ObservedDamageRate();
        var roster = new SpellRosterSnapshot(1, 1, new(2, 3), null, 1, 1, SpellReadStatus.Available);
        OwnedSpell[] one = { new(6, 1, 0) };
        void At(float second, float total, int type = 6) => rate.Observe(roster, one, type, total, second);
        bool Shows(string value) => rate.Text!.EndsWith("Magic Missile  " + value, StringComparison.Ordinal);

        At(0, 1000);
        At(4, 1400);
        Check(Shows("--") && rate.Lines == 2, "a short span shows no rate");
        At(8, 1800);
        Check(Shows("~100"), "steady rate per mission second");
        string? cached = rate.Text;
        At(8, 1800);
        Check(ReferenceEquals(cached, rate.Text), "unchanged values reuse the text");
        for (int i = 0; i < 100; i++)
            At(8, 1800);
        Check(Shows("~100"), "a paused clock does not dilute the rate");
        one[0] = new(6, 2, 0);
        roster = roster with { Revision = 2 };
        At(12, 2200);
        Check(Shows("~100"), "a level-up keeps the window");
        At(13, 2199);
        Check(Shows("--"), "a lower counter restarts the window");
        At(19, 2799);
        Check(Shows("~100"), "the restarted window recovers");
        rate.Observe(roster, one, 17, 5, 30);
        Check(Shows("--"), "stale samples show no rate");

        OwnedSpell[] two = { new(6, 1, 0), new(17, 1, 0) };
        foreach (var (second, type, total) in new[] { (40f, 6, 0f), (41f, 17, 0f), (46f, 6, 600f) })
            rate.Observe(roster, two, type, total, second);
        Check(rate.Text!.Contains("Magic Missile  ~100\nTalon Slash  --\nTotal  --") && rate.Lines == 4,
            "the total needs every owned spell");
        rate.Observe(roster, two, 17, 1000, 47);
        Check(rate.Text!.EndsWith("Total  ~270", StringComparison.Ordinal), "total adds the spell rates");
        rate.Observe(roster with { Run = 2 }, two, 6, 700, 48);
        Check(rate.Text!.Contains("Magic Missile  --"), "a new run clears the window");
        rate.Observe(roster, two, 6, 700, null);
        Check(rate.Text is null, "no mission clock, no rate");

        for (int i = 0; i < 200; i++)
            At(100 + i * 0.25f, i * 25);
        Check(Shows("~100"), "the bounded buffer keeps the newest samples");
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 200; i < 400; i++)
            At(100 + i * 0.25f, i * 25);
        Check(GC.GetAllocatedBytesForCurrentThread() == before, "a steady rate allocates nothing");
    }

    // Offline cost of the worst ordinary case: eight spells whose rates keep moving.
    private static void VaryingRate()
    {
        var rate = new ObservedDamageRate();
        var roster = new SpellRosterSnapshot(1, 1, new(2, 3), null, 8, 1, SpellReadStatus.Available);
        var spells = new OwnedSpell[8];
        var totals = new float[8];
        for (int i = 0; i < 8; i++)
            spells[i] = new(i + 1, 1, 0);
        var random = new Random(1);
        int rebuilt = 0;
        void Sample(int step)
        {
            int slot = step % 8;
            totals[slot] += random.Next(100, 4000);
            string? previous = rate.Text;
            rate.Observe(roster, spells, spells[slot].Type, totals[slot], step * 0.5f);
            if (!ReferenceEquals(previous, rate.Text))
                rebuilt++;
        }
        for (int step = 0; step < 2000; step++)
            Sample(step);
        rebuilt = 0;
        long bytes = GC.GetAllocatedBytesForCurrentThread(), start = System.Diagnostics.Stopwatch.GetTimestamp();
        for (int step = 2000; step < 12000; step++)
            Sample(step);
        double micros = System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMicroseconds / 10000;
        bytes = (GC.GetAllocatedBytesForCurrentThread() - bytes) / 10000;
        Check(rate.Lines == 10, "eight spells and a total");
        Console.WriteLine(FormattableString.Invariant(
            $"Varying rate, 8 spells: {micros:0.00} us and {bytes} bytes per sample, {rebuilt / 100} % rebuilt."));
    }

    private static void Hits()
    {
        int Count(float current, float damage) => IntelligenceDetailPresentation.Hits(current, damage);
        Check(Count(100, 25) == 4 && Count(101, 25) == 5 && Count(1, 500) == 1, "hits round up");
        Check(Count(100, 100f / 3) == 3, "float rounding adds no hit");
        Check(Count(0, 5) == 0 && Count(100, 0) == 0 && Count(float.NaN, 5) == 0 && Count(5, float.NaN) == 0,
            "unknown inputs show no hits");
        Check(Count(1e9f, 1) == 1000, "hits are bounded");
    }

    private static void Combat()
    {
        var combat = new CombatSummary();
        var key = new DefenseActorKey(1, 2, 3, 0, 6, 6, 6);
        DefenseSnapshot Health(float current, float maximum = 100, long life = 1) => new(1, life, 1, key,
            DefenseReason.None, current, maximum, false, DefenseDepletion.Active, DefenseStatGate.Complete,
            default, default, null);
        bool Has(string value) => combat.Text().Contains(value, StringComparison.Ordinal);

        combat.Damage(6, 10, 1, null);
        combat.Health(Health(50));
        Check(Has("No recorded damage") && Has("HP lost (lower bound)  0"), "nothing counts before a run");
        combat.Enter(new(1, 1));
        combat.Damage(6, 100, 0, null);
        combat.Damage(6, 600, 5, 100);
        Check(Has("Magic Missile  500  avg ~100/s") && Has("Peak total, 15 s window  ~100/s"), "average and peak");
        string cached = combat.Text();
        combat.Damage(6, 600, 5, 50);
        Check(ReferenceEquals(cached, combat.Text()), "unchanged totals reuse the text");
        combat.Enter(null);
        combat.Enter(new(1, 1));
        Check(Has("Magic Missile  500"), "a brief loss keeps the totals");
        combat.Damage(6, 20, 8, null);
        combat.Damage(6, 120, 10, null);
        Check(Has("Magic Missile  600  avg ~85.7/s"), "a counter decrease is skipped");
        combat.Damage(17, 0, 10, null);
        Check(Has("Talon Slash  0  avg --") && Has("Total  600"), "a new spell has no average yet");

        combat.Health(Health(100));
        combat.Health(Health(70));
        combat.Health(Health(90));
        combat.Health(Health(80));
        Check(Has("HP lost (lower bound)  40"), "healing is not subtracted");
        combat.Health(Health(50, 60));
        combat.Health(Health(40, 60, 2));
        Check(Has("HP lost (lower bound)  40"), "a changed maximum or lifecycle is not damage");

        combat.Enter(new(2, 1));
        Check(Has("No recorded damage") && Has("Previous run\nRecorded 600 | peak ~100/s\nHP lost (lower bound) 40"),
            "a new run keeps a summary of the last one");
    }

    private static void Panels()
    {
        Check(HudLayout.PanelLeft + HudLayout.LeftPanelWidth <= HudLayout.SpellOffset - 8 &&
            HudLayout.PanelLeft + HudLayout.DetailPanelWidth <= HudLayout.SpellOffset - 8 &&
            HudLayout.SpellOffset - 8 + HudLayout.SpellPanelWidth <= HudLayout.SpellOffset + HudLayout.SpellWidth,
            "panel columns do not overlap or leave the group");
        Check(HudLayout.LeftPanelBottom(true, HudSections.All) <= HudLayout.DetailPanelTop &&
            HudLayout.LeftPanelBottom(true, HudSections.All) >= 248 &&
            HudLayout.LeftPanelBottom(true, HudSections.Enemy) >= 166 &&
            HudLayout.LeftPanelBottom(false, HudSections.All) >= 80, "left panel covers its text rows");
        Check(HudLayout.SpellPanelBottom(8, false, 9) <= HudLayout.RateBottom &&
            HudLayout.SpellPanelBottom(8, false, 9) >= HudLayout.SpellRowsTop + 22 + 8 * HudLayout.SpellRowHeight + 9 * HudLayout.OfferLineHeight + 4 &&
            HudLayout.SpellPanelBottom(2, true, 0) >= HudLayout.SpellRowsTop + 2 * HudLayout.SpellRowHeight + 20 &&
            HudLayout.SpellPanelBottom(0, false, 0) >= HudLayout.SpellRowsTop + 18, "spell panel covers its rows");
        Check(HudLayout.DetailPanelTop + HudLayout.TextPanelHeight(99) <= HudLayout.IntelligenceBottom,
            "detail panel stays inside the reserved area");
    }

    private static void Offsets()
    {
        foreach (HudPreset preset in new[] { HudPreset.Classic, HudPreset.Right })
            foreach (var (width, height) in new[] { (1280f, 720f), (1920f, 1080f), (2560f, 1440f), (800f, 300f) })
                foreach (float scale in new[] { 0.5f, 1f, 1.5f })
                {
                    bool fits = HudLayout.TryCreate(0, 0, width, height, 5, out HudLayout plain, preset, scale);
                    Check(fits && HudLayout.TryCreate(0, 0, width, height, 5, out HudLayout zero, preset, scale, 0, 0) &&
                        zero == plain, "zero offset keeps the preset layout");
                    foreach (float x in new[] { -5000f, -50f, 50f, 5000f, float.NaN })
                        foreach (float y in new[] { -5000f, -20f, 20f, 5000f, float.NaN })
                        {
                            Check(HudLayout.TryCreate(0, 0, width, height, 5, out HudLayout moved, preset, scale, x, y),
                                "offset layout exists");
                            float group = moved.ShowSpells ? (HudLayout.SpellOffset + HudLayout.SpellWidth) * moved.Scale
                                : moved.MissionWidth;
                            Check(moved.X >= -0.01f && moved.X + group <= width + 0.01f &&
                                moved.Y >= -0.01f && (float.IsNaN(y) || y == 0 ||
                                moved.Y + 80 * moved.Scale <= height + 0.01f), "offset stays on screen");
                            Check(!moved.ShowIntelligence ||
                                moved.Y + HudLayout.IntelligenceBottom * moved.Scale <= height, "panel fits below");
                            Check(!moved.ShowSpells || moved.OfferOffset >= HudLayout.SpellOffset - 0.01f,
                                "offers never cover the detail column");
                        }
                }
    }

    private static void Keys()
    {
        int held = 0;
        bool focus = true;
        var keys = new HudHotkeys(key => key == held, () => focus);
        Check(keys.Poll() == HudKey.None, "no key");
        held = 0x76;
        Check(keys.Poll() == HudKey.View && keys.Poll() == HudKey.None, "one press per hold");
        held = 0x77;
        Check(keys.Poll() == HudKey.Slot, "slot key");
        held = 0x78;
        focus = false;
        Check(keys.Poll() == HudKey.None, "background presses are ignored");
        focus = true;
        Check(keys.Poll() == HudKey.None, "a key held while refocusing does not fire");

        var selection = default(IntelligenceSelection);
        foreach (var view in new[] { IntelligenceView.Enemy, IntelligenceView.Spell, IntelligenceView.Element,
            IntelligenceView.Combat, IntelligenceView.Closed })
            Check((selection = selection.Next(HudKey.View, 2)).View == view, "view cycle");
        Check(selection.Next(HudKey.Slot, 2) == selection, "slot key needs a spell or element view");
        Check(IntelligenceSelection.Parse("combat\r\n"u8).View == IntelligenceView.Combat &&
            IntelligenceSelection.Parse("combat 1"u8).View == IntelligenceView.Closed, "combat marker");
        var spell = new IntelligenceSelection(IntelligenceView.Spell, 1);
        Check(spell.Next(HudKey.Slot, 2).Slot == 0 && spell.Next(HudKey.Slot, 0).Slot == 0, "slot wraps");

        IntelligenceSelection file = default;
        var control = new IntelligenceDetailSwitch("x", 1, _ => file);
        control.Sample(1);
        control.Set(spell);
        control.Sample(2);
        Check(control.Selection == spell, "an unchanged file keeps the key choice");
        file = new(IntelligenceView.Enemy);
        control.Sample(3);
        Check(control.Selection == file, "a changed file wins");
    }

    private static void Check(bool condition, string name)
    {
        if (!condition)
            throw new InvalidOperationException(name);
    }
}
