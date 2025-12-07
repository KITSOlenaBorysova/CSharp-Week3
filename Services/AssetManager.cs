namespace AssetTracking.Services;

using AssetTracking.Models;

public class AssetManager
{
    private readonly List<Asset> _assets = new();
    public void AddAsset(Asset asset) => _assets.Add(asset);
    public IEnumerable<Asset> GetAll() => _assets;
    public IEnumerable<Asset> Sort()
    {
        return _assets.OrderBy(a => a.Office).ThenBy(a => a.PurchaseDate);
    }
}