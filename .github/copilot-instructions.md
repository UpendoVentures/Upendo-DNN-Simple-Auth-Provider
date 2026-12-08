# GitHub Copilot repository guidance

Use `AGENTS.md` as the concise repository contract. For DNN-related work, follow `.pi/skills/dnn-development/SKILL.md` and load only the relevant documents under `docs/development/`.

This repository is public and open source. Never suggest or commit secrets, credentials, real email addresses, customer names, private URLs, or machine-specific paths. Public text follows `docs/development/public-repository.md`.

This is an authentication provider. Follow `docs/development/authentication-security.md` for sign-in, verification codes, cryptography, email, and rate limiting.

Match existing architecture, namespaces, data access, portal scope, localization, settings, SQL, packaging, and WebForms conventions. Prefer the smallest complete change and avoid unrelated rewrites or new dependencies.

Validate input and scope server-side, use parameterized SQL, preserve backward compatibility, account for cache and lifecycle impact, and use accessible localized UI patterns.

State exactly what was tested. Never claim unperformed verification. Do not commit, version, publish, package, deploy, or release unless explicitly requested.
