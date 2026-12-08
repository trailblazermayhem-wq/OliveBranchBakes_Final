using System;
using System.Collections.Generic;
using System.Linq;
using OliveBranchBakes.Models;

namespace OliveBranchBakes.Services;

//handles the bakery order operations
//this includes creating orders, retrieving said orders, calculating totals, and updating the order statuses
public class OrderService
{
    //provides access to the bakery's saved information
    private readonly BakeryDataService dataService;

    //provides access to the bakery's product information
    private readonly ProductService productService;

    //handles the order discounts, fees, and tax calculations
    private readonly PricingService pricingService;

    //handles the pickup scheduling and validation
    private readonly SchedulingService schedulingService;

    //holds the bakery information currently being used
    private BakeryData data;

    //initializes the order service and loads saved bakery data
    public OrderService(BakeryDataService service)
    {
        //connects the order service to the data service
        dataService = service;

        //loads previously saved bakery information
        data = dataService.LoadData();

        //connects the order service to the product service
        productService = new ProductService(dataService);

        //connects the order service to the pricing service
        pricingService = new PricingService(dataService, productService);

        //connects the order service to the scheduling service
        schedulingService = new SchedulingService(dataService, productService);
    }

    //retrieves the list of all the customer orders
    public List<Order> GetAllOrders()
    {
        //reloads the saved bakery information
        data = dataService.LoadData();

        return data.Orders;
    }

    //searches for an order using the unique order ID and returns null if it can't be found
    public Order? GetOrderById(int orderId)
    {
        //reloads the saved bakery information
        data = dataService.LoadData();

        return data.Orders.FirstOrDefault(
            order => order.OrderId == orderId);
    }

    //adds a new customer order after checking that said order has valid items, quantities, and pickup time
    //also calculates the final total and saves the order
    public void AddOrder(Order order)
    {
        //reloads the latest saved bakery information
        data = dataService.LoadData();

        //makes sure the order has at least one product
        if (order.Items == null || order.Items.Count == 0)
            throw new ArgumentException(
                "An order must contain at least one product.");

        //makes sure all the product quantities are greater than 0
        if (order.Items.Any(item => item.Quantity <= 0))
            throw new ArgumentException(
                "Product quantities must be greater than zero.");

        //checks each product in the order against the saved product catalog
        foreach (OrderItem item in order.Items)
        {
            //finds the product using its unique product ID
            Product? product = data.Products.FirstOrDefault(
                p => p.ProductID == item.ProductId);

            //stops if the product cannot be found
            if (product == null)
                throw new ArgumentException(
                    $"Product not found: {item.ProductName}");

            //makes sure the product is currently available for ordering
            if (!product.IsActive)
                throw new ArgumentException(
                    $"{product.Name} is not currently available.");

            //copies the current product name and price onto the order item
            //this keeps the original price saved even if the menu price changes later
            item.ProductName = product.Name;
            item.UnitPrice = product.Price;
        }

        //checks that the selected pickup date follows the bakery's scheduling rules
        schedulingService.ValidatePickupDateTime(
            order.Items,
            order.OrderDate,
            order.PickupDateTime);

        //calculates the discount, fees, tax, and final order total
        pricingService.CalculateOrderPricing(order);

        //assigns the next available order ID
        order.OrderId = data.Orders.Count == 0
            ? 1
            : data.Orders.Max(order => order.OrderId) + 1;

        //sets the new order status to received
        order.Status = OrderStatus.Received;

        //adds the new order to the bakery's collection of orders
        data.Orders.Add(order);

        //saves the updated bakery information
        dataService.SaveData(data);
    }

    //updates the status of an existing customer order and saves the changes
    public void UpdateOrderStatus(
        int orderId,
        OrderStatus newStatus)
    {
        //reloads the saved bakery information
        data = dataService.LoadData();

        //finds the order that needs to be updated
        Order? order = GetOrderById(orderId);

        //stops if the requested order doesn't exist
        if (order == null)
            throw new ArgumentException("Order not found.");

        //changes the order to its new status
        order.Status = newStatus;

        //saves the updated order information
        dataService.SaveData(data);
    }
}