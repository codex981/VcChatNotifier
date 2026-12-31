# VcChatNotifier

[English](../README.md) · [العربية](ar.md) · [Español](es.md) · **Français** · [Deutsch](de.md) · [Türkçe](tr.md) · [Português (Brasil)](pt-BR.md) · [Русский](ru.md)

Gardez vos serveurs en sourdine et recevez les messages du chat de votre salon vocal et des personnes de votre choix. Les alertes s’affichent sur le bureau et dans les jeux compatibles avec l’overlay Discord.

**[Télécharger pour Windows x64](https://github.com/codex981/VcChatNotifier/releases/latest/download/VcChatNotifier-Setup.exe)** · [Versions et empreintes](https://github.com/codex981/VcChatNotifier/releases/latest)

## Installation

Utilisez Discord Stable pour Windows. Le programme inclut Vencord et le module. Vous n’avez besoin ni de Node.js, ni de Git, ni d’un terminal.

1. Ouvrez **VcChatNotifier-Setup.exe** et choisissez **Français** dans la liste des langues.
2. Cliquez sur **Installer** ou **Fermer Discord et installer**. Enregistrez votre travail avant de confirmer. Les appels et diffusions s’arrêteront et le programme pourra forcer la fermeture de Discord. Rouvrez ensuite Discord normalement.
3. Rejoignez un salon vocal et passez à une autre discussion ou à votre jeu. Laissez le serveur en sourdine.

**Vous utilisez déjà Vencord ?** Conservez le programme d’installation 0.1.4 ou ultérieur. Si le plugin disparaît après une mise à jour ou une réparation de Vencord, rouvrez le même fichier EXE. Il détecte votre version et télécharge le paquet testé sur GitHub si nécessaire. Cliquez sur **Installer**. GitHub vérifie les nouvelles versions toutes les trois heures. Si les tests sont en cours, cliquez sur **Réessayer** plus tard. Les versions incompatibles restent intactes. Le programme s’exécute uniquement à l’ouverture. Vous pouvez retirer le plugin hors ligne.

Vos réglages et thèmes habituels sont conservés. Le programme s’arrête s’il détecte une autre version personnalisée. Suivez alors le [guide manuel](manual.md). Si vous aviez désactivé le module, réactivez-le dans **Vencord Settings → Plugins**.

Ce programme n’est pas signé numériquement. Téléchargez-le uniquement depuis ce dépôt.

## Utilisation

- Laissez **Skip the chat I'm reading** activé pour couper les alertes supplémentaires pendant la lecture du chat concerné. Elles reprennent dans une autre conversation, lorsque le volet de discussion est fermé ou lorsque Discord est en arrière-plan. Elles suivent le salon vocal et cessent à votre départ.
- Faites un clic droit sur un nom et choisissez **Add to priority people** pour suivre cette personne dans les salons de serveur. Retirez-la avec **Remove from priority people**. Vous pouvez aussi coller plusieurs identifiants dans les réglages puis cliquer sur **Add & save**.
- Cliquez sur **Test notification in 10 seconds** et retournez dans le jeu. Le test est local. Activez l’overlay et les alertes de messages pour le jeu.

Le module respecte le mode Ne pas déranger et le mode streamer si les notifications sont coupées. Il ignore vos messages, les personnes bloquées ou ignorées, les modifications, les réactions, les messages système et `@silent`. Les bots sont ignorés par défaut. Certaines discussions de grands serveurs ou de serveurs non ouverts peuvent ne pas parvenir à votre client Discord.

## Mise à jour et retrait

**Mettre à jour ou réparer** met à jour la version et permet de retrouver votre profil habituel après la version 0.1.0. **Désinstaller uniquement ce module** retire uniquement VcChatNotifier et conserve Vencord, ses autres modules et vos thèmes.

**Attention.** **Restaurer Discord d’origine** déconnecte Vencord et rend tous ses modules et thèmes indisponibles. Avant de confirmer, utilisez **Backup & Restore** et copiez vos thèmes. Les fichiers locaux sont conservés mais la récupération peut être difficile sans sauvegarde. Rouvrez ensuite Discord normalement.
