using Microsoft.Maui.Controls;

namespace StarCatalog.Pages
{
    public class MainTabbedPage : TabbedPage
    {
        public MainTabbedPage()
        {
            Children.Add(new NavigationPage(new CatalogPage())
            {
                Title = "Catalog"
            });

            Children.Add(new NavigationPage(new ComparisonPage())
            {
                Title = "Compare"
            });

            Children.Add(new NavigationPage(new ConstellationPage())
            {
                Title = "Constellations"
            });

            Children.Add(new NavigationPage(new AstronomicalForecastPage())
            {
                Title = "Forecast"
            });

            Children.Add(new NavigationPage(new AccountPage())
            {
                Title = "Account"
            });

            // Only admins can see this
            if (App.CurrentUser?.IsAdmin == true)
            {
                Children.Add(new NavigationPage(new AdminPanelPage())
                {
                    Title = "Admin Panel"
                });

                Children.Add(new NavigationPage(new BookmarkManagementPage())
                {
                    Title = "Bookmark Management"
                });
                Children.Add(new NavigationPage(new ActivityLogPage())
                {
                    Title = "Activity Log"
                });
            }
        }
    }
}