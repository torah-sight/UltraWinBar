using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;

namespace UltraWinBar.Utilities
{
    /// <summary>
    /// The names of the places time zones are named after, in the language of the program: "Иерусалим" for Asia/Jerusalem,
    /// "ניו יורק" for America/New_York. A language that has no names here (English, and the languages not yet done) shows the
    /// place as the identifier spells it (see <see cref="ZoneClock.ShortName"/>).
    /// </summary>
    public static class ZoneNames
    {
        private sealed class LanguageNames
        {
            public string Locale { get; set; }
            public string Language { get; set; }
            public Dictionary<string, string> Zones { get; set; }
        }

        private static readonly LanguageNames[] languages = Load();

        private static LanguageNames[] Load()
        {
            using var data = typeof(ZoneNames).Assembly.GetManifestResourceStream("UltraWinBar.Resources.ZoneNames.json");
            return JsonSerializer.Deserialize<LanguageNames[]>(data);
        }

        /// <summary>The languages that have the names.</summary>
        public static IReadOnlyList<string> SupportedLanguages => languages.Select(item => item.Language).ToArray();

        /// <summary>
        /// The name of the place of a zone in the language (the name of its file, as the settings keep it, or "System" for the language
        /// of Windows); null when the language has no names or the zone has none.
        /// </summary>
        public static string Of(string id, string language, CultureInfo systemCulture = null)
        {
            if (string.IsNullOrEmpty(id)) return null;
            LanguageNames names = Resolve(language, systemCulture);
            return names != null && names.Zones.TryGetValue(id, out string name) ? name : null;
        }

        private static LanguageNames Resolve(string language, CultureInfo systemCulture)
        {
            LanguageNames found = languages.FirstOrDefault(item => item.Language == language || item.Locale == language);
            if (found != null || !string.Equals(language, "System", StringComparison.Ordinal)) return found;
            CultureInfo culture = systemCulture ?? CultureInfo.CurrentUICulture;
            while (found == null && culture != CultureInfo.InvariantCulture)
            {
                found = languages.FirstOrDefault(item => item.Locale.Equals(culture.Name, StringComparison.OrdinalIgnoreCase) ||
                                                         item.Locale.Equals(culture.TwoLetterISOLanguageName, StringComparison.OrdinalIgnoreCase));
                culture = culture.Parent;
            }
            return found;
        }
    }
}
