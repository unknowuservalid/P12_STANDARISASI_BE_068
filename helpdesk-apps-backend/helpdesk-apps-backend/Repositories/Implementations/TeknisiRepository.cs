using helpdesk_apps_backend.DTOs.Teknisi;
using helpdesk_apps_backend.DTOs.Teknisi.Request;
using helpdesk_apps_backend.Helpers;
using helpdesk_apps_backend.Repositories.Interfaces;

namespace helpdesk_apps_backend.Repositories.Implementations
{
    public class TeknisiRepository(IDatabaseHelper db) : ITeknisiRepository
    {
        private readonly IDatabaseHelper _db = db;

        public async Task<(IEnumerable<Teknisi> Items, int TotalData)> GetAllAsync(
            GetAllTeknisiRequest dto,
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
                "TEK_MST_GetData",
                parameters,
                cancellationToken)).ToList();

            if (rows.Count == 0)
            {
                return ([], 0);
            }

            int totalData = Convert.ToInt32(rows[0].count);
            var list = rows.Select(row => new Teknisi
            {
                Id = Convert.ToInt32(row.tek_id),
                RowNumber = Convert.ToInt64(row.rownum),
                NamaTeknisi = (string?)row.tek_nama ?? string.Empty,
                Email = (string?)row.tek_email ?? string.Empty,
                NoHp = (string?)row.tek_no_hp ?? string.Empty,
                Status = (string?)row.tek_status ?? string.Empty
            }).ToList();

            return (list, totalData);
        }

        public async Task<Teknisi?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var row = await _db.QueryFirstOrDefaultAsync<dynamic>(
                DatabaseTarget.Default,
                "TEK_MST_Detail",
                new { Id = id },
                cancellationToken);

            if (row == null) return null;

            return new Teknisi
            {
                Id = id,
                NamaTeknisi = (string?)row.tek_nama ?? string.Empty,
                Email = (string?)row.tek_email ?? string.Empty,
                NoHp = (string?)row.tek_no_hp ?? string.Empty,
                Status = (string?)row.tek_status ?? string.Empty,
                TanggalDibuat = DatabaseHelper.ConvertToNullableDateTime((object?)row.tek_created_date)
            };
        }

        public async Task<int> CreateAsync(
            CreateTeknisiRequest dto,
            string createdBy,
            CancellationToken cancellationToken = default)
        {
            var parameters = DbParameters.From(dto).Add("CreatedBy", createdBy);

            return await _db.ExecuteScalarAsync<int>(
                DatabaseTarget.Default,
                "TEK_MST_Create",
                parameters,
                cancellationToken);
        }

        public async Task<bool> UpdateAsync(
            UpdateTeknisiRequest dto,
            string updatedBy,
            CancellationToken cancellationToken = default)
        {
            var existing = await GetByIdAsync(dto.Id, cancellationToken);
            if (existing == null) return false;

            var parameters = DbParameters.From(dto).Add("UpdatedBy", updatedBy);

            int result = await _db.ExecuteAsync(
                DatabaseTarget.Default,
                "TEK_MST_Edit",
                parameters,
                cancellationToken);

            return result != 0;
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
                "TEK_MST_SetStatus",
                new { Id = id, UpdatedBy = updatedBy },
                cancellationToken);

            return result != 0;
        }
    }
}