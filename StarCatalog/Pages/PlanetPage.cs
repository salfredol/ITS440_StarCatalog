using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;
using StarCatalog.Services;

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

        VerticalStackLayout pageLayout = new VerticalStackLayout
        {
            Padding = 16,
            Spacing = 10
        };

        pageLayout.Children.Add(PageHelpers.MakeHeading(planet.Name));

        // Display image if one is available.
        pageLayout.Children.Add(new Image
        {
            Source = ImageHelper.GetPlanetImage(planet),
            HeightRequest = 220,
            Aspect = Aspect.AspectFit,
            HorizontalOptions = LayoutOptions.Start
        });

        pageLayout.Children.Add(PageHelpers.MakeLabel("Type: " + planet.Type));

        pageLayout.Children.Add(
            PageHelpers.MakeLabel(
                $"Distance from star: {planet.DistanceFromStarAU:0.##} AU"));

        // Display optional attributes.
        if (planet.Mass.HasValue)
        {
            pageLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"Mass: {planet.Mass.Value:0.##} Earth masses"));
        }

        if (!string.IsNullOrWhiteSpace(planet.Atmosphere))
        {
            pageLayout.Children.Add(
                PageHelpers.MakeLabel("Atmosphere: " + planet.Atmosphere));
        }

        if (planet.NumberOfMoons.HasValue)
        {
            pageLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"Number of moons: {planet.NumberOfMoons.Value}"));
        }

        pageLayout.Children.Add(PageHelpers.MakeLabel(planet.Details));

        pageLayout.Children.Add(PageHelpers.MakeHeading("Moons"));
        pageLayout.Children.Add(moonsList);

        Button deleteButton = new Button
        {
            Text = "Delete Planet",
            BackgroundColor = Colors.DarkRed,
            TextColor = Colors.White,
            Margin = new Thickness(0, 12, 0, 0)
        };
        deleteButton.Clicked += async (_, _) =>
        {
            if (!await DisplayAlertAsync("Delete Planet", $"Delete '{planet.Name}' and its moons?", "Delete", "Cancel"))
                return;

            await DatabaseService.Instance.DeletePlanetAsync(planet);
            await Navigation.PopAsync();
        };
        pageLayout.Children.Add(deleteButton);

        Content = new ScrollView
        {
            Content = pageLayout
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
