using SQLite;

namespace Alprogcitra1.Models
{
    [Table("Users")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Unique]
        public string Username { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        // Role can be: "Pasien", "Dokter", "Admin"
        public string Role { get; set; } = string.Empty;

        // JSON serialization of float[] embedding (16x16 / 256-dimensions)
        public string FaceEmbeddingJson { get; set; } = string.Empty;
    }
}
