using SQLite;

namespace StarCatalog.Models;

public class ConstellationStar
{
    [PrimaryKey, AutoIncrement]
    public int ConstellationStarId { get; set; }

    public int ConstellationId { get; set; }
    public int StarId { get; set; }
}
