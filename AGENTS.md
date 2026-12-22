# Agent notes

- This folder is the standalone VcChatNotifier Git repository. Edit only files in this folder.
- Build and type-check from the parent Vencord checkout: `pnpm install --frozen-lockfile`, `pnpm test:ts`, `pnpm exec oxlint --no-ignore src/userplugins/vcChatNotifier/index.tsx`, and `pnpm build --dev`.
- Verify every Discord patch against the current client and use PatchHelper to check for exactly one module and one match.
- Never read or commit Discord tokens/session data, Vencord settings, or priority user IDs. Never automate Discord account actions or send messages to Discord.
- Keep code, comments and commits in English. Keep translated guides and installer labels in sync with English.
- Package only the pinned clean Vencord tree and this plugin. Run the setup self-test on its isolated fixture before publishing an installer.
