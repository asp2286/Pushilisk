# Source provenance

## Initial skeleton

All Pushilisk application source, tests, graph layout and XAML were written for this repository. No source code or assets have been imported from SourceGit. UI and graph geometry are independent implementations; no UI copying is permitted in this project.

The originating discussion included an external SourceGit audit referencing abbreviated revision `2735a8a`. That audit is background, not a verified provenance record. This skeleton does not rely on its licensing or correctness conclusions.

## Gate for future selective reuse

Before importing any SourceGit MIT command or data model, record:

| Required field | Content |
| --- | --- |
| Upstream | Repository URL, full immutable commit SHA, source path and line range |
| License | License text at that revision and original copyright notices |
| Destination | Pushilisk paths, imported range, exact modifications and rationale |
| Behavioral coverage | Tests added for success, errors, cancellation and filename handling |
| Review | Confirmation that no UI, branding, icons, fonts or translations were included |

Preserve the upstream notice alongside copied code and in THIRD-PARTY-NOTICES. Split UI-coupled behavior into explicit host interfaces. Do not mass-import commands. Imports without a completed record and passing tests must not be merged.

## Import register

None.
