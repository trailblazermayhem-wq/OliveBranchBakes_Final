using System;
using System.Drawing;
using System.Windows.Forms;
using OliveBranchBakes.Models;
using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms;

public partial class CustomerAccountForm : Form
{
    //provides access to customer account operations
    private readonly AccountService accountService;

    //provides the fields used to register a customer
    private readonly Label lblName = new();
    private readonly TextBox txtName = new();
    private readonly Label lblPhone = new();
    private readonly TextBox txtPhone = new();

    //provides the button used to create a customer account
    private readonly Button btnRegister = new();

    //provides the button used to view customer orders
    private readonly Button btnOrderHistory = new();

    public CustomerAccountForm()
    {
        InitializeComponent();
        BakeryTheme.Apply(this);
        FormNavigator.Register(this);

        //connects the account screen to the saved bakery information
        accountService = new AccountService(new BakeryDataService());

        //updates the introduction
        lblIntro.Text = "Sign in to your account or create a new customer account.";

        //sets up the customer name field
        lblName.Text = "Full name";
        lblName.Location = new Point(34, 120);
        lblName.Size = new Size(170, 28);

        txtName.Location = new Point(210, 116);
        txtName.Size = new Size(400, 30);
        txtName.TabIndex = 0;

        //sets up the customer phone field
        lblPhone.Text = "Phone number";
        lblPhone.Location = new Point(34, 164);
        lblPhone.Size = new Size(170, 28);

        txtPhone.Location = new Point(210, 160);
        txtPhone.Size = new Size(400, 30);
        txtPhone.TabIndex = 1;

        //moves the existing email field
        lblEmail.Location = new Point(34, 208);
        txtEmail.Location = new Point(210, 204);
        txtEmail.TabIndex = 2;

        //moves the existing password field
        lblPassword.Location = new Point(34, 252);
        txtPassword.Location = new Point(210, 248);
        txtPassword.TabIndex = 3;

        //sets up the registration button
        btnRegister.Text = "Create Account";
        btnRegister.Location = new Point(34, 310);
        btnRegister.Size = new Size(200, 48);
        btnRegister.TabIndex = 4;
        btnRegister.Click += (_, _) => RegisterCustomer();

        //sets up the sign-in button
        btnSignIn.Text = "Sign In";
        btnSignIn.Location = new Point(254, 310);
        btnSignIn.Size = new Size(200, 48);
        btnSignIn.TabIndex = 5;
        btnSignIn.Click += (_, _) => SignInCustomer();

        //sets up the continue button
        btnContinue.Location = new Point(474, 310);
        btnContinue.Size = new Size(220, 48);
        btnContinue.TabIndex = 6;
        btnContinue.Click += (_, _) =>
            FormNavigator.Show<CustomerOrderingForm>();

        //moves the back button
        btnBack.Location = new Point(34, 380);
        btnBack.TabIndex = 7;
        btnBack.Click += (_, _) =>
            FormNavigator.Show<WelcomeForm>();

        //adds the new name and phone controls to the screen
        Controls.Add(lblName);
        Controls.Add(txtName);
        Controls.Add(lblPhone);
        Controls.Add(txtPhone);
        Controls.Add(btnRegister);

        //sets up the order history button
        btnOrderHistory.Text = "My Orders";
        btnOrderHistory.Location = new Point(474, 380);
        btnOrderHistory.Size = new Size(220, 46);
        btnOrderHistory.Click += (_, _) =>
            FormNavigator.Show<CustomerOrderHistoryForm>();

        //adds the order history button to the screen
        Controls.Add(btnOrderHistory);

        btnBack.Location = new Point(34, 440);

        //returns to the welcome screen when the form closes
        FormClosed += (_, _) => FormNavigator.Show<WelcomeForm>();
    }

    //registers a new customer account
    private void RegisterCustomer()
    {
        try
        {
            //creates the account using the entered customer information
            Customer customer = accountService.RegisterCustomer(
                txtName.Text,
                txtEmail.Text,
                txtPhone.Text,
                txtPassword.Text);

            //saves the signed-in customer's information for the order
            SetCurrentCustomer(customer);

            //clears the password field after registration
            txtPassword.Clear();

            lblIntro.Text = $"Welcome, {customer.Name}! Your account was created.";

            MessageBox.Show(
                "Your account was created successfully. You are now signed in.",
                "Account Created",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(
                ex.Message,
                "Unable to Create Account",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Your account could not be saved:\n{ex.Message}",
                "Account Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    //signs in an existing customer
    private void SignInCustomer()
    {
        //checks the entered email and password
        Customer? customer = accountService.AuthenticateCustomer(
            txtEmail.Text,
            txtPassword.Text);

        if (customer == null)
        {
            MessageBox.Show(
                "The email address or password is incorrect.",
                "Sign In Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        //saves the signed-in customer's information for the order
        SetCurrentCustomer(customer);

        //clears the password field after sign-in
        txtPassword.Clear();

        lblIntro.Text = $"Welcome back, {customer.Name}!";

        MessageBox.Show(
            $"Welcome back, {customer.Name}!",
            "Sign In Successful",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    //stores the signed-in customer's information for future orders
    private void SetCurrentCustomer(Customer customer)
    {
        CurrentOrderSession.CustomerID = customer.CustomerId;
        CurrentOrderSession.CustomerName = customer.Name;
        CurrentOrderSession.CustomerPhone = customer.Phone;
    }
}
