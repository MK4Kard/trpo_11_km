using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace trpo_11
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Count { get; set; }
        public double Price { get; set; }

        [JsonIgnore]
        public string? Path { get; set; }
    }

    public interface IProduct
    {
        Product Load(string pathFile);
    }

    public class JsonProduct
    {
        public JsonElement LoadJson(string pathFile)
        {
            var json = File.ReadAllText(pathFile);

            if (string.IsNullOrWhiteSpace(json))
                throw new Exception("JSON файл пустой");

            JsonDocument doc = JsonDocument.Parse(json);
            return doc.RootElement;
        }
    }

    public class CsvProduct
    {
        public string[] LoadCsv(string pathFile)
        {
            var line = File.ReadLines(pathFile).Skip(1).FirstOrDefault(l => !string.IsNullOrWhiteSpace(l));

            if (line == null)
                throw new Exception("CSV файл пустой");

            var parts = line.Split(';');
            return parts;
        }
    }

    public class JsonToProduct : IProduct
    {
        private readonly JsonProduct json;

        public JsonToProduct(JsonProduct json) { this.json = json; }

        public Product Load(string pathFile)
        {
            var root = json.LoadJson(pathFile);
            Product product = new Product
            {
                Id = root.GetProperty("Id").GetInt32(),
                Name = root.GetProperty("Name").GetString() ?? "",
                Count = root.GetProperty("Count").GetInt32(),
                Price = root.GetProperty("Price").GetDouble(),
                Path = pathFile,
            };
            return product;
        }
    }

    public class CsvToProduct : IProduct
    {
        private readonly CsvProduct csv;

        public CsvToProduct(CsvProduct csv) { this.csv = csv; }

        public Product Load(string pathFile)
        {
            var lines = csv.LoadCsv(pathFile);
            Product product = new Product
            {
                Id = int.Parse(lines[0]),
                Name = lines[1],
                Count = int.Parse(lines[2]),
                Price = double.Parse(lines[3]),
                Path = pathFile,
            };
            return product;
        }
    }

    public interface ITableReport // дополнять заголовком и итоговой суммой
    {
        public string Generate();
    }

    abstract class Decorator : ITableReport
    {
        public string Generate()
        {
            return "";
        }
    }
}