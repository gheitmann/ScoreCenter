using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json.Linq;

namespace ScoreCenter
{
    public sealed class EspnLeague
    {
        public readonly string Slug;
        public readonly string Name;
        public readonly string Country;

        public EspnLeague(string slug, string name, string country)
        {
            Slug = slug;
            Name = name;
            Country = country;
        }
    }

    /// <summary>
    /// Parsing and calendar helpers for the ESPN public site API (no API key required).
    /// Keeps the plugin's TeamRow/MatchRow model; free of MediaPortal references.
    /// </summary>
    public static class EspnData
    {
        /// <summary>Leagues OpenLigaDB no longer carries (current season). The shortcut is the ESPN slug.</summary>
        public static readonly EspnLeague[] Leagues =
        {
            new EspnLeague("esp.1", "LaLiga", "Spain"),
            new EspnLeague("ita.1", "Serie A", "Italy"),
            new EspnLeague("fra.1", "Ligue 1", "France"),
            new EspnLeague("por.1", "Primeira Liga", "Portugal"),
            new EspnLeague("tur.1", "S\u00fcper Lig", "Turkey"),
            new EspnLeague("bel.1", "Pro League", "Belgium"),
            new EspnLeague("sco.1", "Scottish Premiership", "Scotland"),
            new EspnLeague("gre.1", "Super League", "Greece"),
            new EspnLeague("den.1", "Superliga", "Denmark"),
            new EspnLeague("nor.1", "Eliteserien", "Norway"),
            new EspnLeague("swe.1", "Allsvenskan", "Sweden"),
            new EspnLeague("rus.1", "Premier Liga", "Russia"),
            new EspnLeague("aut.1", "Bundesliga \u00d6sterreich", "Austria"),
            new EspnLeague("eng.2", "Championship", "England"),
            new EspnLeague("esp.2", "LaLiga 2", "Spain"),
            new EspnLeague("ita.2", "Serie B", "Italy"),
            new EspnLeague("fra.2", "Ligue 2", "France"),
            new EspnLeague("ned.2", "Eerste Divisie", "Netherlands"),
            new EspnLeague("eng.w.1", "Women's Super League", "England"),
            new EspnLeague("esp.w.1", "Liga F", "Spain"),
            new EspnLeague("fra.w.1", "Premi\u00e8re Ligue", "France")
        };

        /// <summary>Country of the league (English name, localised in the window), empty when unknown.</summary>
        public static string CountryFor(string shortcut)
        {
            if (!string.IsNullOrEmpty(shortcut))
            {
                foreach (EspnLeague league in Leagues)
                {
                    if (string.Equals(league.Slug, shortcut, StringComparison.OrdinalIgnoreCase))
                    {
                        return league.Country;
                    }
                }
            }
            return string.Empty;
        }

        public static string[] SupportedShortcuts()
        {
            string[] slugs = new string[Leagues.Length];
            for (int index = 0; index < Leagues.Length; index++)
            {
                slugs[index] = Leagues[index].Slug;
            }
            return slugs;
        }

        public static bool IsEspn(string shortcut)
        {
            if (string.IsNullOrEmpty(shortcut))
            {
                return false;
            }
            foreach (EspnLeague league in Leagues)
            {
                if (string.Equals(league.Slug, shortcut, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        public static string TitleFor(string shortcut)
        {
            if (!string.IsNullOrEmpty(shortcut))
            {
                foreach (EspnLeague league in Leagues)
                {
                    if (string.Equals(league.Slug, shortcut, StringComparison.OrdinalIgnoreCase))
                    {
                        return league.Name;
                    }
                }
            }
            return shortcut ?? string.Empty;
        }

        /// <summary>Leagues whose ESPN season follows the calendar year (January to December).</summary>
        public static bool IsCalendarYearLeague(string shortcut)
        {
            return string.Equals(shortcut, "nor.1", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(shortcut, "swe.1", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(shortcut, "rus.1", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>ESPN labels European seasons by their July starting year, calendar-year leagues by the year itself.</summary>
        public static int CurrentSeasonYear()
        {
            return CurrentSeasonYear(null);
        }

        public static int CurrentSeasonYear(string shortcut)
        {
            DateTime now = DateTime.Now;
            if (IsCalendarYearLeague(shortcut))
            {
                return now.Year;
            }
            return now.Month >= 7 ? now.Year : now.Year - 1;
        }

        public static string[] SeasonYears(int count)
        {
            return SeasonYears(count, null);
        }

        public static string[] SeasonYears(int count, string shortcut)
        {
            int current = CurrentSeasonYear(shortcut);
            string[] years = new string[count];
            for (int index = 0; index < count; index++)
            {
                years[index] = (current - index).ToString(CultureInfo.InvariantCulture);
            }
            return years;
        }

        /// <summary>A football week runs Tuesday to Monday so a weekend round with a Monday night match stays together.</summary>
        public static DateTime WeekStart(DateTime date)
        {
            int diff = ((int)date.Date.DayOfWeek - (int)DayOfWeek.Tuesday + 7) % 7;
            return date.Date.AddDays(-diff);
        }

        public static string WeekLabel(DateTime start)
        {
            return start.ToString("dd.MM.", CultureInfo.InvariantCulture) + " - " +
                   start.AddDays(6).ToString("dd.MM.", CultureInfo.InvariantCulture);
        }

        public static List<DateTime> WeekStarts(int seasonYear, string shortcut = null)
        {
            List<DateTime> starts = new List<DateTime>();
            bool calendarYear = IsCalendarYearLeague(shortcut);
            DateTime end = calendarYear ? new DateTime(seasonYear, 12, 31) : new DateTime(seasonYear + 1, 6, 30);
            DateTime firstDay = calendarYear ? new DateTime(seasonYear, 1, 1) : new DateTime(seasonYear, 7, 1);
            for (DateTime start = WeekStart(firstDay); start <= end; start = start.AddDays(7))
            {
                starts.Add(start);
            }
            return starts;
        }

        public static List<string> WeekLabels(int seasonYear, string shortcut = null)
        {
            List<string> labels = new List<string>();
            foreach (DateTime start in WeekStarts(seasonYear, shortcut))
            {
                labels.Add(WeekLabel(start));
            }
            return labels;
        }

        private static void ParseStandingsGroup(JToken standings, List<TeamRow> rows)
        {
            JArray entries = Child(standings, "entries") as JArray;
            if (entries == null)
            {
                return;
            }
            foreach (JToken entry in entries)
            {
                JToken team = Child(entry, "team");
                if (team == null)
                {
                    continue;
                }
                TeamRow row = new TeamRow();
                row.TeamName = ChildText(team, "displayName");
                if (string.IsNullOrEmpty(row.TeamName))
                {
                    row.TeamName = ChildText(team, "name");
                }
                row.ShortName = ChildText(team, "abbreviation");
                if (string.IsNullOrEmpty(row.ShortName))
                {
                    row.ShortName = ChildText(team, "shortDisplayName");
                }
                row.Rank = rows.Count + 1;
                JArray stats = Child(entry, "stats") as JArray;
                if (stats != null)
                {
                    foreach (JToken stat in stats)
                    {
                        string name = ChildText(stat, "name");
                        double value;
                        if (!TryNumber(Child(stat, "value"), out value))
                        {
                            continue;
                        }
                        switch (name)
                        {
                            case "rank": row.Rank = (int)Math.Round(value); break;
                            case "gamesPlayed": row.Played = (int)Math.Round(value); break;
                            case "wins": row.Won = (int)Math.Round(value); break;
                            case "ties": row.Draw = (int)Math.Round(value); break;
                            case "losses": row.Lost = (int)Math.Round(value); break;
                            case "pointsFor": row.Goals = (int)Math.Round(value); break;
                            case "pointsAgainst": row.OpponentGoals = (int)Math.Round(value); break;
                            case "pointDifferential": row.GoalDiff = (int)Math.Round(value); break;
                            case "points": row.Points = (int)Math.Round(value); break;
                        }
                    }
                }
                row.GoalDiff = row.Goals - row.OpponentGoals;
                rows.Add(row);
            }
        }

        /// <summary>Parses the standings of one or more groups; keeps the official order and ranks.</summary>
        public static List<TeamRow> ParseStandings(string json)
        {
            List<TeamRow> rows = new List<TeamRow>();
            JToken root = JToken.Parse(json);
            JArray children = Child(root, "children") as JArray;
            if (children != null && children.Count > 0)
            {
                foreach (JToken child in children)
                {
                    ParseStandingsGroup(Child(child, "standings"), rows);
                }
            }
            else
            {
                ParseStandingsGroup(Child(root, "standings"), rows);
            }
            // Ranks restart per group; make them increasing across groups (split leagues).
            int previous = 0;
            foreach (TeamRow row in rows)
            {
                if (row.Rank <= previous)
                {
                    row.Rank = previous + 1;
                }
                previous = row.Rank;
            }
            return rows;
        }

        /// <summary>Parses the matches of one scoreboard month and keeps only those in the Tuesday-Monday week.</summary>
        public static List<MatchRow> ParseScoreboard(string json, DateTime weekStart, string groupLabel)
        {
            List<MatchRow> rows = new List<MatchRow>();
            DateTime first = weekStart.Date;
            DateTime last = first.AddDays(6);
            JArray events = Child(JToken.Parse(json), "events") as JArray;
            if (events == null)
            {
                return rows;
            }
            foreach (JToken ev in events)
            {
                DateTime kickoff;
                if (!TryUtc(ChildText(ev, "date"), out kickoff))
                {
                    continue;
                }
                DateTime local = kickoff.ToLocalTime();
                if (local.Date < first || local.Date > last)
                {
                    continue;
                }
                JArray competitions = Child(ev, "competitions") as JArray;
                if (competitions == null || competitions.Count == 0)
                {
                    continue;
                }
                JToken competition = competitions[0];
                JArray competitors = Child(competition, "competitors") as JArray;
                if (competitors == null)
                {
                    continue;
                }
                MatchRow row = new MatchRow();
                row.Group = groupLabel ?? string.Empty;
                row.Kickoff = local;
                string homeScore = string.Empty;
                string awayScore = string.Empty;
                string homeTeamId = string.Empty;
                string awayTeamId = string.Empty;
                foreach (JToken competitor in competitors)
                {
                    string homeAway = ChildText(competitor, "homeAway");
                    JToken team = Child(competitor, "team");
                    string name = ChildText(team, "displayName");
                    string score = ChildText(competitor, "score");
                    string teamId = ChildText(team, "id");
                    if (string.Equals(homeAway, "home", StringComparison.OrdinalIgnoreCase))
                    {
                        row.Home = name;
                        homeScore = score;
                        homeTeamId = teamId;
                    }
                    else if (string.Equals(homeAway, "away", StringComparison.OrdinalIgnoreCase))
                    {
                        row.Away = name;
                        awayScore = score;
                        awayTeamId = teamId;
                    }
                }
                JToken status = Child(competition, "status");
                JToken statusType = Child(status, "type");
                string state = ChildText(statusType, "state");
                bool completed;
                bool.TryParse(ChildText(statusType, "completed"), out completed);
                row.Finished = completed;
                int homeGoals = 0;
                int awayGoals = 0;
                bool hasHomeScore = int.TryParse(homeScore, NumberStyles.Integer, CultureInfo.InvariantCulture, out homeGoals);
                bool hasAwayScore = int.TryParse(awayScore, NumberStyles.Integer, CultureInfo.InvariantCulture, out awayGoals);
                if (hasHomeScore && hasAwayScore && (completed || string.Equals(state, "in", StringComparison.OrdinalIgnoreCase)))
                {
                    row.HomeGoals = homeGoals;
                    row.AwayGoals = awayGoals;
                    row.HasResult = true;
                }
                row.InProgress = string.Equals(state, "in", StringComparison.OrdinalIgnoreCase);
                row.LiveClock = ChildText(status, "displayClock");
                ParseScoringPlays(Child(competition, "details") as JArray, row, homeTeamId, awayTeamId);
                rows.Add(row);
            }
            rows.Sort(delegate(MatchRow a, MatchRow b)
            {
                int compare = a.Kickoff.CompareTo(b.Kickoff);
                if (compare != 0)
                {
                    return compare;
                }
                return string.CompareOrdinal(a.Home, b.Home);
            });
            return rows;
        }

        private sealed class ScoringEntry
        {
            public GoalRow Goal;
            public double Seconds;
            public int Points;
        }

        private static void ParseScoringPlays(JArray details, MatchRow row, string homeTeamId, string awayTeamId)
        {
            if (details == null)
            {
                return;
            }
            List<ScoringEntry> entries = new List<ScoringEntry>();
            foreach (JToken detail in details)
            {
                bool scoring;
                bool.TryParse(ChildText(detail, "scoringPlay"), out scoring);
                bool shootout;
                bool.TryParse(ChildText(detail, "shootout"), out shootout);
                if (!scoring || shootout)
                {
                    continue;
                }
                ScoringEntry entry = new ScoringEntry();
                GoalRow goal = new GoalRow();
                entry.Goal = goal;
                JToken clock = Child(detail, "clock");
                goal.MinuteText = ChildText(clock, "displayValue");
                double seconds;
                if (clock != null && TryNumber(Child(clock, "value"), out seconds) && seconds > 0)
                {
                    goal.Minute = (int)Math.Round(seconds / 60.0);
                    entry.Seconds = seconds;
                }
                string teamId = ChildText(Child(detail, "team"), "id");
                goal.IsHomeTeam = !string.IsNullOrEmpty(homeTeamId) &&
                                  string.Equals(teamId, homeTeamId, StringComparison.Ordinal);
                bool penalty;
                bool.TryParse(ChildText(detail, "penaltyKick"), out penalty);
                bool ownGoal;
                bool.TryParse(ChildText(detail, "ownGoal"), out ownGoal);
                goal.IsPenalty = penalty;
                goal.IsOwnGoal = ownGoal;
                JArray athletes = Child(detail, "athletesInvolved") as JArray;
                if (athletes != null && athletes.Count > 0)
                {
                    goal.Scorer = ChildText(athletes[0], "displayName");
                    if (string.IsNullOrEmpty(goal.Scorer))
                    {
                        goal.Scorer = ChildText(athletes[0], "shortName");
                    }
                }
                double scoreValue = 1;
                TryNumber(Child(detail, "scoreValue"), out scoreValue);
                entry.Points = scoreValue > 0 ? (int)Math.Round(scoreValue) : 1;
                entries.Add(entry);
            }
            // The detail list is in event order, not always in clock order; accumulate the score by time.
            entries.Sort(delegate(ScoringEntry a, ScoringEntry b) { return a.Seconds.CompareTo(b.Seconds); });
            int homeGoals = 0;
            int awayGoals = 0;
            foreach (ScoringEntry entry in entries)
            {
                if (entry.Goal.IsHomeTeam)
                {
                    homeGoals += entry.Points;
                }
                else
                {
                    awayGoals += entry.Points;
                }
                entry.Goal.HomeScore = homeGoals;
                entry.Goal.AwayScore = awayGoals;
                row.Goals.Add(entry.Goal);
            }
        }

        private static JToken Child(JToken token, string property)
        {
            if (token == null || token.Type != JTokenType.Object)
            {
                return null;
            }
            return token[property];
        }

        private static string ChildText(JToken token, string property)
        {
            return TextOf(Child(token, property));
        }

        private static string TextOf(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null || token.Type == JTokenType.Undefined)
            {
                return string.Empty;
            }
            if (token.Type == JTokenType.Date)
            {
                return Convert.ToDateTime(((JValue)token).Value, CultureInfo.InvariantCulture)
                    .ToString("o", CultureInfo.InvariantCulture);
            }
            if (token.Type == JTokenType.String)
            {
                return (string)token;
            }
            return token.ToString();
        }

        private static bool TryNumber(JToken token, out double value)
        {
            value = 0;
            if (token == null || token.Type == JTokenType.Null)
            {
                return false;
            }
            if (token.Type == JTokenType.Float || token.Type == JTokenType.Integer)
            {
                value = (double)token;
                return true;
            }
            return double.TryParse(token.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private static bool TryUtc(string raw, out DateTime utc)
        {
            utc = DateTime.MinValue;
            if (string.IsNullOrEmpty(raw))
            {
                return false;
            }
            return DateTime.TryParse(raw, CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out utc);
        }
    }
}
