#!/usr/bin/env python3
"""Live coverage probe for ScoreCenter league research.

Checks which competitions answer today on OpenLigaDB (the current provider)
and which football leagues answer on the ESPN public site API, so a skin or
plugin decision is based on measured answers instead of assumptions.

Usage:
    python tools/probe_leagues.py            # both providers, table output
    python tools/probe_leagues.py --json     # JSON output

Python 3.8+, standard library only.
"""

import json
import sys
import time
import urllib.error
import urllib.parse
import urllib.request

UA = {"User-Agent": "ScoreCenter-coverage-probe/1.0", "Accept": "application/json"}
OPENLIGA = "https://api.openligadb.de/"
ESPN = "https://site.api.espn.com/apis/"

# OpenLigaDB: shortcut, season, expected current competition name
OPENLIGA_CANDIDATES = [
    ("bl1", "2026"), ("bl2", "2026"), ("bl3", "2026"), ("dfb", "2026"),
    ("ERE", "2026"), ("pl", "2026"),
    ("ucl", "2026"), ("uel2026", "2026"), ("uecl2026", "2026"),
    ("ffb1", "2026"), ("dfbf", "2026"), ("WCL", "2026"),
    ("fbl1", "2025"), ("fbl2", "2025"),
    ("ch1", "2025"), ("bsl", "2025"),
    ("\u00f6bl", "2026"), ("BL\u00d6", "2026"),
    ("del", "2026"), ("del2", "2026"), ("CHL", "2026"), ("OLN", "2026"),
    ("HBL", "2023"), ("BBL1718", "2017"),
]

# ESPN: sport path, slug
ESPN_CANDIDATES = [
    ("soccer", "ger.1"), ("soccer", "eng.1"), ("soccer", "esp.1"), ("soccer", "ita.1"),
    ("soccer", "fra.1"), ("soccer", "ned.1"), ("soccer", "por.1"), ("soccer", "tur.1"),
    ("soccer", "aut.1"), ("soccer", "bel.1"), ("soccer", "sco.1"), ("soccer", "gre.1"),
    ("soccer", "den.1"), ("soccer", "nor.1"), ("soccer", "swe.1"), ("soccer", "rus.1"),
    ("soccer", "uefa.champions"), ("soccer", "uefa.europa"), ("soccer", "uefa.europa.conf"),
    ("soccer", "eng.w.1"), ("soccer", "uefa.wchampions"),
    ("basketball", "nba"), ("basketball", "wnba"), ("basketball", "euroleague"),
    ("hockey", "nhl"), ("baseball", "mlb"), ("football", "nfl"),
]


def fetch(url, timeout=25, attempts=4):
    """GET with pacing; OpenLigaDB answers 429 when requests arrive too fast."""
    started = time.time()
    for attempt in range(attempts):
        request = urllib.request.Request(url, headers=UA)
        time.sleep(0.8)
        try:
            with urllib.request.urlopen(request, timeout=timeout) as response:
                body = response.read()
            return response.status, body, round(time.time() - started, 2)
        except urllib.error.HTTPError as error:
            if error.code == 429 and attempt + 1 < attempts:
                time.sleep(4)
                continue
            return error.code, error.read()[:200], round(time.time() - started, 2)
        except Exception as error:  # noqa: BLE001 - probe reports whatever happened
            return -1, str(error).encode("utf-8"), round(time.time() - started, 2)
    return -1, b"", round(time.time() - started, 2)


def openliga_rows():
    rows = []
    for shortcut, season in OPENLIGA_CANDIDATES:
        quoted = urllib.parse.quote(shortcut)
        status, raw, _ = fetch(OPENLIGA + "getmatchdata/%s/%s" % (quoted, season))
        matches = finished = 0
        if status == 200 and raw:
            try:
                data = json.loads(raw.decode("utf-8"))
                matches = len(data)
                finished = sum(1 for m in data if m.get("matchIsFinished"))
            except Exception:  # noqa: BLE001
                matches = -1
        tstatus, traw, _ = fetch(OPENLIGA + "getbltable/%s/%s" % (quoted, season))
        table = 0
        if tstatus == 200 and traw:
            try:
                parsed = json.loads(traw.decode("utf-8"))
                table = len(parsed) if isinstance(parsed, list) else -1
            except Exception:  # noqa: BLE001
                table = -1
        rows.append({
            "provider": "OpenLigaDB", "key": "%s/%s" % (shortcut, season),
            "matches": matches, "finished": finished, "table": table,
        })
    return rows


def espn_rows():
    rows = []
    for sport, slug in ESPN_CANDIDATES:
        url = ESPN + "v2/sports/%s/%s/standings" % (sport, slug)
        status, raw, _ = fetch(url)
        entries = groups = 0
        if status == 200 and raw:
            try:
                data = json.loads(raw.decode("utf-8"))
                groups = len(data.get("children") or [])
                for group in data.get("children") or []:
                    entries += len((group.get("standings") or {}).get("entries") or [])
                if not entries:
                    entries = len((data.get("standings") or {}).get("entries") or [])
            except Exception:  # noqa: BLE001
                status = -2
        rows.append({"provider": "ESPN", "key": "%s/%s" % (sport, slug), "status": status,
                     "groups": groups, "entries": entries})
    return rows


def main():
    openliga = openliga_rows()
    espn = espn_rows()
    if "--json" in sys.argv:
        print(json.dumps({"openliga": openliga, "espn": espn}, indent=1))
        return 0

    print("OpenLigaDB")
    print("%-14s %8s %8s %6s" % ("shortcut/season", "matches", "finished", "table"))
    for row in openliga:
        print("%-14s %8d %8d %6d" % (row["key"], row["matches"], row["finished"], row["table"]))
    print()
    print("ESPN standings")
    print("%-28s %6s %6s %7s" % ("sport/slug", "status", "groups", "entries"))
    for row in espn:
        print("%-28s %6s %6d %7d" % (row["key"], row["status"], row["groups"], row["entries"]))
    return 0


if __name__ == "__main__":
    sys.exit(main())
