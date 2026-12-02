using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;

namespace StarCatalog.Pages;

public class CatalogPage : ContentPage
{
    private readonly CollectionView catalogList;
    private readonly SearchBar searchBar;
    private List<CatalogItem> allItems = new();

    public CatalogPage()
    {
        Title = "Catalog";

        searchBar = new SearchBar
        {
            Placeholder = "Search stars and objects"
        };
        searchBar.TextChanged += SearchBar_TextChanged;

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
                searchBar,
                catalogList
            }
        };

        Grid.SetRow(searchBar, 0);
        Grid.SetRow(catalogList, 1);

     }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await DatabaseService.Instance.InitializeAsync();
        allItems = await DatabaseService.Instance.GetCatalogItemsAsync();
        catalogList.ItemsSource = allItems;
    }

    private void SearchBar_TextChanged(object? sender, TextChangedEventArgs e)
    {
        string searchText = e.NewTextValue?.ToLower() ?? string.Empty;

        catalogList.ItemsSource = allItems
            .Where(item => item.Name.ToLower().Contains(searchText)
                || item.Category.ToLower().Contains(searchText))
            .ToList();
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
