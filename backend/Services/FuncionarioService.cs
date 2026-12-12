using Backend.Data;
using Backend.DTOs.Funcionario;
using Backend.DTOs.Contato;
using Backend.DTOs.Endereco;
using Backend.Enums;
using Backend.Models;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    public class FuncionarioService : IFuncionarioService
    {
        private readonly AppDbContext _context;

        public FuncionarioService(AppDbContext context)
        {
            _context = context;
        }

        private async Task ValidarCpfAsync(
            string? cpf,
            int? contatoIdIgnorar = null)
        {
            if (!string.IsNullOrWhiteSpace(cpf))
            {
                bool cpfExiste = await _context.Contatos
                    .AnyAsync(c =>
                        c.Cpf == cpf &&
                        (contatoIdIgnorar == null || c.ContatoId != contatoIdIgnorar));

                if (cpfExiste)
                    throw new Exception("CPF já cadastrado.");
            }
        }

        public async Task<FuncionarioResponseDto> CreateAsync(FuncionarioCreateDto dto)
        {
            await ValidarCpfAsync(dto.Contato.Cpf);
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var usuario = new Usuario
                {
                    NomeUsuario = dto.NomeUsuario,
                    SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
                    Ativo = true
                };

                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();

                var contato = new Contato
                {
                    Email = dto.Contato.Email,
                    Telefone = dto.Contato.Telefone,
                    Cpf = dto.Contato.Cpf,
                    Rg = dto.Contato.Rg
                };

                _context.Contatos.Add(contato);
                await _context.SaveChangesAsync();

                var endereco = new Endereco
                {
                    Rua = dto.Endereco.Rua,
                    Numero = dto.Endereco.Numero,
                    Bairro = dto.Endereco.Bairro,
                    Cidade = dto.Endereco.Cidade,
                    Estado = dto.Endereco.Estado
                };

                _context.Enderecos.Add(endereco);
                await _context.SaveChangesAsync();

                var funcionario = new Funcionario
                {
                    Nome = dto.Nome,
                    Cargo = dto.Cargo,
                    UsuarioId = usuario.UsuarioId,
                    ContatoId = contato.ContatoId,
                    EnderecoId = endereco.EnderecoId
                };

                _context.Funcionarios.Add(funcionario);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return await GetByIdAsync(funcionario.FuncionarioId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<FuncionarioResponseDto>> GetAllAsync()
        {
            return await _context.Funcionarios
                .Include(f => f.Usuario)
                .Include(f => f.Contato)
                .Include(f => f.Endereco)
                .Include(f => f.OrdemServicos)
                .Where(f => f.Cargo != CargoFuncionario.Administrador)
                .Select(f => new FuncionarioResponseDto
                {
                    FuncionarioId = f.FuncionarioId,
                    Nome = f.Nome,
                    Cargo = f.Cargo,

                    Contato = f.Contato == null ? null : new ContatoDto
                    {
                        Email = f.Contato.Email,
                        Telefone = f.Contato.Telefone,
                        Cpf = f.Contato.Cpf,
                        Rg = f.Contato.Rg
                    },

                    Endereco = f.Endereco == null ? null : new EnderecoDto
                    {
                        Rua = f.Endereco.Rua,
                        Numero = f.Endereco.Numero,
                        Bairro = f.Endereco.Bairro,
                        Cidade = f.Endereco.Cidade,
                        Estado = f.Endereco.Estado
                    }
                })
                .ToListAsync();
        }

        public async Task<FuncionarioResponseDto?> GetByIdAsync(int id)
        {
            return await _context.Funcionarios
                .Include(f => f.Usuario)
                .Include(f => f.Contato)
                .Include(f => f.Endereco)
                .Include(f => f.OrdemServicos)
                .Where(f => f.FuncionarioId == id)
                .Select(f => new FuncionarioResponseDto
                {
                    FuncionarioId = f.FuncionarioId,
                    Nome = f.Nome,
                    Cargo = f.Cargo,

                    Contato = f.Contato == null ? null : new ContatoDto
                    {
                        Email = f.Contato.Email,
                        Telefone = f.Contato.Telefone,
                        Cpf = f.Contato.Cpf,
                        Rg = f.Contato.Rg
                    },

                    Endereco = f.Endereco == null ? null : new EnderecoDto
                    {
                        Rua = f.Endereco.Rua,
                        Numero = f.Endereco.Numero,
                        Bairro = f.Endereco.Bairro,
                        Cidade = f.Endereco.Cidade,
                        Estado = f.Endereco.Estado
                    }
                })
                .FirstOrDefaultAsync();
        }

        public async Task<FuncionarioResponseDto?> UpdateAsync(int id, FuncionarioUpdateDto dto)
        {
            var funcionario = await _context.Funcionarios
                .Include(f => f.Contato)
                .Include(f => f.Endereco)
                .FirstOrDefaultAsync(f => f.FuncionarioId == id);

            if (funcionario == null)
                return null;
                
            await ValidarCpfAsync(dto.Contato.Cpf, funcionario.ContatoId);

            funcionario.Nome = dto.Nome;
            funcionario.Cargo = dto.Cargo;

            if (funcionario.Contato != null)
            {
                funcionario.Contato.Email = dto.Contato.Email;
                funcionario.Contato.Telefone = dto.Contato.Telefone;
                funcionario.Contato.Cpf = dto.Contato.Cpf;
                funcionario.Contato.Rg = dto.Contato.Rg;
            }

            if (funcionario.Endereco == null)
            {
                funcionario.Endereco = new Endereco
                {
                    Rua = dto.Endereco.Rua,
                    Numero = dto.Endereco.Numero,
                    Bairro = dto.Endereco.Bairro,
                    Cidade = dto.Endereco.Cidade,
                    Estado = dto.Endereco.Estado,
                    Cep = dto.Endereco.Cep
                };
            }
            else
            {
                funcionario.Endereco.Rua = dto.Endereco.Rua;
                funcionario.Endereco.Numero = dto.Endereco.Numero;
                funcionario.Endereco.Bairro = dto.Endereco.Bairro;
                funcionario.Endereco.Cidade = dto.Endereco.Cidade;
                funcionario.Endereco.Estado = dto.Endereco.Estado;
                funcionario.Endereco.Cep = dto.Endereco.Cep;
            }

            await _context.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var funcionario = await _context.Funcionarios
                .Include(f => f.Contato)
                .Include(f => f.Endereco)
                .FirstOrDefaultAsync(f => f.FuncionarioId == id);

            if (funcionario == null)
                return false;

            _context.Funcionarios.Remove(funcionario);

            await _context.SaveChangesAsync();

            return true;
        }

    }

}
