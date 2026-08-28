using HealthcareAPI.Data;
using HealthcareAPI.Models;
using MySql.Data.MySqlClient;

namespace HealthcareAPI.Repositories
{
    public class UserRepository
    {
        private readonly DbConnectionFactory _factory;
        public UserRepository(DbConnectionFactory factory) => _factory = factory;

        public User? GetByEmail(string email)
        {
            using var conn = _factory.CreateConnection();
            const string sql = @"
                SELECT u.UserId, u.FullName, u.Email, u.PasswordHash, u.RoleId, r.RoleName, u.IsActive, u.CreatedAt
                FROM Users u JOIN Roles r ON r.RoleId = u.RoleId
                WHERE u.Email = @Email LIMIT 1;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Email", email);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Map(reader) : null;
        }

        public User? GetById(int userId)
        {
            using var conn = _factory.CreateConnection();
            const string sql = @"
                SELECT u.UserId, u.FullName, u.Email, u.PasswordHash, u.RoleId, r.RoleName, u.IsActive, u.CreatedAt
                FROM Users u JOIN Roles r ON r.RoleId = u.RoleId
                WHERE u.UserId = @UserId LIMIT 1;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Map(reader) : null;
        }

        public int CreateUserWithRoleProfile(string fullName, string email, string passwordHash, string roleName)
        {
            using var conn = _factory.CreateConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                int roleId;
                using (var roleCmd = new MySqlCommand("SELECT RoleId FROM Roles WHERE RoleName = @RoleName", conn, tx))
                {
                    roleCmd.Parameters.AddWithValue("@RoleName", roleName);
                    var result = roleCmd.ExecuteScalar() ?? throw new InvalidOperationException($"Unknown role '{roleName}'");
                    roleId = Convert.ToInt32(result);
                }

                int userId;
                using (var insertUserCmd = new MySqlCommand(
                    @"INSERT INTO Users (FullName, Email, PasswordHash, RoleId, IsActive)
                      VALUES (@FullName, @Email, @PasswordHash, @RoleId, 1);
                      SELECT LAST_INSERT_ID();", conn, tx))
                {
                    insertUserCmd.Parameters.AddWithValue("@FullName", fullName);
                    insertUserCmd.Parameters.AddWithValue("@Email", email);
                    insertUserCmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                    insertUserCmd.Parameters.AddWithValue("@RoleId", roleId);
                    userId = Convert.ToInt32(insertUserCmd.ExecuteScalar());
                }

                string profileTable = roleName switch
                {
                    "Doctor" => "Doctors",
                    "Patient" => "Patients",
                    "Nurse" => "Nurses",
                    "Pharmacy" => "Pharmacies",
                    _ => throw new InvalidOperationException("Role has no profile table")
                };

                using (var profileCmd = new MySqlCommand($"INSERT INTO {profileTable} (UserId) VALUES (@UserId);", conn, tx))
                {
                    profileCmd.Parameters.AddWithValue("@UserId", userId);
                    profileCmd.ExecuteNonQuery();
                }

                tx.Commit();
                return userId;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        private static User Map(MySqlDataReader reader) => new User
        {
            UserId = reader.GetInt32("UserId"),
            FullName = reader.GetString("FullName"),
            Email = reader.GetString("Email"),
            PasswordHash = reader.GetString("PasswordHash"),
            RoleId = reader.GetInt32("RoleId"),
            RoleName = reader.GetString("RoleName"),
            IsActive = reader.GetBoolean("IsActive"),
            CreatedAt = reader.GetDateTime("CreatedAt")
        };
    }
}
