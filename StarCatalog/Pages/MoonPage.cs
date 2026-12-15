using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;
using StarCatalog.Services;

namespace StarCatalog.Pages;

public class MoonPage : ContentPage
{
    public MoonPage(Moon moon)
    {
        Title = moon.Name;

        VerticalStackLayout pageLayout = new VerticalStackLayout
        {
            Padding = 16,
            Spacing = 10
        };

        pageLayout.Children.Add(PageHelpers.MakeHeading(moon.Name));

        // Display image if one is available.
        pageLayout.Children.Add(new Image
        {
            Source = ImageHelper.GetMoonImage(moon),
            HeightRequest = 220,
            Aspect = Aspect.AspectFit,
            HorizontalOptions = LayoutOptions.Start
        });

        // Display optional attributes.
        if (moon.Mass.HasValue)
        {
            pageLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"Mass: {moon.Mass.Value:0.########} lunar masses"));
        }

        if (moon.OrbitalDistance.HasValue)
        {
            pageLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"Orbital distance: {moon.OrbitalDistance.Value:0.##} km"));
        }

        if (moon.SurfaceGravity.HasValue)
        {
            pageLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"Surface gravity: {moon.SurfaceGravity.Value:0.###} m/s²"));
        }

        if (!string.IsNullOrWhiteSpace(moon.Atmosphere))
        {
            pageLayout.Children.Add(
                PageHelpers.MakeLabel("Atmosphere: " + moon.Atmosphere));
        }

        pageLayout.Children.Add(PageHelpers.MakeLabel(moon.Details));

        Button deleteButton = new Button
        {
            Text = "Delete Moon",
            BackgroundColor = Colors.DarkRed,
            TextColor = Colors.White,
            Margin = new Thickness(0, 12, 0, 0)
        };
        deleteButton.Clicked += async (_, _) =>
        {
            if (!await DisplayAlertAsync("Delete Moon", $"Delete '{moon.Name}'?", "Delete", "Cancel"))
                return;

            await DatabaseService.Instance.DeleteMoonAsync(moon);
            await Navigation.PopAsync();
        };
        pageLayout.Children.Add(deleteButton);

        Content = new ScrollView
        {
            Content = pageLayout
        };
    }
}
