using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using ScoreCenter;

namespace ScoreCenterTests
{
    /// <summary>
    /// Feasibility probe for new OpenLigaDB competitions: runs the live answers
    /// through the unmodified parser in Source/LeagueData.cs and prints whether
    /// matches, the current round and the table come out as expected.
    /// </summary>
    internal static class ProbeLeagueParsers
    {
        private static readonly string[,] Candidates = new string[,]
        {
            { "bl1", "2026" }, { "bl2", "2026" }, { "bl3", "2026" }, { "dfb", "2026" },
            { "ERE", "2026" }, { "pl", "2026" },
            { "ucl", "2026" }, { "uel2026", "2026" }, { "uecl2026", "2026" },
            { "ffb1", "2026" }, { "dfbf", "2026" }, { "WCL", "2026" },
            { "fbl1", "2025" }, { "fbl2", "2025" },
            { "ch1", "2025" }, { "bsl", "2025" },
            { "\u00f6bl", "2026" }, { "BL\u00d6", "2026" },
            { "del", "2026" }, { "del2", "2026" }, { "CHL", "2026" }, { "OLN", "2026" },
            { "HBL", "2023" }, { "BBL1718", "2017" }
        };

        private static System.Reflection.Assembly ResolveMediaPortal(object sender, ResolveEventArgs eventArgs)
        {
            string name = new System.Reflection.AssemblyName(eventArgs.Name).Name + ".dll";
            string[] folders =
            {
                @"C:\Program Files\Team MediaPortal\MediaPortal",
                @"C:\Program Files\Team MediaPortal\MediaPortal\plugins\Windows"
            };
            foreach (string folder in folders)
            {
                string candidate = System.IO.Path.Combine(folder, name);
                if (System.IO.File.Exists(candidate))
                {
                    return System.Reflection.Assembly.LoadFrom(candidate);
                }
            }
            return null;
        }

        private static string Fetch(string relativePath)
        {
            // OpenLigaDB answers 429 when a client fires many requests in a row.
            // The probe paces itself and waits before a retry so the result is a
            // coverage answer, not a rate-limit answer.
            for (int attempt = 0; attempt < 5; attempt++)
            {
                try
                {
                    System.Threading.Thread.Sleep(900);
                    return OpenLigaDbClient.Get(relativePath);
                }
                catch (System.Net.WebException ex)
                {
                    System.Net.HttpWebResponse response = ex.Response as System.Net.HttpWebResponse;
                    if (response == null || (int)response.StatusCode != 429 || attempt == 4)
                    {
                        throw;
                    }
                    System.Threading.Thread.Sleep(4000);
                }
            }
            throw new InvalidOperationException("unreachable");
        }

        private static string Describe(Exception ex)
        {
            System.Net.WebException web = ex as System.Net.WebException;
            if (web != null)
            {
                System.Net.HttpWebResponse response = web.Response as System.Net.HttpWebResponse;
                if (response != null)
                {
                    return "EX:HTTP" + (int)response.StatusCode;
                }
                return "EX:Web(" + web.Status + ")";
            }
            return "EX:" + ex.GetType().Name;
        }

        private static int Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            AppDomain.CurrentDomain.AssemblyResolve += ResolveMediaPortal;
            Console.WriteLine("shortcut\tseason\tmatches\tfinished\tround\tround matches\ttable rows\tfirst row");
            int usable = 0;
            for (int i = 0; i < Candidates.GetLength(0); i++)
            {
                string shortcut = Candidates[i, 0];
                string season = Candidates[i, 1];
                string matchCount = "ERR";
                string finishedCount = "ERR";
                string round = "";
                string roundCount = "0";
                string tableRows = "ERR";
                string firstRow = "";
                try
                {
                    string matchesJson = Fetch("getmatchdata/" + Uri.EscapeDataString(shortcut) + "/" + season);
                    List<MatchRow> matches = ScoreCenterData.ParseMatches(matchesJson);
                    matchCount = matches.Count.ToString(CultureInfo.InvariantCulture);
                    int finished = 0;
                    foreach (MatchRow row in matches)
                    {
                        if (row.Finished)
                        {
                            finished++;
                        }
                    }
                    finishedCount = finished.ToString(CultureInfo.InvariantCulture);
                    round = ScoreCenterData.CurrentGroup(matches);
                    roundCount = ScoreCenterData.GroupMatches(matches, round).Count.ToString(CultureInfo.InvariantCulture);
                }
                catch (Exception ex)
                {
                    matchCount = Describe(ex);
                }
                try
                {
                    string tableJson = Fetch("getbltable/" + Uri.EscapeDataString(shortcut) + "/" + season);
                    List<TeamRow> table = ScoreCenterData.ParseTable(tableJson);
                    tableRows = table.Count.ToString(CultureInfo.InvariantCulture);
                    if (table.Count > 0)
                    {
                        TeamRow top = table[0];
                        firstRow = top.TeamName + " " + top.Played + "/" + top.Won + "/" + top.Draw + "/" + top.Lost +
                                   " " + top.GoalsText() + " " + top.Points + "P";
                    }
                }
                catch (Exception ex)
                {
                    tableRows = Describe(ex);
                }
                if (matchCount != "0" && matchCount != "ERR")
                {
                    usable++;
                }
                Console.WriteLine(shortcut + "\t" + season + "\t" + matchCount + "\t" + finishedCount + "\t" + round + "\t" +
                                  roundCount + "\t" + tableRows + "\t" + firstRow);
            }
            Console.WriteLine("competitions with live matches: " + usable);
            return 0;
        }
    }
}
