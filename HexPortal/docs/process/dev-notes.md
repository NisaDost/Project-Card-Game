# Dev notes (HexPortal Dev memory)

Short, dated technical notes that are not in `docs/PROGRESS.md`. PROGRESS holds the decisions, the post-build checklist and the session log; read it too.

## Working rules (learned the hard way)
- 2026-09-30 — Questions go to the PM, not the user. The user delegated approvals, including edits to `.claude/` and CLAUDE.md, to the PM (2026-10-02). These still go to the user:
  - actions the permission system denied (never work around them);
  - `git push` only when the user asks (allowed in settings since 2026-12-06; the user used to push);
  - APKs/builds.
- 2026-10-09 — After every stable point, wait for the PM's "devam" before starting the next phase, even if the plan is already approved. The user builds from the clean tree in between. The PM had to say "DUR" twice.
- 2026-10-08 — The harness Stop hook (`.claude/hooks/test-gate.ps1`) runs the engine tests when Core/Tools change. It goes red while a background agent is halfway through a change; let the agent finish, don't "fix" around it.

## Unity Editor via Unity CLI (com.unity.pipeline 0.8.0-exp.1)
- 2026-09-30 — `AssetDatabase.SaveAssets()` (and any eval that saves) flushes ALL unsaved in-memory settings, not only yours. Review `git diff -- ProjectSettings/` after every such eval.
- 2026-09-30 — Run refresh and recompile as separate calls. A domain reload aborts an in-flight eval and logs a harmless pipeline "Thread was being aborted" error. Never trigger a reload inside eval.
- 2026-09-30 — Use `capture_game_view`, not `screenshot` (which misses overlay UI). The default Game view is tiny (~560×271); set a fixed 1920×1080 size (Editor-local) before captures. `capture_game_view` only writes inside the project: save to `Assets/Temp`, copy out to the scratchpad, then delete `Assets/Temp` (+ .meta).
- 2026-10-08 — A Core `.cs` change on disk while the Editor is in Play mode forces a domain reload mid-Play. `GameApp.Update` then spams NullReferenceExceptions (Match is null). Stop Play, restart it, and clear the console before checking `console_status`.
- 2026-10-08 — There is no seed control without eval; matches start with `Environment.TickCount`. For deterministic UI states use the test/debug hook `GameUi.NextSeed` or an Explicit capture-staging PlayMode test (`V34CaptureStaging`, `V40*CaptureStaging`), run with `run_tests --include_explicit true --filter <name>`.
- 2026-10-09 — Things the Editor creates by itself, which you must revert or delete before a commit:
  - `UnityConnectSettings.asset` `m_Enabled` 0→1;
  - `ProjectSettings.asset` runInBackground after PlayMode runs;
  - `Assets/InitTestScene*.unity`;
  - an empty `Assets/Resources/` folder + `.meta` (IAP leftovers);
  - in 2026-10-04, a whole `com.unity.purchasing` package. Never add packages; check `git diff -- Packages` before every commit.

## Input / UI Toolkit
- 2026-10-08 — The Input System's InputForUI provider sends PointerDown AGAIN when a touch moves, so one finger produces several downs. Count board pointers per pointer id and ignore duplicates; never treat a same-id down as a reset. Otherwise a moved tap looks like a pinch and input stays stuck until pause/resume.
- 2026-10-08 — Simulated pointer input does not reach an unfocused Game view. If the PlayMode UI suite fails partway with "no touch arrives" (often right after `unity open`), rerun it with the Editor focused before suspecting code.
- 2026-10-08 — The test Touchscreen in `PointerDriver` is one shared device for the whole session; removing and re-adding it between tests breaks UI pointer events.
- 2026-10-09 — `Enum.GetValues(typeof(Marker))` repeats aliased values (`Rock = Mountain`). Index per-enum arrays by `(int)value`, never by the position in GetValues.

## Tests and timings (2026-10-09)
- Engine tests: `dotnet test Tools/Engine.Tests --nologo`, 607 tests, ~2.5–4.5 min (the 200-match and leak tests dominate). Run once before a commit, not after every edit. A testhost can hold the DLL lock; wait for agents to finish.
- PlayMode: `unity command run_tests --mode playmode --async_tests true`, then poll `test_status` until `"status":"completed"`. About 65 tests, ~1–2 min; `UiInputSuiteTests` alone is ~47 s+.
- Two seed-sampling PlayMode tests normally skip (Q04 opponent-failed-quest, UX13/14 own trap). That is expected.

## AI / Sim
- 2026-10-09 — Sim: `dotnet run --project Tools/Sim -c Release -- --games 1000 --seed 1 --a normal --b normal --parallel` (~3 min). Output goes to `Tools/Sim/out` (git-ignored). The Sim uses server GC: with the default GC, parallel runs showed false AI-05 overruns (3.6 s) that were GC pauses. Serial worst case is ~31 ms.
- 2026-10-09 — The AI only sees `PlayerView`. The belief builds Void from `PlayableCells` and copies never-seen terrain from the mirror cell (B-04).
- 2026-10-09 — v4.0 balance status: W-01 17%, median round 20. The Bearer can't reach the Portal (crowded boards, Flyers blocking). This is waiting for the user's Portal decision; don't touch the numbers.

## Pending at 41b09df (waiting for PM "devam")
- gdd-reviewer v4.0 fixes, already decided by the PM and in GDD 2ca0cb0:
  - C-18 push vs Flyer (3a/3b);
  - the Assassin does not leap on overwatch;
  - the V-12 same-cell torch rule;
  - leak tests: Assassin landing, TorchExtinguished to the owner (accepted inference), hidden Flyer pass-through;
  - thin U-40/U-41/B-16 push-into-Lava tests;
  - stale comments: `Catalog.cs` LavaDamage, `Turn.cs` B-12;
  - a PROGRESS note on the accepted Assassin landing inference.
- These are applied together with the user's Portal balance decision.

## 2026-11-12 (v4.1)
- After `unity open`, the Editor is not focused and the PlayMode UI suite fails with "taps not arriving" (24 failures). Ask the user to click the Editor window once, then rerun. That produced all green.
- The "Pending at 41b09df" list above is DONE as of v4.1. Accepted inferences added to the Leak B scramble: the Bearer spawn cell (it shows the owner's front unit) and the Assassin landing cell (V-11 physical exception).
- An app restart kills background agents. Resume one with SendMessage to its id; its transcript and its uncommitted work in the tree survive.

## 2026-11-12 (v4.3, UNCOMMITTED, stopped because the user shut down)
- The working tree holds uncommitted work:
  - GDD v4.3: tower Health 200 and Q-14 140, tests updated;
  - the ArtCatalog text fix (texts built from Catalog, 2 new tests);
  - the round-2 AI study flags `AiTuning.Siege` / `AiTuning.Portal`, still OFF.
- Blocker: UiInputSuiteTests red (24 tests, taps not arriving) even after the user focused the Editor and `editor_focus` ran. Next step: compare against d0912b9 (stash, run the suite) to tell focus apart from a real regression.
- To do:
  - make Siege and Portal the default and remove the flags (PM decision);
  - fix or update `AI02_DefendsItsTowerWhenThreatened`, which fails with the flags on;
  - run the full engine tests and the UI suite, then commit.
- Mistake: `git checkout --` on AiTuning.cs/SimReport.cs threw away uncommitted round-2 edits. AiTuning was rewritten by hand and the SimReport `--ai-portal` option was restored, but its contest-diagnostics print section may be missing. Never run `git checkout` on files with uncommitted agent work.

## 2026-11-20 (v4.3 closed)
- The "UI suite red, 24 taps not arriving" problem was NOT a code regression. The same tree went from 3/27 to 27/27 between runs, and reverting the client files also gave a green run. It is Editor state, most likely Game view or focus after a domain reload or a reopen. If it shows up again, rerun the suite once more before bisecting.
- The round-2 AI (siege + Portal contest) is the default now. AiTuning has been removed. `AiWeights.SiegeThreat = 500` makes the AI remove threats next to its own tower first (AI02 test).

## 2026-11-20 (v4.4 step 2, paused)
- Bearer Move 1 kills Portal wins (W-01 1.7%). The Bearer spawns about 6 cells from the Portal and dies on the way. The blocker rule alone does nothing while the Bearer can't arrive.
- `--bearer-move M` changes the readonly `Catalog.PortalBearer.Move` by reflection, only inside the Sim process. It is a study shortcut; don't copy it into game code. `Movement.StudyBearerOnlyPortal` is a static study switch (default false) and does not cover pushes, teleports or Assassin landings.
- Stop Play mode and stop all agents before a pause. The Editor can stay open.

## 2026-11-24 (GUI 3.1–3.4)
- Drawn icons live in `Game/UI/Icons.cs`. A test forbids emoji and pictographs in every client `.cs`/`.uxml`.
- Detail preview: `Views/DetailPreview.cs` (an ortho camera on layer 31 at (5000, 0, 5000) renders to a RenderTexture, and the model is fitted from its bounds). The camera uses a permanent off-centre projection (`CameraRig.ScreenShift`); picking goes through the same matrix.
- Market drawer: a tap outside it is consumed by a root TrickleDown handler for that pointer id, covering the down, the repeated InputForUI downs, the moves and the up. Tests open the drawer by tap before drawing.
- Captures: `capture_game_view --width 1920 --height 1080` returns base64 (there is no `--path`). Decode it with `grep -oE '"base64":"[^"]+'` and `base64 -d`. The staging tests (`Gui33CaptureStaging`, `V42CaptureStaging`) hold UI states for capture and are run with `--include_explicit true --filter`.
- Stop old background agents before a new phase. A finished agent can still have background work that touches files.
