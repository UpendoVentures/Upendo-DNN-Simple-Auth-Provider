# Architecture and conventions

- The extension is a DNN authentication provider (`Auth_System` package) built on WebForms. `Login.ascx` derives from `AuthenticationLoginBase`, `Logoff.ascx` handles sign-out, and `Settings.ascx` holds portal configuration through `Utility/UpendoDnnSimpleAuthConfig.cs` (`AuthConfigBase`).
- The authentication type name `Upendo Simple Auth` (`Components/Const.cs`) is persisted by DNN in the manifest, portal settings, and user authentication records. Never rename it, the namespace `UpendoVentures.Auth.UpendoDnnSimpleAuthProvider`, or the assembly name without an approved migration plan.
- Verification codes are stored through `Data/VerificationCodeRepository.cs` (DAL2 `ServiceLocator` repository) in the `Upendo_SimpleAuthVerification` table. Keep data access in the repository; controls must not run SQL directly.
- Cryptography helpers live in `Data/Cryptography/`. Use the existing helpers; do not add a second encryption or hashing implementation.
- Email is composed from `Templates/EmailTemplate.html` and sent through `Components/Email.cs` using DNN's mail services.
- Prefer existing WebForms patterns. Do not introduce MVC, Razor, a SPA framework, an ORM, or a new client library without explicit approval.
- Keep public endpoints and controls narrow, validate and encode user content, and do not expose internal IDs, keys, or configuration.
- Treat `Login.ascx`, `Login.ascx.cs`, and the manifest as high-risk: a defect there can lock every user out of a site.
