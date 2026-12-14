
using Microsoft.Maui.Controls;
using StarCatalog.Models;

namespace StarCatalog.Services;

public static class ImageHelper
{
    public static ImageSource GetPlanetImage(Planet planet)
    {
        if (!string.IsNullOrWhiteSpace(planet.ImageName))
            return GetImage(planet.ImageName);

        if (planet.Type.ToLower() == "terrestrial")
            return GetImage("terrestrialplanet.jpg");

        if (planet.Type.ToLower() == "gas giant")
            return GetImage("gasplanet.jpg");

        return GetImage("notfound.jpg");
    }

    public static ImageSource GetMoonImage(Moon moon)
    {
        if (!string.IsNullOrWhiteSpace(moon.ImageName))
            return GetImage(moon.ImageName);

        return GetImage("moon.jpg");
    }

    public static ImageSource GetStarImage(Star star)
    {
        if (!string.IsNullOrWhiteSpace(star.ImageName))
            return GetImage(star.ImageName);

        if (!string.IsNullOrWhiteSpace(star.SpectralClass))
        {
            string spectralClass = star.SpectralClass.Substring(0, 1).ToLower();

            return GetImage("star_" + spectralClass + ".jpg");
        }
        return GetImage("notfound.jpg");
    }

    public static ImageSource GetAstroObjectImage(AstroObject astroObject)
    {
        if (!string.IsNullOrWhiteSpace(astroObject.ImageName))
            return GetImage(astroObject.ImageName);

        if (!string.IsNullOrWhiteSpace(astroObject.Category))
        {
            string category = astroObject.Category.ToLower().Replace(" ", "_");

            return GetImage(category + ".jpg");
        }

        return GetImage("notfound.jpg");
    }

    public static ImageSource GetConstellationImage(string name)
    {
        string filename = name.ToLower().Replace(" ", "_") + ".jpg";

        return GetImage(filename);
    }

    private static ImageSource GetImage(string filename)
    {
        return ImageSource.FromFile(filename);
    }
}
