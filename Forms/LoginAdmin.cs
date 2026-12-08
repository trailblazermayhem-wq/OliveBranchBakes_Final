using System;
using System.Windows.Forms;
using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms;

public partial class LoginAdmin : Form
{
    //stores the demonstration administrator login
    private const string AdminUsername = "admin";
    private const string AdminPassword = "BakeryAdmin2026!";

    public LoginAdmin()
    {
        InitializeComponent();
        BakeryTheme.Apply(this);
        FormNavigator.Register(this);

        //updates the login instructions
        lblIntro.Text = "Enter administrator credentials to manage bakery orders.";

        //updates the login button
        btnLogin.Text = "Sign In";
        btnLogin.Click += (_, _) => AuthenticateAdmin();

        //returns to the welcome screen
        btnBack.Click += (_, _) =>
            FormNavigator.Show<WelcomeForm>();

        //returns to the welcome screen when the form closes
        FormClosed += (_, _) =>
            FormNavigator.Show<WelcomeForm>();
    }

    //checks the administrator's login information
    private void AuthenticateAdmin()
    {
        bool validUsername = string.Equals(
            txtUsername.Text.Trim(),
            AdminUsername,
            StringComparison.OrdinalIgnoreCase);

        bool validPassword = txtPassword.Text == AdminPassword;

        if (!validUsername || !validPassword)
        {
            MessageBox.Show(
                "The username or password is incorrect.",
                "Login Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            txtPassword.Clear();
            return;
        }

        //clears the password after successful authentication
        txtPassword.Clear();

        MessageBox.Show(
            "Administrator sign-in successful.",
            "Welcome",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        //opens the administrator dashboard
        FormNavigator.Show<AdminConsoleForm>();
    }
}