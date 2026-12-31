# Progress

## Verified

- Version 0.1.4 [built and published the first automatic package](https://github.com/codex981/VcChatNotifier/actions/runs/52984178936) for `39263b0`. [A second run](https://github.com/codex981/VcChatNotifier/actions/runs/53010154169) detected the existing package and skipped publication.
- The online fixture forced an unbundled lookup, downloaded the GitHub package and tested install, repair and removal with the network package discarded before removal. The offline fixture rejected a bad digest and the wrong revision.

- Version 0.1.3 passed [Windows type-check, lint and production builds](https://github.com/codex981/VcChatNotifier/actions/runs/52907344907) for both supported Vencord revisions. The resulting bundles contain all 180 or 179 standard plugin entries plus VcChatNotifier.
- The isolated Windows test reproduced an external repair from `6955774` to `39263b0`, then installed, repaired and removed just the plugin. It checked the original loader and every fixture file by hash, including theme and preference files. It also rejected an outdated selection, mixed revisions, an unknown revision and a custom build.

- Version 0.1.2 passed offline checks for eight languages, localized shutdown and full-restore warnings, the default Cancel button, safe process selection and the existing install and removal tests. The process test uses a child of the test executable. No live call or user account is required.

- Version 0.1.1 passed TypeScript, explicit plugin lint and production builds. All 179 standard plugin entries from the pinned Vencord build remain present.
- On Windows, the actual 0.1.1 installer installed the bundle with Discord closed. On normal startup the original theme was visible and VcChatNotifier was enabled in the Plugins page. No additional settings directory was created in the new build.
- The fixture passed fresh install, repeat installation, stock Vencord reuse, standalone fallback, plugin-only removal, legacy upgrade, custom-build protection, theme and preference preservation, and full restore.
- Discord Stable loaded the plugin. Its desktop and game handlers call the same predicate. The old check was in the private-channel branch, after an earlier server suppression gate.
- Patch Helper compiled the four grouped edits in one module and the local preview in one overlay module. The running predicate contained one plugin call and all four replacements matched once on this build. The overlay module can load on demand.
- With Discord minimized and voice connected, the installed decision method accepted a simulated regular chat message and rejected silent, edited and system fixtures.
- The installed test button received a desktop display event. Windows can still hide the banner. No fake message was posted to a channel.
- 45 offline checks using mocked stores and a predicate fixture passed, including bulk add, removal, menu controls, duplicate entries, switching, leaving, muted routing, filters, disabled behavior and preview selection.
- The owner reported all features working after testing the visibility change on the installed source build.
- The Windows installer passed install, repeat install, backup preservation and restore using the pinned official CLI on an isolated fixture. The installer commit passed [GitHub Actions](https://github.com/codex981/VcChatNotifier/actions/runs/51081164722) against latest Vencord.
- 28 offline checks passed for the current decision method. Scenarios include reading the same chat, a closed voice chat panel, a sidebar, another server, a DM and a background window.

## Open

- Versions 0.1.3 and 0.1.4 were tested on isolated fixtures only. No live Discord session was restarted to test this release. The full [manual checklist](docs/manual.md#manual-acceptance-check) has no independent per-case live results.
- Unopened and large servers can only notify when Discord delivers the event. No server-wide subscription or history request is made. Coverage on this account is unverified.

## Next step

Recheck both patch matches when Discord changes the notification modules. Monitor the automated compatibility job for upstream changes. A future revision is supported when its compatibility package passes and publishes.
