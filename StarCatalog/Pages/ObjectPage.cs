using Microsoft.Maui.Controls;
using StarCatalog.Models;
using StarCatalog.Services;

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
                new Image
                {
                    Source = ImageHelper.GetAstroObjectImage(astroObject),
                    HeightRequest = 220,
                    Aspect = Aspect.AspectFit,
                    HorizontalOptions = LayoutOptions.Start
                },
                PageHelpers.MakeLabel("Category: " + astroObject.Category),
                PageHelpers.MakeLabel($"Distance: {astroObject.DistanceLy:0.##} light-years"),
                PageHelpers.MakeLabel(astroObject.Details)
            }
        };
    }
}
