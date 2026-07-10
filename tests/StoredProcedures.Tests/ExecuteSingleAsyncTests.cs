using System.Data;
using SoftwareMadeSimple.StoredProcedures.Tests.Helpers;

namespace SoftwareMadeSimple.StoredProcedures.Tests;

public sealed class ExecuteSingleAsyncTests
{
    private sealed record SingleResult(int Id, string Message);

    [Test]
    public async Task NoParametersReturnsNull(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteSingleAsync_NoParametersReturnsNull";

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
        as
        begin
            select cast(null as int) as Id, cast(null as nvarchar(100)) as Message
            where 1 = 0
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteSingleAsync<SingleResult>(storedProcedureName, [], cancellationToken);

        // Assert
        await Assert.That(returnValue).IsNull();
    }

    [Test]
    public async Task NoParametersReturnsValue(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteSingleAsync_NoParametersReturnsValue";
        var expected = new SingleResult(Id: 42, Message: "a message");

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
        as
        begin
            select {{expected.Id}} as Id, '{{expected.Message}}' as Message
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteSingleAsync<SingleResult>(storedProcedureName, [], cancellationToken);

        // Assert
        await Assert.That(returnValue).IsEqualTo(expected);
    }

    [Test]
    public async Task OneParameterReturnsNull(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteSingleAsync_OneParameterReturnsNull";
        const string parameterName = "someParam1";

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName}} int
        as
        begin
            select cast(null as int) as Id, cast(null as nvarchar(100)) as Message
            where 1 = 0
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        var parameters = new List<StoredProcedureParameter>
        {
            new(parameterName, 123, DbType.Int32)
        };

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteSingleAsync<SingleResult>(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue).IsNull();
    }

    [Test]
    public async Task OneParameterReturnsValue(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteSingleAsync_OneParameterReturnsValue";
        const string parameterName = "someParam1";
        var expected = new SingleResult(Id: 42, Message: "a message");

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName}} bit
        as
        begin
            select {{expected.Id}} as Id, '{{expected.Message}}' as Message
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
        var returnValue = await executor.ExecuteSingleAsync<SingleResult>(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue).IsEqualTo(expected);
    }

    [Test]
    public async Task TwoParametersReturnsNull(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteSingleAsync_TwoParametersReturnsNull";
        const string parameterName1 = "someParam1";
        const string parameterName2 = "someParam2";

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName1}} bit,
            @{{parameterName2}} datetime
        as
        begin
            select cast(null as int) as Id, cast(null as nvarchar(100)) as Message
            where 1 = 0
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        var parameters = new List<StoredProcedureParameter>
        {
            new(parameterName1, false, DbType.Boolean),
            new(parameterName2, new DateTime(2026, 10, 07, 14, 30, 00), DbType.DateTime)
        };

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteSingleAsync<SingleResult>(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue).IsNull();
    }

    [Test]
    public async Task TwoParametersReturnsValue(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteSingleAsync_TwoParametersReturnsValue";
        const string parameterName1 = "someParam1";
        const string parameterName2 = "someParam2";
        var expected = new SingleResult(Id: 42, Message: "a message");

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName1}} bit,
            @{{parameterName2}} datetime
        as
        begin
            select {{expected.Id}} as Id, '{{expected.Message}}' as Message
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        var parameters = new List<StoredProcedureParameter>
        {
            new(parameterName1, false, DbType.Boolean),
            new(parameterName2, new DateTime(2026, 10, 07, 14, 30, 00), DbType.DateTime)
        };

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteSingleAsync<SingleResult>(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue).IsEqualTo(expected);
    }

    [Test]
    public async Task NoParametersReturnsTwoRows(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteSingleAsync_NoParametersReturnsTwoRows";

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
        as
        begin
            select 42 as Id, 'first message' as Message
            union all
            select 84 as Id, 'second message' as Message
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        var executor = new Executor(connectionString);

        // Act
        await Assert.That(async () => await executor.ExecuteSingleAsync<SingleResult>(storedProcedureName, [], cancellationToken)).Throws<InvalidOperationException>();
    }
}