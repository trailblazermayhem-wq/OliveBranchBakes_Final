using OliveBranchBakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakes.Services
{
    //handles order discounts, fees, tax, and final totals
    public class PricingService
    {
        private readonly BakeryDataService dataService;
        private readonly ProductService productService;

        public PricingService(
            BakeryDataService service,
            ProductService products)
        {
            dataService = service;
            productService = products;
        }

        //calculates the total price of an order
        public void CalculateOrderPricing(Order order)
        {
            if (order.Items == null || order.Items.Count == 0)
                throw new ArgumentException(
                    "An order must contain at least one product.");

            //an order starts with no discount
            decimal discount = 0m;

            //check each product separately for the Baker's Dozen discount
            foreach (OrderItem item in order.Items)
            {
                Product? product =
                    productService.GetProductById(item.ProductId);

                if (product == null)
                    throw new ArgumentException(
                        $"Product not found: {item.ProductName}");

                //only cookies and muffins qualify for this particular discount
                bool qualifies =
                    string.Equals(product.Category, "Cookies",
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    string.Equals(product.Category, "Muffins",
                        StringComparison.OrdinalIgnoreCase);


                //variant card: thirteenth unit is free "0"
                if (qualifies)
                {
                    //every 13th item is free
                    int freeItems = item.Quantity / 13;

                    discount += freeItems * item.UnitPrice;
                }
            }

            //saves the calculated discount on the order
            order.DiscountAmount = discount;

            //no additional fees are currently being charged
            //fees can be added if needed
            order.Fees = 0m;

            //load the tax rate from saved bakery settings
            BakeryData data = dataService.LoadData();
            decimal taxRate = data.Settings.TaxRate;

            //calculates the amount subject to tax
            decimal taxableAmount =
                order.Subtotal - order.DiscountAmount + order.Fees;

            //calculates tax without rounding intermediate calculations
            order.Tax = taxableAmount * taxRate;

            //calculates the final order total
            order.Total = taxableAmount + order.Tax;
        }
    }
}
