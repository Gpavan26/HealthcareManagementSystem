using HealthcareAPI.Data;
using HealthcareAPI.Models;
using MySql.Data.MySqlClient;

namespace HealthcareAPI.Repositories
{
    public class InventoryRepository
    {
        private readonly DbConnectionFactory _factory;
        public InventoryRepository(DbConnectionFactory factory) => _factory = factory;

        public List<InventoryItem> GetForPharmacy(int pharmacyId)
        {
            using var conn = _factory.CreateConnection();
            using var cmd = new MySqlCommand(
                @"SELECT InventoryItemId, PharmacyId, MedicationName, QuantityOnHand, ReorderLevel, UpdatedAt
                  FROM InventoryItems WHERE PharmacyId = @Id ORDER BY MedicationName;", conn);
            cmd.Parameters.AddWithValue("@Id", pharmacyId);
            using var reader = cmd.ExecuteReader();

            var list = new List<InventoryItem>();
            while (reader.Read())
            {
                list.Add(new InventoryItem
                {
                    InventoryItemId = reader.GetInt32("InventoryItemId"),
                    PharmacyId = reader.GetInt32("PharmacyId"),
                    MedicationName = reader.GetString("MedicationName"),
                    QuantityOnHand = reader.GetInt32("QuantityOnHand"),
                    ReorderLevel = reader.GetInt32("ReorderLevel"),
                    UpdatedAt = reader.GetDateTime("UpdatedAt")
                });
            }
            return list;
        }

        public void Upsert(int pharmacyId, string medicationName, int quantity, int reorderLevel)
        {
            using var conn = _factory.CreateConnection();
            using var checkCmd = new MySqlCommand(
                "SELECT InventoryItemId FROM InventoryItems WHERE PharmacyId = @PharmacyId AND MedicationName = @MedicationName;", conn);
            checkCmd.Parameters.AddWithValue("@PharmacyId", pharmacyId);
            checkCmd.Parameters.AddWithValue("@MedicationName", medicationName);
            var existingId = checkCmd.ExecuteScalar();

            if (existingId != null)
            {
                using var updateCmd = new MySqlCommand(
                    @"UPDATE InventoryItems SET QuantityOnHand = @Qty, ReorderLevel = @Reorder, UpdatedAt = NOW()
                      WHERE InventoryItemId = @Id;", conn);
                updateCmd.Parameters.AddWithValue("@Qty", quantity);
                updateCmd.Parameters.AddWithValue("@Reorder", reorderLevel);
                updateCmd.Parameters.AddWithValue("@Id", existingId);
                updateCmd.ExecuteNonQuery();
            }
            else
            {
                using var insertCmd = new MySqlCommand(
                    @"INSERT INTO InventoryItems (PharmacyId, MedicationName, QuantityOnHand, ReorderLevel)
                      VALUES (@PharmacyId, @MedicationName, @Qty, @Reorder);", conn);
                insertCmd.Parameters.AddWithValue("@PharmacyId", pharmacyId);
                insertCmd.Parameters.AddWithValue("@MedicationName", medicationName);
                insertCmd.Parameters.AddWithValue("@Qty", quantity);
                insertCmd.Parameters.AddWithValue("@Reorder", reorderLevel);
                insertCmd.ExecuteNonQuery();
            }
        }
    }
}
