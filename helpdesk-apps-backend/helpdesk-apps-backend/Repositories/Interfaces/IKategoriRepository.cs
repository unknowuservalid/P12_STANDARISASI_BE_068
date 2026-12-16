using helpdesk_apps_backend.DTOs.Kategori;
using helpdesk_apps_backend.DTOs.Kategori.Request;
using helpdesk_apps_backend.DTOs.Kategori.Response;

namespace helpdesk_apps_backend.Repositories.Interfaces
{
    public interface IKategoriRepository
    {
        Task<(IEnumerable<Kategori> Items, int TotalData)> GetAllAsync(GetAllKategoriRequest dto, CancellationToken cancellationToken = default);
        Task<IEnumerable<KategoriAktifResponse>> GetListAktifAsync(CancellationToken cancellationToken = default);
        Task<Kategori?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<int> CreateAsync(CreateKategoriRequest dto, string createdBy, CancellationToken cancellationToken = default);
        Task<int> UpdateAsync(UpdateKategoriRequest dto, string updatedBy, CancellationToken cancellationToken = default);
        Task<bool> SetStatusAsync(int id, string updatedBy, CancellationToken cancellationToken = default);
    }
}