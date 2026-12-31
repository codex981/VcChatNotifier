# VcChatNotifier

[English](../README.md) · [العربية](ar.md) · [Español](es.md) · [Français](fr.md) · **Deutsch** · [Türkçe](tr.md) · [Português (Brasil)](pt-BR.md) · [Русский](ru.md)

Lass deine Server stummgeschaltet. Du erhältst Hinweise für den Textchat deines aktuellen Sprachkanals und für Personen deiner Wahl. Discord zeigt sie auf dem Desktop und in Spielen mit unterstütztem Overlay an.

**[Für Windows x64 herunterladen](https://github.com/codex981/VcChatNotifier/releases/latest/download/VcChatNotifier-Setup.exe)** · [Versionen und Prüfsummen](https://github.com/codex981/VcChatNotifier/releases/latest)

## Installation

Du brauchst Discord Stable für Windows. Vencord und das Plugin sind enthalten. Du brauchst weder Node.js noch Git oder ein Terminal.

1. Öffne **VcChatNotifier-Setup.exe** und wähle **Deutsch** in der Sprachauswahl.
2. Klicke auf **Installieren** oder **Discord schließen und installieren**. Sichere deine Arbeit vor der Bestätigung. Anrufe und Streams enden und das Setup kann das Schließen erzwingen. Öffne Discord danach wie gewohnt.
3. Tritt einem Sprachkanal bei und wechsle in einen anderen Chat oder ins Spiel. Der Server kann stumm bleiben.

**Du hast Vencord bereits?** Behalte das Setup ab Version 0.1.4. Fehlt das Plugin nach einem Update oder einer Reparatur von Vencord, öffne dieselbe EXE. Sie erkennt deine Version und lädt bei Bedarf das getestete Paket von GitHub. Klicke auf **Installieren**. GitHub sucht alle drei Stunden nach neuen Versionen. Laufen die Tests noch, klicke später auf **Erneut versuchen**. Nicht unterstützte Versionen bleiben unverändert. Das Setup läuft nur beim Öffnen. Das Plugin lässt sich offline entfernen.

Deine gewohnten Einstellungen und Themes bleiben erhalten. Das Setup schützt andere eigene Builds und bricht in diesem Fall ab. Nutze dann die [manuelle Installation](manual.md). Bereits deaktivierte Plugins kannst du unter **Vencord Settings → Plugins** einschalten.

Das Installationsprogramm ist nicht digital signiert. Lade es nur aus diesem Repository herunter.

## Verwendung

- Mit **Skip the chat I'm reading** bleiben zusätzliche Hinweise aus, während du genau diesen Chat liest. In anderen Chats, bei geschlossenem Textbereich des Anrufs oder im Spiel erhältst du sie weiterhin. Der Sprachkanal wechselt automatisch mit dir. Wenn du ihn verlässt, enden die Hinweise für diesen Kanal.
- Klicke mit der rechten Maustaste auf einen Namen und wähle **Add to priority people**. Damit erhältst du Nachrichten dieser Person aus Serverkanälen. Zum Entfernen wähle **Remove from priority people**. Mehrere IDs kannst du über **Add & save** in den Einstellungen speichern.
- Wähle **Test notification in 10 seconds** und wechsle ins Spiel. Der Test läuft lokal. Aktiviere das Discord-Overlay und die Nachrichtenhinweise für dein Spiel.

„Nicht stören“ und der Streamer-Modus mit ausgeschalteten Hinweisen werden berücksichtigt. Eigene Nachrichten, blockierte oder ignorierte Personen, Bearbeitungen, Reaktionen, Systemnachrichten und `@silent` lösen keine zusätzlichen Hinweise aus. Bots werden standardmäßig ignoriert. Discord liefert möglicherweise nicht alle Nachrichten großer oder ungeöffneter Server an deinen Client.

## Aktualisieren und entfernen

**Aktualisieren oder reparieren** aktualisiert die Version und hilft nach Version 0.1.0, dein gewohntes Profil wieder zu verwenden. **Nur dieses Plugin deinstallieren** entfernt nur VcChatNotifier. Vencord, die anderen Plugins und deine Themes bleiben erhalten.

**Achtung.** **Original-Discord wiederherstellen** trennt Vencord von Discord. Alle Plugins und Themes sind dann deaktiviert. Erstelle vor der Bestätigung mit **Backup & Restore** eine Sicherung und kopiere deine Themes. Die lokalen Dateien bleiben erhalten, aber ohne Sicherung kann die Wiederherstellung schwierig sein. Starte Discord danach wie gewohnt.
