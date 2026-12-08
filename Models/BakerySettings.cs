using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakes.Models
{
    //stores bakery-wide settings used by the ordering system
    //these values are saved with the rest of the bakery data
    public class BakerySettings
    {
        //the sales tax rate, 0.085 means 8.5%
        public decimal TaxRate { get; set; } = 0.085m;

        //the standard minimum pickup lead time, in hours
        public int DefaultLeadTimeHours { get; set; } = 24;

        //variant card: lead times "2"
        //the minimum pickup lead time for sourdough and other yeast breads
        public int BreadLeadTimeHours { get; set; } = 48;

        //the max number of days ahead a customer can schedule a pickup
        public int MaxPickupDaysAhead { get; set; } = 30;
    }
}
