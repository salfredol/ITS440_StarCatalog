
using Microsoft.Maui.Controls;
using StarCatalog.Models;
using StarCatalog.Services;

namespace StarCatalog.Pages;

public class ObjectPage : ContentPage
{
    private readonly AstroObject astroObject;
    private readonly bool allowEditing;

    public ObjectPage(AstroObject selectedObject, bool allowEditing = false)
    {
        astroObject = selectedObject;
        this.allowEditing = allowEditing;

        Title = astroObject.Name;

        BuildPage();
    }

    private void BuildPage()
    {
        VerticalStackLayout layout = new VerticalStackLayout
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

                PageHelpers.MakeLabel(
                    $"Distance: {astroObject.DistanceLy:0.##} light-years"),

                PageHelpers.MakeLabel(astroObject.Details)
            }
        };

        if (allowEditing)
        {
            Button editButton = PageHelpers.MakeButton("Edit Object");

            editButton.Clicked += async (sender, e) =>
            {
                await Navigation.PushAsync(
                    new EditAstroObjectPage(astroObject));
            };

            layout.Children.Add(editButton);
        }

        Content = new ScrollView { Content = layout };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        Title = astroObject.Name;
        BuildPage();
    }
}
