# ScoreCenter 0.3.0

Second data source: the public ESPN site API (JSON, no API key), for European
football leagues OpenLigaDB no longer carries. Same window, same properties.

## New competitions (ESPN, shortcut = ESPN slug)

| Competition | Slug |
|---|---|
| LaLiga | `esp.1` |
| Serie A | `ita.1` |
| Ligue 1 | `fra.1` |
| Primeira Liga | `por.1` |
| Süper Lig | `tur.1` |
| Pro League (Belgium) | `bel.1` |
| Scottish Premiership | `sco.1` |
| Super League (Greece) | `gre.1` |
| Superliga (Denmark) | `den.1` |
| Eliteserien | `nor.1` |
| Allsvenskan | `swe.1` |
| Premier Liga (Russia) | `rus.1` |
| Bundesliga Österreich | `aut.1` |
| Championship | `eng.2` |
| LaLiga 2 | `esp.2` |
| Serie B | `ita.2` |
| Ligue 2 | `fra.2` |
| Eerste Divisie | `ned.2` |
| Women's Super League | `eng.w.1` |
| Liga F | `esp.w.1` |
| Première Ligue | `fra.w.1` |

Together with the 15 OpenLigaDB competitions the plugin now offers 36.

## How it works

- Standings: `v2/sports/soccer/{slug}/standings?season={year}`; official order
  and rank, values mapped onto the existing table rows (played, won, drawn,
  lost, goals, conceded, difference, points). Past seasons via `season=`.
- Fixtures: the scoreboard endpoint takes one month (`?dates=yyyyMM`, 30-40
  events per request). ESPN has no round numbers in the data, so the matchday
  view shows a Tuesday to Monday week (`#ScoreCenter.MatchDay` =
  `15.12. - 21.12.`); `LEFT`/`RIGHT` move one week. Standings and month
  payloads are cached in memory for 10 minutes (max 14 payloads).
- In a break week (winter, summer, end of a calendar-year season) the latest
  week with matches is shown instead.
- `#ScoreCenter.LeagueName` for ESPN is the static title, the league title in
  the header comes from the same table in code.
- Settings: the league list has 21 ESPN entries, the season combo offers the
  current and three previous season years, `MENU` cycles through all 36.

## Verified

- Parser tests (`Tests\TestScoreCenter.exe <fixtures>`): ALL PASS. LaLiga
  2026/27 table 20 rows (Barcelona 48 points, 68:18, +50), LaLiga 2025/26
  20 rows (Barcelona 94 points after 38), Serie A 20 rows (Lazio 42 points);
  LaLiga week 15.12.-21.12. has 10 matches (running match keeps 2:0 without
  finished flag, scheduled match `-:-`), week 08.12.-14.12. has 11 finished
  matches; week windows 53 per season; 21 slugs recognised.
- Live (`... live`): OpenLigaDB 306 matches (14. Spieltag); ESPN LaLiga
  standings 20 rows (Barcelona 48) and 10 matches in the current week.
- Portable MediaPortal 1.39 client (Backdrop, window 7979):
  `ScoreCenter.dll file version: 0.3.0.0`,
  `ScoreCenter: loaded esp.1 2026 (15.12. - 21.12.): 20 table rows, 10 matches`,
  0 exceptions. A second run with `swe.1` (season over) logged
  `ScoreCenter: loaded swe.1 2026 (24.11. - 30.11.): 16 table rows, 8 matches`
  (fallback to the latest week with matches).
- MPE1: `ScoreCenter-0.3.0.mpe1` (36,541 bytes, 2 payload entries), generic
  skin still skipped for `PureVisionHD 1080`, `PureVisionHD 1080 XMAS 2025`
  and `LCARS`; `verify_mpe1.py` OK.

## Assets

- `ScoreCenter-0.3.0.mpe1` — installer package (36,541 bytes)
- `ScoreCenter-0.3.0.mpe1.sha256`
- `ScoreCenter-0.3.0-AnyCPU.zip` — manual install
- `ScoreCenter-0.3.0-AnyCPU.zip.sha256`

## Notes

- ESPN has no round numbers: a week usually holds one full round (LaLiga: 10
  matches), midweek rounds can split across two weeks.
- Further sports still need their own columns (basketball, baseball, American
  football); handball has no free source without scraping.
- Sources: `Source/EspnData.cs` (parsing, week calendar), `Source/EspnClient.cs`
  (HTTP + cache).
