# ScoreCenter 0.3.3

Country behind the league name. ScoreCenter 0.3.2 is included (competition
checklist in the settings and the `MENU` selection dialog).

## Changes

- `Source/LeagueData.cs` / `Source/EspnData.cs`: `CountryFor(shortcut)` for
  every competition (OpenLigaDB: Germany, Europe for UEFA and the hockey CHL,
  Netherlands, England; ESPN: country of each league, added as `Country` to
  `EspnLeague`).
- `Source/ScoreCenterWindow.cs`: `#ScoreCenter.League` now reads
  `Bundesliga (Deutschland)` / `Champions League (Europa)` /
  `LaLiga (Spanien)`; with an English MediaPortal GUI the English country
  names (`Germany`, `Europe`, `Spain`, ...). New property
  `#ScoreCenter.Country` carries the country alone. The competition list of
  the `MENU` dialog uses the same titles.
- `SKINNING.md`: `#ScoreCenter.League` and the new `#ScoreCenter.Country`
  documented.
- Version 0.3.3.0.

## Verified

- `Tests/TestScoreCenter.cs`: ALL PASS (99 checks), including the country
  mapping (Germany, Europe, Netherlands, England, ESPN countries, providers do
  not claim foreign shortcuts, every one of the 36 competitions has a
  country).
- `Tests/ProbeSetupForm.exe`: ALL PASS (16 checks), unchanged settings dialog.
- Portable MediaPortal 1.39 client (Backdrop skin with the generic
  `ScoreCenter.xml`, window 7979, German GUI, `enabledLeagues` =
  `bl1,ucl,esp.1`, `league` = `bl1`):
  - Log: `ScoreCenter.dll file version: 0.3.3.0`,
    `ScoreCenter: loaded bl1 2026 (14. Spieltag): 18 table rows, 9 matches`.
  - Header: `Bundesliga (Deutschland) · 2026/2027`, footer
    `OK: Favorit   MENU: Ligaauswahl   INFO: Einstellungen   ←/→: Spieltag   BACK: zurück`.
  - `F9`: selection dialog with the heading `Wettbewerb wählen` and the entries
    `Bundesliga (Deutschland)`, `Champions League (Europa)`,
    `LaLiga (Spanien)` (screenshot); `BACK` closes it, 0 exceptions in the log.
- MPE1: `ScoreCenter-0.3.3.mpe1` (39,843 bytes, 2 payload entries, sections
  Welcome/Install/Complete with `InstallFiles`); `verify_mpe1.py` OK,
  `preflight_mpe1.py` PASS (mp_x64); version 0.3.3.0 in
  `MediaPortalExtension.xml`; DLL SHA-256 inside the package matches
  `dist/ScoreCenter.dll`
  (`6e08f780f31071ad3e8005936bdfa2e4bf8d2c44b693268d7f39bdb34f696e34`).

## Assets

- `ScoreCenter-0.3.3.mpe1` — installer package (39,843 bytes)
- `ScoreCenter-0.3.3.mpe1.sha256` — `183b3137835e96cd5cfd1eb087192fa44e928c3088c7b3d4b515dea9a8218f62`
- `ScoreCenter-0.3.3-AnyCPU.zip` — manual install (77,603 bytes)
- `ScoreCenter-0.3.3-AnyCPU.zip.sha256` — `65a4e173484579ad7194252ed0831b50c61d058310e64f29035f1f1859993755`
