using System.Globalization;
using System.Text.Json;
using StarCatalog.Models;

namespace StarCatalog.Data;

public class USNOService
{
    private const string BaseUrl = "https://aa.usno.navy.mil/api";

    private static readonly HttpClient client = new HttpClient();

    public async Task<DailyAstronomy> GetDailyAstronomyAsync(
        DateTime date, double latitude, double longitude)
    {
        TimeZoneInfo localZone = TimeZoneInfo.Local;

        double timezone = localZone.BaseUtcOffset.TotalHours;
        bool dst = localZone.IsDaylightSavingTime(date);

        string dateText = date.ToString("yyyy-M-d");

        string url = $"{BaseUrl}/rstt/oneday?date={dateText}" +
            $"&coords={latitude.ToString(CultureInfo.InvariantCulture)}," +
            $"{longitude.ToString(CultureInfo.InvariantCulture)}" +
            $"&tz={timezone.ToString(CultureInfo.InvariantCulture)}" +
            $"&dst={dst.ToString().ToLower()}";

        string response = await client.GetStringAsync(url);

        using JsonDocument document = JsonDocument.Parse(response);

        JsonElement root = document.RootElement;

        CheckForError(root);

        JsonElement data = root
            .GetProperty("properties")
            .GetProperty("data");

        DailyAstronomy astronomy = new DailyAstronomy
        {
            MoonPhase = data.GetProperty("curphase").GetString() ?? "",
            Illumination = ReadIllumination(data.GetProperty("fracillum"))
        };

        if (data.TryGetProperty("closestphase", out JsonElement closest))
        {
            astronomy.ClosestPhase =
                closest.GetProperty("phase").GetString() ?? "";
        }

        astronomy.SunEvents = ReadDailyEvents(data, "sundata");
        astronomy.MoonEvents = ReadDailyEvents(data, "moondata");

        return astronomy;
    }

    private List<DailyEvent> ReadDailyEvents(
        JsonElement data, string propertyName)
    {
        List<DailyEvent> events = new();

        if (!data.TryGetProperty(propertyName, out JsonElement eventArray))
            return events;

        foreach (JsonElement item in eventArray.EnumerateArray())
        {
            string name = item.GetProperty("phen").GetString() ?? "";
            string time = item.GetProperty("time").ToString();

            if (time == "null")
                time = "Not available";

            events.Add(new DailyEvent
            {
                Name = name,
                Time = time
            });
        }

        return events;
    }

    public async Task<List<MoonPhaseEvent>> GetMoonPhasesAsync(DateTime date)
    {
        string dateText = date.ToString("yyyy-M-d");

        string url = $"{BaseUrl}/moon/phases/date?date={dateText}&nump=4";

        string response = await client.GetStringAsync(url);

        using JsonDocument document = JsonDocument.Parse(response);

        JsonElement root = document.RootElement;

        CheckForError(root);

        List<MoonPhaseEvent> phases = new();

        foreach (JsonElement item in root.GetProperty("phasedata").EnumerateArray())
        {
            string name = item.GetProperty("phase").GetString() ?? "";

            int year = ReadInteger(item.GetProperty("year"));
            int month = ReadInteger(item.GetProperty("month"));
            int day = ReadInteger(item.GetProperty("day"));

            string time = item.GetProperty("time").GetString() ?? "00:00";

            DateTime utcDate = DateTime.ParseExact(
                $"{year}-{month}-{day} {time}",
                "yyyy-M-d HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);

            DateTime localDate = TimeZoneInfo.ConvertTimeFromUtc(
                utcDate, TimeZoneInfo.Local);

            phases.Add(new MoonPhaseEvent
            {
                Name = name,
                Date = localDate
            });
        }

        return phases;
    }

    public async Task<List<SeasonEvent>> GetSeasonEventsAsync(int year)
    {
        TimeZoneInfo localZone = TimeZoneInfo.Local;

        double timezone = localZone.BaseUtcOffset.TotalHours;
        bool dst = localZone.SupportsDaylightSavingTime;

        string url = $"{BaseUrl}/seasons?year={year}" +
            $"&tz={timezone.ToString(CultureInfo.InvariantCulture)}" +
            $"&dst={dst.ToString().ToLower()}";

        string response = await client.GetStringAsync(url);

        using JsonDocument document = JsonDocument.Parse(response);

        JsonElement root = document.RootElement;

        CheckForError(root);

        List<SeasonEvent> events = new();

        foreach (JsonElement item in root.GetProperty("data").EnumerateArray())
        {
            string name = item.GetProperty("phenom").GetString() ?? "";

            int eventYear = ReadInteger(item.GetProperty("year"));
            int month = ReadInteger(item.GetProperty("month"));
            int day = ReadInteger(item.GetProperty("day"));

            string time = item.GetProperty("time").GetString() ?? "00:00";

            // The API may append ST or DT to the time.
            time = time.Substring(0, 5);

            DateTime eventDate = DateTime.ParseExact(
                $"{eventYear}-{month}-{day} {time}",
                "yyyy-M-d HH:mm",
                CultureInfo.InvariantCulture);

            events.Add(new SeasonEvent
            {
                Name = name,
                Date = eventDate
            });
        }

        return events;
    }

    private int ReadInteger(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Number)
            return element.GetInt32();

        if (element.ValueKind == JsonValueKind.String &&
            int.TryParse(
                element.GetString(),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out int result))
            return result;

        throw new Exception("Unable to read an integer value from the API.");
    }

    private void CheckForError(JsonElement root)
    {
        if (root.TryGetProperty("error", out JsonElement error))
        {
            throw new Exception(error.ToString());
        }
    }
    private double ReadIllumination(JsonElement element)
    {
        string value = element.ToString().Trim();

        if (value.EndsWith("%"))
        {
            value = value.Substring(0, value.Length - 1);
        }

        if (double.TryParse(
            value,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double result))
        {
            return result;
        }

        throw new Exception("Unable to read Moon illumination: " + element);
    }
}
