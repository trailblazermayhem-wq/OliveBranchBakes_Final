namespace OliveBranchBakes.Models;

// Bakery Customer and their account information

public class Customer
{
    //CustomerId identifies each customer
    public int CustomerId { get; set; }

    //Name stores the customer's name
    public string Name { get; set; } = string.Empty;

    //Stores the customer's email address
    public string Email { get; set; } = string.Empty;

    //Phone stores the customer's phone number
    public string Phone {  get; set; } = string.Empty;

    //FullName combines the customer's name for display purposes
    public string FullName => Name;

    //PasswordHash stores the hashed password, never the the original password
    public string PasswordHash { get; set; } = string.Empty;

    //PasswordSalt stores the unique salt used when hashing the password
    public string PasswordSalt { get; set; } = string.Empty;
}
