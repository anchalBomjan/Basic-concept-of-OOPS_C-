using Encapsulation.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Encapsulation.Data
{
    public class FileDataStore : IDataStore
    {
        private readonly string _filePath;

        public FileDataStore(string fileName)
        {
            _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        }

        public void Save(BankData data)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(data, options);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not save data: {ex.Message}");
            }
        }

        public BankData Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                    return null;

                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<BankData>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not load data: {ex.Message}");
                return null;
            }
        }
    }

}
