namespace helpdesk_apps_backend.DTOs.Kategori.Response
{
    public record KategoriAktifResponse
    {
        public int Id { get; init; }
        public string Nama { get; init; } = string.Empty;
    }
}