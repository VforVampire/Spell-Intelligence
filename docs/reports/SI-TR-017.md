# SI-TR-017 | Enemy Type Intelligence & Aggregation

**BLOCKED — discovery handoff for review.** SI-T016 acceptance commit `589586eae73080bcc38102fc248ea66c39dd7e3a` and direct SI-T015 parent `08deaf5dcbb1dd4ecd2ce85c24bb289243ef105d` were verified. The accepted target provider, combined HUD and runtime evidence remain intact.

## Finding

Only Crabling has an admitted, observed acquisition path on the fingerprinted Steam build 27031902. The generated enum supplies 44 verified identifiers. Existing local evidence did not establish a second concrete prefab and compatible health receiver chain. The available declaration and method-body evidence supports the existing guarded reads but cannot establish which serialized prefabs satisfy the guards. Four inspected installed asset headers lacked embedded type trees. There was no established local build-specific serialized-prefab mapping to close this gap. Names and health class inheritance are insufficient evidence of effective HP or cached damage semantics.

The accepted SI-T016 enemy CSV SHA-256 `37ac80fdce1b13095285db4c6971dc5580545135b5e9c93432abfec26c4d54cf` matched the retained copy. **DERIVED** from its 344 eligible ordinary samples, all used archetype 0, and their observed effective maximum HP and cached source contact values were 462 and 405 respectively. This is one instrumented run and one supported archetype, with no evidence of universal equality across encounters. Base HP is not used for this comparison.

The support matrix, exact binding references, bounded aggregation and freshness proposal, and next runtime evidence gate are recorded in [Enemy type intelligence](../research/ENEMY_TYPE_INTELLIGENCE.md). A stable retained target does leave spare visits, while repeated full-budget target searches require care to avoid starving catalog coverage without changing the accepted policy. No change to selection or acquisition was made.

## Verification and handoff

All five previously accepted offline suites passed under SDK 10.0.400 using the existing local feed. The offline runner built with zero warnings and errors. No runtime catalog or new aggregation tests were added after the evidence gate failed. No new plugin build or deployment inventory was produced for SI-T017.

Both existing deterministic SI-T016 output pairs matched their accepted hashes and all 19 plugin PDB document hashes matched the accepted source in this checkout. The persistent baseline version is 0.6.0.0 and the DLL is 100,352 bytes. DLL SHA-256 `83884fde9b70604c215b8d08998981a0dcfbf57e86667b30d2df4f507a4bc852`. PDB SHA-256 `534ca29afc8744def01de321e05c788ab14422b7bad925f998e21fed032bc3b6`. The primary verified pair remains at `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T016/artifacts/bin/SpellIntelligence.Probe/release`.

The review ZIP contains the discovery records, a focused documentation-only Git patch, accepted source and test definitions, and the unchanged SI-T016 inventory for provenance. It proposes no deployable SI-T017 artifact. Phase 3 remains open. A second type must pass the prefab and receiver evidence gate before aggregate acquisition is enabled. No launch, deployment, dependency download, startup profiling or subsequent task occurred.
