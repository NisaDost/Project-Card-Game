# PM notes (HexPortal)

Durable memory for the PM role. Decisions themselves live in the GDD changelog and `docs/PROGRESS.md` → Decisions; this file keeps **user preferences, working agreements and rationale** that aren't written elsewhere. Newest first inside each section.

## User and working agreements
- The user is the game's owner/designer; communicates in Turkish. Likes short, plain summaries with: what changed, what to check on the device, what decision is needed.
- The user talks **only to the PM**; Dev reports to the PM. (2026-10-05)
- The user delegated plan/GDD/number approvals to the PM ("patron sensin"); also told Dev that PM requests need no separate user approval (2026-10-02). PM must still not use this to widen permissions or bypass blocked actions.
- **No APK/build until the user says "APK üret"**; the user usually builds from the Editor (Build Profiles). At each stable point the Dev stops until "devam". (2026-10-02 / 2026-10-09)
- **Token economy matters**: usage limits interrupted work several times. Prefer fewer agents, no polling, short messages, Sim only when needed. (2026-10-05)
- Git identity is `ehza1` (repo-local, set by PM with the user's OK). No push unless the user asks.
- Unrequested packages are removed (Unity IAP appeared from the Editor once; user: "ben eklemedim, kaldırın").

## Design direction (rationale)
- **Match target (user, 2026-11-12):** ~10 min with a real player and **contested**; shorter matches/fewer rounds were NOT wanted. Portal and tower wins roughly equal; the player should pick Portal or tower push depending on the situation; tower defence matters (no tower → no Bearer → loss).
- **Bearer spawns in front of its own tower** and must cross the tower–Portal path (user corrected v4.1's frontline spawn, 2026-11-12). v4.5 (2026-11-24): Move 2 + nimble; only the Bearer may stand on the Portal (the user tried Move 1 in v4.4; Portal wins fell to ~2%).
- **No emoji in the game**: drawn or ready-made icons only (emoji OK in HTML prototypes). The GUI follows the approved `docs/ui/gui-prototype.html`; detail panel on the right; tower icon as the profile avatar.
- **GUI:** the user shared reference GUIs (Faeria, Tails of Iron-like hex tactics, a mobile hex RPG, a colony card game). Before any GUI implementation, the PM delivers a pros/cons table, a plan and a mockup for approval.
- **Art phase (M8) later**: UI, character names/models and sounds will be replaced; rules and stats stay. Never assume which class becomes what (the user's "Mage → Llama" was only an example). Sound waits for M8.
- **Balance is decided after human tests**, not from the greedy AI alone (user, 2026-10-01). Sim is a signal; the AI is one-step greedy and plays the Portal badly.
- **Landscape** only (user, 2026-09-30). Board is a **hexagon**, not long/thin; the user wants reaching the Portal to be hard and maps to vary (4 templates).
- **Resources**: Rune = +1 Mana, Wellspring = +1 Energy, only via the Gatherer; "Energy becomes scarcer than Mana as the game goes on" (user, 2026-10-09). Quests on these tiles accept any unit (quest redesign is planned).
- **Combat feel**: no one-shots (U-30); 100-scale numbers chosen as base damage ≈ HP ÷ desired hits (light 3–4, Rider 3–4, Guardian 5–7, tower 8–10).
- **Move-attack** is one action, approach tile chosen automatically (user found tile picking annoying).
- **Assassin is melee** (leaps up to 4, returns on kill); melee can't hit the Flyer (user, 2026-10-09).
- **Fog like Civ**: only the home zone is explored at start; explored-but-not-visible is dimmed.

## Open questions with the user (as of 2026-11-24)
- Device test of the GUI 3.4 / v4.5 checkpoint (checklist in PROGRESS). W-03 (round limit) 24.6% vs the <=20% target: tune after the human test. P-06 Portal Bekcisi is weaker since v4.5: watch it.

## Older open questions (2026-11-11, mostly resolved by v4.5)
- Portal Bearer balance: W-01 was 17%, 80% of games reached round 20. **User chose (2026-11-11) options 1+2 → GDD v4.1:** spawn next to the friendly unit closest to the Portal, Move 3 + passes units. Still open: "only Bearers may stop on the Portal" (option 3) if the Portal stays too hard after the user's test.
- Seat A advantage: was ~57–59%, at 47% after v4.0 phase 3 — recheck after the Portal change.
- Quest redesign (the user plans it).

- 2026-11-20: Kullanıcı GUI prototipini onayladı (docs/ui/gui-prototype.html + gui-plan.md "Uygulama kuralları"). GDD v4.4: Taşıyıcı Hareket 1 (yeniden Sim gerekli). Dev sırası: v4.3 açıkları → v4.4 Sim raporu → GUI (3 alt adım). Yerel Dev oturumu artık "HexPortal Dev 2 [01bfed]".

- 2026-11-24: GDD v4.5 onaylandı (Taşıyıcı Hareket 2, Portalda yalnız Taşıyıcı). GUI 3.1–3.4 tamam. Kararlı checkpoint: tag checkpoint-2026-11-24 (wip/v4.3). Sıradaki: kullanıcı APK cihaz testi, sonra düzeltmeler + W-03 ayarı, sonra main birleştirme.
