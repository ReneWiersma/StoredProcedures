using Microsoft.Data.SqlClient;

namespace SoftwareMadeSimple.StoredProcedures.Tests.Helpers;

public static class SqlCommand
{
    public static async Task Execute(string connectionString, string commandText)
    {
        using var connection = new SqlConnection(connectionString);

        var command = connection.CreateCommand();
        command.CommandText = commandText;

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }
}