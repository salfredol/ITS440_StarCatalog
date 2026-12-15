
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;

namespace StarCatalog.Pages;

public class AddObjectPage : ContentPage
{
    private readonly Picker objectTypePicker;
    private readonly VerticalStackLayout formLayout;

    private readonly Dictionary<string, Entry> fields = new();

    private Picker? parentPicker;

    public AddObjectPage()
    {
        Title = "Add New Object";

        objectTypePicker = new Picker
        {
            Title = "Select object type",
            ItemsSource = new List<string>
            {
                "Star",
                "Planet",
                "Moon",
                "Other (AstroObject)"
            }
        };

        objectTypePicker.SelectedIndexChanged += async (sender, e) =>
        {
            await BuildFormAsync();
        };

        formLayout = new VerticalStackLayout
        {
            Spacing = 10
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 16,
                Spacing = 12,
                Children =
                {
                    PageHelpers.MakeHeading("Add New Object"),

                    PageHelpers.MakeLabel("Object Type"),
                    objectTypePicker,

                    formLayout
                }
            }
        };
    }

    private async Task BuildFormAsync()
    {
        formLayout.Children.Clear();
        fields.Clear();
        parentPicker = null;

        string selectedType = objectTypePicker.SelectedItem?.ToString() ?? "";

        if (selectedType == "Star")
        {
            AddField("Name");
            AddField("System ID");
            AddField("Distance (light-years)", Keyboard.Numeric);
            AddField("Type");
            AddField("Spectral Class");
            AddField("Details", null, true);
            AddField("Image Filename");

            AddSaveButton();
        }
        else if (selectedType == "Other (AstroObject)")
        {
            AddField("Name");
            AddField("Category");
            AddField("Distance (light-years)", Keyboard.Numeric);
            AddField("Details", null, true);
            AddField("Image Filename");

            AddSaveButton();
        }
        else if (selectedType == "Planet")
        {
            List<Star> stars =
                await DatabaseService.Instance.GetStarsAsync();

            parentPicker = new Picker
            {
                Title = "Select host star",
                ItemsSource = stars,
                ItemDisplayBinding = new Binding("Name")
            };

            formLayout.Children.Add(
                PageHelpers.MakeLabel("Host Star"));

            formLayout.Children.Add(parentPicker);

            AddField("Name");
            AddField("Type");
            AddField("Distance from star (AU)", Keyboard.Numeric);
            AddField("Mass", Keyboard.Numeric);
            AddField("Rotation Period", Keyboard.Numeric);
            AddField("Average Temperature", Keyboard.Numeric);
            AddField("Atmosphere");
            AddField("Number of Moons", Keyboard.Numeric);
            AddField("Details", null, true);
            AddField("Image Filename");

            AddSaveButton();
        }
        else if (selectedType == "Moon")
        {
            List<Planet> planets =
                await DatabaseService.Instance.GetAllPlanetsAsync();

            parentPicker = new Picker
            {
                Title = "Select host planet",
                ItemsSource = planets,
                ItemDisplayBinding = new Binding("Name")
            };

            formLayout.Children.Add(
                PageHelpers.MakeLabel("Host Planet"));

            formLayout.Children.Add(parentPicker);

            AddField("Name");
            AddField("Mass", Keyboard.Numeric);
            AddField("Orbital Distance", Keyboard.Numeric);
            AddField("Rotation Period", Keyboard.Numeric);
            AddField("Surface Gravity", Keyboard.Numeric);
            AddField("Atmosphere");
            AddField("Details", null, true);
            AddField("Image Filename");

            AddSaveButton();
        }
    }

    private void AddField(
        string name,
        Keyboard? keyboard = null,
        bool isEditor = false)
    {
        formLayout.Children.Add(PageHelpers.MakeLabel(name));

        if (isEditor)
        {
            Editor editor = new Editor
            {
                HeightRequest = 100,
                AutoSize = EditorAutoSizeOption.TextChanges
            };

            fields[name] = new Entry();
            formLayout.Children.Add(editor);

            editor.TextChanged += (sender, e) =>
            {
                fields[name].Text = e.NewTextValue;
            };
        }
        else
        {
            Entry entry = new Entry
            {
                Keyboard = keyboard ?? Keyboard.Default
            };

            fields[name] = entry;
            formLayout.Children.Add(entry);
        }
    }

    private void AddSaveButton()
    {
        Button saveButton = PageHelpers.MakeButton("Save New Object");

        saveButton.Clicked += async (sender, e) =>
        {
            await SaveNewObjectAsync();
        };

        formLayout.Children.Add(saveButton);
    }

    private string GetValue(string name)
    {
        return fields[name].Text?.Trim() ?? "";
    }

    private bool TryGetNumber(string name, out double value)
    {
        return double.TryParse(GetValue(name), out value);
    }

    private double? GetOptionalNumber(string name)
    {
        if (double.TryParse(GetValue(name), out double value))
            return value;

        return null;
    }

    private int? GetOptionalInteger(string name)
    {
        if (int.TryParse(GetValue(name), out int value))
            return value;

        return null;
    }

    private async Task SaveNewObjectAsync()
    {
        string selectedType = objectTypePicker.SelectedItem?.ToString() ?? "";

        if (string.IsNullOrWhiteSpace(GetValue("Name")))
        {
            await DisplayAlertAsync(
                "Missing Name",
                "Enter a name for the object.",
                "OK");

            return;
        }

        if (selectedType == "Star")
        {
            if (!TryGetNumber("Distance (light-years)", out double distance))
            {
                await ShowInvalidNumberAsync("Distance");
                return;
            }

            Star star = new Star
            {
                Name = GetValue("Name"),
                SystemId = GetValue("System ID"),
                DistanceLy = distance,
                Type = GetValue("Type"),
                SpectralClass = GetValue("Spectral Class"),
                Details = GetValue("Details"),
                ImageName = GetValue("Image Filename")
            };

            await DatabaseService.Instance.AddStarAsync(star);

            if (App.CurrentUser != null)
            {
                await DatabaseService.Instance.LogActivityAsync(
                    App.CurrentUser,
                    "Add",
                    star.StarId,
                    "Star",
                    star.Name);

                await DatabaseService.Instance.AddBookmarkAsync(
                    App.CurrentUser,
                    star.StarId,
                    "Star",
                    star.Name);
            }
        }
        else if (selectedType == "Other (AstroObject)")
        {
            if (!TryGetNumber("Distance (light-years)", out double distance))
            {
                await ShowInvalidNumberAsync("Distance");
                return;
            }

            AstroObject astroObject = new AstroObject
            {
                Name = GetValue("Name"),
                Category = GetValue("Category"),
                DistanceLy = distance,
                Details = GetValue("Details"),
                ImageName = GetValue("Image Filename")
            };

            await DatabaseService.Instance.AddAstroObjectAsync(astroObject);

            if (App.CurrentUser != null)
            {
                await DatabaseService.Instance.LogActivityAsync(
                    App.CurrentUser,
                    "Add",
                    astroObject.ObjectId,
                    "AstroObject",
                    astroObject.Name);

                await DatabaseService.Instance.AddBookmarkAsync(
                    App.CurrentUser,
                    astroObject.ObjectId,
                    "AstroObject",
                    astroObject.Name);
            }
        }
        else if (selectedType == "Planet")
        {
            if (parentPicker?.SelectedItem is not Star hostStar)
            {
                await DisplayAlertAsync(
                    "Missing Host Star",
                    "Select a star for this planet.",
                    "OK");

                return;
            }

            if (!TryGetNumber("Distance from star (AU)", out double distance))
            {
                await ShowInvalidNumberAsync("Distance from star");
                return;
            }

            Planet planet = new Planet
            {
                StarId = hostStar.StarId,
                Name = GetValue("Name"),
                Type = GetValue("Type"),
                DistanceFromStarAU = distance,
                Mass = GetOptionalNumber("Mass"),
                RotationPeriod = GetOptionalNumber("Rotation Period"),
                AverageTemperature = GetOptionalNumber("Average Temperature"),
                Atmosphere = GetValue("Atmosphere"),
                NumberOfMoons = GetOptionalInteger("Number of Moons"),
                Details = GetValue("Details"),
                ImageName = GetValue("Image Filename")
            };

            await DatabaseService.Instance.AddPlanetAsync(planet);

            if (App.CurrentUser != null)
            {
                await DatabaseService.Instance.LogActivityAsync(
                    App.CurrentUser,
                    "Add",
                    planet.PlanetId,
                    "Planet",
                    planet.Name);
            }
        }
        else if (selectedType == "Moon")
        {
            if (parentPicker?.SelectedItem is not Planet hostPlanet)
            {
                await DisplayAlertAsync(
                    "Missing Host Planet",
                    "Select a planet for this moon.",
                    "OK");

                return;
            }

            Moon moon = new Moon
            {
                PlanetId = hostPlanet.PlanetId,
                Name = GetValue("Name"),
                Mass = GetOptionalNumber("Mass"),
                OrbitalDistance = GetOptionalNumber("Orbital Distance"),
                RotationPeriod = GetOptionalNumber("Rotation Period"),
                SurfaceGravity = GetOptionalNumber("Surface Gravity"),
                Atmosphere = GetValue("Atmosphere"),
                Details = GetValue("Details"),
                ImageName = GetValue("Image Filename")
            };

            await DatabaseService.Instance.AddMoonAsync(moon);

            if (App.CurrentUser != null)
            {
                await DatabaseService.Instance.LogActivityAsync(
                    App.CurrentUser,
                    "Add",
                    moon.MoonId,
                    "Moon",
                    moon.Name);
            }
        }
        else
        {
            return;
        }

        await DisplayAlertAsync(
            "Object Added",
            "The new object was saved successfully.",
            "OK");

        await Navigation.PopAsync();
    }

    private async Task ShowInvalidNumberAsync(string fieldName)
    {
        await DisplayAlertAsync(
            "Invalid Number",
            $"Enter a valid number for {fieldName}.",
            "OK");
    }
}
