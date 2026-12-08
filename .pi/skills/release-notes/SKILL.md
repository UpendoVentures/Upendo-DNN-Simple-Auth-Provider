---
name: release-notes
description: "Trigger: release notes, releasenotes.txt, ReleaseNotes.txt, changelog update. Update the provider's public release notes from repository evidence while preserving package conventions, brand voice, and existing edits."
license: MIT
metadata:
  author: "UpendoVentures"
  version: "1.0"
---

## Activation Contract

Use for adding or updating `Modules/UpendoDnnSimpleAuthProvider/releasenotes.txt` for a release version.

## Hard Rules

- Release notes are public marketing for Upendo Ventures and are shown to administrators during installation. Follow `docs/development/public-repository.md`.
- Inspect the manifest version, `Properties/AssemblyInfo.cs`, the implementation diff, and the existing release-note style before editing.
- Preserve filename casing, encoding, BOM, line endings, HTML structure, the sponsors and contributors sections, version order, and unrelated working-tree edits.
- Describe user-visible benefits in plain language; do not invent claims or list internal refactors without operational impact.
- Security fixes are described neutrally, without exploit detail, and only once the fix ships.
- Never rewrite historical entries. Replace placeholders only when repository evidence supports the entry.
- Include upgrade, dependency, migration, or "users must request a new code" warnings when they affect administrators.
- Report uncertainty instead of guessing.

## Decision Gates

| Case | Action |
|---|---|
| Current version is clear | Add or update its top release section. |
| Version is unclear | Stop and request the authoritative version. |
| Evidence supports behavior | Write concise Enhancements and Maintenance & Bug Fixes bullets. |
| Evidence is incomplete | Record the gap; do not extrapolate. |

## Execution Steps

1. Read `AGENTS.md` and `docs/development/public-repository.md`.
2. Identify the authoritative version from the manifest and assembly metadata.
3. Inspect the code, SQL, manifest, docs, and diff that belong to that version.
4. Match the existing audience and formatting.
5. Edit only the release-note file.
6. Run `.pi/skills/public-repo-safety/SKILL.md` checks on the new text.

## Output Contract

Report the changed path, the version documented, verification performed, skipped checks, and any unresolved uncertainty. Do not commit, package, publish, or build unless explicitly requested.
