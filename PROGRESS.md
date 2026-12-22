# Progress

## Works

- Source is placed under `src/userplugins/vcChatNotifier`; development and production Vencord builds pass.
- TypeScript checking and explicit linting of the plugin file pass.
- Discord DevTools shows the native message-notification predicate applying silent-message, blocked/ignored, and system/message gates before the guild mute and mention checks.
- Vencord PatchHelper finds exactly one target module (`411238`) for `if(S.A.isMuted(l.id))return!1;` and compiles the replacement successfully.
- The target patch is before the guild mute decision. It returns `true` only for the plugin's two cases and otherwise leaves Discord's decision intact.
- Discord is running with Vencord and the plugin appears in settings, but it remains disabled until a restart can load the corrected build.

## Open

- After the current voice call ends, inject/restart Vencord, enable the plugin, and verify its local test notification over a running game.
- Run the voice-channel, priority-person, and exclusion scenarios with a friend or second account.
- Push the verified local commits to the private GitHub repository, then publish tag `v0.1.0` after acceptance. GitHub DNS currently fails in this shell, so the remote state is unverified.

## Next step

Wait until the current Discord voice call has ended, then inject the corrected development build, enable the plugin, and run the local delivery test.
