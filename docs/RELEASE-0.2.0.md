# ScoreCenter 0.2.0

More competitions from OpenLigaDB (one league list, `MENU` switches), the first
other team sport (ice hockey), and room for the 36-team league phases.

## Competitions

New in 0.2.0:

- Football: Eredivisie (`ere`), Premier League (`pl`), UEFA Conference League
  (`uecl2026`), Frauen-Bundesliga (`ffb1`), DFB-Pokal Frauen (`dfbf`), Women's
  Champions League (`wcl`).
- Ice hockey: DEL (`del`), DEL2 (`del2`), Champions Hockey League (`chl`).

Together with the existing Bundesliga (`bl1`), 2. Bundesliga (`bl2`), 3. Liga
(`bl3`), DFB-Pokal (`dfb`), Champions League (`ucl`) and Europa League
(`uel2026`) the plugin now offers 15 competitions. All of them answer the
current 2026/2027 season; the league list comes from `getavailableleagues` and
is filtered to these shortcuts.

## Table rows up to 36

The UEFA league phases (Champions League, Europa League, Conference League)
have 36 teams. `MaxTableRows` was 20, so rows 21-36 never reached a skin in
0.1.2:

- the window delivers `#ScoreCenter.Table.Row1` … `Row36` (plus `Table.Rows`
  for the number in the data),
- the generic skin has 36 rows, compacted to 24 px (font10) so they fit above
  the footer: table top 178, last row 1018-1042, footer at 1044,
- `SKINNING.md` documents `Row1` … `Row36`.

Cup competitions (DFB-Pokal `dfb`, DFB-Pokal Frauen `dfbf`) are the only ones
without a table: the API returns a cup table there, which is not shown
(`Table.Available=false`).

## Verified

- Parser test with cached live answers (`Tests\TestScoreCenter.exe <fixtures>`):
  all checks pass; league list filtered to 106 entries across the 15 shortcuts;
  latest season 2026 for every shortcut; Eredivisie 306 matches / 34 rounds /
  table 18; Conference League 108 matches / 6 rounds / table 36; DEL 364
  matches / 52 rounds / table 14; Premier League table 20; Frauen-Bundesliga
  table 14; Women's Champions League table 18; `dfbf` is a cup without table.
- Live fetch through the plugin client (`... live`): 306 matches, round
  14. Spieltag.
- Portable MediaPortal 1.39 client (Backdrop, window 7979 opened directly):
  PluginManager reads `ScoreCenter.dll` file version 0.2.0.0, 0 type errors and
  no exception lines; the window loaded Eredivisie 2026/2027 and wrote the
  league cache (107 lines) including `ERE|2026|Eredivisie|6027`,
  `uecl2026|2026|...`, `ffb1|2026|...`, `dfbf|2026|...`, `WCL|2026|...`,
  `DEL2|...`, `CHL|...`.
- MPE1 `ScoreCenter-0.2.0.mpe1`: 2 payload entries (DLL + generic skin),
  generic skin skipped for `PureVisionHD 1080`, `PureVisionHD 1080 XMAS 2025`
  and `LCARS` as before; `verify_mpe1.py` OK.

## Assets

- `ScoreCenter-0.2.0.mpe1` — installer package (31,953 bytes)
- `ScoreCenter-0.2.0.mpe1.sha256`
- `ScoreCenter-0.2.0-AnyCPU.zip` — manual install
- `ScoreCenter-0.2.0-AnyCPU.zip.sha256`

## Still open (see docs/LEAGUE-COVERAGE.md)

- Second provider (ESPN public site API) for the European leagues OpenLigaDB
  does not carry (LALIGA, Serie A, Ligue 1, Primeira Liga, ...). Tables map 1:1
  onto the existing model, matches would need per-day requests.
- Other sports beyond ice hockey need per-sport columns (basketball, baseball,
  American football).
- Archive seasons `fbl1`/`fbl2` (women's Bundesliga 2025/26) and the sparse
  Oberliga Nord (`oln`) are not in the shortcut list.
