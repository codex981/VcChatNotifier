# Building the Windows installer

End users should download **VcChatNotifier-Setup.exe** from [Releases](https://github.com/codex981/VcChatNotifier/releases/latest). This directory is for maintainers.

## Reproduce the package

1. On Windows x64 use a clean [Vencord checkout at 69557744](https://github.com/Vendicated/Vencord/tree/69557744dcd57933f60172bb725d8967eb2b1b9f). Place this release in `src\userplugins\vcChatNotifier` as the only userplugin. Keep the official Vencord source unchanged.
2. Install the locked dependencies with `pnpm install --frozen-lockfile` using the Node and pnpm versions in Vencord's package.json. Run `pnpm test:ts` and `pnpm exec oxlint --no-ignore src/userplugins/vcChatNotifier`.
3. From the Vencord folder, run this in PowerShell with Git, Node and pnpm on PATH and the Windows .NET Framework 4.x compiler installed.

```powershell
.\src\userplugins\vcChatNotifier\installer\Build.ps1 -OutputDirectory "$HOME\Documents\VcChatNotifier-release"
```

The script checks the pinned revision, builds the Windows bundle with its source updater disabled, packages only the Discord desktop assets and restores the normal developer build. It embeds [Vencord Installer CLI v1.6.1](https://github.com/Vencord/Installer/releases/tag/v1.6.1) after comparing its SHA-256 to the upstream asset digest. Builds contain timestamps. Compare downloads to the published checksum for that release.

The build script downloads the [official standalone assets](https://github.com/Vendicated/Vencord/releases/tag/devbuild) and enforces the ten pinned hashes. If the upstream devbuild has moved, extract the original `stock-` assets from the matching setup resource, remove their `stock-` prefix and pass the directory as `-StockDirectory`. Do not accept new digests without reviewing the corresponding source. The script checks that every standard plugin is still in the packaged build.

The build runs `--self-test` using the real CLI on disposable files, including a simulated profile, previously installed Vencord, the older package layout, a custom build, plugin removal and full removal. The tests use no Discord account. For an unattended install with the same checks, quit Discord first and run `VcChatNotifier-Setup.exe --install`. There is no unattended full removal.

## Installer language and shutdown

The EXE embeds all eight translations in `Languages.ini`. Windows selects the initial language. Unsupported languages fall back to English. The language picker updates the main window and both confirmation dialogs, including right-to-left layout for Arabic.

The interactive installer requests consent before interrupting a running Discord Stable client. It checks the current Windows session, executable name and expected versioned installation path. It requests a normal close and allows five seconds before forcing verified remaining processes to exit. Setup checks again before calling the CLI. Cancel leaves the client open. The command-line install still requires Discord to be closed manually.

The self-test checks translation coverage, switchable controls, text dimensions and the safe default in both dialogs. It exercises shutdown only on its own disposable child process.

## How profiles are preserved

The upstream CLI can [restart a running Discord process](https://github.com/Vencord/Installer/blob/3942930ef3daecef7aa478e9d5bfa62b1e290e15/installer/relaunch_windows.go). That restart could inherit the build-specific `VENCORD_USER_DATA_DIR` and cause Vencord to look for settings in a different folder. The setup window now waits for Discord to exit. The install code also checks before invoking the CLI. Start Discord from the usual shortcut after setup.

Setup verifies its embedded archive and uses the [official CLI](https://github.com/Vencord/Installer) with a per-build folder and the same development environment variables as [Vencord's build script](https://github.com/Vendicated/Vencord/blob/69557744dcd57933f60172bb725d8967eb2b1b9f/scripts/runInstaller.mjs). It checks the resulting loader path. It never copies, merges or rewrites your profile. If you changed settings under an older separate profile, keep that profile until you have exported anything you need.

- **Install / Update** switches to the packaged build after compatibility checks. A different custom loader is protected. Use the [manual guide](../docs/manual.md) for source builds.
- **Uninstall this plugin** points Discord back at standard Vencord. If no standard installation is available, setup uses the verified standalone copy bundled for offline removal. It leaves the old package files inactive on disk.
- **Restore original Discord** removes the active Vencord loader. A warning asks you to back up your settings and themes first and defaults to Cancel.

The two upstream source archives in the release correspond to Vencord `69557744dcd57933f60172bb725d8967eb2b1b9f` and Vencord Installer `3942930ef3daecef7aa478e9d5bfa62b1e290e15`. The plugin and setup source are available in the same release's GitHub source archive. See each project's included license and third-party notices.
