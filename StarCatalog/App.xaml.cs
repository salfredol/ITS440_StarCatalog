using Microsoft.Extensions.DependencyInjection;
using StarCatalog.Models;

namespace StarCatalog
{
    public partial class App : Application
    {
        public static UserAccount? CurrentUser { get; set; }

        public App()
        {
            InitializeComponent();
            MainPage = new Pages.LoginPage();
        }
    }
}