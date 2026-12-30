using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Text;
using System.Threading;
using MediaPortal.Configuration;
using MediaPortal.Dialogs;
using MediaPortal.GUI.Library;
using MediaPortal.Profile;
using MediaPortal.Util;

namespace ScoreCenter
{
    [PluginIcons("ScoreCenter.PluginIcon.png", "ScoreCenter.PluginIconDisabled.png")]
    public class ScoreCenterWindow : GUIWindow, ISetupForm
    {
        // Original MyScoreCenter window id, so existing MyScoreCenter skins and
        // layouts keep working. 7979 belongs to WorldNews.
        private const int WindowId = 42000;
        private const int MaxTableRows = 36;
        private const int TablePageSize = 18;
        private const int MaxMatchRows = 32;

        [SkinControl(4)] protected GUILabelControl headerLabel = null;
        [SkinControl(5)] protected GUILabelControl footerLabel = null;
        [SkinControl(6)] protected GUILabelControl statusLabel = null;

        private sealed class LoadResult
        {
            public List<LeagueEntry> Leagues;
            public bool LeaguesRefreshed;
            public List<TeamRow> Table = new List<TeamRow>();
            public List<MatchRow> Matches = new List<MatchRow>();
            public List<MatchRow> AllMatches = new List<MatchRow>();
            public List<string> Groups = new List<string>();
            public string MatchDay = string.Empty;
            public string LeagueName = string.Empty;
            public string Season = string.Empty;
            public bool HasTable;
            public DateTime Anchor = DateTime.MinValue;
        }

        private sealed class GoalAlertStamp
        {
            public DateTime AlertUtc;
            public int HomeGoals;
            public int AwayGoals;
        }

        private ScoreCenterSettings settings;
        private bool german;
        private string view = "table";
        private int selectedRow;
        private List<TeamRow> table = new List<TeamRow>();
        private List<MatchRow> matches = new List<MatchRow>();
        private List<MatchRow> allMatches = new List<MatchRow>();
        private List<string> groups = new List<string>();
        private int groupIndex;
        private string matchDay = string.Empty;
        private string leagueName = string.Empty;
        private string season = string.Empty;
        private DateTime windowAnchor = DateTime.MinValue;
        private bool hasTable;
        private string statusText = string.Empty;
        private bool statusIsError;
        private string lastUpdate = string.Empty;
        private DateTime lastLoadUtc = DateTime.MinValue;
        private DateTime currentWeekStart = DateTime.MinValue;
        private bool liveLoad;
        private bool goalActive;
        private string goalText = string.Empty;
        private DateTime goalUntilUtc = DateTime.MinValue;
        private readonly Dictionary<string, GoalAlertStamp> lastGoalAlerts =
            new Dictionary<string, GoalAlertStamp>(StringComparer.Ordinal);

        private System.Windows.Forms.Timer timer;
        private int generation;
        private bool loading;
        private CancellationTokenSource loadCts;
        private readonly object sync = new object();
        private LoadResult pending;
        private string pendingError = string.Empty;
        private bool dataReady;
        private bool errorReady;

        public ScoreCenterWindow()
        {
            GetID = WindowId;
        }

        public override int GetID
        {
            get { return WindowId; }
            set { }
        }

        public override bool Init()
        {
            return Load(GUIGraphicsContext.Skin + @"\ScoreCenter.xml");
        }

        protected override void OnPageLoad()
        {
            base.OnPageLoad();
            settings = ScoreCenterSettings.Load();
            view = settings.View;
            german = DetectGerman();
            Log.Info("ScoreCenter: settings league=" + settings.LeagueShortcut + ", view=" + view +
                     ", liveRefresh=" + settings.LiveRefresh + ", liveSeconds=" + settings.LiveSeconds +
                     ", goalAlert=" + settings.GoalAlert + ", goalSound=" + settings.GoalSound +
                     ", goalSoundFile=" + settings.GoalSoundFile);
            selectedRow = 0;
            currentWeekStart = DateTime.MinValue;
            goalActive = false;
            goalText = string.Empty;
            goalUntilUtc = DateTime.MinValue;
            statusIsError = false;
            lastGoalAlerts.Clear();
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 500;
            timer.Tick += OnTimerTick;
            timer.Start();
            StartLoad();
            PushProperties();
        }

        protected override void OnPageDestroy(int newWindowId)
        {
            if (timer != null)
            {
                timer.Stop();
                timer.Dispose();
                timer = null;
            }
            lock (sync)
            {
                CancelCurrentLoad();
                generation++;
            }
            base.OnPageDestroy(newWindowId);
        }

        /// <summary>Cancels the in-flight load worker so requests cannot outlive the page or a refresh.</summary>
        private void CancelCurrentLoad()
        {
            CancellationTokenSource previous = loadCts;
            loadCts = null;
            if (previous != null)
            {
                previous.Cancel();
            }
        }

        private static bool DetectGerman()
        {
            try
            {
                using (Settings reader = new MPSettings())
                {
                    string language = reader.GetValueAsString("gui", "language", string.Empty);
                    if (!string.IsNullOrEmpty(language))
                    {
                        return language.StartsWith("German", StringComparison.OrdinalIgnoreCase) ||
                               language.StartsWith("Deutsch", StringComparison.OrdinalIgnoreCase);
                    }
                }
            }
            catch
            {
            }
            return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("de", StringComparison.OrdinalIgnoreCase);
        }

        private string T(string key)
        {
            switch (key)
            {
                case "Table": return german ? "Tabelle" : "Table";
                case "Page": return german ? "Seite" : "Page";
                case "Matches": return german ? "Spieltag" : "Matchday";
                case "Played": return german ? "Sp." : "P";
                case "Won": return german ? "S" : "W";
                case "Draw": return german ? "U" : "D";
                case "Lost": return german ? "N" : "L";
                case "Goals": return german ? "Tore" : "Goals";
                case "Diff": return german ? "Diff." : "Diff";
                case "Points": return german ? "Pkt." : "Pts";
                case "Loading": return german ? "Lade Daten ..." : "Loading data ...";
                case "NoData": return german ? "Keine Daten" : "No data";
                case "Error": return german ? "Fehler" : "Error";
                case "NoTable": return german ? "Keine Tabelle f\u00fcr diesen Wettbewerb" : "No table for this competition";
                case "Favorite": return german ? "Favorit" : "Favorite";
                case "Goal": return german ? "Tor!" : "Goal!";
                case "NoFavorite": return german ? "-" : "-";
                case "ChooseLeague": return german ? "Wettbewerb w\u00e4hlen" : "Choose competition";
                case "Footer":
                    if (string.Equals(view, "matches", StringComparison.Ordinal))
                    {
                        return german
                            ? "OK: Tabelle   MENU: Ligaauswahl   INFO: Einstellungen   \u2190/\u2192: Spieltag   BACK: zur\u00fcck"
                            : "OK: table   MENU: league list   INFO: settings   \u2190/\u2192: matchday   BACK: back";
                    }
                    return german
                        ? "OK: Favorit   MENU: Ligaauswahl   INFO: Einstellungen   \u2190/\u2192: Spieltag   BACK: zur\u00fcck"
                        : "OK: favorite   MENU: league list   INFO: settings   \u2190/\u2192: matchday   BACK: back";
            }
            return key;
        }

        private string LeagueTitle(string shortcut)
        {
            string title = LeagueNameOf(shortcut);
            string country = CountryName(shortcut);
            return string.IsNullOrEmpty(country) ? title : title + " (" + country + ")";
        }

        private string LeagueNameOf(string shortcut)
        {
            switch (shortcut)
            {
                case "bl1": return german ? "Bundesliga" : "Bundesliga";
                case "bl2": return german ? "2. Bundesliga" : "2. Bundesliga";
                case "bl3": return german ? "3. Liga" : "3. Liga";
                case "dfb": return "DFB-Pokal";
                case "ucl": return "Champions League";
                case "uel2026": return "Europa League";
                case "uecl2026": return "Conference League";
                case "ere": return "Eredivisie";
                case "pl": return "Premier League";
                case "ffb1": return german ? "Frauen-Bundesliga" : "Women's Bundesliga";
                case "dfbf": return "DFB-Pokal Frauen";
                case "wcl": return german ? "Champions League Frauen" : "Women's Champions League";
                case "del": return "DEL";
                case "del2": return "DEL2";
                case "chl": return "Champions Hockey League";
            }
            if (EspnData.IsEspn(shortcut))
            {
                return EspnData.TitleFor(shortcut);
            }
            return shortcut;
        }

        /// <summary>Country or region of the competition, following the MediaPortal GUI language.</summary>
        private string CountryName(string shortcut)
        {
            string name = EspnData.IsEspn(shortcut) ? EspnData.CountryFor(shortcut) : ScoreCenterData.CountryFor(shortcut);
            switch (name)
            {
                case "Germany": return german ? "Deutschland" : "Germany";
                case "Europe": return german ? "Europa" : "Europe";
                case "Netherlands": return german ? "Niederlande" : "Netherlands";
                case "England": return german ? "England" : "England";
                case "Spain": return german ? "Spanien" : "Spain";
                case "Italy": return german ? "Italien" : "Italy";
                case "France": return german ? "Frankreich" : "France";
                case "Portugal": return german ? "Portugal" : "Portugal";
                case "Turkey": return german ? "T\u00fcrkei" : "Turkey";
                case "Belgium": return german ? "Belgien" : "Belgium";
                case "Scotland": return german ? "Schottland" : "Scotland";
                case "Greece": return german ? "Griechenland" : "Greece";
                case "Denmark": return german ? "D\u00e4nemark" : "Denmark";
                case "Norway": return german ? "Norwegen" : "Norway";
                case "Sweden": return german ? "Schweden" : "Sweden";
                case "Russia": return german ? "Russland" : "Russia";
                case "Austria": return german ? "\u00d6sterreich" : "Austria";
            }
            return name;
        }

        private void StartLoad()
        {
            StartLoad(false);
        }

        private void StartLoad(bool live)
        {
            // A new request cancels and supersedes any worker that is still running.
            CancelCurrentLoad();
            liveLoad = live;
            lastLoadUtc = DateTime.UtcNow;
            loading = true;
            if (!live)
            {
                statusText = T("Loading");
                statusIsError = false;
                PushHeaderProperties();
            }

            int currentGeneration = ++generation;
            loadCts = new CancellationTokenSource();
            CancellationToken cancel = loadCts.Token;
            string shortcut = settings.LeagueShortcut;
            string wantedSeason = settings.Season;
            string cachedLeagues = settings.CachedLeagues;
            DateTime leaguesUtc = settings.LeaguesUpdatedTimeUtc();
            DateTime anchor = windowAnchor;
            windowAnchor = DateTime.MinValue;
            if (anchor == DateTime.MinValue && EspnData.IsEspn(shortcut))
            {
                anchor = currentWeekStart;
            }
            Thread worker = new Thread(delegate()
            {
                LoadWorker(currentGeneration, live, shortcut, wantedSeason, cachedLeagues, leaguesUtc, anchor, cancel);
            });
            worker.IsBackground = true;
            worker.Start();
        }

        private void LoadWorker(int workerGeneration, bool live, string shortcut, string wantedSeason,
            string cachedLeagues, DateTime leaguesUtc, DateTime anchor, CancellationToken cancel)
        {
            if (EspnData.IsEspn(shortcut))
            {
                LoadEspn(workerGeneration, live, shortcut, wantedSeason, anchor, cancel);
                return;
            }
            try
            {
                cancel.ThrowIfCancellationRequested();
                List<LeagueEntry> leagues = ScoreCenterSettings.ParseCachedLeagues(cachedLeagues);
                bool refreshLeagues = leagues.Count == 0 || (DateTime.UtcNow - leaguesUtc).TotalHours > 12.0;
                if (refreshLeagues)
                {
                    string leaguesJson = OpenLigaDbClient.Get("getavailableleagues", cancel);
                    leagues = ScoreCenterData.ParseLeagues(leaguesJson);
                }

                string seasonValue = wantedSeason;
                if (string.IsNullOrEmpty(seasonValue))
                {
                    seasonValue = ScoreCenterData.LatestSeason(leagues, shortcut);
                }
                if (string.IsNullOrEmpty(seasonValue))
                {
                    throw new InvalidOperationException("No season available for " + shortcut);
                }

                string matchesJson = OpenLigaDbClient.Get("getmatchdata/" + shortcut + "/" + seasonValue, cancel);
                List<MatchRow> seasonMatches = ScoreCenterData.ParseMatches(matchesJson);
                string group = ScoreCenterData.CurrentGroup(seasonMatches);

                LoadResult result = new LoadResult();
                result.Leagues = leagues;
                result.LeaguesRefreshed = refreshLeagues;
                result.Season = seasonValue;
                result.MatchDay = group;
                result.AllMatches = seasonMatches;
                result.Groups = ScoreCenterData.GroupNames(seasonMatches);
                result.Matches = ScoreCenterData.GroupMatches(seasonMatches, group);
                result.LeagueName = ScoreCenterData.LeagueNameFor(leagues, shortcut, seasonValue);
                if (ScoreCenterData.HasTable(shortcut))
                {
                    string tableJson = OpenLigaDbClient.Get("getbltable/" + shortcut + "/" + seasonValue, cancel);
                    result.Table = ScoreCenterData.ParseTable(tableJson);
                    result.HasTable = result.Table.Count > 0;
                }

                cancel.ThrowIfCancellationRequested();
                lock (sync)
                {
                    if (workerGeneration == generation)
                    {
                        pending = result;
                        dataReady = true;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Superseded by a newer load or by OnPageDestroy.
            }
            catch (Exception ex)
            {
                if (cancel.IsCancellationRequested)
                {
                    return;
                }
                Log.Error("ScoreCenter: loading failed: " + ex.Message);
                string errorText = FriendlyError("OpenLigaDB", ex);
                lock (sync)
                {
                    if (workerGeneration == generation)
                    {
                        pendingError = errorText;
                        errorReady = true;
                    }
                }
            }
        }

        /// <summary>
        /// ESPN (site API) path: one request gives the month's fixtures and the standings;
        /// round numbers are not in the data, so the matchday view is a Tuesday to Monday
        /// week and LEFT/RIGHT moves the week.
        /// </summary>
        private void LoadEspn(int workerGeneration, bool live, string shortcut, string wantedSeason,
            DateTime anchor, CancellationToken cancel)
        {
            try
            {
                cancel.ThrowIfCancellationRequested();
                int currentSeason = EspnData.CurrentSeasonYear(shortcut);
                int seasonYear = currentSeason;
                int parsedYear;
                if (!string.IsNullOrEmpty(wantedSeason) &&
                    int.TryParse(wantedSeason, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedYear) &&
                    parsedYear >= 2000 && parsedYear <= 2100)
                {
                    seasonYear = parsedYear;
                }
                string seasonValue = seasonYear.ToString(CultureInfo.InvariantCulture);

                DateTime day = anchor != DateTime.MinValue ? anchor.Date : DateTime.Today;
                if (seasonYear != currentSeason)
                {
                    // Same week one or more years back for past or future seasons.
                    day = day.AddYears(currentSeason - seasonYear);
                }
                bool calendarYear = EspnData.IsCalendarYearLeague(shortcut);
                DateTime seasonStart = calendarYear ? new DateTime(seasonYear, 1, 1) : new DateTime(seasonYear, 7, 1);
                DateTime seasonEnd = calendarYear ? new DateTime(seasonYear, 12, 31) : new DateTime(seasonYear + 1, 6, 30);
                if (day < seasonStart)
                {
                    day = seasonStart;
                }
                if (day > seasonEnd)
                {
                    day = seasonEnd;
                }

                List<DateTime> starts = EspnData.WeekStarts(seasonYear, shortcut);
                DateTime weekStart = EspnData.WeekStart(day);
                if (anchor == DateTime.MinValue)
                {
                    // Break weeks (winter, summer, end of a calendar-year season): show the latest week with matches.
                    weekStart = LatestWeekWithMatches(shortcut, weekStart, cancel);
                }
                string groupName = EspnData.WeekLabel(weekStart);
                List<string> groups = new List<string>();
                foreach (DateTime start in starts)
                {
                    groups.Add(EspnData.WeekLabel(start));
                }

                List<MatchRow> weekMatches = LoadEspnWeek(shortcut, weekStart, groupName, live, cancel);
                List<TeamRow> table = EspnData.ParseStandings(live
                    ? EspnClient.GetStandingsLive(shortcut, seasonValue, cancel)
                    : EspnClient.GetStandings(shortcut, seasonValue, cancel));

                LoadResult result = new LoadResult();
                result.Anchor = weekStart;
                result.LeagueName = EspnData.TitleFor(shortcut);
                result.Season = seasonValue;
                result.MatchDay = groupName;
                result.Groups = groups;
                result.AllMatches = weekMatches;
                result.Matches = weekMatches;
                result.Table = table;
                result.HasTable = table.Count > 0;

                cancel.ThrowIfCancellationRequested();
                lock (sync)
                {
                    if (workerGeneration == generation)
                    {
                        pending = result;
                        dataReady = true;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Superseded by a newer load or by OnPageDestroy.
            }
            catch (Exception ex)
            {
                if (cancel.IsCancellationRequested)
                {
                    return;
                }
                Log.Error("ScoreCenter: loading failed: " + ex.Message);
                string errorText = FriendlyError("ESPN", ex);
                lock (sync)
                {
                    if (workerGeneration == generation)
                    {
                        pendingError = errorText;
                        errorReady = true;
                    }
                }
            }
        }

        /// <summary>Readable status line instead of the raw .NET WebException text.</summary>
        private string FriendlyError(string source, Exception ex)
        {
            int status = HttpStatusOf(ex);
            if (status != 0)
            {
                return source + (german ? " nicht erreichbar (HTTP " : " not reachable (HTTP ") +
                       status.ToString(CultureInfo.InvariantCulture) + ")";
            }
            if (IsTimeout(ex))
            {
                return source + (german ? ": Zeit\u00fcberschreitung" : ": timeout");
            }
            return ex.Message;
        }

        private static int HttpStatusOf(Exception ex)
        {
            Exception current = ex;
            while (current != null)
            {
                WebException web = current as WebException;
                if (web != null)
                {
                    HttpWebResponse response = web.Response as HttpWebResponse;
                    if (response != null)
                    {
                        return (int)response.StatusCode;
                    }
                }
                current = current.InnerException;
            }
            return 0;
        }

        private static bool IsTimeout(Exception ex)
        {
            Exception current = ex;
            while (current != null)
            {
                WebException web = current as WebException;
                if (web != null && web.Status == WebExceptionStatus.Timeout)
                {
                    return true;
                }
                current = current.InnerException;
            }
            return false;
        }

        private static DateTime LatestWeekWithMatches(string shortcut, DateTime weekStart, CancellationToken cancel)
        {
            DateTime candidate = weekStart;
            for (int back = 0; back < 4; back++)
            {
                cancel.ThrowIfCancellationRequested();
                if (LoadEspnWeek(shortcut, candidate, string.Empty, false, cancel).Count > 0)
                {
                    return candidate;
                }
                candidate = candidate.AddDays(-7);
            }
            return weekStart;
        }

        private static List<MatchRow> LoadEspnWeek(string shortcut, DateTime weekStart, string groupLabel,
            bool live = false, CancellationToken cancel = default(CancellationToken))
        {
            List<MatchRow> rows = new List<MatchRow>();
            DateTime last = weekStart.AddDays(6);
            DateTime month = new DateTime(weekStart.Year, weekStart.Month, 1);
            DateTime lastMonth = new DateTime(last.Year, last.Month, 1);
            while (month <= lastMonth)
            {
                cancel.ThrowIfCancellationRequested();
                string yearMonth = month.ToString("yyyyMM", CultureInfo.InvariantCulture);
                string payload = live
                    ? EspnClient.GetMonthScoreboardLive(shortcut, yearMonth, cancel)
                    : EspnClient.GetMonthScoreboard(shortcut, yearMonth, cancel);
                rows.AddRange(EspnData.ParseScoreboard(payload, weekStart, groupLabel));
                month = month.AddMonths(1);
            }
            return rows;
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            LoadResult result = null;
            string error = null;
            bool haveResult = false;
            bool haveError = false;
            lock (sync)
            {
                if (dataReady)
                {
                    result = pending;
                    pending = null;
                    dataReady = false;
                    haveResult = true;
                    loading = false;
                }
                if (errorReady)
                {
                    error = pendingError;
                    pendingError = string.Empty;
                    errorReady = false;
                    haveError = true;
                    loading = false;
                }
            }

            if (haveError)
            {
                statusText = T("Error") + ": " + error;
                statusIsError = true;
                PushHeaderProperties();
            }
            if (haveResult)
            {
                ApplyResult(result);
            }

            DateTime tickUtc = DateTime.UtcNow;
            if (goalActive && tickUtc >= goalUntilUtc)
            {
                goalActive = false;
                goalText = string.Empty;
                if (!loading && !statusIsError)
                {
                    statusText = string.Empty;
                }
                PushHeaderProperties();
            }
            if (settings != null && settings.LiveRefresh && loading &&
                (tickUtc - lastLoadUtc).TotalSeconds >= settings.LiveSeconds + 30)
            {
                // Cancel the stalled worker before starting a new one so requests do not overlap.
                Log.Info("ScoreCenter: live refresh timed out, starting a new request");
                CancelCurrentLoad();
                loading = false;
            }
            if (settings != null && settings.LiveRefresh && !loading &&
                (tickUtc - lastLoadUtc).TotalSeconds >= settings.LiveSeconds)
            {
                StartLoad(true);
            }
        }

        private void ApplyResult(LoadResult result)
        {
            List<MatchRow> previousMatches = matches;
            if (result.LeaguesRefreshed && result.Leagues != null)
            {
                settings.SetCachedLeagues(result.Leagues);
                settings.Save();
            }
            table = result.Table ?? new List<TeamRow>();
            if (liveLoad && !EspnData.IsEspn(settings.LeagueShortcut) &&
                !string.IsNullOrEmpty(matchDay) && result.Groups != null &&
                result.Groups.IndexOf(matchDay) >= 0 && result.AllMatches != null)
            {
                // Keep the round shown in the window; CurrentGroup would jump once its last match ends.
                result.MatchDay = matchDay;
                result.Matches = ScoreCenterData.GroupMatches(result.AllMatches, matchDay);
            }
            matches = result.Matches ?? new List<MatchRow>();
            allMatches = result.AllMatches ?? new List<MatchRow>();
            groups = result.Groups ?? new List<string>();
            groupIndex = groups.IndexOf(result.MatchDay ?? string.Empty);
            if (groupIndex < 0)
            {
                groupIndex = 0;
            }
            matchDay = result.MatchDay ?? string.Empty;
            leagueName = result.LeagueName ?? string.Empty;
            season = result.Season ?? string.Empty;
            hasTable = result.HasTable;
            if (result.Anchor != DateTime.MinValue)
            {
                currentWeekStart = result.Anchor;
            }
            lastUpdate = DateTime.Now.ToString("dd.MM.yyyy HH:mm", CultureInfo.CurrentCulture);
            if (liveLoad && settings.GoalAlert)
            {
                DetectGoals(previousMatches);
            }
            statusText = string.Empty;
            statusIsError = false;
            if (selectedRow >= table.Count)
            {
                selectedRow = Math.Max(0, table.Count - 1);
            }
            Log.Info("ScoreCenter: loaded " + (settings != null ? settings.LeagueShortcut : "?") + " " + season +
                     " (" + matchDay + "): " + table.Count + " table rows, " + matches.Count + " matches");
            RefreshView();
        }

        private static string MatchKey(MatchRow match)
        {
            return match.Home + "|" + match.Away + "|" + match.Kickoff.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture);
        }

        /// <summary>Compares the new match list with the previous one and raises the alert for new goals.</summary>
        private void DetectGoals(List<MatchRow> previous)
        {
            if (previous == null || previous.Count == 0 || matches == null || matches.Count == 0)
            {
                return;
            }
            Dictionary<string, MatchRow> before = new Dictionary<string, MatchRow>(StringComparer.Ordinal);
            foreach (MatchRow row in previous)
            {
                before[MatchKey(row)] = row;
            }
            DateTime nowUtc = DateTime.UtcNow;
            foreach (string key in new List<string>(lastGoalAlerts.Keys))
            {
                if ((nowUtc - lastGoalAlerts[key].AlertUtc).TotalSeconds >= 30)
                {
                    lastGoalAlerts.Remove(key);
                }
            }
            MatchRow goalMatch = null;
            GoalRow newest = null;
            int newGoals = 0;
            foreach (MatchRow row in matches)
            {
                MatchRow old;
                string key = MatchKey(row);
                if (!before.TryGetValue(key, out old))
                {
                    continue;
                }
                int oldGoalCount = old.Goals != null ? old.Goals.Count : 0;
                int newGoalCount = row.Goals != null ? row.Goals.Count : 0;
                int oldHome = old.HasResult ? old.HomeGoals : 0;
                int oldAway = old.HasResult ? old.AwayGoals : 0;
                int newHome = row.HasResult ? row.HomeGoals : 0;
                int newAway = row.HasResult ? row.AwayGoals : 0;
                bool fromDetails = newGoalCount > oldGoalCount;
                int scoreDelta = (newHome + newAway) - (oldHome + oldAway);
                if (!fromDetails && scoreDelta <= 0)
                {
                    continue;
                }
                // The score can arrive before the scoring-play list (or vice versa);
                // suppress a second alert for the same match score inside the 30 s banner window.
                GoalAlertStamp stamp;
                if (lastGoalAlerts.TryGetValue(key, out stamp) &&
                    (nowUtc - stamp.AlertUtc).TotalSeconds < 30 &&
                    stamp.HomeGoals == newHome && stamp.AwayGoals == newAway)
                {
                    continue;
                }
                if (fromDetails)
                {
                    newGoals += newGoalCount - oldGoalCount;
                    goalMatch = row;
                    newest = row.Goals[newGoalCount - 1];
                }
                else
                {
                    newGoals += scoreDelta;
                    goalMatch = row;
                    GoalRow goal = new GoalRow();
                    goal.HomeScore = newHome;
                    goal.AwayScore = newAway;
                    goal.IsHomeTeam = newHome > oldHome;
                    newest = goal;
                }
                lastGoalAlerts[key] = new GoalAlertStamp
                {
                    AlertUtc = nowUtc,
                    HomeGoals = newHome,
                    AwayGoals = newAway
                };
            }
            if (newest == null || goalMatch == null)
            {
                return;
            }
            goalText = FormatGoal(goalMatch, newest);
            goalActive = true;
            goalUntilUtc = nowUtc.AddSeconds(30);
            Log.Info("ScoreCenter: " + newGoals + " new goal(s): " + goalText);
            if (settings.GoalSound)
            {
                PlayGoalSound();
            }
        }

        private string FormatGoal(MatchRow match, GoalRow goal)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(T("Goal")).Append(" ");
            if (!string.IsNullOrEmpty(goal.MinuteText))
            {
                builder.Append(goal.MinuteText).Append(" ");
            }
            if (!string.IsNullOrEmpty(goal.Scorer))
            {
                builder.Append(goal.Scorer).Append(" - ");
            }
            builder.Append("(").Append(match.Home).Append(" ")
                   .Append(goal.HomeScore.ToString(CultureInfo.InvariantCulture)).Append(":")
                   .Append(goal.AwayScore.ToString(CultureInfo.InvariantCulture)).Append(" ")
                   .Append(match.Away).Append(")");
            return builder.ToString();
        }

        private void PlayGoalSound()
        {
            try
            {
                string file = settings.GoalSoundFile;
                if (string.IsNullOrEmpty(file))
                {
                    return;
                }
                Utils.PlaySound(file, false, true, true);
            }
            catch (Exception ex)
            {
                Log.Error("ScoreCenter: goal sound failed: " + ex.Message);
            }
        }

        private void RefreshView()
        {
            string favorite = settings.FavoriteTeam;
            for (int index = 0; index < table.Count; index++)
            {
                TeamRow row = table[index];
                row.IsFavorite = ScoreCenterData.MatchesFavorite(row.TeamName, favorite);
                row.IsSelected = index == selectedRow;
            }
            foreach (MatchRow match in matches)
            {
                match.IsFavorite = ScoreCenterData.MatchesFavorite(match.Home, favorite) ||
                                   ScoreCenterData.MatchesFavorite(match.Away, favorite);
            }
            PushProperties();
        }

        private void PushHeaderProperties()
        {
            string currentShortcut = settings != null ? settings.LeagueShortcut : "bl1";
            SetProperty("#ScoreCenter.League", LeagueTitle(currentShortcut));
            SetProperty("#ScoreCenter.Country", CountryName(currentShortcut));
            SetProperty("#ScoreCenter.LeagueName", leagueName);
            SetProperty("#ScoreCenter.Season", ScoreCenterData.SeasonLabel(season));
            SetProperty("#ScoreCenter.View", view);
            SetProperty("#ScoreCenter.ViewName", view == "matches" ? T("Matches") : T("Table"));
            SetProperty("#ScoreCenter.Status", statusText);
            SetProperty("#ScoreCenter.LastUpdate", lastUpdate);
            SetProperty("#ScoreCenter.Goal.Active", goalActive ? "true" : string.Empty);
            SetProperty("#ScoreCenter.Goal.Text", goalActive ? goalText : string.Empty);
            SetProperty("#ScoreCenter.Translation.Goal", T("Goal"));
            SetProperty("#ScoreCenter.Live", settings != null && settings.LiveRefresh ? "true" : string.Empty);
        }

        private void PushProperties()
        {
            PushHeaderProperties();
            SetProperty("#ScoreCenter.MatchDay", matchDay);
            SetProperty("#ScoreCenter.FavoriteTeam", settings.FavoriteTeam);
            SetProperty("#ScoreCenter.FavoriteSet", string.IsNullOrEmpty(settings.FavoriteTeam) ? "false" : "true");
            SetProperty("#ScoreCenter.Table.Available", hasTable ? "true" : "false");
            SetProperty("#ScoreCenter.Table.Rows", table.Count.ToString(CultureInfo.InvariantCulture));
            int pageCount = (table.Count + TablePageSize - 1) / TablePageSize;
            int page = pageCount > 0 ? Math.Min(selectedRow / TablePageSize, pageCount - 1) + 1 : 0;
            SetProperty("#ScoreCenter.Table.Page", page.ToString(CultureInfo.InvariantCulture));
            SetProperty("#ScoreCenter.Table.Pages", pageCount.ToString(CultureInfo.InvariantCulture));
            SetProperty("#ScoreCenter.Table.PageSize", TablePageSize.ToString(CultureInfo.InvariantCulture));
            SetProperty("#ScoreCenter.Match.Rows", matches.Count.ToString(CultureInfo.InvariantCulture));
            int liveCount = ScoreCenterData.CountLive(matches);
            SetProperty("#ScoreCenter.LiveCount", liveCount.ToString(CultureInfo.InvariantCulture));
            SetProperty("#ScoreCenter.HasLive", liveCount > 0 ? "true" : string.Empty);

            SetProperty("#ScoreCenter.Translation.Table", T("Table"));
            SetProperty("#ScoreCenter.Translation.Page", T("Page"));
            SetProperty("#ScoreCenter.Translation.Matches", T("Matches"));
            SetProperty("#ScoreCenter.Translation.Played", T("Played"));
            SetProperty("#ScoreCenter.Translation.Won", T("Won"));
            SetProperty("#ScoreCenter.Translation.Draw", T("Draw"));
            SetProperty("#ScoreCenter.Translation.Lost", T("Lost"));
            SetProperty("#ScoreCenter.Translation.Goals", T("Goals"));
            SetProperty("#ScoreCenter.Translation.Diff", T("Diff"));
            SetProperty("#ScoreCenter.Translation.Points", T("Points"));
            SetProperty("#ScoreCenter.Translation.Loading", T("Loading"));
            SetProperty("#ScoreCenter.Translation.NoData", T("NoData"));
            SetProperty("#ScoreCenter.Translation.Error", T("Error"));
            SetProperty("#ScoreCenter.Translation.NoTable", T("NoTable"));
            SetProperty("#ScoreCenter.Translation.Favorite", T("Favorite"));
            SetProperty("#ScoreCenter.Translation.Footer", T("Footer"));

            PushTableRows();
            PushTablePageRows();
            PushMatchRows();
        }

        private void PushTableRows()
        {
            for (int index = 0; index < MaxTableRows; index++)
            {
                string prefix = "#ScoreCenter.Table.Row" + (index + 1).ToString(CultureInfo.InvariantCulture);
                SetTableRow(prefix, index < table.Count ? table[index] : null);
            }
        }

        /// <summary>Rows of the page that contains the selected row, bound to fixed slots 1..18.</summary>
        private void PushTablePageRows()
        {
            int pageCount = (table.Count + TablePageSize - 1) / TablePageSize;
            int page = pageCount > 0 ? Math.Min(selectedRow / TablePageSize, pageCount - 1) : -1;
            for (int index = 0; index < TablePageSize; index++)
            {
                string prefix = "#ScoreCenter.Table.PageRow" + (index + 1).ToString(CultureInfo.InvariantCulture);
                int tableIndex = page < 0 ? -1 : page * TablePageSize + index;
                SetTableRow(prefix, tableIndex >= 0 && tableIndex < table.Count ? table[tableIndex] : null);
            }
        }

        private void SetTableRow(string prefix, TeamRow row)
        {
            if (row != null)
            {
                SetProperty(prefix + ".Enabled", "true");
                SetProperty(prefix + ".Rank", row.Rank.ToString(CultureInfo.InvariantCulture));
                SetProperty(prefix + ".Team", row.TeamName);
                SetProperty(prefix + ".ShortName", row.ShortName);
                SetProperty(prefix + ".Played", row.Played.ToString(CultureInfo.InvariantCulture));
                SetProperty(prefix + ".Won", row.Won.ToString(CultureInfo.InvariantCulture));
                SetProperty(prefix + ".Draw", row.Draw.ToString(CultureInfo.InvariantCulture));
                SetProperty(prefix + ".Lost", row.Lost.ToString(CultureInfo.InvariantCulture));
                SetProperty(prefix + ".Goals", row.GoalsText());
                SetProperty(prefix + ".GoalDiff", row.GoalDiffText());
                SetProperty(prefix + ".Points", row.Points.ToString(CultureInfo.InvariantCulture));
                SetProperty(prefix + ".IsFavorite", row.IsFavorite ? "true" : string.Empty);
                SetProperty(prefix + ".IsSelected", row.IsSelected ? "true" : string.Empty);
            }
            else
            {
                SetProperty(prefix + ".Enabled", "false");
                SetProperty(prefix + ".Rank", string.Empty);
                SetProperty(prefix + ".Team", string.Empty);
                SetProperty(prefix + ".ShortName", string.Empty);
                SetProperty(prefix + ".Played", string.Empty);
                SetProperty(prefix + ".Won", string.Empty);
                SetProperty(prefix + ".Draw", string.Empty);
                SetProperty(prefix + ".Lost", string.Empty);
                SetProperty(prefix + ".Goals", string.Empty);
                SetProperty(prefix + ".GoalDiff", string.Empty);
                SetProperty(prefix + ".Points", string.Empty);
                SetProperty(prefix + ".IsFavorite", string.Empty);
                SetProperty(prefix + ".IsSelected", string.Empty);
            }
        }

        private void PushMatchRows()
        {
            CultureInfo culture = CultureInfo.CurrentCulture;
            for (int index = 0; index < MaxMatchRows; index++)
            {
                string prefix = "#ScoreCenter.Match.Row" + (index + 1).ToString(CultureInfo.InvariantCulture);
                if (index < matches.Count)
                {
                    MatchRow match = matches[index];
                    SetProperty(prefix + ".Enabled", "true");
                    SetProperty(prefix + ".Home", match.Home);
                    SetProperty(prefix + ".Away", match.Away);
                    SetProperty(prefix + ".Score", match.ScoreText());
                    SetProperty(prefix + ".Kickoff", match.Kickoff == DateTime.MinValue
                        ? string.Empty
                        : match.Kickoff.ToString("dd.MM. HH:mm", culture));
                    SetProperty(prefix + ".KickoffTime", match.Kickoff == DateTime.MinValue
                        ? string.Empty
                        : match.Kickoff.ToString("HH:mm", culture));
                    SetProperty(prefix + ".KickoffDate", match.Kickoff == DateTime.MinValue
                        ? string.Empty
                        : match.Kickoff.ToString("dd.MM.yyyy", culture));
                    SetProperty(prefix + ".KickoffDay", match.Kickoff == DateTime.MinValue
                        ? string.Empty
                        : match.Kickoff.ToString("ddd", culture));
                    SetProperty(prefix + ".IsFinished", match.Finished ? "true" : string.Empty);
                    SetProperty(prefix + ".IsLive", match.InProgress ? "true" : string.Empty);
                    SetProperty(prefix + ".LiveClock", match.InProgress ? match.LiveClock : string.Empty);
                    SetProperty(prefix + ".IsFavorite", match.IsFavorite ? "true" : string.Empty);
                    SetProperty(prefix + ".Group", match.Group);
                }
                else
                {
                    SetProperty(prefix + ".Enabled", "false");
                    SetProperty(prefix + ".Home", string.Empty);
                    SetProperty(prefix + ".Away", string.Empty);
                    SetProperty(prefix + ".Score", string.Empty);
                    SetProperty(prefix + ".Kickoff", string.Empty);
                    SetProperty(prefix + ".KickoffTime", string.Empty);
                    SetProperty(prefix + ".KickoffDate", string.Empty);
                    SetProperty(prefix + ".KickoffDay", string.Empty);
                    SetProperty(prefix + ".IsFinished", string.Empty);
                    SetProperty(prefix + ".IsLive", string.Empty);
                    SetProperty(prefix + ".LiveClock", string.Empty);
                    SetProperty(prefix + ".IsFavorite", string.Empty);
                    SetProperty(prefix + ".Group", string.Empty);
                }
            }
        }

        private void MoveSelection(int delta)
        {
            if (!string.Equals(view, "table", StringComparison.Ordinal) || table.Count == 0)
            {
                return;
            }
            int next = selectedRow + delta;
            if (next < 0)
            {
                next = 0;
            }
            if (next > table.Count - 1)
            {
                next = table.Count - 1;
            }
            if (next != selectedRow)
            {
                selectedRow = next;
                RefreshView();
            }
        }

        private void ToggleView()
        {
            view = string.Equals(view, "table", StringComparison.Ordinal) ? "matches" : "table";
            settings.View = view;
            settings.Save();
            PushProperties();
        }

        /// <summary>Shows the previous (delta -1) or next (delta +1) round of the loaded season.</summary>
        private void StepGroup(int delta)
        {
            if (groups.Count == 0)
            {
                return;
            }
            int next = groupIndex + delta;
            if (next < 0 || next > groups.Count - 1 || next == groupIndex)
            {
                return;
            }
            if (EspnData.IsEspn(settings.LeagueShortcut))
            {
                int seasonYear;
                if (!int.TryParse(season, NumberStyles.Integer, CultureInfo.InvariantCulture, out seasonYear))
                {
                    return;
                }
                List<DateTime> starts = EspnData.WeekStarts(seasonYear, settings.LeagueShortcut);
                if (next >= starts.Count)
                {
                    return;
                }
                groupIndex = next;
                matchDay = groups[next];
                windowAnchor = starts[next];
                matches = new List<MatchRow>();
                allMatches = new List<MatchRow>();
                loading = true;
                statusText = T("Loading");
                statusIsError = false;
                PushProperties();
                StartLoad();
                return;
            }
            groupIndex = next;
            matchDay = groups[groupIndex];
            matches = ScoreCenterData.GroupMatches(allMatches, matchDay);
            RefreshView();
        }

        private void ToggleFavoriteForSelection()
        {
            if (!string.Equals(view, "table", StringComparison.Ordinal) || table.Count == 0 ||
                selectedRow < 0 || selectedRow >= table.Count)
            {
                return;
            }
            string team = table[selectedRow].TeamName;
            if (ScoreCenterData.MatchesFavorite(team, settings.FavoriteTeam))
            {
                settings.FavoriteTeam = string.Empty;
            }
            else
            {
                settings.FavoriteTeam = team;
            }
            settings.Save();
            RefreshView();
        }

        /// <summary>MENU opens a selection dialog with the configured competitions.</summary>
        private void ShowLeagueSelection()
        {
            List<string> shortcuts = settings.GetEnabledLeagues();
            if (shortcuts.Count == 0)
            {
                return;
            }
            GUIDialogSelect2 dialog = (GUIDialogSelect2)GUIWindowManager.GetWindow((int)Window.WINDOW_DIALOG_SELECT2);
            if (dialog == null)
            {
                // No selection dialog available in this skin: keep the old one-by-one switch.
                CycleLeague();
                return;
            }
            dialog.Reset();
            dialog.SetHeading(T("ChooseLeague"));
            int currentIndex = -1;
            for (int index = 0; index < shortcuts.Count; index++)
            {
                dialog.Add(LeagueTitle(shortcuts[index]));
                if (string.Equals(shortcuts[index], settings.LeagueShortcut, StringComparison.OrdinalIgnoreCase))
                {
                    currentIndex = index;
                }
            }
            if (currentIndex >= 0)
            {
                dialog.SelectedLabel = currentIndex;
            }
            dialog.DoModal(GetID);
            int chosen = dialog.SelectedLabel;
            if (chosen < 0 || chosen >= shortcuts.Count)
            {
                return;
            }
            if (string.Equals(shortcuts[chosen], settings.LeagueShortcut, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
            SwitchLeague(shortcuts[chosen]);
        }

        /// <summary>Fallback without a dialog: next competition of the configured list.</summary>
        private void CycleLeague()
        {
            List<string> shortcuts = settings.GetEnabledLeagues();
            if (shortcuts.Count == 0)
            {
                return;
            }
            int current = -1;
            for (int index = 0; index < shortcuts.Count; index++)
            {
                if (string.Equals(shortcuts[index], settings.LeagueShortcut, StringComparison.OrdinalIgnoreCase))
                {
                    current = index;
                    break;
                }
            }
            SwitchLeague(shortcuts[(current + 1) % shortcuts.Count]);
        }

        private void SwitchLeague(string shortcut)
        {
            settings.LeagueShortcut = shortcut;
            settings.Season = string.Empty;
            settings.Save();
            selectedRow = 0;
            table = new List<TeamRow>();
            matches = new List<MatchRow>();
            allMatches = new List<MatchRow>();
            groups = new List<string>();
            groupIndex = 0;
            matchDay = string.Empty;
            leagueName = string.Empty;
            season = string.Empty;
            hasTable = false;
            currentWeekStart = DateTime.MinValue;
            goalActive = false;
            goalText = string.Empty;
            lastUpdate = string.Empty;
            PushProperties();
            StartLoad();
        }

        private void OpenSettings()
        {
            using (ScoreCenterSetupForm form = new ScoreCenterSetupForm(settings))
            {
                if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    settings = ScoreCenterSettings.Load();
                    view = settings.View;
                    german = DetectGerman();
                    selectedRow = 0;
                    StartLoad();
                    PushProperties();
                }
            }
        }

        private void SetProperty(string name, string value)
        {
            GUIPropertyManager.SetProperty(name, value ?? string.Empty);
        }

        public override void OnAction(MediaPortal.GUI.Library.Action action)
        {
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU)
            {
                GUIWindowManager.ShowPreviousWindow();
                return;
            }
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_UP)
            {
                MoveSelection(-1);
                return;
            }
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_DOWN)
            {
                MoveSelection(1);
                return;
            }
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PAGE_UP)
            {
                MoveSelection(-TablePageSize);
                return;
            }
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PAGE_DOWN)
            {
                MoveSelection(TablePageSize);
                return;
            }
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_LEFT)
            {
                if (string.Equals(view, "matches", StringComparison.Ordinal))
                {
                    StepGroup(-1);
                }
                else
                {
                    ToggleView();
                }
                return;
            }
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_RIGHT)
            {
                if (string.Equals(view, "matches", StringComparison.Ordinal))
                {
                    StepGroup(1);
                }
                else
                {
                    ToggleView();
                }
                return;
            }
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SELECT_ITEM)
            {
                if (string.Equals(view, "matches", StringComparison.Ordinal))
                {
                    ToggleView();
                }
                else
                {
                    ToggleFavoriteForSelection();
                }
                return;
            }
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_CONTEXT_MENU ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_ACTIONMENU)
            {
                ShowLeagueSelection();
                return;
            }
            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_INFO)
            {
                OpenSettings();
                return;
            }
            base.OnAction(action);
        }

        #region ISetupForm

        public string PluginName()
        {
            return "ScoreCenter";
        }

        public string Description()
        {
            return "League tables and matchdays for MediaPortal 1.39: OpenLigaDB (Bundesliga 1-3, DFB-Pokal, Eredivisie, Premier League, UEFA club and women's competitions, ice hockey DEL/DEL2/CHL) and ESPN (LaLiga, Serie A, Ligue 1, further European leagues).";
        }

        public string Author()
        {
            return "gheitmann";
        }

        public void ShowPlugin()
        {
            ScoreCenterSettings current = ScoreCenterSettings.Load();
            using (ScoreCenterSetupForm form = new ScoreCenterSetupForm(current))
            {
                form.ShowDialog();
            }
        }

        public bool CanEnable()
        {
            return true;
        }

        public int GetWindowId()
        {
            return WindowId;
        }

        public bool DefaultEnabled()
        {
            return true;
        }

        public bool HasSetup()
        {
            return true;
        }

        public bool GetHome(out string strButtonText, out string strButtonImage,
            out string strButtonImageFocus, out string strPictureImage)
        {
            strButtonText = PluginName();
            strButtonImage = string.Empty;
            strButtonImageFocus = string.Empty;
            strPictureImage = string.Empty;
            return true;
        }

        #endregion
    }
}
