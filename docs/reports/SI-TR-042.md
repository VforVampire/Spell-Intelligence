# SI-TR-042 | Intelligence Detail Interface

**REVIEW** · Steam build 27205166 · SI-T040 baseline 0cd58ae0de0d5629af09dc3baf27b954603ebeb4. SI-T041 used the unchanged baseline candidate. This source review requests neither deployment nor launch.

## Interface and activation

The existing compact HUD remains the default. The optional intelligence panel fits beneath the existing Defense section, leaving spell and offer geometry intact. It uses the already accepted passive GUI.Label and Repaint paths. No gameplay input API, event consumption, hook, detour, new native read, new gameplay sample or new native assembly reference is involved. The project has build-matched label integration evidence from SI-T006 through SI-T041. It has no established conflict-free in-game key binding for this feature.

The user can arm the external control before launch by creating an empty si-t042-intelligence-detail-control marker under the existing private Bootstrap/SI-T005 directory. Create or remove the separate empty si-t042-intelligence-detail-open file there to expand or collapse within a session. The feature is disabled when the arm marker is absent at startup. No control file is polled in that state. When armed, the existing clock Update cadence checks only the open file's existence at most once per second, without a watcher or catch-up burst. The user can switch the panel outside the game with no Unity input interception. This external control is a deliberate usability tradeoff. The panel hides when the run is invalid or the safe area cannot fit four rows. A failure in the optional path turns off the detail panel independently.

Preparation builds cached row variants for each valid supported type, with and without an estimate, and binds cached GUIContent on Update. Repaint selects an already prepared variant and skips any row whose deadline has passed. It builds no strings, performs no filesystem operation and acquires no gameplay data. The maximum additional work is six GUI.Label calls for a heading, four type rows and a footer. A no-data placeholder replaces the type rows. The order is stable by supported archetype. A missing optional cached contact value receives an explicit unavailable label, and unsupported or unobserved types contribute no data row.

| Feature | Evidence and supported scope |
| --- | --- |
| Compact HUD, spell/defense/offer geometry and data | Existing SI-T040 and SI-T041 behavior. The detail panel has a separate vertical region and a conservative full-panel safe-area gate. |
| Live expansion and collapse | Managed file-toggle behavior verified offline. Application focus, safe-area fit and live rendering require runtime validation. |
| All valid catalog types | The detail presenter accepts the existing four-type bounded catalog. Crabling and FleshCrab have prior runtime observations. Tripod and Snipjaw remain runtime-unverified. |
| Armor-only contact estimate | Conditional derived interval from supported source-contact endpoints and a compatible, fresh guarded player Armor sample. Missing data or invalid context suppresses the estimate. |
| Other attack/mitigation behavior | Projectile, special attack, Dodge, other mitigation and actual HP loss lie outside the estimate. Automatic effective spell stats and rolling DPS remain unresolved. |

## Conditional damage semantics

Use the established Single-precision multiplier from DefenseSnapshotProvider, m = (1f + 0.007f × Armor) / (1f + 0.016f × Armor). Multiply each source-contact endpoint by that rounded Single-precision ratio. The representative armor stage order comes from the accepted defense trace and build migration. For Armor 112 and cached source contact 405, the estimate displays about 258.78. Finite nonnegative inputs, ordered finite endpoints and a positive valid multiplier are required.

Require the live clock lifecycle and active scene to match the enemy catalog. Require the existing guarded spell owner snapshot to agree with the guarded defense sample on run and the full local-player identity, actor, health, owner and network tuple. Both player samples must be less than 1.5 seconds old and the clock context less than 0.75 seconds old. Require a living player, complete valid Armor and an unexpired catalog row, including its earliest constituent expiration. The panel falls back to the observed HP and cached contact without an estimate when the armor deadline expires. The two sides are sampled at different times and their agreement is observational. Unseen ownership changes and pool reuse between samples remain limitations. Catalog values are sampled, bounded and pre-target. The calculation assumes ordinary contact and does not predict hit admission or guaranteed HP loss.

## Measurement and checks

The three established 0.25 ms p95 gates retain their aggregation and first-use rules. Full paint includes the optional panel and keeps the existing ordinary versus offer-visible split. A separate paint-detail-full CSV preserves full paint split by detail hidden versus visible, isolated detail draw and armed preparation split by panel state. Extra raw paint columns identify panel visibility and isolated draw time/bytes. The preparation boundary includes the amortized marker probe, managed formatting and GUIContent binding. Isolated draw includes the optional labels and their GUI color scope. First uses are retained, with the first isolated draw and first preparation per state reported outside their respective steady histograms. Full paint retains the established first-paint boundary. Diagnostic timer and allocation reads and histogram bookkeeping have observer cost. The enclosing full-paint timing includes the nested probes and excludes subsequent publication.

**VERIFIED offline.** 13 .NET suites and 6 Python tests passed. Coverage includes external activation/deactivation and bounded polling, four-type capacity and layout, expiration at deadlines, context clearing, ownership mismatch, freshness, Float32 arithmetic and unsupported inputs, cached selection, allocation checks and separate timing cohorts. Two independent Release builds matched byte for byte, and all 40 portable PDB source hashes matched. The managed benchmark ran five warmed batches of 100,000 iterations. Median per-call time was 86.8 ns for stable four-type preparation and 5.1 ns for managed row selection. Both recorded zero managed bytes in all batches. The first timed batch was slower (900.6 ns preparation). These timing results are descriptive and exclude filesystem checks, GUIContent binding, native paint and instrumentation. The sample appendix stores preparation ns/op, total preparation bytes, selection ns/op and total selection bytes in that order.

| Build-a artifact | Identity |
| --- | --- |
| SpellIntelligence.Probe.dll | 0.31.0.0, 291,328 bytes, SHA-256 ab1400d4606e9b36cf08b5d8fc04270b53dff25c4161835327f0f11880d6e161 |
| SpellIntelligence.Probe.pdb | SHA-256 ba668b2a4a30fe5881dca7a09c7b62ac85358e3ed0ff636048345b873cfd5407 |
| Interop-c inventory | SHA-256 fee93ba084de2a4e72933baf1edff5603689d0916ae675d6a092c75810ce12ba |

## Consolidated validation proposal

After separate authorization and fingerprint, inventory, closed-process and rollback checks, stage the reviewed artifacts with the six accepted diagnostics plus the optional control's arm marker. Start with its open marker absent. Keep R02, startup profiling and legacy family diagnostics disabled. Prepare collision-free SI-T042 exports, including the new paint-detail-full file, and arrange scoped removal of both optional markers.

After separate launch authorization, use one ordinary owner-operated multi-spell solo mission. Observe the compact HUD first, then use the external marker to open and close detail during natural play. Record control changes and focus changes as session context. Capture a readable panel, compact view and compatible conditional estimate if available. Check contact/estimate labels, fit, freshness/fallback and preservation of the normal spell, defense, elemental and upgrade views. Report layout limits and unobserved cases. Collect guarded Tripod or Snipjaw witnesses only if naturally encountered.

Apply the original aggregate charged, positive-offer charged and steady HUD paint 0.25 ms p95 gates across their established cohorts. Preserve all valid expensive observations and first-positive inclusion. Report the seven established histograms, allocation and first-use records, shared-owner work, raw-buffer losses and workload counts. Compare both detail visibility subgroups, isolated preparation/draw boundaries and their overhead, plus enemy functional costs separately. Report workload, FPS and focus context without inferring causality. Retain SI-T040's positive-offer and HUD failures and SI-T041's positive-offer failure, along with counter continuity and attribution limitations. Preserve the one session, verify rollback and return for review.
