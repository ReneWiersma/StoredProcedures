using System.Data;
using Dapper;

namespace SoftwareMadeSimple.StoredProcedures;

public static class DynamicParametersUtils
{
    public static DynamicParameters ToDynamicParameters(this IReadOnlyList<StoredProcedureParameter> storedProcedureParameters)
    {
        var dynamicParameters = new DynamicParameters();

        foreach (var parameter in storedProcedureParameters)
            dynamicParameters.Add(parameter.Name, parameter.Value, parameter.DbType);

        return dynamicParameters;
    }

    public static DynamicParameters IncludeReturnValue(this DynamicParameters dynamicParameters, string returnValueName)
    {   
        dynamicParameters.Add(returnValueName, dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
        return dynamicParameters;
    }

    public static int GetReturnValue(this DynamicParameters dynamicParameters, string returnValueName) => 
        dynamicParameters.Get<int>(returnValueName);
}