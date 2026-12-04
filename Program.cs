using OliveBranchBakes.Forms;

namespace OliveBranchBakes;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new WelcomeForm());
    }
}
