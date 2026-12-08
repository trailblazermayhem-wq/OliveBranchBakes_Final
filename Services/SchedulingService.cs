using OliveBranchBakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakes.Services
{
    //handles pickup scheduling rules and validates requested pickup times
    public class SchedulingService
    {
        private readonly BakeryDataService dataService;
        private readonly ProductService productService;

        public SchedulingService(BakeryDataService service, ProductService products)
        {
            dataService = service;
            productService = products;
        }

        //finds the required preparation time for all products in the cart
        //if one product requires 48 hours, the entire order needs 48 hours
        private int GetRequiredLeadTime(IEnumerable<OrderItem> items)
        {
            bool requiresExtendedTime = false;

            foreach (OrderItem item in items)
            {
                Product? product =
                    productService.GetProductById(item.ProductId);

                if (product == null)
                {
                    throw new ArgumentException(
                        $"Product not found: {item.ProductName}");
                }

                if (product.RequiresExtendedLeadTime)
                {
                    requiresExtendedTime = true;
                }
            }

            //read lead times from the saved bakery settings
            BakerySettings settings = dataService.LoadData().Settings;

            return requiresExtendedTime
                ? settings.BreadLeadTimeHours
                : settings.DefaultLeadTimeHours;
        }

        //calculates the earliest available pickup time for an order
        public DateTime GetEarliestPickupDateTime(
            IEnumerable<OrderItem> items,
            DateTime orderDate)
        {
            List<OrderItem> cartItems = items.ToList();

            if (cartItems.Count == 0)
            {
                throw new ArgumentException(
                    "The cart must contain at least one product.");
            }

            int leadTime = GetRequiredLeadTime(cartItems);

            //adds the required preparation time to the order date.
            DateTime earliestPickup = orderDate.AddHours(leadTime);

            //move pickup forward if it falls on a certain holiday
            while (IsBlockedPickupDate(earliestPickup.Date))
            {
                earliestPickup = earliestPickup.AddDays(1);
            }

            return earliestPickup;
        }

        //checks whether a requested pickup time follows all the scheduling rules
        public void ValidatePickupDateTime(
            IEnumerable<OrderItem> items,
            DateTime orderDate,
            DateTime pickupDateTime)
        {
            List<OrderItem> cartItems = items.ToList();

            if (cartItems.Count == 0)
            {
                throw new ArgumentException(
                    "The cart must contain at least one product.");
            }

            //finds the earliest time this particular cart can be picked up
            DateTime earliestPickup =
                GetEarliestPickupDateTime(cartItems, orderDate);

            if (pickupDateTime < earliestPickup)
            {
                throw new ArgumentException(
                    $"Pickup must be at or after {earliestPickup:g}.");
            }

            //read the maximum pickup window from saved settings
            BakerySettings settings = dataService.LoadData().Settings;

            DateTime latestPickup =
                orderDate.AddDays(settings.MaxPickupDaysAhead);

            if (pickupDateTime > latestPickup)
            {
                throw new ArgumentException(
                    $"Pickup cannot be more than " +
                    $"{settings.MaxPickupDaysAhead} days ahead.");
            }

            //does not allow pickup on Thanksgiving or Christmas
            if (IsBlockedPickupDate(pickupDateTime.Date))
            {
                throw new ArgumentException(
                    "Pickup is unavailable on Thanksgiving and Christmas Day.");
            }
        }

        //determines whether a date is Thanksgiving or Christmas
        private bool IsBlockedPickupDate(DateTime date)
        {
            //christmas is December 25 (every year)
            if (date.Month == 12 && date.Day == 25)
            {
                return true;
            }

            //Thanksgiving is the fourth Thursday in November (always)
            if (date.Month == 11)
            {
                DateTime firstDay = new DateTime(date.Year, 11, 1);

                int daysUntilThursday =
                    ((int)DayOfWeek.Thursday -
                    (int)firstDay.DayOfWeek + 7) % 7;

                DateTime firstThursday =
                    firstDay.AddDays(daysUntilThursday);

                DateTime thanksgiving =
                    firstThursday.AddDays(21);

                return date.Date == thanksgiving.Date;
            }

            return false;
        }
    }
}
