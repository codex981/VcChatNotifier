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

## Manual acceptance check

Use a friend or second account to send the messages. Keep Discord's Game Overlay message notifications enabled and leave Discord unfocused while checking delivery.

1. Connect to voice channel A, leave its chat selected in Discord, focus a game, and ask the friend to post in A. Expect one in-game notification.
2. While still connected to A, ask the friend to post in voice channel B. Expect none. Add that friend to priority people and repeat; expect one.
3. In a muted server, ask a priority person and a non-priority person to post in a text channel. Expect one for the priority person and none for the other.
4. Leave A and ask the friend to post there again. Expect none.
5. Check exclusions with messages or states you can safely create: your own message, a blocked/ignored author, an edit, a reaction, a system message, and an `@silent` message should not create a notification. DND and Streamer Mode with notifications off should also suppress it.

6. Disable the plugin and repeat a muted-channel message. Expect Discord's original behavior.

Record each result as pass/fail. The local test button verifies only that the native delivery route can display a notification; it does not verify these routing rules.

## Update

Run `update.ps1` from this repository while Discord is fully quit. It fast-forwards this plugin and Vencord, installs the locked dependencies, rebuilds Vencord, and runs its injector. Review any installer window and complete its prompts.

## Uninstall

1. Disable **VcChatNotifier** in Vencord settings and fully quit Discord.
2. Remove the `src/userplugins/vcChatNotifier` folder.
3. From the Vencord folder, run `pnpm build` and `pnpm inject` to reinstall Vencord without the plugin.

To remove Vencord itself, use `pnpm uninject` from its folder. Plugin settings and priority IDs are stored in Vencord settings and are not part of this repository.
