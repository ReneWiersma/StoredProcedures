using Microsoft.Data.SqlClient;

namespace SoftwareMadeSimple.StoredProcedures.Tests.Helpers;

public static class CreateDatabase
{
    public static async Task<string> Execute(string masterConnectionString, string databaseName)
    {
        await SqlCommand.Execute(masterConnectionString, $"IF DB_ID(N'{databaseName}') IS NULL CREATE DATABASE [{databaseName}]");

        return new SqlConnectionStringBuilder(masterConnectionString) { InitialCatalog = databaseName }.ConnectionString;
    }
}
