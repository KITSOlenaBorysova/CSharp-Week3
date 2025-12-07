namespace AssetTracking.Models;

public class Asset
{
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public DateTime PurchaseDate { get; set; }
    public string Office { get; set; } = "";
    public double Price { get; set; } 

    public virtual string Type => "Asset";
}