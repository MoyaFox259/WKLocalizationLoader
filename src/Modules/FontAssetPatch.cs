using System;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using HarmonyLib;
using UnityEngine;
using TMPro;
using WKLocalizationLoader.FontFactory;

namespace WKLocalizationLoader.Modules
{
    [CrossGameVersionCompatible]
    // [HarmonyPriority(Priority.HigherThanNormal)]
    // [HarmonyPatch]
    public class FontAssetPatch
        : ModuleBase<FontAssetPatch>, IScriptableObjectPatch
    {
        [JsonProperty]
        public static FontAssetPatchSettings ModuleSettings;
        [JsonProperty]
        public static Dictionary<string, List<FontAssetProperties>>
            CustomFontAssets;
        [JsonProperty]
        public static string DefaultCharactersToRender;

        [JsonIgnore]
        public static ValueCollection<string, TMP_FontAsset>
            FallbackFontAssets = new ValueCollection<string, TMP_FontAsset>();

        [OnDeserialized]
        private void OnDeserialized(StreamingContext _)
        {
            if (!IsEnabled || CustomFontAssets is null) return;
            foreach (var item in CustomFontAssets)
            {
                foreach (var fontAssetProperties in item.Value)
                {
                    var fontAsset = LoadFontAsset(fontAssetProperties);
                    if (fontAsset is null) continue;
                    RegisterFallbackFontAsset(item.Key, fontAsset);
                }
            }
        }

        public static void PatchScriptableObjects()
        {
            if (!IsEnabled) return;
            var fontAssets = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
            if (fontAssets is null || fontAssets.Length == 0) return;
            Array.ForEach(fontAssets, i => PatchFontAsset(i));
        }

        public static void PatchFontAsset(TMP_FontAsset fontAsset)
        {
            if (fontAsset is null) return;
            AddFallbackFontAssets(fontAsset);
        }

        public static void AddFallbackFontAssets(TMP_FontAsset fontAsset)
        {
            if (
                TryGetFallbackFontAssets(
                    fontAsset?.name,
                    out List<TMP_FontAsset> fallbackFontAssets
                )
            )
            {
                if (ModuleSettings.HighFallbackPriority)
                {
                    fontAsset.fallbackFontAssetTable = fallbackFontAssets
                        .Union(fontAsset.fallbackFontAssetTable)
                        .ToList();
                    return;
                }
                fontAsset.fallbackFontAssetTable = fontAsset
                    .fallbackFontAssetTable
                    .Union(fallbackFontAssets)
                    .ToList();
            }
        }

        // [HarmonyPostfix]
        // [HarmonyPatch(
        //     typeof(TextMeshPro),
        //     nameof(TextMeshPro.Awake)
        // )]
        // public static void Postfix_TextMeshPro_Awake(TextMeshPro __instance)
        // {
        //     if (!IsEnabled) return;
        //     AddFallbackFontAssets(__instance);
        // }
        //
        // [HarmonyPostfix]
        // [HarmonyPatch(
        //     typeof(TextMeshProUGUI),
        //     nameof(TextMeshProUGUI.Awake)
        // )]
        // public static void Postfix_TextMeshProUGUI_Awake(
        //     TextMeshPro __instance
        // )
        // {
        //     if (!IsEnabled) return;
        //     AddFallbackFontAssets(__instance);
        // }
        //
        // public static void AddFallbackFontAssets(TMP_Text tmpText)
        // {
        // }

        public static TMP_FontAsset LoadFontAsset(
            FontAssetProperties fontAssetProperties
        )
        {
            if (fontAssetProperties is null) return null;
            TMP_FontAsset fontAsset = null;
            fontAssetProperties.CharactersToRender ??=
                DefaultCharactersToRender;
            fontAssetProperties.FontName ??=
                "FallbackFontAsset - " + fontAssetProperties.FileName;
            var fontAssetHash = fontAssetProperties.GetFontAssetHashString();
            var fontAssetTemplateHash = "";
            var loadingMethod = fontAssetProperties.LoadingMethod;
            var registerFontAssetCache = false;
            var registerFontAssetTemplateCache = false;
            var writeFontAssetDiskCache = false;
            var makeAtlasesNonReadable = false;
            LoadFromCache();
            if (fontAsset != null) return Finish();
            LoadFromTemplate();
            if (fontAsset != null) return Finish();
            switch (loadingMethod)
            {
                case FontLoadingMethod.FromCacheOrFile:
                    LoadFromDiskCacheOrFile();
                    break;
                case FontLoadingMethod.FromFile:
                    LoadFromFile();
                    break;
                case FontLoadingMethod.FromCache:
                    LoadFromDiskCache();
                    break;
                case FontLoadingMethod.FromOS:
                    LoadFromOS();
                    break;
                default:
                    break;
            };
            return Finish();
            void LoadFromCache()
            {
                fontAsset = CacheManager.GetFontAsset(fontAssetHash);
                registerFontAssetCache = fontAsset is null;
            }
            void LoadFromTemplate()
            {
                if (loadingMethod == FontLoadingMethod.FromOS) return;
                fontAssetTemplateHash = fontAssetProperties
                    .GetFontAssetTemplateHashString();
                fontAsset = CacheManager
                    .GetFontAssetTemplate(fontAssetTemplateHash)
                    ?.CreateFontAssetVariant(fontAssetProperties);
                registerFontAssetTemplateCache = fontAsset is null;
            }
            void LoadFromDiskCacheOrFile()
            {
                LoadFromDiskCache();
                if (fontAsset != null) return;
                LoadFromFile();
                writeFontAssetDiskCache =
                    ModuleSettings.SaveFontAssetCacheOnDisk;
            }
            void LoadFromFile()
            {
                fontAsset = ResourceManager
                    .LoadFontAssetFromFile(fontAssetProperties);
                makeAtlasesNonReadable = true;
            }
            void LoadFromDiskCache()
            {
                fontAsset = ResourceManager
                    .LoadFontAssetFromDiskCache(fontAssetHash);
                makeAtlasesNonReadable = true;
            }
            void LoadFromOS()
            {
                fontAsset = ResourceManager
                    .LoadFontAssetFromOS(fontAssetProperties);
            }
            void MakeAtlasNonReadable(Texture2D atlas)
            {
                if (atlas is null || !atlas.isReadable) return;
                atlas.Apply(false, makeNoLongerReadable: true);
            }
            TMP_FontAsset Finish()
            {
                if (fontAsset is null) return null;
                if (registerFontAssetCache)
                {
                    CacheManager.RegisterFontAsset(fontAssetHash, fontAsset);
                }
                if (registerFontAssetTemplateCache)
                {
                    CacheManager.RegisterFontAssetTemplate(
                        fontAssetTemplateHash,
                        new FontAssetTemplate(fontAsset, fontAssetProperties)
                    );
                }
                if (writeFontAssetDiskCache)
                {
                    ResourceManager.WriteFontAssetDiskCache(
                        fontAssetHash,
                        fontAsset
                    );
                }
                if (makeAtlasesNonReadable)
                {
                    Array.ForEach(
                        fontAsset.atlasTextures,
                        a => MakeAtlasNonReadable(a)
                    );
                }
                return fontAsset;
            }
        }

        public static void RegisterFallbackFontAsset(
            string targetFontAssetName,
            TMP_FontAsset fallbackFontAsset
        )
        => FallbackFontAssets?.Add(targetFontAssetName, fallbackFontAsset);

        public static bool TryGetFallbackFontAssets(
            string targetFontAssetName,
            out List<TMP_FontAsset> fallbackFontAssets
        )
        {
            if (
                FallbackFontAssets != null
                && FallbackFontAssets.TryGetValues(
                    targetFontAssetName,
                    out fallbackFontAssets
                )
            )
            {
                return true;
            }
            fallbackFontAssets = null;
            return false;
        }
    }
}

