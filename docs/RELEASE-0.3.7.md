# ScoreCenter 0.3.7

Live refresh and goal alert hardening; diagnostics for the field report that the
score did not refresh and no banner appeared while the window stayed open.

## Changes

- `Source/ScoreCenterWindow.cs`: `DetectGoals` no longer requires the previous
  load to carry a result and falls back to the score delta when a source updates
  the score before its scoring-play list. A goal scored between window open and
  the first refresh is therefore not dropped, and a missing goal list still
  raises the banner (`Goal! (Home 1:0 Away)` without scorer/minute).
- `Source/ScoreCenterWindow.cs`: a live refresh whose worker does not return
  within `liveSeconds + 30` seconds is abandoned and a new request is started,
  so one hanging HTTP request cannot stop the refresh loop.
- `Source/ScoreCenterWindow.cs`: during a live refresh the shown round of an
  OpenLigaDB competition is kept instead of re-running `CurrentGroup` (which
  moved the window to the next round right after the last match ended).
- `Source/ScoreCenterWindow.cs`: `OnPageLoad` writes the effective settings
  (`league`, `view`, `liveRefresh`, `liveSeconds`, `goalAlert`, `goalSound`,
  `goalSoundFile`) to the log; every applied refresh already logs
  `ScoreCenter: loaded ...`.
- Version 0.3.7.0.

## Verified

- `Tests/TestScoreCenter.exe`: ALL PASS.
- `dist/ScoreCenter.dll`: file version 0.3.7.0.
- MPE1: `ScoreCenter-0.3.7.mpe1` (41,629 bytes, 2 payload entries,
  sections Welcome/Install/Complete with `InstallFiles`); DLL inside the
  package matches `dist/ScoreCenter.dll` (SHA-256
  `81e479dcd87cf042795b4d335790196befdbb1fbe15d9b8132f6159704411fca` for
  the package).
- Portable client smoke test (`smoke_client_mpe1.py` against
  `runtime-test-x64`): PASS, log shows `ScoreCenter.dll file version: 0.3.7.0`
  and no ScoreCenter errors; the window itself was not opened.

## Assets

- `ScoreCenter-0.3.7.mpe1` — installer package (41,629 bytes)
- `ScoreCenter-0.3.7.mpe1.sha256` — `81e479dcd87cf042795b4d335790196befdbb1fbe15d9b8132f6159704411fca`
- `ScoreCenter-0.3.7-AnyCPU.zip` — manual install (84,642 bytes)
- `ScoreCenter-0.3.7-AnyCPU.zip.sha256` — `87f629d162d55b5623887cb983df1efc3f9c488798fed1376013d49ab3db99db`
