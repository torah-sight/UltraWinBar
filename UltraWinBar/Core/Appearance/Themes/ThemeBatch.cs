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

        // The theme that is being put together and is not in the application's resources yet, and the one it replaces.
        [ThreadStatic]
        private static ResourceDictionary assembling;

        [ThreadStatic]
        private static ResourceDictionary replaced;

        /// <summary>Where the derived brushes are put.</summary>
        internal static ResourceDictionary Target => staged ?? Application.Current.Resources;

        /// <summary>
        /// Opens a batch. A theme change gives the layer it is putting together (what the theme derives is read from it) and
        /// the layer it replaces (which is still in the application's resources, but is not the new theme's to read).
        /// </summary>
        internal static void Begin(ResourceDictionary dictionary, ResourceDictionary assemblingLayer = null, ResourceDictionary replacedLayer = null)
        {
            staged = dictionary;
            assembling = assemblingLayer;
            replaced = replacedLayer;
        }

        internal static void End()
        {
            staged = null;
            assembling = null;
            replaced = null;
        }

        /// <summary>
        /// A resource as the theme sees it: what the batch has put so far, then the theme being put together, then what the
        /// application has (leaving out the theme that is going).
        /// </summary>
        internal static object Find(object key)
        {
            if (staged != null && staged.Contains(key)) return staged[key];
            if (assembling != null && assembling[key] is { } own) return own;
            object found = Application.Current.TryFindResource(key);
            if (found != null && replaced != null && ReferenceEquals(found, replaced[key])) return null;
            return found;
        }
    }
}
