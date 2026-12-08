using OliveBranchBakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakes.Services
{
    //manages the bakery products, includes retrieving and adding products
    //product information is saved through BakeryDataService
    public class ProductService
    {

        //connects this service to the saved bakery information
        private readonly BakeryDataService dataService;

        //holds the current bakery information
        private readonly BakeryData data;

        //loads existing bakery information when the service is created
        public ProductService(BakeryDataService service)
        {
            dataService = service;
            data = dataService.LoadData();
        }

        //returns all of the products currently stored by the bakery
        public List<Product> GetAllProducts()
        {
            return data.Products;
        }

        //finds a product using its unique ID
        public Product? GetProductById(int productId)
        {
            return data.Products.FirstOrDefault(
                product => product.ProductID == productId);
        }

        //adds a new product and saves the updated information
        public void AddProduct(Product product)
        {
            //makes sure the product has a name
            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("A product name is required.");

            //makes sure the price is not negative
            if (product.Price < 0)
                throw new ArgumentException("Product price cannot be negative.");

            //assigns the next available product ID
            product.ProductID = data.Products.Count == 0
                ? 1
                : data.Products.Max(product => product.ProductID) + 1;

            //adds the product to the bakery's product list
            data.Products.Add(product);

            //saves the updated product list
            dataService.SaveData(data);
        }
    }
}

