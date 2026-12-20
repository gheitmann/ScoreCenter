# ScoreCenter 0.3.8

Fix for the settings not being remembered: the live refresh, goal alert and
sound switches were written as `True`/`False`, while MediaPortal's
`GetValueAsBool` only reads `yes`/`no`. After saving the settings once, every
switch read back as off, so live refresh and the goal alert stayed disabled.

## Changes

- `Source/ScoreCenterSettings.cs`: `Save` writes `liveRefresh`, `goalAlert` and
  `goalSound` as `yes`/`no`; `Load` reads `yes`, `true`, `1` and `on` (so a
  hand-edited `True` in `MediaPortal.xml` also counts).
- Contains the 0.3.7 live hardening: goal detection without a previous result
  and with a score-delta fallback, refresh watchdog, shown round kept during a
  live refresh, settings written to the log on page load.
- Version 0.3.8.0.

## Verified

- `Tests/TestScoreCenter.exe`: ALL PASS.
- `ProbeBool` (reflection probe of `ReadBool` against a temp profile):
  `liveRefresh=True` -> true, `goalAlert=yes` -> true, `goalSound=no` -> false,
  missing entry -> default true.
- `dist/ScoreCenter.dll`: file version 0.3.8.0.
- MPE1: `ScoreCenter-0.3.8.mpe1` (41,664 bytes, 2 payload entries); preflight
  PASS (mp_x64); DLL inside the package matches `dist/ScoreCenter.dll`
  (SHA-256 `fb326d10c75411ac3ec9c53849af2a6b9828fca35dec13e5540cb108df0c8650`).
- Portable client smoke test (`smoke_client_mpe1.py` against
  `runtime-test-x64`): PASS, log shows `ScoreCenter.dll file version: 0.3.8.0`.

## Assets

- `ScoreCenter-0.3.8.mpe1` — installer package (41,664 bytes)
- `ScoreCenter-0.3.8.mpe1.sha256` — `1c774b9a3eb5fe35f32a9365c109fd7f63d0d86af3e3d4ddb73e90e201faf8b5`
- `ScoreCenter-0.3.8-AnyCPU.zip` — manual install (84,880 bytes)
- `ScoreCenter-0.3.8-AnyCPU.zip.sha256` — `a99bec19e7193ffb9aef89f15a23ea339721898f72a4d194c0e6ade7d96e4c8e`
