using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Threading;

namespace UltraWinBar.Utilities
{
    public class DictionaryManager : IDisposable
    {
        private const string DICT_DEFAULT = "System";
        private const string DICT_EXT = "xaml";

        private const string LANG_DEFAULT = DICT_DEFAULT;
        private const string LANG_FALLBACK = "English";
        private const string LANG_FOLDER = "Languages";
        private const string LANG_EXT = DICT_EXT;

        public const string THEME_DEFAULT = DICT_DEFAULT;
        private const string THEME_FOLDER = "Themes";
        private const string THEME_EXT = DICT_EXT;
        private const string BASE_PATH = "pack://application:,,,/UltraWinBar;component/Assets/Themes/Core/System.xaml";
        private const string LANG_FALLBACK_PATH = "pack://application:,,,/UltraWinBar;component/Assets/Languages/Group01/English.xaml";

        private bool _themeReloadPending;

        public DictionaryManager()
        {
            Settings.Instance.PropertyChanged += Settings_PropertyChanged;
        }

        // One reload per burst: every panel receives the same broadcast.
        public void RequestThemeReload()
        {
            if (_themeReloadPending)
            {
                return;
            }

            _themeReloadPending = true;
            Application.Current.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
            {
                _themeReloadPending = false;
                // The system colors changed: the base reads them, so it is read again.
                SetThemeFromSettings(refreshBase: true);
            }));
        }

        // The base every theme lies on (System.xaml): read once, and again only when the system colors change.
        private static ResourceDictionary baseDictionary;

        // What the chosen theme is made of: its file and the brushes it derives, merged as one dictionary.
        private static ResourceDictionary themeLayer;

        // A theme change puts the new theme together off to the side (the file, the brushes it derives) and merges it in one
        // step; the previous one goes after it. There is no moment with the base alone or with half a theme: a window open at
        // such a moment took the system look (the default frame, colors and templates) for the time it lasted, and the
        // windows were walked six times instead of twice.
        public void SetThemeFromSettings(bool refreshBase = false)
        {
            // The log tells how long each step took, so a slow theme change names its step.
            var timer = System.Diagnostics.Stopwatch.StartNew();
            var steps = new System.Collections.Generic.List<string>();
            void Step(string name)
            {
                steps.Add($"{name} {timer.ElapsedMilliseconds}");
                timer.Restart();
            }
            FlatTheme.LoadResources();
            // Only Modern Glass and its light variant ship: the light one is the main theme. A theme that is no longer
            // there (the classic themes were removed) and, once, the dark Modern Glass of earlier runs go to it.
            if (!Settings.Instance.LightThemeIntroduced)
            {
                Settings.Instance.LightThemeIntroduced = true;
                if (Settings.Instance.Theme == ModernTheme.ThemeName) Settings.Instance.Theme = ModernTheme.LightThemeName;
            }
            if (!GetThemes().Contains(Settings.Instance.Theme))
                Settings.Instance.Theme = ModernTheme.LightThemeName;
            Step("resources");

            var merged = GetMergedDictionaries();
            ResourceDictionary replacedBase = null;
            if (baseDictionary == null || refreshBase)
            {
                var fresh = LoadDictionary(BASE_PATH);
                if (fresh != null)
                {
                    if (baseDictionary != null)
                    {
                        // Under the old base, which keeps serving until the new layer is in.
                        merged.Insert(Math.Max(0, merged.IndexOf(baseDictionary)), fresh);
                        replacedBase = baseDictionary;
                    }
                    else
                    {
                        merged.Add(fresh);
                    }
                    baseDictionary = fresh;
                }
            }
            Step("base");

            if (Settings.Instance.Theme.StartsWith(THEME_DEFAULT))
            {
                SetSystemThemeParams();
            }
            else
            {
                ClearSystemThemeParams();
            }

            Step("font");
            var layer = new ResourceDictionary();
            if (Settings.Instance.Theme != THEME_DEFAULT)
            {
                string path = FindDictionaryPath(Settings.Instance.Theme, THEME_FOLDER, THEME_EXT);
                var theme = path == null ? null : LoadDictionary(path);
                if (theme != null) layer.MergedDictionaries.Add(theme);
            }
            Step("theme");
            var previous = themeLayer;
            var derived = BuildDerivedBrushes(layer, previous);
            layer.MergedDictionaries.Add(derived);
            Step("brushes");

            // The new theme comes in over the previous one, and only then does the previous one go.
            merged.Add(layer);
            themeLayer = layer;
            derivedBrushes = derived;
            if (previous != null) merged.Remove(previous);
            if (replacedBase != null) merged.Remove(replacedBase);
            Step("swap");
            ManagedShell.Common.Logging.ShellLogger.Info($"DictionaryManager: theme {Settings.Instance.Theme} loaded, ms: {string.Join(", ", steps)}");
        }

        // The brushes that the theme derives, in one dictionary that is merged at once (and the previous one goes after it, as the
        // theme's dictionaries do): the windows refresh their references twice, not once for each of about seventy brushes.
        private static ResourceDictionary derivedBrushes;

        // The accent of Modern Glass first (it sets the surfaces the panel's colors come from), then the flat
        // panel's brushes, then the accent on them.
        private static ResourceDictionary BuildDerivedBrushes(ResourceDictionary assembling, ResourceDictionary replaced)
        {
            var staged = new ResourceDictionary();
            ThemeBatch.Begin(staged, assembling, replaced);
            try
            {
                ModernTheme.Apply();
                FlatTheme.Apply();
                ModernTheme.ApplyPanel();
            }
            finally
            {
                ThemeBatch.End();
            }
            return staged;
        }

        // A change of the accent, of the blur or of the density of the panels' glass: only the derived brushes are made again, inside the theme's layer.
        internal static void ApplyDerivedBrushes()
        {
            var staged = BuildDerivedBrushes(themeLayer, null);
            var merged = themeLayer != null ? themeLayer.MergedDictionaries : GetMergedDictionaries();
            merged.Add(staged);
            if (derivedBrushes != null) merged.Remove(derivedBrushes);
            derivedBrushes = staged;
        }

        // Removing a key that was never put there would still make every window refresh its references.
        private static bool systemFontSet;

        private void SetSystemThemeParams()
        {
            Application.Current.Resources["GlobalFontFamily"] = SystemFonts.CaptionFontFamily;
            systemFontSet = true;
        }

        private void ClearSystemThemeParams()
        {
            if (!systemFontSet) return;
            systemFontSet = false;
            Application.Current.Resources.Remove("GlobalFontFamily");
        }

        private static Collection<ResourceDictionary> GetMergedDictionaries()
        {
            return Application.Current.Resources.MergedDictionaries;
        }

        internal static void RemoveThemeDictionaries(Collection<ResourceDictionary> dictionaries)
        {
            foreach (var dictionary in dictionaries.Where(IsThemeDictionary).ToArray())
                dictionaries.Remove(dictionary);
        }

        private static bool IsThemeDictionary(ResourceDictionary item) =>
            item.Source?.ToString().Replace('\\', '/').IndexOf(THEME_FOLDER + "/", StringComparison.OrdinalIgnoreCase) >= 0;

        internal static void RemoveLanguageDictionaries(Collection<ResourceDictionary> dictionaries)
        {
            foreach (var dictionary in dictionaries.Where(IsLanguageDictionary).ToArray())
                dictionaries.Remove(dictionary);
        }

        public void SetLanguageFromSettings()
        {
            // The new language is added before the previous one goes: no moment without the strings (a lookup in that gap
            // left windows with empty labels).
            var previous = GetMergedDictionaries().Where(IsLanguageDictionary).ToArray();
            try
            {
                LoadLanguageFromSettings();
            }
            finally
            {
                foreach (var old in previous) GetMergedDictionaries().Remove(old);
                ManagedShell.Common.Logging.ShellLogger.Info($"DictionaryManager: language {Settings.Instance.Language}: " +
                    $"{string.Join(" | ", GetMergedDictionaries().Where(IsLanguageDictionary).Select(d => Path.GetFileName(d.Source.ToString())))}, " +
                    $"taskbar_tab \"{Application.Current.TryFindResource("taskbar_tab")}\"");
            }
        }

        private static bool IsLanguageDictionary(ResourceDictionary item) =>
            item.Source?.ToString().Replace('\\', '/').IndexOf(LANG_FOLDER + "/", StringComparison.OrdinalIgnoreCase) >= 0;

        private void LoadLanguageFromSettings()
        {
            SetLanguage(LANG_FALLBACK);
            if (Settings.Instance.Language == LANG_DEFAULT)
            {
                var currentUICulture = System.Globalization.CultureInfo.CurrentUICulture;
                string systemLanguageParent = currentUICulture.Parent.NativeName;
                string systemLanguage = currentUICulture.NativeName;
                ManagedShell.Common.Logging.ShellLogger.Info
                    ($"Loading system language (if available): {systemLanguageParent}, {systemLanguage}");
                SetLanguage(systemLanguageParent);
                SetLanguage(systemLanguage);
            }
            else
            {
                SetLanguage(Settings.Instance.Language);
            }
        }

        private void SetLanguage(string language)
        {
            string path = language == LANG_FALLBACK ? LANG_FALLBACK_PATH : FindDictionaryPath(language, LANG_FOLDER, LANG_EXT);
            if (path == null) return;
            var loaded = LoadDictionary(path);
            if (loaded != null) GetMergedDictionaries().Add(loaded);
        }

        // The file of a dictionary: built in, installed in the AppData directory, or a custom one beside the executable.
        private static string FindDictionaryPath(string dictionary, string dictFolder, string dictExtension)
        {
            string path = Path.ChangeExtension(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dictFolder, dictionary), dictExtension);
            if (File.Exists(path)) return path;

            path = Path.ChangeExtension(dictFolder.InLocalAppData(dictionary), dictExtension);
            if (File.Exists(path)) return path;

            path = Path.ChangeExtension(Path.Combine(Path.GetDirectoryName(ExePath.GetExecutablePath()), dictFolder, dictionary), dictExtension);
            return File.Exists(path) ? path : null;
        }

        private static ResourceDictionary LoadDictionary(string path)
        {
            try
            {
                return new ResourceDictionary { Source = new Uri(path, UriKind.RelativeOrAbsolute) };
            }
            catch (Exception e)
            {
                ManagedShell.Common.Logging.ShellLogger.Error($"Error loading dictionaries: {e.Message} {e.InnerException?.Message}");
                return null;
            }
        }

        public string GetThemeInstallDir()
        {
            return THEME_FOLDER.InLocalAppData();
        }

        // The themes to choose from: the files, not the base dictionary they are all laid over.
        public List<string> GetThemes()
        {
            List<string> themes = GetDictionaries(THEME_DEFAULT, THEME_FOLDER, THEME_EXT);
            themes.Remove(THEME_DEFAULT);
            return themes;
        }

        public List<string> GetLanguages()
        {
            List<string> languages = new List<string> { LANG_DEFAULT };
            languages.AddRange(GetDictionaries(LANG_FALLBACK, LANG_FOLDER, LANG_EXT));
            return languages;
        }

        private List<string> GetDictionaries(string dictDefault, string dictFolder, string dictExtension)
        {
            List<string> dictionaries = new List<string> { dictDefault };

            // Built-in dictionaries
            dictionaries.AddFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dictFolder), dictExtension);

            // Installed AppData dictionaries
            dictionaries.AddFrom(dictFolder.InLocalAppData(), dictExtension);

            // Same-folder dictionaries
            // Because UltraWinBar is published as a single-file app, it gets extracted to a temp directory, so custom dictionaries won't be there.
            // Get the executable path to find the custom dictionaries directory when not a debug build.
            dictionaries.AddFrom(Path.Combine(Path.GetDirectoryName(ExePath.GetExecutablePath()), dictFolder), dictExtension, true);

            return dictionaries;
        }

        private void Settings_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Settings.Language))
            {
                SetLanguageFromSettings();
            }
            if (e.PropertyName == nameof(Settings.Theme))
            {
                SetThemeFromSettings();
            }
            if (e.PropertyName == nameof(Settings.AccentColor) || e.PropertyName == nameof(Settings.AllowBlurBehind) ||
                e.PropertyName == nameof(Settings.PanelGlassTransparency))
            {
                ApplyDerivedBrushes();
            }
        }

        public void Dispose()
        {
            Settings.Instance.PropertyChanged -= Settings_PropertyChanged;
        }
    }
}
