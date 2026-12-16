using helpdesk_apps_backend.DTOs.Teknisi.Request;
using helpdesk_apps_backend.DTOs.Teknisi.Response;
using helpdesk_apps_backend.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace helpdesk_apps_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeknisiController(ITeknisiRepository repo) : ControllerBase
    {
        private const string NotFoundMessage = "Data teknisi tidak ditemukan.";
        private const string SaveSuccessMessage = "Data teknisi berhasil disimpan.";

        private readonly ITeknisiRepository _repo = repo;

        private static string GetCurrentUsername() => "admin";

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] GetAllTeknisiRequest dto,
            CancellationToken cancellationToken)
        {
            var (list, totalData) = await _repo.GetAllAsync(dto, cancellationToken);

            int totalHalaman = totalData <= 0
                ? 0
                : (totalData + dto.PageSize - 1) / dto.PageSize;

            var response = new GetAllTeknisiResponse
            {
                Data = [.. list],
                TotalData = totalData,
                TotalHalaman = totalHalaman
            };

            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var dataDto = await _repo.GetByIdAsync(id, cancellationToken);
            if (dataDto == null) return NotFound(new { message = NotFoundMessage });

            return Ok(dataDto);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateTeknisiRequest dto,
            CancellationToken cancellationToken)
        {
            var username = GetCurrentUsername();

            var newId = await _repo.CreateAsync(dto, username, cancellationToken);
            if (newId <= 0)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new { message = "Gagal menyimpan data teknisi." });
            }

            return Ok(new { message = SaveSuccessMessage, id = newId });
        }

        [HttpPut]
        public async Task<IActionResult> Update(
            [FromBody] UpdateTeknisiRequest dto,
            CancellationToken cancellationToken)
        {
            var username = GetCurrentUsername();

            var success = await _repo.UpdateAsync(dto, username, cancellationToken);
            if (!success) return NotFound(new { message = NotFoundMessage });

            return Ok(new { message = SaveSuccessMessage });
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> SetStatus(int id, CancellationToken cancellationToken)
        {
            var username = GetCurrentUsername();

            var success = await _repo.SetStatusAsync(id, username, cancellationToken);
            if (!success) return NotFound(new { message = NotFoundMessage });

            return Ok(new { message = SaveSuccessMessage });
        }
    }
}