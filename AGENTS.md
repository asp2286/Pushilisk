# Pushilisk contributor instructions

- Read README.md and docs/PROJECT-CONTEXT.md before changing scope.
- Keep Core and Graph free of Avalonia and Desktop references.
- Execute Git with ProcessStartInfo.ArgumentList, never interpolated shell commands.
- Prefer NUL-delimited machine output. Preserve filenames literally.
- Do not silently introduce telemetry, mandatory accounts or subscriptions.
- Do not copy SourceGit UI or assets. Any selective source reuse must satisfy docs/PROVENANCE.md and include tests.
- Retain incremental graph state across history chunks; do not build pagination around repeated --skip=N.
- Run `dotnet build Pushilisk.sln -c Release` and `dotnet test Pushilisk.sln -c Release --no-build` for functional changes.
- Keep README honest about mock data and platform verification.
