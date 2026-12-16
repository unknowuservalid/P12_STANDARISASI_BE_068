namespace helpdesk_apps_backend.DTOs.Kategori
{
    public record Kategori
    {
        public int Id { get; init; }
        public long RowNumber { get; init; } = 0;
        public string NamaKategori { get; init; } = string.Empty;
        public string Deskripsi { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public DateTime? TanggalDibuat { get; init; }
    }
}