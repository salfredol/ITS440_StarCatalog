using Microsoft.Maui.Controls;
using StarCatalog.Models;

namespace StarCatalog.Pages;

public class ObjectPage : ContentPage
{
    public ObjectPage(AstroObject astroObject)
    {
        Title = astroObject.Name;

        Content = new VerticalStackLayout
        {
            Padding = 16,
            Spacing = 10,
            Children =
            {
                PageHelpers.MakeHeading(astroObject.Name),
                PageHelpers.MakeLabel("Category: " + astroObject.Category),
                PageHelpers.MakeLabel($"Distance: {astroObject.DistanceLy:0.##} light-years"),
                PageHelpers.MakeLabel(astroObject.Details)
            }
        };
    }
}
