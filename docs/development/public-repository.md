# Public repository, security disclosure, and brand

This repository is public on GitHub and published under the MIT license by Upendo Ventures. Code, history, issues, pull requests, and release notes are read by DNN site owners, developers, prospective clients, and attackers.

## What never goes in the repository

- Secrets: keys, tokens, passwords, connection strings, SMTP credentials, license keys, certificates.
- Personal or client data: real email addresses (other than published Upendo contact addresses), customer or client names, site URLs that are not public, screenshots with real data.
- Private context: names or paths of private repositories, internal products, internal tooling, internal tickets, unreleased plans, pricing.
- Machine context: absolute local paths, user names, local AI tool state (`.atl/`, `.codegraph/`, `odd/`, `.claude/settings.local.json`, `.mcp-build/`).

Use neutral placeholders such as `user@example.com` and `https://www.example.com` in samples and tests.

## Security disclosure

- Never describe an unfixed vulnerability in a public issue, pull request, commit message, branch name, or release note.
- Report vulnerabilities privately to Upendo Ventures (GitHub private vulnerability reporting or `solutions@upendoventures.com`).
- When a fix ships, describe it in release notes in plain terms ("Strengthened verification code handling") without an exploit recipe. Credit reporters only with their permission.
- If a secret is ever committed, treat it as compromised: rotate it first, then clean history with the maintainers. Deleting the file in a later commit is not enough.

## Brand and marketing voice

Public text is marketing for Upendo Ventures and its open-source work.

- Write for DNN site owners and administrators first, developers second. Lead with the benefit ("Users sign in with a code sent to their email; no passwords to forget").
- Be warm, confident, accurate, and concise. Keep the friendly tone of the existing README; do not overpromise ("unhackable", "100% secure").
- Use consistent names: "Upendo Ventures", "DNN" (not "DotNetNuke" in new text), "Upendo DNN Simple Authentication Provider".
- Keep existing sponsor, support, and contribution links intact and working.
- Use correct spelling and grammar; public typos reflect on the brand.
- Never disparage other extensions, vendors, or community members.
