using OliveBranchBakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakes.Services
{

    //provides the initial menu for Olive Branch Bakes
    //includes the required common products and the seasonal product selected by the Variant Card.
    public static class BakeryProductCatalog
    {
        public static void LoadInitialProducts(ProductService productService)
        {
            //prevents duplicate products from being added when the application starts
            if (productService.GetAllProducts().Count > 0)
                return;

            //breads
            productService.AddProduct(new Product
            {
                Name = "Sourdough Loaf",
                Description = "Freshly baked sourdough bread.",
                Category = "Breads",
                Price = 7.50m,
                IsSeasonal = false,
                RequiresExtendedLeadTime = true
            });

            productService.AddProduct(new Product
            {
                Name = "Whole Wheat Sandwich Loaf",
                Description = "Whole wheat sandwich bread.",
                Category = "Breads",
                Price = 8.00m,
                IsSeasonal = false,
                RequiresExtendedLeadTime = true
            });

            productService.AddProduct(new Product
            {
                Name = "Dinner Rolls",
                Description = "Freshly baked dinner rolls.",
                Category = "Breads",
                Price = 6.00m,
                IsSeasonal = false,
                RequiresExtendedLeadTime = true
            });

            
            //cookies
            productService.AddProduct(new Product
            {
                Name = "Chocolate Chip Cookie",
                Description = "Classic chocolate chip cookie.",
                Category = "Cookies",
                Price = 2.25m,
                IsSeasonal = false,
                RequiresExtendedLeadTime = false
            });

            productService.AddProduct(new Product
            {
                Name = "Oatmeal Raisin Cookie",
                Description = "Soft oatmeal raisin cookie.",
                Category = "Cookies",
                Price = 2.50m,
                IsSeasonal = false,
                RequiresExtendedLeadTime = false
            });

            //muffins
            productService.AddProduct(new Product
            {
                Name = "Blueberry Muffin",
                Description = "Fresh blueberry muffin.",
                Category = "Muffins",
                Price = 3.00m,
                IsSeasonal = false,
                RequiresExtendedLeadTime = false
            });

            productService.AddProduct(new Product
            {
                Name = "Double Chocolate Muffin",
                Description = "Chocolate muffin with chocolate chips.",
                Category = "Muffins",
                Price = 3.50m,
                IsSeasonal = false,
                RequiresExtendedLeadTime = false
            });

            //pastries
            productService.AddProduct(new Product
            {
                Name = "Cinnamon Roll",
                Description = "Soft cinnamon roll with icing.",
                Category = "Pastries",
                Price = 3.75m,
                IsSeasonal = false,
                RequiresExtendedLeadTime = false
            });

            productService.AddProduct(new Product
            {
                Name = "Glazed Donut",
                Description = "Classic glazed donut.",
                Category = "Pastries",
                Price = 2.00m,
                IsSeasonal = false,
                RequiresExtendedLeadTime = false
            });

            //pies
            productService.AddProduct(new Product
            {
                Name = "Apple Pie - 9 inch",
                Description = "Traditional homemade apple pie.",
                Category = "Pies",
                Price = 22.00m,
                IsSeasonal = false,
                RequiresExtendedLeadTime = false
            });

            productService.AddProduct(new Product
            {
                Name = "Cherry Pie - 9 inch",
                Description = "Homemade cherry pie.",
                Category = "Pies",
                Price = 23.00m,
                IsSeasonal = false,
                RequiresExtendedLeadTime = false
            });

            //cakes
            productService.AddProduct(new Product
            {
                Name = "Custom Decorated Cake",
                Description = "Custom decorated cake made to order.",
                Category = "Cakes",
                Price = 45.00m,
                IsSeasonal = false,
                RequiresExtendedLeadTime = false
            });

            productService.AddProduct(new Product
            {
                Name = "Vanilla Cupcakes - 6 pack",
                Description = "Six vanilla cupcakes with frosting.",
                Category = "Cakes",
                Price = 15.00m,
                IsSeasonal = false,
                RequiresExtendedLeadTime = false
            });

            //extras
            productService.AddProduct(new Product
            {
                Name = "Honey Butter Jar",
                Description = "Homemade honey butter.",
                Category = "Extras",
                Price = 5.00m,
                IsSeasonal = false,
                RequiresExtendedLeadTime = false
            });

            productService.AddProduct(new Product
            {
                Name = "Banana Bread Loaf",
                Description = "Homemade banana bread.",
                Category = "Extras",
                Price = 9.00m,
                IsSeasonal = false,
                RequiresExtendedLeadTime = false
            });

            //seasonal product: variant card "7"
            productService.AddProduct(new Product
            {
                Name = "King Cake - Serves 12",
                Description = "Seasonal king cake serving twelve people.",
                Category = "Seasonal Treats",
                Price = 32.00m,
                IsSeasonal = true,
                RequiresExtendedLeadTime = false,

                // The 2027 season is the next upcoming season.
                SeasonStartDate = new DateOnly(2027, 1, 6),
                SeasonEndDate = new DateOnly(2027, 3, 4)
            });
        }
    }
}

