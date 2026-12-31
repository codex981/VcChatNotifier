# VcChatNotifier

[English](../README.md) · [العربية](ar.md) · [Español](es.md) · [Français](fr.md) · [Deutsch](de.md) · [Türkçe](tr.md) · **Português (Brasil)** · [Русский](ru.md)

Mantenha os servidores silenciados e receba avisos do chat do canal de voz atual e das pessoas que escolher. O Discord mostra as notificações na área de trabalho e nos jogos compatíveis com a sobreposição.

**[Baixar para Windows x64](https://github.com/codex981/VcChatNotifier/releases/latest/download/VcChatNotifier-Setup.exe)** · [Versões e somas de verificação](https://github.com/codex981/VcChatNotifier/releases/latest)

## Instalação

Use o Discord Stable para Windows. O instalador inclui o Vencord e o plugin. Você não precisa instalar Node.js, Git ou usar o terminal.

1. Abra **VcChatNotifier-Setup.exe** e selecione **Português (Brasil)** na lista de idiomas.
2. Clique em **Instalar** ou **Fechar o Discord e instalar**. Salve seu trabalho antes de confirmar. As chamadas e transmissões serão interrompidas e o instalador poderá forçar o encerramento do Discord. Depois, abra o Discord normalmente.
3. Entre em um canal de voz e mude para outra conversa ou para o jogo. O servidor pode continuar silenciado.

**Já tem o Vencord?** Guarde o instalador 0.1.4 ou posterior. Se o plugin desaparecer após uma atualização ou reparo do Vencord, abra o mesmo EXE. Ele detecta sua versão e baixa o pacote testado do GitHub quando necessário. Clique em **Instalar**. O GitHub busca novas versões a cada três horas. Se os testes ainda estiverem em andamento, clique em **Tentar novamente** mais tarde. Versões incompatíveis ficam intactas. O instalador só funciona quando você o abre. É possível remover o plugin sem internet.

O instalador mantém suas preferências e temas habituais. Se detectar outra versão personalizada, ele para para protegê-la. Nesse caso, siga o [guia manual](manual.md). Se já desativou o plugin, ative-o em **Vencord Settings → Plugins**.

O instalador não tem assinatura digital. Baixe-o somente deste repositório.

## Como usar

- Deixe **Skip the chat I'm reading** ativado para evitar avisos extras enquanto lê o próprio chat. Você recebe avisos em outras conversas, com o painel de texto fechado ou durante o jogo. O recurso acompanha a troca de canal de voz e para quando você sai.
- Clique com o botão direito no nome e escolha **Add to priority people** para acompanhar as mensagens da pessoa em canais de servidores. Use **Remove from priority people** para removê-la. Também é possível colar vários IDs nas configurações e clicar em **Add & save**.
- Clique em **Test notification in 10 seconds** e volte ao jogo. O teste é local. Ative a sobreposição e as notificações de mensagens do Discord para o jogo.

O plugin respeita Não perturbe e o modo Streamer com avisos desativados. Ele ignora suas mensagens, pessoas bloqueadas ou ignoradas, edições, reações, mensagens do sistema e `@silent`. Bots são ignorados por padrão. Em servidores grandes ou que você ainda não abriu, algumas mensagens podem não chegar ao aplicativo do Discord.

## Atualização e remoção

**Atualizar ou reparar** atualiza a versão e ajuda a recuperar o perfil habitual após usar a versão 0.1.0. **Desinstalar apenas este plugin** remove somente o VcChatNotifier e mantém o Vencord, os outros plugins e seus temas.

**Atenção.** **Restaurar o Discord original** desconecta o Vencord e deixa todos os plugins e temas indisponíveis. Antes de confirmar, use **Backup & Restore** e copie os temas. Os arquivos locais são mantidos, mas pode ser difícil recuperar tudo sem uma cópia. Abra o Discord normalmente ao terminar.
