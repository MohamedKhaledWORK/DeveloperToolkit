using DeveloperToolkit.Configuration.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperToolkit.Configuration.Classes
{
    public class AppConfiguration : IAppConfiguration
    {
        public StorageSettings Storage { get; set; } = new();
        public LoggingSettings Logging { get; set; } = new();
    }
}
