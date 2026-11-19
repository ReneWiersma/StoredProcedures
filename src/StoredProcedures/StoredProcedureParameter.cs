using System.Data;

namespace SoftwareMadeSimple.StoredProcedures;

public sealed record StoredProcedureParameter(string Name, object? Value, DbType? DbType);
