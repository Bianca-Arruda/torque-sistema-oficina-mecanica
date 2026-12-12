using Backend.DTOs.Agendamento;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Backend.Services.Interfaces;
using Microsoft.Extensions.FileProviders;
namespace Backend.Controllers
{
    [ApiController]
    [Route("api/agendamentos")]
    public class AgendamentoController : ControllerBase
    {
        private readonly IAgendamentoService _service;
        private readonly IPdfService _pdfService;
        public AgendamentoController(IAgendamentoService service, IPdfService pdfService)
        {
            _service = service;
            _pdfService = pdfService;
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Atendente,Gerente,Mecanico")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(new { success = true, data = result });
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Administrador,Atendente,Gerente,Mecanico")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result == null)
                return NotFound(new { success = false, message = "Agendamento não encontrado" });

            return Ok(new { success = true, data = result });
        }

        [HttpGet("{id}/pdf")]
        [Authorize(Roles = "Administrador,Atendente,Gerente,Mecanico")]
        public async Task<IActionResult> GerarPdf(int id)
        {
            var agendamento =
                await _service.GetByIdAsync(id);

            if (agendamento == null)
                return NotFound(new
                {
                    success = false,
                    message = "Agendamento não encontrado"
                });

            var pdfBytes =
                _pdfService.GerarAgendamento(agendamento);

            return File(
                pdfBytes,
                "application/pdf",
                $"Agendamento_{id}.pdf");
        }

        [HttpPost]
        [Authorize(Roles = "Administrador,Atendente,Gerente")]
        public async Task<IActionResult> Create([FromBody] AgendamentoCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById),
                new { id = result.AgendamentoId },
                new { success = true, data = result });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador,Atendente,Gerente")]
        public async Task<IActionResult> Update(int id, [FromBody] AgendamentoUpdateDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);

            if (!updated)
                return NotFound(new { success = false, message = "Agendamento não encontrado" });

            return Ok(new { success = true, message = "Atualizado com sucesso" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador,Atendente,Gerente")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { success = false, message = "Agendamento não encontrado" });

            return Ok(new { success = true, message = "Removido com sucesso" });
        }
    }
}
