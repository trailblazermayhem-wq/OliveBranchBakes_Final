using System;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using OliveBranchBakes.Models;
using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms
{
    //displays the signed-in customer's saved orders
    public class CustomerOrderHistoryForm : Form
    {
        //provides access to saved bakery orders
        private readonly OrderService orderService;

        //displays the customer's order history
        private readonly TextBox txtOrders = new();

        //returns the customer to the account screen
        private readonly Button btnBack = new();

        public CustomerOrderHistoryForm()
        {
            //connects the screen to the saved bakery information
            orderService = new OrderService(new BakeryDataService());

            //sets up the order history screen
            Text = "My Orders";
            ClientSize = new Size(760, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            //creates the heading
            Label lblHeading = new Label
            {
                Text = "MY ORDER HISTORY",
                Location = new Point(30, 20),
                Size = new Size(680, 40),
                Font = new Font("Segoe UI", 16, FontStyle.Bold)
            };

            //creates the order history display
            txtOrders.Location = new Point(30, 80);
            txtOrders.Size = new Size(690, 390);
            txtOrders.Multiline = true;
            txtOrders.ReadOnly = true;
            txtOrders.ScrollBars = ScrollBars.Vertical;
            txtOrders.Font = new Font("Segoe UI", 10);
            txtOrders.TabIndex = 0;

            //creates the back button
            btnBack.Text = "Back to Account";
            btnBack.Location = new Point(30, 490);
            btnBack.Size = new Size(200, 45);
            btnBack.Click += (_, _) =>
                FormNavigator.Show<CustomerAccountForm>();

            //adds the controls to the screen
            Controls.Add(lblHeading);
            Controls.Add(txtOrders);
            Controls.Add(btnBack);

            //registers the screen with the form navigator
            FormNavigator.Register(this);

            //loads the customer's orders
            LoadCustomerOrders();

            //refreshes the order history whenever the screen is opened
            Activated += (_, _) => LoadCustomerOrders();

            //returns to the welcome screen when the form closes
            FormClosed += (_, _) =>
                FormNavigator.Show<WelcomeForm>();
        }

        //loads only the orders belonging to the signed-in customer
        private void LoadCustomerOrders()
        {
            //checks whether a customer is signed in
            if (CurrentOrderSession.CustomerID == null)
            {
                txtOrders.Text =
                    "Please sign in to view your order history.";
                return;
            }

            //finds orders belonging to the signed-in customer
            var customerOrders = orderService.GetAllOrders()
                .Where(order =>
                    order.CustomerID == CurrentOrderSession.CustomerID)
                .OrderByDescending(order => order.OrderDate)
                .ToList();

            if (customerOrders.Count == 0)
            {
                txtOrders.Text =
                    "You have not placed any orders yet.";
                return;
            }

            //builds the order history display
            StringBuilder summary = new StringBuilder();

            foreach (Order order in customerOrders)
            {
                summary.AppendLine($"ORDER #{order.OrderId}");
                summary.AppendLine($"Date: {order.OrderDate:g}");
                summary.AppendLine($"Pickup: {order.PickupDateTime:g}");
                summary.AppendLine($"Status: {order.Status}");
                summary.AppendLine($"Total: {order.Total:C}");
                summary.AppendLine("Items:");

                foreach (OrderItem item in order.Items)
                {
                    summary.AppendLine(
                        $"  {item.Quantity} x {item.ProductName}");
                }

                summary.AppendLine();
                summary.AppendLine("----------------------------------------");
                summary.AppendLine();
            }

            txtOrders.Text = summary.ToString();
        }
    }
}