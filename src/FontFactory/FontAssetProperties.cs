using System;
using System.ComponentModel;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace WKLocalizationLoader.FontFactory
{
    public class FontAssetProperties
    {
        [JsonProperty]
        public string FileName;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(FontLoadingMethod.FromCacheOrFile)]
        public FontLoadingMethod LoadingMethod;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(null)]
        public string FontName;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue("1.1.0")]
        public string FontVersion;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(1f)]
        public float Scale;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(0f)]
        public float AscentLineOffset;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(0f)]
        public float DescentLineOffset;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(0f)]
        public float LineHeightOffset;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(64f)]
        public float PointSize;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(1024)]
        public int AtlasWidth;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(1024)]
        public int AtlasHeight;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(5)]
        public int AtlasPadding;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(false)]
        public bool SingleAtlas;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(GlyphLoadFlags.LOAD_DEFAULT)]
        public GlyphLoadFlags FontGlyphLoadFlags;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(FilterMode.Point)]
        public FilterMode AtlasTextureFilterMode;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(GlyphPackingMode.BestShortSideFit)]
        public GlyphPackingMode AtlasGlyphPackingMode;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(GlyphRenderMode.SDFAA)]
        public GlyphRenderMode AtlasRenderMode;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(null)]
        public string ShaderName;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(null)]
        public string CharactersToRender;

        public string GetFontAssetHashString(int length = 6) =>
            HashCalculator.GetHashString(this, length);

        public string GetFontAssetTemplateHashString(int length = 6)
        {
            var data = (
                FileName,
                LoadingMethod,
                PointSize,
                AtlasWidth,
                AtlasHeight,
                AtlasPadding,
                SingleAtlas,
                FontGlyphLoadFlags,
                AtlasTextureFilterMode,
                AtlasGlyphPackingMode,
                AtlasRenderMode,
                CharactersToRender
            );
            return HashCalculator.GetHashString(data, length);
        }
    }
}

