using HealthcareAPI.Data;
using HealthcareAPI.Models;
using MySql.Data.MySqlClient;

namespace HealthcareAPI.Repositories
{
    public class LabOrderRepository
    {
        private readonly DbConnectionFactory _factory;
        public LabOrderRepository(DbConnectionFactory factory) => _factory = factory;

        public int Create(int patientId, int doctorId, string testName)
        {
            using var conn = _factory.CreateConnection();
            const string sql = @"
                INSERT INTO LabOrders (PatientId, DoctorId, TestName, Status)
                VALUES (@PatientId, @DoctorId, @TestName, 'Ordered');
                SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PatientId", patientId);
            cmd.Parameters.AddWithValue("@DoctorId", doctorId);
            cmd.Parameters.AddWithValue("@TestName", testName);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool SubmitResult(int labOrderId, string resultText)
        {
            using var conn = _factory.CreateConnection();
            using var cmd = new MySqlCommand(
                @"UPDATE LabOrders SET Status = 'Completed', ResultText = @ResultText, CompletedAt = NOW()
                  WHERE LabOrderId = @Id;", conn);
            cmd.Parameters.AddWithValue("@ResultText", resultText);
            cmd.Parameters.AddWithValue("@Id", labOrderId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<LabOrder> GetForPatient(int patientId) => Query("WHERE PatientId = @Id", patientId);
        public List<LabOrder> GetForDoctor(int doctorId) => Query("WHERE DoctorId = @Id", doctorId);

        private List<LabOrder> Query(string whereClause, int id)
        {
            using var conn = _factory.CreateConnection();
            var sql = $@"SELECT LabOrderId, PatientId, DoctorId, TestName, Status, ResultText, OrderedAt, CompletedAt
                         FROM LabOrders {whereClause} ORDER BY OrderedAt DESC;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = cmd.ExecuteReader();

            var list = new List<LabOrder>();
            while (reader.Read())
            {
                list.Add(new LabOrder
                {
                    LabOrderId = reader.GetInt32("LabOrderId"),
                    PatientId = reader.GetInt32("PatientId"),
                    DoctorId = reader.GetInt32("DoctorId"),
                    TestName = reader.GetString("TestName"),
                    Status = reader.GetString("Status"),
                    ResultText = reader.IsDBNull(reader.GetOrdinal("ResultText")) ? null : reader.GetString("ResultText"),
                    OrderedAt = reader.GetDateTime("OrderedAt"),
                    CompletedAt = reader.IsDBNull(reader.GetOrdinal("CompletedAt")) ? null : reader.GetDateTime("CompletedAt")
                });
            }
            return list;
        }
    }
}
