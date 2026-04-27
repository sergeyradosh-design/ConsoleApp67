using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
namespace NetworkProgrammingP47
{
    public class CurrencyRate
    {
        public string Abbr { get; set; }
        public string Name { get; set; }
        public double Rate { get; set; }
    }
    internal class ApiDemo
    {
        private List<CurrencyRate> rates = new();

        public void Run()
        {
            Console.WriteLine("Курси валют НБУ (по даті)");

            DateTime date = AskDate();

            string apiDate = GetAdjustedDate(date);

            LoadData(apiDate);

            Menu();
        }
        private DateTime AskDate()
        {
            while (true)
            {
                Console.Write("Введіть дату (yyyy-MM-dd): ");
                string input = Console.ReadLine();

                if (!DateTime.TryParse(input, out DateTime date))
                {
                    Console.WriteLine("❌ Невірний формат дати!");
                    continue;
                }

                if (date > DateTime.Now)
                {
                    Console.WriteLine("❌ Дата не може бути з майбутнього!");
                    continue;
                }

                return date;
            }
        }
        private string GetAdjustedDate(DateTime date)
        {
            DateTime now = DateTime.Now;
            if (now.Hour >= 16)
            {
                date = date.AddDays(1);
            }
            while (date.DayOfWeek == DayOfWeek.Saturday ||
                   date.DayOfWeek == DayOfWeek.Sunday)
            {
                date = date.AddDays(1);
            }

            return date.ToString("yyyyMMdd");
        }
        private void LoadData(string date)
        {
            string url =
                $"https://bank.gov.ua/NBUStatService/v1/statdirectory/exchange?date={date}&json";
            using HttpClient client = new();
            string body = client.GetStringAsync(url).Result;
            var json = JsonSerializer.Deserialize<JsonElement>(body);
            rates.Clear();

            if (json.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in json.EnumerateArray())
                {
                    rates.Add(new CurrencyRate
                    {
                        Name = item.GetProperty("txt").GetString()!,
                        Abbr = item.GetProperty("cc").GetString()!,
                        Rate = item.GetProperty("rate").GetDouble()
                    });
                }
            }
            Console.WriteLine($"\n✔ Завантажено курс на дату: {date}");
        }
        private void Menu()
        {
            while (true)
            {
                Console.WriteLine("\n--- МЕНЮ ---");
                Console.WriteLine("1 - За зростанням");
                Console.WriteLine("2 - За спаданням");
                Console.WriteLine("0 - Вихід");
                Console.Write("Вибір: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        ShowAsc();
                        break;

                    case "2":
                        ShowDesc();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("❌ Невірний вибір");
                        break;
                }
            }
        }
        private void ShowAsc()
        {
            Console.WriteLine("\n--- ↑ ЗРОСТАННЯ ---");

            foreach (var r in rates.OrderBy(x => x.Rate))
                Console.WriteLine($"{r.Abbr} ({r.Name}) - {r.Rate}");
        }
        private void ShowDesc()
        {
            Console.WriteLine("\n--- ↓ СПАДАННЯ ---");

            foreach (var r in rates.OrderByDescending(x => x.Rate))
                Console.WriteLine($"{r.Abbr} ({r.Name}) - {r.Rate}");
        }
    }
    class Program
    {
        static void Main()
        {
            new ApiDemo().Run();
        }
    }
}
