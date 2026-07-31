using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperToolkit.Storage.Interfaces
{
    public interface IStorage<T>
    {
        void Save(List<T> items);
        List<T> Load();
    }
}
