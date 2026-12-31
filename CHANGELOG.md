# Changelog

## 0.1.4 - 2026-12-31

- Build and publish compatible Windows packages automatically when the scheduled check finds a new official Vencord build.
- Reuse the same setup EXE after a Vencord update. Check GitHub before asking to close Discord and verify the exact package and its stock inventory.
- Keep the pinned installer CLI local. Preserve offline removal, including after an online installation on a clean machine.
- Add localized download, retry and connection messages in all eight languages.

## 0.1.3 - 2026-12-31

- Detect the Discord Stable version and Vencord revision before offering installation. Show the match in all eight languages.
- Fix installation after an external Vencord repair. Match the 180 standard plugins in 1.15.23 (`39263b0`) or the 179 in 1.15.22 (`6955774`) before switching builds.
- Return to the original Vencord installation on plugin-only removal. Reject stale choices, mismatched files and unsupported builds before installing.
- Test both versions on Windows, including repair, reinstall, removal and preservation of fixture files.

## 0.1.2 - 2026-12-22

- Localize setup, status messages and prompts in all eight guide languages, with a picker and Arabic right-to-left layout.
- Highlight full restoration and its backup warning in red. Cancel is the default.
- Offer to close Discord and continue after explicit confirmation, including during updates. Warn about calls, streams, unsaved work and forced exit.
- Test the language switcher and client selection using isolated fixtures.

## 0.1.1 - 2026-12-22

- Require Discord to be fully closed while installing so the official CLI cannot relaunch it with a separate profile. Users start Discord normally afterward.
- Add **Uninstall this plugin**. It returns to the standard Vencord installation or a verified standalone build when none was present.
- Separate the full Discord restore behind a backup warning with No selected by default.
- Refuse to replace other custom builds. Verify the standard plugin inventory, protect themes and preferences, and test upgrading from 0.1.0.
- Update all eight guides for public downloads and the new installer controls.

## 0.1.0 - 2026-12-22

- Ship an unsigned Windows x64 installer for Discord Stable. New installations start with the plugin enabled. Existing choices are preserved.
- Add download, update and removal instructions in English, Arabic, Spanish, French, German, Turkish, Brazilian Portuguese and Russian.
- Include the official Vencord CLI, a prebuilt Windows bundle, SHA-256 checksums and the corresponding upstream source archives in the release.
- Replace "Only when Discord is unfocused" with "Skip the chat I'm reading". Keep the saved switch value. Allow alerts while looking elsewhere in Discord or when the voice chat panel is closed.
- Add step-by-step Windows installation, update and troubleshooting instructions.
- Add connected voice channel chat notifications and priority people.
- Add right-click priority list controls and a local 10-second delivery test.
- Respect Discord's message suppression, DND, Streamer Mode, blocked/ignored users, own messages, bots, and system message filters.
- Fix muted servers by handling the early notification setting gate and returning before the private channel and server branches. Preserve native safety checks.
- Support replies and follow the active voice channel on every incoming message.
- Replace the single text option with a saved list, bulk add, validation, deduplication and individual removal.
- Route the local preview to the overlay text queue or desktop notification constructor, with an in-memory result. No synthetic chat events are dispatched.
