using Npgsql;

namespace Infrastructure.Data;

public static class Database
{
 private static readonly string ConnectionString =
        "Host=localhost;Port=5432;Database=bookautor;Username=postgres;Password=1234";

    public static NpgsqlConnection connection()
    {
        return new NpgsqlConnection(ConnectionString);
    }
}
