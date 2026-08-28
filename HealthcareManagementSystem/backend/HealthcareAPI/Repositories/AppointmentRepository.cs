using HealthcareAPI.Data;
using HealthcareAPI.Models;
using MySql.Data.MySqlClient;

namespace HealthcareAPI.Repositories
{
    public class AppointmentRepository
    {
        private readonly DbConnectionFactory _factory;
        public AppointmentRepository(DbConnectionFactory factory) => _factory = factory;

        public int Create(int patientId, int doctorId, DateTime date, string? reason)
        {
            using var conn = _factory.CreateConnection();
            const string sql = @"
                INSERT INTO Appointments (PatientId, DoctorId, AppointmentDate, Reason, Status)
                VALUES (@PatientId, @DoctorId, @AppointmentDate, @Reason, 'Scheduled');
                SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PatientId", patientId);
            cmd.Parameters.AddWithValue("@DoctorId", doctorId);
            cmd.Parameters.AddWithValue("@AppointmentDate", date);
            cmd.Parameters.AddWithValue("@Reason", (object?)reason ?? DBNull.Value);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public List<Appointment> GetForPatient(int patientId) => Query("WHERE a.PatientId = @Id", patientId);
        public List<Appointment> GetForDoctor(int doctorId) => Query("WHERE a.DoctorId = @Id", doctorId);

        public bool UpdateStatus(int appointmentId, string status)
        {
            using var conn = _factory.CreateConnection();
            using var cmd = new MySqlCommand("UPDATE Appointments SET Status = @Status WHERE AppointmentId = @Id;", conn);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@Id", appointmentId);
            return cmd.ExecuteNonQuery() > 0;
        }

        private List<Appointment> Query(string whereClause, int id)
        {
            using var conn = _factory.CreateConnection();
            var sql = $@"
                SELECT a.AppointmentId, a.PatientId, a.DoctorId, a.AppointmentDate, a.Status, a.Reason,
                       pu.FullName AS PatientName, du.FullName AS DoctorName
                FROM Appointments a
                JOIN Patients p ON p.PatientId = a.PatientId
                JOIN Users pu ON pu.UserId = p.UserId
                JOIN Doctors d ON d.DoctorId = a.DoctorId
                JOIN Users du ON du.UserId = d.UserId
                {whereClause}
                ORDER BY a.AppointmentDate DESC;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = cmd.ExecuteReader();

            var list = new List<Appointment>();
            while (reader.Read())
            {
                list.Add(new Appointment
                {
                    AppointmentId = reader.GetInt32("AppointmentId"),
                    PatientId = reader.GetInt32("PatientId"),
                    DoctorId = reader.GetInt32("DoctorId"),
                    AppointmentDate = reader.GetDateTime("AppointmentDate"),
                    Status = reader.GetString("Status"),
                    Reason = reader.IsDBNull(reader.GetOrdinal("Reason")) ? null : reader.GetString("Reason"),
                    PatientName = reader.GetString("PatientName"),
                    DoctorName = reader.GetString("DoctorName")
                });
            }
            return list;
        }
    }
}
