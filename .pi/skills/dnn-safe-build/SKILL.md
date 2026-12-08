---
name: dnn-safe-build
description: "Trigger: build, compile, msbuild, verify build, run_approved_build, Module.build, WebsitePath. Build the DNN authentication provider without deploying into Website/."
license: MIT
metadata:
  author: "UpendoVentures"
  version: "1.0"
---

## Activation Contract

Use before building the module or the solution in this repository, and before calling `run_approved_build`.

## Hard Rules

- Never deploy. A build that writes into `Website/` (bin, DesktopModules, Install) counts as a deployment.
- `Modules/UpendoDnnSimpleAuthProvider/Module.build` defaults `WebsitePath` to `..\..\Website`. Debug copies files into it; every configuration copies the assembly into `Website\bin`; Release also packages into `Website\Install\Module`.
- Always pass `/p:WebsitePath=<scratch>` to MSBuild. Use a scratch folder outside the repository, or the gitignored `..\..\.mcp-build\Website` (relative to the project).
- In Git Bash, prefix MSBuild with `MSYS_NO_PATHCONV=1`, or the `/p:` switches get rewritten into paths.
- Never build Release unless the user explicitly asks for packaging. Release runs `SetVersion`, which can rewrite `.dnn` and `AssemblyInfo.cs` version fields; check `git diff` afterwards.
- `run_approved_build` msbuild entries redirect `WebsitePath` to `.mcp-build` but build Release, so use them only for package verification. `local-development-mcp` is always safe.
- Report exactly what ran, the configuration, and the result. Never claim a build that did not run.
- Pass these rules to every subagent that builds.

## Decision Gates

| Target | Command |
|--------|---------|
| The provider | `msbuild Modules/UpendoDnnSimpleAuthProvider/UpendoVentures.Auth.UpendoDnnSimpleAuthProvider.csproj /restore /p:Configuration=Debug -p:WebsitePath=<scratch>` |
| Whole solution | `msbuild Upendo.DNN.SimpleAuth.sln /restore /m /p:Configuration=Debug -p:WebsitePath=<scratch>` |
| LocalDevelopmentMcp | `dotnet build Tools/Upendo.LocalDevelopmentMcp/Upendo.LocalDevelopmentMcp.csproj` or approved build `local-development-mcp` |

## Execution Steps

1. Pick the narrowest target that proves the change.
2. Resolve the scratch folder and confirm it is outside `Website/`.
3. Run the command from the table, in the background if it may take over 2 minutes.
4. Afterwards, confirm `Website/` has no new or modified files (check timestamps; `Website/` is gitignored).
5. Report the outcome.

## Output Contract

Return: the command run, the configuration, the `WebsitePath` used, pass/fail with the first errors, and confirmation that `Website/` was not touched.

## References

- `Modules/UpendoDnnSimpleAuthProvider/Module.build`: copy and package targets.
- `Build/ModulePackage.targets`: `PackageModule` and `SetVersion`.
- `.upendo-mcp.json`: approved build catalog.
- `docs/development/testing.md`, `docs/development/delivery.md`.
