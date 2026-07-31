using DeveloperToolkit.Interface;
using DeveloperToolkit.Storage.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DeveloperToolkit.Storage.Json
{
    public class JsonStorage<T> : IStorage<T> where T : IEntity
    {
        private readonly string _filePath;
        public JsonStorage(string fileName)
        {
            Directory.CreateDirectory("Data");
            _filePath = Path.Combine("Data", fileName);
        }
        
        public List<T> Load()
        {
            if(!File.Exists(_filePath))
                return new List<T>();
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }

        public void Save(List<T> items)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(items, options);
            File.WriteAllText(_filePath, json);
        }
    }
}
