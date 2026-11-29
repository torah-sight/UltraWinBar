using System;
using System.Windows;

namespace UltraWinBar.Utilities
{
    /// <summary>
    /// The brushes a theme derives (the accent's layers, the panel's fills) are collected in a dictionary of their own and merged
    /// into the application's resources once, instead of key by key: every key put into the application's resources makes WPF
    /// walk all its windows to refresh what refers to the key, and a theme change put about seventy of them one after another.
    /// While a batch is open, <see cref="Target"/> is that dictionary; outside one it is the application's resources.
    /// </summary>
    internal static class ThemeBatch
    {
        [ThreadStatic]
        private static ResourceDictionary staged;

        /// <summary>Where the derived brushes are put.</summary>
        internal static ResourceDictionary Target => staged ?? Application.Current.Resources;

        internal static void Begin(ResourceDictionary dictionary) => staged = dictionary;

        internal static void End() => staged = null;

        /// <summary>A resource as the theme sees it: what the batch has put so far, then what the application has.</summary>
        internal static object Find(object key) =>
            staged != null && staged.Contains(key) ? staged[key] : Application.Current.TryFindResource(key);
    }
}
