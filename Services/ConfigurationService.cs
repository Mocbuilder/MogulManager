using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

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
    }
}
