using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;

namespace StarCatalog.Pages
{
    public class AccountPage : ContentPage
    {
        private readonly Label profileLabel;
        private readonly Entry newPasswordEntry;
        private readonly VerticalStackLayout usersListLayout;

        public AccountPage()
        {
            Title = "Account";

            profileLabel = PageHelpers.MakeLabel(string.Empty);

            newPasswordEntry = new Entry
            {
                Placeholder = "New password (min 6 characters)",
                IsPassword = true
            };

            Button updatePasswordButton = new Button
            {
                Text = "Update Password"
            };
            updatePasswordButton.Clicked += UpdatePasswordButton_Clicked;

            Button logoutButton = new Button
            {
                Text = "Sign Out"
            };
            logoutButton.Clicked += LogoutButton_Clicked;

            Button deleteAccountButton = new Button
            {
                Text = "Delete My Account",
                BackgroundColor = Colors.DarkRed,
                TextColor = Colors.White
            };
            deleteAccountButton.Clicked += DeleteAccountButton_Clicked;

            usersListLayout = new VerticalStackLayout { Spacing = 6 };

            Content = new ScrollView
            {
                Content = new VerticalStackLayout
                {
                    Padding = 16,
                    Spacing = 12,
                    Children =
                {
                    PageHelpers.MakeHeading("User Profile"),
                    profileLabel,
                    PageHelpers.MakeHeading("Change Password"),
                    newPasswordEntry,
                    updatePasswordButton,
                    PageHelpers.MakeHeading("Session & Account"),
                    logoutButton,
                    deleteAccountButton,
                    new BoxView { HeightRequest = 1, BackgroundColor = Colors.Gray, Margin = new Thickness(0, 8) },
                    PageHelpers.MakeHeading("Registered SQLite Users"),
                    usersListLayout
                }
                }
            };
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            UserAccount? current = App.CurrentUser;
            profileLabel.Text = current != null
                ? $"Logged in as: {current.DisplayName} (@{current.Username}) | ID #{current.UserId}"
                : "Not signed in.";

            await RefreshUsersListAsync();
        }

        private async Task RefreshUsersListAsync()
        {
            List<UserAccount> users = await DatabaseService.Instance.GetAllUsersAsync();
            usersListLayout.Children.Clear();

            foreach (UserAccount user in users)
            {
                usersListLayout.Children.Add(
                    PageHelpers.MakeLabel($"• {user.DisplayName} (@{user.Username})"));
            }
        }

        private async void UpdatePasswordButton_Clicked(object? sender, EventArgs e)
        {
            if (App.CurrentUser == null)
                return;

            string newPassword = newPasswordEntry.Text ?? string.Empty;
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                await DisplayAlertAsync("Validation Error", "New password must be at least 6 characters.", "OK");
                return;
            }

            await DatabaseService.Instance.UpdateUserPasswordAsync(App.CurrentUser.UserId, newPassword);
            App.CurrentUser.Password = newPassword;
            newPasswordEntry.Text = string.Empty;

            await DisplayAlertAsync("Success", "Password updated in SQLite.", "OK");
        }

        private void LogoutButton_Clicked(object? sender, EventArgs e)
        {
            App.CurrentUser = null;
            Application.Current!.MainPage = new LoginPage();
        }

        private async void DeleteAccountButton_Clicked(object? sender, EventArgs e)
        {
            if (App.CurrentUser == null)
                return;

            if (App.CurrentUser.Username.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                await DisplayAlertAsync(
                    "Action Blocked",
                    "The permanent 'admin' account cannot be deleted.",
                    "OK");
                return;
            }

            bool confirm = await DisplayAlertAsync(
                "Delete Account",
                $"Permanently delete user '{App.CurrentUser.Username}' from SQLite?",
                "Delete",
                "Cancel");

            if (!confirm)
                return;

            bool deleted = await DatabaseService.Instance.DeleteUserAsync(App.CurrentUser.UserId);
            if (!deleted)
            {
                await DisplayAlertAsync(
                    "Action Blocked",
                    "Cannot delete the last remaining administrator account.",
                    "OK");
                return;
            }

            App.CurrentUser = null;
            Application.Current!.MainPage = new LoginPage();
        }
    }
}