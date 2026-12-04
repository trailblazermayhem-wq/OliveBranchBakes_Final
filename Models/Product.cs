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

    //isSeasonal identifies whether or not the product is seasonal
    public bool isSeasonal { get; set; }

    //SeasonStartDate is the first date the seasonal product can be ordered
    public DateOnly? SeasonStartDate { get; set; }

    //SeasonEndDate is the last date the prdouct can be ordered
    public DateOnly? SeasonEndDate { get; set; }
}
