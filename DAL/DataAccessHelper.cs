using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace QuảnLiGaraOTO.DAL
{
    public static class DataAccessHelper
    {
        // Safe lookup of connection string: try common names, return first valid
        public static string ConnectionString
        {
            get
            {
                string[] candidates = new[] { "GaraContext", "GaraOtoContext", "QLGARA", "DefaultConnection" };
                var cs = candidates
                    .Select(name => ConfigurationManager.ConnectionStrings[name])
                    .FirstOrDefault(cfg => cfg != null && !string.IsNullOrWhiteSpace(cfg.ConnectionString));
                if (cs != null)
                {
                    var value = cs.ConnectionString.Trim();
                    // detect common placeholder left in config
                    if (value.IndexOf("YOUR_SQL_SERVER_INSTANCE", StringComparison.OrdinalIgnoreCase) >= 0)
                        throw new InvalidOperationException("Connection string 'GaraContext' contains placeholder 'YOUR_SQL_SERVER_INSTANCE'. Replace it with your SQL Server instance (e.g. '.\\SQLEXPRESS' or '(localdb)\\MSSQLLocalDB').");
                    if (value.IndexOf("Data Source=", StringComparison.OrdinalIgnoreCase) < 0 || value.IndexOf("Initial Catalog=", StringComparison.OrdinalIgnoreCase) < 0)
                        throw new InvalidOperationException("Connection string 'GaraContext' appears invalid. Ensure it contains Data Source and Initial Catalog.");
                    return value;
                }
                // fallback: if there is at least one connection string defined, use the first
                if (ConfigurationManager.ConnectionStrings.Count > 0)
                {
                    var first = ConfigurationManager.ConnectionStrings[0];
                    if (first != null && !string.IsNullOrWhiteSpace(first.ConnectionString))
                        return first.ConnectionString.Trim();
                }
                throw new InvalidOperationException("No valid connection string found. Please add a connection string named 'GaraContext' to the application config.");
            }
        }

        public static DataTable ExecuteSelect(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql)) throw new ArgumentException("SQL must not be empty", nameof(sql));

            var dt = new DataTable();
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                try
                {
                    // open explicitly to surface connectivity errors here
                    conn.Open();
                    da.Fill(dt);
                }
                catch (SqlException ex)
                {
                    // wrap with helpful context but preserve original exception
                    throw new InvalidOperationException($"Failed to execute query. Verify database server availability and connection string. Query: {sql}", ex);
                }
            }
            return dt;
        }
    }
}