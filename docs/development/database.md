# Database and data integrity

- Keep the established `Upendo_` object prefix (for example `Upendo_SimpleAuthVerification`). Do not normalize prefixes.
- Use `{databaseOwner}[{objectQualifier}...]` in packaged SQL.
- Use parameterized SQL and the established DAL2 repository. Do not introduce Entity Framework or Dapper without approval.
- Released scripts are immutable. Schema changes go in a new `NN.NN.NN.SqlDataProvider` registered in the manifest.
- New scripts must be safe to rerun: check existence, create objects in dependency order, and never drop user data in install or upgrade scripts without explicit approval.
- Data corrections should use transactions where appropriate, avoid duplicate inserts and silent overwrites, and report affected counts.
- Design for portal scope, nullability, indexes, and uninstallability. Verification data is short-lived; plan for cleanup of expired rows.
- Review install, upgrade, and uninstall SQL together. Remove only objects and portal settings owned by this extension, in dependency-safe order.
