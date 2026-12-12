using Microsoft.AspNetCore.Mvc;
using Backend.Services.Interfaces;
using Backend.DTOs.Estoque;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/estoques")]
    public class EstoqueController : ControllerBase
    
    {
        private readonly IEstoqueService _service;
        private readonly IPdfService _pdfService;
        public EstoqueController(IEstoqueService service, IPdfService pdfService)
        {
            _service = service;
            _pdfService = pdfService;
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
            var estoque = await _service.GetByIdAsync(id);

            if (estoque == null)
                return NotFound();

            var pdfBytes =
                _pdfService.GerarEstoque(estoque);

            return File(
                pdfBytes,
                "application/pdf",
                $"Estoque_{id}.pdf");
        }

        [HttpPost]
        public async Task<IActionResult> Create(EstoqueCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.EstoqueId }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EstoqueUpdateDto dto)
        {
            var success = await _service.UpdateAsync(id, dto);

            if (!success)
                return NotFound();

            return NoContent();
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
