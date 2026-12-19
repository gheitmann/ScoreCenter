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
        private bool filling;

        private sealed class LeagueOption
        {
            public string Shortcut;
            public string Title;
            public LeagueOption(string shortcut, string title) { Shortcut = shortcut; Title = title; }
            public override string ToString() { return Title; }
        }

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
            ClientSize = new Size(520, 300);

            GroupBox group = new GroupBox();
            group.Text = "ScoreCenter";
            group.SetBounds(12, 10, 496, 238);
            Controls.Add(group);

            Label leagueLabel = new Label();
            leagueLabel.Text = "Competition:";
            leagueLabel.SetBounds(16, 32, 120, 22);
            group.Controls.Add(leagueLabel);

            leagueBox = new ComboBox();
            leagueBox.DropDownStyle = ComboBoxStyle.DropDownList;
            leagueBox.SetBounds(140, 29, 330, 24);
            leagueBox.Items.Add(new LeagueOption("bl1", "Bundesliga"));
            leagueBox.Items.Add(new LeagueOption("bl2", "2. Bundesliga"));
            leagueBox.Items.Add(new LeagueOption("bl3", "3. Liga"));
            leagueBox.Items.Add(new LeagueOption("dfb", "DFB-Pokal"));
            leagueBox.Items.Add(new LeagueOption("ucl", "Champions League"));
            leagueBox.Items.Add(new LeagueOption("uel2026", "Europa League"));
            leagueBox.Items.Add(new LeagueOption("uecl2026", "Conference League"));
            leagueBox.Items.Add(new LeagueOption("ere", "Eredivisie"));
            leagueBox.Items.Add(new LeagueOption("pl", "Premier League"));
            leagueBox.Items.Add(new LeagueOption("ffb1", "Frauen-Bundesliga"));
            leagueBox.Items.Add(new LeagueOption("dfbf", "DFB-Pokal Frauen"));
            leagueBox.Items.Add(new LeagueOption("wcl", "Champions League Frauen"));
            leagueBox.Items.Add(new LeagueOption("del", "DEL (Eishockey)"));
            leagueBox.Items.Add(new LeagueOption("del2", "DEL2 (Eishockey)"));
            leagueBox.Items.Add(new LeagueOption("chl", "Champions Hockey League"));
            leagueBox.Items.Add(new LeagueOption("esp.1", "LaLiga (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("ita.1", "Serie A (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("fra.1", "Ligue 1 (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("por.1", "Primeira Liga (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("tur.1", "S\u00fcper Lig (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("bel.1", "Pro League (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("sco.1", "Scottish Premiership (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("gre.1", "Super League (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("den.1", "Superliga (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("nor.1", "Eliteserien (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("swe.1", "Allsvenskan (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("rus.1", "Premier Liga (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("aut.1", "Bundesliga \u00d6sterreich (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("eng.2", "Championship (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("esp.2", "LaLiga 2 (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("ita.2", "Serie B (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("fra.2", "Ligue 2 (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("ned.2", "Eerste Divisie (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("eng.w.1", "Women's Super League (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("esp.w.1", "Liga F (ESPN)"));
            leagueBox.Items.Add(new LeagueOption("fra.w.1", "Premi\u00e8re Ligue (ESPN)"));
            leagueBox.SelectedIndexChanged += delegate { FillSeasons(); };
            group.Controls.Add(leagueBox);

            Label seasonLabel = new Label();
            seasonLabel.Text = "Season:";
            seasonLabel.SetBounds(16, 68, 120, 22);
            group.Controls.Add(seasonLabel);

            seasonBox = new ComboBox();
            seasonBox.DropDownStyle = ComboBoxStyle.DropDownList;
            seasonBox.SetBounds(140, 65, 330, 24);
            group.Controls.Add(seasonBox);

            Label favoriteLabel = new Label();
            favoriteLabel.Text = "Favorite team:";
            favoriteLabel.SetBounds(16, 104, 120, 22);
            group.Controls.Add(favoriteLabel);

            favoriteBox = new TextBox();
            favoriteBox.SetBounds(140, 101, 330, 24);
            group.Controls.Add(favoriteBox);

            Label hint = new Label();
            hint.Text = "A full club name or part of it (for example \"Bayern\").\r\n"
                      + "In the plugin the favorite is toggled with OK on a table row.";
            hint.ForeColor = Color.DimGray;
            hint.SetBounds(140, 128, 330, 40);
            group.Controls.Add(hint);

            Label viewLabel = new Label();
            viewLabel.Text = "Start view:";
            viewLabel.SetBounds(16, 180, 120, 22);
            group.Controls.Add(viewLabel);

            viewBox = new ComboBox();
            viewBox.DropDownStyle = ComboBoxStyle.DropDownList;
            viewBox.SetBounds(140, 177, 330, 24);
            viewBox.Items.Add(new ViewOption("table", "Table"));
            viewBox.Items.Add(new ViewOption("matches", "Matchday"));
            group.Controls.Add(viewBox);

            Button okButton = new Button();
            okButton.Text = "OK";
            okButton.SetBounds(316, 260, 90, 28);
            okButton.Click += delegate { SaveAndClose(); };
            Controls.Add(okButton);

            Button cancelButton = new Button();
            cancelButton.Text = "Cancel";
            cancelButton.SetBounds(416, 260, 90, 28);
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
            filling = false;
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
                foreach (string year in EspnData.SeasonYears(4))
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
            if (leagueBox.SelectedItem != null)
            {
                settings.LeagueShortcut = ((LeagueOption)leagueBox.SelectedItem).Shortcut;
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
            settings.Save();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
