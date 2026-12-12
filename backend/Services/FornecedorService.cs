using Backend.Data;
using Backend.Models;
using Backend.DTOs.Fornecedor;
using Backend.Services.Interfaces;

using Microsoft.EntityFrameworkCore;
using AutoMapper;

namespace Backend.Services
{
    public class FornecedorService : IFornecedorService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public FornecedorService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        private async Task ValidarCpfCnpjAsync(
            string? cpf,
            string? cnpj,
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

            if (!string.IsNullOrWhiteSpace(cnpj))
            {
                bool cnpjExiste = await _context.Contatos
                    .AnyAsync(c =>
                        c.Cnpj == cnpj &&
                        (contatoIdIgnorar == null || c.ContatoId != contatoIdIgnorar));

                if (cnpjExiste)
                    throw new Exception("CNPJ já cadastrado.");
            }
        }

        public async Task<List<FornecedorResponseDto>> GetAllAsync()
        {
            var fornecedores = await _context.Fornecedores
                .Include(f => f.Contato)
                .Include(f => f.Endereco)
                .Include(f => f.Estoques)
                .ToListAsync();

            return _mapper.Map<List<FornecedorResponseDto>>(fornecedores);
        }

        public async Task<FornecedorResponseDto?> GetByIdAsync(int id)
        {
            var fornecedor = await _context.Fornecedores
                .Include(f => f.Contato)
                .Include(f => f.Endereco)
                .Include(f => f.Estoques)
                .FirstOrDefaultAsync(f => f.FornecedorId == id);

            if (fornecedor == null)
                return null;

            return _mapper.Map<FornecedorResponseDto>(fornecedor);
        }

        public async Task<FornecedorResponseDto> CreateAsync(FornecedorCreateDto dto)
        {
            await ValidarCpfCnpjAsync(dto.Contato.Cpf, dto.Contato.Cnpj);

            var fornecedor = _mapper.Map<Fornecedor>(dto);

            _context.Fornecedores.Add(fornecedor);

            await _context.SaveChangesAsync();

            return _mapper.Map<FornecedorResponseDto>(fornecedor);
        }

        public async Task<bool> UpdateAsync(int id, FornecedorUpdateDto dto)
        {
            var fornecedor = await _context.Fornecedores
                .Include(f => f.Contato)
                .Include(f => f.Endereco)
                .FirstOrDefaultAsync(f => f.FornecedorId == id);

            if (fornecedor == null)
                return false;

            await ValidarCpfCnpjAsync(dto.Contato.Cpf, dto.Contato.Cnpj, fornecedor.ContatoId);

            _mapper.Map(dto, fornecedor);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var fornecedor = await _context.Fornecedores
                .FirstOrDefaultAsync(f => f.FornecedorId == id);

            if (fornecedor == null)
                return false;

            _context.Fornecedores.Remove(fornecedor);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
