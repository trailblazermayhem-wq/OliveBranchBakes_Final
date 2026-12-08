using OliveBranchBakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakes.Services
{
    //handles customer registration, password security, and sign-in
    public class AccountService
    {
        private readonly BakeryDataService dataService;
        private readonly BakeryData data;

        //load existing customers when the account service is created
        public AccountService(BakeryDataService service)
        {
            dataService = service;
            data = dataService.LoadData();
        }

        //registers a new customer and saves their account
        public Customer RegisterCustomer(
            string name,
            string email,
            string phone,
            string password)
        {
            //makes sure required information was entered
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Customer name is required.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email address is required.");

            if (string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException("Phone number is required.");

            //check that the email address has a valid format
            try
            {
                MailAddress address = new MailAddress(email);

                if (address.Address != email.Trim())
                    throw new ArgumentException("Enter a valid email address.");
            }
            catch (FormatException)
            {
                throw new ArgumentException("Enter a valid email address.");
            }

            //email addresses must be unique, regardless of capitalization
            bool emailExists = data.Customers.Any(customer =>
                string.Equals(
                    customer.Email,
                    email.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (emailExists)
                throw new ArgumentException(
                    "An account with this email address already exists.");

            //check the password requirements
            ValidatePassword(password);

            //generate a unique random salt and secure password hash
            string salt;
            string passwordHash = CreatePasswordHash(password, out salt);

            //create the new customer account
            Customer customer = new Customer
            {
                CustomerId = data.Customers.Count == 0
                    ? 1
                    : data.Customers.Max(c => c.CustomerId) + 1,

                Name = name.Trim(),
                Email = email.Trim(),
                Phone = phone.Trim(),

                //store only the hash and salt, never the actual password
                PasswordHash = passwordHash,
                PasswordSalt = salt
            };

            //add the customer and save the updated bakery data
            data.Customers.Add(customer);
            dataService.SaveData(data);

            return customer;
        }

        //checks whether a password meets the bakery's requirements
        private void ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
            {
                throw new ArgumentException(
                    "Password must contain at least 8 characters.");
            }

            if (!password.Any(char.IsDigit))
            {
                throw new ArgumentException(
                    "Password must contain at least one number.");
            }
        }

        //creates a secure salted password hash
        private string CreatePasswordHash(
            string password,
            out string salt)
        {
            //generates a new random salt for this customer
            byte[] saltBytes = RandomNumberGenerator.GetBytes(16);

            //converts the salt into a string for storage
            salt = Convert.ToBase64String(saltBytes);

            //uses PBKDF2 with SHA-256 to derive the password hash
            byte[] hashBytes = Rfc2898DeriveBytes.Pbkdf2(
                password,
                saltBytes,
                100000,
                HashAlgorithmName.SHA256,
                32);

            return Convert.ToBase64String(hashBytes);
        }

        //finds a customer by email and verifies their password.
        //returns the customer if sign-in succeeds; otherwise returns null
        public Customer? AuthenticateCustomer(
            string email,
            string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrEmpty(password))
            {
                return null;
            }

            //finds the account without considering email capitalization
            Customer? customer = data.Customers.FirstOrDefault(c =>
                string.Equals(
                    c.Email,
                    email.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (customer == null)
                return null;

            //convert the saved salt back into bytes
            byte[] saltBytes;

            try
            {
                saltBytes = Convert.FromBase64String(customer.PasswordSalt);
            }
            catch (FormatException)
            {
                return null;
            }

            //recalculates the hash using the entered password and saved salt
            byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                saltBytes,
                100000,
                HashAlgorithmName.SHA256,
                32);

            byte[] savedHash;

            try
            {
                savedHash = Convert.FromBase64String(customer.PasswordHash);
            }
            catch (FormatException)
            {
                return null;
            }

            //compares the hashes safely without comparing plaintext passwords
            bool passwordMatches =
                CryptographicOperations.FixedTimeEquals(
                    enteredHash,
                    savedHash);

            return passwordMatches ? customer : null;
        }

        //returns the customers currently loaded by this service
        public List<Customer> GetAllCustomers()
        {
            return data.Customers;
        }
    } 
}

