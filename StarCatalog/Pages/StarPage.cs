using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;
using StarCatalog.Services;

namespace StarCatalog.Pages;

public class StarPage : ContentPage
{
    private readonly Star star;
    private readonly VerticalStackLayout relatedStars;
    private readonly VerticalStackLayout planetsList;

    public StarPage(Star selectedStar)
    {
        star = selectedStar;
        Title = star.Name;

        relatedStars = new VerticalStackLayout { Spacing = 6 };
        planetsList = new VerticalStackLayout { Spacing = 6 };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 16,
                Spacing = 10,
                Children =
                {
                    PageHelpers.MakeHeading(star.Name),

                    new Image
                    {
                        Source = ImageHelper.GetStarImage(star),
                        HeightRequest = 220,
                        Aspect = Aspect.AspectFit,
                        HorizontalOptions = LayoutOptions.Start
                    },

                    PageHelpers.MakeLabel($"Distance from Earth: {star.DistanceLy:0.##} light-years"),
                    PageHelpers.MakeLabel("Type: " + star.Type),
                    PageHelpers.MakeLabel("Spectral class: " + star.SpectralClass),
                    PageHelpers.MakeLabel("System ID: " + star.SystemId),
                    PageHelpers.MakeLabel(star.Details),
                    PageHelpers.MakeHeading("Other stars in this system"),
                    relatedStars,
                    PageHelpers.MakeHeading("Orbiting planets"),
                    planetsList
                }
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await DatabaseService.Instance.InitializeAsync();

        relatedStars.Children.Clear();
        planetsList.Children.Clear();

        List<Star> systemStars = await DatabaseService.Instance
            .GetStarsInSystemAsync(star.SystemId, star.StarId);

        foreach (Star otherStar in systemStars)
        {
            Button button = PageHelpers.MakeButton(otherStar.Name);
            button.Clicked += async (sender, e) =>
            {
                await Navigation.PushAsync(new StarPage(otherStar));
            };
            relatedStars.Children.Add(button);
        }

        List<Planet> planets = await DatabaseService.Instance.GetPlanetsForStarAsync(star.StarId);

        foreach (Planet planet in planets)
        {
            Button button = PageHelpers.MakeButton(planet.Name);
            button.Clicked += async (sender, e) =>
            {
                await Navigation.PushAsync(new PlanetPage(planet));
            };
            planetsList.Children.Add(button);
        }

        if (systemStars.Count == 0)
            relatedStars.Children.Add(PageHelpers.MakeLabel("No other stars listed."));

        if (planets.Count == 0)
            planetsList.Children.Add(PageHelpers.MakeLabel("No planets listed."));
    }
}
