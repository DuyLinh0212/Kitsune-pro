# Kitsune Engineering & Agent Rules

All contributors and AI agents working in the **Kitsune** repository MUST strictly obey every rule defined in `.agents/rules/`.

## Rule Index

- [01-workflow-and-hygiene.md](.agents/rules/01-workflow-and-hygiene.md) — Changelog updates, targeted testing, junk-file cleanup, and the local-only System Feature Registry.
- [02-ui-ux-and-theme.md](.agents/rules/02-ui-ux-and-theme.md) — Warm Kitsune theme palette, balanced density, forbidden redundant tab headings, custom SVG icons only, typography consistency, synchronized i18n, and LoadingFox usage.
- [03-code-quality-and-api.md](.agents/rules/03-code-quality-and-api.md) — Zero fake data, zero hardcoding, AJAX filtering without page reloads, Verb+Object+Context naming, Enum usage, function size limits (<= 100 lines), and clean comments.
- [04-security-and-architecture.md](.agents/rules/04-security-and-architecture.md) — Secret protection, Clean Architecture + Modular Monolith backend rules, Feature-Sliced Design (FSD) frontend rules, and Graphify usage.

## Mandatory Pre-Completion Checklist

Before marking ANY task complete:
1. Update `.agents/CHANGELOG.md` with a concise entry describing what changed.
2. Update `.agents/SYSTEM_FEATURES.local.md` (gitignored — NEVER commit or push!) whenever any feature is added or modified.
3. Verify zero temporary/junk files remain in the working tree.
4. Synchronize all supported UI languages (`vi`, `en`, `ja`) if any UI text changed.
5. Verify only the features touched by the current task (do not re-test untouched completed features).
6. Confirm zero internal keys, secrets, or connection strings appear in tracked files.
