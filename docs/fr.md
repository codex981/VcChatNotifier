# VcChatNotifier

[English](../README.md) · [العربية](ar.md) · [Español](es.md) · **Français** · [Deutsch](de.md) · [Türkçe](tr.md) · [Português (Brasil)](pt-BR.md) · [Русский](ru.md)

Gardez vos serveurs en sourdine et recevez les messages du chat de votre salon vocal et des personnes de votre choix. Les alertes s’affichent sur le bureau et dans les jeux compatibles avec l’overlay Discord.

**[Télécharger pour Windows x64](https://github.com/codex981/VcChatNotifier/releases/latest/download/VcChatNotifier-Setup.exe)** · [Versions et empreintes](https://github.com/codex981/VcChatNotifier/releases/latest)

## Installation

Utilisez Discord Stable pour Windows. Le programme inclut Vencord et le module. Vous n’avez besoin ni de Node.js, ni de Git, ni d’un terminal.

1. Téléchargez et ouvrez **VcChatNotifier-Setup.exe**. Terminez votre appel, faites un clic droit sur Discord près de l’horloge et choisissez **Quit Discord**.
2. Cliquez sur **Install** lorsque les boutons deviennent actifs. Ouvrez ensuite Discord depuis le menu Démarrer.
3. Rejoignez un salon vocal et passez à une autre discussion ou à votre jeu. Laissez le serveur en sourdine.

Vos réglages et thèmes habituels sont conservés. Le programme s’arrête s’il détecte une autre version personnalisée. Suivez alors le [guide manuel](manual.md). Si vous aviez désactivé le module, réactivez-le dans **Vencord Settings → Plugins**.

Ce programme n’est pas signé numériquement. Téléchargez-le uniquement depuis ce dépôt.

## Utilisation

- Laissez **Skip the chat I'm reading** activé pour couper les alertes supplémentaires pendant la lecture du chat concerné. Elles reprennent dans une autre conversation, lorsque le volet de discussion est fermé ou lorsque Discord est en arrière-plan. Elles suivent le salon vocal et cessent à votre départ.
- Faites un clic droit sur un nom et choisissez **Add to priority people** pour suivre cette personne dans les salons de serveur. Retirez-la avec **Remove from priority people**. Vous pouvez aussi coller plusieurs identifiants dans les réglages puis cliquer sur **Add & save**.
- Cliquez sur **Test notification in 10 seconds** et retournez dans le jeu. Le test est local. Activez l’overlay et les alertes de messages pour le jeu.

Le module respecte le mode Ne pas déranger et le mode streamer si les notifications sont coupées. Il ignore vos messages, les personnes bloquées ou ignorées, les modifications, les réactions, les messages système et `@silent`. Les bots sont ignorés par défaut. Certaines discussions de grands serveurs ou de serveurs non ouverts peuvent ne pas parvenir à votre client Discord.

## Mise à jour et retrait

Quittez Discord près de l’horloge et ouvrez le dernier programme d’installation. **Update / repair** met à jour la version et permet de retrouver votre profil habituel après la version 0.1.0. **Uninstall this plugin** retire uniquement VcChatNotifier et conserve Vencord, ses autres modules et vos thèmes.

**Attention.** **Restore original Discord** déconnecte Vencord et rend tous ses modules et thèmes indisponibles. Avant de confirmer, utilisez **Backup & Restore** et copiez vos thèmes. Les fichiers locaux sont conservés mais la récupération peut être difficile sans sauvegarde. Rouvrez ensuite Discord normalement.
