
using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;
using StarCatalog.Services;

namespace StarCatalog.Pages;

public class PlanetPage : ContentPage
{
    private readonly Planet planet;
    private readonly bool allowEditing;
    private readonly VerticalStackLayout moonsList;

    public PlanetPage(Planet selectedPlanet, bool allowEditing = false)
    {
        planet = selectedPlanet;
        this.allowEditing = allowEditing;

        Title = planet.Name;

        moonsList = new VerticalStackLayout { Spacing = 6 };

        VerticalStackLayout pageLayout = new VerticalStackLayout
        {
            Padding = 16,
            Spacing = 10
        };

        pageLayout.Children.Add(PageHelpers.MakeHeading(planet.Name));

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

        if (planet.Mass.HasValue)
        {
            pageLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"Mass: {planet.Mass.Value:0.##} Earth masses"));
        }

        if (planet.RotationPeriod.HasValue)
        {
            pageLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"Rotation period: {planet.RotationPeriod.Value:0.##} hours"));
        }

        if (planet.AverageTemperature.HasValue)
        {
            pageLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"Average temperature: {planet.AverageTemperature.Value:0.##} °C"));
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


        if (allowEditing)
        {
            Button editButton = PageHelpers.MakeButton("Edit Planet");

            editButton.Clicked += async (sender, e) =>
            {
                await Navigation.PushAsync(new EditPlanetPage(planet));
            };

            pageLayout.Children.Add(editButton);

            Button deleteButton = new Button
            {
                Text = "Delete Planet",
                BackgroundColor = Colors.DarkRed,
                TextColor = Colors.White,
                Margin = new Thickness(0, 12, 0, 0)
            };

            deleteButton.Clicked += async (sender, e) =>
            {
                if (!await DisplayAlertAsync(
                    "Delete Planet",
                    $"Delete '{planet.Name}' and its moons?",
                    "Delete",
                    "Cancel"))
                    return;

                await DatabaseService.Instance.DeletePlanetAsync(planet);
                await Navigation.PopAsync();
            };

            pageLayout.Children.Add(deleteButton);
        }


        Content = new ScrollView
        {
            Content = pageLayout
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await DatabaseService.Instance.InitializeAsync();

        List<Moon> moons =
            await DatabaseService.Instance.GetMoonsForPlanetAsync(planet.PlanetId);

        moonsList.Children.Clear();

        foreach (Moon moon in moons)
        {
            Button button = PageHelpers.MakeButton(moon.Name);

            button.Clicked += async (sender, e) =>
            {
                await Navigation.PushAsync(
                    new MoonPage(moon, allowEditing));
            };

            moonsList.Children.Add(button);
        }

        if (moons.Count == 0)
            moonsList.Children.Add(PageHelpers.MakeLabel("No moons listed."));
    }
}
