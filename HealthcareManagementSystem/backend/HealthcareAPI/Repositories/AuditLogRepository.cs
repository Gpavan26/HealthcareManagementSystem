using HealthcareAPI.Data;
using MySql.Data.MySqlClient;

namespace HealthcareAPI.Repositories
{
    public class AuditLogRepository
    {
        private readonly DbConnectionFactory _factory;
        public AuditLogRepository(DbConnectionFactory factory) => _factory = factory;

        public void Log(int? userId, string action, string entityName, string entityId, string? details, string? ipAddress)
        {
            using var conn = _factory.CreateConnection();
            const string sql = @"
                INSERT INTO AuditLogs (UserId, Action, EntityName, EntityId, Details, IpAddress)
                VALUES (@UserId, @Action, @EntityName, @EntityId, @Details, @IpAddress);";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", (object?)userId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Action", action);
            cmd.Parameters.AddWithValue("@EntityName", entityName);
            cmd.Parameters.AddWithValue("@EntityId", entityId);
            cmd.Parameters.AddWithValue("@Details", (object?)details ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IpAddress", (object?)ipAddress ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }
    }
}
