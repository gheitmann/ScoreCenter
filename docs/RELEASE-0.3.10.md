# ScoreCenter 0.3.10

Updated plugin icons for the MediaPortal Configuration plugin list.

## Changes

- `Resources/PluginIcon.png`, `Resources/PluginIconDisabled.png`: replaced with
  the final 100x100 PNG icons (football on the pitch; disabled variant in
  grayscale).
- Version 0.3.10.0.

## Verified

- `dist/ScoreCenter.dll`: file version 0.3.10.0, SHA-256
  `392c1524e90c0a8355d46ae11cc07f9df187fd2f1ecbdbe469f0923454cd0297`.
- Embedded resources `ScoreCenter.PluginIcon.png` and
  `ScoreCenter.PluginIconDisabled.png` are present (100x100) and match the
  source icons byte for byte; the `PluginIcons` attribute on
  `ScoreCenterWindow` references both.
- MPE1: `ScoreCenter-0.3.10.mpe1` (53,063 bytes, 2 payload entries);
  `verify_mpe1.py` OK, `preflight_mpe1.py` PASS (mp_x64); DLL inside the
  package matches `dist/ScoreCenter.dll` (same SHA-256).

## Assets

- `ScoreCenter-0.3.10.mpe1` — installer package (53,063 bytes)
- `ScoreCenter-0.3.10.mpe1.sha256` — `32d40aaebff2c87921dcca347149fd84620428ecb31e94ffaea8d26544431b1a`
- `ScoreCenter-0.3.10-AnyCPU.zip` — manual install (97,372 bytes)
- `ScoreCenter-0.3.10-AnyCPU.zip.sha256` — `1e0690644b728e523efd280956d9b7f21a2f573de017d710d449d89f46292da3`
