using Microsoft.Data.SqlClient;

namespace PriceComparisonAPI.Data;

public class Database
{
    private readonly IConfiguration _configuration;

    public Database(IConfiguration configuration)
    {
        _configuration = configuration;  
    }

    public SqlConnection GetConnection()
    {
        string connectionString =
            _configuration.GetConnectionString("DefaultConnection")!;

        SqlConnection connection = new SqlConnection(connectionString);

        connection.Open();

        return connection;
    }
}