# ScoreCenter 0.3.5

Live refresh while the window is open and a goal alert with optional sound.

## Changes

- `Source/LeagueData.cs`: new `GoalRow` (minute, minute text, scorer, side,
  score, penalty, own goal). `MatchRow` carries `Goals`, `InProgress` and
  `LiveClock`. `ScoreCenterData.ParseMatches` reads the OpenLigaDB `goals`
  list and marks unfinished matches as in progress from the kickoff time.
- `Source/EspnData.cs`: `ParseScoreboard` reads the ESPN scoring plays
  (`competition.details`, `scoringPlay`, `shootout=false`) including clock,
  team side, scorer, penalty and own goal; accumulates the score by clock
  order; sets `InProgress` and `LiveClock` from `status.type.state` /
  `status.displayClock`.
- `Source/EspnClient.cs`: `GetMonthScoreboardLive` bypasses the 10 minute
  in-memory cache for live refreshes.
- `Source/ScoreCenterSettings.cs`, `Source/ScoreCenterSetupForm.cs`: new
  settings `liveRefresh` (default true), `liveSeconds` (30-600, default 60),
  `goalAlert` (default true), `goalSound` (default true), `goalSoundFile`
  (default `goal.wav`); settings dialog shows them below the competition
  checklist.
- `Source/ScoreCenterWindow.cs`: while the window is open the plugin reloads
  matches and table every `liveSeconds` seconds (silent, no "Loading" flash;
  the ESPN week stays on the shown week). `ApplyResult` compares the new
  goals per match with the previous load; a new goal sets
  `#ScoreCenter.Goal.Active` / `#ScoreCenter.Goal.Text` for 30 seconds, writes
  the same text to `#ScoreCenter.Status` and plays `goalSoundFile` through
  `MediaPortal.Util.Utils.PlaySound` when `goalSound` is on. New properties
  `#ScoreCenter.Live`, `#ScoreCenter.Translation.Goal` and per match
  `.IsLive` / `.LiveClock`.
- `tools/generate_skin.py`, `Skins/Generic/ScoreCenter.xml`: goal banner label
  bound to `#ScoreCenter.Goal.Text`, visible while `#ScoreCenter.Goal.Active`
  is true.
- `SKINNING.md`, `README.md`: live refresh, goal alert and new properties
  documented.
- Version 0.3.5.0.

## Verified

- `Tests/TestScoreCenter.exe`: ALL PASS (105 checks), including OpenLigaDB
  goal list (scorer, minute, score progression, final score) and ESPN scoring
  plays (scorer, minute, final score, live clock).
- `Tests/ProbeSetupForm.exe`: ALL PASS (16 checks), new controls inside the
  560x628 client area.
- `dist/ScoreCenter.dll`: file version 0.3.5.0; UTF-16 string scan shows
  `ScoreCenter.Goal.Active`, `ScoreCenter.Goal.Text`, `ScoreCenter.Live`,
  `liveSeconds`, `goalAlert`, `goalSoundFile`.
- MPE1: `ScoreCenter-0.3.5.mpe1` (41,126 bytes, 2 payload entries,
  sections Welcome/Install/Complete with `InstallFiles`); `verify_mpe1.py` OK,
  `preflight_mpe1.py` PASS (mp_x64); version 0.3.5.0 in
  `MediaPortalExtension.xml`; DLL and skin hashes inside the package match
  the local build (`dist/ScoreCenter.dll` SHA-256
  `64e61daad81b55f55923d81c91f1694465f5a126f8804ef0d9e5d5c4793cf29b`).
- Portable client smoke test not run: a MediaPortal instance was running on
  the build machine (`Main: MediaPortal is already running`). The live goal
  alert path (window open while a goal is scored) was therefore not exercised
  in a running client.

## Assets

- `ScoreCenter-0.3.5.mpe1` — installer package (41,126 bytes)
- `ScoreCenter-0.3.5.mpe1.sha256` — `3218548bb5bf679be5ab4527678a38f7c36b408811d9d6f04019526820a94b56`
- `ScoreCenter-0.3.5-AnyCPU.zip` — manual install (83,326 bytes)
- `ScoreCenter-0.3.5-AnyCPU.zip.sha256` — `7eb6c823b793e4262f505a4930a44a0cb6f8259efcf64e574f965b7dc8b92ab4`
