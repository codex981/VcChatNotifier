/*
 * Vencord, a Discord client mod
 * Copyright (c) 2026 VcChatNotifier
 * SPDX-License-Identifier: GPL-3.0-or-later
 */

import { NavContextMenuPatchCallback } from "@api/ContextMenu";
import { isPluginEnabled } from "@api/PluginManager";
import { definePluginSettings } from "@api/Settings";
import { Button } from "@components/Button";
import { Flex } from "@components/Flex";
import { Heading } from "@components/Heading";
import { Paragraph } from "@components/Paragraph";
import definePlugin, { OptionType } from "@utils/types";
import type { MessageJSON, User } from "@vencord/discord-types";
import { MessageFlags, MessageType } from "@vencord/discord-types/enums";
import { findByPropsLazy, findStoreLazy } from "@webpack";
import {
    ChannelRTCStore, ChannelSectionStore, ChannelStore, Menu, NotificationSettingsStore,
    RelationshipStore, SelectedChannelStore, SelectedGuildStore,
    SelfPresenceStore, showToast, StreamerModeStore, TextInput, useEffect, UserStore, useState, WindowStore
} from "@webpack/common";

const settings = definePluginSettings({
    connectedVoiceChat: {
        type: OptionType.BOOLEAN,
        description: "Notify for chat in your current server voice channel.",
        default: true
    },
    priorityPeople: {
        type: OptionType.BOOLEAN,
        description: "Notify for people on your list in any server channel, including muted servers.",
        default: true
    },
    ignoreBots: {
        type: OptionType.BOOLEAN,
        description: "Skip bot messages.",
        default: true
    },
    // Retain the old key so existing users keep their switch position.
    onlyWhenDiscordUnfocused: {
        type: OptionType.BOOLEAN,
        displayName: "Skip the chat I'm reading",
        description: "Skip extra alerts only while this chat is open in the focused Discord window. Other chats and servers still notify.",
        default: true
    },
    // Keep the existing string key to preserve lists saved by earlier builds.
    priorityUserIds: {
        type: OptionType.COMPONENT,
        component: PriorityList,
        default: ""
    }
});

const userIdPattern = /^\d{15,20}$/;

function splitIds(input: string): string[] {
    return input.split(/[\s,;،؛]+/).filter(Boolean)
        .map(token => token.replace(/^<@!?(\d+)>$/, "$1"));
}

function getPriorityUserIds(raw: string = settings.store.priorityUserIds): Set<string> {
    return new Set(splitIds(raw).filter(token => userIdPattern.test(token)));
}

function saveIds(ids: Set<string>) {
    settings.store.priorityUserIds = [...ids].join(", ");
}

function PriorityList() {
    const { priorityUserIds } = settings.use(["priorityUserIds"]);
    const ids = getPriorityUserIds(priorityUserIds);
    const [draft, setDraft] = useState("");
    const [status, setStatus] = useState("");

    function add() {
        const incoming = splitIds(draft);
        if (!incoming.length || incoming.some(token => !userIdPattern.test(token))) {
            setStatus("Paste numeric user IDs or mentions. Separate several with spaces or commas.");
            return;
        }
        const current = getPriorityUserIds();
        const before = current.size;
        for (const id of incoming) {
            if (id !== UserStore.getCurrentUser().id) current.add(id);
        }
        if (current.size === before) {
            setStatus("Already listed or your own ID.");
            return;
        }
        saveIds(current);
        setDraft("");
        setStatus("Saved " + (current.size - before) + " new entries.");
    }

    return (
        <Flex flexDirection="column" gap={8}>
            <Heading tag="h4">Priority people ({ids.size})</Heading>
            <Paragraph>Paste one or more user IDs, or right-click a user. Changes save immediately.</Paragraph>
            <Flex gap={8} alignItems="center">
                <div style={{ flex: 1, minWidth: 0 }} onKeyDown={event => {
                    if (event.key !== "Enter") return;
                    event.preventDefault();
                    event.stopPropagation();
                    add();
                }}>
                    <TextInput value={draft} onChange={setDraft} placeholder="User IDs separated by commas or spaces" />
                </div>
                <Button onClick={add} disabled={!draft.trim()}>Add &amp; save</Button>
            </Flex>
            <div role="status">{status && <Paragraph>{status}</Paragraph>}</div>
            {[...ids].map(id => (
                <Flex key={id} alignItems="center" justifyContent="space-between">
                    <Paragraph>{UserStore.getUser(id)?.username ?? "User"} · {id}</Paragraph>
                    <Button variant="dangerSecondary" size="small" onClick={() => {
                        const current = getPriorityUserIds();
                        current.delete(id);
                        saveIds(current);
                        setStatus("Removed and saved.");
                    }}>Remove</Button>
                </Flex>
            ))}
        </Flex>
    );
}

const userContextMenu: NavContextMenuPatchCallback = (children, { user }: { user?: User; }) => {
    if (!user || user.id === UserStore.getCurrentUser().id) return;
    const listed = getPriorityUserIds().has(user.id);
    children.push(
        <Menu.MenuItem
            id="vc-chat-notifier-toggle-priority"
            label={listed ? "Remove from priority people" : "Add to priority people"}
            action={() => {
                const ids = getPriorityUserIds();
                if (listed) ids.delete(user.id);
                else ids.add(user.id);
                saveIds(ids);
                showToast({ text: listed ? "Removed from priority people." : "Added to priority people.", variant: "success" });
            }}
        />
    );
};

function readingChat(channelId: string, voiceChat: boolean) {
    if (!WindowStore.isFocused()) return false;
    // Use the current view, never the last visited channel of the sender's server.
    const selected = SelectedChannelStore.getChannelId(SelectedGuildStore.getGuildId());
    if (!selected) return false;
    if (selected !== channelId)
        return ChannelSectionStore.getCurrentSidebarChannelId(selected) === channelId;
    // Viewing a call with its chat panel closed is not reading its messages.
    return !voiceChat || ChannelRTCStore.getChatOpen(channelId);
}

function suppressed() {
    return !isPluginEnabled("VcChatNotifier")
        || SelfPresenceStore.getStatus() === "dnd"
        || (StreamerModeStore.enabled && StreamerModeStore.disableNotifications);
}

// A preview only enters the final local display layer. Dispatching a synthetic
// MESSAGE_CREATE would also affect read state, analytics and unrelated plugins.
const overlayBridge = findStoreLazy("OverlayBridgeStore") as { getFocusedPID(): number | null; };
const overlaySettings = findStoreLazy("OverlaySettingsStore") as { isNotificationDisabled(kind: string): boolean; };
const overlayNotifications = findStoreLazy("OverlayNotificationsStore") as {
    vcChatNotifierPreview?: (props: { title: string; body: string; onNotificationShow(): void; }) => void;
};
const sounds = findByPropsLazy("showNotification", "playNotificationSound");
let timer: ReturnType<typeof setTimeout> | undefined;
let preview: Notification | undefined;
let lastTest = "";
let updateTest: ((result: string) => void) | undefined;

function reportTest(result: string) {
    lastTest = result;
    updateTest?.(result);
}

function PreviewButton() {
    const [result, setResult] = useState(lastTest);
    useEffect(() => {
        updateTest = setResult;
        return () => { updateTest = undefined; };
    }, []);
    return (
        <Flex flexDirection="column" gap={8}>
            <Button onClick={queueTestNotification}>Test notification in 10 seconds</Button>
            <div role="status">{result && <Paragraph>{result}</Paragraph>}</div>
        </Flex>
    );
}

function previewSound() {
    try {
        if (!suppressed() && !NotificationSettingsStore.isSoundDisabled("message1"))
            sounds.playNotificationSound("message1", 0.4);
    } catch {
        // Sound is optional and must never trigger a second notification.
    }
}

function deliverPreview() {
    timer = undefined;
    try {
        if (suppressed()) {
            reportTest("Test skipped. Check plugin activation, DND and Streamer Mode.");
            return;
        }
        const title = "VcChatNotifier";
        const body = "Local test message";
        if (overlayBridge.getFocusedPID() != null && !overlaySettings.isNotificationDisabled("Text Chat")) {
            if (!overlayNotifications.vcChatNotifierPreview) {
                reportTest("Overlay preview unavailable. Reload Discord after updating.");
                return;
            }
            reportTest("Game overlay queued. Waiting for display confirmation.");
            overlayNotifications.vcChatNotifierPreview({
                title, body,
                onNotificationShow() {
                    reportTest("Game overlay confirmed display.");
                    previewSound();
                }
            });
            return;
        }

        if (NotificationSettingsStore.getDesktopType() === "NEVER" || Notification.permission !== "granted") {
            reportTest("Desktop notifications are disabled.");
            return;
        }
        // Discord's desktop HTML notification transport, without view tracking.
        reportTest("Desktop notification requested. Waiting for display confirmation.");
        preview = new Notification(title, { body, silent: true, tag: "vc-chat-notifier-preview" });
        preview.onshow = () => {
            reportTest("Desktop reported display. Windows may still hide the banner.");
            previewSound();
        };
        preview.onerror = () => reportTest("Desktop notification failed.");
    } catch {
        reportTest("Preview unavailable. Check the overlay and reload Discord after updating.");
    }
}

function queueTestNotification() {
    if (timer) clearTimeout(timer);
    preview?.close();
    preview = undefined;
    timer = setTimeout(deliverPreview, 10_000);
    reportTest("Test scheduled. Switch to your game or desktop.");
}

export default definePlugin({
    name: "VcChatNotifier",
    // Vencord applies this only when no saved plugin preference exists.
    enabledByDefault: true,
    description: "Notify for your connected voice chat and priority people, even in muted servers.",
    authors: [{ name: "VcChatNotifier", id: 0n }],
    tags: ["Notifications", "Voice"],
    settings,

    patches: [
        // The desktop and game overlay handlers both call this predicate.
        // Allow only the selected messages through the early mute/selection
        // checks. Return after native safety checks, before the DM/guild split.
        {
            find: ".SUPPRESS_NOTIFICATIONS))return!1",
            group: true,
            replacement: [
                {
                    match: /\.SUPPRESS_NOTIFICATIONS\)\)return!1;/,
                    replace: "$&const vcChatForce=$self.shouldForceNotification(arguments[0],arguments[1]);"
                },
                {
                    match: /ignoreStatus:\i,ignoreSameUser:\i\.\i\.SELF_MENTIONABLE_SYSTEM/,
                    replace: "ignoreNoMessagesSetting:vcChatForce,$&"
                },
                {
                    match: /(\.isMessageRequest\(\i\)\|\|)(!\i&&\i\(\i\.id\))/,
                    replace: "$1!vcChatForce&&$2"
                },
                {
                    match: /if\(\i\.\i\.has\(\i\.type\)\)\{if\(\i\.\i\.isMuted\(\i\.id\)\)return!1;/,
                    replace: "if(vcChatForce)return!0;$&"
                }
            ]
        },
        // Expose the existing overlay text queue only for a local preview.
        {
            find: "getMostRecentNotificationChannelId(){",
            replacement: {
                match: /getMostRecentNotificationChannelId\(\)\{(?=.{0,10000}?;(\i)\(\i,\{type:(\i\.\i\.TEXT),channelId:\i\.id,expirationExternallyManaged:!0,messageType:\i\.type\}\))/,
                replace: "vcChatNotifierPreview(vcProps){$1(vcProps,{type:$2,messageType:0});this.emitChange()}$&"
            }
        }
    ],

    contextMenus: { "user-context": userContextMenu },

    settingsAboutComponent: PreviewButton,

    shouldForceNotification(message: MessageJSON, channelId: string) {
        try {
            const { author } = message;
            if (!author?.id || !channelId || message.channel_id !== channelId) return false;
            if (message.type !== MessageType.DEFAULT && message.type !== MessageType.REPLY) return false;
            if (message.edited_timestamp || (message.flags & MessageFlags.SUPPRESS_NOTIFICATIONS)) return false;
            const channel = ChannelStore.getChannel(channelId);
            if (!channel?.guild_id || author.id === UserStore.getCurrentUser().id) return false;
            const options = settings.store;
            const voice = options.connectedVoiceChat && SelectedChannelStore.getVoiceChannelId() === channelId && channel.isGuildVocal();
            if (!voice && !(options.priorityPeople && getPriorityUserIds().has(author.id))) return false;
            if (options.ignoreBots && (("bot" in author && author.bot) || UserStore.getUser(author.id)?.bot)) return false;
            if (RelationshipStore.isBlockedOrIgnored(author.id) || RelationshipStore.isBlockedOrIgnoredForMessage(message)) return false;
            if (suppressed()) return false;
            return !options.onlyWhenDiscordUnfocused || !readingChat(channelId, channel.isGuildVocal());
        } catch {
            return false;
        }
    },

    stop() {
        if (timer) clearTimeout(timer);
        timer = undefined;
        preview?.close();
        preview = undefined;
    }
});
