using System;
using UnityEngine;
using TMPro;

namespace WKLocalizationLoader.FontFactory
{
    public class FontAssetTemplate
    {
        public TMP_FontAsset Template;
        public FontAssetProperties Properties;

        public FontAssetTemplate(
            TMP_FontAsset template,
            FontAssetProperties properties
        )
        {
            Template = template;
            Properties = properties;
        }

        public TMP_FontAsset CreateFontAssetVariant(
            FontAssetProperties newProperties
        )
        => newProperties is null
            ? UnityEngine.Object.Instantiate(Template)
            : FontAssetBuilder.CreateFontAssetVariant(
                Template,
                newProperties.FontName ?? Template.name,
                newProperties.FontVersion ?? Template.version,
                newProperties.Scale,
                newProperties.AscentLineOffset - Properties.AscentLineOffset,
                newProperties.DescentLineOffset - Properties.DescentLineOffset,
                newProperties.LineHeightOffset,
                newProperties.ShaderName ?? Properties.ShaderName
            );
    }
}

