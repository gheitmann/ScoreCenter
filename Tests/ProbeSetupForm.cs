using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace ScoreCenterProbe
{
    /// <summary>
    /// Reflection probe for the ScoreCenter settings dialog (no MediaPortal runtime needed):
    /// builds the dialog, checks the competition checklist wiring and the setting value rules.
    /// </summary>
    internal static class ProbeSetupForm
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

        private static Assembly ResolveMediaPortal(object sender, ResolveEventArgs eventArgs)
        {
            string name = new AssemblyName(eventArgs.Name).Name + ".dll";
            string[] folders = { @"C:\Program Files\Team MediaPortal\MediaPortal", @"C:\Program Files\Team MediaPortal\MediaPortal\plugins\Windows" };
            foreach (string folder in folders)
            {
                string candidate = Path.Combine(folder, name);
                if (File.Exists(candidate))
                {
                    return Assembly.LoadFrom(candidate);
                }
            }
            return null;
        }

        private static IEnumerable<Control> All(Control root)
        {
            foreach (Control child in root.Controls)
            {
                yield return child;
                foreach (Control grandChild in All(child))
                {
                    yield return grandChild;
                }
            }
        }

        private static CheckedListBox FindCheckedList(Control root)
        {
            foreach (Control control in All(root))
            {
                if (control is CheckedListBox)
                {
                    return (CheckedListBox)control;
                }
            }
            return null;
        }

        private static Button FindButton(Control root, string text)
        {
            foreach (Control control in All(root))
            {
                Button button = control as Button;
                if (button != null && string.Equals(button.Text, text, StringComparison.OrdinalIgnoreCase))
                {
                    return button;
                }
            }
            return null;
        }

        private static void ClickButton(Button button)
        {
            MethodInfo onClick = typeof(Button).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic);
            onClick.Invoke(button, new object[] { EventArgs.Empty });
        }

        private static int CheckedCount(CheckedListBox list)
        {
            int count = 0;
            for (int index = 0; index < list.Items.Count; index++)
            {
                if (list.GetItemChecked(index))
                {
                    count++;
                }
            }
            return count;
        }

        private static List<string> CheckedShortcuts(CheckedListBox list)
        {
            List<string> shortcuts = new List<string>();
            for (int index = 0; index < list.Items.Count; index++)
            {
                if (!list.GetItemChecked(index))
                {
                    continue;
                }
                FieldInfo field = list.Items[index].GetType().GetField("Shortcut");
                shortcuts.Add((string)field.GetValue(list.Items[index]));
            }
            return shortcuts;
        }

        [STAThread]
        private static int Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            AppDomain.CurrentDomain.AssemblyResolve += ResolveMediaPortal;
            string dll = args.Length > 0 ? args[0] : @"C:\OpenCode\ScoreCenter\dist\ScoreCenter.dll";
            Assembly assembly = Assembly.LoadFrom(dll);
            Type settingsType = assembly.GetType("ScoreCenter.ScoreCenterSettings");
            Type formType = assembly.GetType("ScoreCenter.ScoreCenterSetupForm");
            Console.WriteLine("form type: " + (formType != null ? formType.FullName : "missing"));
            Check(formType != null, "ScoreCenterSetupForm present in the DLL");
            if (formType == null)
            {
                return 1;
            }

            // Setting value rules
            MethodInfo fromSelection = formType.GetMethod("EnabledLeaguesFromSelection", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            Check(fromSelection != null, "EnabledLeaguesFromSelection present");
            if (fromSelection != null)
            {
                List<string> all = (List<string>)assembly.GetType("ScoreCenter.ScoreCenterSettings")
                    .GetMethod("AllShortcuts").Invoke(null, null);
                string allValue = (string)fromSelection.Invoke(null, new object[] { all, "bl1" });
                Check(allValue == "", "all ticked stores empty value (all competitions), got '" + allValue + "'");
                string emptyValue = (string)fromSelection.Invoke(null, new object[] { new List<string>(), "bl1" });
                Check(emptyValue == "bl1", "nothing ticked keeps the running competition, got '" + emptyValue + "'");
                string twoValue = (string)fromSelection.Invoke(null, new object[] { new List<string> { "bl2" }, "bl1" });
                Check(twoValue == "bl1,bl2", "running competition added in canonical order, got '" + twoValue + "'");
                string espnValue = (string)fromSelection.Invoke(null, new object[] { new List<string> { "esp.1" }, "bl1" });
                Check(espnValue == "bl1,esp.1", "openligadb before espn, got '" + espnValue + "'");
            }

            // Dialog default state: all competitions ticked
            object settings = Activator.CreateInstance(settingsType);
            ConstructorInfo constructor = formType.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public, null,
                new[] { settingsType }, null);
            Check(constructor != null, "setup form constructor found");
            if (constructor == null)
            {
                return 1;
            }
            Form form = (Form)constructor.Invoke(new object[] { settings });
            form.CreateControl();
            CheckedListBox list = FindCheckedList(form);
            Check(list != null && list.Items.Count == 36, "checklist has 36 competitions (" + (list != null ? list.Items.Count : -1) + ")");
            ComboBox combo = null;
            foreach (Control control in All(form))
            {
                ComboBox candidate = control as ComboBox;
                if (candidate != null && candidate.Items.Count == 36)
                {
                    combo = candidate;
                }
            }
            Check(combo != null, "competition combo has the same 36 entries");
            if (list != null && combo != null)
            {
                Console.WriteLine("window size: " + form.ClientSize.Width + "x" + form.ClientSize.Height);
                Check(list.Bounds.Bottom <= form.ClientSize.Height && combo.ClientSize.Width > 0, "controls inside the client area");
                Check(CheckedCount(list) == 36, "default: every competition ticked (" + CheckedCount(list) + ")");

                // None / All buttons
                Button noneButton = FindButton(form, "None");
                Button allButton = FindButton(form, "All");
                Check(noneButton != null && allButton != null, "All and None buttons present");
                if (noneButton != null && allButton != null)
                {
                    ClickButton(noneButton);
                    Check(CheckedCount(list) == 0, "None unticks every competition (" + CheckedCount(list) + ")");
                    ClickButton(allButton);
                    Check(CheckedCount(list) == 36, "All ticks every competition (" + CheckedCount(list) + ")");
                }
            }
            form.Dispose();

            // Dialog with a configured list: only those competitions ticked
            object preset = Activator.CreateInstance(settingsType);
            settingsType.GetField("EnabledLeagues").SetValue(preset, "bl1,esp.1");
            Form presetForm = (Form)constructor.Invoke(new object[] { preset });
            presetForm.CreateControl();
            CheckedListBox presetList = FindCheckedList(presetForm);
            List<string> presetChecked = presetList != null ? CheckedShortcuts(presetList) : new List<string>();
            Check(presetChecked.Count == 2 && presetChecked[0] == "bl1" && presetChecked[1] == "esp.1",
                "configured list bl1,esp.1 ticks exactly those two (" + string.Join(",", presetChecked.ToArray()) + ")");
            presetForm.Dispose();

            Console.WriteLine(failures == 0 ? "ALL PASS" : ("FAILURES: " + failures));
            return failures == 0 ? 0 : 1;
        }
    }
}
