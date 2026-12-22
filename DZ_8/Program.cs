using System.Text;

namespace export
{
    // Интерфейс который задает правило для всех способов экспорта
    public interface IExportStrategy
    {
        void Export(IEnumerable<object> data);
    }

    // Простой класс продукта для примера
    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public Product(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
    }

    // Стратегия для экспорта в формате CSV (через запятую)
    public class CsvExportStrategy : IExportStrategy
    {
        public void Export(IEnumerable<object> data)
        {
            Console.WriteLine("Экспортирую данные...");

            var sb = new StringBuilder();
            sb.AppendLine("Name,Price");

            foreach (var item in data)
            {
                if (item is Product product)
                {
                    sb.AppendLine($"{product.Name},{product.Price}");
                }
            }

            Console.Write(sb.ToString());
        }
    }

    // Стратегия для экспорта в формате JSON
    public class JsonExportStrategy : IExportStrategy
    {
        public void Export(IEnumerable<object> data)
        {
            Console.WriteLine("Экспортирую данные...");

            var sb = new StringBuilder();
            sb.AppendLine("[");

            var productList = new List<Product>();
            foreach (var item in data)
            {
                if (item is Product product)
                {
                    productList.Add(product);
                }
            }

            for (int i = 0; i < productList.Count; i++)
            {
                var product = productList[i];
                sb.AppendLine("  {");
                sb.AppendLine($"    \"Name\": \"{product.Name}\",");
                sb.AppendLine($"    \"Price\": {product.Price}");

                if (i < productList.Count - 1)
                {
                    sb.AppendLine("  },");
                }
                else
                {
                    sb.AppendLine("  }");
                }
            }

            sb.AppendLine("]");
            Console.Write(sb.ToString());
        }
    }

    // Главный класс который использует выбранную стратегию
    public class DataExporter
    {
        private IExportStrategy _strategy;

        public DataExporter(IExportStrategy strategy)
        {
            _strategy = strategy;
        }

        // Метод чтобы поменять способ экспорта
        public void SetStrategy(IExportStrategy strategy)
        {
            _strategy = strategy;
        }

        // Метод который запускает экспорт используя текущую стратегию
        public void ExportData(IEnumerable<object> data)
        {
            _strategy.Export(data);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Универсальный экспортер данных ---\n");

            // Создаем список товаров для экспорта
            var products = new List<object>
 {
 new Product("Ноутбук", 1200),
 new Product("Мышь", 25)
 };

            Console.WriteLine("Данные для экспорта:");
            foreach (var product in products)
            {
                if (product is Product p)
                {
                    Console.WriteLine($"- Продукт: {p.Name}, Цена: {p.Price}");
                }
            }
            Console.WriteLine();

            // Создаем экспортер и сразу задаем ему стратегию CSV
            DataExporter exporter = new DataExporter(new CsvExportStrategy());

            Console.WriteLine("Экспорт в формате CSV:");
            exporter.ExportData(products);

            Console.WriteLine("\n--- Меняем стратегию на JSON ---\n");

            // Меняем стратегию на JSON
            exporter.SetStrategy(new JsonExportStrategy());

            Console.WriteLine("Экспорт в формате JSON:");
            exporter.ExportData(products);
        }
    }
}