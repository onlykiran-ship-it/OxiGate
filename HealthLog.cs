using SQLite;
using System;

namespace Alprogcitra1.Models
{
    [Table("HealthLogs")]
    public class HealthLog
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int PatientId { get; set; }

        public int SpO2 { get; set; }

        public int HeartRateBpm { get; set; }

        // Fuzzy Logic output: 0-100%
        public double RespiratoryHealthIndex { get; set; }

        // Neural Network prediction: "Aman", "Waspada", "Bahaya"
        public string HypoxiaRisk { get; set; } = string.Empty;

        // Feedback or notes from supervising doctor
        public string DoctorNotes { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
