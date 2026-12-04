using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms;

public partial class CustomerAccountForm : Form
{
    public CustomerAccountForm()
    {
        InitializeComponent();
        BakeryTheme.Apply(this);
        FormNavigator.Register(this);
        FormClosed += (_, _) => FormNavigator.Show<WelcomeForm>();
        btnSignIn.Click += (_, _) => MessageBox.Show(
            "Customer account sign-in will be implemented in a later phase.",
            "Prototype Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
        btnContinue.Click += (_, _) => FormNavigator.Show<CustomerOrderingForm>();
        btnBack.Click += (_, _) => FormNavigator.Show<WelcomeForm>();
    }
}
