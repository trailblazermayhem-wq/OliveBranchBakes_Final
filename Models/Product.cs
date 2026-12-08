namespace OliveBranchBakes.Models;

// Represents a bakery product that is available for order

public class Product
{
    //ProductID is a unique identification number for each product
    public int ProductID { get; set; }

    //Name is a product name ex. Apple Pie
    public string Name { get; set; } = string.Empty;

    //Description contains details about the product
    public string Description { get; set; } = string.Empty;

    //Category would be cake, pie, bread, seasonal treat, etc.
    public string Category {  get; set; } = string.Empty;

    //Price is the product price using decimal so there are accurate money calculations
    public decimal Price { get; set; }

    //IsSeasonal identifies whether or not the product is seasonal
    public bool IsSeasonal { get; set; }

    //IsActive determines whether or not the product is currently available for odering
    public bool IsActive { get; set; } = true;
    
    //IsAvailable allows products to be temporarily removed from ordering without deleting them
    public bool IsAvailable { get; set; } = true;

    //SeasonStartDate is the first date the seasonal product can be ordered
    public DateOnly? SeasonStartDate { get; set; }

    //SeasonEndDate is the last date the prdouct can be ordered
    public DateOnly? SeasonEndDate { get; set; }

    //identifies breads that require 48 hours of preparation
    public bool RequiresExtendedLeadTime { get; set; } = false;
}
