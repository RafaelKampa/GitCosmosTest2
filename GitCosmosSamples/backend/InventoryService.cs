using System;
using System.Collections.Generic;
using System.Linq;

namespace GitCosmosSamples.Inventory;

public sealed record StockItem(string Code, string Name, int Available, int Minimum);

public sealed class InventoryService
{
    private readonly Dictionary<string, StockItem> inventory = new(StringComparer.OrdinalIgnoreCase)
    {
        ["KEY-01"] = new("KEY-01", "Cosmic keyboard", 12, 5),
        ["MOU-02"] = new("MOU-02", "Orbital mouse", 3, 8),
        ["MAT-03"] = new("MAT-03", "Galaxy desk mat", 24, 10)
    };

    public StockItem? Find(string code)
    {
        return inventory.TryGetValue(code, out var item) ? item : null;
    }

    public bool Reserve(string code, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        if (!inventory.TryGetValue(code, out var item) || item.Available < quantity)
            return false;

        inventory[code] = item with { Available = item.Available - quantity };
        return true;
    }

    public void Restock(string code, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        if (!inventory.TryGetValue(code, out var item))
            throw new KeyNotFoundException("Product not found.");

        inventory[code] = item with { Available = item.Available + quantity };
    }

    public IReadOnlyList<StockItem> ListLowStock()
    {
        return inventory.Values
            .Where(item => item.Available < item.Minimum)
            .OrderBy(item => item.Available)
            .ToArray();
    }

    public int CountAvailable()
    {
        return inventory.Values.Sum(item => item.Available);
    }
}
