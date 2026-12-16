using System;
using System.Collections.Generic;
using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;

namespace StarCatalog.Pages
{
    public class AccountPage : ContentPage
    {
        private readonly Label profileLabel;
        private readonly Entry newPasswordEntry;
        private readonly Button deleteAccountButton;
        private readonly BoxView usersDivider;
        private readonly Label usersHeading;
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

            deleteAccountButton = new Button
            {
                Text = "Delete My Account",
                BackgroundColor = Colors.DarkRed,
                TextColor = Colors.White
            };
            deleteAccountButton.Clicked += DeleteAccountButton_Clicked;

            usersDivider = new BoxView
            {
                HeightRequest = 1,
                BackgroundColor = Colors.Gray,
                Margin = new Thickness(0, 8),
                IsVisible = false
            };

            usersHeading = PageHelpers.MakeHeading("Registered SQLite Users");
            usersHeading.IsVisible = false;

            usersListLayout = new VerticalStackLayout
            {
                Spacing = 6,
                IsVisible = false
            };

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
                        usersDivider,
                        usersHeading,
                        usersListLayout
                    }
                }
            };
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            UserAccount? current = App.CurrentUser;
            bool isAdmin = current?.IsAdmin == true;
            bool isPermanentAdmin = current != null &&
                current.Username.Equals("admin", StringComparison.OrdinalIgnoreCase);

            profileLabel.Text = current != null
                ? $"Logged in as: {current.DisplayName} (@{current.Username}) | ID #{current.UserId}" +
                  (isAdmin ? " [Admin]" : "")
                : "Not signed in.";

            // Hide Delete button for the permanent 'admin' account
            deleteAccountButton.IsVisible = current != null && !isPermanentAdmin;

            // Only show the registered SQLite users list to administrators
            usersDivider.IsVisible = isAdmin;
            usersHeading.IsVisible = isAdmin;
            usersListLayout.IsVisible = isAdmin;

            if (isAdmin)
            {
                await RefreshUsersListAsync();
            }
            else
            {
                usersListLayout.Children.Clear();
            }
        }

        private async Task RefreshUsersListAsync()
        {
            if (App.CurrentUser?.IsAdmin != true)
                return;

            List<UserAccount> users = await DatabaseService.Instance.GetAllUsersAsync();
            usersListLayout.Children.Clear();

            foreach (UserAccount user in users)
            {
                string roleTag = user.IsAdmin ? " [Admin]" : "";
                usersListLayout.Children.Add(
                    PageHelpers.MakeLabel($"• {user.DisplayName} (@{user.Username}){roleTag}"));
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