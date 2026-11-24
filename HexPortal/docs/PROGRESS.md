# Progress

Current milestone: **M6 / GDD v4.0 iteration** (user device tests drive the next steps; M7 polish partly done; M8 art phase later)

Milestone definitions and "done" criteria: GDD §17.

| Milestone | Status | Notes |
|---|---|---|
| M0 Skeleton | ✅ Done (2026-09-30) | 82 tests green; Unity 6000.6.3f1 compiles, Play shows "HexPortal M0". Commit 4c32ad7 |
| M1 Board | ✅ Done (2026-09-30) | 130 tests green, Unity compiles. Seeds 1–1000: 96.2% valid on first attempt, max 3 attempts, 100% distinct, mean cluster 4.03 |
| M2 Units | ✅ Done (2026-09-30) | 197 tests green. Movement, combat, cover (V-11), tower shot, overwatch, Energy/actions, V-02/V-07, W-02, replay + random legal/illegal command tests |
| M3 Cards | ✅ Done (2026-09-30) | 287 tests green, Unity compiles. Mana, Control Zone, deploy, 12 support cards, traps, pools/Market/hands, mandatory first draw, T-11 pre-pick (engine), U-23, U-27 deploy trigger, U-29 trap-before-shots. GDD v2.7 |
| M4 Match | ✅ Done (2026-10-01) | 412 tests green, Unity compiles. M4a: setup, fog memory, V-08, PlayerView, EventFilter (fails closed), T-09/W-04. M4b: quests, passives, map events, W-01/W-03. 200 random-legal matches all end with a W-* (W-01 64, W-03 tower 9 / quests 85 / unit HP 33 / draw 2, W-04 7), no legal command rejected, replays identical, leak scan after every command. GDD v2.10 |
| M5 AI + Sim | ✅ Done (2026-10-01) — balance open, deferred by the user to after M6 | GreedyAi on PlayerView (AI-01 proofs), Sim tool. 438 green. 1000 games ~1 min serial; AI decision avg 0.72 ms. Seat A 57% (target 45–55%), ~89% W-01, median 6 rounds; see docs/balance/M5-2026-10-01.md |
| M6 Graybox client | ⏳ code done, device test pending | M6a hotseat + M6b (2026-10-01): AI mode (Easy/Normal, 0.5 s pacing, AI-06 pre-pick), Control Zone highlight, M6 gate guards (test + Android build preprocessor), ghost/opaque materials in Resources, Android settings (com.hexportal.prototype, API 26, IL2CPP ARM64). Development APK built: Builds/HexPortal-dev.apk (~39 MB, debug-signed). 451 green, PlayMode 7/7. Done when the user plays a full match in the Editor and on Android |
| M6 iterations (v3.0–v4.0) | ✅ Code done through v4.0 phase 3 (41b09df, 2026-10-09) | User device-test rounds #1–#5 → GDD v3.0…v4.0: radius-7 hex board with 4 templates, move-attack, 100-scale stats, setup Mana, compact safe-area HUD, input state machine + UI regression suite, new classes, torches, Portal Bearer, river/lava. See Session log |
| M7 Demo polish (Faz 2) | ◐ Partly done | Done: animations (M7b), plan arrows (M7e), procedural low-poly visuals (M7a), tutorial (M7d). Sound deferred to M8 |
| M8 Art phase | ⏳ Later | UI design, character names/models and sounds replaced via `ArtCatalog.cs`; rules/stats unchanged. Starts when user tests and bug fixes calm down |

## ⚠ WORK IN PROGRESS — read first (2026-11-20, Dev)

**Branch wip/v4.3. Last stable commit: GUI 3.4 (see Session log). Ready for the user's device build (APK from the Editor).** The working tree is clean. Paused: the user is taking a break, so start nothing until the PM sends "devam".

**Done:**
- Step 1 (b3ec812): v4.3 closed. The AI siege and Portal contest are the default, `SiegeThreat` 500. The UI-suite red was Editor state, not code.
- Step 2: GDD v4.4, Bearer Move 1 (Catalog and tests). Study flags, all off by default:
  - `--bearer-only-portal`
  - `--bearer-move M`
  - `--tower-health H`
- 623 engine tests green, PlayMode 65/67 (2 skipped as before), console 0 errors.

**Step 2 Sim results:** seed 1; baseline 1000 games, the study rows 500 games.

| Run | Median | W-01 | W-02 | W-03 | Reach round 20 | A |
|---|---|---|---|---|---|---|
| v4.4 baseline (Move 1) | 20 | 1.7% | 50.9% | 47.4% | 51.5% | 51.9% |
| `--bearer-only-portal` | 19 | 3.2% | 54.0% | 42.8% | 45.8% | 50.8% |
| `--bearer-move 2` | 17 | 18.6% | 40.4% | 41.0% | 41.4% | 50.2% |
| `--tower-health 160` | 16 | 1.2% | 62.4% | 36.4% | 39.2% | 52.2% |

Baseline round-20 games: 346 of 473 end with a blocker on the Portal (325 with both Portals open). The Bearer's median distance at the end is 6, about where it spawns. With Move 1 the Bearer rarely reaches the Portal: there were 713 Bearer deaths.

**TODO (user decision 2026-11-20, not started; no code change until the PM says so):**
- [ ] Option 1: Bearer Move 2 together with the "only the Bearer may stand on the Portal" rule (`--bearer-move 2 --bearer-only-portal`). Measure with 1×1000 Sim, then bring it to the PM. The GDD stays at v4.4 (Move 1) until this is approved.

**Pending decisions (PM / user):**
1. W-01 is 1.7% at Move 1. Should the Bearer Move go to 2 or 3 (v4.3 had W-01 ~47% at Move 3), or should another Portal lever be tried? The blocker rule is worth measuring again together with a higher Move.
2. Keep or remove the study flags once that is decided.

**Next:** step 3, the GUI implementation, after the PM's go-ahead. Sources:
- `docs/ui/gui-prototype.html` (the approved reference);
- `docs/ui/gui-plan.md`, its "Uygulama kuralları (2026-11-20)" section.

Do it in three sub-steps, each a stable point with screenshots. No emoji in the game, and no assumptions about the M8 art.

## Handoff (2026-11-12)

**State:** GDD v4.1 (6cf9a9c); the master copy is `C:\Users\Dev\Documents\GDD.md`, kept identical to `docs/GDD.md`. The code implements v4.1: the Portal Bearer spawns next to the own unit closest to the Portal (or next to the tower if that unit has no free neighbour), has Move 3 and is nimble. All v4.0 reviewer clarifications are applied. 623 engine tests green, PlayMode 63/65 (2 seed-sampling tests skipped), console 0 errors. Working tree clean. No push.

**Sim 1×1000 (v4.1):** A 55.7% (CI 52.6–58.8, slightly above the 45–55 target), median round 10, 20.7% reach round 20, W-01 79.6%, max AI decision 113 ms. Compared with v4.0: W-01 17%, median round 20.

**Open (waiting for the user / PM):**
1. Human test of v4.1 on the device.
2. Optional rule "only Bearers may stop on the Portal" (not decided).
3. Quest redesign (announced by the user).
4. Seat A is back above 55% now that the Portal works again; revisit with the human tests.
5. Device-check notes:
   - stat tags overlap when units stand close;
   - the ♠ and † glyphs;
   - no Assassin landing hint on move-attack;
   - floating labels overlap on a double heal.
6. M8 art phase later.

**Dev decisions for v4.1 where the GDD is silent — confirmed by PM (2026-11-12).** Possible later refinement: when the closest unit is boxed in, try the next-closest units before falling back to the tower.
- Bearer spawn cell: a free cell next to any of the own units tied for closest to the Portal. Ties are broken by distance to the Portal, then by board index as the owner sees the board.
- If the closest unit is boxed in, the Bearer goes straight to a cell next to the tower; the next-closest unit is not tried.
- The Bearer never spawns on the Portal itself.
- The "own unit" used for the spawn rule may be any unit except the Bearer, Flyers included.
- The spawn cell must be free for a ground unit, so Lava is allowed.
- Accepted inference: the spawn cell shows where the owner's front unit stands. The Leak B actor-side scramble skips that case.

**How work runs now (user rules):**
- The user talks only to the **HexPortal PM** session; Dev sessions report to the PM via SendMessage and do not write summaries to the user. If no PM session exists, ask the user directly.
- Plans, GDD decisions and numbers are approved by the PM (user delegated). Permission widening, blocked actions, push and package installs stay with the user.
- Work in small phases. At the end of each phase reach a **stable point** (all engine tests + UI regression suite green, console 0, tree clean), report once, then **do not touch the working tree until the PM sends "devam"** (the user builds the APK themselves from the Editor).
- **No APK/build** unless the user explicitly asks.
- Be token-economical: few agents, gdd-reviewer only at the end of big steps, Sim at most 1×1000 and only when asked, short reports, ≤3–4 screenshots.
- Never assume which character becomes what in the M8 art phase; visuals and names stay configurable in `ArtCatalog.cs`.

Notes from M4 (still valid):
- Entry point: `Match.Create(seed)` → setup commands → play. `GetLegalCommands` covers setup and play; `TurnTimeoutCommand`/`SetupTimeoutCommand` are client-clock commands and not listed.
- `PlayerView.For(state, p)` is the AI's only input (AI-01). `GameState.Clone()` exists. `EventFilter.For(events, p)` gives per-player events.
- Leak tests: `MatchTests` (field scan + indistinguishability, observer/actor side). The heavy check in the 200-match test runs on seeds with (seed + offset) % 20 == 0; offset 0 by default, `HEXPORTAL_HEAVY_OFFSET` selects another subset (all 20 offsets passed for M4b).

**Working rules:**
- Plan approvals and GDD decisions come from the "HexPortal PM" session via SendMessage. GDD updates arrive as `C:\Users\Dev\Documents\GDD.md`; copy it, check the diff, and commit separately as `[docs] ...`. (`HexPortal-kit.zip` is an old snapshot; the repo is the source of truth for process files.)
- Flow per milestone: plan → approval → tests first → implement (rules-engineer) → `dotnet test` green → gdd-reviewer → PROGRESS → Unity check → commit → summary to PM and the user.
- **Unity check:** see CLAUDE.md → Commands (`hexportal_refresh` → `recompile` → `console_status` clean). New `.cs` files get their `.meta` from Unity automatically; commit them.
- Git identity is `ehza1` (repo-local config, set by the user); never change git config. No push. Python is not installed on this machine.

**Post-build checklist (Android):**
- `git status -- .` and `git diff -- ProjectSettings Assets/Settings` after every build.
- `ProjectSettings/UnityConnectSettings.asset` `m_Enabled` flips 0→1 on Android builds: revert it with `git checkout --` (the Editor keeps it in memory, so it can come back). `PostBuildChecks` in Assets/_Project/Editor/BuildGuards.cs logs a warning when it is on.
- Builds/ is git-ignored; the APK is never committed.
- After PlayMode test runs: revert `runInBackground` in ProjectSettings.asset and delete leftover `Assets/InitTestScene*.unity` files.
- Never add packages (e.g. com.unity.purchasing came in on 2026-10-04 from the Editor, not from us; the user had it removed). Check `git diff -- Packages` before every commit.

**Theme / art (M8 prep):** every visible item comes from `Assets/_Project/Game/Theme/ArtCatalog.cs`, keyed by Core code names (UnitClass, card/quest/passive/event ids, Biome, Marker). To restyle a character change only its `Units` entry: Name, OwnRef (possessive for notices), letter, Icon, Ability text, Model recipe (in `GrayboxModels.cs`, later a prefab) and ModelScale; numbers always come from Catalog. Biome colours: `Biomes`; marker colours/props: `Markers`; card/quest/passive/event names and texts: `Items`; future sounds: `EventSounds`. Rules and Core names never change. `ArtCatalogTests` checks every key has an entry. `Strings.cs` holds UI chrome only.

**Open notes:**
- U-28 "görüşünde" is implemented as the owner's Visible set (V-11). With the current Catalog every unit's range is within its own Sight, so both readings behave the same. No GDD change for now; revisit if Sight or range values change.
- The main scene is `Assets/Scenes/Main.unity` (not under `_Project/`); it stays there.

## HUD layout (v4.0)
- Touch targets stay ≥ 48 dp (144 units at the 1080-high reference on a 360–430 dp phone); a small icon gets transparent padding up to that size, and neighbouring targets keep ~8 dp of space between them — https://support.google.com/accessibility/android/answer/7101858
- Frequent controls go where the thumbs rest. In landscape with two hands that means the bottom-left and bottom-right corners: Market/blind draw and End Turn on the right, quests and the Mana/Energy gauges on the left. The top corners hold small read-only gauges (towers, round, timer, opponent) plus pause, which is rarely used — https://www.smashingmagazine.com/2016/09/the-thumb-zone-designing-for-mobile-users/
- The HUD root is inset by `Screen.safeArea` (notch / punch-hole) and re-applied when the safe area or orientation changes. The board fills the middle and is no longer framed by full-height side columns.

## Open items / blockers
- The template assets (`Assets/TutorialInfo`, `Assets/Readme.asset`, `Assets/Scenes/SampleScene.unity`) are still in the project; they can be deleted.
- Repo layout: the git root is the parent folder `Project-Card-Game/`. This Unity project is `HexPortal/`; `Project Card Game/` is the old 2022.3 prototype and is not used.

- **M6 GATE — CLOSED (2026-10-01, PM):** the pipeline runtime server only starts if `ProjectSettings/Packages/com.unity.pipeline/RuntimePipelineConfig.json` has `enableInBuilds: true` (absent here, default false); even then it binds 127.0.0.1 only, rejects non-loopback peers, checks Host and needs a bearer token. Dev builds are allowed. To do in M6b BEFORE the first Android build: a test asserting the config is absent or disabled, and an Editor build preprocessor that fails an Android build if it is enabled. ENABLE_RUNTIME_PIPELINE stays forbidden.
- **M5 performance:** `EventLog.Add` recomputes both Visible sets and runs fog `UpdateMemory` (2×59 cells, linear `UnitAt`/`TowerAt`) on every event. Fine for tests; profile before the 1000-match Sim with AI cloning (M4a review).
- **M6 (PlayerView, D2):** add the player's own quest progress to PlayerView for the UI (e.g. Hunter 1/2, Siege 3/5, hold streaks). The Hunter counter shows only deaths the player SAW; completion is still checked with the real count (completion is public).
- **Faz 3 (online):** Unit ids must be per-view in online play. Sequential ids let the opponent count deployed units (accepted offline, M4a K2).

## Decisions
- 2026-10-02 — v3a (PM): B-22 map test limits on the 127-cell board are mean cluster ≤ 7.5 AND mean largest cluster ≤ 20 over seeds 1–1000 (measured 6.65 / 16.7, max 25); first-attempt validity 98.3%, max 3 attempts, all distinct; event targets min E-10 45 / E-11 54 / E-12 45. Random test players now advance toward the enemy tower in half their moves (legal list only); replay tests stop on IsOver (W-03 draws exist).
- 2026-10-02 — GDD v3.0 implementation (PM, S1–S6): an attack after a move is also an attack trigger for U-27/U-28; no overwatch after a move (move / move+attack / attack / overwatch); a unit can attack after a Wind Step–extended move; deployed and P-01-returned units still cannot act that turn; with the 8 setup Mana fewer units are placed and the hand stays large, draws are skipped while it is ≥ 6 (D-07 unchanged); B-23 band is r ∈ {−4,−3,−2} and mirrors. Plan v3a board → v3b rules → v3c client; no APK/build until the user asks. The user delegated approval of PM requests (incl. .claude edits) to the PM.
- 2026-10-01 — Allowlist (user-approved): `hexportal_client_state` (read-only) and `hexportal_client_press` are allowed without a prompt. client_press only works in Play mode (explicit EditorApplication.isPlaying check) and only changes in-memory match state; no project file changes. `hexportal_android_settings` stays outside the allowlist (it writes ProjectSettings with --confirm; check git diff after each use).
- 2026-10-01 — M6 plan (PM): M6a hotseat playable in the Editor, M6b AI mode + polish + Android. Hotseat camera rotates 180° per player at handoff; graybox shapes; Turkish UI strings in one file; AI pacing ~0.5 s/move; timer on in hotseat, off vs AI by default; plan arrows (UX-10/T-12) moved to M7; Android temp: com.hexportal.prototype, "HexPortal", min API 26, ARM64 (to be confirmed with the user before the build); adb install only after asking the user.
- 2026-10-01 — M5 balance (user decision): no Catalog/GDD numbers change for now; seat balance, Portal dominance and match length are revisited after the M6 human tests (GDD §18 open question). Measured 7 variants × 4000 games (docs/balance/M5-2026-10-01.md); the only lever beyond noise was A's round-1 Energy 3→2 (with hold 3: A 54.4%; plus B Mana bonus 2: A 53.8%). B +1 round-1 Energy had no effect; hold 3 only shifts timing (median 6→7), W-01 share stays ~89%. Raw JSONs stayed in the session scratchpad, not in the repo.
- 2026-10-01 — M5a (PM D1): the AI belief copies the terrain of never-seen cells from the mirror cell (B-04; events change mirror pairs); a human can infer the same, so keeping Hidden cells hidden after events (E-05) is only a visual choice.
- 2026-10-01 — M4b (GDD v2.9/v2.10): P-01 returned unit can't act that turn and a poison death at turn start returns only at the next own turn start; Q-16 failure is revealed at the owner's next turn end or round 6 end; P-06 only on a stop; W-01 needs the Portal already open at the turn end of the wait and the same unit; E-04 announcement by terrain only, occupancy at resolution; E-05 Hidden cells stay Hidden, ghosts removed on E-10/E-12 cells. Accepted inherent inferences (Leak B exceptions): resolution skips, P-01/Mirror cells among empty home cells, W-03 criterion 3, public completion of position quests.
- 2026-09-30 — S-08 implementation (PM): until both players finish setup, PlayerView shows the opponent's hand count as the dealt count (9); the live count only after both finish. Leak tests check event positions too (only exceptions: TrapTriggered cell, C-33; push stop cell, V-11) and the observer side of event indistinguishability. EventFilter fails closed on unknown event types.
- 2026-09-30 — M4a implementation decisions (PM, not GDD): timeout draw is blind, else the first non-empty Market slot; the 3rd timeout ends the game at once; a trap owner doesn't learn the victim or damage unless the unit is visible; a ghost is dropped when the same unit is seen elsewhere, own units are never ghosts; visible enemy units show Health, effects and overwatch but not action flags or Rider-moved-last-turn; a played support card is shown to the opponent only if its target is visible; splash kills being inferable from the public hand count is accepted; sequential unit ids are visible (Faz 3 note). Event indistinguishability is tested on the player's own commands with opponent hand/quest/passive scrambled.
- 2026-09-30 — Unity CLI allowlist (user-approved): `.claude/settings.json` allows only read-only/reversible verification commands (status, hexportal_refresh, recompile(_status), console(_status), editor_status/play/stop, capture_game_view, get_player_settings, list_tests, run_tests, test_status). `eval`/`eval_file` always need approval. `hexportal_refresh` lives in `Assets/_Project/Editor` (asmdef HexPortal.Editor, Editor only). New files get their `.meta` via refresh without a user click (verified). Game view is set to a 1920×1080 fixed size for captures (Editor-local state, not in git).
- 2026-09-30 — GDD v2.5: landscape orientation. PlayerSettings: AutoRotation, Landscape Left/Right only (a28e36f). The earlier "Portrait" setting and the Main.unity build scene had never been saved to disk; both are now persisted.
- 2026-09-30 — Security: `unity command eval` / `eval_file` only run C# we wrote and read before the command. Every change made through the Editor is reviewed with `git diff` before a commit.
- 2026-09-30 — Unity CLI bridge: `com.unity.pipeline` pinned at 0.8.0-exp.1 (the AI Assistant/Inference packages were removed; not needed). Release player builds only get `Unity.Pipeline.Attributes` (harmless attributes); the other runtime assemblies are constrained to `UNITY_EDITOR || ENABLE_PROFILER || ENABLE_RUNTIME_PIPELINE`. `ENABLE_RUNTIME_PIPELINE` is NEVER defined in this project.
- 2026-09-30 — GDD v2.2 (B-22 seeds per biome + balanced growth, B-23 wellspring not next to a rune, B-24 retry continues the same RNG stream).
- 2026-09-30 — The map RNG is `new Rng(seed ^ MapStreamSalt)`; later streams (deal, draws) must use a different salt. `GameMap.Set` is internal (engine only).
- 2026-09-30 — B-05 has no M1 test: it is data-only (board data is never transformed per player); the 180° view is the camera in M6.
- 2026-09-30 — GDD v2.3 (U-03 nothing blocks archer lines, U-05 heals stack, U-11 Guardians never covered) and v2.4 (V-11 visible-information principle: cover only from Guardians Visible to the attacking side; push/teleport never trigger shots).
- 2026-09-30 — M2 architecture: Engine.Apply validates with the same functions as GetLegalCommands; illegal commands throw without changing state. State setters are internal (tests compile Core sources). Tower shots and overwatch use the shooter owner's Visible set.
- 2026-09-30 — Unity check: Logs/Editor.log must show a compile after the last Core edit with no "error CS", and every new file needs its .meta before a commit.
- 2026-09-30 — The main scene is `Assets/Scenes/Main.unity` (not under `_Project/`); it stays there. It is the only build scene; Portrait and Input System are set in Player Settings.
- 2026-09-29 — A new Unity 6.6 URP project in `HexPortal/` (no in-place upgrade of the 2022.3 prototype). Kit files live in `HexPortal/`.
- 2026-09-29 — GDD v2.1: character cards have no rarity (UX-07); a tower shot always deals 2 damage (U-27).
- 2026-09-29 — `Tools/Core.Build` (netstandard2.1) is built by `dotnet test`, so Core API use that Unity doesn't have fails the test run.

## Session log
- 2026-11-24 — (Dev 2) GUI 3.4 polish: scrim + compact 2-column pause menu below the turn bar, main menu same style, Market drawer below the event log and content-height (Yenile at the row end), card names auto-shrink 20→14 then wrap to 2 lines, one-line chips. PlayMode 74/76 (2 skipped). Ready for device test.
- 2026-11-24 — (Dev 2) GUI 3.3: Market drawer on the left (toggle-only button, outside tap closes and is consumed, 3 vertical cards + face-down blind draw + refresh), detail panel on the right edge with a permanent off-centre camera shift, grouped vertical hand (Tuzak|Karakter|Buff/Debuff) with chips, prototype-styled menus, one-line legend, compact Torch. GDD v4.5 text (U-10/C-18/P-06) committed. PlayMode 72/74 (2 skipped).
- 2026-11-24 — (Dev 2) GDD v4.5: U-44 Move 2; W-01 only the Bearer may stand on the Portal (Movement.MayStandOn: moves, move-attack approach, C-18 push stops one cell earlier + collision, Assassin landing; deploy/teleport/trap already excluded; P-01/Mirror home-only). AI blocker logic removed; study flags removed except --tower-health. GUI 3.2: right detail panel (fixed size, auto-fit 3D preview), compact tags with overlap avoidance, dev overlay behind a Settings toggle. 634 green, PlayMode 69/71. Sim 1×1000: median 15, W-01 37.3%, W-02 38.1%, W-03 24.6%, A 51.7%, max 112 ms. Open: GDD text C-18/U-10 still says non-Bearers may stand on the Portal.
- 2026-11-24 — (Dev 2) GUI 3.1: angled camera (51°), anchored HUD skeleton, tower-icon profiles (active grows), drawn icons (Icons.cs, no emoji/pictographs; test), Mana/Energy icon+colour everywhere, HP value on unit tags. PlayMode 66/68 (2 skipped). Sim A (Move 2 + bearer-only-portal, 1000): median 15, W-01 36.9%, W-02 37.9%, W-03 25.2%, A 51.9%, max decision 907 ms. Next: 3.2 detail panel, 3.3 market/hand/menus.
- 2026-11-20 — (Dev 2) v4.4 step 2: Bearer Move 1 (Catalog + tests, AI escort reach = Move). Sim 1×1000: median 20, W-01 1.7%, W-02 50.9%, W-03 47.4%. Study flags --bearer-only-portal, --bearer-move (Sim-only reflection), --tower-health; none meets targets alone (Move 2: W-01 18.6%). 623 green, PlayMode 65/67.
- 2026-11-20 — (Dev 2) v4.3 closed: AI siege + Portal contest default (flags removed, SiegeThreat 500 fixes AI02), Sim contest diagnostics restored, UI-suite red was Editor state not code. 623 green, PlayMode 65/67 (2 skipped). Sim 1×1000: median 13, W-01 49.8%, W-02 27.2%, W-03 23.0% (24.2% reach r20; 142/230 end with a blocker on an open Portal), A 53.4%, max decision 135 ms.
- 2026-11-12 — (Dev 2) GDD v4.2: U-44 Bearer spawns on the free tower neighbour closest to the Portal (no tower → none). Tuning flags (default off): Sim --tower-health H, AI --ai-siege (AiTuning.Siege); contest metrics in Sim. 4×1000 study: median round 20 in all runs, W-02 ≤3.5% — towers are barely attacked; siege flag v1 made it worse. 623 green, PlayMode 63/65.
- 2026-11-12 — (Dev 2) GDD v4.1. U-44 Bearer: spawns next to the own unit closest to the Portal (tower fallback), Move 3, nimble. Respawn uses the same rule; P-01 does not revive it; it takes Lava damage on spawn. Reviewer fixes:
  - C-18 push vs Flyer (a/b);
  - an Assassin on overwatch hits adjacent targets only;
  - no second torch on the same cell;
  - leak tests for the Assassin landing, the torch-out notice and a hidden Flyer;
  - U-40/U-41/B-16 tests.
  The AI escort is adapted (the Bearer jumps over its escort). 623 green, PlayMode 63/65 (2 skipped). Sim 1×1000: A 55.7%, median round 10, 20.7% reach round 20, W-01 79.6%, max decision 113 ms.
- 2026-10-09 — (Dev 2) GDD v4.0 phase 3: U-40 Gatherer (Rune +1 Mana / Wellspring +1 Energy, Gatherer only), U-41 Besieger (tower 50 + U-20 bonuses), U-42 Assassin (melee leap 1–4, returns on kill, else nearest free cell next to target), U-43 Flyer (passes terrain/units, stops on river/lava, immune to melee), 54-card pool, 6 dealt incl. a Gatherer. AI: Bearer escort (A/B: W-01 16.7% vs 12.7%), new-class scoring, AI-05 max 634 ms (Sim on server GC). Client: graybox models, teal river, Assassin landing hint, Besieger tower damage. 607 green, PlayMode 63/65 (2 skipped). Sim 1×1000: A 47.2%, median round 20, W-01 17.1%, 80% reach round 20.
- 2026-10-09 — (Dev 2) GDD v4.0 phase 2: D-05 turn-start + 1-Mana manual Market refresh (also before the draw), C-18 collision 20 (also 0-cell push), Mountain/River/Lava (B-14…B-16; river in TwoCorridors, lava in RockyRing; lava only on stop + owner turn end, no Q-12), V-12 torches (leak-tested), W-01/U-44 Portal Bearer (spawn next to tower closest to Portal, respawn next own turn start, no P-01). Client: refresh/torch buttons, river/lava tiles, Bearer model, marker enum alias fix. Validity 99.2/99.2/98.8/98.0%. 580 green, PlayMode 59/61 (2 skipped). Sim 1×1000: A 52.1%, W-01 31.3%, median round 20 (AI can't escort the Bearer; phase 3), max AI decision 1.2 s.
- 2026-10-09 — (Dev 2) GDD v4.0 phase 1: compact HUD (corner chips, thumb-zone actions, ≥48 dp targets), Screen.safeArea inset, fixed card rows (no overlap), "Kart çek" call + "El dolu" notice, T-11/AI-06 pre-pick removed (Market off on the opponent's turn), V-04 home zone only (template rock/Void fogged, PlayableCells public for framing), U-31 rest +10, per-class obstacle tests (U-07 was already correct). 539 green, PlayMode 56/57 (1 skipped).
- 2026-10-08 — (Dev 2) GDD v3.4 / user feedback #4: input root cause (InputForUI re-sends PointerDown on touch move → board pointer count stuck at 2 = fake pinch, card drag cancelled by stale-press heal); one InputMode machine for all phases incl. setup; UiInputSuiteTests (16 simulated-touch tests, ~47 s) must be green before every commit (CLAUDE.md). UX-16 exclusive panels, Quit, zoom/pan kept per side, rune/wellspring edge ring + tag chip. T-05 v3.4 automatic approach (shortest path → own biome → board index as the actor sees it), one MoveAttack per target. 100-scale Catalog, P-02 +10 (PM). 499 green, PlayMode 52/53 (1 skipped). Sim 1×1000: A 59.3%, median 9, W-01 92.4%, hits to kill Archer 2.8 / Mage 3.0 / Healer 3.1 / Rider 3.7 / Guardian 5.0, tower 7.1 per 250; Q-13 1.9% (likely AI not attacking towers; after user test).
- 2026-10-05 — (Dev 2) v3c client committed (0efa7dd). Unrequested com.unity.purchasing 5.4.4 (+ Assets/Resources/BillingMode.json, UnityConnect on) appeared 2026-10-04 12:20 from the Editor; removed per user, packages re-resolved, no purchasing in Library. Stable: 475 engine tests, 23/23 PlayMode (incl. full AI match), console 0 errors. Untracked Assets/Settings/Build Profiles/Android™.asset (Editor Build Profiles window) left for the PM to decide.
- 2026-10-08 — (Dev 2) GDD v3.3 item 4: radius-7 board (169), Void marker, 4 templates by seed % 4 (Plain / RockyRing / IndentedEdges / TwoCorridors), template rock + Void Explored for both at start (V-04 exception; E-10 rocks keep fog). First-attempt validity 99.2 / 98.8 / 98.8 / 96.0%, Portal reachable from every home cell. Cluster limits scaled by N/73.5 (PM). Replay coverage loop up to 1200 steps until the first attack (PM). Client draws/frames playable cells only. 494 green, PlayMode 36/37 (1 skipped). Sim 1×1000: A 53.0%, median round 8, W-01 95.8%.
- 2026-10-02 — (Dev 2) v3b (GDD v3.1/v3.2): single MoveAttackCommand (2 Energy, arrival triggers first, attack cancelled if the unit dies/moves or the target becomes invalid), Charge only on move-attack, setup Mana budget 8 (S-05/S-06), v3.1 numbers, computed event rounds (4,7,10,13,16), U-30 Catalog test, effective Attack in PlayerView, view-only Preview (move-attack targets, UX-10 ranges), AI move-attack + budget setup. 472 green (~85 s), Unity compiles. Sim N-vs-N: seat A 57.5–60.3%, W-01 ~96%, median round 9, ~3–4.5% reach round 20, 3.1 units killed/game, hits to kill Archer 2.2 / Healer 2.3 / Mage 2.2 / Rider 2.7 / Guardian 3.9.
- 2026-10-02 — (Dev 2) v3a new board (GDD v3.0): radius-6 hexagon, 127 cells, axial Board, Catalog v3.0 board numbers + SetupMana 8 + MinPlacedCharacters 1, faster fog/visibility (same outcomes), tests migrated (list in the v3a report), hex-grid skill rewritten. 455 green (~51 s), Unity compiles. Next: v3b rules (T-05 move+attack, S-05 setup budget, v3.1 numbers, effective Attack, move+attack preview).
- 2026-10-02 — (Dev 2) M6c device-test fixes: no Physics dependency in Game/ (procedural meshes, no colliders, plane picking; fixes the device SphereCollider/CapsuleCollider error spam), pooled unit visuals, board-size-independent zoom/pan/pick, ≥64 dp targets, off-button reasons, compact icon HUD, Health bars + effect chips, event notices + 4-line log, C-05 replacement confirm, Development error counter overlay. 451 green, PlayMode 15/15. New Development APK (~55 MB). Open: effective Attack is not in UnitView (tag shows base Attack); UX-10 range view on the opponent's turn. Design decisions (rules, board size, move ranges, setup limit) pending from the user via PM.
- 2026-10-01 — (Dev 2) APK size 41.3 → 55.7 MB between the two Development builds: user assets identical (4.0 MB, same Resources list), no AI-package remnants; the APK is dominated by native libs (libunity 16.5 MB, libil2cpp 14.4 MB compressed, dev builds keep debug info). The second build reused an incremental Gradle project (5 s vs 81 s), most likely packaging/compression of the native libs differed; the first APK was overwritten, so a file-level diff is not possible. Check again on the next clean build; a Release build will be smaller.
- 2026-10-01 — (Dev 2) M6b: ControlZone in PlayerView (48dc035), AI mode, gate guards, Android settings, Development APK. The Android build flushed UnityConnectSettings m_Enabled 0→1 (reverted), plus URP/Graphics serialization defaults and Input System preloadedAssets (kept). Build target is now Android; reset the Game view to 1920×1080 for captures.
- 2026-10-01 — (Dev 2) M6a: D2 (400b80a) and hotseat client (unity-client-dev). Verified in the live Editor with captures through setup A/B and the first turns; result screen covered only by PlayMode test. Gaps: PlayerView has no Control Zone set (client highlights only legal targets), hexportal_client_state is not allowlisted (user decision), ghost transparency shader variant may be stripped in builds.
- 2026-10-01 — (Dev 2) M5b: AI fixes (P-04 belief, light-state guard, stricter arch scan, seat-symmetric tie-break, enemy Rider charge), Portal-defence weights, Sim tool + runs. gdd-reviewer: OK to commit, M5 criterion (A 45–55%) not met. Minor follow-ups: exclude view-only events from Sim's never-triggered list, count pre-picked draws, mirror test for deploy/push, seed arithmetic checks, P-04 comment wording, arch-scan array/tuple/cast patterns.
- 2026-10-01 — (Dev 2) M5a implemented (rules-engineer). gdd-reviewer: OK to commit; major for M5b: belief assumes a revealed enemy P-04 is unused (AI stops pressuring the tower). Minor: PlayerView.For should reject light states, arch-scan line loopholes, AI-05 timing check, seat-asymmetric tie-break, enemy Rider charge unknown.
- 2026-10-01 — (Dev 2) M4b implemented (rules-engineer). gdd-reviewer: no blocking, OK to commit; follow-ups R1–R5 (PM, v2.10), C1/L1 (v2.9) and leak-test tightening applied. Tightened checks found no Core leak (one missing test exclusion: observer overwatch Mage splash). Planted leaks (unrevealed passive in view, UnitRevived to all) caught. 412 green, Unity clean.
- 2026-09-30 — (Dev 2) M4a implemented (rules-engineer). GDD v2.8. gdd-reviewer: first pass no blocking (leak-test gaps fixed: position checks, observer-side indistinguishability, fail-closed filter); follow-up pass OK to commit. Planted leaks (raw hidden→visible move, hidden EffectExpired, hidden UnitHealed) were all caught. Accepted extra Leak A exception: Revealed.Cell of a hidden attacker that dies in the same command (V-08). 347 green, Unity clean.
- 2026-09-30 — (Dev 2) M3 implemented (rules-engineer, 88 new tests), GDD v2.6/v2.7 clarifications (S1–S8, A1–A7, Mirror → no shots). gdd-reviewer: no blocking; major (Mirror-teleported unit drew overwatch) fixed with two U-29 tests; nits: unused `ArrivalKind` parameter kept as the U-27 hook, redundant Visible checks in Control Zone kept as a guard. 287 green, Unity compile clean.
- 2026-09-30 — (Dev 2) Process docs moved to live Editor verification (3510e35), GDD v2.5 landscape (ee21bba), landscape switch + AI leftover cleanup (a28e36f), CLI allowlist + hexportal_refresh. Next: M3 plan.
- 2026-09-30 — (Dev 2) Unity CLI bridge: AI packages removed, `com.unity.pipeline` 0.8.0-exp.1 installed (35f9d3a). Smoke test, Editor unfocused the whole time: refresh (`eval AssetDatabase.Refresh()`) + `recompile`/`recompile_status` pick up disk edits and compile without a user click (verified with a temporary comment in Bootstrap.cs, then reverted); `console_status` (groundTruth counts, compilationFailed) works, `console` entry buffer only holds logs from after the session starts; `eval` works; `editor_play`/`editor_stop` work, UIDocument label reads "HexPortal M0"; `capture_game_view` includes UI (`screenshot` renders the camera only, no overlay UI); `list_tests`/`run_tests` work (0 Unity tests in the project; `unity test` can't run while the Editor has the project open); `get_player_settings` + eval read Portrait, activeInputHandler=1 (New), IL2CPP, Android. From now on the Unity compile check is: `recompile` → `recompile_status` = completed → `console_status` compilationFailed=false, consoleErrors=0.
<!-- Newest first. One line per session: date — what was done — what is next -->
- 2026-09-30 — M2 implemented (rules-engineer) + V-11 change; gdd-reviewer two rounds, no blocking issues. 197 tests green. Unity plugin (unity-cli) not visible in this session. Next: M3 (cards) plan.
- 2026-09-30 — M1 implemented (rules-engineer): Hex, Board, HexSearch (canPass/canStop), Rng (xorshift64*, unbiased), GameMap, MapGenerator, MapValidator; 130 tests green. gdd-reviewer: no blocking issues; fixed stream salt, internal Set, strict distinct test, retry-stream test, comments. Next: Unity check → M1 commit → M2 plan.
- 2026-09-30 — User verified M0 in Unity (no compile errors, label shows). M0 committed with .meta files (4c32ad7). Next: M1 plan.
- 2026-09-29 — Kit v2.1 installed in the new HexPortal Unity 6.6 project. M0: Core/Game asmdefs, Definitions.cs + Catalog.cs (all GDD v2.1 numbers), Engine.Tests (82 green: Catalog + architecture), Core.Build, Sim stub, runtime Bootstrap (portrait camera + UI Toolkit "HexPortal M0" label with Resources theme). gdd-reviewer: no blocking issues; the major finding (netstandard2.1 check) and the minor/nit findings are fixed.
