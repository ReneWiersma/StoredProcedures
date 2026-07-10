using System.Data;
using SoftwareMadeSimple.StoredProcedures.Tests.Helpers;

namespace SoftwareMadeSimple.StoredProcedures.Tests;

public sealed class ExecuteWithReturnValueAsyncTests
{
    [Test]
    public async Task NoParameters(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteWithReturnValueAsync_NoParameters";
        const int expected = 42;

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
        as
        begin
            return {{expected}}
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteWithReturnValueAsync(storedProcedureName, [], cancellationToken);

        // Assert
        await Assert.That(returnValue).IsEqualTo(expected);
    }

    [Test]
    public async Task OneParameter(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteWithReturnValueAsync_OneParameter";
        const string parameterName = "someParam1";
        const int expected = 42;

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName}} uniqueidentifier
        as
        begin
            return {{expected}}
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        var parameters = new List<StoredProcedureParameter>
        {
            new(parameterName, Guid.Parse("11111111-2222-3333-4444-555555555555"), DbType.Guid)
        };

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteWithReturnValueAsync(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue).IsEqualTo(expected);
    }

    [Test]
    public async Task TwoParameters(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteWithReturnValueAsync_TwoParameters";
        const string parameterName1 = "someParam1";
        const string parameterName2 = "someParam2";
        const int expected = 42;

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName1}} bit,
            @{{parameterName2}} datetime
        as
        begin
            return {{expected}}
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        var parameters = new List<StoredProcedureParameter>
        {
            new(parameterName1, false, DbType.Boolean),
            new(parameterName2, new DateTime(2026, 07, 10, 14, 30, 00), DbType.DateTime)
        };

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteWithReturnValueAsync(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue).IsEqualTo(expected);
    }

    [Test]
    public async Task ParameterNamedReturnValueShouldNotConflictWithStoredProcedureReturnValue(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteWithReturnValueAsync_ParameterNamedReturnValueShouldNotConflictWithStoredProcedureReturnValue";
        const string parameterName = "returnValue";
        const int expected = 42;

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName}} bit
        as
        begin
            return {{expected}}
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        var parameters = new List<StoredProcedureParameter>
        {
            new(parameterName, false, DbType.Boolean)
        };

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteWithReturnValueAsync(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue).IsEqualTo(expected);
    }
}