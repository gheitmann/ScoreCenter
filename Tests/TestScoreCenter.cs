using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ScoreCenter;

namespace ScoreCenterTests
{
    internal static class TestScoreCenter
    {
        private static int failures;

        private static void Check(bool condition, string message)
        {
            Console.WriteLine((condition ? "PASS " : "FAIL ") + message);
            if (!condition)
            {
                failures++;
            }
        }

        private static string Read(string folder, string name)
        {
            return File.ReadAllText(Path.Combine(folder, name), Encoding.UTF8);
        }

        private static System.Reflection.Assembly ResolveMediaPortal(object sender, ResolveEventArgs eventArgs)
        {
            string name = new System.Reflection.AssemblyName(eventArgs.Name).Name + ".dll";
            string[] folders = { @"C:\Program Files\Team MediaPortal\MediaPortal", @"C:\Program Files\Team MediaPortal\MediaPortal\plugins\Windows" };
            foreach (string folder in folders)
            {
                string candidate = Path.Combine(folder, name);
                if (File.Exists(candidate))
                {
                    return System.Reflection.Assembly.LoadFrom(candidate);
                }
            }
            return null;
        }

        private static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            AppDomain.CurrentDomain.AssemblyResolve += ResolveMediaPortal;
            string folder = args.Length > 0 ? args[0] : ".";

            // League list
            List<LeagueEntry> leagues = ScoreCenterData.ParseLeagues(Read(folder, "olg_leagues.json"));
            Console.WriteLine("supported league entries: " + leagues.Count);
            Check(leagues.Count >= 100 && leagues.Count < 120, "league list filtered to the fifteen supported shortcuts (" + leagues.Count + ")");
            Check(ScoreCenterData.SupportedShortcuts.Length == 15, "fifteen supported shortcuts");
            Check(ScoreCenterData.LatestSeason(leagues, "bl1") == "2026", "latest bl1 season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "bl2") == "2026", "latest bl2 season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "bl3") == "2026", "latest bl3 season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "dfb") == "2026", "latest dfb season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "ucl") == "2026", "latest ucl season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "uel2026") == "2026", "latest uel2026 season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "uecl2026") == "2026", "latest uecl2026 season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "ere") == "2026", "latest ERE season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "pl") == "2026", "latest pl season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "ffb1") == "2026", "latest ffb1 season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "dfbf") == "2026", "latest dfbf season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "wcl") == "2026", "latest WCL season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "del") == "2026", "latest del season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "del2") == "2026", "latest DEL2 season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "chl") == "2026", "latest CHL season is 2026");
            Check(ScoreCenterData.HasTable("ucl") && ScoreCenterData.HasTable("uel2026"), "ucl and uel2026 have tables");
            Check(ScoreCenterData.HasTable("ere") && ScoreCenterData.HasTable("del"), "ere and del have tables");
            Check(ScoreCenterData.SeasonLabel("2026") == "2026/2027", "season label 2026/2027");
            Check(ScoreCenterData.SeasonLabel("") == "", "empty season label");
            Check(ScoreCenterData.HasTable("bl1") && !ScoreCenterData.HasTable("dfb"), "bl1 has table, dfb has none");
            Check(ScoreCenterData.IsCup("dfbf") && !ScoreCenterData.HasTable("dfbf"), "dfbf is a cup without table");

            // Table
            List<TeamRow> table = ScoreCenterData.ParseTable(Read(folder, "olg_t.json"));
            Check(table.Count == 18, "bl1 table has 18 rows (got " + table.Count + ")");
            if (table.Count > 0)
            {
                TeamRow first = table[0];
                TeamRow last = table[table.Count - 1];
                Console.WriteLine("rank 1: " + first.TeamName + " " + first.Points + " pts " + first.GoalsText() + " (" + first.GoalDiffText() + ")");
                Console.WriteLine("rank 18: " + last.TeamName + " " + last.Points + " pts " + last.GoalsText());
                Check(first.Rank == 1 && last.Rank == 18, "ranks assigned 1..18");
                bool sorted = true;
                for (int i = 1; i < table.Count; i++)
                {
                    if (table[i - 1].Points < table[i].Points) sorted = false;
                }
                Check(sorted, "table sorted by points descending");
                TeamRow bayern = null;
                foreach (TeamRow row in table)
                {
                    if (row.TeamName.IndexOf("Bayern", StringComparison.OrdinalIgnoreCase) >= 0) bayern = row;
                }
                Check(bayern != null && bayern.Points > 0, "Bayern row present with points");
                if (bayern != null)
                {
                    Console.WriteLine("favorite match 'Bayern': " + ScoreCenterData.MatchesFavorite(bayern.TeamName, "Bayern"));
                    Check(ScoreCenterData.MatchesFavorite(bayern.TeamName, "Bayern"), "favorite substring matches Bayern");
                    Check(!ScoreCenterData.MatchesFavorite(bayern.TeamName, "Dortmund"), "favorite does not match other club");
                    Check(ScoreCenterData.MatchesFavorite("FC Bayern München", "FC Bayern München"), "favorite exact match");
                }
            }

            // Matches
            List<MatchRow> matches = ScoreCenterData.ParseMatches(Read(folder, "m_bl1.json"));
            Check(matches.Count == 306, "bl1 season has 306 matches (got " + matches.Count + ")");
            string group = ScoreCenterData.CurrentGroup(matches);
            Console.WriteLine("current bl1 round: " + group);
            Check(group == "14. Spieltag", "current bl1 round is 14. Spieltag");
            List<MatchRow> round = ScoreCenterData.GroupMatches(matches, group);
            Check(round.Count == 9, "14. Spieltag has 9 matches (got " + round.Count + ")");
            if (round.Count > 0)
            {
                MatchRow m = round[0];
                Console.WriteLine("first match: " + m.Kickoff.ToString("dd.MM.yyyy HH:mm") + " " + m.Home + " vs " + m.Away + " " + m.ScoreText());
                Check(m.Kickoff != DateTime.MinValue, "kickoff parsed");
            }
            MatchRow finishedGame = null;
            foreach (MatchRow m in matches)
            {
                if (m.Finished && m.HasResult)
                {
                    finishedGame = m;
                    break;
                }
            }
            Check(finishedGame != null, "a finished match with a result exists");
            if (finishedGame != null)
            {
                Console.WriteLine("finished sample: " + finishedGame.Home + " " + finishedGame.ScoreText() + " " + finishedGame.Away);
                Check(finishedGame.ScoreText().IndexOf(':') > 0, "score text uses colon");
            }

            List<MatchRow> dfb = ScoreCenterData.ParseMatches(Read(folder, "m_dfb.json"));
            string dfbGroup = ScoreCenterData.CurrentGroup(dfb);
            Console.WriteLine("current dfb round: " + dfbGroup + " (" + ScoreCenterData.GroupMatches(dfb, dfbGroup).Count + " matches)");
            Check(dfbGroup == "Viertelfinale", "current dfb round is Viertelfinale");
            Check(ScoreCenterData.GroupMatches(dfb, dfbGroup).Count == 4, "Viertelfinale has 4 matches");

            // Champions League: all rounds in order, table with 36 teams
            List<MatchRow> ucl = ScoreCenterData.ParseMatches(Read(folder, "m_ucl.json"));
            Check(ucl.Count == 144, "ucl season has 144 matches (got " + ucl.Count + ")");
            List<string> uclGroups = ScoreCenterData.GroupNames(ucl);
            Console.WriteLine("ucl rounds: " + string.Join(" | ", uclGroups.ToArray()));
            Check(uclGroups.Count == 8, "ucl has 8 rounds (got " + uclGroups.Count + ")");
            string uclGroup = ScoreCenterData.CurrentGroup(ucl);
            Console.WriteLine("current ucl round: " + uclGroup + " (index " + uclGroups.IndexOf(uclGroup) + ")");
            Check(uclGroups.IndexOf(uclGroup) >= 0, "current ucl round is part of the round list");
            Check(uclGroups.IndexOf(uclGroup) + 1 < uclGroups.Count, "a next ucl round exists for paging");
            Check(ScoreCenterData.GroupMatches(ucl, uclGroups[0]).Count == 18, "first ucl round has 18 matches");
            List<TeamRow> uclTable = ScoreCenterData.ParseTable(Read(folder, "t_ucl.json"));
            Console.WriteLine("ucl table rows: " + uclTable.Count + ", first: " + (uclTable.Count > 0 ? uclTable[0].TeamName : "-"));
            Check(uclTable.Count == 36, "ucl table has 36 rows (got " + uclTable.Count + ")");

            // Eredivisie, Conference League and DEL: further competitions through the same parser
            List<MatchRow> ere = ScoreCenterData.ParseMatches(Read(folder, "m_ere.json"));
            Check(ere.Count == 306, "eredivisie season has 306 matches (got " + ere.Count + ")");
            List<string> ereGroups = ScoreCenterData.GroupNames(ere);
            string ereGroup = ScoreCenterData.CurrentGroup(ere);
            Console.WriteLine("eredivisie: " + ereGroups.Count + " rounds, current " + ereGroup + " (" + ScoreCenterData.GroupMatches(ere, ereGroup).Count + " matches)");
            Check(ereGroups.Count == 34, "eredivisie has 34 rounds (got " + ereGroups.Count + ")");
            Check(ScoreCenterData.GroupMatches(ere, ereGroup).Count == 9, "eredivisie round has 9 matches");
            List<TeamRow> ereTable = ScoreCenterData.ParseTable(Read(folder, "t_ere.json"));
            Check(ereTable.Count == 18, "eredivisie table has 18 rows (got " + ereTable.Count + ")");

            List<MatchRow> uecl = ScoreCenterData.ParseMatches(Read(folder, "m_uecl2026.json"));
            Check(uecl.Count == 108, "conference league season has 108 matches (got " + uecl.Count + ")");
            Check(ScoreCenterData.GroupNames(uecl).Count == 6, "conference league has 6 rounds (got " + ScoreCenterData.GroupNames(uecl).Count + ")");
            List<TeamRow> ueclTable = ScoreCenterData.ParseTable(Read(folder, "t_uecl2026.json"));
            Check(ueclTable.Count == 36, "conference league table has 36 rows (got " + ueclTable.Count + ")");

            List<MatchRow> del = ScoreCenterData.ParseMatches(Read(folder, "m_del.json"));
            Check(del.Count == 364, "del season has 364 matches (got " + del.Count + ")");
            Check(ScoreCenterData.GroupNames(del).Count == 52, "del has 52 rounds (got " + ScoreCenterData.GroupNames(del).Count + ")");
            List<TeamRow> delTable = ScoreCenterData.ParseTable(Read(folder, "t_del.json"));
            Check(delTable.Count == 14, "del table has 14 rows (got " + delTable.Count + ")");
            List<TeamRow> plTable = ScoreCenterData.ParseTable(Read(folder, "t_pl.json"));
            Check(plTable.Count == 20, "premier league table has 20 rows (got " + plTable.Count + ")");
            List<TeamRow> ffb1Table = ScoreCenterData.ParseTable(Read(folder, "t_ffb1.json"));
            Check(ffb1Table.Count == 14, "frauen-bundesliga table has 14 rows (got " + ffb1Table.Count + ")");
            List<TeamRow> wclTable = ScoreCenterData.ParseTable(Read(folder, "t_wcl.json"));
            Check(wclTable.Count == 18, "women's champions league table has 18 rows (got " + wclTable.Count + ")");

            // Cached settings round trip (no MediaPortal settings store needed)
            ScoreCenterSettings settings = new ScoreCenterSettings();
            settings.SetCachedLeagues(leagues);
            List<LeagueEntry> cached = ScoreCenterSettings.ParseCachedLeagues(settings.CachedLeagues);
            Check(cached.Count == leagues.Count, "cached league list round trip (" + cached.Count + ")");
            Check(ScoreCenterSettings.ParseCachedLeagues(settings.CachedLeagues).Count > 0, "cached leagues parsed");
            Check(ScoreCenterData.LatestSeason(cached, "dfb") == "2026", "latest dfb season from cache");
            Check(settings.LeaguesUpdatedTimeUtc() != DateTime.MinValue, "leagues timestamp set");

            // Competitions offered in the MENU selection dialog
            ScoreCenterSettings selection = new ScoreCenterSettings();
            Check(selection.GetEnabledLeagues().Count == 36, "empty enabledLeagues means all 36 competitions (" + selection.GetEnabledLeagues().Count + ")");
            selection.EnabledLeagues = "esp.1, bl1,bogus,bl1";
            List<string> pickedLeagues = selection.GetEnabledLeagues();
            Check(pickedLeagues.Count == 2 && pickedLeagues[0] == "bl1" && pickedLeagues[1] == "esp.1",
                "enabled leagues: duplicates and unknown tokens dropped, canonical order bl1, esp.1");
            selection.EnabledLeagues = "bogus,unknown";
            Check(selection.GetEnabledLeagues().Count == 36, "only unknown tokens fall back to all competitions");
            selection.EnabledLeagues = " ESP.1 , bl1 ";
            selection.Normalize();
            Check(selection.EnabledLeagues == "bl1,esp.1", "normalize writes canonical comma list (got '" + selection.EnabledLeagues + "')");
            selection.EnabledLeagues = "bl2";
            selection.Normalize();
            Check(selection.EnabledLeagues == "bl2", "single competition stays single");
            selection.EnabledLeagues = "";
            selection.Normalize();
            Check(selection.EnabledLeagues == "", "empty stays empty (all competitions)");
            Check(ScoreCenterSettings.FormatEnabledLeagues(pickedLeagues) == "bl1,esp.1", "format enabled leagues");
            Check(ScoreCenterSettings.AllShortcuts().Count == 36 && ScoreCenterSettings.AllShortcuts()[0] == "bl1" &&
                  ScoreCenterSettings.AllShortcuts()[15] == "esp.1", "all shortcuts: OpenLigaDB first, then ESPN");

            // ESPN provider: standings and week windows
            Check(EspnData.IsEspn("esp.1") && EspnData.IsEspn("ENG.W.1") && !EspnData.IsEspn("bl1") && !EspnData.IsEspn("ere"),
                "ESPN slugs are recognised, OpenLigaDB shortcuts are not");
            Check(EspnData.SupportedShortcuts().Length == 21, "21 ESPN leagues (" + EspnData.SupportedShortcuts().Length + ")");
            Check(EspnData.TitleFor("esp.1") == "LaLiga" && EspnData.TitleFor("ita.1") == "Serie A", "ESPN league titles");

            // Country of each competition (shown behind the league name)
            Check(ScoreCenterData.CountryFor("bl1") == "Germany" && ScoreCenterData.CountryFor("del2") == "Germany",
                "OpenLigaDB German competitions carry Germany");
            Check(ScoreCenterData.CountryFor("ucl") == "Europe" && ScoreCenterData.CountryFor("chl") == "Europe",
                "UEFA and hockey CHL competitions carry Europe");
            Check(ScoreCenterData.CountryFor("ere") == "Netherlands" && ScoreCenterData.CountryFor("pl") == "England",
                "eredivisie and premier league countries");
            Check(EspnData.CountryFor("esp.1") == "Spain" && EspnData.CountryFor("ita.2") == "Italy" &&
                  EspnData.CountryFor("aut.1") == "Austria" && EspnData.CountryFor("eng.w.1") == "England",
                "ESPN league countries");
            Check(EspnData.CountryFor("bl1") == "" && ScoreCenterData.CountryFor("esp.1") == "",
                "providers do not claim foreign shortcuts");
            int withCountry = 0;
            foreach (string shortcut in ScoreCenterSettings.AllShortcuts())
            {
                if (ScoreCenterData.CountryFor(shortcut).Length > 0 || EspnData.CountryFor(shortcut).Length > 0)
                {
                    withCountry++;
                }
            }
            Check(withCountry == 36, "every competition has a country (" + withCountry + ")");
            Check(EspnData.WeekStart(new DateTime(2026, 12, 19)) == new DateTime(2026, 12, 15), "week starts on Tuesday (got " + EspnData.WeekStart(new DateTime(2026, 12, 19)).ToString("yyyy-MM-dd") + ")");
            Check(EspnData.WeekLabel(new DateTime(2026, 12, 15)) == "15.12. - 21.12.", "week label");
            Check(EspnData.WeekStarts(2026).Count == EspnData.WeekLabels(2026).Count && EspnData.WeekStarts(2026).Count >= 52, "season has 52+ week windows (" + EspnData.WeekStarts(2026).Count + ")");
            Check(EspnData.CurrentSeasonYear() >= 2026, "current ESPN season year (" + EspnData.CurrentSeasonYear() + ")");
            Check(EspnData.SeasonYears(4)[0] == EspnData.CurrentSeasonYear().ToString() && EspnData.SeasonYears(4).Length == 4, "four ESPN season years");

            List<TeamRow> espTable = EspnData.ParseStandings(Read(folder, "esp1_standings_2026.json"));
            Check(espTable.Count == 20, "LaLiga table has 20 rows (got " + espTable.Count + ")");
            Check(espTable[0].TeamName == "Barcelona" && espTable[0].Rank == 1 && espTable[0].ShortName == "BAR", "LaLiga leader Barcelona rank 1, short BAR");
            Check(espTable[0].Played == 17 && espTable[0].Won == 16 && espTable[0].Draw == 0 && espTable[0].Lost == 1, "LaLiga leader record 17/16/0/1");
            Check(espTable[0].Goals == 68 && espTable[0].OpponentGoals == 18 && espTable[0].GoalDiff == 50 && espTable[0].Points == 48, "LaLiga leader goals 68:18, +50, 48 points");
            Check(espTable[19].Rank == 20, "LaLiga last rank 20 (got " + espTable[19].Rank + ")");

            List<TeamRow> espTable2025 = EspnData.ParseStandings(Read(folder, "esp1_standings_2025.json"));
            Check(espTable2025.Count == 20 && espTable2025[0].TeamName == "Barcelona" && espTable2025[0].Played == 38 && espTable2025[0].Points == 94,
                "LaLiga 2025/26 table: Barcelona 94 points after 38 matches");
            List<TeamRow> itaTable = EspnData.ParseStandings(Read(folder, "ita1_standings_2026.json"));
            Check(itaTable.Count == 20 && itaTable[0].TeamName == "Lazio" && itaTable[0].Points == 42 && itaTable[19].TeamName == "Udinese",
                "Serie A table: Lazio 42 points, Udinese last");

            string espnMonth = Read(folder, "esp1_scoreboard_202612.json");
            List<MatchRow> week = EspnData.ParseScoreboard(espnMonth, new DateTime(2026, 12, 15), "15.12. - 21.12.");
            Console.WriteLine("ESPN LaLiga week 15.12.-21.12.: " + week.Count + " matches, first " + (week.Count > 0 ? week[0].Kickoff.ToString("dd.MM. HH:mm") + " " + week[0].Home + " - " + week[0].Away : "-"));
            Check(week.Count == 10, "LaLiga week 15.12.-21.12. has 10 matches (got " + week.Count + ")");
            Check(week.TrueForAll(delegate(MatchRow m) { return m.Group == "15.12. - 21.12."; }), "week matches carry the window label");
            Check(week[0].Home == "Sevilla" && week[0].HomeGoals == 2 && week[0].AwayGoals == 0 && week[0].HasResult && !week[0].Finished,
                "running match keeps its score (Sevilla 2:0), not finished");
            Check(!week[1].HasResult && week[1].ScoreText() == "-:-", "scheduled match has no result and shows -:- (" + week[1].Home + ")");
            Check(week[0].Kickoff <= week[week.Count - 1].Kickoff, "week matches sorted by kickoff");
            Check(week.TrueForAll(delegate(MatchRow m) { return m.Kickoff >= new DateTime(2026, 12, 15) && m.Kickoff < new DateTime(2026, 12, 22); }), "week matches stay inside the window");
            List<MatchRow> weekBefore = EspnData.ParseScoreboard(espnMonth, new DateTime(2026, 12, 8), "08.12. - 14.12.");
            Check(weekBefore.Count == 11, "LaLiga week 08.12.-14.12. has 11 matches (got " + weekBefore.Count + ")");
            Check(weekBefore.TrueForAll(delegate(MatchRow m) { return m.Finished && m.HasResult && m.Kickoff >= new DateTime(2026, 12, 8) && m.Kickoff < new DateTime(2026, 12, 15); }),
                "week 08.12.-14.12. matches are finished with results");

            // Goals: OpenLigaDB goal list and ESPN scoring plays
            MatchRow olgGoals = null;
            foreach (MatchRow m in matches)
            {
                if (m.Finished && m.Goals.Count > 0)
                {
                    olgGoals = m;
                    break;
                }
            }
            Check(olgGoals != null, "OpenLigaDB: a finished match carries goals");
            if (olgGoals != null)
            {
                GoalRow lastGoal = olgGoals.Goals[olgGoals.Goals.Count - 1];
                Console.WriteLine("OpenLigaDB goal sample: " + olgGoals.Home + " " + olgGoals.ScoreText() + " " + olgGoals.Away +
                                  " -> " + lastGoal.MinuteText + " " + lastGoal.Scorer + " " + lastGoal.HomeScore + ":" + lastGoal.AwayScore);
                Check(lastGoal.Scorer.Length > 0 && lastGoal.Minute > 0 && lastGoal.MinuteText.EndsWith("."),
                    "OpenLigaDB goal has scorer, minute and minute text");
                Check(lastGoal.HomeScore == olgGoals.HomeGoals && lastGoal.AwayScore == olgGoals.AwayGoals,
                    "OpenLigaDB last goal score matches the final score (" + lastGoal.HomeScore + ":" + lastGoal.AwayScore +
                    " vs " + olgGoals.ScoreText() + ")");
                bool sideConsistent = true;
                int previousTotal = 0;
                foreach (GoalRow goal in olgGoals.Goals)
                {
                    int total = goal.HomeScore + goal.AwayScore;
                    if (total <= previousTotal) sideConsistent = false;
                    previousTotal = total;
                }
                Check(sideConsistent, "OpenLigaDB goal scores increase with every goal");
            }
            int espnGoalMatches = 0;
            int espnOwnGoalMatches = 0;
            MatchRow espnSample = null;
            foreach (MatchRow m in week)
            {
                if (m.Goals.Count > 0)
                {
                    espnGoalMatches++;
                    if (espnSample == null) espnSample = m;
                    GoalRow last = m.Goals[m.Goals.Count - 1];
                    if (m.Finished && (last.HomeScore != m.HomeGoals || last.AwayScore != m.AwayGoals))
                    {
                        espnOwnGoalMatches++;
                    }
                    if (last.Scorer.Length == 0 || last.MinuteText.Length == 0)
                    {
                        espnOwnGoalMatches++;
                    }
                }
            }
            Check(espnGoalMatches > 0, "ESPN: week matches carry scoring plays (" + espnGoalMatches + ")");
            Check(espnOwnGoalMatches == 0, "ESPN: last scoring play matches the final score and has scorer/minute (" + espnOwnGoalMatches + " mismatches)");
            if (espnSample != null)
            {
                GoalRow last = espnSample.Goals[espnSample.Goals.Count - 1];
                Console.WriteLine("ESPN goal sample: " + espnSample.Home + " " + espnSample.ScoreText() + " " + espnSample.Away +
                                  " -> " + last.MinuteText + " " + last.Scorer + " " + last.HomeScore + ":" + last.AwayScore);
            }
            MatchRow espnRunning = null;
            foreach (MatchRow m in week)
            {
                if (m.InProgress)
                {
                    espnRunning = m;
                    break;
                }
            }
            Check(espnRunning == null || espnRunning.LiveClock.Length > 0, "ESPN: running match carries the live clock");

            Check(ScoreCenterData.CountLive(null) == 0, "CountLive(null) is 0");
            List<MatchRow> liveProbe = new List<MatchRow>();
            liveProbe.Add(new MatchRow());
            liveProbe.Add(new MatchRow { InProgress = true });
            liveProbe.Add(new MatchRow { InProgress = true });
            liveProbe.Add(null);
            Check(ScoreCenterData.CountLive(liveProbe) == 2, "CountLive counts running matches (" + ScoreCenterData.CountLive(liveProbe) + ")");
            Check(ScoreCenterData.CountLive(matches) >= 0, "CountLive on the OpenLigaDB season list");

            // Live HTTP check through the plugin client
            if (args.Length > 1 && args[1] == "live")
            {
                try
                {
                    string live = OpenLigaDbClient.Get("getmatchdata/bl1/2026");
                    List<MatchRow> liveMatches = ScoreCenterData.ParseMatches(live);
                    Console.WriteLine("live fetch: " + live.Length + " chars, " + liveMatches.Count + " matches, round " +
                                      ScoreCenterData.CurrentGroup(liveMatches));
                    Check(liveMatches.Count == 306, "live fetch returns 306 matches");

                    string liveStandings = EspnClient.GetStandings("esp.1", EspnData.CurrentSeasonYear().ToString(System.Globalization.CultureInfo.InvariantCulture));
                    List<TeamRow> liveTable = EspnData.ParseStandings(liveStandings);
                    Console.WriteLine("live ESPN standings: " + liveStandings.Length + " chars, " + liveTable.Count + " rows, first " +
                                      (liveTable.Count > 0 ? liveTable[0].TeamName + " " + liveTable[0].Points : "-"));
                    Check(liveTable.Count == 20, "live ESPN LaLiga standings have 20 rows (" + liveTable.Count + ")");
                    DateTime liveWeekStart = EspnData.WeekStart(DateTime.Today);
                    string liveMonth = EspnClient.GetMonthScoreboard("esp.1", DateTime.Today.ToString("yyyyMM", System.Globalization.CultureInfo.InvariantCulture));
                    List<MatchRow> liveWeek = EspnData.ParseScoreboard(liveMonth, liveWeekStart, EspnData.WeekLabel(liveWeekStart));
                    Console.WriteLine("live ESPN month: " + liveMonth.Length + " chars, week " + EspnData.WeekLabel(liveWeekStart) + ": " + liveWeek.Count + " matches");
                    Check(liveWeek.Count > 0, "live ESPN month returns matches for the current week");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("LIVE FAIL " + ex.Message);
                    failures++;
                }
            }

            Console.WriteLine(failures == 0 ? "ALL PASS" : ("FAILURES: " + failures));
            return failures == 0 ? 0 : 1;
        }
    }
}
