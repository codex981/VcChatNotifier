# VcChatNotifier

[English](../README.md) · [العربية](ar.md) · [Español](es.md) · **Français** · [Deutsch](de.md) · [Türkçe](tr.md) · [Português (Brasil)](pt-BR.md) · [Русский](ru.md)

Gardez vos serveurs en sourdine et recevez les messages du chat de votre salon vocal et des personnes de votre choix. Les alertes s’affichent sur le bureau et dans les jeux compatibles avec l’overlay Discord.

**[Télécharger pour Windows x64](https://github.com/codex981/VcChatNotifier/releases/latest/download/VcChatNotifier-Setup.exe)** · [Versions et empreintes](https://github.com/codex981/VcChatNotifier/releases/latest)

## Installation

Utilisez Discord Stable pour Windows. Le programme inclut Vencord et le module. Vous n’avez besoin ni de Node.js, ni de Git, ni d’un terminal.

1. Terminez votre appel, puis téléchargez et ouvrez **VcChatNotifier-Setup.exe**.
2. Cliquez sur **Install**. Si Discord est ouvert, il redémarre. Sinon, ouvrez-le à la fin de l’installation.
3. Rejoignez un salon vocal et passez à une autre discussion ou à votre jeu. Laissez le serveur en sourdine.

Le module est actif par défaut. Si vous l’aviez désactivé, recherchez **VcChatNotifier** dans **Vencord Settings → Plugins** et réactivez-le. L’installation remplace la version active de Vencord et conserve vos préférences. Pour garder vos autres modules personnalisés, suivez le [guide manuel](manual.md).

Ce programme indépendant n’est pas signé numériquement. Téléchargez-le uniquement depuis ce dépôt. En cas d’erreur 404, connectez-vous avec un compte autorisé à consulter le dépôt privé.

## Utilisation

- Laissez **Skip the chat I'm reading** activé pour couper les alertes supplémentaires pendant la lecture du chat concerné. Elles reprennent dans une autre conversation, lorsque le volet de discussion est fermé ou lorsque Discord est en arrière-plan. Elles suivent le salon vocal et cessent à votre départ.
- Faites un clic droit sur un nom et choisissez **Add to priority people** pour suivre cette personne dans les salons de serveur. Retirez-la avec **Remove from priority people**. Vous pouvez aussi coller plusieurs identifiants dans les réglages puis cliquer sur **Add & save**.
- Cliquez sur **Test notification in 10 seconds** et retournez dans le jeu. Le test est local. Activez l’overlay et les alertes de messages pour le jeu.

Le module respecte le mode Ne pas déranger et le mode streamer si les notifications sont coupées. Il ignore vos messages, les personnes bloquées ou ignorées, les modifications, les réactions, les messages système et `@silent`. Les bots sont ignorés par défaut. Certaines discussions de grands serveurs ou de serveurs non ouverts peuvent ne pas parvenir à votre client Discord.

## Mise à jour et retrait

Ouvrez le dernier programme d’installation et choisissez **Update / repair**. La mise à jour intégrée est désactivée. Pour désactiver uniquement le module, passez par **Plugins**. **Restore original Discord** retire Vencord et conserve vos fichiers et préférences. Pour retrouver une autre version, relancez son programme d’installation.
