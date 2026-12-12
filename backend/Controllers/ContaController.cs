using Backend.Data;
using Backend.DTOs.Conta;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/conta")]
    public class ContaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContaController(AppDbContext context)
        {
            _context = context;
        }
        
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetConta()
        {

            var userIdClaim =
                User.FindFirst("id") ??
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                return Unauthorized();
            }

            var usuarioId = int.Parse(userIdClaim.Value);

            var usuario = await _context.Usuarios
                .Include(u => u.Funcionario)
                    .ThenInclude(f => f.Contato)
                .FirstOrDefaultAsync(u => u.UsuarioId == usuarioId);

            if (usuario == null)
                return NotFound();

            return Ok(new ContaResponseDto
            {
                Nome = usuario.Funcionario?.Nome ?? "",
                NomeUsuario = usuario.NomeUsuario,
                Cargo = usuario.Funcionario?.Cargo.ToString() ?? "",
                Telefone = usuario.Funcionario?.Contato?.Telefone,
                Avatar = usuario.AvatarUrl,
            });
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateConta([FromForm] ContaUpdateDto dto, IFormFile? avatar)
        {
            var userIdClaim = User.FindFirst("id") ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                
                return Unauthorized();
            }

            var usuarioId = int.Parse(userIdClaim.Value);

            var usuario = await _context.Usuarios
                .Include(u => u.Funcionario)
                    .ThenInclude(f => f.Contato)
                .FirstOrDefaultAsync(u => u.UsuarioId == usuarioId);

            if (usuario == null)
                return NotFound();

            usuario.Funcionario!.Nome = dto.Nome;
            usuario.Funcionario.Contato.Telefone = dto.Telefone;

            if (avatar != null)
            {
                var folderPath = Path.Combine("wwwroot", "avatars");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fileName = Guid.NewGuid() + Path.GetExtension(avatar.FileName);
                var path = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await avatar.CopyToAsync(stream);
                }

                usuario.AvatarUrl = $"/avatars/{fileName}";
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        [Authorize]
        [HttpPut("alterar-senha")]
        public async Task<IActionResult> AlterarSenha([FromBody] AlterarSenhaDto dto)
        {
            
            var userIdClaim = User.FindFirst("id") 
                ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                return Unauthorized();
            }

            var usuarioId = int.Parse(userIdClaim.Value);

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.UsuarioId == usuarioId);

            if (usuario == null){
                return NotFound();
            }

            usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.NovaSenha);
            
            usuario.PrimeiroAcesso = false;

            await _context.SaveChangesAsync();

            return Ok();
        }
        
    }
    
}