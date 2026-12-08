---
name: dnn-sql-scripts
description: "Trigger: SqlDataProvider, SQL install, uninstall script, schema change, migration, upgrade script, stored procedure. Write symmetric DNN install/uninstall SQL."
license: MIT
metadata:
  author: "UpendoVentures"
  version: "1.0"
---

## Activation Contract

Use when adding or changing tables, procedures, functions, views, constraints, indexes, portal settings, or seed data in `Modules/UpendoDnnSimpleAuthProvider/Providers/DataProviders/SqlDataProvider/`.

## Hard Rules

- Never edit a released versioned script, including `01.00.00.SqlDataProvider`. Schema changes go in a new `NN.NN.NN.SqlDataProvider`.
- Qualify every object as `{databaseOwner}[{objectQualifier}Upendo_Object]`. Keep the `Upendo_` prefix.
- New scripts must be safe to rerun: guard tables with `IF OBJECT_ID(..., N'U') IS NULL`, use `CREATE OR ALTER` for procedures, functions, and views, and guard columns, indexes, and portal setting inserts with existence checks.
- Name constraints `PK_{objectQualifier}...`, `FK_{objectQualifier}...`, and so on.
- Every object and portal setting created in any version must be removed in `Uninstall.SqlDataProvider`, with guards, in dependency-safe order.
- Never put data-destroying statements in install or upgrade scripts without explicit approval. Dropping verification rows forces users to request a new code; say so in the release notes.
- Do not edit the `.dnn` manifest. Propose the exact `<script>` diff and wait for approval.
- Do not bump versions unless the user asks.

## Decision Gates

| Change | Action |
|--------|--------|
| Schema change | New version script; extend the uninstall script |
| Procedure body only | `CREATE OR ALTER` in the new version script |
| New portal setting | Guarded insert in the version script; guarded delete in uninstall |

## Execution Steps

1. Read the existing scripts, the uninstall script, and the `<scripts>` block in the manifest.
2. Write the upgrade script from `assets/install-template.sql`, replacing `prefix_` with `Upendo_`.
3. Update the uninstall script from `assets/uninstall-template.sql` so every new object is covered.
4. Run `compare_sql_install_uninstall` for each install script against the uninstall script. It misses `CREATE OR ALTER`, constraints, and indexes, so also cross-check by hand.
5. Propose the manifest diff: an `Install` entry with `<path>Providers\DataProviders\SqlDataProvider</path>`, `<name>`, and `<version>`.

## Output Contract

Return: the files changed, the objects created and dropped, the symmetry check results (tool and manual), the proposed manifest diff, and anything not verified against SQL Server.

## References

- `assets/install-template.sql`, `assets/uninstall-template.sql`.
- `docs/development/database.md`, `docs/development/installation-upgrade.md`.
