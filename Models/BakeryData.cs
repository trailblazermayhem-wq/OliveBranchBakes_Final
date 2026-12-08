using System;
using System.Collections.Generic;
//using OliveBranchBakes.Models;

namespace OliveBranchBakes.Models
{
    public class BakeryData
    {
        //this stores the bakery's products
        public List<Product> Products { get; set; } = new List<Product>();

        //this stores the customer orders
        public List<Order> Orders { get; set; } = new List<Order>();

        //this stores customer information
        public List<Customer> Customers { get; set; } = new List<Customer>();

        //this stores tax and pickup scheduling settings
        public BakerySettings Settings { get; set; } = new BakerySettings();
    }
}
