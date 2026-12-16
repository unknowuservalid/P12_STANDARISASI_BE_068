namespace helpdesk_apps_backend.DTOs.Kategori.Response
{
    public record GetAllKategoriResponse
    {
        public List<Kategori> Data { get; init; } = [];
        public int TotalData { get; init; } = 0;
        public int TotalHalaman { get; init; } = 0;
    }
}