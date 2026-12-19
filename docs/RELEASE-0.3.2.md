# ScoreCenter 0.3.2

Competition selection: the settings dialog lets the user tick the competitions
that are offered when `MENU` is pressed, and `MENU` opens a selection dialog
instead of switching to the next competition.

## Changes

- `Source/ScoreCenterSettings.cs`: new setting `enabledLeagues`, a comma
  separated list of shortcuts (for example `bl1,bl2,ucl,esp.1`). Empty or
  missing means every competition. Unknown tokens and duplicates are dropped,
  the stored value is rewritten in menu order (OpenLigaDB first, then ESPN).
  New helpers `AllShortcuts()`, `GetEnabledLeagues()` and
  `FormatEnabledLeagues()`.
- `Source/ScoreCenterSetupForm.cs`: new checklist "Competitions in the MENU
  list" with all 36 competitions, plus `All` and `None` buttons. The dialog
  grows to 560x520. The running competition is always kept in the list when
  it was not ticked; ticking all 36 stores an empty value (all competitions).
- `Source/ScoreCenterWindow.cs`: `MENU` / `CONTEXT MENU` (and the remote
  action menu) now opens `GUIDialogSelect2` (the skin's `DialogSelect2.xml`)
  with the configured competitions and the heading "Wettbewerb wählen" /
  "Choose competition"; the running competition is preselected. `OK` switches
  the competition, `BACK` closes the dialog without a change. If no selection
  window is available the former one-by-one switch remains as fallback and
  now also walks the configured list only.
- Footer text: `MENU: Ligaauswahl` / `MENU: league list`.
- Version 0.3.2.0.

## Verified

- `Tests/TestScoreCenter.cs`: ALL PASS (93 checks), including the new rules
  for `enabledLeagues` (empty = 36 competitions, duplicates and unknown tokens
  dropped, canonical order `bl1,esp.1`, normalize result, `FormatEnabledLeagues`).
- `Tests/ProbeSetupForm.exe` (reflection probe on `dist/ScoreCenter.dll`,
  no MediaPortal runtime): ALL PASS (16 checks) — the settings dialog builds,
  the checklist holds 36 competitions, all ticked by default, `None` unticks
  all, `All` ticks all, `enabledLeagues=bl1,esp.1` ticks exactly those two,
  and `EnabledLeaguesFromSelection` returns `""` for all ticked, `bl1` for
  nothing ticked, `bl1,bl2` / `bl1,esp.1` in canonical order.
- Portable MediaPortal 1.39 client (Backdrop skin with the generic
  `ScoreCenter.xml`, window 7979 as last active module, `enabledLeagues` =
  `bl1,ucl,esp.1`, `league` = `bl1`):
  - Log: `PluginManager: … ScoreCenter.dll file version: 0.3.2.0`,
    `ScoreCenter: loaded bl1 2026 (14. Spieltag): 18 table rows, 9 matches`.
  - `F9` (`ACTION_CONTEXT_MENU`): selection dialog opened with the heading
    "Choose competition" and the three entries Bundesliga, Champions League,
    LaLiga; Bundesliga highlighted (screenshot).
  - `DOWN` + `OK`: `ScoreCenter: loaded ucl 2026 (7. Spieltag): 36 table rows,
    18 matches`, header `Champions League · 2026/2027`, dialog closed; after
    leaving MediaPortal `league` in `MediaPortal.xml` is `ucl`.
  - `F9` + `BACK`: dialog closed, no reload (load counter unchanged), no
    exception in the log.
- MPE1: `ScoreCenter-0.3.2.mpe1` (39,015 bytes, 2 payload entries, sections
  Welcome/Install/Complete with `InstallFiles`); `verify_mpe1.py` OK,
  `preflight_mpe1.py` PASS (mp_x64); DLL SHA-256 inside the package matches
  `dist/ScoreCenter.dll`
  (`abd7429b82de484673a393996df5dd90f293ee576d8d5983d7d5b49f4f295d46`);
  version in `MediaPortalExtension.xml` is 0.3.2.0.

## Assets

- `ScoreCenter-0.3.2.mpe1` — installer package (39,015 bytes)
- `ScoreCenter-0.3.2.mpe1.sha256` — `277b69dd72f8e0405fda5361d637ee83268487882de2d5e251a2969dfaba284b`
- `ScoreCenter-0.3.2-AnyCPU.zip` — manual install (75,821 bytes)
- `ScoreCenter-0.3.2-AnyCPU.zip.sha256` — `fc39e530a1ce748cc7ce9922675be950b1c04fae3be975cb53831f70bdb149e1`
