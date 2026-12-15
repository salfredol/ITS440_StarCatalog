using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace StarCatalog.Models
{
public class UserAccount {    

        [PrimaryKey, AutoIncrement]
        public int UserId { get; set; }

        [Unique, NotNull]
        public string Username { get; set; } = string.Empty;

        [NotNull]
        public string Password { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public bool IsAdmin { get; set; } = false;
    }
}
