# Front-end and UI standards

- The UI is WebForms markup styled by `Module.css` and the site's theme. Prefer DNN form patterns (`dnnForm`, `dnnFormItem`, `dnnPrimaryAction`) and existing theme variables.
- Do not add a CSS framework, icon library, or JavaScript framework without approval. Keep any script small and scoped to the control.
- Scope custom CSS to the module and avoid inline styles, hard-coded fonts, and hard-coded colors.
- The sign-in form must work on desktop, tablet, and mobile, with and without JavaScript where DNN allows it.
- Handle loading, success, error, expired-code, and locked-out states with clear, localized messages. Prevent duplicate submissions of the "send code" action.
- Use visible labels, `autocomplete="one-time-code"` and an appropriate `inputmode` for the code field, and keep the user's entered username when a code fails.
- Follow `localization-accessibility.md` for text and accessibility.
