using System.ComponentModel.DataAnnotations;

namespace helpdesk_apps_backend.DTOs.Kategori.Request
{
    public record UpdateKategoriRequest : CreateKategoriRequest
    {
        [Required(ErrorMessage = "ID kategori harus diisi.")]
        [Range(1, int.MaxValue, ErrorMessage = "ID kategori tidak valid.")]
        public required int Id { get; init; }
    }
}