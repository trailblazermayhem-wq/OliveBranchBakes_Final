using System;
using System.Collections.Generic;
using System.Linq;
namespace OliveBranchBakes.Models;


//represents a customer order
public class Order
{
    //OrderId identifies each order
    public int OrderId { get; set; }

    //CustomerId connects teh order to a customer account
    public int? CustomerID { get; set; }

    //CustomerName stores the name associated with the order
    public string CustomerName { get; set; } = string.Empty;

    //CustomerPhone stores the customer's phone number
    public string CustomerPhone { get; set; } = string.Empty;

    //stores customer notes and allergy information
    public string Notes { get; set; } = string.Empty;

    //OrderDate records when the order was placed
    public DateTime OrderDate { get; set; } = DateTime.Now;

    //PickupDateTime records the requested pickup date and time
    public DateTime PickupDateTime { get; set; }

    //Items stores all products included in the order
    public List<OrderItem> Items { get; set; } = new();

    //Subtotal is the total before all the discounts and fees
    public decimal Subtotal
    {
        get { return Items.Sum(item => item.LineTotal); }
    }

    //DiscountAmount is the amount deducted from the subtotal
    public decimal DiscountAmount { get; set; }

    //Fees are the additional charges
    public decimal Fees { get; set; }

    //Tax is the sales tax calculated on the taxable amount
    public decimal Tax { get; set; }

    //Total is the final amount owed
    public decimal Total { get; set; }

    //Status tracks the order's progress
    public OrderStatus Status { get; set; } = OrderStatus.Received;
}

