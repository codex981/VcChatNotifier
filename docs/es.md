# VcChatNotifier

[English](../README.md) · [العربية](ar.md) · **Español** · [Français](fr.md) · [Deutsch](de.md) · [Türkçe](tr.md) · [Português (Brasil)](pt-BR.md) · [Русский](ru.md)

Mantén los servidores silenciados y recibe avisos del chat de tu canal de voz y de las personas que elijas. Las notificaciones aparecen en el escritorio y en los juegos compatibles con la superposición de Discord.

**[Descargar para Windows x64](https://github.com/codex981/VcChatNotifier/releases/latest/download/VcChatNotifier-Setup.exe)** · [Versiones y sumas de verificación](https://github.com/codex981/VcChatNotifier/releases/latest)

## Instalación

Necesitas Discord Stable para Windows. El instalador incluye Vencord y el complemento. No necesitas Node.js, Git ni la terminal.

1. Termina la llamada. Descarga y abre **VcChatNotifier-Setup.exe**.
2. Pulsa **Install**. Discord se reiniciará si está abierto. Si estaba cerrado, ábrelo al terminar.
3. Entra en un canal de voz y cambia de chat o de juego. Puedes dejar el servidor silenciado.

Se activa de forma predeterminada. Si lo habías desactivado, busca **VcChatNotifier** en **Vencord Settings → Plugins** y actívalo. El instalador cambia la versión activa de Vencord y conserva tus preferencias. Para conservar otros complementos personalizados, usa la [instalación manual](manual.md).

Este instalador independiente no tiene firma digital. Descárgalo solo de este repositorio. Si ves un error 404, inicia sesión con una cuenta que tenga acceso al repositorio privado.

## Uso

- Activa **Skip the chat I'm reading** para silenciar solo el chat que estás leyendo. Recibirás avisos al abrir otra conversación, cerrar el panel de texto de la llamada o cambiar de ventana. La función sigue tu canal de voz y se detiene al salir.
- Haz clic derecho en un nombre y elige **Add to priority people** para recibir sus mensajes en canales de servidor. Elige **Remove from priority people** para quitarlo. También puedes pegar varios identificadores en los ajustes y pulsar **Add & save**.
- Pulsa **Test notification in 10 seconds** y vuelve al juego. Es una prueba local. Activa la superposición y los avisos de mensajes de Discord para ese juego.

El complemento respeta No molestar y el modo Streamer con avisos desactivados. Omite tus mensajes, personas bloqueadas o ignoradas, ediciones, reacciones, mensajes del sistema y `@silent`. Por defecto ignora los bots. Solo puede avisar si Discord recibe el mensaje, algo que no siempre ocurre en servidores grandes o sin abrir.

## Actualizar o quitar

Abre el instalador más reciente y elige **Update / repair**. El actualizador interno está desactivado. Para desactivar solo el complemento, usa **Plugins**. **Restore original Discord** quita Vencord y conserva los archivos y ajustes locales. Para recuperar otra versión, ejecuta su instalador.
