using System.Collections.Generic;
using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StarCatalog.Pages;

public class BookmarkManagementPage : ContentPage
{
    private readonly VerticalStackLayout bookmarksLayout;

    public BookmarkManagementPage()
    {
        Title = "Bookmark Management";

        Button addButton = PageHelpers.MakeButton("Add New Object");

        addButton.Clicked += async (sender, e) =>
        {
            await Navigation.PushAsync(new AddObjectPage());
        };

        bookmarksLayout = new VerticalStackLayout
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
                    PageHelpers.MakeHeading("Bookmark Management"),

                    PageHelpers.MakeLabel(
                        "Select one of your bookmarked objects to view or edit it."),
                    
                    addButton,
                    bookmarksLayout
                }
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadBookmarksAsync();
    }

    private async Task LoadBookmarksAsync()
    {
        bookmarksLayout.Children.Clear();

        if (App.CurrentUser == null)
            return;

        List<UserBookmark> bookmarks =
            await DatabaseService.Instance.GetUserBookmarksAsync(
                App.CurrentUser.UserId);

        foreach (UserBookmark bookmark in bookmarks)
        {
            if (bookmark.ObjectType == "Star")
            {
                Star? star = await DatabaseService.Instance
                    .GetStarByIdAsync(bookmark.ObjectId);

                if (star == null)
                    continue;

                Button button = PageHelpers.MakeButton(
                    star.Name + " (Star)");

                button.Clicked += async (sender, e) =>
                {
                    await Navigation.PushAsync(
                        new StarPage(star, true));
                };

                bookmarksLayout.Children.Add(button);
            }
            else if (bookmark.ObjectType == "AstroObject")
            {
                AstroObject? astroObject = await DatabaseService.Instance
                    .GetAstroObjectByIdAsync(bookmark.ObjectId);

                if (astroObject == null)
                    continue;

                Button button = PageHelpers.MakeButton(
                    astroObject.Name + " (" + astroObject.Category + ")");

                button.Clicked += async (sender, e) =>
                {
                    await Navigation.PushAsync(
                        new ObjectPage(astroObject, true));
                };

                bookmarksLayout.Children.Add(button);
            }
        }

        if (bookmarksLayout.Children.Count == 0)
        {
            bookmarksLayout.Children.Add(
                PageHelpers.MakeLabel("You have no bookmarked objects."));
        }
    }
}
