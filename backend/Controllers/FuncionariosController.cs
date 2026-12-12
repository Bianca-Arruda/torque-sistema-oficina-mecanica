using Backend.DTOs.Funcionario;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Backend.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/funcionarios")]
    public class FuncionariosController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IFuncionarioService _service;
        private readonly IPdfService _pdfService;

        public FuncionariosController(IFuncionarioService service, IPdfService pdfService, AppDbContext context)
        {
            _service = service;
            _pdfService = pdfService;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}/pdf")]
        [Authorize(Roles = "Administrador,Atendente,Gerente,Mecanico")]
        public async Task<IActionResult> GerarPdf(int id)
        {
            var funcionario =
                await _service.GetByIdAsync(id);

            if (funcionario == null)
                return NotFound(new
                {
                    success = false,
                    message = "Funcionário não encontrado"
                });

            var pdfBytes =
                _pdfService.GerarFuncionario(funcionario);

            return File(
                pdfBytes,
                "application/pdf",
                $"Funcionario_{id}.pdf");
        }


        [HttpPost]
        public async Task<IActionResult> Create(FuncionarioCreateDto dto)
        {
            try
            {
                var funcionario = await _service.CreateAsync(dto);
                return Ok(funcionario);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, FuncionarioUpdateDto dto)
        {
            try
            {
                var atualizado = await _service.UpdateAsync(id, dto);

                if (atualizado == null)
                    return NotFound("Funcionário não encontrado");

                return Ok(atualizado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);

            if (!result)
                return NotFound();

            return NoContent();
        }

[Authorize]
[HttpGet("minhas-notificacoes")]
public async Task<IActionResult> GetMinhasNotificacoes()
{
    var claim = User.FindFirst(ClaimTypes.NameIdentifier);

    if (claim == null)
        return Unauthorized();

    var usuarioId = int.Parse(claim.Value);

    var funcionario = await _context.Funcionarios
        .FirstOrDefaultAsync(f => f.UsuarioId == usuarioId);

    if (funcionario == null)
        return NotFound("Funcionário não encontrado");

    return Ok(new NotificacaoFuncionarioDto
    {
        NotificacaoAgendamento = funcionario.NotificacaoAgendamento,
        NotificacaoOrdemServico = funcionario.NotificacaoOrdemServico,
        NotificacaoEstoqueBaixo = funcionario.NotificacaoEstoqueBaixo,
        NotificacaoWhatsapp = funcionario.NotificacaoWhatsapp
    });
}

[Authorize]
[HttpPut("minhas-notificacoes")]
public async Task<IActionResult> AtualizarMinhasNotificacoes(
    [FromBody] NotificacaoFuncionarioDto dto)
{
    var claim = User.FindFirst(ClaimTypes.NameIdentifier);

if (claim == null)
    return Unauthorized();

var usuarioId = int.Parse(claim.Value);

    var funcionario = await _context.Funcionarios
        .FirstOrDefaultAsync(f => f.UsuarioId == usuarioId);

    if (funcionario == null)
        return NotFound();

    funcionario.NotificacaoAgendamento =
        dto.NotificacaoAgendamento;

    funcionario.NotificacaoOrdemServico =
        dto.NotificacaoOrdemServico;

    funcionario.NotificacaoEstoqueBaixo =
        dto.NotificacaoEstoqueBaixo;

    funcionario.NotificacaoWhatsapp =
        dto.NotificacaoWhatsapp;

    await _context.SaveChangesAsync();

    return Ok();
}
    }
    
}
