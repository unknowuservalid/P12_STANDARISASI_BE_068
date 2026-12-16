using System.ComponentModel.DataAnnotations;

namespace helpdesk_apps_backend.DTOs.Teknisi.Request
{
    public record UpdateTeknisiRequest : CreateTeknisiRequest
    {
        [Required(ErrorMessage = "ID teknisi harus diisi.")]
        [Range(1, int.MaxValue, ErrorMessage = "ID teknisi tidak valid.")]
        public required int Id { get; init; }
    }
}