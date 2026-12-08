using System;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using OliveBranchBakes.Models;
using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms;

public partial class OrderSummaryForm : Form
{
    //provides access to the saved bakery information
    private readonly BakeryDataService dataService;

    //handles the bakery order operations
    private readonly OrderService orderService;

    //handles the order pricing calculations
    private readonly PricingService pricingService;

    //provides the button used to submit the order
    private readonly Button btnPlaceOrder = new();

    //displays the order summary in a scrollable area
    private readonly TextBox txtSummary = new();

    //stores whether the current order has already been submitted
    private bool orderSubmitted = false;

    public OrderSummaryForm()
    {
        InitializeComponent();
        BakeryTheme.Apply(this);
        FormNavigator.Register(this);

        //connects the summary screen to the bakery services
        dataService = new BakeryDataService();
        orderService = new OrderService(dataService);
        pricingService = new PricingService(
            dataService,
            new ProductService(dataService));

        //makes room for the complete order summary
        //sets up the scrollable order summary
        txtSummary.Location = new Point(34, 128);
        txtSummary.Size = new Size(680, 280);
        txtSummary.Multiline = true;
        txtSummary.ReadOnly = true;
        txtSummary.ScrollBars = ScrollBars.Vertical;
        txtSummary.WordWrap = true;
        txtSummary.Font = lblSummary.Font;
        txtSummary.BackColor = Color.White;
        txtSummary.TabIndex = 0;

        //replaces the original summary label
        Controls.Remove(lblSummary);
        Controls.Add(txtSummary);

        //sets up the place order button
        btnPlaceOrder.Text = "Place Order";
        btnPlaceOrder.Location = new Point(34, 430);
        btnPlaceOrder.Size = new Size(210, 48);
        btnPlaceOrder.Click += (_, _) => PlaceOrder();
        Controls.Add(btnPlaceOrder);

        //moves the existing navigation buttons
        btnEdit.Location = new Point(264, 430);
        btnAccount.Location = new Point(494, 430);
        btnBack.Location = new Point(34, 490);

        ClientSize = new Size(760, 550);

        //refreshes the summary when the customer returns to this screen
        Activated += (_, _) =>
        {
            if (CurrentOrderSession.Items.Count > 0)
                orderSubmitted = false;

            RefreshSummary();
        };

        //returns to the welcome screen when the form closes
        FormClosed += (_, _) => FormNavigator.Show<WelcomeForm>();

        //returns to the ordering screen
        btnEdit.Click += (_, _) => FormNavigator.Show<CustomerOrderingForm>();

        //opens the customer account screen
        btnAccount.Click += (_, _) => FormNavigator.Show<CustomerAccountForm>();

        //returns to the welcome screen
        btnBack.Click += (_, _) => FormNavigator.Show<WelcomeForm>();

        RefreshSummary();
    }

    //displays the customer's current order and calculated pricing
    private void RefreshSummary()
    {
        if (orderSubmitted && CurrentOrderSession.Items.Count == 0)
            return;

        if (CurrentOrderSession.Items.Count == 0)
        {
            txtSummary.Text = "Your cart is empty. Return to ordering to add products."; lblIntro.Text = "No order has been submitted.";
            btnPlaceOrder.Enabled = false;
            return;
        }

        btnPlaceOrder.Enabled = true;

        //creates a temporary order to calculate the current pricing
        Order order = CreateCurrentOrder();

        try
        {
            pricingService.CalculateOrderPricing(order);

            StringBuilder summary = new StringBuilder();

            summary.AppendLine("CUSTOMER INFORMATION");
            summary.AppendLine(
                $"Name: {order.CustomerName}");
            summary.AppendLine(
                $"Phone: {order.CustomerPhone}");
            summary.AppendLine();

            summary.AppendLine("ORDER ITEMS");

            foreach (OrderItem item in order.Items)
            {
                summary.AppendLine(
                    $"{item.Quantity} x {item.ProductName} - {item.LineTotal:C}");
            }

            summary.AppendLine();
            summary.AppendLine($"Pickup: {order.PickupDateTime:g}");
            summary.AppendLine(
                $"Notes: {(string.IsNullOrWhiteSpace(order.Notes) ? "None" : order.Notes)}");

            summary.AppendLine();
            summary.AppendLine($"Subtotal: {order.Subtotal:C}");
            summary.AppendLine($"Baker's Dozen Discount: -{order.DiscountAmount:C}");
            summary.AppendLine($"Fees: {order.Fees:C}");
            summary.AppendLine($"Tax (8.5%): {order.Tax:C}");
            summary.AppendLine($"TOTAL: {order.Total:C}");

            txtSummary.Text = summary.ToString();
            lblIntro.Text = "Review your order before submitting it.";
        }
        catch (ArgumentException ex)
        {
            txtSummary.Text = ex.Message;
            btnPlaceOrder.Enabled = false;
        }
    }

    //creates an order using the information currently in the shared cart
    private Order CreateCurrentOrder()
    {
        return new Order
        {
            CustomerID = CurrentOrderSession.CustomerID,
            CustomerName = string.IsNullOrWhiteSpace(
                CurrentOrderSession.CustomerName)
                ? "Guest"
                : CurrentOrderSession.CustomerName,
            CustomerPhone = CurrentOrderSession.CustomerPhone,
            Notes = CurrentOrderSession.Notes,
            OrderDate = DateTime.Now,
            PickupDateTime = CurrentOrderSession.PickupDateTime,

            //copies the cart items into the temporary order
            Items = CurrentOrderSession.Items.Select(item =>
                new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity
                }).ToList()
        };
    }

    //validates and saves the customer's completed order
    private void PlaceOrder()
    {
        if (CurrentOrderSession.Items.Count == 0)
        {
            MessageBox.Show(
                "Please add products before placing an order.",
                "Empty Cart",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        //creates the final order from the shared cart
        Order order = CreateCurrentOrder();

        try
        {
            //saves the order after checking its items, pricing, and pickup time
            orderService.AddOrder(order);

            //displays the saved order confirmation
            StringBuilder confirmation = new StringBuilder();

            confirmation.AppendLine("YOUR ORDER HAS BEEN SUBMITTED!");
            confirmation.AppendLine();
            confirmation.AppendLine($"Order Number: {order.OrderId}");
            confirmation.AppendLine($"Status: {order.Status}");
            confirmation.AppendLine($"Pickup: {order.PickupDateTime:g}");
            confirmation.AppendLine();
            confirmation.AppendLine($"Total Paid: {order.Total:C}");
            confirmation.AppendLine();
            confirmation.AppendLine("Thank you for ordering from Olive Branch Bakes!");

            txtSummary.Text = confirmation.ToString();
            lblIntro.Text = "Order successfully saved.";
            btnPlaceOrder.Enabled = false;

            //clears the cart after the order has been saved
            CurrentOrderSession.ClearCart();
            CurrentOrderSession.Notes = string.Empty;

            orderSubmitted = true;

            MessageBox.Show(
                $"Your order was saved successfully.\nOrder Number: {order.OrderId}",
                "Order Confirmed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(
                ex.Message,
                "Unable to Place Order",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"The order could not be saved:\n{ex.Message}",
                "Order Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}