---
name: public-repo-safety
description: "Trigger: commit, pull request, PR description, issue, README, release notes, documentation, public text, push. Check that anything entering this public repository is free of secrets and private context, discloses security issues responsibly, and matches the Upendo Ventures brand."
license: MIT
metadata:
  author: "UpendoVentures"
  version: "1.0"
---

## Activation Contract

Use before writing or proposing any commit, commit message, branch name, pull request, issue, README, release note, documentation, or code comment in this public repository.

## Hard Rules

- Follow `docs/development/public-repository.md`.
- No secrets, keys, tokens, passwords, connection strings, or SMTP credentials.
- No real personal data: email addresses (except published Upendo contact addresses), customer or client names, non-public site URLs.
- No private context: private repository names, internal products or tooling, internal tickets, unreleased plans, pricing.
- No machine context: absolute local paths, user names, or local AI tool state files.
- No public description of an unfixed vulnerability, in any text, including branch names and commit messages.
- Public prose is warm, accurate, concise, benefit-first, and correctly spelled. No overpromising.
- Never push, publish, or open public items unless the user explicitly asks.

## Execution Steps

1. List the files and text that will become public (`git diff --cached --name-only`, the PR body, the issue body).
2. Run the `scan_repository_secrets` MCP tool when available; otherwise search the diff for key-like strings, `password`, `secret`, `token`, `connectionString`, `@` addresses, `C:\Users`, and private repository names.
3. Confirm no gitignored AI state (`.atl/`, `.codegraph/`, `odd/`, `.mcp-build/`, `.claude/settings.local.json`) is staged.
4. Read public prose once as a DNN site owner would: clear benefit, no jargon, no exploit detail, brand names correct.
5. Fix findings or report them; do not proceed while a secret or vulnerability detail remains.

## Output Contract

Return: what was checked, every finding with its file and line, what was fixed, and any decision the user must make. If a secret was found in history, say it must be rotated.
