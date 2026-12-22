# VcChatNotifier

[English](../README.md) · [العربية](ar.md) · [Español](es.md) · [Français](fr.md) · **Deutsch** · [Türkçe](tr.md) · [Português (Brasil)](pt-BR.md) · [Русский](ru.md)

Lass deine Server stummgeschaltet. Du erhältst Hinweise für den Textchat deines aktuellen Sprachkanals und für Personen deiner Wahl. Discord zeigt sie auf dem Desktop und in Spielen mit unterstütztem Overlay an.

**[Für Windows x64 herunterladen](https://github.com/codex981/VcChatNotifier/releases/latest/download/VcChatNotifier-Setup.exe)** · [Versionen und Prüfsummen](https://github.com/codex981/VcChatNotifier/releases/latest)

## Installation

Du brauchst Discord Stable für Windows. Vencord und das Plugin sind enthalten. Du brauchst weder Node.js noch Git oder ein Terminal.

1. Beende deinen Anruf. Lade **VcChatNotifier-Setup.exe** herunter und öffne die Datei.
2. Klicke auf **Install**. Wenn Discord läuft, wird es neu gestartet. Sonst öffne es nach der Installation.
3. Tritt einem Sprachkanal bei und wechsle in einen anderen Chat oder ins Spiel. Der Server kann stumm bleiben.

Das Plugin ist beim ersten Start aktiv. Falls du es schon einmal ausgeschaltet hast, aktiviere **VcChatNotifier** unter **Vencord Settings → Plugins**. Das Setup wechselt zur mitgelieferten Vencord-Version und behält deine Einstellungen bei. Für weitere eigene Plugins nutze die [manuelle Installation](manual.md).

Das unabhängige Installationsprogramm ist nicht digital signiert. Lade es nur aus diesem Repository herunter. Melde dich bei Fehler 404 mit einem Konto an, das Zugriff auf das private Repository hat.

## Verwendung

- Mit **Skip the chat I'm reading** bleiben zusätzliche Hinweise aus, während du genau diesen Chat liest. In anderen Chats, bei geschlossenem Textbereich des Anrufs oder im Spiel erhältst du sie weiterhin. Der Sprachkanal wechselt automatisch mit dir. Wenn du ihn verlässt, enden die Hinweise für diesen Kanal.
- Klicke mit der rechten Maustaste auf einen Namen und wähle **Add to priority people**. Damit erhältst du Nachrichten dieser Person aus Serverkanälen. Zum Entfernen wähle **Remove from priority people**. Mehrere IDs kannst du über **Add & save** in den Einstellungen speichern.
- Wähle **Test notification in 10 seconds** und wechsle ins Spiel. Der Test läuft lokal. Aktiviere das Discord-Overlay und die Nachrichtenhinweise für dein Spiel.

„Nicht stören“ und der Streamer-Modus mit ausgeschalteten Hinweisen werden berücksichtigt. Eigene Nachrichten, blockierte oder ignorierte Personen, Bearbeitungen, Reaktionen, Systemnachrichten und `@silent` lösen keine zusätzlichen Hinweise aus. Bots werden standardmäßig ignoriert. Discord liefert möglicherweise nicht alle Nachrichten großer oder ungeöffneter Server an deinen Client.

## Aktualisieren und entfernen

Öffne das aktuelle Setup und wähle **Update / repair**. Die integrierte Aktualisierung ist deaktiviert. Unter **Plugins** kannst du nur das Plugin ausschalten. **Restore original Discord** entfernt Vencord und behält lokale Dateien und Einstellungen bei. Andere Vencord-Versionen kannst du mit deren Installationsprogramm wieder aktivieren.
