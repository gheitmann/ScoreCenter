# Skinning ScoreCenter

The plugin loads `GUIGraphicsContext.Skin + "\ScoreCenter.xml"`. The DLL is
skin independent and does not draw anything itself: all output is delivered
through skin properties, so a skin decides the layout.

## Window ID

`7979`

## Controls

| ID | Type | Purpose |
| --- | --- | --- |
| 50 | `button` | hidden focus anchor (`defaultcontrol`) |
| 4, 5, 6 | `label` | optional direct labels (header, footer, view line) |
| 0 | `label` | any label bound to a `#ScoreCenter.*` property |

All other content is placed with plain labels (id `0`) bound to properties.
The generic file `Skins\Generic\ScoreCenter.xml` is installed into every
installed skin as fallback (`NeverOverwrite`) except `PureVisionHD 1080`,
`PureVisionHD 1080 XMAS 2025` and `LCARS`, so skin-specific files always
win and those skins keep their own files untouched.

## Global properties

```
#ScoreCenter.League            Bundesliga | 2. Bundesliga | 3. Liga | DFB-Pokal | Champions League | Europa League
#ScoreCenter.LeagueName        league name as delivered by the API
#ScoreCenter.Season            2026/2027
#ScoreCenter.View              table | matches
#ScoreCenter.ViewName          translated view name
#ScoreCenter.MatchDay          round of the match list (14. Spieltag, Viertelfinale, ...)
#ScoreCenter.Status            loading text or error text, empty when loaded
#ScoreCenter.LastUpdate        dd.MM.yyyy HH:mm of the last successful load
#ScoreCenter.FavoriteTeam      configured favorite team
#ScoreCenter.FavoriteSet       true | false
#ScoreCenter.Table.Available   true | false (false for DFB-Pokal)
#ScoreCenter.Table.Rows        number of table rows in the data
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
#ScoreCenter.Translation.Footer
```

## Table rows: `#ScoreCenter.Table.Row1` … `Row20`

One block per row, `<n>` from 1 to 20 (Bundesliga 18 rows, 3. Liga 20 rows).
Champions League and Europa League have a league phase with 36 teams:
`#ScoreCenter.Table.Rows` reports 36, the window delivers `Row1` … `Row20`.

```
.Row<n>.Enabled     true | false
.Row<n>.Rank        1 … 20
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
.Match<n>.IsFavorite   true when either team matches the favorite
.Match<n>.Group        round name
```

## Keys shown in the generic footer

- `UP` / `DOWN`, `PAGE UP` / `PAGE DOWN`: move the table selection
- `OK`: toggle the favorite for the selected table row; in the matchday view back to the table
- `LEFT` / `RIGHT`: table view switches to the matchday view; matchday view pages one round back / forward
- `MENU` / `CONTEXT MENU`: next competition
- `INFO`: settings
- `BACK`: leave the window
