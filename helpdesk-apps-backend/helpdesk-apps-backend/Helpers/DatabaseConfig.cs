using Npgsql;

namespace helpdesk_apps_backend.Helpers
{
    // Daftar database yang dapat dipakai oleh repository
    public enum DatabaseTarget
    {
        Default
    }

    public sealed record DatabaseConnectionInfo
    {
        public string Name { get; init; } = string.Empty;
        public string ConnectionString { get; init; } = string.Empty;
        public IReadOnlyList<string> Schemas { get; init; } = [];
    }

    public sealed class DatabaseConfig
    {
        private readonly Dictionary<string, DatabaseConnectionInfo> _connections = new(StringComparer.OrdinalIgnoreCase);

        public string DefaultConnection { get; init; } = "DefaultConnection";

        public void RegisterConnection(string name, string connectionString, IEnumerable<string>? schemas = null)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException($"Connection string untuk '{name}' tidak boleh kosong.", nameof(connectionString));
            }

            var schemaList = (schemas ?? []).Where(s => !string.IsNullOrWhiteSpace(s)).ToList();

            // Search Path: function dan tabel dicari di schema aplikasi, misalnya app_helpdesk
            var builder = new NpgsqlConnectionStringBuilder(connectionString);
            if (schemaList.Count > 0 && string.IsNullOrWhiteSpace(builder.SearchPath))
            {
                builder.SearchPath = string.Join(",", schemaList);
            }

            _connections[name] = new DatabaseConnectionInfo
            {
                Name = name,
                ConnectionString = builder.ConnectionString,
                Schemas = schemaList
            };
        }

        public DatabaseConnectionInfo GetConnectionInfo(DatabaseTarget target)
        {
            string name = target switch
            {
                DatabaseTarget.Default => DefaultConnection,
                _ => throw new NotSupportedException($"Target database '{target}' tidak dikenal.")
            };

            return _connections.TryGetValue(name, out var info)
                ? info
                : throw new InvalidOperationException($"Koneksi database '{name}' belum terdaftar.");
        }
    }
}