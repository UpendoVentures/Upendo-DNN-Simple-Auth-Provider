# Repository Agent Instructions

## Scope

These instructions apply to work in the Upendo DNN Simple Authentication Provider solution: a public, open-source (MIT) DNN authentication provider maintained by Upendo Ventures. It replaces password sign-in with a short-lived verification code sent by email.

Preserve existing architecture, runtime behavior, data integrity, security, and compatibility. Use repository-relative paths and keep changes narrowly scoped.

## This is a public repository

Everything committed here, including commit messages, pull requests, issues, release notes, and AI-generated summaries, is visible to anyone.

- Never commit secrets, keys, tokens, connection strings, SMTP credentials, real email addresses, customer or client names, private URLs, or machine-specific paths.
- Never reference private Upendo repositories, internal products, internal tooling, or unreleased work.
- Do not describe an unfixed vulnerability in public text. Report it privately to Upendo Ventures and keep public notes neutral until a fix ships.
- Public-facing text represents the Upendo Ventures brand. Follow `docs/development/public-repository.md`.

## Before implementation

- Inspect the affected control, component, data-access code, manifest, SQL scripts, resources, and relevant documentation before changing behavior.
- Read only the focused development documents relevant to the task from `docs/development/`.
- Do not modify generated, packaged, versioned, or unrelated files unless the request requires it.
- Do not upgrade DNN, .NET, packages, frameworks, build tools, or assembly versions without explicit approval.
- Do not guess when a required source, attachment, or specification is unreadable.

## Repository baseline

- Primary solution: `Upendo.DNN.SimpleAuth.sln`.
- Extension: `Modules/UpendoDnnSimpleAuthProvider` (`UpendoVentures.Auth.UpendoDnnSimpleAuthProvider`), a DNN `Auth_System` package targeting .NET Framework 4.8 and WebForms (`Login.ascx`, `Logoff.ascx`, `Settings.ascx`).
- Branches track DNN versions (for example `target/dnn-9` and `target/dnn-10`). Keep the DNN package versions of the current branch.
- `Tools/Upendo.LocalDevelopmentMcp` is a local development MCP server targeting .NET 8. It is not part of the installable package.
- The `.dnn` manifest, SQL scripts, and `Module.build` define what ships. Changes there require approval.

## Focused guidance

Use the project skill `.pi/skills/dnn-development/SKILL.md` to select the relevant documents under `docs/development/`. Do not load every development document for a small, unrelated task.

Task-specific project skills:

| Skill | Use when |
|-------|----------|
| `.pi/skills/dnn-sql-scripts/SKILL.md` | Writing or changing `SqlDataProvider` install, upgrade, or uninstall scripts |
| `.pi/skills/dnn-safe-build/SKILL.md` | Building the module or solution, or calling `run_approved_build` |
| `.pi/skills/release-notes/SKILL.md` | Adding or updating `releasenotes.txt` |
| `.pi/skills/public-repo-safety/SKILL.md` | Before any commit, pull request, issue, README, release note, or other public text |

## Safety and verification

- This is an authentication provider. Treat security and data integrity as higher priorities than modernization or visual polish. Read `docs/development/authentication-security.md` before touching sign-in, verification codes, cryptography, email, or rate limiting.
- Validate authorization, portal scope, input, output encoding, caching, and logging for affected behavior.
- Preserve backward compatibility for existing installations unless a breaking change is explicitly requested.
- Run proportionate checks and state exactly what ran. Never claim a build, test, install, review, commit, package, push, or deployment that did not occur.
- Do not commit, version, publish, package, deploy, or change delivery state unless explicitly requested.
