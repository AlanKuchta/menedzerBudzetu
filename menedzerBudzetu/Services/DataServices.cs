using System.IO;
using System.Text.Json;
using menedzerBudzetu.Models;

namespace menedzerBudzetu.Services
{
    public static class DataService
    {
        private static string FilePath = "transactions.json";

        public static List<Transaction> Load()
        {
            if (!File.Exists(FilePath))
                return new List<Transaction>();

            string json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<Transaction>>(json) ?? new List<Transaction>();
        }

        public static void Save(List<Transaction> transactions)
        {
            string json = JsonSerializer.Serialize(transactions, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }
    }
}
