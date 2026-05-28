using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;

namespace AdagpsWorkers
{
    public static class Function
    {
        private static void LogActions(string ProcName, DynamicParameters p, string _stringConnectConfig)
        {
            string beforeLogSQL = "";
            foreach (var item in p.ParameterNames)
            {
                if ((p as SqlMapper.IParameterLookup)?[item] is DataTable dataTable)
                {
                    beforeLogSQL += $" declare @{dataTable.GetTypeName()} as {dataTable.GetTypeName()} Insert into @{dataTable.GetTypeName()}";
                    foreach (DataRow row in dataTable.Rows)
                    {
                        beforeLogSQL += " Select ";
                        foreach (DataColumn column in dataTable.Columns)
                        {
                            string value = row[column] == System.DBNull.Value ? "''" : $"N'{row[column]}'";
                            beforeLogSQL += $"{value}, ";
                        }
                        beforeLogSQL = beforeLogSQL.Remove(beforeLogSQL.Length - 2);
                        if (row != dataTable.Rows[^1])
                        {
                            beforeLogSQL += " Union all";
                        }
                    }
                }
            }

            string logSQL = string.Join(", ", from pn in p.ParameterNames select string.Format("@{0}={1}", pn, (p as SqlMapper.IParameterLookup)?[pn] is DataTable table ? "@" + table.GetTypeName() : $"'{(p as SqlMapper.IParameterLookup)?[pn]}'"));
            DynamicParameters parameters = new();
            parameters.Add("@LogAction", ProcName);
            if (beforeLogSQL?.Length == 0)
            {
                parameters.Add("@LogSQL", $"EXEC {ProcName} {logSQL}");
            }
            else
            {
                parameters.Add("@LogSQL", $"{beforeLogSQL} EXEC {ProcName} {logSQL}");
            }
            parameters.Add("@UserID", 0);
            parameters.Add("@MAC", "localhost");
            parameters.Add("@LogDescription", ProcName);
            parameters.Add("@SearchID", ProcName);
            using IDbConnection conn = new SqlConnection(_stringConnectConfig);
            conn.Execute("InsLogAction",
                    param: parameters,
                    commandType: CommandType.StoredProcedure);
        }

        public static DataTable ToDataTable<T>(this List<T> items)
        {
            DataTable dataTable = new(typeof(T).Name);
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                var type = (prop.PropertyType.IsGenericType && prop.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>) ? Nullable.GetUnderlyingType(prop.PropertyType) : prop.PropertyType);
                dataTable.Columns.Add(prop.Name, type);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            return dataTable;
        }
    }
}