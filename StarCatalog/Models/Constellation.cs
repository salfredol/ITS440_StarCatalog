using SQLite;

namespace StarCatalog.Models;

public class Constellation
{
    [PrimaryKey, AutoIncrement]
    public int ConstellationId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
