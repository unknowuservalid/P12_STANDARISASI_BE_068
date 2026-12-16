using System.ComponentModel.DataAnnotations;

namespace helpdesk_apps_backend.DTOs.Kategori.Request
{
    public record GetAllKategoriRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Nomor halaman minimal 1.")]
        public int PageNumber { get; init; } = 1;

        [Range(1, 100, ErrorMessage = "Ukuran data per halaman antara 1 hingga 100.")]
        public int PageSize { get; init; } = 10;

        [StringLength(100, ErrorMessage = "Kata kunci pencarian maksimal 100 karakter.")]
        public string SearchKeyword { get; init; } = string.Empty;

        [RegularExpression(@"^(Aktif|Tidak Aktif)?$", ErrorMessage = "Filter status tidak valid.")]
        public string Status { get; init; } = string.Empty;

        [Required(ErrorMessage = "Jenis urut harus diisi.")]
        [RegularExpression(@"^(kat_id|kat_nama) (asc|desc)$", ErrorMessage = "Format parameter urut tidak valid.")]
        public string Urut { get; init; } = "kat_nama asc";
    }
}

