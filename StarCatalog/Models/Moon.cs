using SQLite;

namespace StarCatalog.Models;

public class Moon
{
    [PrimaryKey, AutoIncrement]
    public int MoonId { get; set; }

    public int PlanetId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
}
