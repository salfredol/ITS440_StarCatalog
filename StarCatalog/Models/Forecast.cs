namespace StarCatalog.Models;

public class DailyAstronomy
{
    public string MoonPhase { get; set; } = "";
    public double Illumination { get; set; }
    public string ClosestPhase { get; set; } = "";

    public List<DailyEvent> SunEvents { get; set; } = new();
    public List<DailyEvent> MoonEvents { get; set; } = new();
}

public class DailyEvent
{
    public string Name { get; set; } = "";
    public string Time { get; set; } = "";
}

public class MoonPhaseEvent
{
    public string Name { get; set; } = "";
    public DateTime Date { get; set; }
}

public class SeasonEvent
{
    public string Name { get; set; } = "";
    public DateTime Date { get; set; }
}
