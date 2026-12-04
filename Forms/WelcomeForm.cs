using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms;

public partial class WelcomeForm : Form
{
    public WelcomeForm()
    {
        InitializeComponent();
        BakeryTheme.Apply(this);
        FormNavigator.Register(this);
        btnOrder.Click += (_, _) => FormNavigator.Show<CustomerOrderingForm>();
        btnAccount.Click += (_, _) => FormNavigator.Show<CustomerAccountForm>();
        btnAdmin.Click += (_, _) => FormNavigator.Show<LoginAdmin>();
        btnExit.Click += (_, _) => Close();
    }
}
