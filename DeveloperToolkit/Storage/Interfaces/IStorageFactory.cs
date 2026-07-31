using DeveloperToolkit.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperToolkit.Storage.Interfaces
{
    public interface IStorageFactory
    {
        IStorage<T> Create<T>() where T : IEntity;
    }
}
