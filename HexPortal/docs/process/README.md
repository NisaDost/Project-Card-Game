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
- Claude's automatic memory is per machine and folder; these repo files are the durable memory and must be updated at the end of each phase.
