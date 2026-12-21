# VcChatNotifier

VcChatNotifier routes eligible server messages through Discord's existing desktop notification decision. It covers chat in the server voice channel you are connected to and messages from your priority people. Discord's own desktop/Game Overlay delivery remains responsible for showing the notification in a game.

## Install

1. Install and build Vencord from its [official instructions](https://docs.vencord.dev/installing/).
2. Clone this repository into `Vencord/src/userplugins/vcChatNotifier`.
3. Fully quit Discord from the system tray.
4. From the Vencord folder, run `pnpm install --frozen-lockfile`, `pnpm build`, and `pnpm inject`.
5. Start Discord, open Vencord settings, enable **VcChatNotifier**, and leave **Game Overlay > Notifications > Messages** enabled.
6. Use **Test notification in 10 seconds**, then switch focus to a game before the timer ends.

The test creates a local synthetic message in the currently selected server channel (or your connected voice channel). It is not sent to Discord's servers and is removed from the local message store after a few seconds.

## Settings

- **Connected voice chat** (on): bypass server mute and mention-only rules for your current server voice channel's chat.
- **Priority people** (on): bypass those rules for listed users in server channels.
- **Ignore bots** (on): leave bot messages alone.
- **Only when Discord is unfocused** (on): avoid notifications while Discord has focus.
- **Priority people (user IDs)**: comma or space separated IDs; right-click a user to add or remove them.

The plugin does not fetch messages. It can only react to messages Discord delivers to the client and passes to its notification decision. Large or unopened servers may not deliver every channel event to the client, so priority people are not guaranteed to notify in channels that Discord has not delivered locally.

## Update

Run `update.ps1` from this repository while Discord is fully quit. It fast-forwards this plugin and Vencord, installs the locked dependencies, rebuilds Vencord, and runs its injector. Review any installer window and complete its prompts.

## Uninstall

1. Disable **VcChatNotifier** in Vencord settings and fully quit Discord.
2. Remove the `src/userplugins/vcChatNotifier` folder.
3. From the Vencord folder, run `pnpm build` and `pnpm inject` to reinstall Vencord without the plugin.

To remove Vencord itself, use `pnpm uninject` from its folder. Plugin settings and priority IDs are stored in Vencord settings and are not part of this repository.
