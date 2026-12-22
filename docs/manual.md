# Manual installation and testing

[Back to the setup download](../README.md) · [Installer source and build notes](../installer/README.md)

Choose this route to keep other custom plugins, work on the code or use your own Vencord checkout. The Windows installer includes VcChatNotifier as its only custom plugin.

## Install on Windows

You need **Discord for Windows** and a GitHub account with access to [this private repository](https://github.com/codex981/VcChatNotifier). Open that link while signed in. If you see **404**, ask the owner for access first.

**Already using a copy of Vencord that you built from source?** Open its folder and skip to step 3. If you used the standard Vencord installer, start at step 1. Back up your settings in **Vencord → Backup & Restore** first.

### 1. Get the tools once

- Install [Git for Windows](https://git-scm.com/download/win) and [Node.js LTS](https://nodejs.org/en/download). Keep the default choices.
- Open **Documents** in File Explorer. Click the address bar at the top, type `cmd` and press **Enter**. A Command Prompt opens in that folder.
- Copy each command below, paste it into that window and press **Enter**. Wait for the prompt to return before the next command. Stop if a command fails.

### 2. Download Vencord

```bat
git clone https://github.com/Vendicated/Vencord.git Vencord
cd Vencord
```

Keep this folder in Documents. Discord loads your custom build from it.

### 3. Add the plugin

If you skipped steps 1 and 2, open the Vencord folder containing **package.json** in File Explorer, type `cmd` in its address bar and press **Enter**.

```bat
git clone https://github.com/codex981/VcChatNotifier.git src\userplugins\vcChatNotifier
```

If a browser opens, sign in to GitHub and return to the command window. In File Explorer, open **Vencord → src → userplugins → vcChatNotifier** and check for **index.tsx**. If you already had that file before this step, use [Update](#update) instead.

### 4. Build and connect it to Discord

Finish your call. Click the **up arrow** by the Windows clock, right-click the Discord icon and choose **Quit Discord**. Closing the window alone can leave Discord running.

The first command installs pnpm. This guide uses the version in the tested Vencord build. If your package.json lists a different number after `pnpm@`, use that number. Skip the first command if you already have the right version.

```bat
npm install --global pnpm@12.15.0
pnpm install --frozen-lockfile
pnpm build
pnpm inject
```

When the installer lists Discord versions, use the arrow keys to select **Discord** for the regular Windows app. Press **Enter**. Wait for **Success** and open Discord if it does not reopen automatically.

### 5. Switch it on

1. Click the gear next to your name. Under **Vencord Settings**, choose **Plugins**.
2. In the middle of the page, use **Search for a plugin…** under **Filters**. The small search box on the left searches Discord settings.
3. Type **VcChatNotifier**. The plugin starts enabled on a fresh install. If its switch is off, turn it on and press **Restart** when prompted.
4. Leave **Skip the chat I'm reading** on in the plugin's gear menu. Close settings, right-click a friend's name and choose **Add to priority people**. You can skip this if you only want voice chat alerts.
5. Keep your server muted. For game banners, check **Game Overlay → Notifications → Messages**. Press **Test notification in 10 seconds** and switch to the game.

### Quick fixes

| What you see | What to do |
| --- | --- |
| A command is not recognized | Reopen Command Prompt from the Vencord folder after installing the tools. |
| The destination folder already exists | Open the existing folder. Do not clone a second copy inside it. |
| No plugin card | Check the file location in step 3 and the search box in step 5. Rebuild from the folder with package.json. |
| Discord updated and Vencord disappeared | Quit Discord from the tray and run `pnpm inject` again from that folder. |
| Discord cannot start after installation | Run `pnpm uninject` from the Vencord folder and choose your Discord installation. |

See the official [installation guide](https://docs.vencord.dev/installing/) and [custom plugin guide](https://docs.vencord.dev/installing/custom-plugins/).

## Test a notification

The preview puts a sample message directly in Discord's overlay text queue when a supported game has focus. Otherwise it uses the desktop notification constructor. It needs no selected channel and creates no chat event. Look below the test button for the result. Windows can hide a banner even after reporting display. This tests delivery only. Real messages go through Discord's own desktop and overlay handlers, including the normal sound, focus and delivery settings.

## Settings

- **Connected voice chat** is on by default. It will bypass server mute and mention-only rules for your current server voice channel's chat.
- **Priority people** is on by default. It will bypass those rules for listed users in server channels.
- **Ignore bots** is on by default. It will leave bot messages alone.
- **Skip the chat I'm reading** is on by default. This was **Only when Discord is unfocused**. The switch keeps its previous value. Leave it on for the following behavior.

| Where you are when someone writes in voice chat A | Extra alert |
| --- | --- |
| Reading A in the focused Discord window | No |
| Watching the call with its text chat closed | Yes |
| Reading a DM, another channel or another server | Yes |
| Playing a game with A still open behind it | Yes |

The same visibility rule applies to priority people. Turning the switch off also allows added alerts while reading the chat.

**To manage priority people**, right-click a user, or paste numeric IDs or mentions into the list and press **Add & save** or Enter. Spaces, commas, Arabic commas and semicolons work. Entries are merged and saved immediately. **Remove** deletes one entry. Usernames are shown when Discord has them cached.

Leave the server muted. The plugin only adds alerts for eligible new messages and replies. It leaves the original decision in place for everyone else, so normal Discord alerts such as mentions may still arrive. Turn off DND and notification suppression in Streamer Mode when testing.

The plugin does not fetch messages. It can only react to messages Discord delivers to the client and passes to its notification decision. Large or unopened servers may not deliver every channel event to the client, so priority people are not guaranteed to notify in channels that Discord has not delivered locally.

## Manual acceptance check

Use a friend or second account to send normal messages without mentions. Keep the server muted. First check the four situations in the table above. Then leave Discord in the background for the following checks.

1. Connect to voice channel A, leave its chat selected in Discord, focus a game, and ask the friend to post in A. Expect one in-game notification.
2. While still connected to A, ask the friend to post in voice channel B. Expect none. Add that friend to priority people and repeat. Expect one.
3. In a muted server, ask a priority person and a non-priority person to post in a text channel. Expect one for the priority person and none for the other.
4. Remove the friend from priority people. Switch from A to B. Only B should alert. Leave B and repeat. Neither channel should alert.
5. Confirm the plugin adds no alerts for your own message, a blocked or ignored author, an edit, a reaction, a system message or an `@silent` message. DND and Streamer Mode with notifications off should also suppress it.
6. Disable the plugin, restart when prompted and repeat a muted-channel message. Expect Discord's original behavior.
7. Save two numeric IDs, close and reopen the settings, remove one and confirm the other stays. Keep personal IDs out of test reports.

Record each result as pass/fail. The local test button verifies only that the native delivery route can display a notification. You still need real incoming messages for these routing rules.

## Update

Quit Discord from the tray first. Open the same Vencord folder as before and type `cmd` in its address bar. For a plugin-only update, run these two commands in order.

```bat
git -C src\userplugins\vcChatNotifier pull --ff-only
pnpm build
```

Reopen Discord after the build finishes. If Discord has removed Vencord during an update, quit it and run `pnpm inject` again. To update both Vencord and the plugin, you can instead run `update.ps1` in the plugin folder. It also installs the locked dependencies and opens the installer.

## Uninstall

1. Disable **VcChatNotifier** in Vencord settings and fully quit Discord.
2. Remove the `src/userplugins/vcChatNotifier` folder.
3. From the Vencord folder, run `pnpm build` and `pnpm inject` to reinstall Vencord without the plugin.

To remove Vencord itself, use `pnpm uninject` from its folder. Plugin settings and priority IDs are stored in Vencord settings and are not part of this repository.
