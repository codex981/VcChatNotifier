# Progress

## Works

- Source is placed under `src/userplugins/vcChatNotifier` and included in a successful Vencord development build.
- TypeScript checking and explicit linting of the plugin file pass.
- Discord DevTools shows the native message-notification predicate applying silent-message, blocked/ignored, and system/message gates before the guild mute and mention checks.
- A targeted patch is prepared at the guild mute check. It returns `true` only for the plugin's two cases and otherwise leaves Discord's decision intact.

## Open

- Verify the patch's exact module and match count with Vencord PatchHelper in the installed development build.
- Install/restart Vencord, enable the plugin, and verify its local test notification over a running game.
- Run the voice-channel, priority-person, and exclusion scenarios with a friend or second account.
- Create and push the private GitHub repository, then publish tag `v0.1.0` after acceptance.

## Next step

Wait until the current Discord voice call has ended, then inject the development build and perform the PatchHelper check before enabling the plugin.
