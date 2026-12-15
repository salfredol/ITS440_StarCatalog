
using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;
using StarCatalog.Services;

namespace StarCatalog.Pages;

public class MoonPage : ContentPage
{
    private readonly Moon moon;
    private readonly bool allowEditing;

    public MoonPage(Moon selectedMoon, bool allowEditing = false)
    {
        moon = selectedMoon;
        this.allowEditing = allowEditing;

        Title = moon.Name;

        BuildPage();
    }

    private void BuildPage()
    {
        VerticalStackLayout pageLayout = new VerticalStackLayout
        {
            Padding = 16,
            Spacing = 10
        };

        pageLayout.Children.Add(PageHelpers.MakeHeading(moon.Name));

        pageLayout.Children.Add(new Image
        {
            Source = ImageHelper.GetMoonImage(moon),
            HeightRequest = 220,
            Aspect = Aspect.AspectFit,
            HorizontalOptions = LayoutOptions.Start
        });

        if (moon.Mass.HasValue)
        {
            pageLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"Mass: {moon.Mass.Value:0.########} lunar masses"));
        }

        if (moon.OrbitalDistance.HasValue)
        {
            pageLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"Orbital distance: {moon.OrbitalDistance.Value:0.##} km"));
        }

        if (moon.RotationPeriod.HasValue)
        {
            pageLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"Rotation period: {moon.RotationPeriod.Value:0.##} hours"));
        }

        if (moon.SurfaceGravity.HasValue)
        {
            pageLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"Surface gravity: {moon.SurfaceGravity.Value:0.###} m/s²"));
        }

        if (!string.IsNullOrWhiteSpace(moon.Atmosphere))
        {
            pageLayout.Children.Add(
                PageHelpers.MakeLabel("Atmosphere: " + moon.Atmosphere));
        }

        pageLayout.Children.Add(PageHelpers.MakeLabel(moon.Details));


        if (allowEditing)
        {
            Button editButton = PageHelpers.MakeButton("Edit Moon");

            editButton.Clicked += async (sender, e) =>
            {
                await Navigation.PushAsync(new EditMoonPage(moon));
            };

            pageLayout.Children.Add(editButton);

            Button deleteButton = new Button
            {
                Text = "Delete Moon",
                BackgroundColor = Colors.DarkRed,
                TextColor = Colors.White,
                Margin = new Thickness(0, 12, 0, 0)
            };

            deleteButton.Clicked += async (sender, e) =>
            {
                bool confirm = await DisplayAlertAsync(
                    "Delete Moon",
                    $"Delete '{moon.Name}'?",
                    "Delete",
                    "Cancel");

                if (!confirm)
                    return;

                await DatabaseService.Instance.DeleteMoonAsync(moon);
                await Navigation.PopAsync();
            };

            pageLayout.Children.Add(deleteButton);
        }

        Content = new ScrollView
        {
            Content = pageLayout
        };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        Title = moon.Name;
        BuildPage();
    }
}
