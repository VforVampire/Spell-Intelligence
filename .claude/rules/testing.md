# Testing

## Never open the game

- Do not start The Spell Brigade by any route: executable, Steam URI, Steam command line, shortcut, script, the `run` skill or computer use. Do not start it hidden, minimized or in batch mode either.
- Runtime validation is started by the Project Owner under the separate approvals in the [development protocol](../../docs/DEVELOPMENT_PROTOCOL.md). When a question needs it, report the item as unverified and describe what the owner would check.
- The deny rules in [settings.json](../settings.json) catch common launch commands. They are a guardrail and do not cover every route. Do not work around them.

## Offline tests

Run both suites after a change to `src/`, `tests/` or `tools/`. Use `run_in_background: true` and wait for the completion notice. Run them from the repository root, as separate commands:

```
dotnet run --project tests/SpellIntelligence.Probe.Offline -c Release
python -m unittest discover -s tests
```

- The .NET suite is a console program with its own checks. Use `dotnet run`. `dotnet test` does not run it.
- Judge the result by the exit code. Do not pipe the output through `tail` or similar, which hides a failure.
- Add new .NET checks to the existing suites in the same style. When a tested source file is new, add its `Compile` link to the offline project.
- These tests need no game files, loader or interop references. Building the plugin in `src/` does.
- Report offline results as offline evidence. They do not confirm in-game behavior, layout or performance.
