# ScoreCenter 0.3.11

Window ID collision with WorldNews fixed.

## Changes

- Window ID changed from `7979` to `42000`, the window ID of the original
  MyScoreCenter plugin. `7979` belongs to WorldNews (`WorldNews.xml` in stock
  skins), so both plugins can be opened side by side without conflict.
- `Skins/Generic/ScoreCenter.xml` now carries `<id>42000</id>`. The package
  update option for the generic skin file is `AlwaysOverwrite`, so skin folders
  that received the 0.3.10 file get the new ID; PureVisionHD 1080, PureVisionHD
  1080 XMAS 2025/2026 and LCARS keep their own skin files.
- Version 0.3.11.0.

## Verified

- Reflection probe against `dist/ScoreCenter.dll`: `ScoreCenterWindow.GetID` =
  42000; `WorldNewsWindow.GetID` = 7979; `WorldPlacesWindow.GetID` = 7981.
- `dist/ScoreCenter.dll` SHA-256
  `2e4b52150517eeb9933ffd0f554e0c24cccb854b6ae15dd5632dd638a31b35a1`
  (80,384 bytes, file version 0.3.11.0).
- `ScoreCenter-0.3.11.mpe1` (53,061 bytes): `verify_mpe1.py` OK, 2 payload
  entries; packaged `ScoreCenter.xml` contains `<id>42000</id>`.
- `ScoreCenter-0.3.11-AnyCPU.zip` (96,982 bytes) contains the DLL and the
  generic skin file.

## Assets

- `ScoreCenter-0.3.11.mpe1` — installer package (53,061 bytes), SHA-256
  `e3d7d121e4198fca5cc27e0ec369206695d90e1e7b51e6e095f0ced3a5df08be`
- `ScoreCenter-0.3.11-AnyCPU.zip` — manual install (96,982 bytes), SHA-256
  `0082a099d6ceebaa37b437ecfc0dbf24f1c0a55a548b4b18f791eb82148e4a2e`
