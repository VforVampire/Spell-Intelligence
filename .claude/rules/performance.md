# Performance

- The mandatory gates are p95 ≤ 0.25 ms for aggregate charged acquisition, positive-offer charged acquisition and all-HUD paint. [The handoff](../../docs/HANDOFF.md#performance-and-validation-boundaries) defines the cohorts and measurement boundaries.
- Only an owner-operated runtime session can pass or fail a gate. Offline timings compare two versions of the code on the same machine.
- Hot paths are the per-frame painting and the periodic sampling reached from `ClockProbeComponent.cs`. Avoid allocations, LINQ and string building there, and reuse the existing caches.
- Use the `dotnet-diag:analyzing-dotnet-performance` skill to review hot paths. The plugin targets .NET 6, so skip suggestions that need a newer runtime. Treat its findings as leads to measure.
- For the detail view, compare before and after with `dotnet run --project tests/SpellIntelligence.Probe.Offline -c Release -- --detail-benchmark`, in the background.
- Do not add BenchmarkDotNet or another package without the owner's approval.
- Keep changes bounded and attributable. Do not remove telemetry or guards to improve a number.
