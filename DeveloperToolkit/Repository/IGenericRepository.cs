using DeveloperToolkit.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperToolkit.Repository
{
    public interface IGenericRepository<T> where T : IEntity
    {
        void Add(T entity);

        void Update(T entity);

        bool Delete(int id);

        T? GetById(int id);

        IEnumerable<T> GetAll();

        bool Any(Func<T, bool> predicate);

        int Count();

        int Count(Func<T, bool> predicate);
        IEnumerable<T> Find(Func<T, bool> predicate);

    }
}
