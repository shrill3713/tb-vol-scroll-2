using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace tb_vol_scroll.Classes
{
    // All catalogs are embedded in the executable, including in portable builds.
    // English source strings are keys and are also the last-resort fallback.
    internal static partial class Localization
    {
        public static readonly string[] LanguageCodes = { "en", "zh-CN", "zh-TW", "ja", "ko", "ru" };
        public static readonly string[] LanguageNames =
        {
            "English", "简体中文", "繁體中文", "日本語", "한국어", "Русский"
        };

        private static readonly Dictionary<string, Dictionary<string, string>> catalogs = LoadCatalogs();
        private static string language = "en";
        static partial void RefreshControls();

        public static string Language { get { return language; } }

        private static Dictionary<string, Dictionary<string, string>> LoadCatalogs()
        {
            var result = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            foreach (string code in LanguageCodes)
            {
                using (var stream = typeof(Localization).Assembly.GetManifestResourceStream(
                    "tb_vol_scroll.Localization." + code + ".xml"))
                {
                    if (stream == null) continue;
                    result[code] = XDocument.Load(stream).Root.Elements("string")
                        .ToDictionary(item => (string)item.Attribute("key"), item => item.Value);
                }
            }
            return result;
        }

        public static string NormalizeLanguage(string code)
        {
            return LanguageCodes.FirstOrDefault(item =>
                string.Equals(item, code, StringComparison.OrdinalIgnoreCase)) ?? "en";
        }

        public static void SetLanguage(string code)
        {
            language = NormalizeLanguage(code);
            RefreshControls();
        }

        public static string Get(string english)
        {
            Dictionary<string, string> catalog;
            string value;
            if (catalogs.TryGetValue(language, out catalog) &&
                catalog.TryGetValue(english, out value) && !string.IsNullOrWhiteSpace(value))
                return value;
            if (catalogs.TryGetValue("en", out catalog) &&
                catalog.TryGetValue(english, out value) && !string.IsNullOrWhiteSpace(value))
                return value;
            return english;
        }

        public static string Format(string english, params object[] args)
        {
            return string.Format(Get(english), args);
        }

    }
}
