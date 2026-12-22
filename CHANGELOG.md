# Changelog

## 0.1.0 - Unreleased

- Replace "Only when Discord is unfocused" with "Skip the chat I'm reading". Keep the saved switch value. Allow alerts while looking elsewhere in Discord or when the voice chat panel is closed.
- Add step-by-step Windows installation, update and troubleshooting instructions.
- Add connected voice channel chat notifications and priority people.
- Add right-click priority list controls and a local 10-second delivery test.
- Respect Discord's message suppression, DND, Streamer Mode, blocked/ignored users, own messages, bots, and system message filters.
- Fix muted servers by handling the early notification setting gate and returning before the private channel and server branches. Preserve native safety checks.
- Support replies and follow the active voice channel on every incoming message.
- Replace the single text option with a saved list, bulk add, validation, deduplication and individual removal.
- Route the local preview to the overlay text queue or desktop notification constructor, with an in-memory result. No synthetic chat events are dispatched.
