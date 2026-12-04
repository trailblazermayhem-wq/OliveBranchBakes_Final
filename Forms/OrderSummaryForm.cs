using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms;

public partial class OrderSummaryForm : Form
{
    public OrderSummaryForm()
    {
        InitializeComponent();
        BakeryTheme.Apply(this);
        FormNavigator.Register(this);
        FormClosed += (_, _) => FormNavigator.Show<WelcomeForm>();
        btnEdit.Click += (_, _) => FormNavigator.Show<CustomerOrderingForm>();
        btnAccount.Click += (_, _) => FormNavigator.Show<CustomerAccountForm>();
        btnBack.Click += (_, _) => FormNavigator.Show<WelcomeForm>();
    }
}
