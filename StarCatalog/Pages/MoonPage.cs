using Microsoft.Maui.Controls;
using StarCatalog.Models;

namespace StarCatalog.Pages;

public class MoonPage : ContentPage
{
    public MoonPage(Moon moon)
    {
        Title = moon.Name;

        Content = new VerticalStackLayout
        {
            Padding = 16,
            Spacing = 10,
            Children =
            {
                PageHelpers.MakeHeading(moon.Name),
                PageHelpers.MakeLabel(moon.Details)
            }
        };
    }
}
