using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms;

public partial class CustomerOrderingForm : Form
{
    public CustomerOrderingForm()
    {
        InitializeComponent();
        BakeryTheme.Apply(this);
        FormNavigator.Register(this);
        FormClosed += (_, _) => FormNavigator.Show<WelcomeForm>();
        btnAddToOrder.Click += (_, _) => MessageBox.Show(
            "This is a nonfunctional Phase 2 prototype. Your selection has not been saved.",
            "Prototype Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
        btnSummary.Click += (_, _) => FormNavigator.Show<OrderSummaryForm>();
        btnAccount.Click += (_, _) => FormNavigator.Show<CustomerAccountForm>();
        btnBack.Click += (_, _) => FormNavigator.Show<WelcomeForm>();
    }
}
