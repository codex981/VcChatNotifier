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

The compiler uses the C# source, the generated payload digest and the ZIP resource to create one executable. The build runs `--self-test` against disposable files in its own output directory. It checks installation, repeat installation, original file preservation and restoration using the same CLI as normal setup. No Discord account or running client is needed.

## What setup changes

The user chooses Install or Update. Setup verifies its embedded archive, writes the prebuilt assets under `%LOCALAPPDATA%\VcChatNotifier\<build>\dist` and calls the official installer with the specific Discord Stable folder, `VENCORD_DEV_INSTALL=1` and a child-only `VENCORD_USER_DATA_DIR`. These match [Vencord's local installation method](https://github.com/Vendicated/Vencord/blob/69557744dcd57933f60172bb725d8967eb2b1b9f/scripts/runInstaller.mjs). The upstream CLI may check for its own updates, switch the launcher to the classic app and restart a running Discord. This custom distribution is independent of Vencord.

The plugin uses Vencord's default activation for new users. Setup never writes Discord account settings, Vencord preferences or priority IDs. Re-running setup offers **Restore original Discord** only for this distribution. It removes the loader using the official CLI. Files under the build folder and previous Vencord installations remain on disk. To resume a previous custom build, run its own installer.

The two upstream source archives in the release correspond to Vencord `69557744dcd57933f60172bb725d8967eb2b1b9f` and Vencord Installer `3942930ef3daecef7aa478e9d5bfa62b1e290e15`. The plugin and setup source are available in the same release's GitHub source archive. See each project's included license and third-party notices.
