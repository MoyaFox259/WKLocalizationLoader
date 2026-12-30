using System;
using UnityEngine;

namespace WKLocalizationLoader.FontFactory
{
    public class FontTemplate
    {
        public Font Template;
        public FontProperties Properties;

        public FontTemplate(Font template, FontProperties properties)
        {
            Template = template;
            Properties = properties;
        }

        public Font CreateFontVariant(FontProperties newProperties)
        => newProperties is null
            ? UnityEngine.Object.Instantiate(Template)
            : FontBuilder.CreateFontVariant(
                Template,
                newProperties.FontName ?? Template.name,
                newProperties.VerticalOffset - Properties.VerticalOffset,
                newProperties.ShaderName ?? Properties.ShaderName
            );
    }
}

