using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace MogulManager.Services
{
    public class ConfigurationService
    {
        public static async Task<object> GetConfigurationByName(string name)
        {
            IConfigurationRoot config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .AddEnvironmentVariables()
                .Build();

            return await Task.FromResult(config.GetSection($"Appsettings:{name}").Get<object>() ?? throw new InvalidOperationException("Configuration item was not found in configuration."));
        }

        public static async Task SaveConfiguration(ServiceHandler serviceHandler)
        {
            await SaveConfigurationByName("gameDirectory", serviceHandler.GameDirectory);
        }

        public static async Task SaveConfigurationByName(string name, object value)
        {
            string path = "appsettings.json";

            var json = await File.ReadAllTextAsync(path);
            var config = JsonNode.Parse(json)!;

            config["Appsettings"]![name] = JsonValue.Create(value);

            await File.WriteAllTextAsync(
                path,
                config.ToJsonString(new JsonSerializerOptions
                {
                    WriteIndented = true,
                    TypeInfoResolver = new System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver()
                })
            );
        }
    }
}
