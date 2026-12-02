using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;

namespace StarCatalog.Pages;

public class ConstellationPage : ContentPage
{
    private readonly VerticalStackLayout starList;

    public ConstellationPage()
    {
        Title = "Constellations";

        starList = new VerticalStackLayout
        {
            Spacing = 8
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 16,
                Spacing = 10,
                Children =
                {
                    PageHelpers.MakeHeading("Aries"),
                    PageHelpers.MakeLabel("Stars associated with the Aries constellation."),
                    starList
                }
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await DatabaseService.Instance.InitializeAsync();
        List<Star> stars = await DatabaseService.Instance.GetStarsInConstellationAsync("Aries");

        starList.Children.Clear();

        foreach (Star star in stars)
        {
            Button button = PageHelpers.MakeButton(star.Name);
            button.Clicked += async (sender, e) =>
            {
                await Navigation.PushAsync(new StarPage(star));
            };

            starList.Children.Add(button);
        }
    }
}
