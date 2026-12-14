using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;
using System.Collections.Generic;
using System.Linq;

namespace StarCatalog.Pages;

public class CatalogPage : ContentPage
{
    private readonly CollectionView catalogList;
    private readonly SearchBar searchBar;
    private readonly Picker distancePicker;
    private readonly Picker spectralPicker;
    private readonly Picker categoryPicker;
    private readonly Picker planetsPicker;

    private List<CatalogItem> allItems = new();
    private HashSet<int> starsWithPlanets = new();

    public CatalogPage()
    {
        Title = "Catalog";

        searchBar = new SearchBar
        {
            Placeholder = "Search stars and objects"
        };
        searchBar.TextChanged += SearchBar_TextChanged;

        distancePicker = new Picker
        {
            Title = "Distance",
            ItemsSource = new List<string>
            {
                "All Distances",
                "0–10 ly",
                "10–20 ly",
                "20–30 ly",
                "30–40 ly",
                "40–50 ly",
                "50–60 ly",
                "60–70 ly",
                "70–80 ly",
                "80–90 ly",
                "90–100 ly"
            },
            SelectedIndex = 0
        };
        distancePicker.SelectedIndexChanged += Filter_Changed;

        spectralPicker = new Picker
        {
            Title = "Spectral Class",
            ItemsSource = new List<string>
            {
                "All", "O", "B", "A", "F", "G", "K", "M"
            },
            SelectedIndex = 0
        };
        spectralPicker.SelectedIndexChanged += Filter_Changed;

        categoryPicker = new Picker
        {
            Title = "Object Category",
            ItemsSource = new List<string>
            {
                "All",
                "Supermassive black hole",
                "Black hole",
                "Quasar",
                "Pulsar / neutron star",
                "Free-floating planetary-mass object"
            },
            SelectedIndex = 0
        };
        categoryPicker.SelectedIndexChanged += Filter_Changed;

        planetsPicker = new Picker
        {
            Title = "Planet Association",
            ItemsSource = new List<string>
            {
                "All Stars",
                "Stars With Planets",
                "Stars Without Planets"
            },
            SelectedIndex = 0
        };
        planetsPicker.SelectedIndexChanged += Filter_Changed;

        Grid filterGrid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Star },
                new ColumnDefinition { Width = GridLength.Star }
            },
            RowDefinitions =
            {
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Auto }
            },
            Children =
            {
                distancePicker,
                spectralPicker,
                categoryPicker,
                planetsPicker
            },
            ColumnSpacing = 8,
            RowSpacing = 4
        };

        Grid.SetRow(distancePicker, 0);
        Grid.SetColumn(distancePicker, 0);

        Grid.SetRow(spectralPicker, 0);
        Grid.SetColumn(spectralPicker, 1);

        Grid.SetRow(categoryPicker, 1);
        Grid.SetColumn(categoryPicker, 0);
        Grid.SetColumnSpan(categoryPicker, 2);

        Grid.SetRow(planetsPicker, 2);
        Grid.SetColumn(planetsPicker, 0);
        Grid.SetColumnSpan(planetsPicker, 2);

        catalogList = new CollectionView
        {
            SelectionMode = SelectionMode.Single,
            ItemTemplate = new DataTemplate(() =>
            {
                Label name = new Label
                {
                    FontSize = 18,
                    FontAttributes = FontAttributes.Bold
                };
                name.SetBinding(Label.TextProperty, nameof(CatalogItem.Name));

                Label summary = new Label
                {
                    FontSize = 14,
                    TextColor = Colors.Gray
                };
                summary.SetBinding(Label.TextProperty, nameof(CatalogItem.Summary));

                VerticalStackLayout itemLayout = new VerticalStackLayout
                {
                    Padding = new Thickness(10, 8),
                    Spacing = 3,
                    Children = { name, summary }
                };

                return itemLayout;
            })
        };

        catalogList.SelectionChanged += CatalogList_SelectionChanged;

        VerticalStackLayout controls = new VerticalStackLayout
        {
            Spacing = 4,
            Children =
            {
                searchBar,
                filterGrid
            }
        };

        Content = new Grid
        {
            Padding = 12,
            RowDefinitions =
            {
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Star }
            },
            Children =
            {
                controls,
                catalogList
            }
        };

        Grid.SetRow(controls, 0);
        Grid.SetRow(catalogList, 1);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await DatabaseService.Instance.InitializeAsync();

        allItems = await DatabaseService.Instance.GetCatalogItemsAsync();

        List<Planet> planets =
            await DatabaseService.Instance.GetAllPlanetsAsync();

        starsWithPlanets = planets
            .Select(p => p.StarId)
            .ToHashSet();

        catalogList.ItemsSource = allItems;
    }

    private void SearchBar_TextChanged(object? sender, TextChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        string searchText = searchBar.Text?.ToLower() ?? string.Empty;
        int distanceIndex = distancePicker.SelectedIndex;
        string spectralClass = spectralPicker.SelectedItem?.ToString() ?? "All";
        string category = categoryPicker.SelectedItem?.ToString() ?? "All";
        string planetFilter = planetsPicker.SelectedItem?.ToString() ?? "All Stars";

        catalogList.ItemsSource = allItems.Where(item =>
        {
            // Search filter
            if (!item.Name.ToLower().Contains(searchText) &&
                !item.Category.ToLower().Contains(searchText))
                return false;

            // Distance filter
            if (distanceIndex > 0)
            {
                double distance = item.Star != null
                    ? item.Star.DistanceLy
                    : item.AstroObject?.DistanceLy ?? 0;

                double minDistance = (distanceIndex - 1) * 10;
                double maxDistance = distanceIndex * 10;

                if (distance < minDistance || distance >= maxDistance)
                    return false;
            }

            // Spectral class filter
            if (spectralClass != "All")
            {
                if (item.Star == null ||
                    !item.Star.SpectralClass.StartsWith(
                        spectralClass, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            // Object category filter
            if (category != "All")
            {
                if (item.AstroObject == null ||
                    item.AstroObject.Category != category)
                    return false;
            }

            // Planet association filter
            if (planetFilter != "All Stars")
            {
                if (item.Star == null)
                    return false;

                bool hasPlanets = starsWithPlanets.Contains(item.Star.StarId);

                if (planetFilter == "Stars With Planets" && !hasPlanets)
                    return false;

                if (planetFilter == "Stars Without Planets" && hasPlanets)
                    return false;
            }

            return true;

        }).ToList();
    }

    private async void CatalogList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not CatalogItem selectedItem)
            return;

        catalogList.SelectedItem = null;

        if (selectedItem.Star != null)
            await Navigation.PushAsync(new StarPage(selectedItem.Star));
        else if (selectedItem.AstroObject != null)
            await Navigation.PushAsync(new ObjectPage(selectedItem.AstroObject));
    }
}
