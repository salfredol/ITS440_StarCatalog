
using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;
using StarCatalog.Services;

namespace StarCatalog.Pages;

public class EditMoonPage : ContentPage
{
    private readonly Moon moon;

    private Entry nameEntry;
    private Entry massEntry;
    private Entry distanceEntry;
    private Entry rotationEntry;
    private Entry gravityEntry;
    private Entry atmosphereEntry;
    private Entry imageEntry;
    private Editor detailsEditor;

    public EditMoonPage(Moon selectedMoon)
    {
        moon = selectedMoon;
        Title = "Edit Moon";

        VerticalStackLayout layout = new VerticalStackLayout
        {
            Padding = 16,
            Spacing = 10
        };

        layout.Children.Add(PageHelpers.MakeHeading("Edit Moon"));

        nameEntry = AddEntry(layout, "Name", moon.Name);
        massEntry = AddEntry(layout, "Mass (lunar masses)",
            moon.Mass?.ToString() ?? "", Keyboard.Numeric);
        distanceEntry = AddEntry(layout, "Orbital distance (km)",
            moon.OrbitalDistance?.ToString() ?? "", Keyboard.Numeric);
        rotationEntry = AddEntry(layout, "Rotation period (hours)",
            moon.RotationPeriod?.ToString() ?? "", Keyboard.Numeric);
        gravityEntry = AddEntry(layout, "Surface gravity (m/s²)",
            moon.SurfaceGravity?.ToString() ?? "", Keyboard.Numeric);
        atmosphereEntry = AddEntry(layout, "Atmosphere", moon.Atmosphere);
        imageEntry = AddEntry(layout, "Image filename", moon.ImageName);

        layout.Children.Add(PageHelpers.MakeLabel("Details"));

        detailsEditor = new Editor
        {
            Text = moon.Details,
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

    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(nameEntry.Text))
        {
            await DisplayAlert("Error", "Name is required.", "OK");
            return;
        }

        moon.Name = nameEntry.Text.Trim();
        moon.Mass = GetOptionalNumber(massEntry.Text);
        moon.OrbitalDistance = GetOptionalNumber(distanceEntry.Text);
        moon.RotationPeriod = GetOptionalNumber(rotationEntry.Text);
        moon.SurfaceGravity = GetOptionalNumber(gravityEntry.Text);
        moon.Atmosphere = atmosphereEntry.Text?.Trim() ?? "";
        moon.ImageName = imageEntry.Text?.Trim() ?? "";
        moon.Details = detailsEditor.Text?.Trim() ?? "";

        await DatabaseService.Instance.UpdateMoonAsync(moon);

        await DatabaseService.Instance.LogActivityAsync(
            App.CurrentUser,
            "Modify",
            moon.MoonId,
            "Moon",
            moon.Name);

        await DisplayAlert("Saved", "Moon updated successfully.", "OK");

        await Navigation.PopAsync();
    }
}
