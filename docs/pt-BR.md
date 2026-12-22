# VcChatNotifier

[English](../README.md) · [العربية](ar.md) · [Español](es.md) · [Français](fr.md) · [Deutsch](de.md) · [Türkçe](tr.md) · **Português (Brasil)** · [Русский](ru.md)

Mantenha os servidores silenciados e receba avisos do chat do canal de voz atual e das pessoas que escolher. O Discord mostra as notificações na área de trabalho e nos jogos compatíveis com a sobreposição.

**[Baixar para Windows x64](https://github.com/codex981/VcChatNotifier/releases/latest/download/VcChatNotifier-Setup.exe)** · [Versões e somas de verificação](https://github.com/codex981/VcChatNotifier/releases/latest)

## Instalação

Use o Discord Stable para Windows. O instalador inclui o Vencord e o plugin. Você não precisa instalar Node.js, Git ou usar o terminal.

1. Encerre a chamada. Baixe e abra **VcChatNotifier-Setup.exe**.
2. Clique em **Install**. Se o Discord estiver aberto, ele será reiniciado. Caso contrário, abra-o ao concluir.
3. Entre em um canal de voz e mude para outra conversa ou para o jogo. O servidor pode continuar silenciado.

O plugin vem ativado. Se você já o desativou, procure **VcChatNotifier** em **Vencord Settings → Plugins** e ative-o. O instalador troca a versão ativa do Vencord e mantém suas preferências. Para continuar usando outros plugins personalizados, siga o [guia manual](manual.md).

O instalador é independente e não tem assinatura digital. Baixe-o somente deste repositório. Se aparecer o erro 404, entre em uma conta com acesso ao repositório privado.

## Como usar

- Deixe **Skip the chat I'm reading** ativado para evitar avisos extras enquanto lê o próprio chat. Você recebe avisos em outras conversas, com o painel de texto fechado ou durante o jogo. O recurso acompanha a troca de canal de voz e para quando você sai.
- Clique com o botão direito no nome e escolha **Add to priority people** para acompanhar as mensagens da pessoa em canais de servidores. Use **Remove from priority people** para removê-la. Também é possível colar vários IDs nas configurações e clicar em **Add & save**.
- Clique em **Test notification in 10 seconds** e volte ao jogo. O teste é local. Ative a sobreposição e as notificações de mensagens do Discord para o jogo.

O plugin respeita Não perturbe e o modo Streamer com avisos desativados. Ele ignora suas mensagens, pessoas bloqueadas ou ignoradas, edições, reações, mensagens do sistema e `@silent`. Bots são ignorados por padrão. Em servidores grandes ou que você ainda não abriu, algumas mensagens podem não chegar ao aplicativo do Discord.

## Atualização e remoção

Abra o instalador mais recente e escolha **Update / repair**. A atualização interna fica desativada. Para desativar só o plugin, use **Plugins**. **Restore original Discord** remove o Vencord e mantém seus arquivos e preferências locais. Para voltar a outra versão, execute o instalador dela.
