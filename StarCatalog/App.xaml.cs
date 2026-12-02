using Microsoft.Extensions.DependencyInjection;

namespace StarCatalog
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new Pages.MainTabbedPage();
        }
    }
}