using helpdesk_apps_backend.DTOs.Kategori;
using helpdesk_apps_backend.DTOs.Kategori.Request;
using helpdesk_apps_backend.DTOs.Kategori.Response;
using helpdesk_apps_backend.Helpers;
using helpdesk_apps_backend.Repositories.Interfaces;

namespace helpdesk_apps_backend.Repositories.Implementations
{
    public class KategoriRepository(IDatabaseHelper db) : IKategoriRepository
    {
        private readonly IDatabaseHelper _db = db;

        public async Task<(IEnumerable<Kategori> Items, int TotalData)> GetAllAsync(
            GetAllKategoriRequest dto,
            CancellationToken cancellationToken = default)
        {
            var parameters = new
            {
                Keyword = dto.SearchKeyword,
                dto.Status,
                dto.Urut,
                Halaman = dto.PageNumber,
                Limit = dto.PageSize
            };

            var rows = (await _db.QueryAsync<dynamic>(
                DatabaseTarget.Default,
                "KAT_MST_GetData",
                parameters,
                cancellationToken)).ToList();

            if (rows.Count == 0)
            {
                return ([], 0);
            }

            int totalData = Convert.ToInt32(rows[0].count);
            var list = rows.Select(row => new Kategori
            {
                Id = Convert.ToInt32(row.kat_id),
                RowNumber = Convert.ToInt64(row.rownum),
                NamaKategori = (string?)row.kat_nama ?? string.Empty,
                Deskripsi = (string?)row.kat_deskripsi ?? string.Empty,
                Status = (string?)row.kat_status ?? string.Empty
            }).ToList();

            return (list, totalData);
        }

        public async Task<IEnumerable<KategoriAktifResponse>> GetListAktifAsync(
            CancellationToken cancellationToken = default)
        {
            var rows = await _db.QueryAsync<dynamic>(
                DatabaseTarget.Default,
                "KAT_MST_GetListAktif",
                null,
                cancellationToken);

            return rows.Select(row => new KategoriAktifResponse
            {
                Id = Convert.ToInt32(row.kat_id),
                Nama = (string?)row.kat_nama ?? string.Empty
            }).ToList();
        }

        public async Task<Kategori?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var row = await _db.QueryFirstOrDefaultAsync<dynamic>(
                DatabaseTarget.Default,
                "KAT_MST_Detail",
                new { Id = id },
                cancellationToken);

            if (row == null) return null;

            return new Kategori
            {
                Id = id,
                NamaKategori = (string?)row.kat_nama ?? string.Empty,
                Deskripsi = (string?)row.kat_deskripsi ?? string.Empty,
                Status = (string?)row.kat_status ?? string.Empty,
                TanggalDibuat = DatabaseHelper.ConvertToNullableDateTime((object?)row.kat_created_date)
            };
        }

        public async Task<int> CreateAsync(
            CreateKategoriRequest dto,
            string createdBy,
            CancellationToken cancellationToken = default)
        {
            var parameters = DbParameters.From(dto).Add("CreatedBy", createdBy);

            return await _db.ExecuteScalarAsync<int>(
                DatabaseTarget.Default,
                "KAT_MST_Create",
                parameters,
                cancellationToken);
        }

        public async Task<int> UpdateAsync(
            UpdateKategoriRequest dto,
            string updatedBy,
            CancellationToken cancellationToken = default)
        {
            var existing = await GetByIdAsync(dto.Id, cancellationToken);
            if (existing == null) return 0;

            var parameters = DbParameters.From(dto).Add("UpdatedBy", updatedBy);

            return await _db.ExecuteAsync(
                DatabaseTarget.Default,
                "KAT_MST_Edit",
                parameters,
                cancellationToken);
        }

        public async Task<bool> SetStatusAsync(
            int id,
            string updatedBy,
            CancellationToken cancellationToken = default)
        {
            var existing = await GetByIdAsync(id, cancellationToken);
            if (existing == null) return false;

            int result = await _db.ExecuteAsync(
                DatabaseTarget.Default,
                "KAT_MST_SetStatus",
                new { Id = id, UpdatedBy = updatedBy },
                cancellationToken);

            return result != 0;
        }
    }
}