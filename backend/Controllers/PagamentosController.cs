using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Backend.DTOs.Pagamento;
using Backend.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/pagamentos")]
    public class PagamentosController : ControllerBase
    {
        private readonly IAsaasService _asaasService;
        private readonly AppDbContext _context;
        public PagamentosController(IAsaasService asaasService, AppDbContext context)
        {
            _asaasService = asaasService;
            _context = context;
        }

        [HttpGet("ordem/{ordemServicoId}")]
        public async Task<IActionResult> BuscarPorOrdem(
            int ordemServicoId)
        {
            var pagamento = await _context.Pagamentos
                .Where(p =>
                    p.OrdemServicoId == ordemServicoId)
                .OrderByDescending(p =>
                    p.DataCriacao)
                .FirstOrDefaultAsync();

            if (pagamento == null)
                return NotFound();

            return Ok(pagamento);
        }

        [HttpPost]
        public async Task<IActionResult> CriarPagamento(
            [FromBody] CriarPagamentoDto dto)
        {
            var result = await _asaasService.CriarPagamentoAsync(
                dto.OrdemServicoId,
                dto.TipoPagamento,
                dto.Parcelas);

            return Ok(result);
        }
    }
}