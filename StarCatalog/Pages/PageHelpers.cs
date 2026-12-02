using Microsoft.Maui.Controls;

namespace StarCatalog.Pages;

public static class PageHelpers
{
    public static Label MakeHeading(string text)
    {
        return new Label
        {
            Text = text,
            FontSize = 24,
            FontAttributes = FontAttributes.Bold
        };
    }

    public static Label MakeLabel(string text)
    {
        return new Label
        {
            Text = text,
            FontSize = 16
        };
    }

    public static Button MakeButton(string text)
    {
        return new Button
        {
            Text = text,
            HorizontalOptions = LayoutOptions.Start
        };
    }
}
