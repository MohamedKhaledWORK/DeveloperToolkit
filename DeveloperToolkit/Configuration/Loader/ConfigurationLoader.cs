using DeveloperToolkit.Configuration.Classes;
using DeveloperToolkit.Configuration.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DeveloperToolkit.Configuration.Loader
{
    public static class ConfigurationLoader
    {
        public static IAppConfiguration Load(string fileName = "appsettings.json")
        {
            if (!File.Exists(fileName))
                return new AppConfiguration(); // return defaults

            var json = File.ReadAllText(fileName);

            var config = JsonSerializer.Deserialize<AppConfiguration>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return config ?? new AppConfiguration();
        }
    }
}
