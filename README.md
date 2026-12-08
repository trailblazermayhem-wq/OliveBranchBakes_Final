# Olive Branch Bakes — Phase 3


# Project Overview
Olive Branch Bakes is a C# Windows Forms application that helps a small bakery manage customer accounts, products, orders, and pickup scheduling.
Customers can browse products, create accounts, place orders, choose pickup dates, and view their order history. Administrators can view orders and update their statuses.

## Features
# Customer Features
- Browse bakery products
- Create an account and sign in
- Add products to a cart
- Select pickup dates and times
- Add order notes
- Review order totals
- Submit orders
- View order history


# Administrator Features
- Administrator login
- View customer orders
- Update order statuses
- Refresh the order list


# Business Rules
- 15 regular bakery products and a seasonal King Cake
- 24-hour standard preparation time
- 48-hour preparation time for sourdough and designated yeast breads
- Maximum 30-day advance scheduling
- No pickups on Thanksgiving or December 25
- Every 13th cookie or muffin is free
- 8.5% sales tax


# Technologies Used
- C#
- Windows Forms
- .NET
- JSON data storage
- GitHub


# Project Structure
Folders: 1. forms, 2. models, 3. services, 4. assets, 5. documentation
Their purpose was 1. applicatio screens, 2. customer, product, and order classes
3. application logic and operations, 4. images and resources, 5. project documentation

# Main Services
- AccountService – Customer registration and sign-in
- BakeryDataService – Loads and saves data
- BakeryProductCatalog – Provides bakery products
- MenuService – Manages product availability
- OrderService – Processes and manages orders
- PricingService – Calculates order totals
- SchedulingService – Checks pickup requirements
- CurrentOrderSession – Maintains the current cart
- FormNavigator – Handles screen navigation
- BakeryTheme – Applies application styling


# Data Storage and Security
The application saves customer, product, and order information in JSON files. Customer passwords are protected using salted PBKDF2 password hashing.

Administrator credentials are currently stored in the application code for demonstration purposes.

# Documentation
Additional documentation is available in the Documentation folder.
- ArchitectureAndDesign.md – Explains the project structure and object-oriented design.
- NavigationDiagram.md – Shows the application's screen navigation.

# Testing
The application was tested for product browsing, customer accounts, cart management, pricing calculations, pickup scheduling, order submission, data persistence, order history, and administrator status updates.

# Future Improvements
- Improve administrator login security
- Add automated unit tests
- Use database storage
- Add administrative reporting features