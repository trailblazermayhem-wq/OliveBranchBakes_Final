using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OliveBranchBakes.Models;

namespace OliveBranchBakes.Services;

//keeps the customer's current order available between forms
public static class CurrentOrderSession
{
    //holds the products currently in the customer's cart
    public static List<OrderItem> Items { get; } = new();

    //stores the customer's selected pickup date and time
    public static DateTime PickupDateTime { get; set; } = DateTime.Now.AddDays(1);

    //stores any notes or allergy information for the order
    public static string Notes { get; set; } = string.Empty;

    //stores the customer's information for the order
    public static int? CustomerID { get; set; }
    public static string CustomerName { get; set; } = string.Empty;
    public static string CustomerPhone { get; set; } = string.Empty;

    //adds a product to the cart or increases its existing quantity
    public static void AddProduct(Product product, int quantity)
    {
        if (quantity < 1)
            throw new ArgumentException("Quantity must be at least one.");

        //checks whether this product is already in the cart
        OrderItem? existingItem = Items.FirstOrDefault(
            item => item.ProductId == product.ProductID);

        if (existingItem != null)
        {
            //increases the quantity instead of creating a duplicate line
            existingItem.Quantity += quantity;
        }
        else
        {
            //adds the product as a new cart item
            Items.Add(new OrderItem
            {
                ProductId = product.ProductID,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = quantity
            });
        }
    }

    //removes all products from the customer's cart
    public static void ClearCart()
    {
        Items.Clear();
    }
}