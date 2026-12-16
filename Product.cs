using System.Collections.ObjectModel;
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
            Product product = new()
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
            Product product = new()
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

    public interface ITableReport
    {
        public string Generate();
    }

    public class Report(ObservableCollection<Product> products) : ITableReport
    {
        private readonly ObservableCollection<Product> products = products;

        public virtual string Generate()
        {
            var names = string.Join(", ", products.Select(p => p.Name));
            var count = products.Sum(p => p.Count);

            return $"Занесенные товары: {names}\nВсего: {count}";
        }
    }

    public abstract class ReportDecorator(ITableReport report) : ITableReport
    {
        protected ITableReport report = report;

        public virtual string Generate()
        {
            var text = "";

            if (report != null)
                text = report.Generate();

            return text;
        }
    }

    public class Header(ITableReport report, string name) : ReportDecorator(report)
    {
        public override string Generate()
        {
            var newReport = name + "\n" + base.Generate();
            return newReport;
        }
    }

    public class TotalAmount(ITableReport report, ObservableCollection<Product> products) : ReportDecorator(report)
    {
        public override string Generate()
        {
            var totalAmount = products.Sum(p => p.Price * p.Count);
            var newReport = base.Generate() + $"\nИтоговая сумма: {totalAmount}";
            return newReport;
        }
    }
}