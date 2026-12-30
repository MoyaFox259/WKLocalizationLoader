using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using BepInEx;
using BepInEx.Logging;
using UnityEngine;
using TMPro;
using WKLocalizationLoader.FontFactory;

namespace WKLocalizationLoader
{
    public static class ResourceManager
    {
        private static JsonSerializerSettings _jsonSerializerSettings;
        private static ManualLogSource _logger => Plugin.Logger;

        public static void Initialize()
        {
            _jsonSerializerSettings = new JsonSerializerSettings()
            {
                ContractResolver = new DefaultContractResolver()
                {
                    NamingStrategy = new DefaultNamingStrategy()
                },
                Formatting = Formatting.Indented,
                TypeNameHandling = TypeNameHandling.None,
                NullValueHandling = NullValueHandling.Ignore,
                MissingMemberHandling = MissingMemberHandling.Ignore,
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
            };
        }

        public static Font LoadFontFromFile(FontProperties fontProperties)
        {
            if (
                !FileManager.TryGetFontFilePath(
                    fontProperties?.FileName,
                    out string filePath
                )
            )
            {
                return null;
            }
            try
            {
                return FontBuilder.CreateFont(
                    filePath,
                    fontProperties.FontName,
                    fontProperties.CharactersToRender,
                    fontProperties.PointSize,
                    fontProperties.VerticalOffset,
                    fontProperties.AtlasWidth,
                    fontProperties.AtlasHeight,
                    fontProperties.AtlasPadding,
                    fontProperties.ShaderName,
                    fontProperties.FontGlyphLoadFlags,
                    fontProperties.AtlasTextureFilterMode,
                    fontProperties.AtlasGlyphPackingMode,
                    fontProperties.AtlasRenderMode,
                    _logger
                );
            }
            catch (Exception e)
            {
                _logger?.LogError(
                    "An error occurred while creating Font from "
                    + $"\"{filePath}\"."
                );
                _logger?.LogError(e.Message);
                return null;
            }
        }

        public static Font LoadFontFromDiskCache(string hash)
        {
            if (
                string.IsNullOrWhiteSpace(hash)
                || _jsonSerializerSettings is null
                || !FileManager.TryGetFontCachePaths(
                    hash,
                    out string cacheDataPath,
                    out string atlasPath
                )
            )
            {
                return null;
            }
            try
            {
                return FontBuilder.CreateFontFromDiskCache(
                    cacheDataPath,
                    atlasPath,
                    _jsonSerializerSettings,
                    _logger
                );
            }
            catch (Exception e)
            {
                _logger?.LogWarning(
                    "An error occurred while creating Font "
                    + $"(hash: {hash}) from disk cache."
                );
                _logger?.LogWarning(e.Message);
                return null;
            }
        }

        public static Font LoadFontFromOS(FontProperties fontProperties)
        {
            var installedFontName = fontProperties?.FileName;
            if (installedFontName is null) return null;
            try
            {
                return FontBuilder.CreateFontFromOSFont(
                    installedFontName,
                    fontProperties.FontName
                );
            }
            catch (Exception e)
            {
                _logger?.LogError(
                    "An error occurred while creating Font "
                    + $"from font \"{installedFontName}\" installed on OS."
                );
                _logger?.LogError(e.Message);
                return null;
            }
        }

        public static void WriteFontDiskCache(string hash, Font font)
        {
            if (
                string.IsNullOrWhiteSpace(hash)
                || font is null
                || _jsonSerializerSettings is null
            )
            {
                return;
            }
            try
            {
                var cacheFolder = Path.Combine(
                    FileManager.FontCacheFolder,
                    hash
                );
                FontBuilder.WriteFontDiskCache(
                    cacheFolder,
                    font,
                    _jsonSerializerSettings,
                    _logger
                );
            }
            catch (Exception e)
            {
                _logger?.LogWarning(
                    "An error occurred while writing Font "
                    + $"(hash: {hash}) cache to disk."
                );
                _logger?.LogWarning(e.Message);
            }
        }

        public static TMP_FontAsset LoadFontAssetFromFile(
            FontAssetProperties fontAssetProperties
        )
        {
            if (
                !FileManager.TryGetFontFilePath(
                    fontAssetProperties?.FileName,
                    out string filePath
                )
            )
            {
                return null;
            }
            try
            {
                return FontAssetBuilder.CreateFontAsset(
                    filePath,
                    fontAssetProperties.FontName,
                    fontAssetProperties.FontVersion,
                    fontAssetProperties.CharactersToRender,
                    fontAssetProperties.Scale,
                    fontAssetProperties.AscentLineOffset,
                    fontAssetProperties.DescentLineOffset,
                    fontAssetProperties.LineHeightOffset,
                    fontAssetProperties.PointSize,
                    fontAssetProperties.AtlasWidth,
                    fontAssetProperties.AtlasHeight,
                    fontAssetProperties.AtlasPadding,
                    fontAssetProperties.SingleAtlas,
                    fontAssetProperties.ShaderName,
                    fontAssetProperties.FontGlyphLoadFlags,
                    fontAssetProperties.AtlasTextureFilterMode,
                    fontAssetProperties.AtlasGlyphPackingMode,
                    fontAssetProperties.AtlasRenderMode,
                    _logger
                );
            }
            catch (Exception e)
            {
                _logger?.LogError(
                    "An error occurred while creating FontAsset from "
                    + $"\"{filePath}\"."
                );
                _logger?.LogError(e.Message);
                return null;
            }
        }

        public static TMP_FontAsset LoadFontAssetFromDiskCache(string hash)
        {
            if (
                string.IsNullOrWhiteSpace(hash)
                || _jsonSerializerSettings is null
                || !FileManager.TryGetFontAssetCachePaths(
                    hash,
                    out string cacheDataPath,
                    out IEnumerable<PathMatchResult> atlasPathMatches
                )
            )
            {
                return null;
            }
            try
            {
                var atlasPaths = atlasPathMatches
                    .OrderBy(
                        p => int.Parse(p.MatchResult.Groups[1].Value)
                    )
                    .Select(p => p.Path)
                    .ToList();
                return FontAssetBuilder.CreateFontAssetFromDiskCache(
                    cacheDataPath,
                    atlasPaths,
                    _jsonSerializerSettings,
                    _logger
                );
            }
            catch (Exception e)
            {
                _logger?.LogWarning(
                    "An error occurred while creating FontAsset "
                    + $"(hash: {hash}) from disk cache."
                );
                _logger?.LogWarning(e.Message);
                return null;
            }
        }

        public static TMP_FontAsset LoadFontAssetFromOS(
            FontAssetProperties fontAssetProperties
        )
        {
            var installedFontName = fontAssetProperties?.FileName;
            if (installedFontName is null) return null;
            try
            {
                return FontAssetBuilder.CreateFontAssetFromOSFont(
                    installedFontName,
                    fontAssetProperties.FontName,
                    fontAssetProperties.FontVersion,
                    fontAssetProperties.Scale,
                    fontAssetProperties.AscentLineOffset,
                    fontAssetProperties.DescentLineOffset,
                    fontAssetProperties.LineHeightOffset,
                    fontAssetProperties.PointSize,
                    fontAssetProperties.AtlasWidth,
                    fontAssetProperties.AtlasHeight,
                    fontAssetProperties.AtlasPadding,
                    fontAssetProperties.SingleAtlas,
                    fontAssetProperties.AtlasRenderMode
                );
            }
            catch (Exception e)
            {
                _logger?.LogError(
                    "An error occurred while creating FontAsset "
                    + $"from font \"{installedFontName}\" installed on OS."
                );
                _logger?.LogError(e.Message);
                return null;
            }
        }

        public static void WriteFontAssetDiskCache(
            string hash,
            TMP_FontAsset fontAsset
        )
        {
            if (
                string.IsNullOrWhiteSpace(hash)
                || fontAsset is null
                || _jsonSerializerSettings is null
            )
            {
                return;
            }
            try
            {
                var cacheFolder = Path.Combine(
                    FileManager.FontAssetCacheFolder,
                    hash
                );
                FontAssetBuilder.WriteFontAssetDiskCache(
                    cacheFolder,
                    fontAsset,
                    _jsonSerializerSettings,
                    _logger
                );
            }
            catch (Exception e)
            {
                _logger?.LogWarning(
                    "An error occurred while writing FontAsset "
                    + $"(hash: {hash}) cache to disk."
                );
                _logger?.LogWarning(e.Message);
            }
        }
    }
}

