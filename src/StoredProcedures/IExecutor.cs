using System.Data;

namespace SoftwareMadeSimple.StoredProcedures;

public sealed record StoredProcedureParameter(string Name, object? Value, DbType? DbType);

public interface IExecutor
{
    Task ExecuteAsync(string procedureName, IReadOnlyList<StoredProcedureParameter> parameters, CancellationToken cancellationToken = default);

    Task<T?> ExecuteScalarAsync<T>(string procedureName, IReadOnlyList<StoredProcedureParameter> parameters, CancellationToken cancellationToken = default);

    Task<T?> ExecuteSingleAsync<T>(string procedureName, IReadOnlyList<StoredProcedureParameter> parameters, CancellationToken cancellationToken = default) where T : class;

    Task<IReadOnlyList<T>> ExecuteListAsync<T>(string procedureName, IReadOnlyList<StoredProcedureParameter> parameters, CancellationToken cancellationToken = default);

    Task<int> ExecuteWithReturnValueAsync(string procedureName, IReadOnlyList<StoredProcedureParameter> parameters, CancellationToken cancellationToken = default);
}