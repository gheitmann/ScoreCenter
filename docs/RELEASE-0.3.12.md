# ScoreCenter 0.3.12

Titan skin and matchday layout release for MediaPortal 1.39.

## Changes

- `Skins/Titan/ScoreCenter.xml`: added a Titan-specific skin for window
  42000 so the MediaPortal 1.39 default skin loads ScoreCenter; the generic
  fallback is skipped for `Titan` in `packaging/mpe1.json`.
- `Skins/Generic/ScoreCenter.xml` and `tools/generate_skin.py`: widened the
  matchday columns (kickoff, home, score, away) so times and long club names
  no longer overlap; the generator and both skin files stay in sync.
- `Source/Properties/AssemblyInfo.cs`, `build.ps1`, `packaging/mpe1.json`,
  `README.md`: version 0.3.12.0 and updated build/packaging documentation.
- `README.md`, `SKINNING.md`: document the `PureVisionHD 1080 XMAS 2026` skin
  exclusion and the 0.3.12 build example.

## Verified

- `dist/ScoreCenter.dll`: file version 0.3.12.0, SHA-256
  `127cef3e9ea2ff038bca8c7907dae08a620193960339d594ca69c90c8490c352`.
- `Skins/Generic/ScoreCenter.xml` and `Skins/Titan/ScoreCenter.xml` are
  byte-identical and match `tools/generate_skin.py` output (modulo line
  endings on checkout); both parse as well-formed XML.
- `dist/ScoreCenter-0.3.12.mpe1` and `dist/ScoreCenter-0.3.12-AnyCPU.zip`
  pass `tools/verify_mpe1.py` and their `.sha256` sidecars.

## Assets

- `ScoreCenter-0.3.12.mpe1` — installer package (58,621 bytes)
- `ScoreCenter-0.3.12.mpe1.sha256` —
  `bfab09665f578f2a35451f323b78abb2652fc1ea93e310fe477c5cf9086d938e`
- `ScoreCenter-0.3.12-AnyCPU.zip` — manual install (102,717 bytes)
- `ScoreCenter-0.3.12-AnyCPU.zip.sha256` —
  `1fed0c7b18336d0fbb4c4b8fb5dd431cac41104394ff6dff71ed5d0cc4c814a1`
