using System.Data;
using SoftwareMadeSimple.StoredProcedures.Tests.Helpers;

namespace SoftwareMadeSimple.StoredProcedures.Tests;

public sealed class ExecuteScalarAsyncTests
{
    [Test]
    public async Task NoParametersReturnsNull(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteScalarAsync_NoParametersReturnsNull";

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
        as
        begin
            select cast(null as nvarchar(100))
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);
        
        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteScalarAsync<string>(storedProcedureName, [], cancellationToken);

        // Assert
        await Assert.That(returnValue).IsNull();
    }

    [Test]
    public async Task NoParametersReturnsValue(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteScalarAsync_NoParametersReturnsValue";
        const string message = "a message";

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
        as
        begin
            select '{{message}}'
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);
        
        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteScalarAsync<string>(storedProcedureName, [], cancellationToken);

        // Assert
        await Assert.That(returnValue).IsEqualTo(message);
    }

    [Test]
    public async Task OneParameterReturnsNull(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteScalarAsync_OneParameterReturnsNull";
        const string parameterName1 = "someParam1";

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName1}} uniqueidentifier
        as
        begin
            select cast(null as decimal(10, 2))
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        var parameters = new List<StoredProcedureParameter>
        {
            new(parameterName1, Guid.Parse("11111111-2222-3333-4444-555555555555"), DbType.Guid)
        };

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteScalarAsync<decimal?>(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue).IsNull();
    }

    [Test]
    public async Task OneParameterReturnsValue(CancellationToken cancellationToken)
    {
         // Arrange
        const string storedProcedureName = "dbo.ExecuteScalarAsync_OneParameterReturnsValue";
        const string parameterName1 = "someParam1";
        const decimal expected = 12.34m;

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName1}} uniqueidentifier
        as
        begin
            select {{expected}}
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        var parameters = new List<StoredProcedureParameter>
        {
            new(parameterName1, Guid.Parse("11111111-2222-3333-4444-555555555555"), DbType.Guid)
        };

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteScalarAsync<decimal?>(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue).IsEqualTo(expected);
    }

    [Test]
    public async Task TwoParametersReturnsNullValue(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteScalarAsync_TwoParametersReturnsNull";
        const string parameterName1 = "someParam1";
        const string parameterName2 = "someParam2";

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName1}} date,
            @{{parameterName2}} bit
        as
        begin
            select cast(null as int)
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        var parameters = new List<StoredProcedureParameter>
        {
            new(parameterName1, new DateTime(2026, 07, 10), DbType.Date),
            new(parameterName2, true, DbType.Boolean)
        };

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteScalarAsync<int?>(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue).IsNull();
    }

    [Test]
    public async Task TwoParametersReturnsValue(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteScalarAsync_TwoParametersReturnsValue";
        const string parameterName1 = "someParam1";
        const string parameterName2 = "someParam2";
        const int expected = 42;

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName1}} date,
            @{{parameterName2}} bit
        as
        begin
            select {{expected}}
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        var parameters = new List<StoredProcedureParameter>
        {
            new(parameterName1, new DateTime(2026, 07, 10), DbType.Date),
            new(parameterName2, true, DbType.Boolean)
        };

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteScalarAsync<int?>(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue).IsEqualTo(expected);
    }
}
