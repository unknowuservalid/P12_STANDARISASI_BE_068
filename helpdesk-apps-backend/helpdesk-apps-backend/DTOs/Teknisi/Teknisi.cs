namespace helpdesk_apps_backend.DTOs.Teknisi
{
    public record Teknisi
    {
        public int Id { get; init; }
        public long RowNumber { get; init; } = 0;
        public string NamaTeknisi { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string NoHp { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public DateTime? TanggalDibuat { get; init; }
    }
}