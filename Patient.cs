using SQLite;

namespace Alprogcitra1.Models
{
    [Table("Patients")]
    public class Patient
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int UserId { get; set; }

        // FK reference to supervising doctor (can be null/0 if not assigned)
        [Indexed]
        public int DoctorId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public int Age { get; set; }

        public string Gender { get; set; } = string.Empty;
    }
}
