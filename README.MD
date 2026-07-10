# StoredProcedures

A small .NET library for executing SQL Server stored procedures using Dapper under the hood.

It provides a focused API for common stored procedure scenarios:

- Execute a procedure with no result set.
- Read a single scalar value.
- Read a single mapped row.
- Read a mapped list.
- Read the stored procedure return value.

## Target Framework

- .NET 10 (`net10.0`)

## Dependencies

Library dependencies:

- `Dapper`
- `Microsoft.Data.SqlClient`

Test dependencies:

- `TUnit`
- `Testcontainers.MsSql`

## Installation

If this project is not yet published as a NuGet package, reference it directly from another solution/project:

```xml
<ItemGroup>
  <ProjectReference Include="..\path\to\StoredProcedures\src\StoredProcedures\StoredProcedures.csproj" />
</ItemGroup>
```

## Quick Start

```csharp
using System.Data;
using SoftwareMadeSimple.StoredProcedures;

var connectionString = "Server=localhost;Database=MyDb;User Id=sa;Password=Your_password123;TrustServerCertificate=true;";
var executor = new Executor(connectionString);

var parameters = new List<StoredProcedureParameter>
{
    new("userId", 42, DbType.Int32)
};

// Execute (no result)
await executor.ExecuteAsync("dbo.DoWork", parameters);

// Scalar result
var count = await executor.ExecuteScalarAsync<int?>("dbo.GetCount", parameters);

// Single row result
var user = await executor.ExecuteSingleAsync<UserDto>("dbo.GetUser", parameters);

// List result
var users = await executor.ExecuteListAsync<UserDto>("dbo.GetUsers", parameters);

// Stored procedure return value
var returnValue = await executor.ExecuteWithReturnValueAsync("dbo.DoWorkWithReturnCode", parameters);

public sealed record UserDto(int Id, string Name);
```

## Public API

`StoredProcedureParameter`

- `Name`: parameter name (without `@` in typical usage).
- `Value`: parameter value.
- `DbType`: optional `DbType` for explicit SQL type control.

`IExecutor`

- `ExecuteAsync(...)`
- `ExecuteScalarAsync<T>(...)`
- `ExecuteSingleAsync<T>(...)`
- `ExecuteListAsync<T>(...)`
- `ExecuteWithReturnValueAsync(...)`

## Behavior Notes

- All calls are asynchronous and support `CancellationToken`.
- Commands run as `CommandType.StoredProcedure`.
- `ExecuteSingleAsync<T>` uses Dapper single-row semantics:
  - Returns `null` when no rows are returned.
  - Throws when more than one row is returned.
- `ExecuteWithReturnValueAsync` captures the SQL Server stored procedure `RETURN` code.
  - Internally, a unique return-value parameter name is used to avoid collisions with user-provided parameters.

## Running Tests

From the repository root:

```bash
dotnet test
```

Tests use:

- SQL Server in a container (`mcr.microsoft.com/mssql/server:2022-latest`)
- Automatic database setup per test flow

Prerequisites for integration tests:

- Docker, or a Docker-compatible API endpoint, must be installed and running.

## Repository Layout

```text
src/StoredProcedures/        Library source
tests/StoredProcedures.Tests/ Integration tests
```

## License

See [LICENSE](LICENSE).
