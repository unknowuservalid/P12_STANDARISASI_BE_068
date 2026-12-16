using System.ComponentModel.DataAnnotations;

namespace helpdesk_apps_backend.DTOs.Kategori.Request
{
    public record CreateKategoriRequest
    {
        [Required(ErrorMessage = "Nama kategori harus diisi.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Nama kategori 3 sampai 50 karakter.")]
        public string NamaKategori { get; init; } = string.Empty;

        [StringLength(200, ErrorMessage = "Deskripsi maksimal 200 karakter.")]
        public string Deskripsi { get; init; } = string.Empty;
    }
}