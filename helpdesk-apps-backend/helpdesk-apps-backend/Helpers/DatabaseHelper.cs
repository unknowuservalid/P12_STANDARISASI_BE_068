using Dapper;
using Npgsql;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

namespace helpdesk_apps_backend.Helpers
{
    public sealed partial class DatabaseHelper : IDatabaseHelper
    {
        private const string PostgresParamPrefix = "p_";
        private readonly DatabaseConfig _dbConfig;

        static DatabaseHelper()
        {
            // Kolom timestamp dibaca/ditulis sebagai DateTime biasa (tanpa zona waktu)
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

        public DatabaseHelper(DatabaseConfig dbConfig)
        {
            _dbConfig = dbConfig;
        }

        [GeneratedRegex(@"^[a-zA-Z_][a-zA-Z0-9_.]*$")]
        private static partial Regex ValidRoutineNameRegex();

        public async Task<IEnumerable<T>> QueryAsync<T>(
            DatabaseTarget target, string routineName, object? parameters = null,
            CancellationToken cancellationToken = default)
        {
            await using var conn = await OpenConnectionAsync(target, cancellationToken);
            return await conn.QueryAsync<T>(BuildCommand(routineName, parameters, cancellationToken));
        }

        public async Task<T?> QueryFirstOrDefaultAsync<T>(
            DatabaseTarget target, string routineName, object? parameters = null,
            CancellationToken cancellationToken = default)
        {
            await using var conn = await OpenConnectionAsync(target, cancellationToken);
            return await conn.QueryFirstOrDefaultAsync<T>(BuildCommand(routineName, parameters, cancellationToken));
        }

        public async Task<T?> ExecuteScalarAsync<T>(
            DatabaseTarget target, string routineName, object? parameters = null,
            CancellationToken cancellationToken = default)
        {
            await using var conn = await OpenConnectionAsync(target, cancellationToken);
            object? result = await conn.ExecuteScalarAsync<object?>(BuildCommand(routineName, parameters, cancellationToken));
            if (result is null or DBNull) return default;

            Type targetType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
            return (T)Convert.ChangeType(result, targetType, CultureInfo.InvariantCulture);
        }

        public async Task<int> ExecuteAsync(
            DatabaseTarget target, string routineName, object? parameters = null,
            CancellationToken cancellationToken = default)
        {
            // Function PostgreSQL mengembalikan satu angka: jumlah baris yang berubah
            int? result = await ExecuteScalarAsync<int?>(target, routineName, parameters, cancellationToken);
            return result ?? 0;
        }

        public static DateTime? ConvertToNullableDateTime(object? value) => value switch
        {
            null or DBNull => null,
            DateTime dt => dt,
            DateOnly d => d.ToDateTime(TimeOnly.MinValue),
            _ => Convert.ToDateTime(value, CultureInfo.InvariantCulture)
        };

        private async Task<NpgsqlConnection> OpenConnectionAsync(DatabaseTarget target, CancellationToken cancellationToken)
        {
            var info = _dbConfig.GetConnectionInfo(target);
            var conn = new NpgsqlConnection(info.ConnectionString);
            await conn.OpenAsync(cancellationToken);
            return conn;
        }

        // "KAT_MST_GetData" + { Keyword, Halaman } ==>
        // SELECT * FROM kat_mst_getdata(p_keyword => @p_keyword, p_halaman => @p_halaman)
        private static CommandDefinition BuildCommand(string routineName, object? parameters, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(routineName) || !ValidRoutineNameRegex().IsMatch(routineName))
            {
                throw new ArgumentException($"Nama function '{routineName}' tidak valid.", nameof(routineName));
            }

            var dynamicParams = new DynamicParameters();
            var assignments = new List<string>();

            foreach (var (key, value) in ExtractParameters(parameters))
            {
                string pgName = PostgresParamPrefix + key.Trim().TrimStart('@').ToLowerInvariant();
                dynamicParams.Add(pgName, value);
                assignments.Add($"{pgName} => @{pgName}");
            }

            string sql = $"SELECT * FROM {routineName.ToLowerInvariant()}({string.Join(", ", assignments)})";
            return new CommandDefinition(sql, dynamicParams, commandType: CommandType.Text, cancellationToken: cancellationToken);
        }

        private static IEnumerable<KeyValuePair<string, object?>> ExtractParameters(object? parameters)
        {
            if (parameters == null) return [];
            if (parameters is IEnumerable<KeyValuePair<string, object?>> pairs) return pairs;

            return DbParameters.GetCachedProperties(parameters.GetType())
                .Select(p => new KeyValuePair<string, object?>(p.Name, p.GetValue(parameters)));
        }
    }
}