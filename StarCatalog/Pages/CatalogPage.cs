using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Text;
using CommunityToolkit.Maui.Storage;

namespace StarCatalog.Pages
{
    public class CatalogPage : ContentPage
    {
        private readonly CollectionView catalogList;
        private readonly SearchBar searchBar;
        private readonly Picker distancePicker;
        private readonly Picker spectralPicker;
        private readonly Picker categoryPicker;
        private readonly Picker planetsPicker;
        private readonly Picker bookmarkPicker;

        private List<CatalogItem> allItems = new();
        private HashSet<int> starsWithPlanets = new();
        private HashSet<string> bookmarkedItems = new();

        public CatalogPage()
        {
            Title = "Catalog";

            ToolbarItems.Add(new ToolbarItem
            {
                Text = "Export Bookmarks",
                Command = new Command(async () => await ExportBookmarksAsync())
            });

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

            bookmarkPicker = new Picker
            {
                Title = "Bookmarks",
                ItemsSource = new List<string>
                {
                    "All Items",
                    "Bookmarked Only"
                },
                SelectedIndex = 0
            };
            bookmarkPicker.SelectedIndexChanged += Filter_Changed;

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
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto }
                },
                Children =
                {
                    distancePicker,
                    spectralPicker,
                    categoryPicker,
                    planetsPicker,
                    bookmarkPicker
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

            Grid.SetRow(bookmarkPicker, 3);
            Grid.SetColumn(bookmarkPicker, 0);
            Grid.SetColumnSpan(bookmarkPicker, 2);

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
                    name.SetBinding(
                        Label.TextProperty,
                        nameof(CatalogItem.Name));

                    Label summary = new Label
                    {
                        FontSize = 14,
                        TextColor = Colors.Gray
                    };
                    summary.SetBinding(
                        Label.TextProperty,
                        nameof(CatalogItem.Summary));

                    Button bookmarkButton = new Button
                    {
                        FontSize = 13,
                        Padding = new Thickness(12, 5),
                        HorizontalOptions = LayoutOptions.Start
                    };

                    VerticalStackLayout itemLayout =
                        new VerticalStackLayout
                        {
                            Padding = new Thickness(10, 8),
                            Spacing = 3,
                            Children =
                            {
                                name,
                                summary,
                                bookmarkButton
                            }
                        };

                    // Update button text when an item is displayed.
                    itemLayout.BindingContextChanged += (sender, e) =>
                    {
                        if (itemLayout.BindingContext is CatalogItem item)
                        {
                            bookmarkButton.Text =
                                IsItemBookmarked(item)
                                    ? "Remove Bookmark"
                                    : "Bookmark";
                        }
                    };

                    bookmarkButton.Clicked += async (sender, e) =>
                    {
                        if (itemLayout.BindingContext is CatalogItem item)
                        {
                            await ToggleBookmarkAsync(
                                item, bookmarkButton);
                        }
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

            // Load bookmarks belonging to the current user.
            bookmarkedItems.Clear();

            if (App.CurrentUser != null)
            {
                List<UserBookmark> bookmarks =
                    await DatabaseService.Instance.GetUserBookmarksAsync(
                        App.CurrentUser.UserId);

                foreach (UserBookmark bookmark in bookmarks)
                {
                    bookmarkedItems.Add(
                        GetBookmarkKey(
                            bookmark.ObjectId,
                            bookmark.ObjectType));
                }
            }

            ApplyFilters();
        }

        private string GetBookmarkKey(int objectId, string objectType)
        {
            return objectType + "_" + objectId;
        }

        private bool IsItemBookmarked(CatalogItem item)
        {
            if (item.Star != null)
            {
                return bookmarkedItems.Contains(
                    GetBookmarkKey(item.Star.StarId, "Star"));
            }

            if (item.AstroObject != null)
            {
                return bookmarkedItems.Contains(
                    GetBookmarkKey(item.AstroObject.ObjectId, "AstroObject"));
            }

            return false;
        }

        private async Task ToggleBookmarkAsync(
            CatalogItem item, Button bookmarkButton)
        {
            if (App.CurrentUser == null)
                return;

            int objectId;
            string objectType;

            if (item.Star != null)
            {
                objectId = item.Star.StarId;
                objectType = "Star";
            }
            else if (item.AstroObject != null)
            {
                objectId = item.AstroObject.ObjectId;
                objectType = "AstroObject";
            }
            else
            {
                return;
            }

            string key = GetBookmarkKey(objectId, objectType);

            if (bookmarkedItems.Contains(key))
            {
                bool removed =
                    await DatabaseService.Instance.RemoveBookmarkAsync(
                        App.CurrentUser,
                        objectId,
                        objectType,
                        item.Name);

                if (removed)
                    bookmarkedItems.Remove(key);
            }
            else
            {
                bool added =
                    await DatabaseService.Instance.AddBookmarkAsync(
                        App.CurrentUser,
                        objectId,
                        objectType,
                        item.Name);

                if (added)
                    bookmarkedItems.Add(key);
            }

            bookmarkButton.Text = IsItemBookmarked(item)
                ? "Remove Bookmark"
                : "Bookmark";

            ApplyFilters();
        }


        private async Task ExportBookmarksAsync()
        {
            if (App.CurrentUser == null)
                return;

            List<UserBookmark> bookmarks =
                await DatabaseService.Instance.GetUserBookmarksAsync(
                    App.CurrentUser.UserId);

            if (bookmarks.Count == 0)
            {
                await DisplayAlert(
                    "Export Bookmarks",
                    "You have no bookmarked items to export.",
                    "OK");

                return;
            }

            StringBuilder csv = new StringBuilder();

            csv.AppendLine("Name,Object Type,Category,Distance (ly),Spectral Class");

            foreach (UserBookmark bookmark in bookmarks)
            {
                if (bookmark.ObjectType == "Star")
                {
                    Star? star = await DatabaseService.Instance
                        .GetStarByIdAsync(bookmark.ObjectId);

                    if (star == null)
                        continue;

                    csv.AppendLine(
                        $"{CsvEscape(star.Name)}," +
                        $"Star," +
                        $"{CsvEscape(star.Type)}," +
                        $"{star.DistanceLy}," +
                        $"{CsvEscape(star.SpectralClass)}");
                }
                else if (bookmark.ObjectType == "AstroObject")
                {
                    AstroObject? astroObject = await DatabaseService.Instance
                        .GetAstroObjectByIdAsync(bookmark.ObjectId);

                    if (astroObject == null)
                        continue;

                    csv.AppendLine(
                        $"{CsvEscape(astroObject.Name)}," +
                        $"AstroObject," +
                        $"{CsvEscape(astroObject.Category)}," +
                        $"{astroObject.DistanceLy}," +
                        "");
                }
            }

            using MemoryStream stream = new MemoryStream(
                Encoding.UTF8.GetBytes(csv.ToString()));

            var result = await FileSaver.Default.SaveAsync(
                "BookmarkedAstronomyObjects.csv",
                stream);

            if (result.IsSuccessful)
            {
                await DisplayAlert(
                    "Export Complete",
                    "Your bookmarks were exported successfully.",
                    "OK");
            }
        }

        private string CsvEscape(string value)
        {
            if (string.IsNullOrEmpty(value))
                return "";

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private void SearchBar_TextChanged(
            object? sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Filter_Changed(object? sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string searchText =
                searchBar.Text?.ToLower() ?? string.Empty;

            int distanceIndex = distancePicker.SelectedIndex;

            string spectralClass =
                spectralPicker.SelectedItem?.ToString() ?? "All";

            string category =
                categoryPicker.SelectedItem?.ToString() ?? "All";

            string planetFilter =
                planetsPicker.SelectedItem?.ToString() ?? "All Stars";

            string bookmarkFilter =
                bookmarkPicker.SelectedItem?.ToString() ?? "All Items";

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
                            spectralClass,
                            StringComparison.OrdinalIgnoreCase))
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

                    bool hasPlanets =
                        starsWithPlanets.Contains(item.Star.StarId);

                    if (planetFilter == "Stars With Planets" && !hasPlanets)
                        return false;

                    if (planetFilter == "Stars Without Planets" && hasPlanets)
                        return false;
                }

                // Bookmark filter
                if (bookmarkFilter == "Bookmarked Only")
                {
                    if (!IsItemBookmarked(item))
                        return false;
                }

                return true;

            }).ToList();
        }

        private async void CatalogList_SelectionChanged(
            object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault()
                is not CatalogItem selectedItem)
                return;

            catalogList.SelectedItem = null;

            bool allowEditing = App.CurrentUser?.IsAdmin == true;

            if (selectedItem.Star != null)
                await Navigation.PushAsync(
                    new StarPage(selectedItem.Star, allowEditing));
            else if (selectedItem.AstroObject != null)
                await Navigation.PushAsync(
                    new ObjectPage(selectedItem.AstroObject, allowEditing));
        }
    }
}