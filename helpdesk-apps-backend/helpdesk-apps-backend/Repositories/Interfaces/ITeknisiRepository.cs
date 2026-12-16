using helpdesk_apps_backend.DTOs.Teknisi;
using helpdesk_apps_backend.DTOs.Teknisi.Request;

namespace helpdesk_apps_backend.Repositories.Interfaces
{
    public interface ITeknisiRepository
    {
        Task<(IEnumerable<Teknisi> Items, int TotalData)> GetAllAsync(GetAllTeknisiRequest dto, CancellationToken cancellationToken = default);
        Task<Teknisi?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<int> CreateAsync(CreateTeknisiRequest dto, string createdBy, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(UpdateTeknisiRequest dto, string updatedBy, CancellationToken cancellationToken = default);
        Task<bool> SetStatusAsync(int id, string updatedBy, CancellationToken cancellationToken = default);
    }
}