using MySql.Data.MySqlClient;

namespace MedicostReact.Server.Data
{
    public class DbConnectionFactory
    {
        private readonly IConfiguration _configuration;

        public DbConnectionFactory(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public MySqlConnection CreateConnection()
        {
            var builder = new MySqlConnectionStringBuilder(
                _configuration.GetConnectionString("DefaultConnection")!)
            {
                ConnectionTimeout = 30,
                DefaultCommandTimeout = 60,
                Keepalive = 30,
                ConnectionLifeTime = 300,
                Pooling = true,
                MinimumPoolSize = 1,
                MaximumPoolSize = 10,
            };

            return new MySqlConnection(builder.ToString());
        }
    }
}