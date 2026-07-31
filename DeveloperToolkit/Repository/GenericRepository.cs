using DeveloperToolkit.Interface;
using DeveloperToolkit.Storage.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeveloperToolkit.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : IEntity
    {
        private readonly IStorage<T> _storage;
        public GenericRepository(IStorage<T> storage)
        {
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));
        }

        public void Add(T entity)
        {
            var items = _storage.Load();
            items.Add(entity);
            _storage.Save(items);
        }

        public bool Any(Func<T, bool> predicate)
        {
         return _storage.Load().Any(predicate);
        }

        public int Count()
        {
            return _storage.Load().Count; 
        }

        public int Count(Func<T, bool> predicate)
        {
            return _storage.Load().Count(predicate);
        }

        public bool Delete(int id)
        {
            var items = _storage.Load();
            var item = items.FirstOrDefault(x => x.Id == id);

            if (item is null) return false;

            items.Remove(item);
            _storage.Save(items);
            return true;
        }

        public IEnumerable<T> Find(Func<T, bool> predicate)
        {
            return _storage.Load().Where(predicate).ToList();
        }

        public IEnumerable<T> GetAll()
        {
           return _storage.Load().ToList();
        }

        public T? GetById(int id)
        {
            return _storage.Load().FirstOrDefault(e => e.Id == id);
        }

        public void Update(T entity)
        {
            var items = _storage.Load();
            var index = items.FindIndex(e => e.Id == entity.Id);
            if (index != -1)
            {
                items[index] = entity;
                _storage.Save(items);
            }
            else
            {
                throw new KeyNotFoundException($"{typeof(T).Name} with Id {entity.Id} not found.");
            }
        }
    }
}
