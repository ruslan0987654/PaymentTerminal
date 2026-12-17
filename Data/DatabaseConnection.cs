using System.Text.Json;
using Npgsql;

namespace PaymentTerminal.Data;

public static class DatabaseConnection
{
    private static string? _connectionString;

    public static string ConnectionString
    {
        get
        {
            if (_connectionString != null) return _connectionString;

            string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(path))
                path = Path.Combine(AppContext.BaseDirectory, "appsettings.example.json");

            if (!File.Exists(path))
                throw new FileNotFoundException("appsettings.json tapılmadı.");

            using var document = JsonDocument.Parse(File.ReadAllText(path));
            _connectionString = document.RootElement.GetProperty("ConnectionString").GetString()
                ?? throw new InvalidOperationException("ConnectionString boşdur.");
            return _connectionString;
        }
    }

    public static NpgsqlConnection Create() => new(ConnectionString);
}
