
using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;
using StarCatalog.Services;

namespace StarCatalog.Pages;

public class ConstellationPage : ContentPage
{
    private readonly VerticalStackLayout constellationList;

    // Tropical zodiac order and approximate date ranges.
    private readonly List<(string Name, string Dates)> zodiacOrder = new()
    {
        ("Aries", "March 21 – April 19"),
        ("Taurus", "April 20 – May 20"),
        ("Gemini", "May 21 – June 20"),
        ("Cancer", "June 21 – July 22"),
        ("Leo", "July 23 – August 22"),
        ("Virgo", "August 23 – September 22"),
        ("Libra", "September 23 – October 22"),
        ("Scorpio", "October 23 – November 21"),
        ("Sagittarius", "November 22 – December 21"),
        ("Capricorn", "December 22 – January 19"),
        ("Aquarius", "January 20 – February 18"),
        ("Pisces", "February 19 – March 20")
    };

    public ConstellationPage()
    {
        Title = "Constellations";
        constellationList = new VerticalStackLayout { Spacing = 16 };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 16,
                Spacing = 10,
                Children =
                {
                    PageHelpers.MakeHeading("Zodiac Constellations"),
                    PageHelpers.MakeLabel("Constellations and their associated stars."),
                    constellationList
                }
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await DatabaseService.Instance.InitializeAsync();

        List<Constellation> constellations =
            await DatabaseService.Instance.GetAllConstellationsAsync();

        constellationList.Children.Clear();

        foreach (var zodiac in zodiacOrder)
        {
            Constellation? constellation = constellations
                .FirstOrDefault(c => c.Name == zodiac.Name);

            if (constellation == null)
                continue;

            constellationList.Children.Add(
                PageHelpers.MakeHeading(zodiac.Name));

            Image constellationImage = new Image
            {
                Source = ImageHelper.GetConstellationImage(zodiac.Name),
                WidthRequest = 500,
                HeightRequest = 500,
                Aspect = Aspect.AspectFit,
                HorizontalOptions = LayoutOptions.Start
            };

            constellationList.Children.Add(constellationImage);

            constellationList.Children.Add(
                PageHelpers.MakeLabel(zodiac.Dates));

            constellationList.Children.Add(
                PageHelpers.MakeLabel(constellation.Description));

            List<Star> stars =
                await DatabaseService.Instance.GetStarsInConstellationAsync(zodiac.Name);

            if (stars.Count == 0)
            {
                constellationList.Children.Add(
                    PageHelpers.MakeLabel("No associated stars listed."));
            }

            foreach (Star star in stars)
            {
                Button button = PageHelpers.MakeButton(star.Name);

                button.Clicked += async (sender, e) =>
                {
                    await Navigation.PushAsync(new StarPage(star));
                };

                constellationList.Children.Add(button);
            }

            constellationList.Children.Add(new BoxView
            {
                HeightRequest = 1,
                BackgroundColor = Colors.Gray,
                Margin = new Thickness(0, 2)
            });
        }
    }
}
