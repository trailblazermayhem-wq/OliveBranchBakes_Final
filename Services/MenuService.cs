using OliveBranchBakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakes.Services
{
    //manages the customer-facing bakery menu
    //filters products by availability, category, and season
    public class MenuService
    {
        //connects the menu service to the product service
        private readonly ProductService productService;

        //receives the product service when MenuService is created
        public MenuService(ProductService service)
        {
            productService = service;
        }

        //returns products that are active and currently in season
        public List<Product> GetAvailableProducts(DateOnly date)
        {
            return productService.GetAllProducts()
                .Where(product =>
                    product.IsActive &&
                    IsInSeason(product, date))
                .ToList();
        }

        ///returns available products belonging to a specific category
        public List<Product> GetProductsByCategory(
            string category, DateOnly date)
        {
            return GetAvailableProducts(date)
                .Where(product =>
                    string.Equals(
                        product.Category,
                        category,
                        StringComparison.OrdinalIgnoreCase)).ToList();
        }

        //returns the categories currently available on the menu
        public List<string> GetCategories(DateOnly date)
        {
            return GetAvailableProducts(date)
                .Select(product => product.Category)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(category => category).ToList();
        }

        //checks whether a seasonal product can be ordered on the selected date
        private bool IsInSeason(Product product, DateOnly date)
        {
            //regular products that are available throughout the year
            if (!product.IsSeasonal)
                return true;

            //seasonal products must have both dates defined
            if (!product.SeasonStartDate.HasValue ||
                !product.SeasonEndDate.HasValue)
                return false;

            DateOnly start = product.SeasonStartDate.Value;
            DateOnly end = product.SeasonEndDate.Value;

            //converts dates into month/day numbers
            int currentDate = (date.Month * 100) + date.Day;
            int startDate = (start.Month * 100) + start.Day;
            int endDate = (end.Month * 100) + end.Day;

            //handles seasons that cross from December into January
            if (startDate > endDate)
            {
                return currentDate >= startDate ||
                       currentDate <= endDate;
            }

            //handles seasons within the same calendar year
            return currentDate >= startDate &&
                   currentDate <= endDate;
        }
    }
}