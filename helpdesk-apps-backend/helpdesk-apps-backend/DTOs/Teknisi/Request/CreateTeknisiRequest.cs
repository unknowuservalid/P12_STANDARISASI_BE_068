using System.ComponentModel.DataAnnotations;

namespace helpdesk_apps_backend.DTOs.Teknisi.Request
{
    public record CreateTeknisiRequest
    {
        [Required(ErrorMessage = "Nama teknisi harus diisi.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Nama teknisi minimal 3 karakter dan maksimal 100 karakter.")]
        public string NamaTeknisi { get; init; } = string.Empty;

        [Required(ErrorMessage = "Email teknisi harus diisi.")]
        [EmailAddress(ErrorMessage = "Format email tidak valid.")]
        [StringLength(100, ErrorMessage = "Email maksimal 100 karakter.")]
        public string Email { get; init; } = string.Empty;

        [Required(ErrorMessage = "Nomor HP harus diisi.")]
        [RegularExpression(@"^\d{10,13}$", ErrorMessage = "Nomor HP harus berisi 10 sampai 13 digit angka.")]
        public string NoHp { get; init; } = string.Empty;
    }
}