using MySql.Data.MySqlClient;

namespace HealthcareAPI.Data
{
    // Central place that hands out ADO.NET connections. No EF Core / DbContext anywhere.
    public class DbConnectionFactory
    {
        private readonly string _connectionString;

        public DbConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection")
                ?? throw new InvalidOperationException("MySqlConnection string is missing in appsettings.json");
        }

        public MySqlConnection CreateConnection()
        {
            var connection = new MySqlConnection(_connectionString);
            connection.Open();
            return connection;
        }
    }
}
