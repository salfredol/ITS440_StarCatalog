using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;
using System.Globalization;
using Microsoft.Maui.Storage;

namespace StarCatalog.Pages;

public class AstronomicalForecastPage : ContentPage
{
    private readonly USNOService usnoService = new USNOService();

    private readonly Entry latitudeEntry;
    private readonly Entry longitudeEntry;
    private readonly VerticalStackLayout forecastLayout;
    Image phasesDiagram;

    public AstronomicalForecastPage()
    {
        Title = "Forecast";

        latitudeEntry = new Entry
        {
            Placeholder = "Latitude",
            Keyboard = Keyboard.Numeric,
            Text = Preferences.Get("ForecastLatitude", "")
        };

        longitudeEntry = new Entry
        {
            Placeholder = "Longitude",
            Keyboard = Keyboard.Numeric,
            Text = Preferences.Get("ForecastLongitude", "")
        };

        phasesDiagram = new Image
        { 
            Source = "phases_diagram.jpg",
            HeightRequest = 400,
            Aspect = Aspect.AspectFit,
            HorizontalOptions = LayoutOptions.Start
        };

        Button loadButton = new Button
        {
            Text = "Load Forecast"
        };

        loadButton.Clicked += LoadButton_Clicked;

        forecastLayout = new VerticalStackLayout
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
                    PageHelpers.MakeHeading("Astronomical Forecast"),

                    PageHelpers.MakeLabel("Enter your location coordinates in the fields below.\n" +
                                          "Note: you can right click anywhere in Google Maps " +
                                          "to copy any desired set of coordinates to your clipboard."),

                    latitudeEntry,
                    longitudeEntry,
                    loadButton,
                    phasesDiagram,

                    new BoxView
                    {
                        HeightRequest = 1,
                        BackgroundColor = Colors.Gray,
                        Margin = new Thickness(0, 8)
                    },

                    forecastLayout
                }
            }
        };
    }

    private async void LoadButton_Clicked(object? sender, EventArgs e)
    {
        if (!double.TryParse(
            latitudeEntry.Text,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double latitude))
        {
            await DisplayAlert("Invalid Location", "Enter a valid latitude.", "OK");
            return;
        }

        if (!double.TryParse(
            longitudeEntry.Text,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double longitude))
        {
            await DisplayAlert("Invalid Location", "Enter a valid longitude.", "OK");
            return;
        }

        if (latitude < -90 || latitude > 90 ||
            longitude < -180 || longitude > 180)
        {
            await DisplayAlert(
                "Invalid Location",
                "Latitude must be between -90 and 90, and longitude must be between -180 and 180.",
                "OK");

            return;
        }

        Preferences.Set("ForecastLatitude", latitudeEntry.Text);
        Preferences.Set("ForecastLongitude", longitudeEntry.Text);

        forecastLayout.Children.Clear();

        forecastLayout.Children.Add(
            PageHelpers.MakeLabel("Loading astronomical information..."));

        try
        {
            DateTime today = DateTime.Today;

            Task<DailyAstronomy> dailyTask =
                usnoService.GetDailyAstronomyAsync(today, latitude, longitude);

            Task<List<MoonPhaseEvent>> phasesTask =
                usnoService.GetMoonPhasesAsync(today);

            Task<List<SeasonEvent>> seasonsTask =
                usnoService.GetSeasonEventsAsync(today.Year);

            Task<List<SeasonEvent>> nextYearTask =
                usnoService.GetSeasonEventsAsync(today.Year + 1);

            await Task.WhenAll(
                dailyTask,
                phasesTask,
                seasonsTask,
                nextYearTask);

            DailyAstronomy daily = await dailyTask;
            List<MoonPhaseEvent> phases = await phasesTask;

            List<SeasonEvent> seasons = await seasonsTask;
            seasons.AddRange(await nextYearTask);

            forecastLayout.Children.Clear();

            forecastLayout.Children.Add(
                PageHelpers.MakeLabel(today.ToString("D")));

            DisplayMoonInformation(daily);

            DisplayDailyEvents("Sun Today", daily.SunEvents);
            DisplayDailyEvents("Moon Today", daily.MoonEvents);

            DisplayMoonPhases(phases);

            DisplaySeasonEvents(seasons);
        }
        catch (Exception ex)
        {
            forecastLayout.Children.Clear();

            forecastLayout.Children.Add(
                PageHelpers.MakeLabel("Unable to retrieve astronomical information."));

            await DisplayAlert("API Error", ex.Message, "OK");
        }
    }


    private void DisplayMoonInformation(DailyAstronomy daily)
    {
        forecastLayout.Children.Add(
            PageHelpers.MakeHeading("Current Moon"));

        Image moonImage = new Image
        {
            Source = GetMoonPhaseImage(daily.MoonPhase),
            WidthRequest = 150,
            HeightRequest = 150,
            Aspect = Aspect.AspectFit,
            HorizontalOptions = LayoutOptions.Start
        };

        forecastLayout.Children.Add(moonImage);

        forecastLayout.Children.Add(
            PageHelpers.MakeLabel("Phase: " + daily.MoonPhase));

        forecastLayout.Children.Add(
            PageHelpers.MakeLabel(
                $"Illumination: {daily.Illumination:0.##}%"));

        forecastLayout.Children.Add(
            PageHelpers.MakeLabel(
                "Closest primary phase: " + daily.ClosestPhase));
    }

    private ImageSource GetMoonPhaseImage(string phase)
    {
        string filename = phase.Trim().ToLower()
            .Replace(" ", "_") + ".png";

        string[] validPhases =
        {
        "full_moon.png",
        "last_quarter.png",
        "new_moon.png",
        "waning_crescent.png",
        "waning_gibbous.png",
        "waxing_crescent.png",
        "waxing_gibbous.png",
        "first_quarter.png"
    };

        if (!validPhases.Contains(filename))
        {
            return ImageSource.FromFile("notfound.jpg");
        }

        return ImageSource.FromFile("moonphases/" + filename);
    }


    private void DisplayDailyEvents(
        string heading, List<DailyEvent> events)
    {
        forecastLayout.Children.Add(
            PageHelpers.MakeHeading(heading));

        foreach (DailyEvent item in events)
        {
            forecastLayout.Children.Add(
                PageHelpers.MakeLabel($"{item.Name}: {item.Time}"));
        }
    }

    private void DisplayMoonPhases(List<MoonPhaseEvent> phases)
    {
        forecastLayout.Children.Add(
            PageHelpers.MakeHeading("Upcoming Moon Phases"));

        foreach (MoonPhaseEvent phase in phases)
        {
            forecastLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"{phase.Name}: {phase.Date.ToString("g")}"));
        }
    }

    private void DisplaySeasonEvents(List<SeasonEvent> events)
    {
        forecastLayout.Children.Add(
            PageHelpers.MakeHeading("Earth's Orbit and Seasons"));

        List<SeasonEvent> upcoming = events
            .Where(e => e.Date >= DateTime.Now)
            .OrderBy(e => e.Date)
            .Take(6)
            .ToList();

        foreach (SeasonEvent item in upcoming)
        {
            forecastLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"{item.Name}: {item.Date.ToString("g")}"));
        }
    }
}
