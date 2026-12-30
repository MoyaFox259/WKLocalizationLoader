using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BepInEx;
using BepInEx.Logging;
using UnityEngine;
using TMPro;
using WKLocalizationLoader.FontFactory;

namespace WKLocalizationLoader
{
    public static class CacheManager
    {
        private static Dictionary<string, Font> _fontCache;
        private static Dictionary<string, FontTemplate> _fontTemplateCache;
        private static Dictionary<string, TMP_FontAsset> _fontAssetCache;
        private static Dictionary<string, FontAssetTemplate>
            _fontAssetTemplateCache;
        private static Dictionary<(string, RegexOptions), Regex> _regexCache;
        private static Dictionary<string, TextAsset> _textAssetCache;

        public static void Initialize()
        {
            _fontCache = new Dictionary<string, Font>();
            _fontTemplateCache = new Dictionary<string, FontTemplate>();
            _fontAssetCache = new Dictionary<string, TMP_FontAsset>();
            _fontAssetTemplateCache =
                new Dictionary<string, FontAssetTemplate>();
        }

        public static void RegisterFont(string hash, Font font) =>
            RegisterEntry<Font>(ref _fontCache, hash, font);

        public static Font GetFont(string hash) =>
            GetEntry<Font>(_fontCache, hash);

        public static void RegisterFontTemplate(
            string hash,
            FontTemplate fontTemplate
        )
        => RegisterEntry<FontTemplate>(
            ref _fontTemplateCache,
            hash,
            fontTemplate
        );

        public static FontTemplate GetFontTemplate(string hash) =>
            GetEntry<FontTemplate>(_fontTemplateCache, hash);

        public static void RegisterFontAsset(
            string hash,
            TMP_FontAsset fontAsset
        )
        => RegisterEntry<TMP_FontAsset>(ref _fontAssetCache, hash, fontAsset);

        public static TMP_FontAsset GetFontAsset(string hash) =>
            GetEntry<TMP_FontAsset>(_fontAssetCache, hash);

        public static void RegisterFontAssetTemplate(
            string hash,
            FontAssetTemplate fontAssetTemplate
        )
        => RegisterEntry<FontAssetTemplate>(
            ref _fontAssetTemplateCache,
            hash,
            fontAssetTemplate
        );

        public static FontAssetTemplate GetFontAssetTemplate(string hash) =>
            GetEntry<FontAssetTemplate>(_fontAssetTemplateCache, hash);

        public static Regex GetOrCreateRegex(
            string pattern,
            RegexOptions regexOptions = RegexOptions.None
        )
        {
            _regexCache ??= new Dictionary<(string, RegexOptions), Regex>();
            var key = (pattern, regexOptions);
            Regex regex = null;
            if (_regexCache.TryGetValue(key, out regex) && regex != null)
            {
                return regex;
            }
            regex = new Regex(pattern, regexOptions);
            _regexCache[key] = regex;
            return regex;
        }

        public static TextAsset GetOrCreateTextAsset(string text)
        {
            _textAssetCache ??= new Dictionary<string, TextAsset>();
            TextAsset textAsset = null;
            if (
                _textAssetCache.TryGetValue(text, out textAsset)
                && textAsset != null
            )
            {
                return textAsset;
            }
            textAsset = new TextAsset(text);
            _textAssetCache[text] = textAsset;
            return textAsset;
        }

        public static void RegisterEntry<TEntry>(
            ref Dictionary<string, TEntry> lookup,
            string hash,
            TEntry entry
        )
        {
            lookup ??= new Dictionary<string, TEntry>();
            if (string.IsNullOrWhiteSpace(hash) || entry is null) return;
            lookup[hash] = entry;
        }

        public static TEntry GetEntry<TEntry>(
            Dictionary<string, TEntry> lookup,
            string hash
        )
        {
            if (
                !string.IsNullOrWhiteSpace(hash)
                && lookup != null
                && lookup.TryGetValue(hash, out TEntry entry)
            )
            {
                return entry;
            }
            return default(TEntry);
        }
    }
}

