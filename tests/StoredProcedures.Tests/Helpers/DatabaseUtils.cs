namespace SoftwareMadeSimple.StoredProcedures.Tests.Helpers;

public static class DatabaseUtils
{
    public static async Task<string> GetConnectionStringForTestDb() => await CreateDatabase.Execute(DatabaseFixture.ConnectionString, $"TestDb");
}
