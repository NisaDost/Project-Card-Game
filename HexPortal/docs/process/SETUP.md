# Setting up HexPortal on a new machine / Claude account

Everything the project needs is in this repository. Nothing lives only on the old machine: the GDD master copy, process notes and Claude config (`.claude/` skills, agents, rules, hooks, permissions) are all in the repo.

## 1. Tools
- **Git** and access to `https://github.com/NisaDost/Project-Card-Game`.
- **Unity 6000.6.3f1** (Unity Hub) with **Android Build Support** (SDK/NDK + OpenJDK). Other versions are not tested.
- **.NET SDK 10** (engine tests and Sim target `net10.0`; Core is `netstandard2.1`). Check: `dotnet --version`.
- **Unity CLI** (`unity` command; see the `unity:unity-cli` skill) for live Editor control. The project package `com.unity.pipeline` 0.8.0-exp.1 is already in `Packages/manifest.json`.
- **Claude Code** desktop app (or CLI). The `unity` plugin skills are optional but used by the Dev.
- Windows PowerShell (the hooks in `.claude/hooks/*.ps1` run with `powershell`).

## 2. Clone and check
```
git clone https://github.com/NisaDost/Project-Card-Game.git
cd Project-Card-Game
git checkout main            # stable checkpoint, also tagged checkpoint-2026-11-24
git config user.name ehza1
git config user.email 127787385+ehza1@users.noreply.github.com
dotnet test HexPortal/Tools/Engine.Tests --nologo
```
Then open the `HexPortal` folder in Unity Hub (first import builds `Library/`, takes a while). Open `Assets/Scenes/Main.unity` if it does not open itself. Console must show 0 errors.

The repo root also holds `Project Card Game/`, an older, unrelated Unity prototype. Ignore it.

## 3. Claude sessions
Open both sessions in the **`HexPortal`** folder (not the repo root), so the project `.claude/` config loads:

| Session name | Start with | Role |
|---|---|---|
| `HexPortal PM` | `/hexportal-pm` | Talks to the user, owns the GDD, approves Dev plans |
| `HexPortal Dev` | `/hexportal-dev` | Implements, tests, reports stable points to the PM |

- Name the sessions exactly as above; they message each other with SendMessage by name. If two sessions share a name (e.g. an old one on another machine), use the `[ref]` that ListAgents shows.
- Claude's automatic memory does not move between machines or accounts. That is fine: the durable memory is `docs/process/pm-notes.md`, `docs/process/dev-notes.md` and `docs/PROGRESS.md`. Each session must read its notes file and the top of PROGRESS first.
- Approve the project permissions/hooks when Claude asks the first time (`.claude/settings.json`: allowlisted dotnet/git/unity commands incl. `git push` (used only when the user asks), `git reset --hard` denied, a Stop hook that runs the tests).

## 4. Where things are
- Rules: `docs/GDD.md` (**master copy**; edit it in place in the repo).
- State, next steps, decisions: `docs/PROGRESS.md` (top section first).
- Approved GUI reference: `docs/ui/gui-prototype.html` (open it in a browser) and `docs/ui/gui-plan.md` ("Uygulama kuralları").
- Balance reports: `docs/balance/`.
- Commands and hard rules: `CLAUDE.md`.

## 5. Working agreements (carry over)
- The user talks only to the PM; the Dev routes questions to the PM and proceeds on its approval. Permission prompts and blocked actions still go to the user; push only when the user asks.
- After every stable point the Dev stops until the PM sends "devam". No APK/build until the user asks; the user builds from the Editor.
- No push unless the user asks. No emoji in the game. Never assume M8 art mappings.
