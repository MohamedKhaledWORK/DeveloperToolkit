using DeveloperToolkit.Configuration.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperToolkit.Configuration.Interface
{
    public interface IAppConfiguration
    {
        StorageSettings Storage { get; }
        LoggingSettings Logging { get; }
    }
}
