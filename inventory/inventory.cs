using System;
using System.Collections.Generic;

// =======================
// Marker Interface
// =======================
public interface IStockItem
{
    int ProductId { get; }
    string ProductName { get; }
    int StockCount { get; set; }
}

// =======================
// Product Classes
// =======================
public class ElectronicGadget : IStockItem
{
    public int ProductId { get; private set; }
    public string ProductName { get; private set; }
    public int StockCount { get; set; }
    public string Manufacturer { get; private set; }
    public int WarrantyDurationMonths { get; private set; }

    public ElectronicGadget(int productId, string name, int quantity, string brand, int warrantyMonths)
    {
        ProductId = productId;
        ProductName = name;
        StockCount = quantity;
        Manufacturer = brand;
        WarrantyDurationMonths = warrantyMonths;
    }

    public override string ToString()
    {
        return $"[Electronic] ID: {ProductId}, Name: {ProductName}, Brand: {Manufacturer}, Warranty: {WarrantyDurationMonths} months, Quantity: {StockCount}";
    }
}

public class GroceryStockItem : IStockItem
{
    public int ProductId { get; private set; }
    public string ProductName { get; private set; }
    public int StockCount { get; set; }
    public DateTime ExpirationDate { get; private set; }

    public GroceryStockItem(int productId, string name, int quantity, DateTime expiry)
    {
        ProductId = productId;
        ProductName = name;
        StockCount = quantity;
        ExpirationDate = expiry;
    }

    public override string ToString()
    {
        return $"[Grocery] ID: {ProductId}, Name: {ProductName}, Expiry: {ExpirationDate.ToShortDateString()}, Quantity: {StockCount}";
    }
}

// =======================
// Custom Exceptions
// =======================
public class DuplicateProductException : Exception
{
    public DuplicateProductException(string message) : base(message) { }
}

public class ProductNotFoundException : Exception
{
    public ProductNotFoundException(string message) : base(message) { }
}

public class NegativeStockException : Exception
{
    public NegativeStockException(string message) : base(message) { }
}

// =======================
// Generic Inventory Repository
// =======================
public class InventoryCatalogue<T> where T : IStockItem
{
    private Dictionary<int, T> _inventoryItems = new Dictionary<int, T>();

    public void AddNewItem(T item)
    {
        if (_inventoryItems.ContainsKey(item.ProductId))
            throw new DuplicateProductException($"Product with ID {item.ProductId} already exists in inventory.");

        _inventoryItems[item.ProductId] = item;
    }

    public T FetchItemById(int id)
    {
        if (!_inventoryItems.ContainsKey(id))
            throw new ProductNotFoundException($"No product found with ID {id}.");
        return _inventoryItems[id];
    }

    public void DeleteItem(int id)
    {
        if (!_inventoryItems.Remove(id))
            throw new ProductNotFoundException($"Cannot delete — no product found with ID {id}.");
    }

    public List<T> RetrieveAllItems()
    {
        return new List<T>(_inventoryItems.Values);
    }

    public void AdjustStockCount(int id, int newQuantity)
    {
        if (newQuantity < 0)
            throw new NegativeStockException("Stock quantity cannot be negative.");

        if (!_inventoryItems.ContainsKey(id))
            throw new ProductNotFoundException($"No product found with ID {id}.");

        _inventoryItems[id].StockCount = newQuantity;
    }
}

// =======================
// Warehouse Manager
// =======================
public class StorageFacilityController
{
    private InventoryCatalogue<ElectronicGadget> _electronicsInventory = new InventoryCatalogue<ElectronicGadget>();
    private InventoryCatalogue<GroceryStockItem> _groceryInventory = new InventoryCatalogue<GroceryStockItem>();

    public void LoadSampleData()
    {
        try
        {
            _electronicsInventory.AddNewItem(new ElectronicGadget(101, "Smartphone", 15, "TechCorp", 24));
            _electronicsInventory.AddNewItem(new ElectronicGadget(102, "Laptop", 8, "ByteWare", 12));

            _groceryInventory.AddNewItem(new GroceryStockItem(201, "Rice", 50, DateTime.Now.AddMonths(12)));
            _groceryInventory.AddNewItem(new GroceryStockItem(202, "Milk", 20, DateTime.Now.AddDays(10)));
        }
        catch (DuplicateProductException ex)
        {
            Console.WriteLine($"Error while seeding data: {ex.Message}");
        }
    }

    public void DisplayAllItems<T>(InventoryCatalogue<T> catalogue) where T : IStockItem
    {
        foreach (var item in catalogue.RetrieveAllItems())
        {
            Console.WriteLine(item);
        }
    }

    public void IncreaseStockLevel<T>(InventoryCatalogue<T> catalogue, int id, int amount) where T : IStockItem
    {
        try
        {
            var product = catalogue.FetchItemById(id);
            catalogue.AdjustStockCount(id, product.StockCount + amount);
            Console.WriteLine($"Stock updated for product ID {id}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Stock update failed: {ex.Message}");
        }
    }

    public void RemoveProduct<T>(InventoryCatalogue<T> catalogue, int id) where T : IStockItem
    {
        try
        {
            catalogue.DeleteItem(id);
            Console.WriteLine($"Product with ID {id} removed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error removing product: {ex.Message}");
        }
    }

    public InventoryCatalogue<ElectronicGadget> ElectronicsRepo => _electronicsInventory;
    public InventoryCatalogue<GroceryStockItem> GroceriesRepo => _groceryInventory;
}

// =======================
// Program Entry Point
// =======================
class Program
{
    static void Main(string[] args)
    {
        StorageFacilityController warehouse = new StorageFacilityController();

        warehouse.LoadSampleData();

        Console.WriteLine("\n--- Grocery Items ---");
        warehouse.DisplayAllItems(warehouse.GroceriesRepo);

        Console.WriteLine("\n--- Electronic Items ---");
        warehouse.DisplayAllItems(warehouse.ElectronicsRepo);

        Console.WriteLine("\n--- Testing Exceptions ---");
        try
        {
            warehouse.ElectronicsRepo.AddNewItem(new ElectronicGadget(101, "Tablet", 5, "TechCorp", 12)); // Duplicate
        }
        catch (DuplicateProductException ex)
        {
            Console.WriteLine($"[Duplicate Error] {ex.Message}");
        }

        try
        {
            warehouse.GroceriesRepo.DeleteItem(999); // Non-existent
        }
        catch (ProductNotFoundException ex)
        {
            Console.WriteLine($"[Not Found Error] {ex.Message}");
        }

        try
        {
            warehouse.GroceriesRepo.AdjustStockCount(202, -5); // Negative stock
        }
        catch (NegativeStockException ex)
        {
            Console.WriteLine($"[Stock Error] {ex.Message}");
        }
    }
}
