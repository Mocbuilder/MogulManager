
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MogulManager.Services
{
    public class ConfigurationService
    {
#if DEBUG
        private static readonly string ConfigDirectory = AppContext.BaseDirectory;
#else
        private static readonly string ConfigDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MogulManager");
#endif

        private static readonly string ConfigPath = Path.Combine(
            ConfigDirectory,
            "appsettings.json");

        public static async Task<object> GetConfigurationByName(string name)
        {
            IConfigurationRoot config = new ConfigurationBuilder()
                .AddJsonFile(ConfigPath)
                .AddEnvironmentVariables()
                .Build();

            return await Task.FromResult(
                config.GetSection($"Appsettings:{name}").Get<object>()
                ?? throw new InvalidOperationException("Configuration item was not found in configuration."));
        }

        public static async Task SaveConfiguration(ServiceHandler serviceHandler)
        {
            await SaveConfigurationByName("gameDirectory", serviceHandler.GameDirectory);
        }

        public static async Task SaveConfigurationByName(string name, object value)
        {
            Directory.CreateDirectory(ConfigDirectory);

            var json = await File.ReadAllTextAsync(ConfigPath);
            var config = JsonNode.Parse(json)!;

            config["Appsettings"]![name] = JsonValue.Create(value);

            await File.WriteAllTextAsync(
                ConfigPath,
                config.ToJsonString(new JsonSerializerOptions
                {
                    WriteIndented = true,
                    TypeInfoResolver = new System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver()
                })
            );
        }
    }
}
