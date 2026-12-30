# Skinning ScoreCenter

The plugin loads `GUIGraphicsContext.Skin + "\ScoreCenter.xml"`. The DLL is
skin independent and does not draw anything itself: all output is delivered
through skin properties, so a skin decides the layout.

## Window ID

`42000` (the original MyScoreCenter window id; 7979 is WorldNews)

## Controls

| ID | Type | Purpose |
| --- | --- | --- |
| 50 | `button` | hidden focus anchor (`defaultcontrol`) |
| 4, 5, 6 | `label` | optional direct labels (header, footer, view line) |
| 0 | `label` | any label bound to a `#ScoreCenter.*` property |

All other content is placed with plain labels (id `0`) bound to properties.
The generic file `Skins\Generic\ScoreCenter.xml` is installed into every
installed skin as fallback (`AlwaysOverwrite`) except `PureVisionHD 1080`,
`PureVisionHD 1080 XMAS 2025`, `PureVisionHD 1080 XMAS 2026` and `LCARS`, so
skin-specific files always win and those skins keep their own files untouched.
`0.3.12` additionally ships `Skins\Titan\ScoreCenter.xml` as a Titan-specific
layout fixing the header column positions (the generic fallback is skipped for
`Titan`); the other skins are untouched.

## Global properties

```
#ScoreCenter.League            league title with country: Bundesliga (Deutschland) | Champions League (Europa) |
                               LaLiga (Spanien) | ... (country name follows the MediaPortal GUI language)
#ScoreCenter.Country           country or region of the current competition: Deutschland | Europa | Spanien | ...
#ScoreCenter.LeagueName        league name as delivered by the API (ESPN leagues: the static title, e.g. LaLiga)
#ScoreCenter.Season            2026/2027
#ScoreCenter.View              table | matches
#ScoreCenter.ViewName          translated view name
#ScoreCenter.MatchDay          round of the match list (14. Spieltag, Viertelfinale, ...;
                               ESPN leagues: the Tuesday-Monday week, e.g. 15.12. - 21.12.)
#ScoreCenter.Status            loading text, error text, empty when loaded (never the goal text)
#ScoreCenter.LastUpdate        dd.MM.yyyy HH:mm of the last successful load
#ScoreCenter.Goal.Active       true for 30 seconds after a goal was detected during a live refresh
#ScoreCenter.Goal.Text         goal alert, e.g. "Tor! 34' Rubén Vargas - (Sevilla 2:0 Racing Santander)"
#ScoreCenter.Live              true when live refresh is enabled in the settings, otherwise empty
#ScoreCenter.LiveCount         number of matches of the shown round that are running right now
#ScoreCenter.HasLive           true while at least one match of the shown round is running, otherwise empty
#ScoreCenter.FavoriteTeam      configured favorite team
#ScoreCenter.FavoriteSet       true | false
#ScoreCenter.Table.Available   true | false (false for the cup competitions DFB-Pokal and DFB-Pokal Frauen)
#ScoreCenter.Table.Rows        number of table rows in the data
#ScoreCenter.Table.Page        current table page, 1-based (0 when there is no table)
#ScoreCenter.Table.Pages       number of table pages
#ScoreCenter.Table.PageSize    18 (rows per page)
#ScoreCenter.Match.Rows        number of match rows in the round
```

Translation properties (German or English, following the MediaPortal GUI
language):

```
#ScoreCenter.Translation.Table #ScoreCenter.Translation.Matches
#ScoreCenter.Translation.Played #ScoreCenter.Translation.Won
#ScoreCenter.Translation.Draw #ScoreCenter.Translation.Lost
#ScoreCenter.Translation.Goals #ScoreCenter.Translation.Diff
#ScoreCenter.Translation.Points #ScoreCenter.Translation.Loading
#ScoreCenter.Translation.NoData #ScoreCenter.Translation.Error
#ScoreCenter.Translation.NoTable #ScoreCenter.Translation.Favorite
#ScoreCenter.Translation.Goal
#ScoreCenter.Translation.Page
#ScoreCenter.Translation.Footer
```

## Table rows: `#ScoreCenter.Table.Row1` … `Row36`

Raw table data, one block per row, `<n>` from 1 to 36: Bundesliga 18 rows,
3. Liga and Premier League 20, Eredivisie 18, the UEFA league phases
(Champions League, Europa League, Conference League) and DEL2/CHL up to 36.
`#ScoreCenter.Table.Rows` reports the number of rows in the data; rows above it
are `Enabled=false`. Cup competitions (DFB-Pokal, DFB-Pokal Frauen) set
`Table.Available=false`.

## Table pages: `#ScoreCenter.Table.PageRow1` … `PageRow18`

For layouts with 18 visible rows (the generic skin). The plugin maps the
current page into these fixed slots, so a skin binds `PageRow1` … `PageRow18`
and the table scrolls without extra skin logic:

- The page follows the selection: pressing `DOWN` on row 18 selects row 19 and
  switches to page 2 (rows 19-36), `UP` on row 19 switches back to page 1.
  `PAGE UP` / `PAGE DOWN` move the selection by 18 rows.
- Slots without a row on the current page are `Enabled=false`.
- `#ScoreCenter.Table.Page` / `#ScoreCenter.Table.Pages` (and
  `#ScoreCenter.Translation.Page`) can be shown in a label, e.g.
  `Seite 2/2`.

The sub-properties are identical to the raw rows below. Ranks stay the real
table ranks (page 2 starts at rank 19).

```
.Row<n>.Enabled     true | false
.Row<n>.Rank        1 … 36
.Row<n>.Team        full club name
.Row<n>.ShortName   short name from the API
.Row<n>.Played      matches played
.Row<n>.Won         wins
.Row<n>.Draw        draws
.Row<n>.Lost        losses
.Row<n>.Goals       "23:11"
.Row<n>.GoalDiff    "+12", "0", "-3"
.Row<n>.Points      points
.Row<n>.IsFavorite  true when the club matches the favorite, otherwise empty
.Row<n>.IsSelected  true for the selected row, otherwise empty
```

Example for one table row:

```xml
<control>
  <description>table row 1 team</description>
  <type>label</type>
  <id>0</id>
  <posX>154</posX>
  <posY>190</posY>
  <width>430</width>
  <height>36</height>
  <font>font12</font>
  <textcolor>ffffffff</textcolor>
  <align>left</align>
  <label>#ScoreCenter.Table.Row1.Team</label>
  <visible>string.equals(#ScoreCenter.Table.Row1.Enabled,true)</visible>
</control>
```

## Match rows: `#ScoreCenter.Match.Row1` … `Row32`

One block per match of the shown round, chronologically sorted. 32 rows cover
every round, including the 32 matches of the DFB-Pokal first round.

```
.Match<n>.Enabled      true | false
.Match<n>.Home         home team
.Match<n>.Away         away team
.Match<n>.Score        "2:1" or "-:-" when no result is available yet
.Match<n>.Kickoff      "20.12. 15:30"
.Match<n>.KickoffTime  "15:30"
.Match<n>.KickoffDate  "20.12.2026"
.Match<n>.KickoffDay   abbreviated weekday
.Match<n>.IsFinished   true when the match has ended, otherwise empty
.Match<n>.IsLive       true while the match is running (ESPN: state "in"; OpenLigaDB: kickoff passed, not finished)
.Match<n>.LiveClock    running clock from the provider, e.g. "67'" or "45'+2'" (empty when not running)
.Match<n>.IsFavorite   true when either team matches the favorite
.Match<n>.Group        round name
```

The generic skin shows `#ScoreCenter.Goal.Text` in a banner above the table
while `#ScoreCenter.Goal.Active` is `true`. The goal text is only delivered
through `#ScoreCenter.Goal.Active` / `#ScoreCenter.Goal.Text`, not through
`#ScoreCenter.Status`.

`#ScoreCenter.HasLive` / `#ScoreCenter.LiveCount` follow the shown round: they
are based on the match list of the last load, so they only change while the
data is reloaded (live refresh on, round or competition switched). They are
independent of the table/matchday view. Example image that is only visible
while a match is running:

```xml
<control>
  <description>live indicator</description>
  <type>image</type>
  <id>0</id>
  <posX>900</posX>
  <posY>40</posY>
  <width>60</width>
  <height>24</height>
  <texture>live.png</texture>
  <visible>string.equals(#ScoreCenter.HasLive,true)</visible>
</control>
```

A number of running matches can be shown with a label, e.g.
`<label>#ScoreCenter.LiveCount</label>` inside
`<visible>string.equals(#ScoreCenter.HasLive,true)</visible>`.

## Keys shown in the generic footer

- `UP` / `DOWN`: move the table selection (scrolls to the next page at row 18)
- `PAGE UP` / `PAGE DOWN`: move the table selection by 18 rows (one page)
- `OK`: toggle the favorite for the selected table row; in the matchday view back to the table
- `LEFT` / `RIGHT`: table view switches to the matchday view; matchday view pages one round back / forward
- `MENU` / `CONTEXT MENU`: next competition
- `INFO`: settings
- `BACK`: leave the window
