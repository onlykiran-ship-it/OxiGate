using Alprogcitra1.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Alprogcitra1.Services
{
    public interface IDatabaseService
    {
        Task InitializeAsync();
        
        // User Operations
        Task<User?> GetUserAsync(string username);
        Task<User?> GetUserByIdAsync(int id);
        Task<int> SaveUserAsync(User user);
        Task<List<User>> GetAllUsersAsync();
        Task<int> DeleteUserAsync(User user);
        
        // Patient Operations
        Task<Patient?> GetPatientByUserIdAsync(int userId);
        Task<Patient?> GetPatientByIdAsync(int id);
        Task<int> SavePatientAsync(Patient patient);
        Task<List<Patient>> GetAllPatientsAsync();
        Task<List<Patient>> GetPatientsByDoctorIdAsync(int doctorId);
        
        // Doctor Operations
        Task<Doctor?> GetDoctorByUserIdAsync(int userId);
        Task<Doctor?> GetDoctorByIdAsync(int id);
        Task<int> SaveDoctorAsync(Doctor doctor);
        Task<List<Doctor>> GetAllDoctorsAsync();
        
        // HealthLog Operations
        Task<int> SaveHealthLogAsync(HealthLog log);
        Task<List<HealthLog>> GetHealthLogsByPatientIdAsync(int patientId);
        Task<List<HealthLog>> GetLatestHealthLogsAsync(int patientId, int count);
    }
}
