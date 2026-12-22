# VcChatNotifier

**English** · [العربية](docs/ar.md) · [Español](docs/es.md) · [Français](docs/fr.md) · [Deutsch](docs/de.md) · [Türkçe](docs/tr.md) · [Português (Brasil)](docs/pt-BR.md) · [Русский](docs/ru.md)

**Keep the server muted. Hear from your call and the people you pick.** Get Discord desktop alerts and in-game notifications for new messages in your current voice channel's text chat. Right-click a friend to get their messages from other server channels too.

[![Download for Windows x64](docs/download.svg)](https://github.com/codex981/VcChatNotifier/releases/latest/download/VcChatNotifier-Setup.exe)

[Download setup directly](https://github.com/codex981/VcChatNotifier/releases/latest/download/VcChatNotifier-Setup.exe) · [تحميل المثبّت وقراءة الشرح بالعربية](docs/ar.md) · [All releases and checksums](https://github.com/codex981/VcChatNotifier/releases/latest)

## Install on Windows

Use **Discord Stable for Windows x64**. The installer includes Vencord and VcChatNotifier. You don't need Git, Node.js, pnpm or a terminal.

1. Download **VcChatNotifier-Setup.exe** using the blue button. No GitHub account is required.
2. Finish your call. Right-click Discord by the Windows clock and choose **Quit Discord**. The buttons unlock when Discord has fully closed.
3. Open setup and click **Install**. When it finishes, open Discord normally from Start. Leave the server muted and join a voice channel.

**If your themes disappeared with v0.1.0**, quit Discord from the tray, run this version, choose **Update / repair** (or **Install**) and open Discord normally. The old installer could start Discord with a separate Vencord profile. This release keeps your usual profile. It leaves any separate profiles on disk without merging them.

If you disabled the plugin before, turn it back on under **User Settings → Vencord Settings → Plugins → VcChatNotifier**. Setup protects other custom builds by stopping before replacing them. Use the [manual guide](docs/manual.md) to add this plugin to an existing source build.

This independent Windows installer is unsigned. Only download it from this repository's releases.

## Choose what reaches you

| Setting | What happens when it is on |
| --- | --- |
| Connected voice chat | Follow the call when you switch channels. Stop when you leave. |
| Priority people | Receive alerts from selected people in server channels, even in muted servers. |
| Ignore bots | Skip extra alerts for bots. |
| Skip the chat I'm reading | Stay quiet while you read that chat. Notify when another chat, server, game or browser is in front, or the voice chat panel is closed. |

All four switches start on. **Skip the chat I'm reading** replaces **Only when Discord is unfocused** and keeps its saved value.

- **Add a person** by right-clicking their name and choosing **Add to priority people**. Repeat to remove them, or open the plugin gear, paste one or more numeric IDs and press **Add & save**.
- **Test delivery** by pressing **Test notification in 10 seconds** and switching to your game. The sample stays local. For game banners, enable Discord's Game Overlay and message notifications for a supported game.
- **Check real messages** by asking a friend to write in the muted voice chat without mentioning you. Expect one extra alert in another conversation and none while reading that voice chat. [Full test checklist](docs/manual.md#manual-acceptance-check).

The plugin preserves Discord's normal alerts. It adds none for your own messages, blocked or ignored people, edits, reactions, system messages or `@silent`. Do Not Disturb and Streamer Mode with notifications disabled suppress extra alerts. Discord must deliver the message to your client. Some channels in large or unopened servers may be unavailable.

## Update or remove

Quit Discord from the tray first. Open the latest installer, choose one of the options below, then launch Discord normally.

| Button | Effect |
| --- | --- |
| **Update / repair** | Update this packaged build. Its built-in Vencord updater is disabled. |
| **Uninstall this plugin** | Remove only VcChatNotifier from the active build. Keep Vencord, other standard plugins, settings and themes. |
| **Restore original Discord** | Disconnect Vencord entirely. All plugins, themes and custom CSS become unavailable in Discord. |

> [!WARNING]
> Before a full restore, use **Vencord Settings → Backup & Restore** and keep a separate copy of your local theme files. The installer leaves local data on disk, but recovering all customizations without a backup may be difficult. The confirmation defaults to **No**.

To pause notifications without uninstalling anything, switch off the plugin in **Plugins** and restart when prompted.

[Manual install and troubleshooting](docs/manual.md) · [How setup works](installer/README.md) · [Changelog](CHANGELOG.md) · [GPL-3.0-or-later](LICENSE)

Built with [Vencord](https://github.com/Vendicated/Vencord) and the [official Vencord Installer](https://github.com/Vencord/Installer). This project is independent of Discord and Vencord.
