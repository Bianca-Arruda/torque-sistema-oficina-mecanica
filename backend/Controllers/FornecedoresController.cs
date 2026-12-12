using Microsoft.AspNetCore.Mvc;
using Backend.Services.Interfaces;
using Backend.DTOs.Fornecedor;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/fornecedores")]
    public class FornecedorController : ControllerBase
    {
        private readonly IFornecedorService _service;
        private readonly IPdfService _pdfService;
        public FornecedorController(IFornecedorService service, IPdfService pdfService)
        {
            _service = service;
            _pdfService = pdfService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var fornecedor = await _service.GetByIdAsync(id);
            if (fornecedor == null) return NotFound();
            return Ok(fornecedor);
        }

        [HttpGet("{id}/pdf")]
        public async Task<IActionResult> GerarPdf(int id)
        {
            var fornecedor = await _service.GetByIdAsync(id);

            if (fornecedor == null)
                return NotFound();

            var pdfBytes =
                _pdfService.GerarFornecedor(fornecedor);

            return File(
                pdfBytes,
                "application/pdf",
                $"Fornecedor_{id}.pdf");
        }

        [HttpGet("{id}/estoques/pdf")]
public async Task<IActionResult> GerarPdfEstoques(int id)
{
    var fornecedor =
        await _service.GetByIdAsync(id);

    if (fornecedor == null)
        return NotFound();

    var pdf =
        _pdfService.GerarEstoquesFornecedor(
            fornecedor);

    return File(
        pdf,
        "application/pdf",
        $"EstoquesFornecedor_{id}.pdf");
}

        [HttpPost]
        public async Task<IActionResult> Create(FornecedorCreateDto dto)
        {
            try
            {
                var fornecedor = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById),
                    new { id = fornecedor.FornecedorId }, fornecedor);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, FornecedorUpdateDto dto)
        {
            try
            {
                var success = await _service.UpdateAsync(id, dto);

                if (!success)
                    return NotFound("Fornecedor não encontrado");

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
