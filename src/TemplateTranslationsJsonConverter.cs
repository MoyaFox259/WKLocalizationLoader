using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace WKLocalizationLoader
{
    public class TemplateTranslationsJsonConverter
        : JsonConverter<TemplateTranslations>
    {
        public override void WriteJson(
            JsonWriter writer,
            TemplateTranslations value,
            JsonSerializer serializer
        )
        {
            serializer.Serialize(writer, value._textTranslations);
        }

        public override TemplateTranslations ReadJson(
            JsonReader reader,
            Type objectType,
            TemplateTranslations existingValue,
            bool hasExistingValue,
            JsonSerializer serializer
        )
        {
            var textTranslations = serializer
                .Deserialize<Dictionary<string, string>>(reader);
            return new TemplateTranslations(textTranslations);
        }
    }
}

