using System;
using WKLocalizationLoader.Config;

namespace WKLocalizationLoader.Modules
{
    [ConfigSection(
        "Modules.FontPatch",
        "This module replaces font of Text class instances."
    )]
    public class FontPatchSettings : ModuleSettingsBase
    {
        [ConfigEntry(
            "SaveFontCacheOnDisk",
            false,
            "Set this field to \"true\" to cache generated Font on disk\n"
            + "to reduce load times on subsequent game launches "
            + "if applicable,\n"
            + "particularly useful for CJK fonts.\n"
            + "A 1024×1024 atlas alone is about 1MB.\n"
            + "Enable this only if you have spare disk space.\n"
            + "Cache files are stored in the \"LanguageFolder\"."
        )]
        public bool SaveFontCacheOnDisk;
    }
}

