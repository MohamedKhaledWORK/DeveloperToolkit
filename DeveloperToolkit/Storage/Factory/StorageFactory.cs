using DeveloperToolkit.Interface;
using DeveloperToolkit.Storage.Interfaces;
using DeveloperToolkit.Storage.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperToolkit.Storage.Factory
{
    public class StorageFactory : IStorageFactory
    {
        private IStorageResolver _storageResolver;
        public StorageFactory(IStorageResolver storageResolver)
        {
            _storageResolver = storageResolver ?? throw new ArgumentNullException(nameof(storageResolver));
        }
            
        public IStorage<T> Create<T>() where T : IEntity
        {
            var storageName = _storageResolver.Resolve<T>();
            if (string.IsNullOrWhiteSpace(storageName))
            {
                throw new InvalidOperationException($"No storage implementation found for type {typeof(T).FullName}");
            }
            return new JsonStorage<T>(storageName);
        }
    }
}
