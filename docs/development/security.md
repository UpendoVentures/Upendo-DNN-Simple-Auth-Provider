# Security, validation, logging, and caching

- Read `authentication-security.md` for anything in the sign-in flow.
- Enforce authorization server-side through established DNN administrator, super user, and portal permission patterns. Only administrators may change provider settings.
- Validate request context and all user-controlled values on the server, including usernames, email addresses, and codes (length, character set, and format).
- Encode output by default; render trusted HTML only when intentionally sanitized or controlled. The email template must encode user-supplied values.
- Never expose stack traces, SQL, connection details, secrets, physical paths, or internal implementation details to users.
- Do not store secrets in client-side code or place portal-specific configuration in `web.config`.
- Log useful operational context without logging secrets, codes, passwords, full tokens, or unnecessary personal data.
- Use scoped cache keys that include the portal, and invalidate targeted caches immediately after writes.
- Preserve data and behavior when uncertain; migrations and data rewrites require explicit safety analysis.
