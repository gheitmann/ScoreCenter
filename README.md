# ScoreCenter for MediaPortal 1.39

## Original project

- Original repository: https://www.team-mediaportal.com/extensions/news-info/myscorecenter
- Original author(s): juli13
- Licence: GNU GPL v3 (per the original project listing).
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

League tables and matchdays for MediaPortal 1. Data comes from the public
OpenLigaDB API (`https://api.openligadb.de`) and the public ESPN site API
(`https://site.api.espn.com`), both JSON, no API key, no scraping.

## Features (0.3)

- Competitions (one league list, `MENU` opens the selection):
  - OpenLigaDB football: Bundesliga (`bl1`), 2. Bundesliga (`bl2`), 3. Liga
    (`bl3`), DFB-Pokal (`dfb`), Eredivisie (`ere`), Premier League (`pl`),
    Champions League (`ucl`), Europa League (`uel2026`), Conference League
    (`uecl2026`), Frauen-Bundesliga (`ffb1`), DFB-Pokal Frauen (`dfbf`),
    Women's Champions League (`wcl`).
  - OpenLigaDB ice hockey: DEL (`del`), DEL2 (`del2`), Champions Hockey League
    (`chl`).
  - ESPN football (slug is the shortcut): LaLiga (`esp.1`), Serie A (`ita.1`),
    Ligue 1 (`fra.1`), Primeira Liga (`por.1`), Süper Lig (`tur.1`),
    Pro League (`bel.1`), Scottish Premiership (`sco.1`), Super League
    (`gre.1`), Superliga (`den.1`), Eliteserien (`nor.1`), Allsvenskan
    (`swe.1`), Premier Liga (`rus.1`), Bundesliga Österreich (`aut.1`),
    Championship (`eng.2`), LaLiga 2 (`esp.2`), Serie B (`ita.2`),
    Ligue 2 (`fra.2`), Eerste Divisie (`ned.2`), Women's Super League
    (`eng.w.1`), Liga F (`esp.w.1`), Première Ligue (`fra.w.1`).
  The UEFA league phases and the DEL competitions have up to 36 teams; the
  table is delivered as `Row1` … `Row36` and as 18-row pages `PageRow1` …
  `PageRow18` (`Table.Page` / `Table.Pages`); the page follows the selection,
  so `DOWN` at row 18 scrolls to the next 18 rows and `UP` at row 19 back.
- Competition selection: `MENU` opens a selection dialog (`GUIDialogSelect2`,
  the skin's `DialogSelect2.xml`) with the competitions ticked in the settings.
  Without a tick every competition is offered; the running competition is
  always part of the list. The selection replaces the former one-by-one
  switch.
- Country behind the league name: `#ScoreCenter.League` reads
  `Bundesliga (Deutschland)`, `Champions League (Europa)`, `LaLiga (Spanien)`
  (English names with an English GUI); `#ScoreCenter.Country` carries the
  country alone. The competition list in the selection dialog uses the same
  titles.
- Season selection; default is the current season of the selected competition
  (ESPN: the four most recent season years).
- League table: rank, club, played, won, drawn, lost, goals, goal difference,
  points. OpenLigaDB delivers it via `getbltable` and it is skipped for the cup
  competitions (DFB-Pokal, DFB-Pokal Frauen), where only the current cup round
  is shown. ESPN delivers it via `v2/.../standings`.
- Matchday paging: in the matchday view `LEFT` shows the previous round and
  `RIGHT` the next round of the loaded season; `OK` returns to the table. The
  OpenLigaDB season is already in memory, so paging needs no further request.
  ESPN has no round numbers, so its matchday view is a Tuesday to Monday week
  (`15.12. - 21.12.`); paging moves the week (one cached month request at most).
- Favorite club: stored in the settings, markable from the table with `OK`;
  table and match rows carry an `IsFavorite` property.
- Live refresh: while the window is open the plugin reloads matches and table
  every `liveSeconds` seconds (default 60, range 30-600; `liveRefresh=false`
  turns it off). The ESPN cache is bypassed for these requests.
  `#ScoreCenter.HasLive` is `true` while at least one match of the shown round
  is running, `#ScoreCenter.LiveCount` carries the number of running matches.
- Goal alert: when a live refresh returns a new goal for a match that was
  already in the list, the plugin sets the `#ScoreCenter.Goal.*` properties
  (scorer, minute and score) for 30 seconds and plays the configured sound
  file (`goal.wav` in the skin's `sounds` folder or
  in `<MediaPortal>\\Sounds`, or a full path). Both alerts can be disabled in
  the settings.
- Generic skin: one XML file installed as fallback into every skin except
  `PureVisionHD 1080`, `PureVisionHD 1080 XMAS 2025`,
  `PureVisionHD 1080 XMAS 2026` and `LCARS`; all rows and columns are skin
  properties, see `SKINNING.md`.
- Titan: `0.3.12` ships a Titan-specific `ScoreCenter.xml` (generic fallback
  skipped for `Titan`) fixing the header column positions.

## Install

The release page provides an MPE1 (recommended) and a ZIP for manual
installation.

1. Close MediaPortal.
2. Copy `Plugins\Windows\ScoreCenter.dll` to
   `<MediaPortal>\plugins\windows\ScoreCenter.dll`.
3. Copy `Skins\Generic\ScoreCenter.xml` to
   `<MediaPortal>\skin\<skin>\ScoreCenter.xml`.
4. Enable **ScoreCenter** in the MediaPortal plugins list.

## Keys

- `UP` / `DOWN`: move the table selection (scrolls to the next page at row 18)
- `PAGE UP` / `PAGE DOWN`: move the table selection by 18 rows (one page)
- `OK`: toggle the favorite for the selected table row; in the matchday view back to the table
- `LEFT` / `RIGHT`: table view switches to the matchday view; matchday view pages one round back / forward
- `MENU` / `CONTEXT MENU`: list of the configured competitions (selection dialog)
- `INFO`: settings
- `BACK`: leave the window

## Settings

Section `ScoreCenter` in `MediaPortal.xml`:

- `league`: an OpenLigaDB shortcut (`bl1`, `bl2`, `bl3`, `dfb`, `ere`, `pl`,
  `ucl`, `uel2026`, `uecl2026`, `ffb1`, `dfbf`, `wcl`, `del`, `del2`, `chl`)
  or an ESPN slug (`esp.1`, `ita.1`, `fra.1`, `por.1`, `tur.1`, `bel.1`,
  `sco.1`, `gre.1`, `den.1`, `nor.1`, `swe.1`, `rus.1`, `aut.1`, `eng.2`,
  `esp.2`, `ita.2`, `fra.2`, `ned.2`, `eng.w.1`, `esp.w.1`, `fra.w.1`)
- `season`: empty for the current season, otherwise the season start year
- `favoriteTeam`: full club name or part of it (for example `Bayern`)
- `view`: `table` or `matches`
- `enabledLeagues`: comma separated shortcuts offered in the `MENU` list, for
  example `bl1,bl2,ucl,esp.1`; empty or missing means all competitions. The
  settings dialog shows this as a checklist with `All` and `None`.
- `leagues`, `leaguesUpdatedUtc`: cached competition list for the season combo
- `liveRefresh`: `true`/`false`, reload while the window is open (default `true`)
- `liveSeconds`: seconds between two live refreshes, 30-600 (default `60`)
- `goalAlert`: `true`/`false`, goal banner for a new goal (default `true`)
- `goalSound`: `true`/`false`, play the sound file for a new goal (default `true`)
- `goalSoundFile`: `.wav` file name in the skin's `sounds` folder or
  `<MediaPortal>\\Sounds` (`goal.wav`), or a full path

## Data

- OpenLigaDB: `getavailableleagues` (competition and season list, cached for
  12 hours), `getmatchdata/{shortcut}/{season}` (all matches of the season),
  `getbltable/{shortcut}/{season}` (table, not requested for the DFB-Pokal).
- ESPN: `v2/sports/soccer/{slug}/standings?season={year}` (table) and
  `site/v2/sports/soccer/{slug}/scoreboard?dates={yyyyMM}` (all fixtures of a
  month). A week may span two months; both months are requested and cached in
  memory for 10 minutes (at most 14 payloads).
- Requests run on a background thread with a 15 second timeout and no system
  proxy lookup.

## League coverage research

Which additional competitions answer today (OpenLigaDB and the ESPN public API)
and what the plugin needs before they can be added:
[docs/LEAGUE-COVERAGE.md](docs/LEAGUE-COVERAGE.md). Live probes:
`python tools/probe_leagues.py` (both providers) and
`Tests/ProbeLeagueParsers.exe` (built via `Tests/probe-league-parsers.rsp`,
runs the candidates through the plugin parser).

## Build

`build.ps1` compiles with the .NET Framework 4 compiler against the installed
MediaPortal assemblies, creates the ZIP and builds the MPE1 with
`tools\build_mpe1.py`. The generic skin is generated by
`tools\generate_skin.py`.

Without PowerShell (for example in an automated session):

```
csc.exe "@C:/.../build-local.rsp"
python tools/build_mpe1.py --config packaging/mpe1.json --output dist/ScoreCenter-0.3.12.mpe1
python tools/verify_mpe1.py dist/ScoreCenter-0.3.12.mpe1
```

## Tests

`Tests\TestScoreCenter.cs` compiles the parser and table logic standalone and
checks it against cached OpenLigaDB and ESPN responses; `TestScoreCenter.exe <folder> live`
additionally performs live requests through `OpenLigaDbClient` and `EspnClient`.
`Tests\ProbeSetupForm.cs` (`Tests\probe-setup-form.rsp`) builds the settings
dialog without MediaPortal and checks the competition checklist and the
`enabledLeagues` rules.
