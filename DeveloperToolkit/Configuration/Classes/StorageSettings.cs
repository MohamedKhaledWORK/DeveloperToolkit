using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperToolkit.Configuration.Classes
{
    public class StorageSettings
    {
        public string Type { get; set; } = "Json";
        public string DataFolder { get; set; } = "Data";
    }
}
