using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace ScoreCenter
{
    internal sealed class ScoreCenterSetupForm : Form
    {
        private readonly ScoreCenterSettings settings;
        private readonly ComboBox leagueBox;
        private readonly ComboBox seasonBox;
        private readonly TextBox favoriteBox;
        private readonly ComboBox viewBox;
        private readonly CheckedListBox leagueList;
        private readonly CheckBox liveBox;
        private readonly NumericUpDown secondsBox;
        private readonly CheckBox goalBox;
        private readonly CheckBox soundCheck;
        private readonly TextBox soundBox;
        private bool filling;

        private sealed class LeagueOption
        {
            public string Shortcut;
            public string Title;
            public LeagueOption(string shortcut, string title) { Shortcut = shortcut; Title = title; }
            public override string ToString() { return Title; }
        }

        // Same order as ScoreCenterSettings.AllShortcuts(): OpenLigaDB first, then ESPN.
        private static readonly LeagueOption[] AllLeagues = new[]
        {
            new LeagueOption("bl1", "Bundesliga"),
            new LeagueOption("bl2", "2. Bundesliga"),
            new LeagueOption("bl3", "3. Liga"),
            new LeagueOption("dfb", "DFB-Pokal"),
            new LeagueOption("ucl", "Champions League"),
            new LeagueOption("uel2026", "Europa League"),
            new LeagueOption("uecl2026", "Conference League"),
            new LeagueOption("ere", "Eredivisie"),
            new LeagueOption("pl", "Premier League"),
            new LeagueOption("ffb1", "Frauen-Bundesliga"),
            new LeagueOption("dfbf", "DFB-Pokal Frauen"),
            new LeagueOption("wcl", "Champions League Frauen"),
            new LeagueOption("del", "DEL (Eishockey)"),
            new LeagueOption("del2", "DEL2 (Eishockey)"),
            new LeagueOption("chl", "Champions Hockey League"),
            new LeagueOption("esp.1", "LaLiga (ESPN)"),
            new LeagueOption("ita.1", "Serie A (ESPN)"),
            new LeagueOption("fra.1", "Ligue 1 (ESPN)"),
            new LeagueOption("por.1", "Primeira Liga (ESPN)"),
            new LeagueOption("tur.1", "S\u00fcper Lig (ESPN)"),
            new LeagueOption("bel.1", "Pro League (ESPN)"),
            new LeagueOption("sco.1", "Scottish Premiership (ESPN)"),
            new LeagueOption("gre.1", "Super League (ESPN)"),
            new LeagueOption("den.1", "Superliga (ESPN)"),
            new LeagueOption("nor.1", "Eliteserien (ESPN)"),
            new LeagueOption("swe.1", "Allsvenskan (ESPN)"),
            new LeagueOption("rus.1", "Premier Liga (ESPN)"),
            new LeagueOption("aut.1", "Bundesliga \u00d6sterreich (ESPN)"),
            new LeagueOption("eng.2", "Championship (ESPN)"),
            new LeagueOption("esp.2", "LaLiga 2 (ESPN)"),
            new LeagueOption("ita.2", "Serie B (ESPN)"),
            new LeagueOption("fra.2", "Ligue 2 (ESPN)"),
            new LeagueOption("ned.2", "Eerste Divisie (ESPN)"),
            new LeagueOption("eng.w.1", "Women's Super League (ESPN)"),
            new LeagueOption("esp.w.1", "Liga F (ESPN)"),
            new LeagueOption("fra.w.1", "Premi\u00e8re Ligue (ESPN)")
        };

        private sealed class SeasonOption
        {
            public string Value;
            public string Title;
            public SeasonOption(string value, string title) { Value = value; Title = title; }
            public override string ToString() { return Title; }
            public static SeasonOption Empty = new SeasonOption(string.Empty, "(current season)");
        }

        private sealed class ViewOption
        {
            public string Value;
            public string Title;
            public ViewOption(string value, string title) { Value = value; Title = title; }
            public override string ToString() { return Title; }
        }

        internal ScoreCenterSetupForm(ScoreCenterSettings settings)
        {
            this.settings = settings;
            settings.Normalize();

            Text = "ScoreCenter Settings";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(560, 628);

            GroupBox group = new GroupBox();
            group.Text = "ScoreCenter";
            group.SetBounds(12, 10, 536, 566);
            Controls.Add(group);

            Label leagueLabel = new Label();
            leagueLabel.Text = "Competition:";
            leagueLabel.SetBounds(16, 32, 120, 22);
            group.Controls.Add(leagueLabel);

            leagueBox = new ComboBox();
            leagueBox.DropDownStyle = ComboBoxStyle.DropDownList;
            leagueBox.SetBounds(140, 29, 380, 24);
            foreach (LeagueOption option in AllLeagues)
            {
                leagueBox.Items.Add(option);
            }
            leagueBox.SelectedIndexChanged += delegate { FillSeasons(); };
            group.Controls.Add(leagueBox);

            Label seasonLabel = new Label();
            seasonLabel.Text = "Season:";
            seasonLabel.SetBounds(16, 68, 120, 22);
            group.Controls.Add(seasonLabel);

            seasonBox = new ComboBox();
            seasonBox.DropDownStyle = ComboBoxStyle.DropDownList;
            seasonBox.SetBounds(140, 65, 380, 24);
            group.Controls.Add(seasonBox);

            Label favoriteLabel = new Label();
            favoriteLabel.Text = "Favorite team:";
            favoriteLabel.SetBounds(16, 104, 120, 22);
            group.Controls.Add(favoriteLabel);

            favoriteBox = new TextBox();
            favoriteBox.SetBounds(140, 101, 380, 24);
            group.Controls.Add(favoriteBox);

            Label hint = new Label();
            hint.Text = "A full club name or part of it (for example \"Bayern\").\r\n"
                      + "In the plugin the favorite is toggled with OK on a table row.";
            hint.ForeColor = Color.DimGray;
            hint.SetBounds(140, 128, 380, 40);
            group.Controls.Add(hint);

            Label viewLabel = new Label();
            viewLabel.Text = "Start view:";
            viewLabel.SetBounds(16, 176, 120, 22);
            group.Controls.Add(viewLabel);

            viewBox = new ComboBox();
            viewBox.DropDownStyle = ComboBoxStyle.DropDownList;
            viewBox.SetBounds(140, 173, 380, 24);
            viewBox.Items.Add(new ViewOption("table", "Table"));
            viewBox.Items.Add(new ViewOption("matches", "Matchday"));
            group.Controls.Add(viewBox);

            Label listLabel = new Label();
            listLabel.Text = "Competitions in\r\nthe MENU list:";
            listLabel.SetBounds(16, 214, 120, 40);
            group.Controls.Add(listLabel);

            leagueList = new CheckedListBox();
            leagueList.CheckOnClick = true;
            leagueList.IntegralHeight = false;
            leagueList.SetBounds(140, 210, 380, 176);
            foreach (LeagueOption option in AllLeagues)
            {
                leagueList.Items.Add(option);
            }
            group.Controls.Add(leagueList);

            Label listHint = new Label();
            listHint.Text = "MENU opens this list in the plugin, OK selects the highlighted competition.\r\n"
                          + "Without a tick every competition is offered.";
            listHint.ForeColor = Color.DimGray;
            listHint.SetBounds(140, 390, 380, 30);
            group.Controls.Add(listHint);

            Button allButton = new Button();
            allButton.Text = "All";
            allButton.SetBounds(140, 424, 70, 26);
            allButton.Click += delegate { SetAllChecked(true); };
            group.Controls.Add(allButton);

            Button noneButton = new Button();
            noneButton.Text = "None";
            noneButton.SetBounds(216, 424, 70, 26);
            noneButton.Click += delegate { SetAllChecked(false); };
            group.Controls.Add(noneButton);

            liveBox = new CheckBox();
            liveBox.Text = "Live refresh";
            liveBox.SetBounds(16, 462, 240, 22);
            group.Controls.Add(liveBox);

            Label secondsLabel = new Label();
            secondsLabel.Text = "every (seconds):";
            secondsLabel.SetBounds(262, 464, 120, 22);
            group.Controls.Add(secondsLabel);

            secondsBox = new NumericUpDown();
            secondsBox.Minimum = 30;
            secondsBox.Maximum = 600;
            secondsBox.SetBounds(392, 462, 70, 24);
            group.Controls.Add(secondsBox);

            goalBox = new CheckBox();
            goalBox.Text = "Goal alert (banner)";
            goalBox.SetBounds(16, 492, 250, 22);
            group.Controls.Add(goalBox);

            soundCheck = new CheckBox();
            soundCheck.Text = "Play sound";
            soundCheck.SetBounds(290, 492, 180, 22);
            group.Controls.Add(soundCheck);

            Label soundLabel = new Label();
            soundLabel.Text = "Sound file:";
            soundLabel.SetBounds(16, 522, 120, 22);
            group.Controls.Add(soundLabel);

            soundBox = new TextBox();
            soundBox.SetBounds(140, 519, 190, 24);
            group.Controls.Add(soundBox);

            Label soundHint = new Label();
            soundHint.Text = ".wav in the skin's sounds folder or MediaPortal\\Sounds";
            soundHint.ForeColor = Color.DimGray;
            soundHint.SetBounds(336, 518, 190, 34);
            group.Controls.Add(soundHint);

            Button okButton = new Button();
            okButton.Text = "OK";
            okButton.SetBounds(352, 588, 90, 28);
            okButton.Click += delegate { SaveAndClose(); };
            Controls.Add(okButton);

            Button cancelButton = new Button();
            cancelButton.Text = "Cancel";
            cancelButton.SetBounds(452, 588, 90, 28);
            cancelButton.DialogResult = DialogResult.Cancel;
            Controls.Add(cancelButton);

            AcceptButton = okButton;
            CancelButton = cancelButton;

            LoadValues();
        }

        private void LoadValues()
        {
            filling = true;
            int leagueIndex = 0;
            for (int index = 0; index < leagueBox.Items.Count; index++)
            {
                LeagueOption option = (LeagueOption)leagueBox.Items[index];
                if (string.Equals(option.Shortcut, settings.LeagueShortcut, StringComparison.OrdinalIgnoreCase))
                {
                    leagueIndex = index;
                }
            }
            leagueBox.SelectedIndex = leagueIndex;
            FillSeasons();
            favoriteBox.Text = settings.FavoriteTeam;
            viewBox.SelectedIndex = string.Equals(settings.View, "matches", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            liveBox.Checked = settings.LiveRefresh;
            secondsBox.Value = settings.LiveSeconds;
            goalBox.Checked = settings.GoalAlert;
            soundCheck.Checked = settings.GoalSound;
            soundBox.Text = settings.GoalSoundFile;
            List<string> enabled = settings.GetEnabledLeagues();
            for (int index = 0; index < leagueList.Items.Count; index++)
            {
                LeagueOption option = (LeagueOption)leagueList.Items[index];
                leagueList.SetItemChecked(index, enabled.Contains(option.Shortcut));
            }
            filling = false;
        }

        private void SetAllChecked(bool value)
        {
            for (int index = 0; index < leagueList.Items.Count; index++)
            {
                leagueList.SetItemChecked(index, value);
            }
        }

        private List<string> GetCheckedShortcuts()
        {
            List<string> checkedShortcuts = new List<string>();
            foreach (LeagueOption option in leagueList.CheckedItems)
            {
                checkedShortcuts.Add(option.Shortcut);
            }
            List<string> ordered = new List<string>();
            foreach (LeagueOption option in AllLeagues)
            {
                if (checkedShortcuts.Contains(option.Shortcut))
                {
                    ordered.Add(option.Shortcut);
                }
            }
            return ordered;
        }

        /// <summary>
        /// Setting value for the ticked competitions: empty when all are ticked, otherwise the
        /// canonical comma list. The running competition is always kept in the list.
        /// </summary>
        internal static string EnabledLeaguesFromSelection(List<string> checkedShortcuts, string currentShortcut)
        {
            List<string> enabled = new List<string>();
            foreach (LeagueOption option in AllLeagues)
            {
                bool ticked = checkedShortcuts != null && checkedShortcuts.Contains(option.Shortcut);
                bool current = currentShortcut != null &&
                               string.Equals(option.Shortcut, currentShortcut, StringComparison.OrdinalIgnoreCase);
                if (ticked || current)
                {
                    enabled.Add(option.Shortcut);
                }
            }
            if (enabled.Count >= AllLeagues.Length)
            {
                return string.Empty;
            }
            return ScoreCenterSettings.FormatEnabledLeagues(enabled);
        }

        private void FillSeasons()
        {
            if (leagueBox.SelectedItem == null)
            {
                return;
            }
            string shortcut = ((LeagueOption)leagueBox.SelectedItem).Shortcut;
            string wanted = settings.Season;
            seasonBox.Items.Clear();
            seasonBox.Items.Add(SeasonOption.Empty);
            if (EspnData.IsEspn(shortcut))
            {
                foreach (string year in EspnData.SeasonYears(4, shortcut))
                {
                    seasonBox.Items.Add(new SeasonOption(year, ScoreCenterData.SeasonLabel(year)));
                }
            }
            else
            {
                List<LeagueEntry> cached = settings.GetCachedLeagues();
                List<LeagueEntry> seasons = ScoreCenterData.SeasonsFor(cached, shortcut);
                foreach (LeagueEntry entry in seasons)
                {
                    seasonBox.Items.Add(new SeasonOption(entry.Season, ScoreCenterData.SeasonLabel(entry.Season)));
                }
            }

            int selected = 0;
            if (!filling)
            {
                wanted = string.Empty;
            }
            for (int index = 0; index < seasonBox.Items.Count; index++)
            {
                SeasonOption option = (SeasonOption)seasonBox.Items[index];
                if (option.Value == wanted)
                {
                    selected = index;
                }
            }
            seasonBox.SelectedIndex = selected;
        }

        private void SaveAndClose()
        {
            string chosenShortcut = string.Empty;
            if (leagueBox.SelectedItem != null)
            {
                chosenShortcut = ((LeagueOption)leagueBox.SelectedItem).Shortcut;
                settings.LeagueShortcut = chosenShortcut;
            }
            if (seasonBox.SelectedItem != null)
            {
                settings.Season = ((SeasonOption)seasonBox.SelectedItem).Value;
            }
            settings.FavoriteTeam = favoriteBox.Text.Trim();
            if (viewBox.SelectedItem != null)
            {
                settings.View = ((ViewOption)viewBox.SelectedItem).Value;
            }
            List<string> enabled = GetCheckedShortcuts();
            settings.EnabledLeagues = EnabledLeaguesFromSelection(enabled, chosenShortcut);
            settings.LiveRefresh = liveBox.Checked;
            settings.LiveSeconds = (int)secondsBox.Value;
            settings.GoalAlert = goalBox.Checked;
            settings.GoalSound = soundCheck.Checked;
            settings.GoalSoundFile = soundBox.Text.Trim();
            settings.Save();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
