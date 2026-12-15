using System;
using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;

namespace StarCatalog.Pages;

public class EditStarPage : ContentPage
{
    private readonly Star star;

    private readonly Entry nameEntry;
    private readonly Entry systemIdEntry;
    private readonly Entry distanceEntry;
    private readonly Entry typeEntry;
    private readonly Entry spectralClassEntry;
    private readonly Editor detailsEditor;
    private readonly Entry imageNameEntry;

    public EditStarPage(Star selectedStar)
    {
        star = selectedStar;

        Title = "Edit Star";

        nameEntry = new Entry { Text = star.Name };
        systemIdEntry = new Entry { Text = star.SystemId };
        distanceEntry = new Entry { Text = star.DistanceLy.ToString() };
        typeEntry = new Entry { Text = star.Type };
        spectralClassEntry = new Entry { Text = star.SpectralClass };
        detailsEditor = new Editor
        {
            Text = star.Details,
            AutoSize = EditorAutoSizeOption.TextChanges,
            HeightRequest = 100
        };
        imageNameEntry = new Entry { Text = star.ImageName };

        Button saveButton = PageHelpers.MakeButton("Save Changes");
        saveButton.Clicked += async (sender, e) =>
        {
            await SaveChangesAsync();
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 16,
                Spacing = 10,
                Children =
                {
                    PageHelpers.MakeHeading("Edit Star"),

                    PageHelpers.MakeLabel("Name"),
                    nameEntry,

                    PageHelpers.MakeLabel("System ID"),
                    systemIdEntry,

                    PageHelpers.MakeLabel("Distance (light-years)"),
                    distanceEntry,

                    PageHelpers.MakeLabel("Type"),
                    typeEntry,

                    PageHelpers.MakeLabel("Spectral Class"),
                    spectralClassEntry,

                    PageHelpers.MakeLabel("Details"),
                    detailsEditor,

                    PageHelpers.MakeLabel("Image Filename"),
                    imageNameEntry,

                    saveButton
                }
            }
        };
    }

    private async Task SaveChangesAsync()
    {
        if (string.IsNullOrWhiteSpace(nameEntry.Text))
        {
            await DisplayAlertAsync(
                "Invalid Name", "The star needs a name.", "OK");
            return;
        }

        if (!double.TryParse(distanceEntry.Text, out double distance))
        {
            await DisplayAlertAsync(
                "Invalid Distance", "Enter a valid distance.", "OK");
            return;
        }

        star.Name = nameEntry.Text;
        star.SystemId = systemIdEntry.Text ?? "";
        star.DistanceLy = distance;
        star.Type = typeEntry.Text ?? "";
        star.SpectralClass = spectralClassEntry.Text ?? "";
        star.Details = detailsEditor.Text ?? "";
        star.ImageName = imageNameEntry.Text ?? "";

        await DatabaseService.Instance.UpdateStarAsync(star);

        if (App.CurrentUser != null)
        {
            await DatabaseService.Instance.LogActivityAsync(
                App.CurrentUser,
                "Modify",
                star.StarId,
                "Star",
                star.Name);
        }

        await DisplayAlertAsync(
            "Saved", "Star information updated.", "OK");

        await Navigation.PopToRootAsync();
    }
}
