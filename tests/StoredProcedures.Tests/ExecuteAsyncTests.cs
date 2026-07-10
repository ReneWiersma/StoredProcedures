using System.Data;
using SoftwareMadeSimple.StoredProcedures.Tests.Helpers;

namespace SoftwareMadeSimple.StoredProcedures.Tests;

public sealed class ExecuteAsyncTests
{
    [Test]
    public async Task NoParameters(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteAsync_NoParameters";

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
        as
        begin
            PRINT 'Nothing'
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);
        
        // Act
        var executor = new Executor(connectionString);
        await executor.ExecuteAsync(storedProcedureName, [], cancellationToken);

        // Assert
        // If we get here without an exception, the test succeeded
    }

    [Test]
    public async Task OneParameter(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteAsync_OneParameter";
        const string parameterName1 = "someParam1";

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName1}} varchar(100)
        as
        begin
            print @{{parameterName1}}
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        var parameters = new List<StoredProcedureParameter>
        {
            new(parameterName1, "a message", DbType.AnsiString)
        };

        // Act
        var executor = new Executor(connectionString);
        await executor.ExecuteAsync(storedProcedureName, parameters, cancellationToken);

        // Assert
        // If we get here without an exception, the test succeeded
    }

    [Test]
    public async Task TwoParameters(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteAsync_TwoParameters";
        const string parameterName1 = "someParam1";
        const string parameterName2 = "someParam2";

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName1}} int,
            @{{parameterName2}} datetime
        as
        begin
            print @{{parameterName1}}
            print @{{parameterName2}}
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        var parameters = new List<StoredProcedureParameter>
        {
            new(parameterName1, 42, DbType.Int32),
            new(parameterName2, new DateTime(2026, 07, 10, 14, 30, 00), DbType.DateTime)
        };

        // Act
        var executor = new Executor(connectionString);
        await executor.ExecuteAsync(storedProcedureName, parameters, cancellationToken);

        // Assert
        // If we get here without an exception, the test succeeded
    }
}
