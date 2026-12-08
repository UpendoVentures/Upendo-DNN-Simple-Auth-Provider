# Installation, upgrade, packaging, and uninstall

- The manifest (`UpendoDnnSimpleAuthProvider.dnn`, plus `_Symbols.dnn`) must list every assembly, SQL script in version order, control, resource, template, and image the package needs.
- Do not change versions, package metadata, or assembly versions unless requested. Release builds run `SetVersion`, which can rewrite them; check `git diff` after any Release build.
- Upgrade logic must be idempotent, preserve user data and settings, and support upgrading from every previously released version.
- Installing must never lock existing users out. Existing sign-in methods must keep working until an administrator enables this provider.
- Review install and uninstall together. Uninstall removes this extension's table and portal settings without touching DNN core data or other providers.
- Do not edit manifests without approval. Propose the exact diff and wait.
