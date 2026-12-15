using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;

namespace StarCatalog.Pages
{
    public class LoginPage : ContentPage
    {
        private readonly Entry usernameEntry;
        private readonly Entry passwordEntry;
        private readonly Entry displayNameEntry;
        private readonly Label errorLabel;

        public LoginPage()
        {
            Title = "Sign In";

            usernameEntry = new Entry
            {
                Placeholder = "Username (min 3 characters)",
                Text = "admin"
            };

            passwordEntry = new Entry
            {
                Placeholder = "Password (min 6 characters)",
                IsPassword = true,
                Text = "Password123!"
            };

            displayNameEntry = new Entry
            {
                Placeholder = "Display Name (optional, for new accounts)"
            };

            errorLabel = new Label
            {
                TextColor = Colors.Red,
                FontSize = 14,
                IsVisible = false
            };

            Button loginButton = new Button
            {
                Text = "Sign In"
            };
            loginButton.Clicked += LoginButton_Clicked;

            Button registerButton = new Button
            {
                Text = "Create Account"
            };
            registerButton.Clicked += RegisterButton_Clicked;

            Content = new ScrollView
            {
                Content = new VerticalStackLayout
                {
                    Padding = 24,
                    Spacing = 12,
                    VerticalOptions = LayoutOptions.Center,
                    Children =
                {
                    PageHelpers.MakeHeading("Star Catalog Login"),
                    PageHelpers.MakeLabel("Sign in to your account or create a new user profile."),
                    usernameEntry,
                    passwordEntry,
                    displayNameEntry,
                    errorLabel,
                    loginButton,
                    registerButton
                }
                }
            };
        }

        private bool ValidateInputs(out string username, out string password)
        {
            username = usernameEntry.Text?.Trim() ?? string.Empty;
            password = passwordEntry.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
            {
                ShowError("Username must be at least 3 characters.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                ShowError("Password must be at least 6 characters.");
                return false;
            }

            errorLabel.IsVisible = false;
            return true;
        }

        private async void LoginButton_Clicked(object? sender, EventArgs e)
        {
            if (!ValidateInputs(out string username, out string password))
                return;

            UserAccount? user = await DatabaseService.Instance.ValidateUserAsync(username, password);
            if (user == null)
            {
                ShowError("Invalid username or password.");
                return;
            }

            App.CurrentUser = user;
            Application.Current!.MainPage = new MainTabbedPage();
        }

        private async void RegisterButton_Clicked(object? sender, EventArgs e)
        {
            if (!ValidateInputs(out string username, out string password))
                return;

            string displayName = displayNameEntry.Text?.Trim() ?? string.Empty;
            bool created = await DatabaseService.Instance.RegisterUserAsync(username, password, displayName);

            if (!created)
            {
                ShowError("That username is already taken.");
                return;
            }

            await DisplayAlert("Account Created", $"User '{username}' registered. You can now sign in.", "OK");
        }

        private void ShowError(string message)
        {
            errorLabel.Text = message;
            errorLabel.IsVisible = true;
        }
    }
}