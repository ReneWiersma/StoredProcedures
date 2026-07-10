using Testcontainers.MsSql;

namespace SoftwareMadeSimple.StoredProcedures.Tests.Helpers;

public static class DatabaseFixture
{
    private static readonly MsSqlContainer container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    [Before(TestSession)]
    public static async Task Start() => await container.StartAsync();

    [After(TestSession)]
    public static async Task Stop() => await container.DisposeAsync();

    public static string ConnectionString => container.GetConnectionString();
}