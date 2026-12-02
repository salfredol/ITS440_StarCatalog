using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;

namespace StarCatalog.Pages;

public class ComparisonPage : ContentPage
{
    private readonly Picker firstPicker;
    private readonly Picker secondPicker;
    private readonly VerticalStackLayout results;
    private List<CatalogItem> catalogItems = new();

    public ComparisonPage()
    {
        Title = "Compare";

        firstPicker = new Picker { Title = "Select first object" };
        secondPicker = new Picker { Title = "Select second object" };

        firstPicker.SelectedIndexChanged += SelectionChanged;
        secondPicker.SelectedIndexChanged += SelectionChanged;

        results = new VerticalStackLayout { Spacing = 8 };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 16,
                Spacing = 12,
                Children =
                {
                    PageHelpers.MakeHeading("Object Comparison"),
                    PageHelpers.MakeLabel("Choose two catalog entries to compare their basic information."),
                    firstPicker,
                    secondPicker,
                    results
                }
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await DatabaseService.Instance.InitializeAsync();
        catalogItems = await DatabaseService.Instance.GetCatalogItemsAsync();

        firstPicker.ItemsSource = catalogItems;
        secondPicker.ItemsSource = catalogItems;
    }

    private void SelectionChanged(object? sender, EventArgs e)
    {
        results.Children.Clear();

        CatalogItem? first = firstPicker.SelectedItem as CatalogItem;
        CatalogItem? second = secondPicker.SelectedItem as CatalogItem;

        if (first == null || second == null)
            return;

        if (first == second)
        {
            results.Children.Add(PageHelpers.MakeLabel("Select two different entries."));
            return;
        }

        results.Children.Add(PageHelpers.MakeHeading(first.Name));
        results.Children.Add(PageHelpers.MakeLabel("Category: " + first.Category));
        results.Children.Add(PageHelpers.MakeLabel("Distance: " + GetDistance(first)));

        results.Children.Add(new BoxView
        {
            HeightRequest = 1,
            BackgroundColor = Colors.Gray,
            Margin = new Thickness(0, 8)
        });

        results.Children.Add(PageHelpers.MakeHeading(second.Name));
        results.Children.Add(PageHelpers.MakeLabel("Category: " + second.Category));
        results.Children.Add(PageHelpers.MakeLabel("Distance: " + GetDistance(second)));
    }

    private string GetDistance(CatalogItem item)
    {
        if (item.Star != null)
            return $"{item.Star.DistanceLy:0.##} light-years";

        if (item.AstroObject != null)
            return $"{item.AstroObject.DistanceLy:0.##} light-years";

        return "Unknown";
    }
}
