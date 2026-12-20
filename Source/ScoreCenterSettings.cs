using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using MediaPortal.Profile;

namespace ScoreCenter
{
    public sealed class ScoreCenterSettings
    {
        public const string Section = "ScoreCenter";

        public string LeagueShortcut = ScoreCenterData.ShortcutBundesliga;
        public string Season = string.Empty;
        public string FavoriteTeam = string.Empty;
        public string View = "table";
        /// <summary>Comma separated shortcuts offered in the MENU list; empty means all competitions.</summary>
        public string EnabledLeagues = string.Empty;
        public string CachedLeagues = string.Empty;
        public string LeaguesUpdatedUtc = string.Empty;
        /// <summary>Reload matches and table while the window is open.</summary>
        public bool LiveRefresh = true;
        /// <summary>Seconds between two live refreshes.</summary>
        public int LiveSeconds = 60;
        /// <summary>Banner and status line when a goal is scored during a live refresh.</summary>
        public bool GoalAlert = true;
        public bool GoalSound = true;
        /// <summary>File name in the skin's sounds folder or MediaPortal\\Sounds, or a full path.</summary>
        public string GoalSoundFile = "goal.wav";

        /// <summary>MPSettings.GetValueAsBool accepts only "yes"; also honour true/1 from older builds and hand edits.</summary>
        private static bool ReadBool(Settings reader, string entry, bool defaultValue)
        {
            string value = reader.GetValueAsString(Section, entry, string.Empty);
            if (string.IsNullOrEmpty(value))
            {
                return defaultValue;
            }
            value = value.Trim();
            return value.Equals("yes", StringComparison.OrdinalIgnoreCase) ||
                   value.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                   value.Equals("1", StringComparison.OrdinalIgnoreCase) ||
                   value.Equals("on", StringComparison.OrdinalIgnoreCase);
        }

        public static ScoreCenterSettings Load()
        {
            ScoreCenterSettings settings = new ScoreCenterSettings();
            try
            {
                using (Settings reader = new MPSettings())
                {
                    settings.LeagueShortcut = reader.GetValueAsString(Section, "league", ScoreCenterData.ShortcutBundesliga);
                    settings.Season = reader.GetValueAsString(Section, "season", string.Empty);
                    settings.FavoriteTeam = reader.GetValueAsString(Section, "favoriteTeam", string.Empty);
                    settings.View = reader.GetValueAsString(Section, "view", "table");
                    settings.EnabledLeagues = reader.GetValueAsString(Section, "enabledLeagues", string.Empty);
                    settings.CachedLeagues = reader.GetValueAsString(Section, "leagues", string.Empty);
                    settings.LeaguesUpdatedUtc = reader.GetValueAsString(Section, "leaguesUpdatedUtc", string.Empty);
                    settings.LiveRefresh = ReadBool(reader, "liveRefresh", true);
                    settings.LiveSeconds = reader.GetValueAsInt(Section, "liveSeconds", 60);
                    settings.GoalAlert = ReadBool(reader, "goalAlert", true);
                    settings.GoalSound = ReadBool(reader, "goalSound", true);
                    settings.GoalSoundFile = reader.GetValueAsString(Section, "goalSoundFile", "goal.wav");
                }
            }
            catch
            {
            }
            settings.Normalize();
            return settings;
        }

        public void Save()
        {
            Normalize();
            try
            {
                using (Settings writer = new MPSettings())
                {
                    writer.SetValue(Section, "league", LeagueShortcut);
                    writer.SetValue(Section, "season", Season);
                    writer.SetValue(Section, "favoriteTeam", FavoriteTeam);
                    writer.SetValue(Section, "view", View);
                    writer.SetValue(Section, "enabledLeagues", EnabledLeagues);
                    writer.SetValue(Section, "leagues", CachedLeagues);
                    writer.SetValue(Section, "leaguesUpdatedUtc", LeaguesUpdatedUtc);
                    writer.SetValue(Section, "liveRefresh", LiveRefresh ? "yes" : "no");
                    writer.SetValue(Section, "liveSeconds", LiveSeconds);
                    writer.SetValue(Section, "goalAlert", GoalAlert ? "yes" : "no");
                    writer.SetValue(Section, "goalSound", GoalSound ? "yes" : "no");
                    writer.SetValue(Section, "goalSoundFile", GoalSoundFile);
                }
            }
            catch
            {
            }
        }

        public void Normalize()
        {
            if (!ScoreCenterData.IsSupported(LeagueShortcut) && !EspnData.IsEspn(LeagueShortcut))
            {
                LeagueShortcut = ScoreCenterData.ShortcutBundesliga;
            }
            LeagueShortcut = LeagueShortcut.ToLowerInvariant();
            if (!string.Equals(View, "matches", StringComparison.OrdinalIgnoreCase))
            {
                View = "table";
            }
            else
            {
                View = "matches";
            }
            if (Season == null)
            {
                Season = string.Empty;
            }
            Season = Season.Trim();
            foreach (char c in Season)
            {
                if (!char.IsDigit(c))
                {
                    Season = string.Empty;
                    break;
                }
            }
            FavoriteTeam = (FavoriteTeam ?? string.Empty).Trim();
            EnabledLeagues = FormatEnabledLeagues(ParseEnabledLeagues(EnabledLeagues));
            CachedLeagues = CachedLeagues ?? string.Empty;
            LeaguesUpdatedUtc = LeaguesUpdatedUtc ?? string.Empty;
            if (LiveSeconds < 30 || LiveSeconds > 600)
            {
                LiveSeconds = 60;
            }
            GoalSoundFile = (GoalSoundFile ?? string.Empty).Trim();
            if (GoalSoundFile.Length == 0)
            {
                GoalSoundFile = "goal.wav";
            }
        }

        /// <summary>All competitions in selection menu order: OpenLigaDB first, then ESPN.</summary>
        public static List<string> AllShortcuts()
        {
            List<string> all = new List<string>(ScoreCenterData.SupportedShortcuts);
            all.AddRange(EspnData.SupportedShortcuts());
            return all;
        }

        /// <summary>Configured competitions in canonical order; empty means every competition is offered.</summary>
        public List<string> GetEnabledLeagues()
        {
            List<string> wanted = ParseEnabledLeagues(EnabledLeagues);
            if (wanted.Count == 0)
            {
                return AllShortcuts();
            }
            return wanted;
        }

        /// <summary>Known shortcuts from the setting, duplicates and unknowns dropped, canonical order.</summary>
        private static List<string> ParseEnabledLeagues(string value)
        {
            List<string> all = AllShortcuts();
            List<string> wanted = new List<string>();
            if (string.IsNullOrEmpty(value))
            {
                return wanted;
            }
            foreach (string token in value.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string shortcut = token.Trim().ToLowerInvariant();
                if (all.Contains(shortcut) && !wanted.Contains(shortcut))
                {
                    wanted.Add(shortcut);
                }
            }
            List<string> ordered = new List<string>();
            foreach (string shortcut in all)
            {
                if (wanted.Contains(shortcut))
                {
                    ordered.Add(shortcut);
                }
            }
            return ordered;
        }

        public static string FormatEnabledLeagues(List<string> shortcuts)
        {
            if (shortcuts == null || shortcuts.Count == 0)
            {
                return string.Empty;
            }
            StringBuilder builder = new StringBuilder();
            foreach (string shortcut in shortcuts)
            {
                string token = (shortcut ?? string.Empty).Trim().ToLowerInvariant();
                if (token.Length == 0)
                {
                    continue;
                }
                if (builder.Length > 0)
                {
                    builder.Append(',');
                }
                builder.Append(token);
            }
            return builder.ToString();
        }

        public DateTime LeaguesUpdatedTimeUtc()
        {
            DateTime parsed;
            if (!string.IsNullOrEmpty(LeaguesUpdatedUtc) &&
                DateTime.TryParse(LeaguesUpdatedUtc, CultureInfo.InvariantCulture,
                    DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out parsed))
            {
                return parsed;
            }
            return DateTime.MinValue;
        }

        /// <summary>League list is stored as newline separated "shortcut|season|name|leagueId" lines.</summary>
        public List<LeagueEntry> GetCachedLeagues()
        {
            return ParseCachedLeagues(CachedLeagues);
        }

        public static List<LeagueEntry> ParseCachedLeagues(string cached)
        {
            List<LeagueEntry> entries = new List<LeagueEntry>();
            if (string.IsNullOrEmpty(cached))
            {
                return entries;
            }
            foreach (string line in cached.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string[] parts = line.Trim().Split(new[] { '|' }, 4);
                if (parts.Length < 3 || (!ScoreCenterData.IsSupported(parts[0]) && !EspnData.IsEspn(parts[0])))
                {
                    continue;
                }
                LeagueEntry entry = new LeagueEntry();
                entry.Shortcut = parts[0];
                entry.Season = parts[1];
                entry.Name = parts[2];
                int id;
                if (parts.Length >= 4 && int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out id))
                {
                    entry.LeagueId = id;
                }
                entries.Add(entry);
            }
            return entries;
        }

        public void SetCachedLeagues(List<LeagueEntry> leagues)
        {
            if (leagues == null)
            {
                return;
            }
            StringBuilder builder = new StringBuilder();
            foreach (LeagueEntry entry in leagues)
            {
                builder.Append(entry.Shortcut).Append('|')
                       .Append(entry.Season).Append('|')
                       .Append((entry.Name ?? string.Empty).Replace("|", "/").Replace("\r", " ").Replace("\n", " ")).Append('|')
                       .Append(entry.LeagueId.ToString(CultureInfo.InvariantCulture)).Append('\n');
            }
            CachedLeagues = builder.ToString();
            LeaguesUpdatedUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
        }
    }
}
