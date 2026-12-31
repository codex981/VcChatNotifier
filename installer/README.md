# Building the Windows installer

End users should download **VcChatNotifier-Setup.exe** from [Releases](https://github.com/codex981/VcChatNotifier/releases/latest). This directory is for maintainers.

## Reproduce the package

1. From the plugin repository, run `gh workflow run compatibility.yml` and find the run with `gh run list --workflow compatibility.yml`. The [Windows workflow](../.github/workflows/compatibility.yml) checks out clean Vencord trees at [39263b0](https://github.com/Vendicated/Vencord/tree/39263b01c71bc93d0c31dab5df4d28dfc99f29aa) and [6955774](https://github.com/Vendicated/Vencord/tree/69557744dcd57933f60172bb725d8967eb2b1b9f). It adds only `index.tsx`, installs locked dependencies, runs type-check and lint, and builds both bundles with the source updater disabled.
2. Wait for both jobs to pass. Download the artifacts from that run with `gh run download RUN_ID -D "$HOME\VcBuild\bundles"`, replacing `RUN_ID` with the run number shown in the ID column. Keep both `vc-<full-commit>` directories and their `build-info.json` files. Use the same plugin source locally.
3. Place the ten [official standalone assets](https://github.com/Vendicated/Vencord/releases/tag/devbuild) for each revision in its own stock folder as shown below. If the upstream release has moved, recover the ten `stock-` entries from the matching release's verified setup resources (`payload.zip` for 39263b0 and `previous.zip` for 6955774 in v0.1.3). Strip the prefix. Never package a personal Vencord directory.
4. On Windows x64 with Git and the .NET Framework 4.x compiler, run the following PowerShell command from the plugin repository.

```powershell
.\installer\Build.ps1 -OutputDirectory "$HOME\VcBuild\release" `
    -BuildDirectory "$HOME\VcBuild\bundles" `
    -StockDirectory "$HOME\VcBuild\stock-39263b0" `
    -PreviousStockDirectory "$HOME\VcBuild\stock-6955774"
```

The packager checks both revisions, the Git blob ID of the plugin entry point, all 20 pinned stock hashes, each standard plugin entry and the userplugin count. It downloads [Vencord Installer CLI v1.6.1](https://github.com/Vencord/Installer/releases/tag/v1.6.1) or accepts a local copy via `-InstallerCli`. The SHA-256 check applies to both. Builds contain timestamps. Publish the checksum of the tested EXE.

The build runs `--self-test` with the real CLI on disposable fixtures. Tests cover external repair, switching versions, preserving the original loader and profile, unknown or mixed revisions, plugin-only removal and full restore. No Discord account is used. For unattended installation, quit Discord first and run `VcChatNotifier-Setup.exe --install`. There is no unattended full removal.

## Automatic compatibility packages

[The scheduled workflow](../.github/workflows/automatic.yml) checks the official Vencord `devbuild` title every three hours and on manual dispatch. It resolves the seven-character build ID to a full commit and skips already published packages. Only the publish job has write access. The Windows build runs with read-only repository access, checks all ten official SHA-256 digests and runs the isolated install, repair and removal cycle before publication. The upstream source archive accompanies each package. The prerelease tag `compat-v1-<revision>` keeps the stable EXE download unchanged.

Setup looks up an exact package for a newer standard installation at startup. It uses the public GitHub release API over HTTPS, checks the asset size and SHA-256 digest, restricts redirects to GitHub hosts and verifies the archive file list, revision headers, installed program files and standard plugins. The package contains only 20 Vencord assets and the license. The installer CLI is embedded and pinned separately. The feed trusts this GitHub repository and its release permissions. The asset digest checks integrity and is not an independent signature.

No GitHub account is needed. GitHub receives ordinary download requests including the public build ID. Setup sends no profile or Discord account data. No service runs in the background. Standard builds 39263b0 and 6955774 remain embedded. A first online install saves the matching plugin-free files for offline removal. A missing package for an existing build leaves the loader unchanged. Retry later if a release is still being tested.

Use `gh workflow run automatic.yml` on main to trigger a check. To test a published feed on disposable files, run `VcChatNotifier-Setup.exe --self-test-online 39263b0`. This treats the revision as unbundled and requires a successful download. The offline `--self-test` checks wrong digests, incorrect revisions, installation, repair and plugin-only removal. Neither test connects to Discord.

The schedule can be delayed, disabled or miss short-lived releases. If upstream changes the release layout, build tools, plugin API or Discord internals, review the failed run and update the workflow or plugin. Avoid publishing an untested substitute.

## Installer language and shutdown

The EXE embeds all eight translations in `Languages.ini`. Windows selects the initial language. Unsupported languages fall back to English. The language picker updates the main window and both confirmation dialogs, including right-to-left layout for Arabic.

The interactive installer requests consent before interrupting a running Discord Stable client. It checks the current Windows session, executable name and expected versioned installation path. It requests a normal close and allows five seconds before forcing verified remaining processes to exit. Setup checks again before calling the CLI. Cancel leaves the client open. The command-line install still requires Discord to be closed manually.

The self-test checks translation coverage, switchable controls, text dimensions and the safe default in both dialogs. It exercises shutdown only on its own disposable child process.

## How profiles are preserved

The upstream CLI can [restart a running Discord process](https://github.com/Vencord/Installer/blob/3942930ef3daecef7aa478e9d5bfa62b1e290e15/installer/relaunch_windows.go). That restart could inherit the build-specific `VENCORD_USER_DATA_DIR` and cause Vencord to look for settings in a different folder. The setup window now waits for Discord to exit. The install code also checks before invoking the CLI. Start Discord from the usual shortcut after setup.

Setup verifies the selected archive and uses the [official CLI](https://github.com/Vencord/Installer) with a per-build folder and the same development environment variables as [Vencord's build script](https://github.com/Vendicated/Vencord/blob/69557744dcd57933f60172bb725d8967eb2b1b9f/scripts/runInstaller.mjs). It checks the resulting loader path. It never copies, merges or rewrites your profile. If you changed settings under an older separate profile, keep that profile until you have exported anything you need.

- **Install / Update** reads the Discord executable version (with the app folder as fallback) and matches Vencord’s patcher and renderer revisions. A clean install checks the current upstream devbuild first and has a bundled 1.15.23 fallback. Existing standard installations use their matching build. Setup checks the standard plugin inventory and rechecks the selected installation before switching the loader. Discord's version is informational. The match indicator verifies Vencord package availability. Live notification behavior needs a separate test. Use the [manual guide](../docs/manual.md) for custom builds.
- **Uninstall this plugin** points Discord back at the original standard Vencord installation. If no standard installation is available, setup uses the verified standalone copy bundled for offline removal. It leaves the old package files inactive on disk.
- **Restore original Discord** removes the active Vencord loader. A warning asks you to back up your settings and themes first and defaults to Cancel.

The three upstream source archives in the release correspond to Vencord `39263b01c71bc93d0c31dab5df4d28dfc99f29aa`, Vencord `69557744dcd57933f60172bb725d8967eb2b1b9f` and Vencord Installer `3942930ef3daecef7aa478e9d5bfa62b1e290e15`. The plugin and setup source are available in the same release's GitHub source archive. See each project's included license and third-party notices.
