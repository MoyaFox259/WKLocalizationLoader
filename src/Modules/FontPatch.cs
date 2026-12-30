using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using WKLocalizationLoader.FontFactory;

namespace WKLocalizationLoader.Modules
{
    [CrossGameVersionCompatible]
    [HarmonyPriority(Priority.HigherThanNormal)]
    [HarmonyPatch]
    public class FontPatch : ModuleBase<FontPatch>
    {
        [JsonProperty]
        public static FontPatchSettings ModuleSettings;
        [JsonProperty]
        public static Dictionary<string, FontProperties> CustomFonts;
        [JsonProperty]
        public static string DefaultCharactersToRender;

        [JsonIgnore]
        public static Dictionary<string, Font> SubstituteFonts =
            new Dictionary<string, Font>();

        [OnDeserialized]
        private void OnDeserialized(StreamingContext _)
        {
            if (!IsEnabled || CustomFonts is null) return;
            foreach (var item in CustomFonts)
            {
                var font = LoadFont(item.Value);
                if (font is null) continue;
                RegisterSubstituteFont(item.Key, font);
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(
            typeof(Text),
            nameof(Text.OnEnable)
        )]
        public static void Postfix_Text_OnEnable(Text __instance)
        {
            if (!IsEnabled) return;
            ReplaceFont(__instance);
        }

        public static void ReplaceFont(Text text)
        {
            var targetFontName = text.font?.name;
            if (TryGetSubstituteFont(targetFontName, out Font substituteFont))
            {
                text.font = substituteFont;
            }
        }

        public static Font LoadFont(FontProperties fontProperties)
        {
            if (fontProperties is null) return null;
            Font font = null;
            fontProperties.CharactersToRender ??= DefaultCharactersToRender;
            fontProperties.FontName ??=
                "SubstituteFont - " + fontProperties.FileName;
            var fontHash = fontProperties.GetFontHashString();
            var fontTemplateHash = "";
            var loadingMethod = fontProperties.LoadingMethod;
            var registerFontCache = false;
            var registerFontTemplateCache = false;
            var writeFontDiskCache = false;
            var makeAtlasNonReadable = false;
            LoadFromCache();
            if (font != null) return Finish();
            LoadFromTemplate();
            if (font != null) return Finish();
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
                font = CacheManager.GetFont(fontHash);
                registerFontCache = font is null;
            }
            void LoadFromTemplate()
            {
                if (loadingMethod == FontLoadingMethod.FromOS) return;
                fontTemplateHash = fontProperties.GetFontTemplateHashString();
                font = CacheManager
                    .GetFontTemplate(fontTemplateHash)
                    ?.CreateFontVariant(fontProperties);
                registerFontTemplateCache = font is null;
            }
            void LoadFromDiskCacheOrFile()
            {
                LoadFromDiskCache();
                if (font != null) return;
                LoadFromFile();
                writeFontDiskCache = ModuleSettings.SaveFontCacheOnDisk;
            }
            void LoadFromFile()
            {
                font = ResourceManager.LoadFontFromFile(fontProperties);
                makeAtlasNonReadable = true;
            }
            void LoadFromDiskCache()
            {
                font = ResourceManager.LoadFontFromDiskCache(fontHash);
                makeAtlasNonReadable = true;
            }
            void LoadFromOS()
            {
                font = ResourceManager.LoadFontFromOS(fontProperties);
            }
            void MakeAtlasNonReadable(Texture2D atlas)
            {
                if (atlas is null || !atlas.isReadable) return;
                atlas.Apply(false, makeNoLongerReadable: true);
            }
            Font Finish()
            {
                if (font is null) return null;
                if (registerFontCache)
                {
                    CacheManager.RegisterFont(fontHash, font);
                }
                if (registerFontTemplateCache)
                {
                    CacheManager.RegisterFontTemplate(
                        fontTemplateHash,
                        new FontTemplate(font, fontProperties)
                    );
                }
                if (writeFontDiskCache)
                {
                    ResourceManager.WriteFontDiskCache(fontHash, font);
                }
                if (makeAtlasNonReadable)
                {
                    var atlas = font.material.mainTexture as Texture2D;
                    MakeAtlasNonReadable(atlas);
                }
                return font;
            }
        }

        public static void RegisterSubstituteFont(
            string targetFontName,
            Font substituteFont
        )
        {
            SubstituteFonts ??= new Dictionary<string, Font>();
            if (targetFontName is null || substituteFont is null) return;
            SubstituteFonts[targetFontName] = substituteFont;
        }

        public static bool TryGetSubstituteFont(
            string targetFontName,
            out Font substituteFont
        )
        {
            if (
                targetFontName is null
                || SubstituteFonts is null
                || !SubstituteFonts.TryGetValue(
                    targetFontName,
                    out substituteFont
                )
                || substituteFont is null
            )
            {
                substituteFont = null;
                return false;
            }
            return true;
        }
    }
}

