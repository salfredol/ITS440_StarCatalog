using SQLite;

namespace StarCatalog.Models
{
    public class UserBookmark
    {
        [PrimaryKey, AutoIncrement]
        public int BookmarkId { get; set; }

        public int UserId { get; set; }

        public int ObjectId { get; set; }

        public string ObjectType { get; set; } = string.Empty;
    }
}