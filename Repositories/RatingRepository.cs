using Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Repositories
{
    public class RatingRepository : IRatingRepository
    {
        private const string ConnectionStringName = "home";
        private const string InsertQuery =
            "INSERT INTO RATING (HOST, METHOD, PATH, REFERER, USER_AGENT, Record_Date) " +
            "VALUES (@Host, @Method, @Path, @Referer, @UserAgent, @RecordDate)";

        private readonly string _connectionString;

        public RatingRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString(ConnectionStringName)
                ?? throw new InvalidOperationException($"The connection string '{ConnectionStringName}' is missing.");
        }

        public async Task AddRating(Rating rating)
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(InsertQuery, connection);

            command.Parameters.AddWithValue("@Host", (object?)rating.Host ?? DBNull.Value);
            command.Parameters.AddWithValue("@Method", (object?)rating.Method ?? DBNull.Value);
            command.Parameters.AddWithValue("@Path", (object?)rating.Path ?? DBNull.Value);
            command.Parameters.AddWithValue("@Referer", (object?)rating.Referer ?? DBNull.Value);
            command.Parameters.AddWithValue("@UserAgent", (object?)rating.UserAgent ?? DBNull.Value);
            command.Parameters.AddWithValue("@RecordDate", (object?)rating.RecordDate ?? DBNull.Value);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }
    }
}
