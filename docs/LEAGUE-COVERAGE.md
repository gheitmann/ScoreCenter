# ScoreCenter: league and sport coverage research

Research for extending ScoreCenter from the four German competitions (0.1) to
more European football leagues and to other team sports. All checks are live
API probes from 19 December 2026; the numbers below are what the APIs returned
on that day (season 2026/2027 is in progress).

Nothing in this document is implemented yet. It is the list and the
feasibility test that should come before the code.

## 1. OpenLigaDB (current provider, no key)

`getavailableleagues` returns 853 league-season entries in 688 shortcuts. The
`sport` field lists: Football 672, Eishockey 37, Handball 32, Football (US) 16,
Frauenfußball 12, Test 70, Tischtennis 5, Basketball 4, Roboterfußball 2,
Cricket 1, Kubb 1, Quidditch 1. Most non-German shortcuts are user-created
local and test leagues; only the ones below have a current season and real
data.

### Football, current or complete season

| Shortcut | Competition | Season | Teams | Matches | Table rows | Current group (19 Dec) |
| --- | --- | --- | --- | --- | --- | --- |
| bl1 | Bundesliga | 2026/27 | 18 | 306 | 18 | 14. Spieltag (9) |
| bl2 | 2. Bundesliga | 2026/27 | 18 | 306 | 18 | 16. Spieltag (9) |
| bl3 | 3. Liga | 2026/27 | 20 | 380 | 20 | 18. Spieltag (10) |
| dfb | DFB-Pokal | 2026/27 | 64 | 60 | none | Viertelfinale (4) |
| ERE | Eredivisie (NL) | 2026/27 | 18 | 306 | 18 | 15. Spieltag (9) |
| pl | Premier League (ENG) | 2026/27 | 20 | 380 | 20 | 15. Spieltag (10) |
| ucl | UEFA Champions League (league phase) | 2026/27 | 36 | 144 | 36 | 7. Spieltag (18) |
| uel2026 | UEFA Europa League (league phase) | 2026/27 | 36 | 144 | 36 | 7. Spieltag (18) |
| uecl2026 | UEFA Conference League | 2026/27 | 36 | 108 | 36 | 6. Spieltag (18) |
| ffb1 | Frauen-Bundesliga | 2026/27 | 14 | 182 | 14 | 13. Spieltag (7) |
| dfbf | DFB-Pokal Frauen | 2026/27 | 48 | 44 | none | Viertelfinale (4) |
| WCL | Women's Champions League | 2026/27 | 18 | 54 | 18 | 6. Spieltag (9) |
| fbl1 | Frauen-Bundesliga | 2025/26 | 14 | 182 | 14 | complete (26. Spieltag) |
| fbl2 | 2. Frauen-Bundesliga | 2025/26 | 14 | 182 | 14 | complete (26. Spieltag) |

Note: in OpenLigaDB the season value is the start year. ffb1 is the current
women's Bundesliga; fbl1/fbl2 are the completed 2025/26 season (their 2026/27
entry does not exist yet).

### Football, listed but without usable data (checked, not usable)

- `öbl` and `BLÖ` (Admiral Bundesliga, Austria): league list has 2026, but
  `getmatchdata` and `getbltable` return `[]`.
- `unl` (UEFA Nations League 2026): entry exists, `getmatchdata` returns `[]`.
- `ffb2` (2. Frauen-Bundesliga 2026): entry exists, no matches yet.
- `pl1` (Premier League England, second shortcut): no matches.
- `ch1`, `bsl` (Swiss Super League): only the 2025/26 season exists
  (`bsl` complete with 198 matches, `ch1` partial with 60); no 2026/27 entry.
- Spain (`PD`, `la`, `laliga`), Italy (`SA`, `seriea`), France (`LIG18`,
  `lg1`), Portugal (`pt1`), Turkey (`TSL`), Scotland, Belgium, Greece: last
  data 2010-2018.

### Other sports in OpenLigaDB

| Sport | Shortcut | Competition | Season | Matches | Table | Status |
| --- | --- | --- | --- | --- | --- | --- |
| Ice hockey | del | DEL | 2026/27 | 364 | 14 | current |
| Ice hockey | del2 / DEL2 | DEL2 | 2026/27 | 211 | 14 | current (both shortcuts return the same data) |
| Ice hockey | CHL | Champions Hockey League | 2026/27 | 100 | 24 | current (play-off group names: Halbfinale) |
| Ice hockey | OLN | Oberliga Nord | 2026/27 | 24 | 12 | current but sparse (24 matches) |
| Handball | HBL | LIQUI MOLY HBL | 2022/23 | 278 | 18 | stale, no 2024-2026 entry |
| Handball | hbl | Handball-Bundesliga | 2016/17 | 162 | 18 | stale |
| Basketball | BBL1718 | easyCredit BBL | 2017/18 | 17 | 18 | stale |
| Volleyball | VBL1 | 1. Volleyball BL Frauen | 2022/23 | 22 | 12 | test data, stale |

### Parser check with the unmodified plugin code

`Tests/ProbeLeagueParsers.cs` compiles `Source/LeagueData.cs` and
`Source/OpenLigaDbClient.cs` (the real plugin code, no changes) and parses
live answers for every row of the tables above:

- `ParseMatches` returns all matches for bl1, ERE, pl, ucl, uel2026, uecl2026,
  ffb1, dfbf, WCL, fbl1, fbl2, ch1, bsl, del, del2, CHL, OLN.
- `CurrentGroup` + `GroupMatches` pick the same sensible round as for the
  Bundesliga (e.g. ucl "7. Spieltag" with 18 matches, dfb "Viertelfinale" with
  4 matches).
- `ParseTable` returns 14-36 rows with points, goals and the W/D/L split for
  every competition that has a table.

So the OpenLigaDB additions do not need a new parser. What the current code
does not do is expose the new shortcuts; see section 4.

### Rate limit

A burst of research requests (about 60 within two minutes from this machine)
got HTTP 429 from `api.openligadb.de`; after a pause the same requests answer
again. The probe scripts pace their requests (0.8-0.9 s between calls) and
retry a 429 after a pause. The plugin itself issues at most two requests per
page load and one league-list request per 12 hours, so this does not affect
normal use — but a bulk "download all leagues" feature would need pacing.

## 2. ESPN public site API (second provider, no key)

`site.api.espn.com` answers without key or registration. Tested endpoints:

- Standings: `https://site.api.espn.com/apis/v2/sports/<sport>/<league>/standings`
- Match list (single day only): `.../apis/site/v2/sports/soccer/<league>/scoreboard?dates=YYYYMMDD`
- League list: `.../apis/site/v2/leagues/dropdown?sport=<sport>` (220 football
  leagues)

### Football (standings return HTTP 200 with entries)

| Slug | League | Entries |
| --- | --- | --- |
| eng.1 | English Premier League | 20 |
| esp.1 | Spanish LALIGA | 20 |
| ita.1 | Italian Serie A | 20 |
| ger.1 | German Bundesliga | 18 |
| fra.1 | French Ligue 1 | 18 |
| ned.1 | Dutch Eredivisie | 18 |
| por.1 | Portuguese Primeira Liga | 18 |
| tur.1 | Turkish Super Lig | 18 |
| bel.1 | Belgian Pro League | 18 |
| sco.1 | Scottish Premiership | 12 |
| aut.1 | Austrian Bundesliga | 12 |
| gre.1 | Greek Super League | 14 |
| den.1 | Danish Superliga | 12 |
| nor.1 | Norwegian Eliteserien | 16 |
| swe.1 | Swedish Allsvenskan | 16 |
| rus.1 | Russian Premier League | 16 |
| uefa.champions | UEFA Champions League | 36 |
| uefa.europa | UEFA Europa League | 36 |
| uefa.europa.conf | UEFA Conference League | 36 |
| uefa.nations | UEFA Nations League | 54 (14 groups) |
| eng.w.1 / esp.w.1 / fra.w.1 | Women's top leagues | 14 / 16 / 12 |
| uefa.wchampions | Women's Champions League | 18 |
| eng.2 / esp.2 / ita.2 / ger.2 / fra.2 / ned.2 | Second divisions | 24 / 22 / 20 /18 / 18 / 20 |

Not usable: `sui.1` and `cze.1` return 200 with zero entries; `pol.1`, `ukr.1`,
`uer.1` return 400.

The soccer standings entry uses the same names as the OpenLigaDB table:
`gamesPlayed`, `wins`, `ties`, `losses`, `pointsFor`, `pointsAgainst`,
`pointDifferential`, `points`, `rank`, plus `team.displayName`. That maps 1:1
onto `TeamRow`.

Limits for football:

- The API is undocumented and unofficial (can change without notice, English
  labels, no SLA). It is the same source the public ESPN site uses.
- The scoreboard is queried per calendar day (`dates=YYYYMMDD`); a range
  (`dates=YYYYMMDD-YYYYMMDD`) returns HTTP 400 and the payload has no round
  number. A "matchday" view would need several day requests and its own round
  grouping — noticeably more work than OpenLigaDB's `getmatchdata`.

### Other team sports on ESPN (probed 19 Dec 2026)

| Sport | Standings | Notes |
| --- | --- | --- |
| Basketball | NBA 200 (30), WNBA 200 (14), NCAA 200 (huge) | columns: wins, losses, winPercent, pointsFor/Against (totals), gamesBehind; no draws, no "points" column as in football |
| Ice hockey | NHL 200 (32), PWHL 200 (12) | wins, losses, otLosses, points, pointsFor/Against, gamesPlayed; nearly the football columns |
| Baseball | MLB 200 (30) | wins, losses, winPercent, runs for/against; no points |
| American football | NFL 200 (32) | wins, losses, ties, winPercent, points for/against |
| Football (European) | see above | 1:1 with TeamRow |
| Volleyball | bslm timeout, bslf 504 | not reliable |
| Basketball (Europe) | euroleague, acb, lba, lnb: 200 with zero entries | not usable |
| Handball | no league in the dropdown result | not available |

Official keyless APIs also work and are a better fit for the two US leagues
than ESPN if those sports are ever added: NHL `api-web.nhle.com/v1/standings/now`
(58 KB) and MLB `statsapi.mlb.com/api/v1/standings` (81 KB).

## 3. Other sources checked

| Source | Result |
| --- | --- |
| football-data.org | `/v4/competitions` is open (192 competitions), but `/v4/competitions/PL/standings` and `/matches` return 403 without a token; free tier needs registration and allows 10 requests/minute |
| TheSportsDB | old free key `3` is disabled (403); new test key `123` works for `lookuptable` and `eventsround`, but `search_all_leagues` returns only 5 leagues per sport (e.g. handball: EHF Champions League, EHF European League, French LNH; no German HBL) |
| balldontlie (NBA) | 401 Unauthorized without key |
| EuroLeague (live.euroleague.net) | 406 Not Acceptable; `/api/Results` returns an HTML "Not found" page |
| Sofascore API | 403 Forbidden |
| Handball Bundesliga | no public API found; only HTML result pages on ndr.de/hessenschau/sport1, i.e. scraping — the project rule is "no scraping" |
| OpenLigaDB | works, no key, German names, round names, league list |

## 4. What the plugin needed (implemented in 0.2.0)

Status: items 1-4 below are implemented in ScoreCenter 0.2.0 (leagues ERE, pl,
uecl2026, ffb1, dfbf, wcl, del, del2, chl; table rows up to 36; cups without a
table). Item 6 (ice hockey via OpenLigaDB) is done for del, del2 and chl.
Item 7 (ESPN provider) is implemented in ScoreCenter 0.3.0: 21 football
leagues from section 2 (esp.1, ita.1, fra.1, por.1, tur.1, bel.1, sco.1,
gre.1, den.1, nor.1, swe.1, rus.1, aut.1, eng.2, esp.2, ita.2, fra.2, ned.2,
eng.w.1, esp.w.1, fra.w.1) as a second provider in the same window. ESPN has
no round numbers; its matchday view is a Tuesday-Monday week (`15.12. -
21.12.`) built from the month scoreboard, cached 10 minutes. Item 5 (umlaut
shortcuts) stays unused because the umlaut leagues (oebl, BLÖ) are empty.

The list below is what the plugin needed; the parser itself was ready.

1. **Shortcut whitelist.** `ScoreCenterData.SupportedShortcuts` holds only
   `bl1`, `bl2`, `bl3`, `dfb`; `IsSupported` filters `getavailableleagues` and
   the cached league list, and `ScoreCenterSettings.Normalize` falls back to
   `bl1` for everything else. Adding a competition means adding the shortcut
   to that list.
2. **Names.** `ScoreCenterWindow.LeagueTitle()` has a four-way switch and the
   setup form builds its `ComboBox` from four hard-coded `LeagueOption`s. New
   competitions need a label there (or the label should come from the API's
   `leagueName`).
3. **No table for cups.** `ScoreCenterData.HasTable` excludes only `dfb`.
   `dfbf` returns a 48-row cup table and the UCL/UEL/UECL tables are league
   tables (36 rows) — the cup exclusion has to become a list.
4. **36-row tables do not fit.** `ScoreCenterWindow.MaxTableRows` is 20;
   `ucl`, `uel2026`, `uecl2026` have 36 teams, so rows 21-36 would never reach
   a skin. Raising the constant to 36 (plus `Row21`-`Row36` in `SKINNING.md`
   and the generic skin) is the smallest fix; the generic skin is currently
   laid out for 20 rows.
5. **Umote keys.** Umlaut shortcuts (`öbl`, `BLÖ`) go into the URL
   unescaped by `OpenLigaDbClient`; they are empty today, so this only matters
   if they ever get data.
6. **Other sports (ice hockey, DEL/DEL2/CHL).** Same API shape and the same
   column model fits (the DEL table has played/won/drawn/lost/goals/diff/
   points like football). Only labels ("Tore" fits ice hockey) and the league
   list need entries. Other sports (basketball, baseball, American football)
   do not fit the football column set (no draws, no points/diff column) and
   need per-sport columns or a reduced "rank, team, wins, losses, percent"
   view.
7. **A second provider (ESPN) for leagues that OpenLigaDB lacks.** Needs a
   provider switch and an adapter `ESPN standings -> List<TeamRow>` for the
   soccer part (stats names are identical); the match list needs day-based
   scoreboard requests instead of a round endpoint. That is a separate step
   and should only come after the OpenLigaDB additions.

### Suggested order

1. OpenLigaDB competitions with current data: ERE, pl, ucl, uel2026,
   uecl2026, ffb1, dfbf, WCL (+ fbl1/fbl2 as archive seasons), and the ice
   hockey trio del/del2/CHL. All only need items 1-4 above.
2. Decide whether 36 teams fit the skins (item 4) before UCL/UEL/UECL.
3. Done: ESPN provider for the remaining European leagues (item 7, 0.3.0).
4. Other sports beyond ice hockey only with per-sport columns (item 6), and
   only if a keyless source is required — handball and EuroLeague have none
   under the no-scraping rule.

## Reproduce

```bash
python tools/probe_leagues.py          # live probe of OpenLigaDB + ESPN, prints a table
```

`Tests/ProbeLeagueParsers.exe` (built from `Tests/probe-league-parsers.rsp`)
runs the same candidates through the plugin's own parser and prints matches,
finished count, current round, table rows and the first table line.
