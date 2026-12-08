# Testing and verification

Run only checks applicable to the change, and state exactly what was performed. There is no automated test project for the extension yet; most verification is a build plus manual checks in a local DNN test site.

Review or test as applicable:

- Build: the module in Debug with a redirected `WebsitePath` (see `.pi/skills/dnn-safe-build/SKILL.md`).
- Fresh install, enabling the provider, initial render of the login control, settings, SQL objects, and resources.
- Upgrade from the prior released version, repeat upgrade, and preservation of settings.
- Sign-in: request code, correct code, wrong code, expired code, reused code, repeated failures and lockout, lockout expiry.
- Users: unknown, unapproved, locked-out, deleted, super user, and multiple portals.
- Email: delivery, template rendering, localized text, and behavior when SMTP fails.
- Desktop, mobile, keyboard-only use, focus, and screen-reader labels.
- Uninstall removes all owned objects and settings without dependency-order failures.

Never claim a build, test, installation, runtime check, review, or deployment succeeded unless it actually ran and completed.
