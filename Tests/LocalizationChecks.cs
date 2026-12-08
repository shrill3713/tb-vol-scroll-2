using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using tb_vol_scroll.Classes.Handlers;
using System.Xml.Linq;
using tb_vol_scroll.Classes;

internal static class LocalizationChecks
{
    private static int checks;

    private static void Check(bool condition, string description)
    {
        if (!condition) throw new Exception(description);
        checks++;
    }

    private static Dictionary<string, string> ReadCatalog(string code)
    {
        using (var stream = typeof(Localization).Assembly.GetManifestResourceStream(
            "tb_vol_scroll.Localization." + code + ".xml"))
        {
            Check(stream != null, "Embedded catalog missing: " + code);
            var entries = XDocument.Load(stream).Root.Elements("string").ToList();
            Check(entries.Select(item => (string)item.Attribute("key")).Distinct().Count() == entries.Count,
                "Duplicate keys: " + code);
            return entries.ToDictionary(item => (string)item.Attribute("key"), item => item.Value);
        }
    }

    public static void Main()
    {
        var english = ReadCatalog("en");
        string[] expectedApply = { "Apply", "应用", "套用", "適用", "적용", "Применить" };
        for (int index = 0; index < Localization.LanguageCodes.Length; index++)
        {
            string code = Localization.LanguageCodes[index];
            var catalog = ReadCatalog(code);
            Check(english.Keys.OrderBy(key => key).SequenceEqual(catalog.Keys.OrderBy(key => key)),
                "Incomplete catalog: " + code);
            Localization.SetLanguage(code);
            Check(Localization.Get("Apply") == expectedApply[index], "Wrong language: " + code);
            foreach (var entry in catalog)
            {
                Check(!string.IsNullOrWhiteSpace(entry.Value), "Empty translation: " + code + ": " + entry.Key);
                Check(Localization.Get(entry.Key) == entry.Value, "Lookup failed: " + code + ": " + entry.Key);
                Func<string, string> placeholders = text => string.Join(",", Regex.Matches(text, @"\{(\d+)(?:[^{}]*)\}")
                    .Cast<Match>().Select(match => match.Groups[1].Value).OrderBy(value => value));
                Check(placeholders(entry.Key) == placeholders(entry.Value), "Placeholder mismatch: " + code + ": " + entry.Key);
                string.Format(entry.Value, Enumerable.Range(0, 20).Select(value => (object)value).ToArray());
            }

        }

        Localization.SetLanguage("ZH-tw");
        Check(Localization.Language == "zh-TW", "Language codes should be case insensitive");
        foreach (string code in new[] { "fr", "", null })
        {
            Localization.SetLanguage(code);
            Check(Localization.Language == "en" && Localization.Get("Apply") == "Apply", "Unsupported language fallback");
        }

        Localization.SetLanguage("ru");
        Check(Localization.Get("Future untranslated string") == "Future untranslated string", "Unknown string fallback");
        // Simulate a translator omitting an entry or leaving it blank.
        var catalogs = (Dictionary<string, Dictionary<string, string>>)typeof(Localization)
            .GetField("catalogs", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
        string original = catalogs["ru"]["Apply"];
        catalogs["ru"].Remove("Apply");
        Check(Localization.Get("Apply") == "Apply", "Missing translation must fall back to English");
        catalogs["ru"]["Apply"] = " ";
        Check(Localization.Get("Apply") == "Apply", "Blank translation must fall back to English");
        catalogs["ru"]["Apply"] = original;
        var current = new Version(4, 2, 0, 0);
        Func<string, UpdateCheckResult> release = tag => UpdateHandler.ParseRelease(
            "{\"tag_name\":\"" + tag + "\",\"draft\":false,\"prerelease\":false}", current);
        Check(release("v4.2.0").Status == UpdateStatus.Current, "Equal versions");
        Check(release("4.1.9").Status == UpdateStatus.Current, "Older release must not downgrade");
        Check(release("v4.10.0").Status == UpdateStatus.Available, "Numeric version ordering");
        Check(release("v4.2.1").Status == UpdateStatus.Available, "Patch version ordering");
        Check(release("v4.3.0-rc.1").Status == UpdateStatus.Failed, "Exclude prerelease tags");
        Check(UpdateHandler.ParseRelease("{}", current).Status == UpdateStatus.Failed, "Missing fields");
        Check(UpdateHandler.ParseRelease("invalid", current).Status == UpdateStatus.Failed, "Malformed response");
        Check(UpdateHandler.ParseRelease("{\"tag_name\":\"v9.0.0\",\"draft\":false,\"prerelease\":true}", current).Status == UpdateStatus.Failed, "Exclude prerelease flag");
        Check(DeviceNavigation.NextIndex(0, 0, true) == -1, "No devices");
        Check(DeviceNavigation.NextIndex(-1, 2, true) == -1, "Missing default device");
        Check(DeviceNavigation.NextIndex(0, 1, true) == -1, "Single device forward boundary");
        Check(DeviceNavigation.NextIndex(0, 1, false) == -1, "Single device backward boundary");
        Check(DeviceNavigation.NextIndex(1, 2, true) == -1, "Last device forward boundary");
        Check(DeviceNavigation.NextIndex(0, 2, false) == -1, "First device backward boundary");
        Check(DeviceNavigation.NextIndex(0, 2, true) == 1, "Next device");
        Check(DeviceNavigation.NextIndex(1, 2, false) == 0, "Previous device");
        Console.WriteLine("Passed " + checks + " localization, update, and device navigation checks.");
    }
}
