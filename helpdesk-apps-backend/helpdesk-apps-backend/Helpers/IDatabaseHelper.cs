namespace helpdesk_apps_backend.Helpers
{
    public interface IDatabaseHelper
    {
        // Banyak baris, misalnya daftar data (GetData)
        Task<IEnumerable<T>> QueryAsync<T>(
            DatabaseTarget target,
            string routineName,
            object? parameters = null,
            CancellationToken cancellationToken = default);

        // Satu baris atau null, misalnya detail data (Detail)
        Task<T?> QueryFirstOrDefaultAsync<T>(
            DatabaseTarget target,
            string routineName,
            object? parameters = null,
            CancellationToken cancellationToken = default);

        // Satu nilai, misalnya id baru hasil Create
        Task<T?> ExecuteScalarAsync<T>(
            DatabaseTarget target,
            string routineName,
            object? parameters = null,
            CancellationToken cancellationToken = default);

        // Jumlah baris yang berubah, misalnya hasil Edit dan SetStatus
        Task<int> ExecuteAsync(
            DatabaseTarget target,
            string routineName,
            object? parameters = null,
            CancellationToken cancellationToken = default);
    }
}