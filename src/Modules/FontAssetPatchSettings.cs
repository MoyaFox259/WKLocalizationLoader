using System;
using WKLocalizationLoader.Config;

namespace WKLocalizationLoader.Modules
{
    [ConfigSection(
        "Modules.FontAssetPatch",
        "This module adds fallback font assets."
    )]
    public class FontAssetPatchSettings : ModuleSettingsBase
    {
        [ConfigEntry(
            "HighFallbackPriority",
            true,
            "Set this field to \"false\" to\n"
            + "lower fallback priority of custom fallback font assets."
        )]
        public bool HighFallbackPriority;

        [ConfigEntry(
            "SaveFontAssetCacheOnDisk",
            false,
            "Set this field to \"true\" to"
            + "cache generated TMP_FontAsset on disk\n"
            + "to reduce load times on subsequent game launches "
            + "if applicable,\n"
            + "particularly useful for CJK fonts.\n"
            + "Warning: Cache size may grow significantly!\n"
            + "A 4096×4096 atlas alone is about 16MB.\n"
            + "Enable this only if you have spare disk space.\n"
            + "Cache files are stored in the \"LanguageFolder\"."
        )]
        public bool SaveFontAssetCacheOnDisk;
    }
}

