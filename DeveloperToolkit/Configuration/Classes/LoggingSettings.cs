using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperToolkit.Configuration.Classes
{
    public class LoggingSettings
    {
        public string Level { get; set; } = "Info";
        public bool LogToFile { get; set; } = false;
    }
}
