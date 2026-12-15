using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;

namespace StarCatalog.Pages;

public class EditAstroObjectPage : ContentPage
{
    private readonly AstroObject astroObject;

    private readonly Entry nameEntry;
    private readonly Entry categoryEntry;
    private readonly Entry distanceEntry;
    private readonly Editor detailsEditor;
    private readonly Entry imageNameEntry;

    public EditAstroObjectPage(AstroObject selectedObject)
    {
        astroObject = selectedObject;

        Title = "Edit Object";

        nameEntry = new Entry { Text = astroObject.Name };
        categoryEntry = new Entry { Text = astroObject.Category };
        distanceEntry = new Entry
        {
            Text = astroObject.DistanceLy.ToString()
        };
        detailsEditor = new Editor
        {
            Text = astroObject.Details,
            AutoSize = EditorAutoSizeOption.TextChanges,
            HeightRequest = 100
        };
        imageNameEntry = new Entry { Text = astroObject.ImageName };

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
                    PageHelpers.MakeHeading("Edit Astronomical Object"),

                    PageHelpers.MakeLabel("Name"),
                    nameEntry,

                    PageHelpers.MakeLabel("Category"),
                    categoryEntry,

                    PageHelpers.MakeLabel("Distance (light-years)"),
                    distanceEntry,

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
                "Invalid Name", "The object needs a name.", "OK");
            return;
        }

        if (!double.TryParse(distanceEntry.Text, out double distance))
        {
            await DisplayAlertAsync(
                "Invalid Distance", "Enter a valid distance.", "OK");
            return;
        }

        astroObject.Name = nameEntry.Text;
        astroObject.Category = categoryEntry.Text ?? "";
        astroObject.DistanceLy = distance;
        astroObject.Details = detailsEditor.Text ?? "";
        astroObject.ImageName = imageNameEntry.Text ?? "";

        await DatabaseService.Instance.UpdateAstroObjectAsync(astroObject);

        if (App.CurrentUser != null)
        {
            await DatabaseService.Instance.LogActivityAsync(
                App.CurrentUser,
                "Modify",
                astroObject.ObjectId,
                "AstroObject",
                astroObject.Name);
        }

        await DisplayAlertAsync(
            "Saved", "Object information updated.", "OK");

        await Navigation.PopToRootAsync();
    }
}
