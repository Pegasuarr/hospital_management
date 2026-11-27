using System;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Npgsql;

namespace HospitalManagementSystem.Data
{
    /// <summary>
    /// Dual-engine ADO.NET Database Helper for Doldam Hospital.
    /// Supports PostgreSQL (Docker & Production) via Npgsql and SQL Server via SqlClient.
    /// Defaults to PostgreSQL in Docker: doldam_hospital_db @ localhost:5432
    /// </summary>
    public static class DatabaseHelper
    {
        private static readonly string ConfigFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dbconfig.txt");

        // Default: PostgreSQL via Docker (Port 5433)
        public static string ConnectionString { get; set; } =
            @"Host=localhost;Port=5433;Database=doldam_hospital_db;Username=postgres;Password=doldam123;";

        /// <summary>
        /// True if current ConnectionString targets a PostgreSQL database.
        /// </summary>
        public static bool IsPostgreSql
        {
            get
            {
                if (string.IsNullOrWhiteSpace(ConnectionString)) return true;
                string s = ConnectionString.ToLowerInvariant();
                return s.Contains("host=") || s.Contains("port=") || s.Contains("username=") || s.Contains("postgres");
            }
        }

        static DatabaseHelper()
        {
            LoadSavedConnectionString();
        }

        public static void LoadSavedConnectionString()
        {
            try
            {
                if (File.Exists(ConfigFilePath))
                {
                    string saved = File.ReadAllText(ConfigFilePath).Trim();
                    if (!string.IsNullOrEmpty(saved))
                    {
                        ConnectionString = saved;
                    }
                }
            }
            catch
            {
                // Fall back to default
            }
        }

        public static void SaveConnectionString(string connStr)
        {
            try
            {
                ConnectionString = connStr;
                File.WriteAllText(ConfigFilePath, connStr);
            }
            catch
            {
                // Ignore file write issues
            }
        }

        /// <summary>
        /// Creates and returns a new DbConnection (NpgsqlConnection for PostgreSQL, SqlConnection for SQL Server).
        /// </summary>
        public static DbConnection GetConnection()
        {
            if (IsPostgreSql)
            {
                return new NpgsqlConnection(ConnectionString);
            }
            return new SqlConnection(ConnectionString);
        }

        /// <summary>
        /// Tests the database connection.
        /// Returns true if successful; provides detailed error message if failed.
        /// </summary>
        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Converts generic DbParameters or SqlParameters into provider-specific parameters (Npgsql vs SqlClient).
        /// </summary>
        private static DbParameter[]? PrepareParameters(DbParameter[]? parameters, bool isPostgres)
        {
            if (parameters == null || parameters.Length == 0) return null;

            var result = new DbParameter[parameters.Length];
            for (int i = 0; i < parameters.Length; i++)
            {
                var src = parameters[i];
                if (isPostgres)
                {
                    if (src is NpgsqlParameter np)
                    {
                        result[i] = (DbParameter)np.Clone();
                    }
                    else
                    {
                        var p = new NpgsqlParameter(src.ParameterName, src.Value ?? DBNull.Value)
                        {
                            Direction = src.Direction,
                            DbType = src.DbType
                        };
                        result[i] = p;
                    }
                }
                else
                {
                    if (src is SqlParameter sp)
                    {
                        result[i] = (DbParameter)((ICloneable)sp).Clone();
                    }
                    else
                    {
                        var p = new SqlParameter(src.ParameterName, src.Value ?? DBNull.Value)
                        {
                            Direction = src.Direction,
                            DbType = src.DbType
                        };
                        result[i] = p;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Translates common dialect differences (e.g. GETDATE() -> CURRENT_TIMESTAMP, boolean comparisons).
        /// </summary>
        public static string NormalizeQuery(string query, bool isPostgres)
        {
            if (string.IsNullOrWhiteSpace(query)) return query;

            if (isPostgres)
            {
                // Translate T-SQL date functions
                query = Regex.Replace(query, @"\bGETDATE\(\)", "CURRENT_TIMESTAMP", RegexOptions.IgnoreCase);
                query = Regex.Replace(query, @"CAST\(GETDATE\(\)\s+AS\s+DATE\)", "CURRENT_DATE", RegexOptions.IgnoreCase);

                // Translate boolean comparisons
                query = Regex.Replace(query, @"\bIsActive\s*=\s*1\b", "IsActive = TRUE", RegexOptions.IgnoreCase);
                query = Regex.Replace(query, @"\bIsActive\s*=\s*0\b", "IsActive = FALSE", RegexOptions.IgnoreCase);
                query = Regex.Replace(query, @"\bIsAvailable\s*=\s*1\b", "IsAvailable = TRUE", RegexOptions.IgnoreCase);
                query = Regex.Replace(query, @"\bIsAvailable\s*=\s*0\b", "IsAvailable = FALSE", RegexOptions.IgnoreCase);
                query = Regex.Replace(query, @"\bIsDischarged\s*=\s*1\b", "IsDischarged = TRUE", RegexOptions.IgnoreCase);
                query = Regex.Replace(query, @"\bIsDischarged\s*=\s*0\b", "IsDischarged = FALSE", RegexOptions.IgnoreCase);

                // Translate ISNULL() -> COALESCE()
                query = Regex.Replace(query, @"\bISNULL\(", "COALESCE(", RegexOptions.IgnoreCase);

                // Translate SELECT TOP 1 ... to ... LIMIT 1
                if (Regex.IsMatch(query, @"^\s*SELECT\s+TOP\s+1\s+", RegexOptions.IgnoreCase))
                {
                    query = Regex.Replace(query, @"^\s*SELECT\s+TOP\s+1\s+", "SELECT ", RegexOptions.IgnoreCase);
                    if (!Regex.IsMatch(query, @"\bLIMIT\s+\d+", RegexOptions.IgnoreCase))
                    {
                        query = query.TrimEnd(';', ' ') + " LIMIT 1";
                    }
                }
            }
            else
            {
                // SQL Server normalization if query has PostgreSQL expressions
                query = Regex.Replace(query, @"\bCURRENT_TIMESTAMP\b", "GETDATE()", RegexOptions.IgnoreCase);
                query = Regex.Replace(query, @"\bCURRENT_DATE\b", "CAST(GETDATE() AS DATE)", RegexOptions.IgnoreCase);
                query = Regex.Replace(query, @"\bIsActive\s*=\s*TRUE\b", "IsActive = 1", RegexOptions.IgnoreCase);
                query = Regex.Replace(query, @"\bIsActive\s*=\s*FALSE\b", "IsActive = 0", RegexOptions.IgnoreCase);
                query = Regex.Replace(query, @"\bIsAvailable\s*=\s*TRUE\b", "IsAvailable = 1", RegexOptions.IgnoreCase);
                query = Regex.Replace(query, @"\bIsAvailable\s*=\s*FALSE\b", "IsAvailable = 0", RegexOptions.IgnoreCase);
                query = Regex.Replace(query, @"\bIsDischarged\s*=\s*TRUE\b", "IsDischarged = 1", RegexOptions.IgnoreCase);
                query = Regex.Replace(query, @"\bIsDischarged\s*=\s*FALSE\b", "IsDischarged = 0", RegexOptions.IgnoreCase);
            }

            return query;
        }

        /// <summary>
        /// Executes an INSERT, UPDATE, or DELETE SQL statement with parameters.
        /// Returns the number of affected rows.
        /// </summary>
        public static int ExecuteNonQuery(string query, DbParameter[]? parameters = null)
        {
            bool isPg = IsPostgreSql;
            string finalQuery = NormalizeQuery(query, isPg);

            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = finalQuery;
                var prep = PrepareParameters(parameters, isPg);
                if (prep != null && prep.Length > 0)
                {
                    cmd.Parameters.AddRange(prep);
                }

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Executes a SELECT query that returns a single scalar value.
        /// </summary>
        public static object? ExecuteScalar(string query, DbParameter[]? parameters = null)
        {
            bool isPg = IsPostgreSql;
            string finalQuery = NormalizeQuery(query, isPg);

            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = finalQuery;
                var prep = PrepareParameters(parameters, isPg);
                if (prep != null && prep.Length > 0)
                {
                    cmd.Parameters.AddRange(prep);
                }

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>
        /// Executes a SELECT query and loads results into a DataTable for easy binding to DataGridView.
        /// </summary>
        public static DataTable ExecuteQuery(string query, DbParameter[]? parameters = null)
        {
            DataTable table = new DataTable();
            bool isPg = IsPostgreSql;
            string finalQuery = NormalizeQuery(query, isPg);

            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = finalQuery;
                var prep = PrepareParameters(parameters, isPg);
                if (prep != null && prep.Length > 0)
                {
                    cmd.Parameters.AddRange(prep);
                }

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    table.Load(reader);
                }
            }

            return table;
        }

        /// <summary>
        /// Executes a batch SQL script containing 'GO' delimiters for SQL Server,
        /// or executing full script directly for PostgreSQL.
        /// </summary>
        public static void ExecuteSqlScript(string fullScript, out int commandsExecuted, out string? error)
        {
            commandsExecuted = 0;
            error = null;

            if (IsPostgreSql)
            {
                try
                {
                    using (var conn = GetConnection())
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = fullScript;
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        commandsExecuted = 1;
                    }
                }
                catch (Exception ex)
                {
                    error = $"PostgreSQL script execution failed: {ex.Message}";
                }
                return;
            }

            // Split on 'GO' lines for SQL Server
            string[] commands = Regex.Split(fullScript, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

            using (var conn = GetConnection())
            {
                conn.Open();
                foreach (string cmdText in commands)
                {
                    string trimmed = cmdText.Trim();
                    if (!string.IsNullOrEmpty(trimmed))
                    {
                        try
                        {
                            using (var cmd = conn.CreateCommand())
                            {
                                cmd.CommandText = trimmed;
                                cmd.ExecuteNonQuery();
                                commandsExecuted++;
                            }
                        }
                        catch (Exception ex)
                        {
                            error = $"Error executing batch #{commandsExecuted + 1}: {ex.Message}";
                            return;
                        }
                    }
                }
            }
        }
    }
}
