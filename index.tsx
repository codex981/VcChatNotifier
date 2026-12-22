/*
 * Vencord, a Discord client mod
 * Copyright (c) 2026 VcChatNotifier
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

import { NavContextMenuPatchCallback } from "@api/ContextMenu";
import { definePluginSettings } from "@api/Settings";
import { Button } from "@components/Button";
import { Devs } from "@utils/constants";
import definePlugin, { OptionType } from "@utils/types";
import type { MessageJSON, User } from "@vencord/discord-types";
import { MessageFlags, MessageType } from "@vencord/discord-types/enums";
import {
    ChannelStore,
    FluxDispatcher,
    Menu,
    PresenceStore,
    RelationshipStore,
    SelectedChannelStore,
    showToast,
    StreamerModeStore,
    UserStore,
    VoiceStateStore,
    WindowStore
} from "@webpack/common";

interface UserContextProps {
    user?: User;
}

const settings = definePluginSettings({
    connectedVoiceChat: {
        type: OptionType.BOOLEAN,
        description: "Notify for messages in the server voice channel you are currently connected to.",
        default: true
    },
    priorityPeople: {
        type: OptionType.BOOLEAN,
        description: "Notify for messages from priority people in any server channel.",
        default: true
    },
    ignoreBots: {
        type: OptionType.BOOLEAN,
        description: "Do not add notifications for messages from bots.",
        default: true
    },
    onlyWhenDiscordUnfocused: {
        type: OptionType.BOOLEAN,
        description: "Only add notifications while Discord is not focused.",
        default: true
    },
    priorityUserIds: {
        type: OptionType.STRING,
        displayName: "Priority people (user IDs)",
        description: "Comma or space separated Discord user IDs. Right-click a user to add or remove them.",
        default: ""
    }
});

const localTestMessageIds = new Set<string>();
let pendingTestTimer: ReturnType<typeof setTimeout> | undefined;
let cleanupTestTimer: ReturnType<typeof setTimeout> | undefined;
let pendingTestMessage: { channelId: string; id: string; } | undefined;

function getPriorityUserIds() {
    return new Set(
        settings.store.priorityUserIds
            .split(/[\s,]+/)
            .filter(id => /^\d{17,20}$/.test(id))
    );
}

function togglePriorityUser(userId: string) {
    const ids = getPriorityUserIds();
    if (ids.has(userId)) ids.delete(userId);
    else ids.add(userId);
    settings.store.priorityUserIds = [...ids].sort().join(", ");
}

const userContextMenu: NavContextMenuPatchCallback = (children, props: UserContextProps) => {
    const { user } = props;
    if (!user || user.id === UserStore.getCurrentUser().id) return;

    const isPriority = getPriorityUserIds().has(user.id);
    children.push(
        <Menu.MenuItem
            id="vc-chat-notifier-toggle-priority"
            label={isPriority ? "Remove from VcChatNotifier priority people" : "Add to VcChatNotifier priority people"}
            action={() => togglePriorityUser(user.id)}
        />
    );
};

function showNotice(text: string, variant: "critical" | "success" = "success") {
    try {
        showToast({ text, variant });
    } catch {
        // Notification UI is optional; the plugin must stay safe if it is unavailable.
    }
}

function makeTestMessageId() {
    const discordEpoch = 1_420_070_400_000n;
    const sequence = BigInt(Math.floor(Math.random() * 2 ** 22));
    return (((BigInt(Date.now()) - discordEpoch) << 22n) | sequence).toString();
}

function queueTestNotification() {
    try {
        if (pendingTestTimer) clearTimeout(pendingTestTimer);
        if (cleanupTestTimer) clearTimeout(cleanupTestTimer);
        removeTestMessage();
        pendingTestTimer = setTimeout(() => {
            pendingTestTimer = undefined;
            dispatchTestMessage();
        }, 10_000);
        showNotice("Local test queued. Switch to your game before it fires.");
    } catch {
        showNotice("Could not schedule the local test notification.", "critical");
    }
}

function dispatchTestMessage() {
    try {
        const currentUser = UserStore.getCurrentUser();
        const voiceChannelId = VoiceStateStore.getVoiceStateForUser(currentUser.id)?.channelId;
        const selectedChannelId = SelectedChannelStore.getChannelId();
        const selectedChannel = selectedChannelId ? ChannelStore.getChannel(selectedChannelId) : undefined;
        const channelId = selectedChannel?.guild_id ? selectedChannelId : voiceChannelId;
        const channel = channelId ? ChannelStore.getChannel(channelId) : undefined;

        if (!channel || !channel.guild_id) {
            showNotice("Open a server channel or connect to a server voice channel to run the local delivery test.", "critical");
            return;
        }

        if (PresenceStore.getStatus(currentUser.id) === "dnd" || (StreamerModeStore.enabled && StreamerModeStore.disableNotifications)) {
            showNotice("Discord status or Streamer Mode is suppressing notifications.", "critical");
            return;
        }

        if (settings.store.onlyWhenDiscordUnfocused && WindowStore.isFocused()) {
            showNotice("Discord is still focused. Switch to your game before the test fires.", "critical");
            return;
        }

        const id = makeTestMessageId();
        const author = {
            ...currentUser.toJS(),
            username: "VcChatNotifier Test"
        } as MessageJSON["author"];
        const message: MessageJSON = {
            attachments: [],
            author,
            channel_id: channel.id,
            components: [],
            content: "VcChatNotifier local test notification",
            edited_timestamp: "",
            embeds: [],
            flags: 0 as MessageFlags,
            guild_id: channel.guild_id,
            id,
            loggingName: null,
            member: undefined,
            mention_everyone: false,
            mention_roles: [],
            mentions: [],
            message_reference: undefined,
            nonce: undefined,
            pinned: false,
            referenced_message: undefined,
            state: "SENT",
            timestamp: new Date().toISOString(),
            tts: false,
            type: MessageType.DEFAULT
        };

        localTestMessageIds.add(id);
        pendingTestMessage = { channelId: channel.id, id };
        FluxDispatcher.dispatch({ type: "MESSAGE_CREATE", message, optimistic: false });

        if (cleanupTestTimer) clearTimeout(cleanupTestTimer);
        cleanupTestTimer = setTimeout(() => removeTestMessage(), 8_000);
    } catch {
        removeTestMessage();
        showNotice("The local test could not use Discord's notification path.", "critical");
    }
}

function removeTestMessage() {
    const pending = pendingTestMessage;
    pendingTestMessage = undefined;
    cleanupTestTimer = undefined;
    if (!pending) return;

    try {
        FluxDispatcher.dispatch({ type: "MESSAGE_DELETE", channelId: pending.channelId, id: pending.id });
    } catch {
        // The synthetic message is local only; cleanup failure must not break Discord.
    } finally {
        localTestMessageIds.delete(pending.id);
    }
}

export default definePlugin({
    name: "VcChatNotifier",
    description: "Routes connected voice channel chat and priority people through Discord's own message notification decision.",
    authors: [Devs.Ven],
    tags: ["Notifications", "Voice"],
    settings,

    patches: [
        {
            find: "if(S.A.isMuted(l.id))return!1;",
            replacement: {
                match: /if\((\i\.\i\.isMuted)\((\i)\.id\)\)return!1;/,
                replace: "if($self.shouldForceNotification(arguments[0],arguments[1]))return!0;if($1($2.id))return!1;"
            }
        }
    ],

    contextMenus: {
        "user-context": userContextMenu
    },

    settingsAboutComponent: () => (
        <Button onClick={queueTestNotification}>
            Test notification in 10 seconds
        </Button>
    ),

    shouldForceNotification(message: MessageJSON, channelId: string) {
        try {
            const currentUser = UserStore.getCurrentUser();
            const channel = ChannelStore.getChannel(channelId);
            const authorId = message.author?.id;
            const isLocalTest = localTestMessageIds.has(message.id);
            if (!channel || !authorId || (!isLocalTest && authorId === currentUser.id)) return false;
            if (settings.store.ignoreBots && UserStore.getUser(authorId)?.bot) return false;
            if (message.type !== MessageType.DEFAULT) return false;
            if (message.edited_timestamp) return false;
            if ((message.flags & MessageFlags.SUPPRESS_NOTIFICATIONS) !== 0) return false;
            if (RelationshipStore.isBlockedOrIgnored(authorId)) return false;
            if (PresenceStore.getStatus(currentUser.id) === "dnd") return false;
            if (StreamerModeStore.enabled && StreamerModeStore.disableNotifications) return false;
            if (settings.store.onlyWhenDiscordUnfocused && WindowStore.isFocused()) return false;

            if (isLocalTest) return channel.guild_id != null;

            const isPriorityPerson = settings.store.priorityPeople && getPriorityUserIds().has(authorId);
            const voiceChannelId = VoiceStateStore.getVoiceStateForUser(currentUser.id)?.channelId;
            const isConnectedVoiceChat = settings.store.connectedVoiceChat
                && channel.isGuildVocal()
                && voiceChannelId === channel.id;

            return channel.guild_id != null && (isPriorityPerson || isConnectedVoiceChat);
        } catch {
            return false;
        }
    },

    stop() {
        if (pendingTestTimer) clearTimeout(pendingTestTimer);
        if (cleanupTestTimer) clearTimeout(cleanupTestTimer);
        pendingTestTimer = undefined;
        cleanupTestTimer = undefined;
        removeTestMessage();
    }
});
