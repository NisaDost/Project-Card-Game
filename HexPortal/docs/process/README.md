# How HexPortal is worked on (PM + Dev)

Two Claude sessions, both opened in the `HexPortal` folder:

| Role | Start it with | Talks to | Memory file |
|---|---|---|---|
| **HexPortal PM** | `/hexportal-pm` | the user and the Dev | `docs/process/pm-notes.md` |
| **HexPortal Dev** | `/hexportal-dev` | the PM (the user only for permission prompts) | `docs/process/dev-notes.md` |

- Shared truth: `docs/GDD.md` (rules), `docs/PROGRESS.md` (state, handoff, decisions, session log), `CLAUDE.md` (commands and hard rules).
- Messages go through SendMessage using the session names above. If sending fails, retry once; otherwise the user pastes the text into the other session.
- Loop: user feedback → PM decides and updates the GDD → Dev plans → PM approves → Dev implements and tests → stable point → user builds → "devam".
- If only one session exists, it works alone and asks the user for decisions.
- New machine or Claude account: see `SETUP.md`.

## Ground rules (the user's; one list, both roles follow it)
1. **Push only when the user asks** (allowed in `.claude/settings.json`, but never on your own). No `git reset --hard` (denied: it destroys uncommitted work). No APK/build unless the user asks; the user builds from the Editor.
2. **Stop at stable points.** After each phase: tests green, tree clean, commit, one report to the PM; the Dev waits for "devam".
3. **Approvals:** plans, GDD rules and numbers are decided by the PM (delegated by the user). If the GDD is unclear, ask; never invent rules or change `Catalog` numbers on your own.
4. **Ask the user first** for package installs/removals, downloads, accounts, money/licences, and any permission change. Never widen permissions or work around a blocked action.
5. **Game content:** no emoji in the game (drawn or ready-made icons; prototypes may use emoji). Never assume which character becomes what in the M8 art phase.
6. **Talk:** the user talks only to the PM, in Turkish, short and plain. Be token-economical.

Technical rules (Core purity, no `.meta`/`Library/`/`ProjectSettings/` hand edits, determinism, C# 9) are in `CLAUDE.md` and `.claude/rules/`; a hook enforces the main ones.
- Claude's automatic memory is per machine and folder; these repo files are the durable memory and must be updated at the end of each phase.
