using Alprogcitra1.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Alprogcitra1.Services
{
    public class DatabaseService : IDatabaseService
    {
        private SQLiteAsyncConnection? _database;
        private readonly string _dbPath;
        private readonly System.Threading.SemaphoreSlim _initSemaphore = new System.Threading.SemaphoreSlim(1, 1);
        private bool _isInitialized = false;

        public DatabaseService()
        {
            _dbPath = Path.Combine(FileSystem.AppDataDirectory, "oxigate.db3");
        }
        public async Task InitializeAsync()
        {
            await _initSemaphore.WaitAsync();
            try
            {
                if (_isInitialized)
                    return;

                _database = new SQLiteAsyncConnection(_dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

                // Create tables
                await _database.CreateTableAsync<User>();
                await _database.CreateTableAsync<Patient>();
                await _database.CreateTableAsync<Doctor>();
                await _database.CreateTableAsync<HealthLog>();

                // Seed Admin if not exists
                var adminUser = await _database.Table<User>().FirstOrDefaultAsync(u => u.Username.ToLower() == "admin");
                if (adminUser == null)
                {
                    var newAdmin = new User
                    {
                        Username = "admin",
                        PasswordHash = "admin123", // Simple hash placeholder or plaintext for prototype
                        Role = "Admin",
                        FaceEmbeddingJson = string.Empty
                    };
                    await _database.InsertAsync(newAdmin);
                }

                _isInitialized = true;
            }
            finally
            {
                _initSemaphore.Release();
            }
        }

        private async Task EnsureInitializedAsync()
        {
            if (!_isInitialized)
            {
                await InitializeAsync();
            }
        }

        // ==========================================
        // User CRUD
        // ==========================================
        
        public async Task<User?> GetUserAsync(string username)
        {
            await EnsureInitializedAsync();
            try
            {
                return await _database!.Table<User>().FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());
            }
            catch
            {
                return null;
            }
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            await EnsureInitializedAsync();
            try
            {
                return await _database!.Table<User>().FirstOrDefaultAsync(u => u.Id == id);
            }
            catch
            {
                return null;
            }
        }

        public async Task<int> SaveUserAsync(User user)
        {
            await EnsureInitializedAsync();
            if (user.Id != 0)
            {
                return await _database!.UpdateAsync(user);
            }
            else
            {
                return await _database!.InsertAsync(user);
            }
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            await EnsureInitializedAsync();
            return await _database!.Table<User>().ToListAsync();
        }

        public async Task<int> DeleteUserAsync(User user)
        {
            await EnsureInitializedAsync();
            return await _database!.DeleteAsync(user);
        }

        // ==========================================
        // Patient CRUD
        // ==========================================

        public async Task<Patient?> GetPatientByUserIdAsync(int userId)
        {
            await EnsureInitializedAsync();
            try
            {
                return await _database!.Table<Patient>().FirstOrDefaultAsync(p => p.UserId == userId);
            }
            catch
            {
                return null;
            }
        }

        public async Task<Patient?> GetPatientByIdAsync(int id)
        {
            await EnsureInitializedAsync();
            try
            {
                return await _database!.Table<Patient>().FirstOrDefaultAsync(p => p.Id == id);
            }
            catch
            {
                return null;
            }
        }

        public async Task<int> SavePatientAsync(Patient patient)
        {
            await EnsureInitializedAsync();
            if (patient.Id != 0)
            {
                return await _database!.UpdateAsync(patient);
            }
            else
            {
                return await _database!.InsertAsync(patient);
            }
        }

        public async Task<List<Patient>> GetAllPatientsAsync()
        {
            await EnsureInitializedAsync();
            return await _database!.Table<Patient>().ToListAsync();
        }

        public async Task<List<Patient>> GetPatientsByDoctorIdAsync(int doctorId)
        {
            await EnsureInitializedAsync();
            return await _database!.Table<Patient>().Where(p => p.DoctorId == doctorId).ToListAsync();
        }

        // ==========================================
        // Doctor CRUD
        // ==========================================

        public async Task<Doctor?> GetDoctorByUserIdAsync(int userId)
        {
            await EnsureInitializedAsync();
            try
            {
                return await _database!.Table<Doctor>().FirstOrDefaultAsync(d => d.UserId == userId);
            }
            catch
            {
                return null;
            }
        }

        public async Task<Doctor?> GetDoctorByIdAsync(int id)
        {
            await EnsureInitializedAsync();
            try
            {
                return await _database!.Table<Doctor>().FirstOrDefaultAsync(d => d.Id == id);
            }
            catch
            {
                return null;
            }
        }

        public async Task<int> SaveDoctorAsync(Doctor doctor)
        {
            await EnsureInitializedAsync();
            if (doctor.Id != 0)
            {
                return await _database!.UpdateAsync(doctor);
            }
            else
            {
                return await _database!.InsertAsync(doctor);
            }
        }

        public async Task<List<Doctor>> GetAllDoctorsAsync()
        {
            await EnsureInitializedAsync();
            return await _database!.Table<Doctor>().ToListAsync();
        }

        // ==========================================
        // HealthLog CRUD
        // ==========================================

        public async Task<int> SaveHealthLogAsync(HealthLog log)
        {
            await EnsureInitializedAsync();
            if (log.Id != 0)
            {
                return await _database!.UpdateAsync(log);
            }
            else
            {
                return await _database!.InsertAsync(log);
            }
        }

        public async Task<List<HealthLog>> GetHealthLogsByPatientIdAsync(int patientId)
        {
            await EnsureInitializedAsync();
            return await _database!.Table<HealthLog>()
                                   .Where(h => h.PatientId == patientId)
                                   .OrderByDescending(h => h.Timestamp)
                                   .ToListAsync();
        }

        public async Task<List<HealthLog>> GetLatestHealthLogsAsync(int patientId, int count)
        {
            await EnsureInitializedAsync();
            return await _database!.Table<HealthLog>()
                                   .Where(h => h.PatientId == patientId)
                                   .OrderByDescending(h => h.Timestamp)
                                   .Take(count)
                                   .ToListAsync();
        }
    }
}
