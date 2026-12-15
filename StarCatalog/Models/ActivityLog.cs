using SQLite;

namespace StarCatalog.Models
{
    public class ActivityLog
    {
        [PrimaryKey, AutoIncrement]
        public int ActivityId { get; set; }

        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;

        public int ObjectId { get; set; }

        public string ObjectType { get; set; } = string.Empty;

        public string ObjectName { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; }
    }
}