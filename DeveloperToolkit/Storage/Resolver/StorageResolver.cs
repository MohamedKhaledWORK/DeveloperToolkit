using DeveloperToolkit.Configuration.Interface;
using DeveloperToolkit.Storage.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperToolkit.Storage.Resolver
{
    public class StorageResolver : IStorageResolver
    {
        private readonly IAppConfiguration _appConfiguration;
        public StorageResolver(IAppConfiguration appConfiguration)
        {
            _appConfiguration = appConfiguration;
        }

        public string Resolve<T>()
        {
            string folder = _appConfiguration.Storage.DataFolder;
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, $"{typeof(T).Name}.json");
        }

    }
}
