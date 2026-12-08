---
name: dnn-development
description: Apply this repository's DNN development standards when changing the authentication provider, its controls, data access, SQL, manifests, resources, email template, installation, upgrades, packaging, or related documentation.
---

# DNN development standards

Read `AGENTS.md` first. Then read only the focused documents relevant to the task:

- `docs/development/architecture.md` for structure, controls, data access, or provider behavior.
- `docs/development/authentication-security.md` for sign-in, verification codes, cryptography, email, or attempt limiting.
- `docs/development/dnn-modules.md` for DNN provider registration, settings, or scope.
- `docs/development/database.md` for SQL, schemas, migrations, data correction, or uninstall.
- `docs/development/security.md` for authorization, validation, secrets, logging, or caching.
- `docs/development/frontend.md` for markup, CSS, script, or responsive behavior.
- `docs/development/localization-accessibility.md` for user-facing text, email text, or accessibility.
- `docs/development/installation-upgrade.md` for manifests, packaging, install, upgrade, or uninstall.
- `docs/development/testing.md` before verification.
- `docs/development/delivery.md` and `docs/development/public-repository.md` before final reporting or any public text.

For focused workflows, also load `.pi/skills/dnn-sql-scripts/SKILL.md` (SQL scripts), `.pi/skills/dnn-safe-build/SKILL.md` (any build), `.pi/skills/release-notes/SKILL.md` (release notes), or `.pi/skills/public-repo-safety/SKILL.md` (commits, pull requests, issues, public docs).

Do not load every document for a small unrelated task. Preserve established architecture, keep changes narrow, and do not edit generated assets directly.
