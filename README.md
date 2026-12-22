# VcChatNotifier

**English** · [العربية](docs/ar.md) · [Español](docs/es.md) · [Français](docs/fr.md) · [Deutsch](docs/de.md) · [Türkçe](docs/tr.md) · [Português (Brasil)](docs/pt-BR.md) · [Русский](docs/ru.md)

**Keep the server muted. Hear from your call and the people you pick.** Get Discord desktop alerts and in-game notifications for new messages in your current voice channel's text chat. Right-click a friend to get their messages from other server channels too.

[![Download for Windows x64](docs/download.svg)](https://github.com/codex981/VcChatNotifier/releases/latest/download/VcChatNotifier-Setup.exe)

[Download setup directly](https://github.com/codex981/VcChatNotifier/releases/latest/download/VcChatNotifier-Setup.exe) · [تحميل المثبّت وقراءة الشرح بالعربية](docs/ar.md) · [All releases and checksums](https://github.com/codex981/VcChatNotifier/releases/latest)

## Install on Windows

Use **Discord Stable for Windows x64**. The installer includes Vencord and VcChatNotifier. You don't need Git, Node.js, pnpm or a terminal.

1. Finish your call. Click the blue download button and open **VcChatNotifier-Setup.exe**.
2. Click **Install**. The official Vencord installer restarts Discord if it is running. Otherwise, open Discord when setup finishes.
3. Join a voice channel. Keep the server muted and switch to a different chat or game. You are ready to receive alerts.

**Already use a custom build?** Setup switches Discord to the bundled build. Other custom plugins won't load in it. [Install from source](docs/manual.md) to keep them. Your existing Vencord preferences are preserved, including a previous decision to turn this plugin off. To turn it back on, open **User Settings → Vencord Settings → Plugins**, search for **VcChatNotifier** and enable it.

This is an independent, unsigned Windows installer. Only download it from this repository's releases. A **404** usually means you need to sign in with an account that has access to this private repository.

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

- **Update or repair** by downloading the latest setup and opening it again. This build uses installer updates. The built-in Vencord updater is off.
- **Disable only this plugin** in Vencord's Plugins page. Restart Discord if prompted.
- **Restore original Discord** by opening setup again and choosing that option. This removes the active Vencord loader. To return to another Vencord build, run that build's installer. Setup leaves local settings and build files in place.

[Manual install and troubleshooting](docs/manual.md) · [How setup works](installer/README.md) · [Changelog](CHANGELOG.md) · [GPL-3.0-or-later](LICENSE)

Built with [Vencord](https://github.com/Vendicated/Vencord) and the [official Vencord Installer](https://github.com/Vencord/Installer). This project is independent of Discord and Vencord.
