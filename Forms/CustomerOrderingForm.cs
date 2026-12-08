using System.Text;
using System.Windows.Forms;
using OliveBranchBakes.Models;
using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms;

public partial class CustomerOrderingForm : Form
{
    //provides access to the saved bakery information
    private readonly BakeryDataService dataService;

    //provides access to the bakery products
    private readonly ProductService productService;

    //handles which products are available for the selected pickup date
    private readonly MenuService menuService;

    //handles the bakery's pickup scheduling rules
    private readonly SchedulingService schedulingService;

    public CustomerOrderingForm()
    {
        InitializeComponent();
        BakeryTheme.Apply(this);
        FormNavigator.Register(this);

        //connects the ordering screen to the saved bakery information
        dataService = new BakeryDataService();
        productService = new ProductService(dataService);
        menuService = new MenuService(productService);
        schedulingService = new SchedulingService(dataService, productService);

        //changes the pickup selector to include both a date and time
        dtpPickup.Format = DateTimePickerFormat.Custom;
        dtpPickup.CustomFormat = "MM/dd/yyyy hh:mm tt";
        dtpPickup.ShowUpDown = true;
        dtpPickup.Value = CurrentOrderSession.PickupDateTime;

        //makes room to display the current cart
        lblNotice.Location = new System.Drawing.Point(30, 400);
        lblNotice.Size = new System.Drawing.Size(650, 100);
        lblNotice.TextAlign = System.Drawing.ContentAlignment.TopLeft;

        //moves the buttons below the cart display
        btnAddToOrder.Location = new System.Drawing.Point(30, 510);
        btnSummary.Location = new System.Drawing.Point(235, 510);
        btnAccount.Location = new System.Drawing.Point(460, 510);
        btnBack.Location = new System.Drawing.Point(30, 570);
        ClientSize = new System.Drawing.Size(760, 620);

        //loads the available bakery products
        RefreshProducts();

        //displays the current cart
        RefreshCartDisplay();

        //updates the menu when the pickup date changes
        dtpPickup.ValueChanged += (_, _) =>
        {
            SaveFormSelections();
            RefreshProducts();
            RefreshCartDisplay();
        };

        //adds the selected product to the cart
        btnAddToOrder.Click += (_, _) => AddSelectedProduct();

        //opens the order summary
        btnSummary.Click += (_, _) =>
        {
            SaveFormSelections();

            if (CurrentOrderSession.Items.Count == 0)
            {
                MessageBox.Show(
                    "Please add at least one product before viewing the summary.",
                    "Empty Cart",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            FormNavigator.Show<OrderSummaryForm>();
        };

        //opens the customer account screen
        btnAccount.Click += (_, _) =>
        {
            SaveFormSelections();
            FormNavigator.Show<CustomerAccountForm>();
        };

        //returns to the welcome screen
        btnBack.Click += (_, _) =>
        {
            SaveFormSelections();
            FormNavigator.Show<WelcomeForm>();
        };

        FormClosed += (_, _) => FormNavigator.Show<WelcomeForm>();
    }

    //loads products available on the selected pickup date
    private void RefreshProducts()
    {
        DateOnly pickupDate = DateOnly.FromDateTime(dtpPickup.Value);

        var availableProducts = menuService.GetAvailableProducts(pickupDate);

        cboProduct.DataSource = null;
        cboProduct.DataSource = availableProducts;
        cboProduct.DisplayMember = "Name";
        cboProduct.ValueMember = "ProductID";

        if (availableProducts.Count == 0)
            lblIntro.Text = "No products are available for this pickup date.";
        else
            lblIntro.Text = "Choose a bakery item, select a quantity, and add it to your order.";
    }

    //adds the selected product and quantity to the shared cart
    private void AddSelectedProduct()
    {
        if (cboProduct.SelectedItem is not Product selectedProduct)
        {
            MessageBox.Show(
                "Please select a bakery product.",
                "Product Required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        int quantity = (int)numQuantity.Value;

        try
        {
            //adds the product or increases its existing cart quantity
            CurrentOrderSession.AddProduct(selectedProduct, quantity);

            //saves the pickup date and order notes
            SaveFormSelections();

            //updates the cart display
            RefreshCartDisplay();

            MessageBox.Show(
                $"{quantity} x {selectedProduct.Name} added to your order.",
                "Product Added",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(
                ex.Message,
                "Unable to Add Product",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    //saves the customer's current form selections
    private void SaveFormSelections()
    {
        CurrentOrderSession.PickupDateTime = dtpPickup.Value;
        CurrentOrderSession.Notes = txtNotes.Text;
    }

    //displays the products, quantities, subtotal, and earliest pickup time
    private void RefreshCartDisplay()
    {
        StringBuilder summary = new StringBuilder();

        summary.AppendLine("CURRENT CART");

        if (CurrentOrderSession.Items.Count == 0)
        {
            summary.AppendLine("Your cart is currently empty.");
        }
        else
        {
            foreach (OrderItem item in CurrentOrderSession.Items)
            {
                summary.AppendLine(
                    $"{item.Quantity} x {item.ProductName} - {item.LineTotal:C}");
            }

            decimal subtotal = CurrentOrderSession.Items.Sum(
                item => item.LineTotal);

            summary.AppendLine($"Subtotal: {subtotal:C}");

            DateTime earliestPickup =
                schedulingService.GetEarliestPickupDateTime(
                    CurrentOrderSession.Items,
                    DateTime.Now);

            summary.AppendLine($"Earliest pickup: {earliestPickup:g}");
        }

        lblNotice.Text = summary.ToString();
    }
}