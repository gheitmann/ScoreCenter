# ScoreCenter 0.3.9

Goal alert only in the banner: the goal text is no longer copied into
`#ScoreCenter.Status`.

## Changes

- `Source/ScoreCenterWindow.cs`: `ApplyResult` clears `statusText` instead of
  writing the goal text into `#ScoreCenter.Status`. The status label is again
  reserved for loading and error messages; the goal alert is delivered only
  through `#ScoreCenter.Goal.Active` / `#ScoreCenter.Goal.Text`. Skins that
  show `#ScoreCenter.Status` in the header no longer get a second goal line
  overlapping the title while the banner is visible.
- `SKINNING.md`, `README.md`: `#ScoreCenter.Status` and `goalAlert` described
  accordingly.
- Version 0.3.9.0.

## Verified

- `dist/ScoreCenter.dll`: file version 0.3.9.0, SHA-256
  `407cf6f8fd31cf0bf766db76ab7e18c6f596e4dd8a4a825579dc2c3df4857d63`.
- MPE1: `ScoreCenter-0.3.9.mpe1` (41,659 bytes, 2 payload entries);
  `verify_mpe1.py` OK, `preflight_mpe1.py` PASS (mp_x64); DLL inside the
  package matches `dist/ScoreCenter.dll` (same SHA-256).
- Portable client smoke test (`smoke_client_mpe1.py` against
  `runtime-test-x64`): PASS, DLL loaded.

## Assets

- `ScoreCenter-0.3.9.mpe1` — installer package (41,659 bytes)
- `ScoreCenter-0.3.9.mpe1.sha256` — `b135f33f379756d540386291f6c5278fbb78b273c9a0348141812255c84c1074`
- `ScoreCenter-0.3.9-AnyCPU.zip` — manual install (85,968 bytes)
- `ScoreCenter-0.3.9-AnyCPU.zip.sha256` — `b8d1b698a089cfc594fa5e1f02dc62a0b0379f9cd968d818d0697a056ad12007`
