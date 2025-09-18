// See https://aka.ms/new-console-template for more information

Console.WriteLine("Monitoring Inventory Limits Using Events");
Console.ReadKey();

var bread = new InventoryWithEvent("Bread", 20, 5);
var milk = new InventoryWithEvent("Milk", 10, 3);

// Subscribe to the InventoryLow event
bread.InventoryLow += AlertInventoryLow;
milk.InventoryLow += AlertInventoryLow;

Console.WriteLine("Removing items from inventory...");
bread.ItemLeavingInventory(16); // This should trigger the event
milk.ItemLeavingInventory(8);   // This should also trigger the event

Console.WriteLine("Finished processing inventory.");
Console.ReadKey();

// Event handler method
void AlertInventoryLow(object? sender, InventoryLowEventArgs e)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"ALERT: Inventory for {e.Product} is low. Current quantity: {e.CurrentQuantity} - (Timestamp: {e.Timestamp})");
    Console.ResetColor();
}


public class InventoryWithEvent
{
    /// <summary>
    /// Occurs when the inventory level for an item falls below a predefined threshold.
    /// </summary>
    /// <remarks>This event is typically raised to notify subscribers that an item is running low in stock 
    /// and may require replenishment. Subscribers can handle this event to take appropriate actions,  such as placing a
    /// reorder or alerting the user.</remarks>
    public event EventHandler<InventoryLowEventArgs>? InventoryLow;
    public string Product { get; }
    public int Quantity { get; private set; }
    private readonly int _CriticalLevel;


    public InventoryWithEvent(string product, int initialQuantity, int criticalLevel)
    {
        if (string.IsNullOrWhiteSpace(product))
            throw new ArgumentException("Product name cannot be null or empty.", nameof(product));

        if (initialQuantity < 0)
            throw new ArgumentOutOfRangeException(nameof(initialQuantity), "Initial quantity cannot be negative.");

        if (criticalLevel < 0)
            throw new ArgumentOutOfRangeException(nameof(criticalLevel), "Critical level cannot be negative.");

        Product = product;
        Quantity = initialQuantity;
        _CriticalLevel = criticalLevel;

        if (Quantity <= _CriticalLevel)
            OnInventoryLow();
    }

    public void ItemLeavingInventory(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");

        if (Quantity < quantity)
            throw new InvalidOperationException("Insufficient inventory to remove the specified quantity.");

        Quantity -= quantity;
        Console.WriteLine($"{quantity} units of {Product} removed. Current quantity: {Quantity}");

        if (Quantity <= _CriticalLevel)
            OnInventoryLow();


    }
    protected virtual void OnInventoryLow()
    {
        InventoryLow?.Invoke(this, new InventoryLowEventArgs(Product, Quantity));
    }

}
public sealed class InventoryLowEventArgs : EventArgs
{
    public string Product { get; }
    public int CurrentQuantity { get; }
    public DateTime Timestamp { get; } //= DateTime.UtcNow;
    public InventoryLowEventArgs(string product, int currentQuantity)
    {
        Product = product ?? throw new ArgumentNullException(nameof(product));
        CurrentQuantity = currentQuantity;
        Timestamp = DateTime.UtcNow;
    }

}
