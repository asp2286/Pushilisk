# Pushilisk working context

Decision date: 2026-11-29 (Asia/Bangkok).

## Product direction

- Working name: Pushilisk. Optional slogan: Fear no merge.
- Independent open-source cross-platform Git desktop client, with GitKraken-level UX as a long-term ambition.
- C# / .NET 10; Avalonia desktop; native Git CLI; original graph engine.
- Core and Graph stay UI-free. Desktop owns new views and presentation state.
- Free, local-first, no mandatory accounts, no subscriptions, no telemetry, no repository restrictions.
- Windows, macOS and Linux, x64 and ARM64 are intended delivery targets.
- No Rust or native rewrite without profiling evidence.

## First authorized milestone

Create a minimal buildable skeleton and mock main-window prototype, tests, benchmarks, MIT license and CI. Do not port all Git commands. Selective SourceGit MIT reuse may be considered later with provenance and tests; no copying its UI.

## What earlier discussion does not establish

- Statements that a separate chat or repository had been created were not creation receipts.
- The earlier SourceGit audit is supplied background; it was not reproduced here.
- Availability of the working name does not clear domains, package registries or trademarks.

## Continuing work

Read README and PROVENANCE before changes. Keep this milestone small. Next useful increment: read-only repository opening and status wired to Desktop, followed by a history API with stable traversal and incremental graph updates. Add operations with focused parser/integration tests, especially unusual filenames, merge/conflict state and cancellation.
