using System.Data;
using Npgsql;

namespace DoldamHospital;

public static class Db
{
    private const string DefaultConnectionString =
        "Host=localhost;Port=5434;Database=admin;Username=doldam;Password=admin";

    public static string ConnectionString =>
        Environment.GetEnvironmentVariable("DOLDAM_DB") is { Length: > 0 } env
            ? env
            : DefaultConnectionString;

    public static NpgsqlConnection OpenConnection()
    {
        var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    public static DataTable Query(string sql, params (string name, object? value)[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = CreateCommand(conn, null, sql, parameters);
        using var reader = cmd.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    public static int Exec(string sql, params (string name, object? value)[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = CreateCommand(conn, null, sql, parameters);
        return cmd.ExecuteNonQuery();
    }

    public static object? Scalar(string sql, params (string name, object? value)[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = CreateCommand(conn, null, sql, parameters);
        var result = cmd.ExecuteScalar();
        return result is DBNull ? null : result;
    }

    public static void ExecTransaction(Action<NpgsqlConnection, NpgsqlTransaction> work)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();
        try
        {
            work(conn, tx);
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static int Exec(
        NpgsqlConnection conn,
        NpgsqlTransaction tx,
        string sql,
        params (string name, object? value)[] parameters)
    {
        using var cmd = CreateCommand(conn, tx, sql, parameters);
        return cmd.ExecuteNonQuery();
    }

    public static void ResetIdSequence(NpgsqlConnection conn, NpgsqlTransaction tx, string tableName)
    {
        var safeTable = tableName switch
        {
            "patients" or "bills" or "payments" or "doctors" or "rooms" => tableName,
            _ => throw new ArgumentException($"Unsupported table name: {tableName}", nameof(tableName))
        };

        var sql = $"SELECT setval(pg_get_serial_sequence('{safeTable}', 'id'), COALESCE((SELECT MAX(id) FROM {safeTable}), 0) + 1, false)";
        using var cmd = new NpgsqlCommand(sql, conn, tx);
        cmd.ExecuteScalar();
    }

    public static void CompactPatientIds(NpgsqlConnection conn, NpgsqlTransaction tx)
    {
        const string sql = @"
DO $$
DECLARE
    c RECORD;
    r RECORD;
    next_id INT := 1;
BEGIN
    FOR c IN
        SELECT conrelid::regclass::text AS tbl, conname
        FROM pg_constraint
        WHERE confrelid = 'patients'::regclass
          AND contype = 'f'
          AND confupdtype <> 'c'
    LOOP
        EXECUTE format('ALTER TABLE %s DROP CONSTRAINT %I', c.tbl, c.conname);
        EXECUTE format('ALTER TABLE %s ADD CONSTRAINT %I FOREIGN KEY (patient_id) REFERENCES patients(id) ON UPDATE CASCADE ON DELETE CASCADE', c.tbl, c.conname);
    END LOOP;

    FOR r IN SELECT id FROM patients ORDER BY id ASC LOOP
        IF r.id <> next_id THEN
            UPDATE patients SET id = next_id WHERE id = r.id;
        END IF;
        next_id := next_id + 1;
    END LOOP;
END $$;";
        using var cmd = new NpgsqlCommand(sql, conn, tx);
        cmd.ExecuteNonQuery();

        ResetIdSequence(conn, tx, "patients");
        ResetIdSequence(conn, tx, "bills");
        ResetIdSequence(conn, tx, "payments");
    }

    private static NpgsqlCommand CreateCommand(
        NpgsqlConnection conn,
        NpgsqlTransaction? tx,
        string sql,
        (string name, object? value)[] parameters)
    {
        var cmd = new NpgsqlCommand(sql, conn, tx);
        foreach (var (name, value) in parameters)
        {
            var paramName = name.StartsWith('@') ? name : "@" + name;
            cmd.Parameters.AddWithValue(paramName, value ?? DBNull.Value);
        }
        return cmd;
    }
}
