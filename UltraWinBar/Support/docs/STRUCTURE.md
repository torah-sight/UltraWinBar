# Repository layout

**Languages:** **English** · [עברית](STRUCTURE.he.md) · [Русский](STRUCTURE.ru.md)

The source code keeps at most seven entries in each directory and at most 1000 physical lines in each source file. Git metadata, generated build directories, the documents and their sources (`root-docs`) and the pictures of the website (`*.webp`) are outside this limit. [Back to the README](../../../README.md).

## Directories

- The repository root holds Git configuration, the license, README, version configuration, the shared build props, and the `UltraWinBar` project directory.
- `Shell` contains the application entry point, taskbar window, and dialogs.
- `UI` groups controls and converters by feature.
- `Core` groups settings, desktop integration, input, appearance, and panel logic.
- `Assets/Languages` uses seven numbered groups of at most seven translations. The group number is a source-tree partition, not a locale setting.
- `Assets/Themes` groups the built-in themes (Modern Glass Light and Modern Glass); `Assets/Resources` groups images, calendar data, and compiled effects.
- `Support` contains developer scripts, release packaging, tests, and docs.
- `Shell/Automation` is the automation mode (`UltraWinBar.exe --automation NAME`): a copy of the program that a script drives on a desktop of its own, through a pipe open to the current user only. It keeps its settings and logs in the folder named by `ULTRAWINBAR_DATA_DIR`, has its own mutex, never writes the work area of the session, refuses to start on the desktop the user works on, and draws pictures of its windows itself.
- `Support/screenshots` holds the scripts that make the pictures of the website with that mode: `make_site_shots.py` shoots every language in both color themes of the program, puts the pictures on neon lights and copies them to `site/src/content/shots`. They need Python with Pillow.
- `site` is the website of the program (React, TypeScript, Tailwind, Rsbuild) in English, Hebrew and Russian, published to GitHub Pages at https://torah-sight.github.io/UltraWinBar/. It has its own `package.json`, linters (oxlint, carburetor-lint, tsgo), tests and workflow (`.github/workflows/site.yml`); the limits of seven entries and 1000 lines apply to its code too, and `package-lock.json` is outside the line limit.
- `Support/vendor/ManagedShell` is the vendored ManagedShell source (upstream commit `b4521b2`, release 0.0.358) built as project references; its `README.md` lists every local fix. Vendored code keeps the upstream layout and is exempt from the seven-entry and 1000-line limits so it stays diffable against upstream.

## Native callbacks and tasks

- `Core/Infrastructure/Native` holds the only ways to touch native callbacks: `WinEventHook` (rooted, exception-safe WinEvent hooks), `CallbackGuard`, and `ShellComProxy` (Explorer-hosted COM objects recreated after Explorer restarts).
- `Core/Panels/Tasks` holds task order/assignment/diff helpers plus `TaskModel`: a pure, WPF-free function that computes every registered panel's ordered task list (and TaskOrder/TaskbarAssignments pruning, pin reconciliation) from one snapshot in a single pass, and `TaskModelHost`, the coordinator every `TaskList` panel registers with on load/unregisters on unload (weakly, so a missed unregister still lets a closed panel be collected); it runs one `TaskModel.Compute` pass per dispatcher tick for every live panel - including several panels sharing an edge under multi-monitor mode, chained in registration order - and applies the resulting Settings writes once, outside any panel's view update.
- `Core/Panels/Tasks/DesktopTaskLists.cs` is the per-virtual-desktop payload cache behind instant desktop switches: each desktop keeps its own live payload (a `TaskList`'s `ItemsControl`, created on demand by `UI/Tasks/List/TaskList.Desktops.cs`), so switching desktops only flips visibility instead of clearing and refilling one shared list.

## Tests and build

Tests in `Support/tests/DesktopRules` are split into `Features` (task order, pins and assignments under `Features/Tasks`; `TaskModel` under `Features/TaskModel`), `Platform`, `Native` and `Logging` suites; `Program.cs` only orders them and runs Settings on a scratch file (`ULTRAWINBAR_SETTINGS_PATH`) so a test run can never touch the user's settings. The test program checks the layout limits of the code and loads the grouped resources.

Build outputs live under `Support/BuildTools/artifacts`; test outputs use their own ignored `bin` and `obj` directories. NuGet package versions and the base project version remain unchanged. The installed application still receives flat `Themes`, `Languages`, and `Resources` directories. The project file maps grouped source assets to these runtime paths. Built-in base dictionaries are compiled into the application.

Build and verify from the repository root:

```powershell
dotnet restore UltraWinBar/Support/BuildTools/UltraWinBar.sln -p:TargetFrameworks=net6.0-windows
dotnet build UltraWinBar/Support/BuildTools/UltraWinBar.sln -p:TargetFrameworks=net6.0-windows --no-restore
dotnet run --project UltraWinBar/Support/tests/DesktopRules/DesktopRules.csproj -- --themes
```

## Replacing the installed copy

To rebuild and replace the installed copy for the current user, run `UltraWinBar\Support\BuildTools\scripts\reinstall.cmd` from cmd (options: `-NoBuild`, `-NoReadyToRun`, `-NoStart`, `-DryRun`, `-InstallDir <path>`); it publishes a ReadyToRun build (like the released ones) and backs the old copy up to `%LOCALAPPDATA%\UltraWinBar\DeploymentBackups` first.

## The Licenses workflow

The `Licenses` workflow (`.github/workflows/licenses.yml`) checks the license of every restored package against `.github/licenses/policy.json`: the project is Apache-2.0, so only permissive licenses are listed, and a package that states its license as a file needs that file's SHA-256 pinned in the policy (a new package version with different license text fails until someone reads it and pins it). It starts only when a `.csproj`, `.props`, `.targets` or `packages.lock.json` file, the policy or the script changes in a push to `master` or a pull request, or by hand; `Check-Licenses.ps1 -SelfTest` checks the checker itself before each run.

## The documents

The README and the documents under `UltraWinBar/Support/docs` are written in English, Hebrew and Russian with [polydoc](https://github.com/ktav-lang/polydoc). Do not edit the generated files (`README.md`, `README.he.md`, `README.ru.md`, `CHANGELOG*.md` and the rest): edit the units under `root-docs/<DOCUMENT>/` (at the repository root for the README, in `UltraWinBar/Support/docs/root-docs/` for the others). A unit is a directory with `meta.js` and `body-1.md`; the body holds the text of every language behind `>>>>> lang=en`, `>>>>> lang=he` and `>>>>> lang=ru` lines, so one block, one feature, is translated and kept up to date by itself. A unit stays under 40 lines in each language (polydoc asks for more body parts beyond that).

Build the documents in `UltraWinBar/Support/docs` (Node 24 or later): `npm ci`, then `npm run docs:build` to write them and `npm run docs:check` to verify that the written files match the units. The `Docs` workflow (`.github/workflows/docs.yml`) runs the check on every push and pull request that touches the documents.
