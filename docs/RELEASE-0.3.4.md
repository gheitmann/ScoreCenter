# ScoreCenter 0.3.4

Table paging for layouts with 18 visible rows.

## Changes

- `Source/ScoreCenterWindow.cs`: tables with more than 18 rows (3. Liga,
  Premier League, UEFA league phases, DEL2, CHL, up to 36 rows) are split into
  pages of 18. The page follows the selection: `DOWN` on row 18 selects row 19
  and shows rows 19-36, `UP` on row 19 returns to rows 1-18. `PAGE UP` /
  `PAGE DOWN` move the selection by 18 rows. New properties
  `#ScoreCenter.Table.Page`, `#ScoreCenter.Table.Pages`,
  `#ScoreCenter.Table.PageSize`, `#ScoreCenter.Translation.Page` and the fixed
  slots `#ScoreCenter.Table.PageRow1` … `PageRow18` (same sub-properties as
  `Row1` … `Row36`; slots without a row are `Enabled=false`). `Table.Row1` …
  `Row36` keep the raw table data unchanged.
- `Skins/Generic/ScoreCenter.xml` (regenerated with `tools/generate_skin.py`):
  binds `PageRow1` … `PageRow18` and shows a page indicator (`Seite 1/2`).
- `SKINNING.md`, `README.md`: paging properties and keys documented.
- Version 0.3.4.0.

## Verified

- `Tests/TestScoreCenter.exe`: ALL PASS (99 checks).
- `Tests/ProbeSetupForm.exe`: ALL PASS (16 checks).
- Portable MediaPortal 1.39 client (Backdrop skin with the generic
  `ScoreCenter.xml`, window 7979, German GUI, `league` = `ucl`, 36 table rows):
  - Log: `ScoreCenter.dll file version: 0.3.4.0`,
    `ScoreCenter: loaded ucl 2026 (7. Spieltag): 36 table rows, 18 matches`,
    0 exceptions.
  - Start view: ranks 1-18, `Seite 1/2`, selection on rank 1.
  - 18x `DOWN`: ranks 19-36, `Seite 2/2`, selection on rank 19.
  - 1x `UP`: ranks 1-18, `Seite 1/2`, selection on rank 18 (FC Bayern München).
- MPE1: `ScoreCenter-0.3.4.mpe1` (37,880 bytes, 2 payload entries, sections
  Welcome/Install/Complete with `InstallFiles`); `verify_mpe1.py` OK,
  `preflight_mpe1.py` PASS (mp_x64); version 0.3.4.0 in
  `MediaPortalExtension.xml`; DLL and skin hashes inside the package match
  the local build (`dist/ScoreCenter.dll` SHA-256
  `4190196590c635174758c624de84cafd89e1bcdb995244600bce6ba20220d0e3`).

## Assets

- `ScoreCenter-0.3.4.mpe1` — installer package (37,880 bytes)
- `ScoreCenter-0.3.4.mpe1.sha256` — `55594ec1c9c22bab184b7c385ee393638de7f716c40d18bd198e6803b1538814`
- `ScoreCenter-0.3.4-AnyCPU.zip` — manual install (77,781 bytes)
- `ScoreCenter-0.3.4-AnyCPU.zip.sha256` — `74b8377e64bcbf14f1f05a2870c844d514b8e0d1dcb49dfff3723853cdbe52f8`
