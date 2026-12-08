# DNN authentication provider conventions

- Register the provider through the manifest `authenticationService` component. Its `type`, `settingsControlSrc`, `loginControlSrc`, and `logoffControlSrc` are persisted by DNN; change them only with approval.
- `Login.ascx.cs` uses `AuthenticationLoginBase` and must raise DNN's `OnUserAuthenticated` flow rather than signing users in manually, so DNN's own checks, events, and logging still run.
- Respect `Enabled` from the provider configuration and portal context. A disabled provider must not authenticate anyone.
- Store settings at the correct scope (portal unless explicitly host-wide). Centralize reads and writes in the config class, parse safely, clear the relevant cache, and confirm the new value is reflected.
- Use `Settings.ascx` for configuration. Explain each setting's effect, validate fields, and show clear feedback.
- Validate required values, types, ranges, and email addresses on the server. Never trust submitted IDs or client-side checks.
- Never use `GET` for state-changing operations; use the WebForms postback with DNN's anti-forgery support.
- Keep the DNN version of the current branch. Do not mix DNN 9 and DNN 10 APIs in one branch.
