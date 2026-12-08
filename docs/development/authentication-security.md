# Authentication security

This extension controls who can sign in to a website. A defect here is a site-wide security incident or a site-wide lockout. Read this before changing sign-in, verification codes, cryptography, email, or attempt limiting.

## Invariants

- A user signs in only after presenting the current, unexpired code issued to that user for that portal.
- Codes are single-use. Remove or invalidate a code after successful sign-in.
- Codes expire. Never extend lifetimes or attempt limits without explicit approval; document any change in the release notes.
- Failed attempts are limited and then locked out for a period (currently an hour after repeated failures). Never weaken, bypass, or reset this from client input.
- Compare codes server-side only. Never send a code, its hash, the encrypted packet, or the key to the browser.
- Generate codes, keys, and other security values with `System.Security.Cryptography.RandomNumberGenerator`. Never use `System.Random` for security values.
- Never log codes, encrypted packets, keys, or full email contents. Log the event, the portal, and the user ID only.

## Account enumeration and abuse

- Responses for "unknown user", "unverified user", and "wrong code" should not reveal whether an account exists, beyond what DNN itself already reveals.
- Requesting a code must be rate limited so the form cannot be used to flood a mailbox or the mail server.
- Respect DNN user state: deleted, unauthorized, locked-out, and unapproved users must not be signed in.
- Honor DNN's own security settings (for example registration mode and super user rules) rather than reimplementing them.

## Keys and settings

- Encryption keys are managed through `Data/Cryptography/KeyManager.cs`. Never hard-code a key, derive one from predictable values, commit one, or place one in client-side code.
- Portal settings are written with a unique, stable key prefix. Existing setting names are persisted on live sites; rename only with a migration.
- Changing the encryption or hashing scheme invalidates outstanding codes. That is acceptable only when planned and noted in the release notes.

## Legacy algorithms

`TripleDesEncryption.cs` and other legacy helpers may exist for compatibility. Do not use them for new work. Propose removal separately with an upgrade path.

## Reporting

Report suspected vulnerabilities privately to Upendo Ventures. Do not open a public issue, pull request title, or commit message that describes an unfixed vulnerability. See `public-repository.md`.
