using System.Data;
using SoftwareMadeSimple.StoredProcedures.Tests.Helpers;

namespace SoftwareMadeSimple.StoredProcedures.Tests;

public sealed class ExecuteListAsyncTests
{
    private sealed record ListResult(int Id, string Message);

    [Test]
    public async Task NoParametersReturnsEmptyList(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteListAsync_NoParametersReturnsEmptyList";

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
        var returnValue = await executor.ExecuteListAsync<ListResult>(storedProcedureName, [], cancellationToken);

        // Assert
        await Assert.That(returnValue.Count).IsEqualTo(0);
    }

    [Test]
    public async Task NoParametersReturnsOneRow(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteListAsync_NoParametersReturnsOneRow";
        var expected = new ListResult(Id: 42, Message: "a message");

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
        var returnValue = await executor.ExecuteListAsync<ListResult>(storedProcedureName, [], cancellationToken);

        // Assert
        await Assert.That(returnValue.Count).IsEqualTo(1);
        await Assert.That(returnValue[0]).IsEqualTo(expected);
    }

    [Test]
    public async Task NoParametersReturnsTwoRows(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteListAsync_NoParametersReturnsTwoRows";
        var expected1 = new ListResult(Id: 42, Message: "first message");
        var expected2 = new ListResult(Id: 84, Message: "second message");

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
        as
        begin
            select {{expected1.Id}} as Id, '{{expected1.Message}}' as Message
            union all
            select {{expected2.Id}} as Id, '{{expected2.Message}}' as Message
        end
        """;

        var connectionString = await DatabaseUtils.GetConnectionStringForTestDb();
        await SqlCommand.Execute(connectionString, createSpCommand);

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteListAsync<ListResult>(storedProcedureName, [], cancellationToken);

        // Assert
        await Assert.That(returnValue.Count).IsEqualTo(2);
        await Assert.That(returnValue[0]).IsEqualTo(expected1);
        await Assert.That(returnValue[1]).IsEqualTo(expected2);
    }

    [Test]
    public async Task OneParameterReturnsEmptyList(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteListAsync_OneParameterReturnsEmptyList";
        const string parameterName = "someParam1";

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName}} bit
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
            new(parameterName, true, DbType.Boolean)
        };

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteListAsync<ListResult>(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue.Count).IsEqualTo(0);
    }

    [Test]
    public async Task OneParameterReturnsOneRow(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteListAsync_OneParameterReturnsOneRow";
        const string parameterName = "someParam1";
        var expected = new ListResult(Id: 42, Message: "a message");

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName}} uniqueidentifier
        as
        begin
            select {{expected.Id}} as Id, '{{expected.Message}}' as Message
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
        var returnValue = await executor.ExecuteListAsync<ListResult>(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue.Count).IsEqualTo(1);
        await Assert.That(returnValue[0]).IsEqualTo(expected);
    }

    [Test]
    public async Task OneParameterReturnsTwoRows(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteListAsync_OneParameterReturnsTwoRows";
        const string parameterName = "someParam1";
        var expected1 = new ListResult(Id: 42, Message: "first message");
        var expected2 = new ListResult(Id: 84, Message: "second message");

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName}} uniqueidentifier
        as
        begin
            select {{expected1.Id}} as Id, '{{expected1.Message}}' as Message
            union all
            select {{expected2.Id}} as Id, '{{expected2.Message}}' as Message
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
        var returnValue = await executor.ExecuteListAsync<ListResult>(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue.Count).IsEqualTo(2);
        await Assert.That(returnValue[0]).IsEqualTo(expected1);
        await Assert.That(returnValue[1]).IsEqualTo(expected2);
    }

    [Test]
    public async Task TwoParametersReturnsEmptyList(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteListAsync_TwoParametersReturnsEmptyList";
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
            new(parameterName2, new DateTime(2026, 07, 10, 14, 30, 00), DbType.DateTime)
        };

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteListAsync<ListResult>(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue.Count).IsEqualTo(0);
    }

    [Test]
    public async Task TwoParametersReturnsOneRow(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteListAsync_TwoParametersReturnsOneRow";
        const string parameterName1 = "someParam1";
        const string parameterName2 = "someParam2";
        var expected = new ListResult(Id: 42, Message: "a message");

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
            new(parameterName2, new DateTime(2026, 07, 10, 14, 30, 00), DbType.DateTime)
        };

        // Act
        var executor = new Executor(connectionString);
        var returnValue = await executor.ExecuteListAsync<ListResult>(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue.Count).IsEqualTo(1);
        await Assert.That(returnValue[0]).IsEqualTo(expected);
    }

    [Test]
    public async Task TwoParametersReturnsTwoRows(CancellationToken cancellationToken)
    {
        // Arrange
        const string storedProcedureName = "dbo.ExecuteListAsync_TwoParametersReturnsTwoRows";
        const string parameterName1 = "someParam1";
        const string parameterName2 = "someParam2";
        var expected1 = new ListResult(Id: 42, Message: "first message");
        var expected2 = new ListResult(Id: 84, Message: "second message");

        var createSpCommand = $$"""
        create procedure {{storedProcedureName}}
            @{{parameterName1}} bit,
            @{{parameterName2}} datetime
        as
        begin
            select {{expected1.Id}} as Id, '{{expected1.Message}}' as Message
            union all
            select {{expected2.Id}} as Id, '{{expected2.Message}}' as Message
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
        var returnValue = await executor.ExecuteListAsync<ListResult>(storedProcedureName, parameters, cancellationToken);

        // Assert
        await Assert.That(returnValue.Count).IsEqualTo(2);
        await Assert.That(returnValue[0]).IsEqualTo(expected1);
        await Assert.That(returnValue[1]).IsEqualTo(expected2);
    }
}