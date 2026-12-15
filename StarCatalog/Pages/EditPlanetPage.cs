
using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;
using StarCatalog.Services;

namespace StarCatalog.Pages;

public class EditPlanetPage : ContentPage
{
    private readonly Planet planet;

    private Entry nameEntry;
    private Entry typeEntry;
    private Entry distanceEntry;
    private Entry massEntry;
    private Entry rotationEntry;
    private Entry temperatureEntry;
    private Entry atmosphereEntry;
    private Entry moonsEntry;
    private Entry imageEntry;
    private Editor detailsEditor;

    public EditPlanetPage(Planet selectedPlanet)
    {
        planet = selectedPlanet;
        Title = "Edit Planet";

        VerticalStackLayout layout = new VerticalStackLayout
        {
            Padding = 16,
            Spacing = 10
        };

        layout.Children.Add(PageHelpers.MakeHeading("Edit Planet"));

        nameEntry = AddEntry(layout, "Name", planet.Name);
        typeEntry = AddEntry(layout, "Type", planet.Type);
        distanceEntry = AddEntry(layout, "Distance from star (AU)",
            planet.DistanceFromStarAU.ToString(), Keyboard.Numeric);
        massEntry = AddEntry(layout, "Mass (Earth masses)",
            planet.Mass?.ToString() ?? "", Keyboard.Numeric);
        rotationEntry = AddEntry(layout, "Rotation period (hours)",
            planet.RotationPeriod?.ToString() ?? "", Keyboard.Numeric);
        temperatureEntry = AddEntry(layout, "Average temperature (°C)",
            planet.AverageTemperature?.ToString() ?? "", Keyboard.Numeric);
        atmosphereEntry = AddEntry(layout, "Atmosphere", planet.Atmosphere);
        moonsEntry = AddEntry(layout, "Number of moons",
            planet.NumberOfMoons?.ToString() ?? "", Keyboard.Numeric);
        imageEntry = AddEntry(layout, "Image filename", planet.ImageName);

        layout.Children.Add(PageHelpers.MakeLabel("Details"));

        detailsEditor = new Editor
        {
            Text = planet.Details,
            HeightRequest = 120,
            AutoSize = EditorAutoSizeOption.TextChanges
        };

        layout.Children.Add(detailsEditor);

        Button saveButton = PageHelpers.MakeButton("Save Changes");
        saveButton.Clicked += SaveButton_Clicked;

        layout.Children.Add(saveButton);

        Content = new ScrollView { Content = layout };
    }

    private Entry AddEntry(
        VerticalStackLayout layout,
        string label,
        string value,
        Keyboard keyboard = null)
    {
        layout.Children.Add(PageHelpers.MakeLabel(label));

        Entry entry = new Entry
        {
            Text = value,
            Keyboard = keyboard ?? Keyboard.Default
        };

        layout.Children.Add(entry);

        return entry;
    }

    private double? GetOptionalNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        if (double.TryParse(value, out double number))
            return number;

        return null;
    }

    private int? GetOptionalInteger(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        if (int.TryParse(value, out int number))
            return number;

        return null;
    }

    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(nameEntry.Text))
        {
            await DisplayAlert("Error", "Name is required.", "OK");
            return;
        }

        if (!double.TryParse(distanceEntry.Text, out double distance))
        {
            await DisplayAlert(
                "Error",
                "Enter a valid distance from the star.",
                "OK");
            return;
        }

        planet.Name = nameEntry.Text.Trim();
        planet.Type = typeEntry.Text?.Trim() ?? "";
        planet.DistanceFromStarAU = distance;
        planet.Mass = GetOptionalNumber(massEntry.Text);
        planet.RotationPeriod = GetOptionalNumber(rotationEntry.Text);
        planet.AverageTemperature = GetOptionalNumber(temperatureEntry.Text);
        planet.Atmosphere = atmosphereEntry.Text?.Trim() ?? "";
        planet.NumberOfMoons = GetOptionalInteger(moonsEntry.Text);
        planet.ImageName = imageEntry.Text?.Trim() ?? "";
        planet.Details = detailsEditor.Text?.Trim() ?? "";

        await DatabaseService.Instance.UpdatePlanetAsync(planet);

        await DatabaseService.Instance.LogActivityAsync(
            App.CurrentUser,
            "Modify",
            planet.PlanetId,
            "Planet",
            planet.Name);

        await DisplayAlert("Saved", "Planet updated successfully.", "OK");

        await Navigation.PopAsync();
    }
}
