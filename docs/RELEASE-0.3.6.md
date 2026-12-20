# ScoreCenter 0.3.6

Global live properties for skins.

## Changes

- `Source/LeagueData.cs`: new `ScoreCenterData.CountLive` counts the matches of
  a list whose `InProgress` flag is set.
- `Source/ScoreCenterWindow.cs`: new properties `#ScoreCenter.LiveCount` (number
  of running matches of the shown round) and `#ScoreCenter.HasLive` (`true`
  while at least one match of the shown round is running, otherwise empty).
  Both follow the match list of the last load, independent of the view.
  `#ScoreCenter.Live` is unchanged and still reports the live refresh setting.
- `SKINNING.md`: both properties documented, example image with
  `<visible>string.equals(#ScoreCenter.HasLive,true)</visible>`.
- `README.md`: live refresh section mentions the new properties.
- `Tests/TestScoreCenter.cs`: checks for `CountLive` (null list, mixed list,
  OpenLigaDB season list).
- Version 0.3.6.0.

## Verified

- `Tests/TestScoreCenter.exe`: ALL PASS (108 checks).
- `dist/ScoreCenter.dll`: file version 0.3.6.0; UTF-16 string scan shows
  `ScoreCenter.HasLive`, `ScoreCenter.LiveCount`.
- MPE1: `ScoreCenter-0.3.6.mpe1` (41,288 bytes, 2 payload entries, sections
  Welcome/Install/Complete with `InstallFiles`); `verify_mpe1.py` OK,
  `preflight_mpe1.py` PASS (mp_x64); version 0.3.6.0 in
  `MediaPortalExtension.xml`; DLL inside the package matches the local build
  (`dist/ScoreCenter.dll` SHA-256
  `69ea3610bb8407d039e7bb04db31d072cab31ed2de390ad5fbe94b5a996ac925`).
- Portable client smoke test (`smoke_client_mpe1.py` against
  `runtime-test-x64`): PASS, log shows `ScoreCenter.dll file version: 0.3.6.0`
  and no ScoreCenter errors. The window itself was not opened.

## Assets

- `ScoreCenter-0.3.6.mpe1` — installer package (41,288 bytes)
- `ScoreCenter-0.3.6.mpe1.sha256` — `fd3f4a4604cd9f5884b0887fd95e8b10dfab312b25dfe2fd7a94197c60fbbb8d`
- `ScoreCenter-0.3.6-AnyCPU.zip` — manual install (85,484 bytes)
- `ScoreCenter-0.3.6-AnyCPU.zip.sha256` — `700f6fadb91738836ac42c07273626f66063734550973bff523cf005025eb179`
