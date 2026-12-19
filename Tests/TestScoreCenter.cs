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
            Check(leagues.Count >= 70 && leagues.Count < 100, "league list filtered to the six supported shortcuts (" + leagues.Count + ")");
            Check(ScoreCenterData.LatestSeason(leagues, "bl1") == "2026", "latest bl1 season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "bl2") == "2026", "latest bl2 season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "bl3") == "2026", "latest bl3 season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "dfb") == "2026", "latest dfb season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "ucl") == "2026", "latest ucl season is 2026");
            Check(ScoreCenterData.LatestSeason(leagues, "uel2026") == "2026", "latest uel2026 season is 2026");
            Check(ScoreCenterData.HasTable("ucl") && ScoreCenterData.HasTable("uel2026"), "ucl and uel2026 have tables");
            Check(ScoreCenterData.SeasonLabel("2026") == "2026/2027", "season label 2026/2027");
            Check(ScoreCenterData.SeasonLabel("") == "", "empty season label");
            Check(ScoreCenterData.HasTable("bl1") && !ScoreCenterData.HasTable("dfb"), "bl1 has table, dfb has none");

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
