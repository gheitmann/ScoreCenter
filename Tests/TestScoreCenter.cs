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
