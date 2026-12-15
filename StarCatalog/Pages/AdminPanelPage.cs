using System;
using System.Collections.Generic;
using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;
using System.Threading.Tasks;

namespace StarCatalog.Pages
{
    public class AdminPanelPage : ContentPage
    {
        private readonly VerticalStackLayout usersListLayout;

        public AdminPanelPage()
        {
            Title = "Admin Panel";

            usersListLayout = new VerticalStackLayout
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
                        PageHelpers.MakeHeading("Administrator Panel"),

                        PageHelpers.MakeLabel(
                            "Manage registered users and administrator privileges."),

                        PageHelpers.MakeHeading("Registered Users"),

                        usersListLayout
                    }
                }
            };
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await RefreshUsersListAsync();
        }

        private async Task RefreshUsersListAsync()
        {
            List<UserAccount> users =
                await DatabaseService.Instance.GetAllUsersAsync();

            usersListLayout.Children.Clear();

            foreach (UserAccount user in users)
            {
                VerticalStackLayout userLayout =
                    new VerticalStackLayout
                    {
                        Spacing = 5,
                        Padding = 10,
                        BackgroundColor = Colors.LightGray
                    };

                userLayout.Children.Add(
                    PageHelpers.MakeLabel(
                        $"{user.DisplayName} (@{user.Username})"));

                userLayout.Children.Add(
                    PageHelpers.MakeLabel(
                        $"User ID: {user.UserId}"));

                userLayout.Children.Add(
                    PageHelpers.MakeLabel(
                        user.IsAdmin
                            ? "Role: Administrator"
                            : "Role: Regular User"));

                if (user.Username.Equals(
                    "admin",
                    StringComparison.OrdinalIgnoreCase))
                {
                    userLayout.Children.Add(
                        PageHelpers.MakeLabel(
                            "Permanent administrator account."));
                }
                else
                {
                    Button roleButton = new Button
                    {
                        Text = user.IsAdmin
                            ? "Remove Administrator Status"
                            : "Make Administrator"
                    };

                    roleButton.Clicked += async (sender, e) =>
                    {
                        await ChangeUserRoleAsync(user);
                    };

                    userLayout.Children.Add(roleButton);
                }

                usersListLayout.Children.Add(userLayout);
            }
        }

        private async Task ChangeUserRoleAsync(UserAccount user)
        {
            bool newStatus = !user.IsAdmin;

            string action = newStatus
                ? "promote"
                : "demote";

            bool confirm = await DisplayAlertAsync(
                "Confirm Change",
                $"Are you sure you want to {action} {user.Username}?",
                "Confirm",
                "Cancel");

            if (!confirm)
                return;

            bool updated =
                await DatabaseService.Instance.UpdateUserAdminStatusAsync(
                    user.UserId,
                    newStatus);

            if (!updated)
            {
                await DisplayAlertAsync(
                    "Unable to Update",
                    "This account cannot be demoted. At least one administrator must remain, and the permanent admin account cannot be demoted.",
                    "OK");

                return;
            }

            await RefreshUsersListAsync();
        }
    }
}