namespace StarCatalog.Models;

// This class lets the catalog display Star and AstroObject records in one list.
public class CatalogItem
{
    public Star? Star { get; set; }
    public AstroObject? AstroObject { get; set; }

    public string Name
    {
        get
        {
            if (Star != null)
                return Star.Name;

            return AstroObject?.Name ?? string.Empty;
        }
    }

    public string Category
    {
        get
        {
            if (Star != null)
                return "Star";

            return AstroObject?.Category ?? string.Empty;
        }
    }

    public string Summary
    {
        get
        {
            if (Star != null)
                return $"{Star.DistanceLy:0.##} light-years | {Star.Type}";

            if (AstroObject != null)
                return $"{AstroObject.DistanceLy:0.##} light-years | {AstroObject.Category}";

            return string.Empty;
        }
    }

    public override string ToString()
    {
        return Name;
    }
}
