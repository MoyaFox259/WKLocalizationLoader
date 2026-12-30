using System;
using System.Text;
using System.Security.Cryptography;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace WKLocalizationLoader
{
    public static class HashCalculator
    {
        private static JsonSerializerSettings _jsonSerializerSettings;

        public static void Initialize()
        {
            _jsonSerializerSettings = new JsonSerializerSettings()
            {
                ContractResolver = new DefaultContractResolver()
                {
                    NamingStrategy = new DefaultNamingStrategy()
                },
                Formatting = Formatting.None,
                NullValueHandling = NullValueHandling.Include,
                DefaultValueHandling = DefaultValueHandling.Populate
            };
        }

        public static string GetHashString(
            object targetObject,
            int hashStringLength
        )
        {
            if (_jsonSerializerSettings is null) Initialize();
            var jsonText = JsonConvert.SerializeObject(
                targetObject,
                _jsonSerializerSettings
            );
            using (var hashAlgorithm = SHA256.Create())
            {
                var hash = hashAlgorithm.ComputeHash(
                    Encoding.UTF8.GetBytes(jsonText)
                );
                var hashString = BitConverter.ToString(hash).Replace("-", "");
                return hashString.Substring(0, hashStringLength).ToLower();
            }
        }
    }
}

