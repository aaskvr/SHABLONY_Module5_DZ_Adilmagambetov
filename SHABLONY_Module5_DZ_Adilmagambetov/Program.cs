
using System;
using System.Collections.Generic;
using System.IO;

namespace PatternsDemo
{
    // -------------------- SINGLETON --------------------
    public sealed class ConfigurationManager
    {
        private static readonly Lazy<ConfigurationManager> instance =
            new Lazy<ConfigurationManager>(() => new ConfigurationManager());

        private Dictionary<string, string> settings = new Dictionary<string, string>();

        private ConfigurationManager() { }

        public static ConfigurationManager GetInstance() => instance.Value;

        public void Set(string key, string value) => settings[key] = value;

        public string Get(string key) => settings.ContainsKey(key) ? settings[key] : null;

        public void SaveToFile(string path)
        {
            File.WriteAllLines(path,
                System.Linq.Enumerable.Select(settings, kv => $"{kv.Key}={kv.Value}"));
        }

        public void LoadFromFile(string path)
        {
            foreach (var line in File.ReadAllLines(path))
            {
                var parts = line.Split('=');
                if (parts.Length == 2) settings[parts[0]] = parts[1];
            }
        }
    }

    // -------------------- BUILDER --------------------
    public class Report
    {
        public string Header { get; set; }
        public string Content { get; set; }
        public string Footer { get; set; }

        public override string ToString() =>
            $"{Header}\n{Content}\n{Footer}";
    }

    public interface IReportBuilder
    {
        void SetHeader(string header);
        void SetContent(string content);
        void SetFooter(string footer);
        Report GetReport();
    }

    public class TextReportBuilder : IReportBuilder
    {
        private Report report = new Report();
        public void SetHeader(string header) => report.Header = header;
        public void SetContent(string content) => report.Content = content;
        public void SetFooter(string footer) => report.Footer = footer;
        public Report GetReport() => report;
    }

    public class HtmlReportBuilder : IReportBuilder
    {
        private Report report = new Report();
        public void SetHeader(string header) => report.Header = $"<h1>{header}</h1>";
        public void SetContent(string content) => report.Content = $"<p>{content}</p>";
        public void SetFooter(string footer) => report.Footer = $"<footer>{footer}</footer>";
        public Report GetReport() => report;
    }

    public class ReportDirector
    {
        public Report ConstructReport(IReportBuilder builder, string header, string content, string footer)
        {
            builder.SetHeader(header);
            builder.SetContent(content);
            builder.SetFooter(footer);
            return builder.GetReport();
        }
    }

    // -------------------- PROTOTYPE --------------------
    public class Product : ICloneable
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public object Clone() => new Product { Name = Name, Price = Price };
    }

    public class Discount : ICloneable
    {
        public string Description { get; set; }
        public decimal Percentage { get; set; }
        public object Clone() => new Discount { Description = Description, Percentage = Percentage };
    }

    public class Order : ICloneable
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public decimal DeliveryCost { get; set; }
        public Discount Discount { get; set; }
        public string PaymentMethod { get; set; }

        public object Clone()
        {
            var cloned = (Order)this.MemberwiseClone();
            cloned.Products = new List<Product>();
            foreach (var product in Products)
                cloned.Products.Add((Product)product.Clone());

            cloned.Discount = (Discount)Discount?.Clone();
            return cloned;
        }
    }

    // -------------------- MAIN --------------------
    class Program
    {
        static void Main()
        {
            Console.WriteLine("===== SINGLETON =====");
            var config1 = ConfigurationManager.GetInstance();
            config1.Set("Theme", "Dark");
            config1.Set("Language", "RU");
            config1.SaveToFile("config.txt");

            var config2 = ConfigurationManager.GetInstance();
            Console.WriteLine("Theme from config2: " + config2.Get("Theme"));

            Console.WriteLine("\n===== BUILDER =====");
            var director = new ReportDirector();
            var textBuilder = new TextReportBuilder();
            var textReport = director.ConstructReport(textBuilder, "Отчёт", "Содержимое отчёта", "Конец");
            Console.WriteLine(textReport);

            var htmlBuilder = new HtmlReportBuilder();
            var htmlReport = director.ConstructReport(htmlBuilder, "HTML Report", "Body", "Footer");
            Console.WriteLine(htmlReport);

            Console.WriteLine("\n===== PROTOTYPE =====");
            var order1 = new Order
            {
                Products = new List<Product> { new Product { Name = "Phone", Price = 500 } },
                DeliveryCost = 20,
                Discount = new Discount { Description = "New Year", Percentage = 10 },
                PaymentMethod = "Card"
            };

            var order2 = (Order)order1.Clone();
            order2.Products[0].Name = "Laptop";
            order2.Products[0].Price = 1200;

            Console.WriteLine("Order1 product: " + order1.Products[0].Name);
            Console.WriteLine("Order2 product: " + order2.Products[0].Name);
        }
    }
}
