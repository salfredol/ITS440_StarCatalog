using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;

namespace StarCatalog.Pages;

public class PlanetPage : ContentPage
{
    private readonly Planet planet;
    private readonly VerticalStackLayout moonsList;

    public PlanetPage(Planet selectedPlanet)
    {
        planet = selectedPlanet;
        Title = planet.Name;

        moonsList = new VerticalStackLayout { Spacing = 6 };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 16,
                Spacing = 10,
                Children =
                {
                    PageHelpers.MakeHeading(planet.Name),
                    PageHelpers.MakeLabel("Type: " + planet.Type),
                    PageHelpers.MakeLabel($"Distance from star: {planet.DistanceFromStarAU:0.##} AU"),
                    PageHelpers.MakeLabel(planet.Details),
                    PageHelpers.MakeHeading("Moons"),
                    moonsList
                }
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await DatabaseService.Instance.InitializeAsync();
        List<Moon> moons = await DatabaseService.Instance.GetMoonsForPlanetAsync(planet.PlanetId);

        moonsList.Children.Clear();

        foreach (Moon moon in moons)
        {
            Button button = PageHelpers.MakeButton(moon.Name);
            button.Clicked += async (sender, e) =>
            {
                await Navigation.PushAsync(new MoonPage(moon));
            };
            moonsList.Children.Add(button);
        }

        if (moons.Count == 0)
            moonsList.Children.Add(PageHelpers.MakeLabel("No moons listed."));
    }
}
