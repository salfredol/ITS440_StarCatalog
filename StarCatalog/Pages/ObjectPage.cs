
using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;
using StarCatalog.Services;

namespace StarCatalog.Pages;

public class ObjectPage : ContentPage
{
    private readonly AstroObject astroObject;
    private readonly bool allowEditing;

    public ObjectPage(AstroObject selectedObject, bool allowEditing = false)
    private readonly AstroObject astroObject;

    public ObjectPage(AstroObject astroObject)
    {
        astroObject = selectedObject;
        this.allowEditing = allowEditing;

        this.astroObject = astroObject;
        Title = astroObject.Name;

        Button deleteButton = new Button
        {
            Text = "Delete Object",
            BackgroundColor = Colors.DarkRed,
            TextColor = Colors.White,
            HorizontalOptions = LayoutOptions.Start,
            Margin = new Thickness(0, 12, 0, 0)
        };
        deleteButton.Clicked += DeleteButton_Clicked;

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 16,
                Spacing = 10,
                Children =
                {
                    PageHelpers.MakeHeading(astroObject.Name),
                    new Image
                    {
                        Source = ImageHelper.GetAstroObjectImage(astroObject),
                        HeightRequest = 220,
                        Aspect = Aspect.AspectFit,
                        HorizontalOptions = LayoutOptions.Start
                    },
                    PageHelpers.MakeLabel("Category: " + astroObject.Category),
                    PageHelpers.MakeLabel($"Distance: {astroObject.DistanceLy:0.##} light-years"),
                    PageHelpers.MakeLabel(astroObject.Details),
                    deleteButton
                }
        BuildPage();
    }

    private void BuildPage()
    {
        VerticalStackLayout layout = new VerticalStackLayout
        {
            Padding = 16,
            Spacing = 10,
            Children =
            {
                PageHelpers.MakeHeading(astroObject.Name),

                new Image
                {
                    Source = ImageHelper.GetAstroObjectImage(astroObject),
                    HeightRequest = 220,
                    Aspect = Aspect.AspectFit,
                    HorizontalOptions = LayoutOptions.Start
                },

                PageHelpers.MakeLabel("Category: " + astroObject.Category),

                PageHelpers.MakeLabel(
                    $"Distance: {astroObject.DistanceLy:0.##} light-years"),

                PageHelpers.MakeLabel(astroObject.Details)
            }
        };

        if (allowEditing)
        {
            Button editButton = PageHelpers.MakeButton("Edit Object");

            editButton.Clicked += async (sender, e) =>
            {
                await Navigation.PushAsync(
                    new EditAstroObjectPage(astroObject));
            };

            layout.Children.Add(editButton);
        }

        Content = new ScrollView { Content = layout };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        Title = astroObject.Name;
        BuildPage();
    }

    private async void DeleteButton_Clicked(object? sender, EventArgs e)
    {
        bool confirm = await DisplayAlertAsync(
            "Delete Object",
            $"Are you sure you want to permanently delete '{astroObject.Name}'?",
            "Delete",
            "Cancel");

        if (!confirm)
            return;

        await DatabaseService.Instance.DeleteAstroObjectAsync(astroObject);
        await Navigation.PopAsync();
    }
}