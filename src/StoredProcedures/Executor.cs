using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace SoftwareMadeSimple.StoredProcedures;

public sealed class Executor(string connectionString) : IExecutor
{
    public async Task ExecuteAsync(string procedureName, IReadOnlyList<StoredProcedureParameter> storedProcedureParameters, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenSqlConnection(cancellationToken);
        await connection.ExecuteAsync(CreateStoredProcedureCommand(procedureName, storedProcedureParameters, cancellationToken));
    }

    public async Task<T?> ExecuteScalarAsync<T>(string procedureName, IReadOnlyList<StoredProcedureParameter> storedProcedureParameters, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenSqlConnection(cancellationToken);
        return await connection.ExecuteScalarAsync<T>(CreateStoredProcedureCommand(procedureName, storedProcedureParameters, cancellationToken));
    }

    public async Task<T?> ExecuteSingleAsync<T>(string procedureName, IReadOnlyList<StoredProcedureParameter> storedProcedureParameters, CancellationToken cancellationToken = default) where T : class
    {
        await using var connection = await OpenSqlConnection(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<T>(CreateStoredProcedureCommand(procedureName, storedProcedureParameters, cancellationToken));
    }

    public async Task<IReadOnlyList<T>> ExecuteListAsync<T>(string procedureName, IReadOnlyList<StoredProcedureParameter> storedProcedureParameters, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenSqlConnection(cancellationToken);
        var result = await connection.QueryAsync<T>(CreateStoredProcedureCommand(procedureName, storedProcedureParameters, cancellationToken));
        return [.. result];
    }

    public async Task<int> ExecuteWithReturnValueAsync(string procedureName, IReadOnlyList<StoredProcedureParameter> storedProcedureParameters, CancellationToken cancellationToken = default)
    {
        var returnValueName = $"sp_return_value_{Guid.NewGuid():N}";
        var dynamicParameters = storedProcedureParameters.ToDynamicParameters().IncludeReturnValue(returnValueName);

        await using var connection = await OpenSqlConnection(cancellationToken);
        await connection.ExecuteAsync(CreateStoredProcedureCommand(procedureName, dynamicParameters, cancellationToken));

        return dynamicParameters.GetReturnValue(returnValueName);
    }

    private async Task<SqlConnection> OpenSqlConnection(CancellationToken cancellationToken)
    {
        var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    private static CommandDefinition CreateStoredProcedureCommand(string procedureName, DynamicParameters dynamicParameters, CancellationToken cancellationToken) => 
        new(procedureName, dynamicParameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

    private static CommandDefinition CreateStoredProcedureCommand(string procedureName, IReadOnlyList<StoredProcedureParameter> parameters, CancellationToken cancellationToken) => 
        new(procedureName, parameters.ToDynamicParameters(), commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
}