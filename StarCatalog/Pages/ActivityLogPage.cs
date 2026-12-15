
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using StarCatalog.Data;
using StarCatalog.Models;
using System.IO;
using System.Text;
using CommunityToolkit.Maui.Storage;

namespace StarCatalog.Pages;

public class ActivityLogPage : ContentPage
{
    private readonly VerticalStackLayout activityLayout;

    public ActivityLogPage()
    {
        Title = "Activity Log";

        activityLayout = new VerticalStackLayout
        {
            Spacing = 10
        };

        Button refreshButton = PageHelpers.MakeButton("Refresh Log");

        refreshButton.Clicked += async (sender, e) =>
        {
            await LoadActivityAsync();
        };


        Button exportButton = PageHelpers.MakeButton("Export Activity Log CSV");

        exportButton.Clicked += async (sender, e) =>
        {
            await ExportActivityAsync();
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 16,
                Spacing = 12,
                Children =
                {
                    PageHelpers.MakeHeading("Activity Log"),

                    PageHelpers.MakeLabel(
                        "Recent actions performed by all registered users."),

                    refreshButton,
                    exportButton,
                    activityLayout
                }
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadActivityAsync();
    }

    private async Task LoadActivityAsync()
    {
        activityLayout.Children.Clear();

        List<ActivityLog> activities =
            await DatabaseService.Instance.GetActivityLogsAsync();

        foreach (ActivityLog activity in activities)
        {
            VerticalStackLayout itemLayout = new VerticalStackLayout
            {
                Spacing = 5,
                Padding = 10,
                BackgroundColor = Colors.LightGray
            };

            itemLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"{activity.Username} - {activity.Action}"));

            itemLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"Object: {activity.ObjectName}"));

            itemLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"Type: {activity.ObjectType}"));

            itemLayout.Children.Add(
                PageHelpers.MakeLabel(
                    $"Date: {activity.Timestamp.ToLocalTime():g}"));

            activityLayout.Children.Add(itemLayout);
        }

        if (activities.Count == 0)
        {
            activityLayout.Children.Add(
                PageHelpers.MakeLabel("No activity has been recorded."));
        }
    }


    private async Task ExportActivityAsync()
    {
        List<ActivityLog> activities =
            await DatabaseService.Instance.GetActivityLogsAsync();

        if (activities.Count == 0)
        {
            await DisplayAlertAsync(
                "Export Activity",
                "There are no activity records to export.",
                "OK");

            return;
        }

        StringBuilder csv = new StringBuilder();

        csv.AppendLine(
            "Username,Action,Object Name,Object Type,Object ID,Timestamp");

        foreach (ActivityLog activity in activities)
        {
            csv.AppendLine(
                $"{CsvEscape(activity.Username)}," +
                $"{CsvEscape(activity.Action)}," +
                $"{CsvEscape(activity.ObjectName)}," +
                $"{CsvEscape(activity.ObjectType)}," +
                $"{activity.ObjectId}," +
                $"{CsvEscape(activity.Timestamp.ToLocalTime().ToString("g"))}");
        }

        using MemoryStream stream = new MemoryStream(
            Encoding.UTF8.GetBytes(csv.ToString()));

        var result = await FileSaver.Default.SaveAsync(
            "ActivityLog.csv",
            stream);

        if (result.IsSuccessful)
        {
            await DisplayAlertAsync(
                "Export Complete",
                "The activity log was exported successfully.",
                "OK");
        }
    }

    private string CsvEscape(string value)
    {
        if (string.IsNullOrEmpty(value))
            return "";

        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

}
