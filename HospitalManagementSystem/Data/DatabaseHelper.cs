using System;
using System.Data;
using System.IO;
using Npgsql;

namespace HospitalManagementSystem.Data
{
    public static class DatabaseHelper
    {
        private static string _connectionString =
            "Host=localhost;Port=5433;Database=doldam_hospital_db;Username=postgres;Password=doldam123;";

        static DatabaseHelper()
        {
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dbconfig.txt");
            if (File.Exists(configPath))
            {
                string saved = File.ReadAllText(configPath).Trim();
                if (!string.IsNullOrWhiteSpace(saved))
                    _connectionString = saved;
            }
        }

        public static string ConnectionString
        {
            get => _connectionString;
            set
            {
                _connectionString = value;
                string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dbconfig.txt");
                File.WriteAllText(configPath, value);
            }
        }

        public static bool TestConnection(out string error)
        {
            try
            {
                using var conn = new NpgsqlConnection(_connectionString);
                conn.Open();
                error = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public static DataTable Query(string sql, params NpgsqlParameter[] parameters)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            using var cmd = new NpgsqlCommand(sql, conn);
            if (parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            using var adapter = new NpgsqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public static int Execute(string sql, params NpgsqlParameter[] parameters)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            if (parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteNonQuery();
        }

        public static object? Scalar(string sql, params NpgsqlParameter[] parameters)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            if (parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteScalar();
        }
    }
}
