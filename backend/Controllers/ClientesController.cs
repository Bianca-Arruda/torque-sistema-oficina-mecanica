using Microsoft.AspNetCore.Mvc;

using Backend.Services.Interfaces;
using Backend.DTOs.Cliente;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/clientes")]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteService _clienteService;
        private readonly IPdfService _pdfService;

        public ClientesController(IClienteService clienteService, IPdfService pdfService)
        {
            _clienteService = clienteService;
            _pdfService = pdfService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ClienteResponseDto>>> GetAll()
        {
            var clientes = await _clienteService.GetAllAsync();

            return Ok(clientes);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ClienteResponseDto>> GetById(int id)
        {
            var cliente = await _clienteService.GetByIdAsync(id);

            if (cliente == null)
                return NotFound("Cliente não encontrado");

            return Ok(cliente);
        }

        [HttpGet("{id}/pdf")]
        public async Task<IActionResult> PdfCliente(int id)
        {
            var cliente = await _clienteService.GetByIdAsync(id);

            if (cliente == null)
                return NotFound();

            var pdf =
                _pdfService.GerarCliente(cliente);

            return File(
                pdf,
                "application/pdf",
                $"Cliente_{id}.pdf");
        }

        [HttpGet("{id}/agendamentos/pdf")]
        public async Task<IActionResult> PdfAgendamentos(int id)
        {
            var cliente = await _clienteService.GetByIdAsync(id);

            if (cliente == null)
                return NotFound();

            var pdf =
                _pdfService.GerarAgendamentosCliente(cliente);

            return File(
                pdf,
                "application/pdf",
                $"AgendamentosCliente_{id}.pdf");
        }

        [HttpGet("{id}/ordens/pdf")]
        public async Task<IActionResult> PdfOrdens(int id)
        {
            var cliente = await _clienteService.GetByIdAsync(id);

            if (cliente == null)
                return NotFound();

            var pdf =
                _pdfService.GerarOrdensCliente(cliente);

            return File(
                pdf,
                "application/pdf",
                $"OrdensCliente_{id}.pdf");
        }

        [HttpGet("{id}/veiculos/pdf")]
        public async Task<IActionResult> PdfVeiculos(int id)
        {
            var cliente = await _clienteService.GetByIdAsync(id);

            if (cliente == null)
                return NotFound();

            var pdf =
                _pdfService.GerarVeiculosCliente(cliente);

            return File(
                pdf,
                "application/pdf",
                $"VeiculosCliente_{id}.pdf");
        }

        [HttpPost]
        public async Task<ActionResult<ClienteResponseDto>> Create(
            [FromBody] ClienteCreateDto dto
        )
        {
            try
            {
                var cliente = await _clienteService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = cliente.ClienteId },
                    cliente);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(
            int id,
            [FromBody] ClienteUpdateDto dto
        )
        {
            try
            {
                var updated = await _clienteService.UpdateAsync(id, dto);

                if (!updated)
                    return NotFound("Cliente não encontrado");

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _clienteService.DeleteAsync(id);

            if (!deleted)
                return NotFound("Cliente não encontrado");

            return NoContent();
        }

    }
} 