# Localization and accessibility

- Localize every user-facing label, button, help text, validation message, error, and email string through `App_LocalResources/*.resx`.
- Do not hard-code user-facing strings in markup, code-behind, or the email template when localization is supported.
- Use semantic HTML, visible labels, keyboard navigation, visible focus, adequate contrast, accessible validation and status messages (`aria-live` for code-sent and error messages), and meaningful button text.
- Provide `aria-label` and adequate touch targets for icon-only actions.
- Use useful alternative text for meaningful images, including the logo in the email template, and empty alternative text for decorative images.
- Email must remain readable as plain text and in clients that block images.
