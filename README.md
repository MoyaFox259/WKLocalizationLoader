# WKLocalizationLoader

This project is an alternative translation library mod for loading custom localizations for White Knuckle.  

Current supported game version: **0.71**  

You can obtain a copy of translation templates available at the [example translation](/examples/ExampleTranslation) page in the mod's repo.  

## Features

- **Custom Fonts**: Loads custom fonts from .ttf files.
- **Wide Coverage**: Covers subtitles, notes, documents, UI and more.
- **Format/Template Translations**: Flexibly translates dynamic texts.
- **Clean JSON Structure**: All translation keys stay either at the root or inside a dictionary. No multiple levels of nesting.
- **Modular Translations**: Splits translations into multiple files. Great for working with diff tools and collaborating with others.
- **Optimized Regexes**: Uses as least regexes as possible and splits them across different modules.
- **Additional Configurable Stuffs**:
  - Announcement/Recording subtitle timings
  - Mother subtitle random/non-random characters
  - Atlas sample point size, scale and vertical offset of a custom font

## Known Limitations

**Audio replacement** and **Texture replacement** are intentionally not implemented until a satisfying solution is found.  

## How to Use

This mod requires [BepInEx](https://thunderstore.io/c/white-knuckle/p/BepInEx/BepInExPack/) to be installed in order to function.  

To use this mod, specify the path to the folder where your translation .json files are located in the mod's config.  
If a .json file is missing, its associated patch module will simply be disabled and ignored while patching.  

A detailed documentaion of this mod is currently WIP.  

## Language Folder Structure

### Language Folder Example

```
YourLanguageFolder\
├── .wklocalization
├── Fonts.json
├── FontAssets.json
├── StaticTexts.json
├── ... (all other JSONs)
├── Fonts\
│   ├── FontA.ttf
│   └── FontB.ttf
└── Licenses\
    ├── FontA\
    │   └── OFL.txt
    └── FontB\
        └── OFL.txt
```

### Packaging for Thunderstore

```
YourModPackage\
├── manifest.json
├── icon.png
├── README.md
└── BepInEx\plugins\ (or plugins\)
    ├── .wklocalization
    ├── Fonts.json
    ├── FontAssets.json
    ├── StaticTexts.json
    ├── ... (all other JSONs)
    ├── Fonts\
    │   ├── FontA.ttf
    │   └── FontB.ttf
    └── Licenses\
        ├── FontA\
        │   └── OFL.txt
        └── FontB\
            └── OFL.txt
```


## JSON File Formats

See [translation templates](/examples/ExampleTranslation) for more information.  

A detailed documentaion of this mod is currently WIP.  

## Notes

This mod is an **unofficial** translation tool. It is not affiliated with or endorsed by Dark Machine Games.  

None of the code or asset of this mod is ai-generated.  
