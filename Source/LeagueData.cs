using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ScoreCenter
{
    public sealed class LeagueEntry
    {
        public string Shortcut { get; set; }
        public string Season { get; set; }
        public string Name { get; set; }
        public int LeagueId { get; set; }
    }

    public sealed class TeamRow
    {
        public int Rank;
        public string TeamName = string.Empty;
        public string ShortName = string.Empty;
        public int Played;
        public int Won;
        public int Draw;
        public int Lost;
        public int Goals;
        public int OpponentGoals;
        public int GoalDiff;
        public int Points;
        public bool IsFavorite;
        public bool IsSelected;

        public string GoalsText()
        {
            return Goals.ToString(CultureInfo.InvariantCulture) + ":" + OpponentGoals.ToString(CultureInfo.InvariantCulture);
        }

        public string GoalDiffText()
        {
            if (GoalDiff > 0)
            {
                return "+" + GoalDiff.ToString(CultureInfo.InvariantCulture);
            }
            return GoalDiff.ToString(CultureInfo.InvariantCulture);
        }
    }

    public sealed class GoalRow
    {
        public int Minute;
        public string MinuteText = string.Empty;
        public string Scorer = string.Empty;
        public bool IsHomeTeam;
        public int HomeScore;
        public int AwayScore;
        public bool IsPenalty;
        public bool IsOwnGoal;
    }

    public sealed class MatchRow
    {
        public string Home = string.Empty;
        public string Away = string.Empty;
        public int HomeGoals;
        public int AwayGoals;
        public bool Finished;
        public bool HasResult;
        public DateTime Kickoff = DateTime.MinValue;
        public string Group = string.Empty;
        public int GroupOrder;
        public bool IsFavorite;
        public bool InProgress;
        public string LiveClock = string.Empty;
        public List<GoalRow> Goals = new List<GoalRow>();

        public string ScoreText()
        {
            if (!HasResult)
            {
                return "-:-";
            }
            return HomeGoals.ToString(CultureInfo.InvariantCulture) + ":" + AwayGoals.ToString(CultureInfo.InvariantCulture);
        }
    }

    /// <summary>
    /// Parsing and table logic for the OpenLigaDB JSON data. Kept free of MediaPortal
    /// references so it can be compiled and tested standalone.
    /// </summary>
    public static class ScoreCenterData
    {
        /// <summary>Number of matches in the given list that are running right now.</summary>
        public static int CountLive(IEnumerable<MatchRow> rows)
        {
            int count = 0;
            if (rows == null)
            {
                return 0;
            }
            foreach (MatchRow row in rows)
            {
                if (row != null && row.InProgress)
                {
                    count++;
                }
            }
            return count;
        }

        public const string ShortcutBundesliga = "bl1";
        public const string ShortcutBundesliga2 = "bl2";
        public const string ShortcutLiga3 = "bl3";
        public const string ShortcutDfbPokal = "dfb";
        public const string ShortcutChampionsLeague = "ucl";
        public const string ShortcutEuropaLeague = "uel2026";
        public const string ShortcutConferenceLeague = "uecl2026";
        public const string ShortcutEredivisie = "ere";
        public const string ShortcutPremierLeague = "pl";
        public const string ShortcutFrauenBundesliga = "ffb1";
        public const string ShortcutDfbPokalFrauen = "dfbf";
        public const string ShortcutWomenChampionsLeague = "wcl";
        public const string ShortcutDel = "del";
        public const string ShortcutDel2 = "del2";
        public const string ShortcutChampionsHockeyLeague = "chl";

        public static readonly string[] SupportedShortcuts =
        {
            "bl1", "bl2", "bl3", "dfb", "ucl", "uel2026", "uecl2026",
            "ere", "pl", "ffb1", "dfbf", "wcl",
            "del", "del2", "chl"
        };

        /// <summary>Cup competitions: the API returns a table, but it is not a league table.</summary>
        public static readonly string[] CupShortcuts = { "dfb", "dfbf" };

        public static bool IsSupported(string shortcut)
        {
            if (string.IsNullOrEmpty(shortcut))
            {
                return false;
            }
            foreach (string item in SupportedShortcuts)
            {
                if (string.Equals(item, shortcut, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Country or region of the OpenLigaDB competition (English name, localised in the window).</summary>
        public static string CountryFor(string shortcut)
        {
            switch (string.IsNullOrEmpty(shortcut) ? string.Empty : shortcut.ToLowerInvariant())
            {
                case ShortcutBundesliga:
                case ShortcutBundesliga2:
                case ShortcutLiga3:
                case ShortcutDfbPokal:
                case ShortcutFrauenBundesliga:
                case ShortcutDfbPokalFrauen:
                case ShortcutDel:
                case ShortcutDel2:
                    return "Germany";
                case ShortcutChampionsLeague:
                case ShortcutEuropaLeague:
                case ShortcutConferenceLeague:
                case ShortcutWomenChampionsLeague:
                case ShortcutChampionsHockeyLeague:
                    return "Europe";
                case ShortcutEredivisie:
                    return "Netherlands";
                case ShortcutPremierLeague:
                    return "England";
            }
            return string.Empty;
        }

        public static bool IsCup(string shortcut)
        {
            if (string.IsNullOrEmpty(shortcut))
            {
                return false;
            }
            foreach (string item in CupShortcuts)
            {
                if (string.Equals(item, shortcut, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool HasTable(string shortcut)
        {
            return !IsCup(shortcut);
        }

        /// <summary>
        /// Reads a JSON array without date conversion: the API sends local datetimes like
        /// "2026-12-18T20:30:00", and the default parser would turn them into culture
        /// formatted DateTime strings.
        /// </summary>
        private static JArray ParseArray(string json)
        {
            using (JsonTextReader reader = new JsonTextReader(new StringReader(json)))
            {
                reader.DateParseHandling = DateParseHandling.None;
                return JArray.Load(reader);
            }
        }

        public static List<LeagueEntry> ParseLeagues(string json)
        {
            List<LeagueEntry> entries = new List<LeagueEntry>();
            JArray array = ParseArray(json);
            foreach (JToken token in array)
            {
                string shortcut = ReadString(token, "leagueShortcut");
                if (!IsSupported(shortcut))
                {
                    continue;
                }

                LeagueEntry entry = new LeagueEntry();
                entry.Shortcut = shortcut;
                entry.Season = ReadString(token, "leagueSeason");
                entry.Name = ReadString(token, "leagueName");
                entry.LeagueId = ReadInt(token, "leagueId");
                entries.Add(entry);
            }
            return entries;
        }

        public static List<LeagueEntry> SeasonsFor(List<LeagueEntry> leagues, string shortcut)
        {
            List<LeagueEntry> result = new List<LeagueEntry>();
            if (leagues == null)
            {
                return result;
            }
            foreach (LeagueEntry entry in leagues)
            {
                if (string.Equals(entry.Shortcut, shortcut, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(entry);
                }
            }
            result.Sort(delegate(LeagueEntry a, LeagueEntry b)
            {
                int c = string.CompareOrdinal(b.Season, a.Season);
                if (c != 0)
                {
                    return c;
                }
                return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
            });
            return result;
        }

        public static string LatestSeason(List<LeagueEntry> leagues, string shortcut)
        {
            List<LeagueEntry> seasons = SeasonsFor(leagues, shortcut);
            if (seasons.Count == 0)
            {
                return string.Empty;
            }
            return seasons[0].Season;
        }

        public static string LeagueNameFor(List<LeagueEntry> leagues, string shortcut, string season)
        {
            if (leagues != null)
            {
                foreach (LeagueEntry entry in leagues)
                {
                    if (string.Equals(entry.Shortcut, shortcut, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(entry.Season, season, StringComparison.Ordinal))
                    {
                        return entry.Name;
                    }
                }
            }
            return string.Empty;
        }

        /// <summary>Formats an OpenLigaDB season value ("2026") as "2026/2027".</summary>
        public static string SeasonLabel(string season)
        {
            int year;
            if (string.IsNullOrEmpty(season) ||
                !int.TryParse(season, NumberStyles.Integer, CultureInfo.InvariantCulture, out year))
            {
                return season ?? string.Empty;
            }
            return year.ToString(CultureInfo.InvariantCulture) + "/" +
                   (year + 1).ToString("00", CultureInfo.InvariantCulture);
        }

        public static List<TeamRow> ParseTable(string json)
        {
            List<TeamRow> rows = new List<TeamRow>();
            if (string.IsNullOrEmpty(json))
            {
                return rows;
            }
            JArray array = ParseArray(json);
            foreach (JToken token in array)
            {
                TeamRow row = new TeamRow();
                row.TeamName = ReadString(token, "teamName");
                row.ShortName = ReadString(token, "shortName");
                row.Played = ReadInt(token, "matches");
                row.Won = ReadInt(token, "won");
                row.Draw = ReadInt(token, "draw");
                row.Lost = ReadInt(token, "lost");
                row.Goals = ReadInt(token, "goals");
                row.OpponentGoals = ReadInt(token, "opponentGoals");
                row.GoalDiff = ReadInt(token, "goalDiff");
                row.Points = ReadInt(token, "points");
                rows.Add(row);
            }

            rows.Sort(delegate(TeamRow a, TeamRow b)
            {
                int c = b.Points.CompareTo(a.Points);
                if (c != 0)
                {
                    return c;
                }
                c = b.GoalDiff.CompareTo(a.GoalDiff);
                if (c != 0)
                {
                    return c;
                }
                c = b.Goals.CompareTo(a.Goals);
                if (c != 0)
                {
                    return c;
                }
                return string.Compare(a.TeamName, b.TeamName, StringComparison.OrdinalIgnoreCase);
            });

            for (int index = 0; index < rows.Count; index++)
            {
                rows[index].Rank = index + 1;
            }
            return rows;
        }

        public static List<MatchRow> ParseMatches(string json)
        {
            List<MatchRow> rows = new List<MatchRow>();
            if (string.IsNullOrEmpty(json))
            {
                return rows;
            }
            JArray array = ParseArray(json);
            foreach (JToken token in array)
            {
                MatchRow row = new MatchRow();

                JToken team1 = token["team1"];
                JToken team2 = token["team2"];
                row.Home = team1 != null ? ReadString(team1, "teamName") : string.Empty;
                row.Away = team2 != null ? ReadString(team2, "teamName") : string.Empty;
                row.Finished = ReadBool(token, "matchIsFinished");
                int team1Id = team1 != null ? ReadInt(team1, "teamId") : 0;
                int team2Id = team2 != null ? ReadInt(team2, "teamId") : 0;

                DateTime kickoff;
                string rawDate = ReadString(token, "matchDateTime");
                if (DateTime.TryParse(rawDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out kickoff))
                {
                    row.Kickoff = kickoff;
                }
                if (!row.Finished && row.Kickoff != DateTime.MinValue)
                {
                    DateTime now = DateTime.Now;
                    row.InProgress = now >= row.Kickoff && now < row.Kickoff.AddHours(2.5);
                }

                JToken group = token["group"];
                if (group != null)
                {
                    row.Group = ReadString(group, "groupName");
                    row.GroupOrder = ReadInt(group, "groupOrderID");
                }

                JArray results = token["matchResults"] as JArray;
                if (results != null && results.Count > 0)
                {
                    JToken chosen = null;
                    foreach (JToken result in results)
                    {
                        if (ReadInt(result, "resultTypeID") == 2)
                        {
                            chosen = result;
                        }
                    }
                    if (chosen == null)
                    {
                        int bestOrder = -1;
                        foreach (JToken result in results)
                        {
                            int order = ReadInt(result, "resultOrderID");
                            if (order >= bestOrder)
                            {
                                bestOrder = order;
                                chosen = result;
                            }
                        }
                    }
                    if (chosen != null)
                    {
                        row.HomeGoals = ReadInt(chosen, "pointsTeam1");
                        row.AwayGoals = ReadInt(chosen, "pointsTeam2");
                        row.HasResult = true;
                    }
                }

                JArray goals = token["goals"] as JArray;
                if (goals != null)
                {
                    foreach (JToken goal in goals)
                    {
                        GoalRow goalRow = new GoalRow();
                        goalRow.Minute = ReadInt(goal, "matchMinute");
                        goalRow.MinuteText = goalRow.Minute > 0
                            ? goalRow.Minute.ToString(CultureInfo.InvariantCulture) + "."
                            : string.Empty;
                        goalRow.Scorer = ReadString(goal, "goalGetterName");
                        if (string.IsNullOrEmpty(goalRow.Scorer))
                        {
                            goalRow.Scorer = ReadString(goal, "name");
                        }
                        goalRow.IsHomeTeam = ReadInt(goal, "scoringTeamId") == team1Id;
                        goalRow.HomeScore = ReadInt(goal, "scoreTeam1");
                        goalRow.AwayScore = ReadInt(goal, "scoreTeam2");
                        goalRow.IsPenalty = ReadBool(goal, "isPenalty");
                        goalRow.IsOwnGoal = ReadBool(goal, "isOwnGoal");
                        row.Goals.Add(goalRow);
                    }
                }
                rows.Add(row);
            }
            return rows;
        }

        /// <summary>
        /// Picks the round to show: the lowest round that still has unfinished matches,
        /// otherwise the highest round present in the data.
        /// </summary>
        public static string CurrentGroup(List<MatchRow> matches)
        {
            int lowestOpen = int.MaxValue;
            string lowestOpenName = string.Empty;
            int highest = int.MinValue;
            string highestName = string.Empty;
            if (matches != null)
            {
                foreach (MatchRow match in matches)
                {
                    if (match.GroupOrder > highest)
                    {
                        highest = match.GroupOrder;
                        highestName = match.Group;
                    }
                    if (!match.Finished && match.GroupOrder < lowestOpen)
                    {
                        lowestOpen = match.GroupOrder;
                        lowestOpenName = match.Group;
                    }
                }
            }
            return !string.IsNullOrEmpty(lowestOpenName) ? lowestOpenName : highestName;
        }

        /// <summary>All round names of a season, ordered by the round number of the API.</summary>
        public static List<string> GroupNames(List<MatchRow> matches)
        {
            List<string> names = new List<string>();
            if (matches == null)
            {
                return names;
            }
            List<MatchRow> sorted = new List<MatchRow>(matches);
            sorted.Sort(delegate(MatchRow a, MatchRow b)
            {
                int c = a.GroupOrder.CompareTo(b.GroupOrder);
                if (c != 0)
                {
                    return c;
                }
                c = a.Kickoff.CompareTo(b.Kickoff);
                if (c != 0)
                {
                    return c;
                }
                return string.Compare(a.Group, b.Group, StringComparison.Ordinal);
            });
            foreach (MatchRow match in sorted)
            {
                if (!string.IsNullOrEmpty(match.Group) && !names.Contains(match.Group))
                {
                    names.Add(match.Group);
                }
            }
            return names;
        }

        public static List<MatchRow> GroupMatches(List<MatchRow> matches, string group)
        {
            List<MatchRow> result = new List<MatchRow>();
            if (matches == null)
            {
                return result;
            }
            foreach (MatchRow match in matches)
            {
                if (string.Equals(match.Group, group, StringComparison.Ordinal))
                {
                    result.Add(match);
                }
            }
            result.Sort(delegate(MatchRow a, MatchRow b)
            {
                int c = a.Kickoff.CompareTo(b.Kickoff);
                if (c != 0)
                {
                    return c;
                }
                c = string.Compare(a.Home, b.Home, StringComparison.OrdinalIgnoreCase);
                if (c != 0)
                {
                    return c;
                }
                return string.Compare(a.Away, b.Away, StringComparison.OrdinalIgnoreCase);
            });
            return result;
        }

        /// <summary>Favourite matching accepts a full club name or a part of it (e.g. "Bayern").</summary>
        public static bool MatchesFavorite(string teamName, string favorite)
        {
            if (string.IsNullOrEmpty(teamName) || string.IsNullOrEmpty(favorite))
            {
                return false;
            }
            string trimmed = favorite.Trim();
            if (trimmed.Length == 0)
            {
                return false;
            }
            if (teamName.IndexOf(trimmed, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
            return trimmed.IndexOf(teamName, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static string ReadString(JToken token, string name)
        {
            if (token == null)
            {
                return string.Empty;
            }
            JToken value = token[name];
            if (value == null || value.Type == JTokenType.Null)
            {
                return string.Empty;
            }
            return value.ToString();
        }

        public static int ReadInt(JToken token, string name)
        {
            if (token == null)
            {
                return 0;
            }
            JToken value = token[name];
            if (value == null || value.Type == JTokenType.Null)
            {
                return 0;
            }
            int parsed;
            if (int.TryParse(value.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed))
            {
                return parsed;
            }
            return 0;
        }

        public static bool ReadBool(JToken token, string name)
        {
            if (token == null)
            {
                return false;
            }
            JToken value = token[name];
            if (value == null || value.Type == JTokenType.Null)
            {
                return false;
            }
            bool parsed;
            return bool.TryParse(value.ToString(), out parsed) && parsed;
        }
    }
}
