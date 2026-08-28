using HealthcareAPI.Data;
using HealthcareAPI.Models;
using MySql.Data.MySqlClient;

namespace HealthcareAPI.Repositories
{
    public class VitalRepository
    {
        private readonly DbConnectionFactory _factory;
        public VitalRepository(DbConnectionFactory factory) => _factory = factory;

        public int Record(int patientId, int nurseId, int heartRate, string? bp, decimal temp, int spo2)
        {
            using var conn = _factory.CreateConnection();
            const string sql = @"
                INSERT INTO Vitals (PatientId, NurseId, HeartRate, BloodPressure, Temperature, OxygenSaturation)
                VALUES (@PatientId, @NurseId, @HeartRate, @BloodPressure, @Temperature, @OxygenSaturation);
                SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PatientId", patientId);
            cmd.Parameters.AddWithValue("@NurseId", nurseId);
            cmd.Parameters.AddWithValue("@HeartRate", heartRate);
            cmd.Parameters.AddWithValue("@BloodPressure", (object?)bp ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Temperature", temp);
            cmd.Parameters.AddWithValue("@OxygenSaturation", spo2);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public List<Vital> GetForPatient(int patientId)
        {
            using var conn = _factory.CreateConnection();
            using var cmd = new MySqlCommand(
                @"SELECT VitalId, PatientId, NurseId, HeartRate, BloodPressure, Temperature, OxygenSaturation, RecordedAt
                  FROM Vitals WHERE PatientId = @Id ORDER BY RecordedAt DESC;", conn);
            cmd.Parameters.AddWithValue("@Id", patientId);
            using var reader = cmd.ExecuteReader();

            var list = new List<Vital>();
            while (reader.Read())
            {
                list.Add(new Vital
                {
                    VitalId = reader.GetInt32("VitalId"),
                    PatientId = reader.GetInt32("PatientId"),
                    NurseId = reader.GetInt32("NurseId"),
                    HeartRate = reader.GetInt32("HeartRate"),
                    BloodPressure = reader.IsDBNull(reader.GetOrdinal("BloodPressure")) ? null : reader.GetString("BloodPressure"),
                    Temperature = reader.GetDecimal("Temperature"),
                    OxygenSaturation = reader.GetInt32("OxygenSaturation"),
                    RecordedAt = reader.GetDateTime("RecordedAt")
                });
            }
            return list;
        }
    }
}
