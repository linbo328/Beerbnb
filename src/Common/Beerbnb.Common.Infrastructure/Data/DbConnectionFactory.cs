using System.Data.Common;
using Beerbnb.Common.Application.Data;
using Microsoft.Data.SqlClient;

namespace Beerbnb.Common.Infrastructure.Data;

internal sealed class DbConnectionFactory(SqlConnectionFactory connectionFactory) : IDbConnectionFactory
{
    public async ValueTask<DbConnection> OpenConnectionAsync()
    {
        var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync();
        return connection;
    }
}

internal sealed class SqlConnectionFactory(string connectionString)
{
    public SqlConnection CreateConnection() => new(connectionString);
}
