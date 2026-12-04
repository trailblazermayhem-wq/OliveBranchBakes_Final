namespace OliveBranchBakes.Models;

// Represents an individual product included in a customer order

public class OrderItem
{
    //OrderItemId identifies the individual order item
    public int OrderItemId { get; set; }

    //ProductId connects that item to the bakery product
    public int ProductId { get; set; }

    //ProductName saves the product's name with the order
    public string ProductName { get; set; } = string.Empty;

    //UnitPrice saves the price when the order is placed
    public decimal UnitPrice { get; set; }

    //Quantity is the number of the specific product ordered
    public int Quantity { get; set; }

    //LineTotal automatically calculates the price*quantity
    public decimal LineTotal => UnitPrice * Quantity;
}
