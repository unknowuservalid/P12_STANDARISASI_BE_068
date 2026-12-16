namespace helpdesk_apps_backend.DTOs.Teknisi.Response
{
    public record GetAllTeknisiResponse
    {
        public List<Teknisi> Data { get; init; } = [];
        public int TotalData { get; init; } = 0;
        public int TotalHalaman { get; init; } = 0;
    }
}