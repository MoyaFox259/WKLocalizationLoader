using System;
using System.ComponentModel;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace WKLocalizationLoader.FontFactory
{
    public class FontProperties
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
        [DefaultValue(0f)]
        public float VerticalOffset;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(12f)]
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
        [DefaultValue(GlyphLoadFlags.LOAD_DEFAULT)]
        public GlyphLoadFlags FontGlyphLoadFlags;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(FilterMode.Point)]
        public FilterMode AtlasTextureFilterMode;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(GlyphPackingMode.BestShortSideFit)]
        public GlyphPackingMode AtlasGlyphPackingMode;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(GlyphRenderMode.RASTER_HINTED)]
        public GlyphRenderMode AtlasRenderMode;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(null)]
        public string ShaderName;

        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        [DefaultValue(null)]
        public string CharactersToRender;

        public string GetFontHashString(int length = 6) =>
            HashCalculator.GetHashString(this, length);

        public string GetFontTemplateHashString(int length = 6)
        {
            var data = (
                FileName,
                LoadingMethod,
                PointSize,
                AtlasWidth,
                AtlasHeight,
                AtlasPadding,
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

