using OliveBranchBakes.Forms;
using OliveBranchBakes.Services;

namespace OliveBranchBakes;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        //loads the bakery's saved information
        BakeryDataService dataService = new BakeryDataService();

        //connects to the saved product information
        ProductService productService = new ProductService(dataService);

        //adds the initial bakery products if the menu is empty
        BakeryProductCatalog.LoadInitialProducts(productService);

        //opens the welcome screen
        Application.Run(new WelcomeForm());
    }
}
