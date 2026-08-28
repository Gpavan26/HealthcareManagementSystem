using HealthcareAPI.Data;
using MySql.Data.MySqlClient;

namespace HealthcareAPI.Repositories
{
    public class ProfileRepository
    {
        private readonly DbConnectionFactory _factory;
        public ProfileRepository(DbConnectionFactory factory) => _factory = factory;

        public int? GetDoctorIdByUserId(int userId) => ScalarLookup("Doctors", "DoctorId", userId);
        public int? GetPatientIdByUserId(int userId) => ScalarLookup("Patients", "PatientId", userId);
        public int? GetNurseIdByUserId(int userId) => ScalarLookup("Nurses", "NurseId", userId);
        public int? GetPharmacyIdByUserId(int userId) => ScalarLookup("Pharmacies", "PharmacyId", userId);

        private int? ScalarLookup(string table, string idColumn, int userId)
        {
            using var conn = _factory.CreateConnection();
            using var cmd = new MySqlCommand($"SELECT {idColumn} FROM {table} WHERE UserId = @UserId LIMIT 1;", conn);
            cmd.Parameters.AddWithValue("@UserId", userId);
            var result = cmd.ExecuteScalar();
            return result == null ? null : Convert.ToInt32(result);
        }
    }
}
