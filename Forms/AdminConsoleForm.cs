using System;
using System.Drawing;
using System.Windows.Forms;
using OliveBranchBakes.Models;
using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms;

public partial class AdminConsoleForm : Form
{
    //provides access to saved bakery orders
    private readonly OrderService orderService;

    //displays the saved customer orders
    private readonly DataGridView dgvOrders = new();

    //allows the administrator to select an order status
    private readonly ComboBox cboStatus = new();

    public AdminConsoleForm()
    {
        InitializeComponent();
        BakeryTheme.Apply(this);
        FormNavigator.Register(this);

        //connects the admin screen to saved bakery information
        orderService = new OrderService(new BakeryDataService());

        //sets up the order list
        dgvOrders.Location = new Point(30, 115);
        dgvOrders.Size = new Size(690, 270);
        dgvOrders.ReadOnly = true;
        dgvOrders.AllowUserToAddRows = false;
        dgvOrders.AllowUserToDeleteRows = false;
        dgvOrders.MultiSelect = false;
        dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvOrders.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;
        dgvOrders.RowHeadersVisible = false;

        //allows the admin to scroll through all saved orders
        dgvOrders.ScrollBars = ScrollBars.Both;

        //adds the order information columns
        dgvOrders.Columns.Add("OrderId", "Order #");
        dgvOrders.Columns.Add("Customer", "Customer");
        dgvOrders.Columns.Add("Phone", "Phone");
        dgvOrders.Columns.Add("Pickup", "Pickup");
        dgvOrders.Columns.Add("Total", "Total");
        dgvOrders.Columns.Add("Status", "Status");


        //sets up the status choices without automatically selecting one
        //positions the status dropdown below the instructions
        cboStatus.Location = new Point(180, 425);
        cboStatus.Size = new Size(200, 32);
        cboStatus.BringToFront();
        cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cboStatus.DataSource = Enum.GetValues(typeof(OrderStatus));
        cboStatus.SelectedIndex = -1;

        //updates the existing buttons
        btnOrders.Text = "Refresh Orders";
        btnOrders.Location = new Point(30, 475);
        btnOrders.Size = new Size(200, 45);
        btnOrders.Click += (_, _) => LoadOrders();

        btnSummary.Text = "Update Selected Order";
        btnSummary.Location = new Point(250, 475);
        btnSummary.Size = new Size(220, 45);
        btnSummary.Click += (_, _) => UpdateSelectedOrder();

        btnBack.Text = "Back to Welcome";
        btnBack.Location = new Point(490, 475);
        btnBack.Size = new Size(190, 45);
        btnBack.Click += (_, _) =>
            FormNavigator.Show<WelcomeForm>();

        //explains how to update customer orders
        lblIntro.Text = "Review customer orders and update their status.";
        lblPanel.Text = "Choose a status below, then click Update Selected Order.";
        lblPanel.Location = new Point(30, 390);
        lblPanel.Size = new Size(690, 30);
        lblPanel.TextAlign = ContentAlignment.MiddleLeft;

        //adds the new controls to the admin screen
        Controls.Add(dgvOrders);
        Controls.Add(cboStatus);

        ClientSize = new Size(760, 550);

        //loads orders whenever the admin screen is opened
        Activated += (_, _) => LoadOrders();

        //loads the saved orders when the screen is created
        LoadOrders();

        //returns to the welcome screen when the form closes
        FormClosed += (_, _) =>
            FormNavigator.Show<WelcomeForm>();
    }

    //loads all saved orders into the admin order list
    private void LoadOrders()
    {
        dgvOrders.Rows.Clear();

        //gets the latest saved orders
        var orders = orderService.GetAllOrders();

        foreach (Order order in orders)
        {
            //adds the order information to the list
            int rowIndex = dgvOrders.Rows.Add(
                order.OrderId,
                order.CustomerName,
                order.CustomerPhone,
                order.PickupDateTime.ToString("g"),
                order.Total.ToString("C"),
                order.Status.ToString());

            //keeps the complete order attached to its row
            dgvOrders.Rows[rowIndex].Tag = order;
        }

        lblIntro.Text = $"Saved customer orders: {orders.Count}";
    }

    //updates the status of the selected customer order
    private void UpdateSelectedOrder()
    {
        if (dgvOrders.CurrentRow?.Tag is not Order selectedOrder)
        {
            MessageBox.Show(
                "Please select an order first.",
                "No Order Selected",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        if (cboStatus.SelectedItem is not OrderStatus newStatus)
        {
            MessageBox.Show(
                "Please select a valid order status.",
                "Status Required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        try
        {
            //saves the selected status to the bakery data file
            orderService.UpdateOrderStatus(
                selectedOrder.OrderId,
                newStatus);

            //reloads the order list with the saved status
            LoadOrders();

            //clears the status selection so another update requires a new choice
            cboStatus.SelectedIndex = -1;

            MessageBox.Show(
                $"Order #{selectedOrder.OrderId} was updated to {newStatus}.",
                "Order Updated",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"The order status could not be updated:\n{ex.Message}",
                "Update Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
