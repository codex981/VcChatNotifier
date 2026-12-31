# VcChatNotifier

[English](../README.md) · [العربية](ar.md) · **Español** · [Français](fr.md) · [Deutsch](de.md) · [Türkçe](tr.md) · [Português (Brasil)](pt-BR.md) · [Русский](ru.md)

Mantén los servidores silenciados y recibe avisos del chat de tu canal de voz y de las personas que elijas. Las notificaciones aparecen en el escritorio y en los juegos compatibles con la superposición de Discord.

**[Descargar para Windows x64](https://github.com/codex981/VcChatNotifier/releases/latest/download/VcChatNotifier-Setup.exe)** · [Versiones y sumas de verificación](https://github.com/codex981/VcChatNotifier/releases/latest)

## Instalación

Necesitas Discord Stable para Windows. El instalador incluye Vencord y el complemento. No necesitas Node.js, Git ni la terminal.

1. Abre **VcChatNotifier-Setup.exe** y elige **Español** en el selector de idioma.
2. Pulsa **Instalar** o **Cerrar Discord e instalar**. Guarda tus cambios antes de confirmar. La llamada o transmisión terminará y el instalador puede forzar el cierre de Discord. Al terminar, abre Discord normalmente.
3. Entra en un canal de voz y cambia de chat o de juego. Puedes dejar el servidor silenciado.

**¿Ya tienes Vencord?** Conserva el instalador 0.1.4 o posterior. Si el complemento desaparece al actualizar o reparar Vencord, abre el mismo EXE. Detecta tu versión y descarga de GitHub el paquete probado cuando hace falta. Pulsa **Instalar**. GitHub busca nuevas versiones cada tres horas. Si las pruebas siguen en curso, pulsa **Reintentar** más tarde. Las versiones incompatibles quedan intactas. El instalador solo se ejecuta al abrirlo. Puedes quitar el complemento sin conexión.

El instalador conserva los ajustes y temas de tu perfil habitual. Si detecta otra versión personalizada, se detiene para protegerla. Sigue la [guía manual](manual.md). Si desactivaste el plugin, vuelve a activarlo en **Vencord Settings → Plugins**.

Este instalador no tiene firma digital. Descárgalo solo desde este repositorio.

## Uso

- Activa **Skip the chat I'm reading** para silenciar solo el chat que estás leyendo. Recibirás avisos al abrir otra conversación, cerrar el panel de texto de la llamada o cambiar de ventana. La función sigue tu canal de voz y se detiene al salir.
- Haz clic derecho en un nombre y elige **Add to priority people** para recibir sus mensajes en canales de servidor. Elige **Remove from priority people** para quitarlo. También puedes pegar varios identificadores en los ajustes y pulsar **Add & save**.
- Pulsa **Test notification in 10 seconds** y vuelve al juego. Es una prueba local. Activa la superposición y los avisos de mensajes de Discord para ese juego.

El complemento respeta No molestar y el modo Streamer con avisos desactivados. Omite tus mensajes, personas bloqueadas o ignoradas, ediciones, reacciones, mensajes del sistema y `@silent`. Por defecto ignora los bots. Solo puede avisar si Discord recibe el mensaje, algo que no siempre ocurre en servidores grandes o sin abrir.

## Actualizar o quitar

**Actualizar o reparar** actualiza la versión y ayuda a recuperar tu perfil habitual tras usar 0.1.0. **Desinstalar solo este complemento** quita solo VcChatNotifier y mantiene Vencord, sus otros plugins y tus temas.

**Atención.** **Restaurar Discord original** desconecta Vencord y deja todos sus complementos y temas fuera de uso. Antes de confirmar, usa **Backup & Restore** y guarda una copia de tus temas. Los archivos locales se conservan, pero podría ser difícil recuperarlo todo sin una copia. Abre Discord normalmente al terminar.
