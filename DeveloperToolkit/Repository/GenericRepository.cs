using DeveloperToolkit.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperToolkit.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : IEntity
    {
    }
}
