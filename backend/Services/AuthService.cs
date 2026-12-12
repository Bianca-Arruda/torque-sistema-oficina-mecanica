using Backend.Data;
using Backend.DTOs.Auth;
using Backend.Models;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;

        public AuthService(AppDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
        {
            
            var usuario = await _context.Usuarios
                .Include(u => u.Funcionario)
                .FirstOrDefaultAsync(u => u.NomeUsuario == dto.NomeUsuario); 
            
            if (usuario == null){
                return null;
            }

            var senhaValida = BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.SenhaHash);


            if (!senhaValida)
            {
                return null;
            }


            if (!usuario.Ativo)
            {
                return null;
            }


            var token = _tokenService.GerarToken(usuario);

            return new LoginResponseDto
            {
                Id = usuario.UsuarioId,
                Nome = usuario.NomeUsuario,
                Cargo = usuario.Funcionario?.Cargo.ToString(),
                Token = token,
                PrimeiroAcesso = usuario.PrimeiroAcesso
            };
        }

    }
}
