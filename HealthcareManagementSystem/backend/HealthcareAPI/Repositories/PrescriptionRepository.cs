using HealthcareAPI.Data;
using HealthcareAPI.Models;
using MySql.Data.MySqlClient;

namespace HealthcareAPI.Repositories
{
    public class PrescriptionRepository
    {
        private readonly DbConnectionFactory _factory;
        public PrescriptionRepository(DbConnectionFactory factory) => _factory = factory;

        public int Create(int patientId, int doctorId, string medication, string? dosage, string? instructions)
        {
            using var conn = _factory.CreateConnection();
            const string sql = @"
                INSERT INTO Prescriptions (PatientId, DoctorId, MedicationName, Dosage, Instructions, Status)
                VALUES (@PatientId, @DoctorId, @MedicationName, @Dosage, @Instructions, 'Pending');
                SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@PatientId", patientId);
            cmd.Parameters.AddWithValue("@DoctorId", doctorId);
            cmd.Parameters.AddWithValue("@MedicationName", medication);
            cmd.Parameters.AddWithValue("@Dosage", (object?)dosage ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Instructions", (object?)instructions ?? DBNull.Value);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public List<Prescription> GetForPatient(int patientId) => Query("WHERE pr.PatientId = @Id", patientId);
        public List<Prescription> GetForDoctor(int doctorId) => Query("WHERE pr.DoctorId = @Id", doctorId);
        public List<Prescription> GetPendingForPharmacy() => Query("WHERE pr.Status = 'Pending'", null);

        public bool Fulfill(int prescriptionId, int pharmacyId)
        {
            using var conn = _factory.CreateConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                using var getCmd = new MySqlCommand("SELECT MedicationName FROM Prescriptions WHERE PrescriptionId = @Id FOR UPDATE;", conn, tx);
                getCmd.Parameters.AddWithValue("@Id", prescriptionId);
                var medication = getCmd.ExecuteScalar() as string;
                if (medication == null)
                {
                    tx.Rollback();
                    return false;
                }

                using var updateCmd = new MySqlCommand(
                    @"UPDATE Prescriptions SET Status = 'Fulfilled', PharmacyId = @PharmacyId, FulfilledAt = NOW()
                      WHERE PrescriptionId = @Id;", conn, tx);
                updateCmd.Parameters.AddWithValue("@PharmacyId", pharmacyId);
                updateCmd.Parameters.AddWithValue("@Id", prescriptionId);
                updateCmd.ExecuteNonQuery();

                using var invCmd = new MySqlCommand(
                    @"UPDATE InventoryItems SET QuantityOnHand = GREATEST(QuantityOnHand - 1, 0), UpdatedAt = NOW()
                      WHERE PharmacyId = @PharmacyId AND MedicationName = @MedicationName;", conn, tx);
                invCmd.Parameters.AddWithValue("@PharmacyId", pharmacyId);
                invCmd.Parameters.AddWithValue("@MedicationName", medication);
                invCmd.ExecuteNonQuery();

                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        private List<Prescription> Query(string whereClause, int? id)
        {
            using var conn = _factory.CreateConnection();
            var sql = $@"
                SELECT pr.PrescriptionId, pr.PatientId, pr.DoctorId, pr.MedicationName, pr.Dosage,
                       pr.Instructions, pr.Status, pr.PharmacyId, pr.CreatedAt, pr.FulfilledAt,
                       pu.FullName AS PatientName, du.FullName AS DoctorName
                FROM Prescriptions pr
                JOIN Patients p ON p.PatientId = pr.PatientId
                JOIN Users pu ON pu.UserId = p.UserId
                JOIN Doctors d ON d.DoctorId = pr.DoctorId
                JOIN Users du ON du.UserId = d.UserId
                {whereClause}
                ORDER BY pr.CreatedAt DESC;";
            using var cmd = new MySqlCommand(sql, conn);
            if (id.HasValue) cmd.Parameters.AddWithValue("@Id", id.Value);
            using var reader = cmd.ExecuteReader();

            var list = new List<Prescription>();
            while (reader.Read())
            {
                list.Add(new Prescription
                {
                    PrescriptionId = reader.GetInt32("PrescriptionId"),
                    PatientId = reader.GetInt32("PatientId"),
                    DoctorId = reader.GetInt32("DoctorId"),
                    MedicationName = reader.GetString("MedicationName"),
                    Dosage = reader.IsDBNull(reader.GetOrdinal("Dosage")) ? null : reader.GetString("Dosage"),
                    Instructions = reader.IsDBNull(reader.GetOrdinal("Instructions")) ? null : reader.GetString("Instructions"),
                    Status = reader.GetString("Status"),
                    PharmacyId = reader.IsDBNull(reader.GetOrdinal("PharmacyId")) ? null : reader.GetInt32("PharmacyId"),
                    CreatedAt = reader.GetDateTime("CreatedAt"),
                    FulfilledAt = reader.IsDBNull(reader.GetOrdinal("FulfilledAt")) ? null : reader.GetDateTime("FulfilledAt"),
                    PatientName = reader.GetString("PatientName"),
                    DoctorName = reader.GetString("DoctorName")
                });
            }
            return list;
        }
    }
}
