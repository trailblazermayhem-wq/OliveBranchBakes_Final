using OliveBranchBakes.Services;

namespace OliveBranchBakes.Forms;

public partial class LoginAdmin : Form
{
    public LoginAdmin()
    {
        InitializeComponent();
        BakeryTheme.Apply(this);
        FormNavigator.Register(this);
        FormClosed += (_, _) => FormNavigator.Show<WelcomeForm>();
        btnLogin.Click += (_, _) =>
        {
            MessageBox.Show(
                "Authentication is not implemented. Opening the admin console preview only.",
                "Prototype Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormNavigator.Show<AdminConsoleForm>();
        };
        btnBack.Click += (_, _) => FormNavigator.Show<WelcomeForm>();
    }
}
