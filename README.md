# Pushilisk

**Fear no merge.** An independent, open-source, cross-platform Git desktop client.

Pushilisk aims for a clear, responsive Git workflow with the polish expected from a mature desktop client. It is an early skeleton, not a complete alternative to GitKraken. It is not affiliated with GitKraken or SourceGit.

Local-first. No subscriptions, mandatory accounts, telemetry, or repository restrictions.

## What works today

- A new Avalonia workspace on mock data: branch sidebar, commit list, incremental lane graph, selection-driven commit details and a sample diff.
- A UI-free Git CLI boundary: argument-list execution, concurrent output capture, cancellation with process-tree termination, typed Git errors.
- Real repository status using `status --porcelain=v1 -z`, including literal Unicode/whitespace paths and rename source/destination parsing.
- A UI-free, stateful lane layout with merge, convergence, disconnected-root and chunk-boundary tests.
- Unit/integration tests, BenchmarkDotNet baselines, and Windows/macOS/Linux CI.

**The desktop currently uses only mock data.** Sidebar entries are a visual prototype. Selecting commits updates the details and sample diff; it never modifies a repository. Core status is available as a library, not connected to the UI yet. There is no commit, fetch, push, authentication, rebase, conflict editor, or updater in this milestone.

## Run

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and [Git](https://git-scm.com/downloads). Git must be available on PATH for Core integration tests and future repository operations. No Git binary is bundled.

```sh
dotnet restore Pushilisk.sln --locked-mode
dotnet build Pushilisk.sln -c Release --no-restore
dotnet test Pushilisk.sln -c Release --no-build
dotnet run --project src/Pushilisk.Desktop
```

`global.json` selects the .NET 10 SDK line. Desktop uses [Avalonia](https://docs.avaloniaui.net/docs/get-started/) 12.2.0. Linux desktop execution needs Avalonia's [native desktop dependencies](https://docs.avaloniaui.net/docs/supported-platforms); CI compilation does not validate a graphical Linux session.

## Structure

| Project | Responsibility |
| --- | --- |
| `src/Pushilisk.Core` | Git CLI process boundary, status model and parser; no UI references |
| `src/Pushilisk.Graph` | Pure graph data and incremental lane layout; no Core or UI dependency |
| `src/Pushilisk.Desktop` | Original Avalonia views and mock workspace |
| `tests/Pushilisk.Core.Tests` | Parser fixtures and temporary Git repositories |
| `tests/Pushilisk.Graph.Tests` | Lane and chunk invariants |
| `benchmarks/Pushilisk.Benchmarks` | Graph and status allocation/timing baselines |

## Benchmarks

```sh
dotnet run -c Release --project benchmarks/Pushilisk.Benchmarks -- --filter '*'
# Fast harness check, not a performance claim:
dotnet run -c Release --project benchmarks/Pushilisk.Benchmarks -- --filter '*Status*' --job Dry
```

The initial lane implementation stores seen IDs and scans active lanes. It is not yet a bounded-memory or production-scale graph engine. Benchmarks currently cover linear history and status parsing; wide/merge-heavy history and rendering need future measurements. Do not infer GitKraken-level performance from this prototype.

## CI and delivery

GitHub Actions restores locked dependencies, builds, tests and smoke-checks framework-dependent publishing for Windows, macOS and Linux, each targeting x64 and ARM64. Test results are uploaded; desktop binaries are not distributed by this initial workflow. Local publish folders require the .NET 10 runtime and are unsigned development outputs. Native execution on all six OS/architecture combinations, installers, notarization, and a final native dependency notice audit are later milestones.

## Next milestones

1. Connect read-only repository opening, status and bounded history loading to the UI.
2. Define a stable history snapshot and traversal cursor; preserve graph state across chunks without `--skip=N` pagination.
3. Measure wide and merge-heavy histories, virtualized rendering, cancellation and memory.
4. Add staging, commit and diff as small tested operations; authentication and destructive commands come later.
5. Add accessibility/localization, real platform smoke tests, signing, notarization and installers.

## Reuse and licensing

MIT; see [LICENSE](LICENSE). All initial application and graph code is original. No SourceGit source, UI, icons, fonts, translations, or logos were copied. Future selective MIT reuse requires exact provenance and behavioral tests before inclusion; see [docs/PROVENANCE.md](docs/PROVENANCE.md). Dependency notices are tracked in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

The working name is Pushilisk. Repository availability is not trademark or domain clearance.
