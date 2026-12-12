using Backend.Data;
using Backend.Models;
using Backend.DTOs.Cliente;
using Backend.Services.Interfaces;

using Microsoft.EntityFrameworkCore;
using AutoMapper;

namespace Backend.Services
{
    public class ClienteService : IClienteService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ClienteService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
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

        public async Task<List<ClienteResponseDto>> GetAllAsync()
        {
            var clientes = await _context.Clientes
                .Include(c => c.Contato)
                .Include(c => c.Endereco)
                .Include(c => c.Veiculos)
                .Include(c => c.Agendamentos)
                .Include(c => c.OrdemServicos)
                .ToListAsync();

            return _mapper.Map<List<ClienteResponseDto>>(clientes);
        }

        public async Task<ClienteResponseDto?> GetByIdAsync(int id)
        {
            var cliente = await _context.Clientes
                .Include(c => c.Contato)
                .Include(c => c.Endereco)
                .Include(c => c.Veiculos)
                .Include(c => c.Agendamentos)
                .Include(c => c.OrdemServicos)
                .FirstOrDefaultAsync(c => c.ClienteId == id);

            if (cliente == null)
                return null;

            return _mapper.Map<ClienteResponseDto>(cliente);
        }

        public async Task<ClienteResponseDto> CreateAsync(ClienteCreateDto dto)
        {
            await ValidarCpfAsync(dto.Contato.Cpf);

            var cliente = _mapper.Map<Cliente>(dto);

            _context.Clientes.Add(cliente);

            await _context.SaveChangesAsync();

            return _mapper.Map<ClienteResponseDto>(cliente);
        }

        public async Task<bool> UpdateAsync(int id, ClienteUpdateDto dto)
        {
            var cliente = await _context.Clientes
                .Include(c => c.Contato)
                .Include(c => c.Endereco)
                .FirstOrDefaultAsync(c => c.ClienteId == id);

            if (cliente == null)
                return false;

            await ValidarCpfAsync(dto.Contato.Cpf, cliente.ContatoId);

            _mapper.Map(dto, cliente);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.ClienteId == id);

            if (cliente == null)
                return false;

            _context.Clientes.Remove(cliente);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
