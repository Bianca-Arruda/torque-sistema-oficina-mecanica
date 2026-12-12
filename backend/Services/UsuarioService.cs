using Backend.Data;
using Backend.DTOs.Usuario;
using Backend.Models;
using Backend.Enums;
using Backend.DTOs.Contato;
using Backend.DTOs.Conta;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly AppDbContext _context;
        private readonly IWhatsappService _whatsapp;
        private readonly NotificacaoService _notificacaoService;


        public UsuarioService(AppDbContext context, IWhatsappService whatsapp, NotificacaoService notificacaoService)
        {
            _context = context;
            _whatsapp = whatsapp;
            _notificacaoService = notificacaoService;
        }

        private string GerarSenhaTemporaria()
        {
            return $"Temp@{Random.Shared.Next(1000, 9999)}";
        }

        public async Task<UsuarioResponseDto> CreateAsync(UsuarioCreateDto dto)
        {
            var config = await _context.Set<Configuracao>().FirstOrDefaultAsync();
            
            var senhaTemporaria = GerarSenhaTemporaria();

            var usuario = new Usuario
            {
                NomeUsuario = dto.NomeUsuario,
                SenhaHash = BCrypt.Net.BCrypt.HashPassword(senhaTemporaria),
                Ativo = true,
                PrimeiroAcesso = true
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            var contato = new Contato
            {
                Telefone = dto.Telefone
            };

            _context.Contatos.Add(contato);
            await _context.SaveChangesAsync();

            var funcionario = new Funcionario
            {
                Nome = dto.Nome,
                Cargo = dto.Cargo,
                UsuarioId = usuario.UsuarioId,
                ContatoId = contato.ContatoId,
            };

            _context.Funcionarios.Add(funcionario);
            await _context.SaveChangesAsync();

            Console.WriteLine($"Telefone recebido: {dto.Telefone}");
Console.WriteLine($"Config WhatsApp: {config?.NotificacaoWhatsapp}");

            var mensagem = $@"
            Olá, {dto.Nome}.

            Seu acesso ao Torque - Sistema de Gestão de Oficina Mecânica está disponível.

            Você foi cadastrado no sistema da oficina.

            Acesse o sistema em: https://oficina-torque.com.br

            Usuário: {dto.NomeUsuario}
            Senha temporária: {senhaTemporaria}

            No primeiro acesso será obrigatório criar uma nova senha.
            ";

            await _notificacaoService.NotificarUsuarioCriado(dto.Telefone, mensagem);

            return new UsuarioResponseDto
            {
                UsuarioId = usuario.UsuarioId,
                NomeUsuario = usuario.NomeUsuario,
                Ativo = usuario.Ativo
            };

        }

        public async Task<UsuarioListDto?> GetByIdAsync(int id)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Funcionario)
                    .ThenInclude(f => f.Contato)
                .FirstOrDefaultAsync(u => u.UsuarioId == id);

            if (usuario == null)
                return null;
            

            return new UsuarioListDto
            {
                UsuarioId = usuario.UsuarioId,
                NomeUsuario = usuario.NomeUsuario,
                Nome = usuario.Funcionario?.Nome ?? "",
                Cargo = usuario.Funcionario?.Cargo.ToString() ?? "",
                Telefone = usuario.Funcionario?.Contato?.Telefone,
                Ativo = usuario.Ativo,
                Avatar = usuario.AvatarUrl
            };
        }

        public async Task<bool> UpdateAsync(int id, UsuarioCreateDto dto)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Funcionario)
                    .ThenInclude(f => f.Contato)
                .FirstOrDefaultAsync(u => u.UsuarioId == id);

            if (usuario == null)
                return false;

            usuario.NomeUsuario = dto.NomeUsuario;

            if (!string.IsNullOrWhiteSpace(dto.Senha))
            {
                usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha);
            }

            if (usuario.Funcionario != null)
            {
                usuario.Funcionario.Nome = dto.Nome;
                usuario.Funcionario.Cargo = dto.Cargo;

                if (usuario.Funcionario.Contato != null)
                {
                    usuario.Funcionario.Contato.Telefone = dto.Telefone;
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateContaAsync(int usuarioId, ContaUpdateDto dto)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Funcionario)
                    .ThenInclude(f => f.Contato)
                .FirstOrDefaultAsync(u => u.UsuarioId == usuarioId);

            if (usuario == null)
                return false;

            usuario.Funcionario!.Nome = dto.Nome;
            usuario.Funcionario.Contato.Telefone = dto.Telefone;

            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<IEnumerable<UsuarioListDto>> GetAllAsync()
        {
            var usuarios = await _context.Usuarios
                .Include(u => u.Funcionario)
                    .ThenInclude(f => f.Contato)
                .ToListAsync();

            return usuarios
            .Where(u => u.Funcionario == null || u.Funcionario.Cargo != CargoFuncionario.Administrador)
            .Select(u => new UsuarioListDto
            {
                UsuarioId = u.UsuarioId,
                NomeUsuario = u.NomeUsuario,
                Cargo = u.Funcionario != null
                    ? u.Funcionario.Cargo.ToString()
                    : "",
                Ativo = u.Ativo,
                Nome = u.Funcionario?.Nome ?? "",
                Telefone = u.Funcionario?.Contato?.Telefone,
                Avatar = u.AvatarUrl
            });
        }




        public async Task<bool> DeleteAsync(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
                return false;

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
