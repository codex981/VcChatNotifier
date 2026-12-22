# Progress

## Verified

- Production and development builds, TypeScript and explicit plugin lint pass. The private GitHub workflow passed on the first routing fix.
- Discord Stable loaded the plugin. Its desktop and game handlers call the same predicate. The old check was in the private-channel branch, after an earlier server suppression gate.
- Patch Helper compiled the four grouped edits in one module and the local preview in one overlay module. The running predicate contained one plugin call and all four replacements matched once on this build. The overlay module can load on demand.
- With Discord minimized and voice connected, the installed decision method accepted a simulated regular chat message and rejected silent, edited and system fixtures.
- The installed test button received a desktop display event. Windows can still hide the banner. No fake message was posted to a channel.
- 45 offline checks using mocked stores and a predicate fixture passed, including bulk add, removal, menu controls, duplicate entries, switching, leaving, muted routing, filters, disabled behavior and preview selection.
- The owner reported all features working after testing the visibility change on the installed source build.
- The Windows installer passed install, repeat install, backup preservation and restore using the pinned official CLI on an isolated fixture. The installer commit passed [GitHub Actions](https://github.com/codex981/VcChatNotifier/actions/runs/51081164722) against latest Vencord.
- 28 offline checks passed for the current decision method. Scenarios include reading the same chat, a closed voice chat panel, a sidebar, another server, a DM and a background window.

## Open

- Setup has not been run against a separate live Discord installation. The owner confirmed their source build. The full [manual checklist](docs/manual.md#manual-acceptance-check) has no independent per-case live results.
- Unopened and large servers can only notify when Discord delivers the event. No server-wide subscription or history request is made. Coverage on this account is unverified.

## Next step

Test the packaged installer on a clean Windows x64 Discord Stable installation. Recheck both patch matches when Discord changes the notification modules.
