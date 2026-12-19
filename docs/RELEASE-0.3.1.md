# ScoreCenter 0.3.1

Handling of upstream outages: short retry on transient HTTP errors and a
readable status line instead of the raw .NET exception text. No functional
or property changes.

## Changes

- Both HTTP clients (`Source/OpenLigaDbClient.cs`, `Source/EspnClient.cs`)
  retry on HTTP 503, 504, 408 and timeouts: up to 3 attempts, waiting 2 s and
  4 s between them. Other errors fail immediately.
- `Source/ScoreCenterWindow.cs`: the status line shows
  `OpenLigaDB nicht erreichbar (HTTP 503)` / `OpenLigaDB not reachable (HTTP 503)`
  (and the same for ESPN) for HTTP failures, and `…: Zeitüberschreitung` /
  `…: timeout` for timeouts. The log still records the raw exception message.
- Version 0.3.1.0.

## Background

On 19 December 2026 `api.openligadb.de` answered every request with HTTP 503
(`The service is unavailable.`) for several minutes; `www.openligadb.de` and
the ESPN API stayed reachable. ScoreCenter 0.3.0 showed the raw .NET text
("Der Remote Server hat einen Fehler zurückgegeben (503) Server nicht
verfügbar") and did not retry. The API recovered on its own.

## Verified

- Probe against the live API while it returned 503: `OpenLigaDbClient.Get`
  made 3 attempts (6,374 ms total) and then threw the `WebException`;
  `FriendlyError` produced `OpenLigaDB nicht erreichbar (HTTP 503)` (German)
  and `OpenLigaDB not reachable (HTTP 503)` (English); `ESPN esp.1` standings
  still parsed 20 rows (Barcelona 48 P).
- Portable MediaPortal 1.39 client (Titan, window 7979):
  `ScoreCenter.dll file version: 0.3.1.0`; during the 503 outage the log
  recorded `ScoreCenter: loading failed: Der Remoteserver hat einen Fehler
  zurückgegeben: (503) Server nicht verfügbar.` 6.3 s after the window opened
  (retries included). After the API recovered: `ScoreCenter: loaded bl1 2026
  (14. Spieltag): 18 table rows, 9 matches` and `ScoreCenter: loaded esp.1
  2026 (15.12. - 21.12.): 20 table rows, 10 matches`, no ScoreCenter
  exceptions.
- MPE1: `ScoreCenter-0.3.1.mpe1` (37,236 bytes, 2 payload entries, sections
  Welcome/Install/Complete with `InstallFiles`); `verify_mpe1.py` OK; DLL
  SHA-256 inside the package matches `dist/ScoreCenter.dll`
  (`1f150cc51494c3ac5a6ca27f8683a47713b37a457004ba8cffc69f66b86d45fb`).

## Assets

- `ScoreCenter-0.3.1.mpe1` — installer package (37,236 bytes)
- `ScoreCenter-0.3.1.mpe1.sha256`
- `ScoreCenter-0.3.1-AnyCPU.zip` — manual install (72,258 bytes)
- `ScoreCenter-0.3.1-AnyCPU.zip.sha256`
