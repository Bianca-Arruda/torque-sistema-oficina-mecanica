using Microsoft.AspNetCore.Mvc;
using Backend.DTOs.Veiculo;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [ApiController]
    [Route("/api/veiculos")]
    public class VeiculoController : ControllerBase
    {
        private readonly IVeiculoService _service;
        private readonly IPdfService _pdfService;

        public VeiculoController(IVeiculoService service, IPdfService pdfService)
        {
            _service = service;
            _pdfService = pdfService;
        }

        [HttpGet]
        public async Task<ActionResult<List<VeiculoResponseDto>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VeiculoResponseDto>> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("cliente/{clienteId}")]
        public async Task<ActionResult<List<VeiculoResumoDto>>>
            GetByCliente(int clienteId)
        {
            var veiculos =
                await _service.GetVeiculosByClienteAsync(clienteId);

            return Ok(veiculos);
        }

        [HttpGet("{id}/pdf")]
        public async Task<IActionResult> GerarPdf(int id)
        {
            var veiculo =
                await _service.GetByIdAsync(id);

            if (veiculo == null)
                return NotFound();

            var pdf =
                _pdfService.GerarVeiculo(veiculo);

            return File(
                pdf,
                "application/pdf",
                $"Veiculo_{id}.pdf");
        }

        [HttpGet("{id}/agendamentos/pdf")]
        public async Task<IActionResult>
            GerarPdfAgendamentos(int id)
        {
            var veiculo =
                await _service.GetByIdAsync(id);

            if (veiculo == null)
                return NotFound();

            var pdf =
                _pdfService.GerarAgendamentosVeiculo(
                    veiculo);

            return File(
                pdf,
                "application/pdf",
                $"AgendamentosVeiculo_{id}.pdf");
        }
        
        [HttpGet("{id}/ordens/pdf")]
        public async Task<IActionResult>
            GerarPdfOrdens(int id)
        {
            var veiculo =
                await _service.GetByIdAsync(id);

            if (veiculo == null)
                return NotFound();

            var pdf =
                _pdfService.GerarOrdensVeiculo(
                    veiculo);

            return File(
                pdf,
                "application/pdf",
                $"OrdensVeiculo_{id}.pdf");
        }

        [HttpPost]
        public async Task<ActionResult<VeiculoResponseDto>> Create(VeiculoCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.VeiculoId }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, VeiculoUpdateDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

    }
}
