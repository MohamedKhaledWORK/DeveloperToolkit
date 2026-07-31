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

        public string Resolve<T>()
        {
        return $"{typeof(T).Name}.json";
        }

    }
}
