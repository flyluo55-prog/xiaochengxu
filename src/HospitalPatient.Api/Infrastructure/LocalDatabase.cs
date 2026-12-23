using SqlSugar;

namespace HospitalPatient.Api.Infrastructure;

internal static class LocalDatabase
{
    public static string ConnectionString(string contentRoot)
    {
        var folder = Path.GetFullPath(Path.Combine(contentRoot, "..", "..", "data"));
        Directory.CreateDirectory(folder);
        var file = Path.Combine(folder, "hospital_patient.db");
        Console.WriteLine($"Development SQLite: {file}");
        var options = new System.Data.Common.DbConnectionStringBuilder();
        options["Data Source"] = file;
        options["Foreign Keys"] = true;
        return options.ConnectionString;
    }

    public static void Initialize(ISqlSugarClient db)
    {
        using var stream = typeof(LocalDatabase).Assembly.GetManifestResourceStream("LocalDatabase.sql")
            ?? throw new InvalidOperationException("Missing embedded SQLite schema.");
        using var reader = new StreamReader(stream);
        var sql = reader.ReadToEnd();
        db.Ado.BeginTran();
        try
        {
            // Blocks may contain multiple lines, each block is a single SQLite statement.
            foreach (var statement in sql.Split("-- next", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
                db.Ado.ExecuteCommand(statement);
            db.Ado.CommitTran();
        }
        catch
        {
            db.Ado.RollbackTran();
            throw;
        }
    }
}
