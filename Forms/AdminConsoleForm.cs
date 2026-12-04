using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms;

public partial class AdminConsoleForm : Form
{
    public AdminConsoleForm()
    {
        InitializeComponent();
        BakeryTheme.Apply(this);
        FormNavigator.Register(this);
        FormClosed += (_, _) => FormNavigator.Show<WelcomeForm>();
        btnOrders.Click += (_, _) => FormNavigator.Show<CustomerOrderingForm>();
        btnSummary.Click += (_, _) => FormNavigator.Show<OrderSummaryForm>();
        btnBack.Click += (_, _) => FormNavigator.Show<WelcomeForm>();
    }
}
