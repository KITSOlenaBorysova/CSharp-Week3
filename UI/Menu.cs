namespace AssetTracking.UI;

using AssetTracking.Models;
using AssetTracking.Services;

public class Menu
{
    private readonly AssetManager _manager = new();

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("1. Add asset");
            Console.WriteLine("2. Show all assets");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1": AddAsset(); break;
                case "2": ShowAssets(); break;
                case "0": return;
                default: Console.WriteLine("Invalid choice"); break;
            }
        }
}

private void AddAsset()
{
    Console.Write("Type (laptop/desktop/phone): ");
    string? type = Console.ReadLine()?.ToLower();

    Asset asset = type switch
    {
        "laptop" => new Laptop(),
        "desktop" => new Desktop(),
        "phone" => new Phone(),
        _ => new Asset(),
    };
    Console.Write("Brand: ");
    asset.Brand = Console.ReadLine() ?? "";

    Console.Write("Model: ");
    asset.Model = Console.ReadLine() ?? "";

    Console.Write("Office: ");
    asset.Office = Console.ReadLine() ?? "";

    Console.Write("Price (USD): ");
    double.TryParse(Console.ReadLine(), out double price);
    asset.Price = price;

    Console.Write("Purchase date (yyyy-mm-dd): ");
    DateTime.TryParse(Console.ReadLine(), out DateTime dt);
    asset.PurchaseDate = dt;

    _manager.AddAsset(asset);
    Console.WriteLine("Added!\n");
    }

    private void ShowAssets()
    {
        var results = _manager.Sort();

        Console.WriteLine("Type | Brand | Model | Office | Purchase date | Currency | Local Price");
        Console.WriteLine("--------------------");

        foreach (var a in results)
        {
            PrintAsset(a);
        }
    }
    private void PrintAsset(Asset a)
    {
        string Currency = GetCurrency(a);
        double LocalPrice = GetLocalPrice(a, Currency);

        HighlightAsset(a);
        Console.Write($"[{a.Type}] {a.Brand} {a.Model} {a.Office}");
        Console.Write($" ({a.PurchaseDate:yyyy-MM-dd}) {a.Price}");
        Console.WriteLine($" {Currency} {LocalPrice}");
        Console.ResetColor();
    }

    private void HighlightAsset(Asset a)
    {
        DateTime currentDateTime = DateTime.Now;
        DateTime shortDeadline = a.PurchaseDate.AddMonths(33);
        DateTime mediumDeadline = a.PurchaseDate.AddMonths(30);

        if (currentDateTime > shortDeadline)
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }   
        else if(currentDateTime > mediumDeadline)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
        }
    }

    private double GetLocalPrice(Asset a, string Currency)
    {
        var rates = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            { "SEK", 10.5 },
            { "EUR", 0.92 },
            { "USD", 1 }
        };

        return a.Price * rates[Currency];
    }

    private string GetCurrency(Asset a)
    {
        return a.Office switch
        {
            "Sweden" => "SEK",
            "Spain" => "EUR",
            _ => "USD",
        };

    }
}