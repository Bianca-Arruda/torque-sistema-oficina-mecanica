using Microsoft.AspNetCore.Mvc;
using Backend.Services.Interfaces;
using Backend.DTOs.OrdemServico;


namespace Backend.Controllers
{
    [ApiController]
    [Route("api/ordem-servicos")]
    public class OrdemServicoController : ControllerBase
    
    {
        private readonly IOrdemServicoService _service;
        private readonly IPdfService _pdfService;
        public OrdemServicoController(IOrdemServicoService service, IPdfService pdfService)
        {
            _service = service;
            _pdfService = pdfService;
        }

        [HttpGet("{id}/tem-pagamento")]
public async Task<IActionResult> TemPagamento(int id)
{
    var temPagamento =
        await _service.TemPagamentoAsync(id);

    return Ok(new
    {
        temPagamento
    });
}

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("{id}/pdf")]
        public async Task<IActionResult> GerarPdf(int id)
        {
            var ordem =
                await _service.GetByIdAsync(id);

            if (ordem == null)
                return NotFound();

            var pdf =
                _pdfService.GerarOrdemServico(ordem);

            return File(
                pdf,
                "application/pdf",
                $"OrdemServico_{id}.pdf");
        }
        [HttpPost]
        public async Task<IActionResult> Create(OrdemServicoCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.ordemServicoId }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, OrdemServicoUpdateDto dto)
        {
            /*var success = await _service.UpdateAsync(id, dto);

            if (!success)
                return NotFound();

            return NoContent();*/

            var ordem =
                await _service.UpdateAsync(id, dto);

            if (ordem == null)
                return NotFound();

            return Ok(ordem);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);

            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}
